# OasisReborn — architecture proposal

## 1. What OasisBot is today

| Part | What it is |
| --- | --- |
| `Application/OasisBot` | .NET 8 WinForms app, **x86**, entry point |
| `Library/RSBot.Core` | ~40k lines: protocol (Blowfish handshake, packet reader/writer, 97 packet handlers), objects, managers, event bus |
| `Library/RSBot.Loader.Library` | C++ x86 DLL with Detours, injected into the game client through a `dsound` proxy export; hooks Winsock `bind`/`connect` and redirects the game to `127.0.0.1:1500` |
| `Library/RSBot.NavMeshApi` | hand-written navigation mesh for pathfinding |
| `Library/RSBot.XigncodeHost` | helper that satisfies the client's anti-cheat check |
| `Plugins/*` | 14 plugins, each with its own WinForms views |
| `Botbases/*` | 4 botbases (Training, Lure, Trade, Alchemy) |
| `SDUI` | submodule: custom UI control library |
| `Dependencies/Languages`, `Dependencies/Scripts` | translations and townloop scripts |

Flow today: game client → local TCP proxy (the bot) → game gateway/agent.
The bot also reads and patches the client's memory from outside the process
(`OpenProcess` + `WriteProcessMemory`), and in *clientless* mode speaks the
protocol by itself with no game client at all.

## 2. Problems to solve

1. **Global static state** — `Kernel.Bot`, `Kernel.Proxy`, static managers. One
   bot per process, hard to test, hidden coupling.
2. **UI tied to logic** — plugins ship WinForms views; the core references the UI.
3. **Hand-rolled UI library** — SDUI is a maintenance burden nobody wants.
4. **Plugin loading** — reflection scan of `Data/`, one shared load context, no
   isolation, no unload, no versioning.
5. **x86 everywhere** — the 32-bit address space is a real ceiling, and it is
   only needed by the in-process part.
6. **Out-of-process memory patching** — fragile, needs elevation, breaks on
   client updates.
7. **No tests** — the protocol code is the most valuable asset and has none.
8. **One bot per process** — a second account means a second window and a
   second copy of every setting.

## 3. Target shape

```
                ┌──────────────────────────────┐
   game client  │  Agent (C++20, x86, in-proc) │
   + Agent DLL  │  socket redirect + memory    │
                │  read/write bridge           │
                └──────────────┬───────────────┘
                               │ named pipe (typed messages)
                               ▼
                ┌──────────────────────────────┐      TCP      ┌────────────┐
                │  Core (.NET 10, 64-bit)      │◄─────────────►│ game       │
                │  proxy · protocol · engine   │               │ servers    │
                └──────────────┬───────────────┘               └────────────┘
                               │ in-process API / local channel
                               ▼
                ┌──────────────────────────────┐
                │  UI (Avalonia 11, MVVM)      │
                └──────────────────────────────┘
```

- The **agent** is the only 32-bit native piece. It is small: redirect the
  client's socket, and expose memory read/write over the pipe. Everything else
  moves out of the client process.
- The **core** is a normal 64-bit .NET library. It owns the proxy, the protocol,
  the bot engine and the plugin host. It can run headless (clientless mode).
- The **UI** is a separate Avalonia app that talks to the core through view
  models / a local channel. Plugins contribute view models, not windows.
- **Clientless mode** needs no agent at all.

## 4. Multi-account: one window, tabs

One application window hosts every account. A tab strip runs across the top,
one tab per account/character, and switching tabs does not stop anything —
every session keeps running in the background.

- **One `BotSession` per tab.** A session owns its proxy, connection, packet
  queue, botbase, config profile and log sink. Only the UI shell and the
  plugin host are shared.
- **Tab label** — character name, level and a status dot: green = running,
  amber = connecting or paused, grey = stopped, red = error.
- **Add an account** — a `+` button opens a small sheet: profile, account,
  character, and whether to launch the game client or run clientless.
- **Tab menu** — start, stop, reconnect, duplicate the settings into a new
  tab, close.
- **Isolation** — a disconnect or a crash in one session stays in its tab; the
  other sessions keep running.
- **Log** — each session has its own sink; the log panel follows the active
  tab and can show all sessions.
- **Limits** — a client-attached session needs its own game client process and
  its own local proxy port; a clientless session needs neither. The session
  count is bounded by memory and by the game's own multi-client limit.

## 5. Technology choices

| Concern | Choice | Why |
| --- | --- | --- |
| Runtime | .NET 10 LTS | supported to Nov 2028; async everywhere; single-file publish |
| Composition | `Microsoft.Extensions.Hosting` + DI | one place to wire services; no static `Kernel` |
| UI | Avalonia 11 (XAML + MVVM, CommunityToolkit.Mvvm) | modern, themeable, runs on Linux for development; no custom control library to maintain |
| Agent | C++20, MinHook, CMake + vcpkg | must be x86 native; MinHook is small and maintained; CMake builds on CI |
| IPC | named pipes, length-prefixed JSON or MessagePack | no elevation needed, no port conflicts, typed messages |
| Events | `System.Threading.Channels` + typed records | backpressure, async, no locks |
| Config | `System.Text.Json` + JSON Schema | one format, validated on load |
| Plugins | `OasisReborn.Contracts` NuGet package + `AssemblyLoadContext` per plugin + `plugin.json` manifest | isolation, unload, versioned contract |
| Logging | Serilog (structured, per-session sinks) | already structured in the old Log plugin |
| Tests | xUnit + recorded packet fixtures | replay real traffic against the parser |
| CI | GitHub Actions (public repo → free minutes) | build, test, package the agent |

Considered and rejected:

- **Full Rust rewrite** (+ Tauri UI): excellent for the agent, but porting
  105k lines of protocol and object knowledge is a large risk with no payoff.
- **Go for the proxy**: fine for TCP, weak for x86 in-process work.
- **Python**: no.

## 6. Solution layout

```
src/
  OasisReborn.Core/        protocol, packets, crypto, models, proxy
  OasisReborn.Engine/      bot state machine, managers, navigation, scripts
  OasisReborn.Contracts/   plugin interfaces (published as NuGet)
  OasisReborn.FileSystem/  PK2 archive reader (ported from RSBot.FileSystem)
  OasisReborn.NavMeshApi/  navigation mesh (ported from RSBot.NavMeshApi)
  OasisReborn.App/         Avalonia UI + Generic Host
  OasisReborn.Agent/       C++20 x86 (CMake)
plugins/
  OasisReborn.Plugin.*     one project per plugin
tests/
  OasisReborn.Core.Tests/  packet replay fixtures
docs/
```

## 7. Migration phases

0. **Skeleton** — solution, CI, license, docs. No behaviour.
1. **Protocol core** — port crypto, packet reader/writer, handlers from
   `RSBot.Core.Network`; add packet replay tests. This is the biggest asset and
   the first thing worth having.
2. **Agent + IPC** — C++ agent, named pipe contract, memory bridge.
3. **Engine** — botbase state machine, navigation (port the NavMesh code),
   script runner.
4. **Plugins + UI** — contract package, plugin host, Avalonia shell, then port
   plugins one at a time.

## 8. What stays the same

- The wire protocol and the supported client versions.
- The protocol tables: opcodes, packet structures, object definitions.
- The navigation mesh algorithm and the townloop scripts.
- The translation files.

## 9. Out of scope for now

- Anti-cheat bypass code. The rebuild is designed around the protocol, the
  proxy and the navigation — not around defeating client protection.
