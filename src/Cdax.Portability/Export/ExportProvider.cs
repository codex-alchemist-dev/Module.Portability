using Cdax.Portability.Reimport;

namespace Cdax.Portability.Export;

/// <summary>
/// One export format. Each format is its own provider (design doc 76 section 5); the library only defines the contract,
/// and providers (CSV, Excel, Markdown and so on) live in the consuming program or in their own modules.
/// </summary>
public interface IExportProvider
{
    /// <summary>Stable provider id, for example <c>csv.table</c>. Unique in one registry.</summary>
    string Id { get; }

    /// <summary>Produces the export for one request.</summary>
    /// <param name="request">What to export and the round-trip token to embed.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The produced file.</returns>
    Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken ct);
}

/// <summary>A request to one provider.</summary>
/// <param name="ProviderId">The provider the caller names. Callers never pick by content type.</param>
/// <param name="Records">Records to export, in the order the provider should write them.</param>
/// <param name="Token">Round-trip token to embed in the output, or <see langword="null"/> for a first export.</param>
public sealed record ExportRequest(string ProviderId, IReadOnlyList<SourceRecord> Records, RoundTripToken? Token);

/// <summary>A produced export file.</summary>
/// <param name="FileName">Suggested file name, without a directory.</param>
/// <param name="ContentType">Media type of the content.</param>
/// <param name="Content">The file bytes.</param>
/// <param name="Token">The round-trip token the file carries, so a later re-import can merge against it.</param>
public sealed record ExportResult(string FileName, string ContentType, ReadOnlyMemory<byte> Content, RoundTripToken? Token);

/// <summary>Registry of export providers, keyed by id. Duplicate ids are refused at registration.</summary>
public sealed class ExportRegistry
{
    private readonly Dictionary<string, IExportProvider> _providers = new(StringComparer.Ordinal);

    /// <summary>Provider ids in the registry, sorted ordinally.</summary>
    public IReadOnlyList<string> Ids => _providers.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList();

    /// <summary>Registers one provider.</summary>
    /// <param name="provider">The provider to add.</param>
    /// <exception cref="ArgumentNullException"><paramref name="provider"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A provider with the same id is already registered.</exception>
    public void Register(IExportProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        if (string.IsNullOrWhiteSpace(provider.Id))
        {
            throw new ArgumentException("A provider needs a non-empty id.", nameof(provider));
        }

        if (!_providers.TryAdd(provider.Id, provider))
        {
            throw new ArgumentException($"A provider with id '{provider.Id}' is already registered.", nameof(provider));
        }
    }

    /// <summary>Runs the named provider.</summary>
    /// <param name="request">The request; its <see cref="ExportRequest.ProviderId"/> picks the provider.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The provider's result.</returns>
    /// <exception cref="KeyNotFoundException">No provider with that id is registered.</exception>
    public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!_providers.TryGetValue(request.ProviderId, out var provider))
        {
            throw new KeyNotFoundException($"No export provider is registered with id '{request.ProviderId}'.");
        }

        return provider.ExportAsync(request, ct);
    }
}
