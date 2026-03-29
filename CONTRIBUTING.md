# Contributing to LayReX CLI

Thank you for helping improve the LayReX command-line toolkit.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- A checkout of [LayReX](https://github.com/OniuUI/LayReX) next to this repository (or adjust project references to NuGet packages), so `../LayeredChat` resolves when building from the default monorepo layout.

## Build

```bash
dotnet build LayReX.CLI.sln -c Release
```

Optional: install [just](https://github.com/casey/just) and run `just build` from the repository root.

## Pull requests

- Keep changes focused; match existing C# style and nullable reference types.
- Add or adjust behavior in the smallest folder (`Bundles`, `Stack`, etc.) that owns the concern.
- If you change user-visible commands, update `README.md` and the help text in `App/CommandLineApp.cs`.

## Code of conduct

Be respectful and professional. For larger design changes, open an issue in this repository or in [LayReX](https://github.com/OniuUI/LayReX) first so API shapes stay consistent across the CLI and `LayeredChat.Core`.
