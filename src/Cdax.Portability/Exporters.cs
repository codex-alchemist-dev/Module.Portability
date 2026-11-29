using System.Text;
using System.Text.Json;

namespace Cdax.Portability;

/// <summary>JSON Lines export: one object per record, UTF-8, LF line endings (doc 44 section 4.1).</summary>
public sealed class JsonLinesExporter : IPortabilityExporter
{
    /// <summary>The stable identifier of this exporter.</summary>
    public string Id => "bazaar.export.jsonl";

    /// <summary>The version of this exporter.</summary>
    public string Version => "1.0.0";

    /// <summary>The file extension of the files this exporter writes, <c>.jsonl</c>.</summary>
    public string FileExtension => ".jsonl";

    /// <summary>Renders the records as JSON Lines.</summary>
    /// <param name="records">The records to export.</param>
    /// <returns>The UTF-8 bytes, without a byte order mark, with one object per line.</returns>
    public byte[] Export(IReadOnlyList<SourceRecord> records)
    {
        var sb = new StringBuilder();
        foreach (var record in records)
        {
            sb.Append(JsonSerializer.Serialize(new
            {
                sourceKey = record.SourceKey,
                kind = record.Kind,
                title = record.Title,
                body = record.Body,
                attributes = record.Attributes,
            }));
            sb.Append('\n');
        }
        return new UTF8Encoding(false).GetBytes(sb.ToString());
    }
}

/// <summary>Markdown export: one document per record, with a front matter block carrying its source key.</summary>
public sealed class MarkdownExporter : IPortabilityExporter
{
    /// <summary>The stable identifier of this exporter.</summary>
    public string Id => "bazaar.export.md";

    /// <summary>The version of this exporter.</summary>
    public string Version => "1.0.0";

    /// <summary>The file extension of the files this exporter writes, <c>.md</c>.</summary>
    public string FileExtension => ".md";

    /// <summary>Renders the records as Markdown documents, one after another.</summary>
    /// <param name="records">The records to export.</param>
    /// <returns>The UTF-8 bytes, without a byte order mark.</returns>
    public byte[] Export(IReadOnlyList<SourceRecord> records)
    {
        var sb = new StringBuilder();
        foreach (var record in records)
        {
            sb.Append("---\n");
            sb.Append("source_key: ").Append(record.SourceKey).Append('\n');
            sb.Append("kind: ").Append(record.Kind).Append('\n');
            sb.Append("---\n\n");
            sb.Append("# ").Append(record.Title).Append("\n\n");
            sb.Append(record.Body.Replace("\r\n", "\n"));
            if (!record.Body.EndsWith('\n')) sb.Append('\n');
            sb.Append('\n');
        }
        return new UTF8Encoding(false).GetBytes(sb.ToString());
    }
}
