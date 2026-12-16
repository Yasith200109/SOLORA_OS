# SOLORA OS

**A new desktop experience for Windows.**

SOLORA is an independent, modern desktop shell for Windows 11. This repository is a clean-room implementation: no WacOS source code or assets are copied.

**Developed by Yasith Dissanayake.**

## Phase 1 status

- [x] Repository structure and architecture baseline
- [x] WinUI 3 application shell scaffold
- [x] Initial desktop composition: menu bar, desktop surface, Dock
- [x] Engineering principles and safety boundaries documented
- [ ] Build and run on the Windows development machine
- [ ] Add automated tests and CI

## Technology baseline

- C# / .NET 10 LTS
- WinUI 3 / Windows App SDK 2.7.2
- Windows SDK + Win32 interop for OS integration
- MVVM-oriented modular architecture
- JSON for initial preferences; SQLite when persistent data is introduced

## Requirements

- Windows 11 x64
- Visual Studio 2022 or later with **.NET desktop development** and **WinUI application development** components
- .NET 10 SDK
- Windows 11 SDK
- Windows App SDK 2.7.2 NuGet package (restored automatically)

## Build

Open `SOLORA.sln` in Visual Studio and build `Solora.App`.

Or from a Windows Developer PowerShell:

```powershell
dotnet restore .\SOLORA.sln
dotnet build .\SOLORA.sln -c Debug
```

Run the app from Visual Studio (F5), or:

```powershell
dotnet run --project .\src\Solora.App\Solora.App.csproj
```

> Build verification has not been performed in this Linux-based artifact-generation environment. The first validation must be on Windows with the requirements above.

## Safety

SOLORA initially runs as a normal desktop application. It does **not** replace Explorer, modify Winlogon, install drivers/services, or change the Windows shell. Shell replacement is a later, opt-in milestone with recovery tooling and explicit user confirmation.

## Repository layout

```text
SOLORA_OS/
├─ docs/
│  ├─ ARCHITECTURE.md
│  ├─ ROADMAP.md
│  └─ DEVELOPMENT.md
├─ src/
│  └─ Solora.App/
│     ├─ App.xaml
│     ├─ App.xaml.cs
│     ├─ MainWindow.xaml
│     ├─ MainWindow.xaml.cs
│     ├─ app.manifest
│     └─ Solora.App.csproj
├─ .editorconfig
├─ .gitignore
└─ SOLORA.sln
```
