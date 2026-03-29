<div align="center">

![LayReX CLI — command-line toolkit for LayeredChat layer bundles](docs/assets/layrex-cli-hero.png)

# LayReX **CLI**

**LayReX CLI** is the official **.NET global tool** for working with [LayReX / LayeredChat](https://github.com/OniuUI/LayReX) **orchestration layer bundles**: validate directory layouts, zip artifacts, push and pull `layer.json` documents from the optional **layer registry**, inspect **stack** files, and get copy-paste hints for the **version-host** container.

*Same versioning story as LayeredChat — files, registry HTTP, no product secrets in the tool.*

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![LayReX](https://img.shields.io/badge/LayReX-Library-181717?logo=github)](https://github.com/OniuUI/LayReX)
[![NuGet LayReX.CLI](https://img.shields.io/badge/NuGet-LayReX.CLI-blue?logo=nuget)](https://www.nuget.org/packages?q=LayReX.CLI)

[Architecture](docs/ARCHITECTURE.md) · [Contributing](CONTRIBUTING.md)

</div>

---

## Why this repository?

| You want to… | LayReX CLI helps by… |
|--------------|----------------------|
| Check a bundle before CI or deploy | `layrex layer validate` (bundle path optional; see defaults below) |
| Ship a bundle as a single file | `layrex layer pack` (default zip name in cwd) |
| Publish layers to your registry | `layrex layer push` (registry defaults to local control plane URL) |
| Discover what is on the registry | `layrex layer list`, `layrex layer versions`, `layrex layer pull` |
| Inspect local stacks | `layrex stack list`, `stack show`, `stack pin` |
| Confirm the registry is up | `layrex registry ping` (same registry default) |
| Install CLI + LayReX sources for pod | `layrex install` — shallow-clones [LayReX](https://github.com/OniuUI/LayReX) under your profile, then installs latest **LayReX.CLI** from NuGet.org (needs **git** + **dotnet** on PATH) |
| Update CLI + LayReX cache | `layrex update` — `dotnet tool update -g LayReX.CLI`, then `git pull` on that cache |
| Run the version pod locally | `layrex pod start` runs `docker compose up -d` from your LayeredChat root; `layrex pod run` still prints manual Docker hints |
| See if the version host is up | `layrex pod status` → `GET /health` (default `http://localhost:8088/`) |

The CLI **does not** embed domain prompts or tenant logic; it manipulates **files** and **HTTP** only. Product behavior stays in your application and in [LayeredChat.Core](https://www.nuget.org/packages/LayeredChat.Core).

### How connectivity works (ports and paths)

This tool is a **thin client**: optional services (layer **registry**, **version host**) are separate processes. Defaults such as `http://localhost:5050/` and `http://localhost:8088/` match typical local `dotnet run` ports from the LayReX repo—they are not a hidden embedded server. Override them with **`-s`** / **`-u`** or **`LAYREX_REGISTRY`**, **`LAYEREDCHAT_VERSION_HOST`**, etc., when your stack runs elsewhere. Commands like **`layrex layer list`** call HTTP APIs; if nothing listens, you get a clear error and a pointer to **`layrex registry ping`**. File-based commands (**validate**, **pack**, **stack**) only need paths on disk.

Bootstrap without a monorepo: **`layrex install`** syncs LayReX from GitHub into a fixed cache (for example `%LOCALAPPDATA%\LayReX\upstream` on Windows) and installs the latest **LayReX.CLI** from NuGet.org. **`layrex update`** updates both the global tool and that cache so **`layrex pod start`** can resolve `deploy/version-pod` without **`LAYEREDCHAT_REPO`**, unless you point the env var at another checkout.

---

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download) (to build, pack, and install the tool)
- On the machine where you **run** `layrex`, the [.NET 9 **runtime**](https://dotnet.microsoft.com/download/dotnet/9.0) must be available (framework-dependent global tools)

**Platforms:** anywhere .NET 9 runs — Windows, Linux, and macOS (x64 and ARM64).

---

## Install

### From NuGet (when published)

```bash
dotnet tool install -g LayReX.CLI
```

Update later:

```bash
dotnet tool update -g LayReX.CLI
```

Ensure `%USERPROFILE%\.dotnet\tools` (Windows) or `~/.dotnet/tools` (macOS/Linux) is on your `PATH` so `layrex` resolves.

### From a local build

From the repository root:

```bash
dotnet pack src/LayReX.CLI/LayReX.CLI.csproj -c Release -o ./artifacts
dotnet tool install -g LayReX.CLI --add-source ./artifacts
```

---

## Optional: [just](https://github.com/casey/just)

If you install **just**, you can use the included `justfile`:

| Recipe | Action |
|--------|--------|
| `just build` | Release build |
| `just pack` | Pack NuGet to `./artifacts` |
| `just validate-example` | Validate the sample bundle in a sibling `../LayeredChat` tree |
| `just run-cli ARGS…` | `dotnet run --project … -- ARGS` |
| `just control-plane` | Run `LayeredChat.ControlPlane` on `http://localhost:5050` (requires `../LayeredChat`) |
| `just clean` | `dotnet clean` |

Run `just` with no arguments to list recipes.

---

## Repository layout

See **[docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)** for the full map. In short:

- `src/LayReX.CLI/` — tool project (`Program.cs`, `LayReX.CLI.csproj`)  
- `src/LayReX.CLI/App/` — argv dispatch (`CommandLineApp`), help (`CliHelp`)  
- `src/LayReX.CLI/Bootstrap/` — `install` / `update` (NuGet tool + GitHub sync for LayReX)  
- `src/LayReX.CLI/Bundles/` — validate, pack, push  
- `src/LayReX.CLI/Layers/` — scaffold and local `layer.json` display  
- `src/LayReX.CLI/Stack/` — `stack.json` helpers  
- `src/LayReX.CLI/Registry/` — base URL resolution  
- `src/LayReX.CLI/Defaults/` — bundle and default artifact paths  
- `src/LayReX.CLI/Pod/` — `pod` handler, compose, hints, pod base URL, health check  
- `docs/` — architecture + README assets  

---

## Environment variables

| Variable | Purpose |
|----------|---------|
| `LAYREX_REGISTRY` or `LAYREX_SERVER` | Registry base URL when `-s` is omitted (overrides the built-in default below) |
| `LAYREX_BUNDLE` or `LAYEREDCHAT_LAYER_BUNDLE_ROOT` | Bundle root when a command omits `<bundlePath>` |
| `LAYREX_VERSION_POD`, `LAYREX_POD`, or `LAYEREDCHAT_VERSION_HOST` | Version host base URL when `pod status` omits `-u` |
| `LAYEREDCHAT_REPO` or `LAYREX_REPO` | Overrides the LayReX root used for `pod start` / `pod stop` (otherwise: `layrex install` cache, monorepo `libs/LayeredChat`, or cwd walk-up) |

---

## Smart defaults (no path spam)

The **version host pod** only serves HTTP; it does not tell your laptop where the bundle folder lives. The CLI still infers most of what you need so day-to-day use is short flags:

| Default | Behavior |
|--------|----------|
| **Registry URL** | If `LAYREX_REGISTRY` / `LAYREX_SERVER` and `-s` are all unset, commands use **`http://localhost:5050/`** (same port as a typical local **LayeredChat.ControlPlane** `dotnet run`). Override with env or `-s` when the registry runs elsewhere. |
| **Version host (pod)** | Start the stack with **`layrex pod start`** (Docker required). Then **`layrex pod status`** calls **`GET /health`**. Default base **`http://localhost:8088/`** matches **`deploy/version-pod/docker-compose.yml`** (host **8088** → container **8080**). Stop with **`layrex pod stop`**. Override URL with **`-u`**, **`LAYREX_VERSION_POD`**, **`LAYREX_POD`**, or **`LAYEREDCHAT_VERSION_HOST`**. |
| **Bundle directory** | If you omit the bundle path: use **`LAYREX_BUNDLE`** or **`LAYEREDCHAT_LAYER_BUNDLE_ROOT`** if set, otherwise walk **up from the current directory** until a **`stack.json`** is found (works from inside `layers/...` or the bundle root). |
| **`layer pack`** | Omit **`-o`** → writes **`<bundleFolderName>.zip`** in the current directory. |
| **`layer pull`** | Omit **`-o`** → writes **`./layers/<layerId>/<version>/layer.json`**. |
| **`stack pin`** | Omit **`-o`** → writes **`stack.pinned.json`** inside the bundle directory. |
| **`layer show`** | **`layrex layer show <layerId> <version>`** uses the resolved bundle; add a path only when you are not under that tree. |

Use explicit paths and **`-s`** when you need something non-standard.

---

## Command reference

```text
layrex install
layrex update
layrex layer validate [<bundlePath>]
layrex layer init -o <dir> --layer-id <id> --version <semver>
layrex layer pack [<bundlePath>] [-o <zipPath>]
layrex layer push [<bundlePath>] [-s <registryBaseUrl>]
layrex layer list [-s <url>]
layrex layer versions <layerId> [-s <url>]
layrex layer pull <layerId> <version> [-o <file>] [-s <url>]
layrex layer show <layerId> <version> [<bundlePath>]
layrex stack list|show [<bundlePath>]
layrex stack pin [<bundlePath>] [-o <file>]
layrex registry ping [-s <url>]
layrex pod start | stop | run
layrex pod status [-u <versionHostBaseUrl>]
```

Bundle format is defined in the main repo: **[LAYER_PACKAGE_FORMAT.md](https://github.com/OniuUI/LayReX/blob/main/docs/LAYER_PACKAGE_FORMAT.md)**.

---

## Building against LayReX

This tree defaults to **project references** to a sibling **`../LayeredChat`** checkout (typical monorepo layout). For a **standalone** clone of **LayReX-CLI** only, either:

- Place [LayReX](https://github.com/OniuUI/LayReX) next to this repo as `../LayeredChat`, or  
- Replace those references with NuGet packages **`LayeredChat.Core`** and **`LayReX.ControlPlane.Client`** at published versions.

---

## Contributing

See **[CONTRIBUTING.md](CONTRIBUTING.md)**. Bug reports and focused PRs are welcome.

---

## License

MIT — see **[LICENSE](LICENSE)**.

---

## Related

- **[LayReX (LayeredChat)](https://github.com/OniuUI/LayReX)** — orchestration library, version host, control plane source  
- **[Layers roadmap](https://github.com/OniuUI/LayReX/blob/main/docs/ROADMAP_LAYERS_AND_CLI.md)** — how layers, CLI, and registry fit together  

