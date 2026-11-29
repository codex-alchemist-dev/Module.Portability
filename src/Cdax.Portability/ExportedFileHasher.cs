using System.Security.Cryptography;

namespace Cdax.Portability;

/// <summary>Streams a file and returns its byte count and SHA-256, the same pair the bundle manifest records.</summary>
public static class ExportedFileHasher
{
    /// <summary>Reads the stream to its end and computes its byte count and SHA-256. The method does not dispose the stream.</summary>
    /// <param name="path">The bundle-relative path to record in the result.</param>
    /// <param name="stream">The stream to read.</param>
    /// <param name="ct">A token that cancels the read.</param>
    /// <returns>The path, the lowercase hex SHA-256 and the number of bytes read.</returns>
    public static async Task<ExportedFile> HashAsync(string path, Stream stream, CancellationToken ct)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[81920];
        long total = 0;
        int read;
        while ((read = await stream.ReadAsync(buffer.AsMemory(), ct)) > 0)
        {
            hash.AppendData(buffer, 0, read);
            total += read;
        }

        return new ExportedFile(path, Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant(), total);
    }
}
