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

## Verify the environment

```powershell
dotnet --info
dotnet --list-sdks
git --version
```

## Build and run

```powershell
git clone https://github.com/Yasith200109/SOLORA_OS.git
cd SOLORA_OS
dotnet restore .\SOLORA.sln
dotnet build .\SOLORA.sln -c Debug
dotnet run --project .\src\Solora.App\Solora.App.csproj
```

If the Windows App SDK runtime is not present, use the Visual Studio deployment/debug profile or install the matching runtime from Microsoft's official Windows App SDK downloads page.

## First validation checklist

- [ ] Build succeeds on Windows 11.
- [ ] Main window opens and closes normally.
- [ ] Menu bar, desktop canvas and Dock render at 100%, 125%, 150% and 200% scaling.
- [ ] Window can be moved between monitors.
- [ ] No Explorer or registry shell settings are modified.
- [ ] App exits cleanly.

**Developed by Yasith Dissanayake.**
