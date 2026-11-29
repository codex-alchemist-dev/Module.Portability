namespace Cdax.Portability.Reimport;

/// <summary>One key's three hashes as the planner receives them. Any hash may be <see langword="null"/> when absent.</summary>
/// <param name="SourceKey">Stable key of the object in the source (doc 44 section 8.4). Must be unique in one plan.</param>
/// <param name="BaseHash">Hash at the last import or export.</param>
/// <param name="CurrentHash">Hash of the object the target holds now.</param>
/// <param name="IncomingHash">Hash of the incoming source value.</param>
public sealed record ReimportItem(string SourceKey, string? BaseHash, string? CurrentHash, string? IncomingHash);

/// <summary>The decided outcome for one source key.</summary>
/// <param name="SourceKey">The key the decision is for.</param>
/// <param name="Outcome">What to do with it.</param>
public sealed record ReimportDecision(string SourceKey, MergeOutcome Outcome);

/// <summary>A complete re-import plan. Conflicts block the write path until a person resolves them.</summary>
/// <param name="Decisions">One decision per input item, in input order.</param>
public sealed record ReimportPlan(IReadOnlyList<ReimportDecision> Decisions)
{
    /// <summary>Count of decisions with <see cref="MergeOutcome.Conflict"/>.</summary>
    public int ConflictCount => Decisions.Count(d => d.Outcome == MergeOutcome.Conflict);

    /// <summary><see langword="true"/> when at least one key needs a person to resolve it.</summary>
    public bool HasConflicts => ConflictCount > 0;

    /// <summary>Source keys whose outcome is <paramref name="outcome"/>, in input order.</summary>
    /// <param name="outcome">The outcome to select.</param>
    public IReadOnlyList<string> KeysWith(MergeOutcome outcome) =>
        Decisions.Where(d => d.Outcome == outcome).Select(d => d.SourceKey).ToList();
}

/// <summary>Builds a <see cref="ReimportPlan"/> from per-key hashes using <see cref="ThreeWayMerge"/>.</summary>
public static class ReimportPlanner
{
    /// <summary>Plans the re-import. Pure: no I/O, no writes.</summary>
    /// <param name="items">Every key the source or the target knows about.</param>
    /// <returns>The plan with one decision per item.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Two items share a source key. A plan must be unambiguous.</exception>
    public static ReimportPlan Plan(IEnumerable<ReimportItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var decisions = new List<ReimportDecision>();
        foreach (var item in items)
        {
            if (!seen.Add(item.SourceKey))
            {
                throw new ArgumentException($"Duplicate source key in one re-import plan: {item.SourceKey}", nameof(items));
            }

            decisions.Add(new ReimportDecision(item.SourceKey, ThreeWayMerge.Decide(item.BaseHash, item.CurrentHash, item.IncomingHash)));
        }

        return new ReimportPlan(decisions);
    }
}
