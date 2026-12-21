# SOLORA OS

![Windows CI](https://github.com/Yasith200109/SOLORA_OS/actions/workflows/windows-ci.yml/badge.svg)

**A new desktop experience for Windows.**

SOLORA is an independent, modern desktop shell for Windows 11. This repository is a clean-room implementation: no WacOS source code or assets are copied.

**Developed by Yasith Dissanayake.**

## Phase 1 — Foundation

The Phase 1 implementation includes:

- [x] Solution structure with separate app, core and test projects
- [x] WinUI 3 desktop application scaffold
- [x] Initial menu bar, desktop surface and Dock composition
- [x] Live local clock in the menu bar
- [x] Local JSON preferences store with atomic writes
- [x] Recovery path for malformed settings files
- [x] Best-effort local application logging and basic log rotation
- [x] Unit tests for preferences defaults, round-trip persistence and malformed-file recovery
- [x] Windows GitHub Actions workflow for restore, build and test
- [x] Confirm Windows CI is green on .NET 10.0.405 (0 warnings, 0 errors; 4/4 tests passed)
- [ ] Launch the app manually on the target Windows 11 PC and check display scaling

The implementation and automated validation are complete. One manual launch and display-scaling check on a real Windows 11 desktop remains before Phase 1 is fully accepted.

## Technology baseline

- C# / .NET 10 LTS
- WinUI 3 / Windows App SDK 2.7.2
- Windows SDK + Win32 interop for OS integration
- MVVM-oriented modular architecture
- JSON for initial preferences; SQLite when persistent data is introduced
- MSTest for core unit tests
- GitHub Actions on a Windows runner

## Requirements

- Windows 11 x64
- Visual Studio 2022 or later with **.NET desktop development** and **WinUI application development** components
- .NET 10 SDK
- Windows 11 SDK
- Windows App SDK runtime 2.7.2 for unpackaged app execution (unless deployed with the matching runtime)

## Build

Open SOLORA.sln in Visual Studio and build the Solora.App project using the x64 platform.

Or from a Windows Developer PowerShell:

```powershell
dotnet restore .\SOLORA.sln
dotnet build .\SOLORA.sln --configuration Release -p:Platform=x64
dotnet test .\SOLORA.sln --configuration Release --no-build -p:Platform=x64
```

Run the app from Visual Studio (F5), or:

```powershell
dotnet run --project .\src\Solora.App\Solora.App.csproj --configuration Debug -p:Platform=x64
```

The Windows CI workflow performs restore, Release build and automated tests on every push or pull request targeting main.

## Local data and logs

SOLORA keeps initial preferences and logs in the current user's local profile:

- Preferences: %LOCALAPPDATA%\SOLORA\settings.json
- Logs: %LOCALAPPDATA%\SOLORA\Logs\solora.log
- Rotated log: %LOCALAPPDATA%\SOLORA\Logs\solora.log.1

The logger is best-effort and must not prevent startup. It does not intentionally record file names, clipboard contents or other personal content.

## Safety

SOLORA initially runs as a normal desktop application. It does **not** replace Explorer, modify Winlogon, install drivers/services, or change the Windows shell. Shell replacement is a later, opt-in milestone with recovery tooling and explicit user confirmation.

## Repository layout

```text
SOLORA_OS/
├─ .github/
│  └─ workflows/
│     └─ windows-ci.yml
├─ docs/
│  ├─ ARCHITECTURE.md
│  ├─ DEVELOPMENT.md
│  └─ ROADMAP.md
├─ src/
│  ├─ Solora.App/
│  └─ Solora.Core/
├─ tests/
│  └─ Solora.Core.Tests/
├─ .editorconfig
├─ .gitignore
└─ SOLORA.sln
```
