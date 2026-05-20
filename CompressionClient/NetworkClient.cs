using System.Net.Sockets;
using System.Text;

namespace CompressionClient;

/// <summary>
/// Manages TCP communication with the Compression Server.
/// Implements the binary protocol:
///   SEND  → [nameLen:int32][name:utf8][fileSize:int64][fileBytes]
///   RECV  ← [compressedSize:int64][compressedBytes]
/// </summary>
public class NetworkClient
{
    private const int BufferSize = 4096;

    public string ServerHost { get; }
    public int ServerPort { get; }

    public NetworkClient(string host, int port)
    {
        ServerHost = host;
        ServerPort = port;
    }

    /// <summary>
    /// Sends a file to the server and retrieves the compressed result.
    /// Reports progress via <paramref name="progress"/> (0–100).
    /// </summary>
    /// <param name="filePath">Full path of the file to compress.</param>
    /// <param name="progress">Optional progress reporter (0–100).</param>
    /// <param name="cancellationToken">Cancellation support.</param>
    /// <returns>Compressed bytes returned by the server.</returns>
    public async Task<byte[]> SendFileForCompressionAsync(
        string filePath,
        IProgress<(int percent, string status)>? progress = null,
        CancellationToken cancellationToken = default)
    {
        byte[] fileBytes = await File.ReadAllBytesAsync(filePath, cancellationToken);
        string fileName = Path.GetFileName(filePath);
        byte[] nameBytes = Encoding.UTF8.GetBytes(fileName);

        using var tcpClient = new TcpClient();

        // ── Connect ───────────────────────────────────────────────────────
        progress?.Report((0, $"Connecting to {ServerHost}:{ServerPort}..."));
        await tcpClient.ConnectAsync(ServerHost, ServerPort, cancellationToken);
        progress?.Report((5, "Connected!"));

        await using NetworkStream stream = tcpClient.GetStream();

        // ── Send file name length (4 bytes) ───────────────────────────────
        await stream.WriteAsync(BitConverter.GetBytes(nameBytes.Length), cancellationToken);

        // ── Send file name bytes ──────────────────────────────────────────
        await stream.WriteAsync(nameBytes, cancellationToken);

        // ── Send file size (8 bytes) ──────────────────────────────────────
        progress?.Report((10, $"Sending file ({FormatBytes(fileBytes.Length)})..."));
        await stream.WriteAsync(BitConverter.GetBytes((long)fileBytes.Length), cancellationToken);

        // ── Send file bytes in chunks (with progress) ─────────────────────
        int sent = 0;
        while (sent < fileBytes.Length)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int chunkSize = Math.Min(BufferSize, fileBytes.Length - sent);
            await stream.WriteAsync(fileBytes.AsMemory(sent, chunkSize), cancellationToken);
            sent += chunkSize;

            int percent = 10 + (int)(sent * 50.0 / fileBytes.Length); // 10–60%
            progress?.Report((percent, $"Sending... {sent:N0}/{fileBytes.Length:N0} bytes"));
        }

        await stream.FlushAsync(cancellationToken);
        progress?.Report((60, "Waiting for server to compress..."));

        // ── Receive compressed size (8 bytes) ─────────────────────────────
        byte[] sizeBuf = await ReadExactAsync(stream, 8, cancellationToken);
        long compressedSize = BitConverter.ToInt64(sizeBuf, 0);
        progress?.Report((65, $"Receiving compressed file ({FormatBytes(compressedSize)})..."));

        // ── Receive compressed bytes completely ───────────────────────────
        byte[] compressedBytes = await ReadExactAsync(stream, compressedSize, cancellationToken,
            (received) =>
            {
                int percent = 65 + (int)(received * 30.0 / compressedSize); // 65–95%
                progress?.Report((percent, $"Receiving... {received:N0}/{compressedSize:N0} bytes"));
            });

        progress?.Report((100, "Done!"));
        return compressedBytes;
    }

    // ── Private helpers ────────────────────────────────────────────────────

    private static async Task<byte[]> ReadExactAsync(
        NetworkStream stream,
        long count,
        CancellationToken ct,
        Action<long>? onProgress = null)
    {
        byte[] buffer = new byte[count];
        long received = 0;
        byte[] chunk = new byte[BufferSize];

        while (received < count)
        {
            ct.ThrowIfCancellationRequested();

            int toRead = (int)Math.Min(BufferSize, count - received);
            int bytesRead = await stream.ReadAsync(chunk.AsMemory(0, toRead), ct);

            if (bytesRead == 0)
                throw new IOException("Server disconnected before all data was received.");

            Buffer.BlockCopy(chunk, 0, buffer, (int)received, bytesRead);
            received += bytesRead;
            onProgress?.Invoke(received);
        }

        return buffer;
    }

    public static string FormatBytes(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024):F1} MB";
    }
}
