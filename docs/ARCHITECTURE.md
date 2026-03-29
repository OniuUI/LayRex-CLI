# LayReX CLI — architecture

This repository ships a single **.NET 9** console application published as a **global tool** (`layrex`). It sits beside the [LayReX / LayeredChat](https://github.com/OniuUI/LayReX) library: it validates and transports **layer bundles** and talks to the optional **layer registry** (`LayeredChat.ControlPlane` + `LayReX.ControlPlane.Client`).

## Repository layout

| Path | Purpose |
|------|---------|
| `src/LayReX.CLI/` | Tool project (`LayReX.CLI.csproj`, entry point) |
| `src/LayReX.CLI/App/` | Thin argv dispatch (`CommandLineApp`), help text (`CliHelp`) |
| `src/LayReX.CLI/Bootstrap/` | `install` / `update`: NuGet latest `LayReX.CLI` + git shallow clone / pull of LayReX into local app data (`LayReXUpstreamSync`, `NuGetLatestPackageVersion`, `SelfToolCommandHandler`, `LayReXDistributionConstants`) |
| `src/LayReX.CLI/Bundles/` | Validate, zip pack, push bundle stacks to the registry |
| `src/LayReX.CLI/Layers/` | Subcommand routing (`LayerCommandHandler`); bundle CLI (`LayerBundleCli`); registry HTTP CLI (`LayerRegistryCli`); scaffold (`LayerInit`); local `layer.json` display (`LayerLocalCommands`) |
| `src/LayReX.CLI/Stack/` | `stack.json` IO (`StackCommands`); argv parsing (`StackCommandHandler`) |
| `src/LayReX.CLI/Registry/` | Base URL resolution (`RegistryUriHelper`); `registry ping` (`RegistryCommandHandler`); connection hints (`RegistryConnectionHints`) |
| `src/LayReX.CLI/Defaults/` | Resolve bundle root (`stack.json` walk-up, env) and default zip / pull / pin paths |
| `src/LayReX.CLI/Pod/` | `pod` dispatch (`PodCommandHandler`); compose (`PodComposeCommand`); repo root (`LayeredChatRepoLocator`, env / install cache / monorepo / walk-up); hints (`PodRunPrinter`); base URL (`PodUriHelper`); health (`PodStatusCommand`) |
| `docs/` | Architecture (this file), assets for the README |
| `justfile` | Optional [just](https://github.com/casey/just) recipes for build, pack, smoke checks |

## Dependencies

- **LayeredChat.Core** — `LayerStackManifest`, `LayerContribution`, JSON helpers, validation shapes.
- **LayReX.ControlPlane.Client** — HTTP client for `GET/PUT` layer APIs and listing.

Project references use **relative paths** to a sibling `LayeredChat` tree (`../LayeredChat/...`). When this repo is published standalone, maintainers may switch those references to **NuGet** versions of the same packages.

## Command flow

```text
Program.cs
  -> App/CommandLineApp  (top-level command word only)
       -> Bootstrap/SelfToolCommandHandler  (install, update: dotnet tool + LayReXUpstreamSync)
       -> Pod/PodCommandHandler
       -> Registry/RegistryCommandHandler  (ping)
       -> Stack/StackCommandHandler  -> StackCommands
       -> Layers/LayerCommandHandler
            -> LayerBundleCli  (validate, init, pack, push, show) + Bundles/* + LayerInit + LayerLocalCommands
            -> LayerRegistryCli  (list, versions, pull) + LayReX.ControlPlane.Client
       -> Defaults/*  (bundle path, default zip / pull / pin targets; used from handlers)
       -> Registry/RegistryUriHelper  (-s / env / default URL)
```

No business domains (tenants, prompts, connectors with secrets) live in this tool: it manipulates **files** and **registry HTTP** only.

## Extension guidelines

- Add a **handler** next to the concern (`Pod/`, `Stack/`, `Layers/`, `Registry/`) and wire it from `CommandLineApp` with one branch; keep `App/` limited to dispatch and help.
- Prefer reusing **LayeredChat.Core** types for JSON so the CLI stays aligned with [LAYER_PACKAGE_FORMAT.md](https://github.com/OniuUI/LayReX/blob/main/docs/LAYER_PACKAGE_FORMAT.md) in the main repo.
- Registry API changes should be mirrored in **LayReX.ControlPlane.Client** first, then thin wrappers here.

## Build and distribution

- `dotnet build` / `dotnet pack` on `src/LayReX.CLI/LayReX.CLI.csproj` produces the **LayReX.CLI** NuGet package (tool).
- CI (when added) should build on **Windows, Linux, and macOS**; the tool is framework-dependent and requires the **.NET 9 runtime** on the machine where `layrex` is installed.
