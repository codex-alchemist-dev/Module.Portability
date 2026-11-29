namespace Cdax.Portability.Reimport;

/// <summary>
/// The base reference an export embeds so a later re-import can run a three-way merge (design doc 76 section 6.3,
/// Resibo R116). It names the export and the hash of the bundle it came from.
/// </summary>
/// <param name="ExportId">Identifier of the export run that wrote the bundle.</param>
/// <param name="BundleSha256">Lower-case hex SHA-256 of the bundle file.</param>
public sealed record RoundTripToken(string ExportId, string BundleSha256);

/// <summary>Enforces the round-trip rule: a file without a snapshot base is rejected, never overwritten.</summary>
public static class SnapshotBase
{
    /// <summary>Returns the token, or throws when the file carries none.</summary>
    /// <param name="token">The token read from the file, or <see langword="null"/> when the file has none.</param>
    /// <returns>The same token, when present and complete.</returns>
    /// <exception cref="ImportRejectedException">The token is missing, or one of its fields is empty.</exception>
    public static RoundTripToken Require(RoundTripToken? token)
    {
        if (token is null || string.IsNullOrWhiteSpace(token.ExportId) || string.IsNullOrWhiteSpace(token.BundleSha256))
        {
            throw new ImportRejectedException(
                "The file has no snapshot base, so it cannot be merged. It is rejected and nothing is overwritten.");
        }

        return token;
    }
}

/// <summary>Raised when an import is refused outright, for example a file with no snapshot base.</summary>
public sealed class ImportRejectedException : Exception
{
    /// <summary>Creates the exception with a reason shown to the person.</summary>
    /// <param name="message">Why the import was refused.</param>
    public ImportRejectedException(string message) : base(message)
    {
    }
}
