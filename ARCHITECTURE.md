# OasisReborn — architecture

## 1. What OasisBot was

| Part | What it is |
| --- | --- |
| `Application/OasisBot` | .NET 8 WinForms app, **x86**, entry point |
| `Library/RSBot.Core` | ~40k lines: protocol (Blowfish handshake, packet reader/writer, packet handlers), objects, managers, event bus |
| `Library/RSBot.Loader.Library` | C++ x86 DLL with Detours, injected into the game client through a `dsound` proxy export; hooks Winsock `bind`/`connect` and redirects the game to the local proxy |
| `Library/RSBot.NavMeshApi` | hand-written navigation mesh for pathfinding |
| `Plugins/*` | 14 plugins, each with its own WinForms views |
| `Botbases/*` | 4 botbases (Training, Lure, Trade, Alchemy) |
| `SDUI` | submodule: custom UI control library |
| `Dependencies/Languages`, `Dependencies/Scripts` | translations and townloop scripts |

Flow: game client → local TCP proxy (the bot) → game gateway/agent. The old bot
also read and patched the client's memory from outside the process, and in
*clientless* mode speaks the protocol by itself with no game client at all.

## 2. The shape that was built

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
                               │ in-process (same process)
                               ▼
                ┌──────────────────────────────┐
                │  UI (Avalonia 11, MVVM)      │
                └──────────────────────────────┘
```

- The **agent** is the only 32-bit native piece. It redirects the client's
  socket and exposes memory read/write over the pipe. Everything else runs in
  the 64-bit bot process.
- The **core** owns the proxy, the protocol, the bot engine and the plugins. It
  can run headless (clientless mode).
- The **UI** is the Avalonia app; it binds to the session and the plugin
  managers. Plugins contribute view models, not windows.

## 3. The agent

`agent/` — C++20, CMake, Win32 only (the build refuses a 64-bit configuration).

- `src/hook.cpp` — MinHook detour on `ws2_32!connect`: an IPv4 connect to the
  gateway is rewritten to `127.0.0.1:$OASISREBORN_PROXY_PORT`.
- `src/pipe.cpp` — named pipe server `\\.\pipe\OasisReborn.Agent.<pid>`.
  Commands: `PING = 1`, `READ_MEMORY = 2`, `WRITE_MEMORY = 3`. Request: `uint32
  command` + arguments; reply: `uint32 status`, `uint32 size`, then the data
  (at most 64 KB). Addresses are checked with `VirtualQuery` before a read or
  a write.
- `src/dllmain.cpp` — starts the pipe and installs the hook on load.

The bot side:

- `Core/Agent/AgentClient.cs` — the pipe client: `Ping()`, `ReadMemory()`,
  `WriteMemory()`.
- `Core/Components/GameClientLauncher.cs` — starts the client with
  `OASISREBORN_PROXY_PORT` in its environment, injects `OasisRebornAgent.dll`
  (`OpenProcess` → `VirtualAllocEx` → `WriteProcessMemory` →
  `CreateRemoteThread` on `LoadLibraryW`), then calls
  `Proxy.AttachAgent(processId)`.
- `Network/Proxy.cs` — `Agent` (the attached `AgentClient`), `AttachAgent()`,
  `DetachAgent()`; `Shutdown()` detaches.

## 4. One session per account

`BotSession` (`Core/Sessions`) is the unit of state. It owns:

- `Proxy`, `PacketManager` (its handlers, hooks and pending callbacks);
- the managers: `SpawnManager`, `SkillManager`, `ShoppingManager`,
  `ScriptManager`, `AlchemyManager`, `PickupManager`, `CommandManager`;
- `ReferenceManager` (the loaded game data), `Player`, `Party`,
  `SelectedEntity`, `AcceptanceRequest`, `JoinedServer`, `Port`, `Name`, `State`;
- the bot loop (`Bot`) and the botbase (`IBotbase`) it drives.

`SessionManager` keeps the sessions and the current one (`Current`). Switching
tabs only changes `Current`; every session keeps running.

The port removed the old static `Game` facade: packet handlers and hooks take
the session as a parameter (`IPacketHandler.Invoke(BotSession session, Packet
packet)`), managers and objects (spawned entities, items, party, quests…) carry
their own `Session`, and the script commands, command executors, statistics
calculators, protection handlers, botbase bundles and Python API modules all
receive the session they belong to.

Two values are deliberately shared by every session because they describe the
installation, not an account:

- `ClientVersion.ClientType` — the Silkroad client version (from the settings);
- `ReferenceManager.Current` — the loaded game data.

## 5. Startup

`Engine/Startup.Initialize()` is the whole startup sequence:

1. `GlobalConfig.Load()`; take the current session and set its client version.
2. `BuiltInHandlers.Register(session.Packets)` and `RegisterHooks(...)`.
3. Initialize `ClientlessManager`, `SkillManager`, `ShoppingManager`,
   `ScriptManager`, `CommandManager`.
4. `Kernel.Bot.Session = session`; create the four botbases, give each its
   session and call `Register()`; pick the botbase named in
   `GlobalConfig.Profile.Bot.BotbaseName` and hand it to `Kernel.Bot`.
5. `ClientManager.Launcher = new GameClientLauncher()`.
6. `InitializePlugins()` — every `IPlugin` in the engine assembly gets
   `Initialize()` (each plugin wires its own session).
7. Open `media.pk2` / `data.pk2`, then `ReferenceManager.Load()`.

It returns `false` when no Silkroad directory is configured; the handlers and
managers are registered either way.

## 6. The UI

Avalonia 11 + CommunityToolkit.Mvvm. One window: a tab per session, a sidebar
with 20 pages, and a status card for the selected session.

Pages: Training, Lure, Trade, Alchemy, Skills, Inventory, Party, Settings, Log,
Accounts, Chat, Statistics, Quests, Skills (plugin), Inventory (plugin), Party
(plugin), Servers, Command Center, Map, Python. `MainWindowViewModel` refreshes
the open page every 500 ms.

The plugin pages talk to the plugin managers directly: `ChatViewSink` (chat
messages), `CalculatorRegistry` (statistics), `QuestPlugin` (quests),
`SkillsPlugin` (skills), `InventoryPlugin` (inventory), `PartyPlugin` (party),
`ServerInfoManager` (servers), `CommandManager` (commands), `SpawnManager`
(map), `PythonPlugin` (Python plugins).

## 7. Technology choices

| Concern | Choice | Why |
| --- | --- | --- |
| Runtime | .NET 10 LTS | supported to Nov 2028; async everywhere; single-file publish |
| UI | Avalonia 11 (XAML + MVVM, CommunityToolkit.Mvvm) | modern, themeable, runs on Linux for development; no custom control library to maintain |
| Agent | C++20, MinHook, CMake | must be x86 native; MinHook is small and maintained; CMake builds on CI |
| IPC | named pipes, binary messages | no elevation needed, no port conflicts, typed messages |
| Config | `System.Text.Json` | one format; global and per-character profiles |
| Events | `EventManager` (ported) | the ported engine and plugins already speak it |
| Plugins | in-process `IPlugin` implementations, initialized by the engine | simple; the Python host is a separate project (pythonnet) |
| Tests | xUnit (53 core + 28 app) | CI builds and tests every push |
| CI | GitHub Actions: `dotnet restore/build/test` + a Windows job that builds the agent | build, test, agent |

Considered and rejected: a full Rust rewrite with a Tauri UI (the protocol and
object knowledge is the asset, and porting it is the risk), Go for the proxy,
Python for the core.

## 8. Solution layout

```
src/
  OasisReborn.Core/        protocol, packets, crypto, models, proxy, session, managers, agent client
  OasisReborn.Engine/      botbases, plugins, Startup
  OasisReborn.Contracts/   shared contracts
  OasisReborn.FileSystem/  PK2 archive reader (ported)
  OasisReborn.NavMeshApi/  navigation mesh (ported)
  OasisReborn.App/         Avalonia UI
plugins/
  OasisReborn.Plugins.Python/  Python host (pythonnet) + API modules
agent/                     C++20 x86: socket hook + named pipe
tests/
  OasisReborn.Core.Tests/  53 tests
  OasisReborn.App.Tests/   28 tests
```

## 9. What stays the same

- The wire protocol and the supported client versions.
- The protocol tables: opcodes, packet structures, object definitions.
- The navigation mesh algorithm and the townloop scripts.
- The translation files.

## 10. Not done yet

- No run against a real game client on Windows.
- Creating a new session from the UI (the `+` button only opens the accounts
  page).
- The game data files (Languages, Scripts), the app icon, the Python runtime
  download script and the Python GUI host (a null host for now).
- A release workflow.

## 11. Out of scope

- Anti-cheat bypass code. The rebuild is built around the protocol, the proxy
  and the navigation — not around defeating client protection.
