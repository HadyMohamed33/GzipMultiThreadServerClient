using System.Net.Sockets;

namespace CompressionServer;

/// <summary>
/// Handles a single client connection:
///   1. Receive original file bytes
///   2. Compress via CompressionService
///   3. Send compressed bytes back
/// </summary>
public class ClientHandler
{
    private const int BufferSize = 4096;

    private readonly TcpClient _client;
    private readonly string _endpoint;

    public ClientHandler(TcpClient client, string endpoint)
    {
        _client = client;
        _endpoint = endpoint;
    }

    /// <summary>
    /// Main processing pipeline for one client session.
    /// </summary>
    public async Task ProcessAsync()
    {
        await using NetworkStream stream = _client.GetStream();

        // ── Step 1: Receive file name length + file name ──────────────────
        Program.Log($"[{_endpoint}] Receiving file metadata...");

        // Read file name length (4 bytes = int)
        int nameLength = await ReadIntAsync(stream);
        if (nameLength <= 0 || nameLength > 512)
        {
            Program.LogError($"[{_endpoint}] Invalid file name length: {nameLength}");
            return;
        }

        byte[] nameBytes = await ReadExactAsync(stream, nameLength);
        string fileName = System.Text.Encoding.UTF8.GetString(nameBytes);
        Program.Log($"[{_endpoint}] File name: \"{fileName}\"");

        // ── Step 2: Receive file size (8 bytes = long) ────────────────────
        long fileSize = await ReadLongAsync(stream);
        Program.Log($"[{_endpoint}] Receiving file... Expected size: {fileSize:N0} bytes");

        if (fileSize <= 0)
        {
            Program.LogError($"[{_endpoint}] Invalid file size: {fileSize}");
            return;
        }

        // ── Step 3: Receive file bytes completely ─────────────────────────
        byte[] fileBytes = await ReadExactAsync(stream, fileSize);
        Program.Log($"[{_endpoint}] File received completely ({fileBytes.Length:N0} bytes).");

        // ── Step 4: Compress ──────────────────────────────────────────────
        Program.Log($"[{_endpoint}] Compression started...");
        byte[] compressed = CompressionService.Compress(fileBytes);
        double ratio = 100.0 - (compressed.Length * 100.0 / fileBytes.Length);
        Program.LogSuccess($"[{_endpoint}] Compression finished. " +
            $"{fileBytes.Length:N0} → {compressed.Length:N0} bytes ({ratio:F1}% reduction).");

        // ── Step 5: Send compressed file size + bytes ─────────────────────
        Program.Log($"[{_endpoint}] Sending compressed file...");

        // Send compressed size as long (8 bytes)
        byte[] sizeBuf = BitConverter.GetBytes((long)compressed.Length);
        await stream.WriteAsync(sizeBuf);

        // Send compressed bytes in chunks
        await stream.WriteAsync(compressed);
        await stream.FlushAsync();

        Program.LogSuccess($"[{_endpoint}] Client completed successfully.");
    }

    // ── Private network helpers ────────────────────────────────────────────

    /// <summary>Reads exactly <paramref name="count"/> bytes from the stream.</summary>
    private static async Task<byte[]> ReadExactAsync(NetworkStream stream, long count)
    {
        byte[] buffer = new byte[count];
        long received = 0;
        byte[] chunk = new byte[BufferSize];

        while (received < count)
        {
            int toRead = (int)Math.Min(BufferSize, count - received);
            int bytesRead = await stream.ReadAsync(chunk.AsMemory(0, toRead));

            if (bytesRead == 0)
                throw new IOException("Client disconnected before all data was received.");

            Buffer.BlockCopy(chunk, 0, buffer, (int)received, bytesRead);
            received += bytesRead;
        }

        return buffer;
    }

    /// <summary>Reads a 4-byte int from the stream.</summary>
    private static async Task<int> ReadIntAsync(NetworkStream stream)
    {
        byte[] buf = await ReadExactAsync(stream, 4);
        return BitConverter.ToInt32(buf, 0);
    }

    /// <summary>Reads an 8-byte long from the stream.</summary>
    private static async Task<long> ReadLongAsync(NetworkStream stream)
    {
        byte[] buf = await ReadExactAsync(stream, 8);
        return BitConverter.ToInt64(buf, 0);
    }
}
