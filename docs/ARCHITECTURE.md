# LayReX CLI — architecture

This repository ships a single **.NET 9** console application published as a **global tool** (`layrex`). It sits beside the [LayReX / LayeredChat](https://github.com/OniuUI/LayReX) library: it validates and transports **layer bundles** and talks to the optional **layer registry** (`LayeredChat.ControlPlane` + `LayReX.ControlPlane.Client`).

## Repository layout

| Path | Purpose |
|------|---------|
| `src/LayReX.CLI/` | Tool project (`LayReX.CLI.csproj`, entry point) |
| `src/LayReX.CLI/App/` | Command routing, help text, orchestration of subcommands |
| `src/LayReX.CLI/Bundles/` | Validate, zip pack, push bundle stacks to the registry |
| `src/LayReX.CLI/Layers/` | Scaffold new layers; show local `layer.json` |
| `src/LayReX.CLI/Stack/` | Read and export `stack.json` for a bundle directory |
| `src/LayReX.CLI/Registry/` | Resolve registry base URL (`-s` / env / default `http://localhost:5050/`) |
| `src/LayReX.CLI/Defaults/` | Resolve bundle root (`stack.json` walk-up, env) and default zip / pull / pin paths |
| `src/LayReX.CLI/Pod/` | Version-host hints (`pod run`), base URL resolution (`PodUriHelper`), `GET /health` (`pod status`) |
| `docs/` | Architecture (this file), assets for the README |
| `justfile` | Optional [just](https://github.com/casey/just) recipes for build, pack, smoke checks |

## Dependencies

- **LayeredChat.Core** — `LayerStackManifest`, `LayerContribution`, JSON helpers, validation shapes.
- **LayReX.ControlPlane.Client** — HTTP client for `GET/PUT` layer APIs and listing.

Project references use **relative paths** to a sibling `LayeredChat` tree (`../LayeredChat/...`). When this repo is published standalone, maintainers may switch those references to **NuGet** versions of the same packages.

## Command flow

```text
Program.cs
  -> App/CommandLineApp.Parse and dispatch
       -> Bundles/*   (validate, pack, push)
       -> Layers/*    (init, show local)
       -> Defaults/*    (bundle path, default zip / pull / pin targets)
       -> Registry/* + ControlPlane client (list, versions, pull, registry ping)
       -> Stack/*     (list, show, pin)
       -> Pod/*       (pod run hints, pod status -> GET /health)
```

No business domains (tenants, prompts, connectors with secrets) live in this tool: it manipulates **files** and **registry HTTP** only.

## Extension guidelines

- Keep new subcommands in **App** with implementation in the folder that matches the concern.
- Prefer reusing **LayeredChat.Core** types for JSON so the CLI stays aligned with [LAYER_PACKAGE_FORMAT.md](https://github.com/OniuUI/LayReX/blob/main/docs/LAYER_PACKAGE_FORMAT.md) in the main repo.
- Registry API changes should be mirrored in **LayReX.ControlPlane.Client** first, then thin wrappers here.

## Build and distribution

- `dotnet build` / `dotnet pack` on `src/LayReX.CLI/LayReX.CLI.csproj` produces the **LayReX.CLI** NuGet package (tool).
- CI (when added) should build on **Windows, Linux, and macOS**; the tool is framework-dependent and requires the **.NET 9 runtime** on the machine where `layrex` is installed.
