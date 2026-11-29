namespace Cdax.Portability;

/// <summary>What an import does with one record whose source key may already be stored (design doc 44 section 8.4).</summary>
public enum ImportAction
{
    /// <summary>No stored object for the key. Create it.</summary>
    Create,

    /// <summary>The stored content hash matches the incoming one. Re-running the import changes nothing.</summary>
    NoOp,

    /// <summary>Same key, different content. Write a new version of the object.</summary>
    NewVersion,
}

/// <summary>The idempotence rule: the same key and the same content is a no-op, not a duplicate.</summary>
public static class ImportIdempotence
{
    /// <summary>Decides the action from the stored and incoming content hashes.</summary>
    /// <param name="storedContentHash">Hash stored for the key, or <see langword="null"/> when the key is new.</param>
    /// <param name="incomingContentHash">Hash of the incoming content.</param>
    /// <returns>The action to take.</returns>
    /// <exception cref="ArgumentException"><paramref name="incomingContentHash"/> is empty.</exception>
    public static ImportAction Decide(string? storedContentHash, string incomingContentHash)
    {
        ArgumentException.ThrowIfNullOrEmpty(incomingContentHash);

        if (storedContentHash is null)
        {
            return ImportAction.Create;
        }

        return string.Equals(storedContentHash, incomingContentHash, StringComparison.Ordinal)
            ? ImportAction.NoOp
            : ImportAction.NewVersion;
    }
}
