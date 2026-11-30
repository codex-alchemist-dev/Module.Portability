# Cdax.Portability

Import and export building blocks for .NET programs: canonical JSON, bundle manifests and signing, archive and XML guards, import limits, secret scanning, staging, three-way re-import planning, snapshot base tokens, the idempotence rule, and an export provider registry.

The library holds contracts and pure logic only. Storage, network, and format providers (CSV, Excel, Markdown, and similar) live in the program that uses the library, or in their own modules. The library has no dependency on any product, database, or host.

- Namespaces: `Cdax.Portability`, `Cdax.Portability.Reimport`, `Cdax.Portability.Export`.
- Targets: .NET 11 (current stable); the .NET 12 preview is advisory.
- Tests: `tests/Cdax.Portability.Tests` (xUnit v3).

## Usage

### Decide one key on re-import

```csharp
using Cdax.Portability.Reimport;

// base: hash at the last import or export; current: hash the target holds now; incoming: hash the source holds now.
var outcome = ThreeWayMerge.Decide(baseHash: "a", currentHash: "a", incomingHash: "b");
// outcome == MergeOutcome.TakeIncoming
```

A `Conflict` outcome is never resolved silently. Surface it to a person.

### Plan a whole re-import

```csharp
using Cdax.Portability.Reimport;

var plan = ReimportPlanner.Plan(
[
    new ReimportItem("note-1", BaseHash: "a", CurrentHash: "a", IncomingHash: "b"),
    new ReimportItem("note-2", BaseHash: "a", CurrentHash: "c", IncomingHash: "d"),
]);

if (plan.HasConflicts)
{
    var keys = plan.KeysWith(MergeOutcome.Conflict); // ["note-2"]
}
```

### Refuse a file without a snapshot base

```csharp
using Cdax.Portability.Reimport;

var token = SnapshotBase.Require(tokenReadFromFile); // throws ImportRejectedException when missing
```

### Re-running an import is a no-op for the same content

```csharp
using Cdax.Portability;

var action = ImportIdempotence.Decide(storedContentHash: "h1", incomingContentHash: "h1");
// action == ImportAction.NoOp
```

### Register export providers

```csharp
using Cdax.Portability.Export;

var registry = new ExportRegistry();
registry.Register(myCsvProvider); // IExportProvider; duplicate ids throw

var result = await registry.ExportAsync(
    new ExportRequest("csv.table", records, Token: null), cancellationToken);
```

### Guard untrusted archives and XML

```csharp
using Cdax.Portability;

var limits = new ImportLimits(maxNestingDepth: 50);
ArchiveGuard.CheckXmlDepth(xmlBytes, limits); // throws ImportLimitException when too deep
```

## Build and test

```
dotnet build Cdax.Portability.slnx -c Release
dotnet test Cdax.Portability.slnx -c Release
```

## Licence

AGPL-3.0-only. Copyright The Bazaar Authors. See `LICENSE`.
