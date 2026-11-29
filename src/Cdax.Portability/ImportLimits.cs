namespace Cdax.Portability;

/// <summary>
/// Size and shape limits applied while an import source is read (doc 44 section 8.3). Operators tighten them
/// through the settings of doc 44 section 12. The expansion ratio has a floor, so it can be lowered only to
/// <see cref="MinExpansionRatio"/>. Values that do not apply to a source type are ignored by its importer.
/// </summary>
public sealed record ImportLimits
{
    /// <summary>Default upload cap: <c>portability.import.max_upload_bytes</c>, 10 GiB.</summary>
    public const long DefaultMaxSourceBytes = 10L * 1024 * 1024 * 1024;

    /// <summary>Default compressed-content expansion cap: <c>portability.import.max_expansion_ratio</c>, 100:1.</summary>
    public const int DefaultMaxExpansionRatio = 100;

    /// <summary>Floor for the expansion ratio setting.</summary>
    public const int MinExpansionRatio = 10;

    /// <summary>Default maximum number of entries in one archive.</summary>
    public const int DefaultMaxArchiveEntries = 10_000;

    /// <summary>Default maximum XML nesting depth.</summary>
    public const int DefaultMaxNestingDepth = 100;

    /// <summary>Default maximum size of one record's body, in UTF-8 bytes (64 MiB).</summary>
    public const int DefaultMaxRecordBytes = 64 * 1024 * 1024;

    /// <summary>Default maximum bytes read out of one archive after decompression (512 MiB).</summary>
    public const long DefaultMaxExpandedBytes = 512L * 1024 * 1024;

    /// <summary>Creates a set of limits. Each argument defaults to its shipped default.</summary>
    /// <param name="maxSourceBytes">The largest source accepted, in bytes. Must be at least 1.</param>
    /// <param name="maxExpansionRatio">The largest ratio of decompressed to compressed content. Must be at least <see cref="MinExpansionRatio"/>.</param>
    /// <param name="maxArchiveEntries">The largest number of entries in one archive. Must be at least 1.</param>
    /// <param name="maxNestingDepth">The deepest XML nesting allowed. Must be at least 1.</param>
    /// <param name="maxRecordBytes">The largest record body, in UTF-8 bytes. Must be at least 1.</param>
    /// <param name="maxExpandedBytes">The most bytes read out of one archive after decompression. Must be at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException">An argument is below its minimum.</exception>
    public ImportLimits(
        long maxSourceBytes = DefaultMaxSourceBytes,
        int maxExpansionRatio = DefaultMaxExpansionRatio,
        int maxArchiveEntries = DefaultMaxArchiveEntries,
        int maxNestingDepth = DefaultMaxNestingDepth,
        int maxRecordBytes = DefaultMaxRecordBytes,
        long maxExpandedBytes = DefaultMaxExpandedBytes)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxSourceBytes, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxExpansionRatio, MinExpansionRatio);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxArchiveEntries, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxNestingDepth, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxRecordBytes, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxExpandedBytes, 1);

        MaxSourceBytes = maxSourceBytes;
        MaxExpansionRatio = maxExpansionRatio;
        MaxArchiveEntries = maxArchiveEntries;
        MaxNestingDepth = maxNestingDepth;
        MaxRecordBytes = maxRecordBytes;
        MaxExpandedBytes = maxExpandedBytes;
    }

    /// <summary>The shipped defaults.</summary>
    public static ImportLimits Default { get; } = new();

    /// <summary>The largest source accepted, in bytes.</summary>
    public long MaxSourceBytes { get; }

    /// <summary>The largest ratio of decompressed to compressed content.</summary>
    public int MaxExpansionRatio { get; }

    /// <summary>The largest number of entries in one archive.</summary>
    public int MaxArchiveEntries { get; }

    /// <summary>The deepest XML nesting allowed.</summary>
    public int MaxNestingDepth { get; }

    /// <summary>The largest record body, in UTF-8 bytes.</summary>
    public int MaxRecordBytes { get; }

    /// <summary>The most bytes read out of one archive after decompression.</summary>
    public long MaxExpandedBytes { get; }
}

/// <summary>A source broke an import limit or an archive safety rule. The import fails; nothing is written.</summary>
public sealed class ImportLimitException : Exception
{
    /// <summary>Creates an exception with no message.</summary>
    public ImportLimitException()
    {
    }

    /// <summary>Creates an exception with a message.</summary>
    /// <param name="message">The message that describes the limit that was broken.</param>
    public ImportLimitException(string message) : base(message)
    {
    }

    /// <summary>Creates an exception with a message and the exception that caused it.</summary>
    /// <param name="message">The message that describes the limit that was broken.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public ImportLimitException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
