# Module.Portability

Import and export library for Bazaar-family programs: canonical JSON, bundle manifests and signing, archive and XML guards, import limits, secret scanning, staging, and the import target contracts.

Status: first slice extracted from Bazaar (design doc 85, section 3d). Providers (GC, Vault and Kanban targets, the Argon2id cipher, the mapping importers) stay in the consuming program.

Projects:
- `src/Cdax.Portability`: the library (namespace `Cdax.Portability`).
- `tests/Cdax.Portability.Tests`: xUnit v3 tests.

Build and test: `dotnet test Cdax.Portability.slnx -c Release`.

Licence: AGPL-3.0-only, copyright The Bazaar Authors.
