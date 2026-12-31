# OasisReborn

A modern rebuild of [OasisBot](https://github.com/Silkroad-Developer-Community/OasisBot) — a Silkroad Online bot — on a new architecture.

> **Status: working build.** The protocol, the engine, the agent, the Avalonia UI and the tests are ported and run in CI. The bot has not been run against a real game client yet.

## What is in the repo

| Path | What it is |
| --- | --- |
| `src/OasisReborn.Core` | protocol (packets, Blowfish handshake, 94 packet handlers + 6 hooks), proxy, per-session state (`BotSession`), managers (spawn, skill, shopping, script, alchemy, pickup, command), reference data (items, skills, quests, shops…) |
| `src/OasisReborn.Engine` | 4 botbases (Training, Lure, Trade, Alchemy), 13 plugins (Chat, CommandCenter, Inventory, Items, Log, Map, Party, Protection, Quest, Skills, Statistics, General, ServerInfo) and `Startup.Initialize()` |
| `src/OasisReborn.App` | Avalonia 11 UI: session tabs, sidebar, 20 pages |
| `plugins/OasisReborn.Plugins.Python` | Python plugin host (pythonnet) |
| `src/OasisReborn.FileSystem` | PK2 archive reader (ported) |
| `src/OasisReborn.NavMeshApi` | navigation mesh (ported) |
| `src/OasisReborn.Contracts` | shared contracts |
| `agent/` | the 32-bit C++ agent: socket redirect (MinHook) + named pipe memory bridge |
| `tests/` | xUnit: 53 core tests + 28 app tests |

## How it fits together

- The **agent** (`agent/`, C++20, x86) is injected into the game client by the launcher. It redirects the client's `connect()` to the local proxy (`OASISREBORN_PROXY_PORT`) and serves the named pipe `\\.\pipe\OasisReborn.Agent.<pid>` (ping, read and write memory).
- The **core** (.NET 10, 64-bit) listens for the client, connects to the gateway and then to the agent server, and routes every packet through the session's `PacketManager`. Handlers receive their `BotSession` explicitly.
- **One `BotSession` per account**: its own proxy, packet manager, managers, reference data, script runner and botbase. The UI shows one tab per session.
- The **UI** (Avalonia + CommunityToolkit.Mvvm) binds to the session and to the plugin managers. Plugins contribute view models, not windows.

## Build

Needs the .NET 10 SDK (plus CMake and MSVC for the agent).

```shell
dotnet build OasisReborn.slnx
dotnet test OasisReborn.slnx
dotnet run --project src/OasisReborn.App
```

The agent is Win32 only:

```shell
cmake -S agent -B agent/build -A Win32
cmake --build agent/build --config Release
```

Copy `OasisRebornAgent.dll` next to the app executable.

The Python plugin needs a Python runtime; the script downloads the embeddable 64-bit one into
`Data\Python\PyRuntime`:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\download_python.ps1
```

## Update

A build is published as the `latest` GitHub release (prerelease): `manifest.json`, the full
`OasisReborn-win-x64.zip` and `OasisReborn-update.zip` (only the files that changed since the
previous build).

Next to `OasisReborn.App.exe` there is `update.ps1`; run it from the install folder:

```powershell
powershell -ExecutionPolicy Bypass -File update.ps1
```

It compares the local `manifest.json` with the latest one and downloads only `OasisReborn-update.zip`
when the installed build is the previous one; otherwise it downloads the full zip. The `User` folder
(settings, accounts) is never touched.

The app does the same itself: the **التحديث** (Update) page has **بحث عن تحديث** (check) and
**تحديث وإعادة تشغيل** (update and restart). It downloads the package next to the exe, then a helper
script waits for the app to exit, applies it and starts the app again.

## Pages

Sidebar, in order: Training, Lure, Trade, Alchemy, Skills, Inventory, Party, Settings, Log, Accounts, Chat, Statistics, Quests, Skills (plugin), Inventory (plugin), Party (plugin), Servers, Command Center, Map, Python.

## What is not done yet

- No run against a real game client on Windows yet.
- The `+` button opens the accounts page but does not create a new session tab.
- Game data files (Languages, Scripts) and the app icon are not in the repo.
- The Python GUI host is a null host (no Python GUI API yet).
- No release workflow — CI only builds and tests.

## License

AGPL-3.0, same as OasisBot. OasisReborn is a derivative work of OasisBot by
[ngoedde](https://github.com/ngoedde), [SDClowen](https://github.com/myildirimofficial)
and the Silkroad Developer Community.
