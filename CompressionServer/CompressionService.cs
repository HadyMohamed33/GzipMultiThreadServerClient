using System.IO.Compression;

namespace CompressionServer;

/// <summary>
/// Stateless service that provides GZip compression/decompression.
/// Uses System.IO.Compression.GZipStream internally.
/// </summary>
public static class CompressionService
{
    /// <summary>
    /// Compresses <paramref name="data"/> using GZip (Optimal level).
    /// </summary>
    /// <param name="data">Raw file bytes to compress.</param>
    /// <returns>GZip-compressed bytes.</returns>
    public static byte[] Compress(byte[] data)
    {
        if (data == null || data.Length == 0)
            throw new ArgumentException("Cannot compress empty or null data.", nameof(data));

        using var outputStream = new MemoryStream();

        // CompressionLevel.Optimal gives best size reduction at cost of CPU time.
        // Use CompressionLevel.Fastest if speed is preferred over ratio.
        using (var gzip = new GZipStream(outputStream, CompressionLevel.Optimal, leaveOpen: true))
        {
            gzip.Write(data, 0, data.Length);
        } // GZipStream is flushed and closed here (required before reading output)

        return outputStream.ToArray();
    }

    /// <summary>
    /// Decompresses GZip-compressed <paramref name="compressedData"/>.
    /// Useful for client-side verification or round-trip testing.
    /// </summary>
    /// <param name="compressedData">GZip-compressed bytes.</param>
    /// <returns>Original decompressed bytes.</returns>
    public static byte[] Decompress(byte[] compressedData)
    {
        if (compressedData == null || compressedData.Length == 0)
            throw new ArgumentException("Cannot decompress empty or null data.", nameof(compressedData));

        using var inputStream = new MemoryStream(compressedData);
        using var gzip = new GZipStream(inputStream, CompressionMode.Decompress);
        using var outputStream = new MemoryStream();

        gzip.CopyTo(outputStream);
        return outputStream.ToArray();
    }
}
