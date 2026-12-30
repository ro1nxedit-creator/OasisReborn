# OasisReborn

A modern rebuild of [OasisBot](https://github.com/Silkroad-Developer-Community/OasisBot) — a Silkroad Online bot — on a new architecture.

> **Status: skeleton.** The solution, CI and an empty Avalonia shell exist. The protocol and the engine are not implemented yet. The proposal lives in [ARCHITECTURE.md](ARCHITECTURE.md).

## Why a rebuild

OasisBot works, but its structure has become hard to change:

- ~105,000 lines of C# in a single WinForms solution, built for x86.
- Global static state everywhere (`Kernel.Bot`, `Kernel.Proxy`, managers as static classes).
- A hand-written UI library (`SDUI`) and WinForms views inside every plugin.
- Plugins loaded by reflection from a folder, sharing one load context.
- A C++ loader using Detours, injected through a `dsound` proxy DLL, hooking Winsock.
- The bot patches the game client's memory from outside the process.
- No unit tests for the core.
- One bot window per account: a second account is a second process.

## Target stack

| Concern        | Today                              | Proposed                                    |
| -------------- | ---------------------------------- | ------------------------------------------- |
| Runtime        | .NET 8 WinForms, x86               | .NET 10 (LTS), Generic Host + DI            |
| UI             | WinForms + custom SDUI submodule   | Avalonia 11 (XAML, MVVM)                    |
| In-game agent  | C++ + Detours, dsound proxy        | C++20 + MinHook, CMake + vcpkg              |
| Agent ↔ core   | out-of-process memory patching     | named pipe IPC                              |
| State          | static `Kernel.*` singletons       | one `BotSession` per character, injected    |
| Events         | hand-written `EventManager`        | `System.Threading.Channels`, typed events   |
| Plugins        | reflection over `Data/`, shared    | contract NuGet package, `AssemblyLoadContext` per plugin |
| Config         | mixed XML/JSON                     | System.Text.Json + JSON schema              |
| Tests & CI     | none for the core                  | xUnit + packet replay, GitHub Actions       |
| Multi-account  | one bot window per account         | one window, a tab per account (`BotSession`) |

## Build

Needs the .NET 10 SDK.

```shell
dotnet build OasisReborn.slnx
dotnet test OasisReborn.slnx
dotnet run --project src/OasisReborn.App
```

## License

AGPL-3.0, same as OasisBot. OasisReborn is a derivative work of OasisBot by
[ngoedde](https://github.com/ngoedde), [SDClowen](https://github.com/myildirimofficial)
and the Silkroad Developer Community.
