namespace Cdax.Portability.Reimport;

/// <summary>What a three-way re-import does for one source key.</summary>
public enum MergeOutcome
{
    /// <summary>Nothing to write: the current object already matches the incoming source, or the source is unchanged.</summary>
    Unchanged,

    /// <summary>Only the incoming source changed since the base. Write the incoming version.</summary>
    TakeIncoming,

    /// <summary>Only the current object changed since the base. Keep it and report nothing.</summary>
    KeepCurrent,

    /// <summary>Both sides changed and differ. Never resolved silently: a person decides.</summary>
    Conflict,

    /// <summary>The source key is new: no base and no current object. Create it.</summary>
    Create,
}

/// <summary>
/// Pure three-way decision over content hashes (design doc 76 section 6.2). The base is the content at the last
/// import or export, the current value is what the target holds now, and the incoming value is what the source
/// holds now. A missing value is <see langword="null"/>. Import never deletes: an absent incoming value is
/// <see cref="MergeOutcome.Unchanged"/>.
/// </summary>
public static class ThreeWayMerge
{
    /// <summary>Decides the outcome for one key from its base, current and incoming content hashes.</summary>
    /// <param name="baseHash">Hash at the last import or export, or <see langword="null"/> if the key was never seen.</param>
    /// <param name="currentHash">Hash of the object the target holds now, or <see langword="null"/> if it is absent.</param>
    /// <param name="incomingHash">Hash of the incoming source value, or <see langword="null"/> if the source omits the key.</param>
    /// <returns>The outcome to apply.</returns>
    public static MergeOutcome Decide(string? baseHash, string? currentHash, string? incomingHash)
    {
        if (incomingHash is null)
        {
            return MergeOutcome.Unchanged;
        }

        if (currentHash is null)
        {
            // The object was removed locally (or never created). A removal the source did not change stays removed.
            if (baseHash is null)
            {
                return MergeOutcome.Create;
            }

            return string.Equals(incomingHash, baseHash, StringComparison.Ordinal)
                ? MergeOutcome.Unchanged
                : MergeOutcome.Conflict;
        }

        if (string.Equals(currentHash, incomingHash, StringComparison.Ordinal))
        {
            return MergeOutcome.Unchanged;
        }

        if (baseHash is null)
        {
            // Both sides hold a value this import never saw: two different objects, so a person decides.
            return MergeOutcome.Conflict;
        }

        if (string.Equals(currentHash, baseHash, StringComparison.Ordinal))
        {
            return MergeOutcome.TakeIncoming;
        }

        if (string.Equals(incomingHash, baseHash, StringComparison.Ordinal))
        {
            return MergeOutcome.KeepCurrent;
        }

        return MergeOutcome.Conflict;
    }
}
