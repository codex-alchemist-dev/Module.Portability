namespace Cdax.Portability;

/// <summary>Where a committed record lands. Provider targets map these kinds to their own stores.</summary>
public enum ImportTargetKind
{
    /// <summary>A message in a group conversation.</summary>
    GcMessage,

    /// <summary>A Markdown file in the versioned document store.</summary>
    VaultFile,

    /// <summary>A task on a dependency board.</summary>
    KanbanTask,
}

/// <summary>Provenance attached to every object a commit creates.</summary>
public sealed record ImportProvenance(string JobId, string SourceKey);

/// <summary>One record to write, with the provenance the written object must carry.</summary>
public sealed record ImportItem(SourceRecord Record, ImportProvenance Provenance)
{
    /// <summary>The stored object this item replaces. Set only for an owner's replace choice; writers must replace it or refuse.</summary>
    public ExistingObject? Replaces { get; init; }
}
