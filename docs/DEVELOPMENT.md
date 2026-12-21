# Development Setup

## Windows prerequisites

1. Windows 11 x64.
2. Visual Studio 2022 or later.
3. Workloads/components:
   - .NET desktop development
   - WinUI application development
   - Windows 11 SDK
4. .NET 10 SDK.
5. Git.
6. Windows App SDK runtime 2.7.2 for unpackaged app execution, unless deployed with the matching runtime.

## Verify the environment

```powershell
dotnet --info
dotnet --list-sdks
git --version
```

## Clone, restore, build and test

```powershell
git clone https://github.com/Yasith200109/SOLORA_OS.git
cd SOLORA_OS

dotnet restore .\SOLORA.sln
dotnet build .\SOLORA.sln --configuration Release -p:Platform=x64
dotnet test .\SOLORA.sln --configuration Release --no-build -p:Platform=x64
```

Run the app from Visual Studio (F5), or:

```powershell
dotnet run --project .\src\Solora.App\Solora.App.csproj --configuration Debug -p:Platform=x64
```

## Phase 1 implementation notes

- The application project owns the WinUI lifecycle and desktop window.
- The Core project contains platform-independent preference models and JSON persistence.
- The Core.Tests project verifies the settings store without starting WinUI.
- Preferences are written to %LOCALAPPDATA%\SOLORA\settings.json.
- Logs are written to %LOCALAPPDATA%\SOLORA\Logs\solora.log; the active log is rotated after it exceeds approximately 1 MB.
- Malformed settings files are preserved with a .corrupt-<timestamp> suffix, and default preferences are used.

## First manual Windows validation

- [x] Windows CI build and test job is green (.NET 10.0.405; 0 warnings; 0 errors; 4 tests passed).
- [ ] Main window opens and closes normally.
- [ ] Menu bar, desktop canvas and Dock render at 100%, 125%, 150% and 200% scaling.
- [ ] Clock updates while the app is open.
- [x] Core preferences save/load and malformed-file recovery passed automated tests.
- [ ] Logs are written locally and rotate after the size limit.
- [ ] Window can be moved between monitors.
- [ ] No Explorer or registry shell settings are modified.
- [ ] App exits cleanly.

If the Windows App SDK runtime is not present, install the matching runtime from Microsoft's official Windows App SDK downloads page.

**Developed by Yasith Dissanayake.**
