using System.Security.Cryptography;
using System.Text;

namespace Cdax.Portability;

/// <summary>A raw source handed to an importer. Nothing is interpreted before a detector runs.</summary>
public sealed record ImportSource(string Name, byte[] Content);

/// <summary>One object read from a source. Parsing never writes to the instance.</summary>
public sealed record SourceRecord(
    string SourceKey,
    string Kind,
    string Title,
    string Body,
    IReadOnlyDictionary<string, string> Attributes);

/// <summary>Detection result: confidence in [0,1] and a short reason shown in the preview.</summary>
public readonly record struct DetectResult(double Confidence, string Reason);

/// <summary>
/// Importer module contract. Importers are modules (doc 44 D3): they carry an id and version and
/// are selected by detection, never by file extension alone.
/// </summary>
public interface IPortabilityImporter
{
    /// <summary>The stable identifier of this importer.</summary>
    string Id { get; }

    /// <summary>The version of this importer.</summary>
    string Version { get; }

    /// <summary>Scores how well this importer fits a source, without parsing it.</summary>
    /// <param name="source">The source to examine.</param>
    /// <returns>The confidence in [0,1] and a short reason.</returns>
    DetectResult Detect(ImportSource source);

    /// <summary>Reads the objects contained in a source.</summary>
    /// <param name="source">The source to parse.</param>
    /// <returns>The records found in the source.</returns>
    IReadOnlyList<SourceRecord> Parse(ImportSource source);
}

/// <summary>Exporter module contract. Exports are reads; they never change the source data.</summary>
public interface IPortabilityExporter
{
    /// <summary>The stable identifier of this exporter.</summary>
    string Id { get; }

    /// <summary>The version of this exporter.</summary>
    string Version { get; }

    /// <summary>The file extension, including the leading dot, of the files this exporter writes.</summary>
    string FileExtension { get; }

    /// <summary>Renders records as the contents of an export file.</summary>
    /// <param name="records">The records to export.</param>
    /// <returns>The encoded file contents.</returns>
    byte[] Export(IReadOnlyList<SourceRecord> records);
}

/// <summary>Stable source keys make re-importing the same source a no-op.</summary>
public static class SourceKeys
{
    /// <summary>Computes the source key of a named source from its name and text content.</summary>
    /// <param name="sourceName">The name of the source.</param>
    /// <param name="content">The text content of the source.</param>
    /// <returns>The lowercase hex SHA-256 of the name and content.</returns>
    public static string For(string sourceName, string content)
    {
        var bytes = Encoding.UTF8.GetBytes(sourceName + "\0" + content);
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }
}

/// <summary>Result of previewing an import against the keys already committed.</summary>
public sealed record ImportPreview(
    IReadOnlyList<SourceRecord> New,
    IReadOnlyList<SourceRecord> Duplicates)
{
    /// <summary>
    /// Source keys of new records whose owner choice is replace (doc 44 section 8.10). The committer must write
    /// each one as <c>portability.import.replace</c> in the batch audit, with the replaced object's version.
    /// </summary>
    public IReadOnlyList<string> ReplaceSourceKeys { get; init; } = [];

    /// <summary>Incoming records that collide with an object already stored. Empty until the host looks them up.</summary>
    public IReadOnlyList<ExistingCollision> ExistingCollisions { get; init; } = [];
}

/// <summary>Plans which parsed records are new and which repeat a source key already committed.</summary>
public static class ImportPlanner
{
    /// <summary>Splits parsed records into new and already-imported (by source key). Pure.</summary>
    public static ImportPreview Plan(IEnumerable<SourceRecord> parsed, IReadOnlySet<string> committedKeys)
    {
        var seen = new HashSet<string>(committedKeys, StringComparer.Ordinal);
        var fresh = new List<SourceRecord>();
        var dupes = new List<SourceRecord>();
        foreach (var record in parsed)
        {
            if (seen.Add(record.SourceKey)) fresh.Add(record);
            else dupes.Add(record);
        }
        return new ImportPreview(fresh, dupes);
    }
}
