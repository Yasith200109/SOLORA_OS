# SOLORA OS — Technical Architecture

## Product goal

Create a polished, macOS-inspired desktop experience for Windows 11 while remaining a native Windows application. SOLORA is an independent clean-room project.

## Architectural decisions

| Area | Decision | Reason |
|---|---|---|
| Language | C# | Strong Windows ecosystem, tooling and interop |
| Runtime | .NET 10 LTS | Supported LTS baseline |
| UI | WinUI 3 | Native Windows desktop UI framework |
| Platform APIs | Windows SDK / Win32 / WinRT | Native integration without coupling all UI code to P/Invoke |
| Pattern | MVVM + feature modules | Testable state and isolated features |
| Preferences | Versioned JSON initially | Simple, human-readable local settings |
| Local data | SQLite when needed | Durable searchable data for clipboard/history/index |
| Packaging | MSIX or signed bootstrapper | Controlled install/update lifecycle |
| CI | GitHub Actions on Windows runner | Reproducible Windows builds and tests |

## High-level layers

```text
┌───────────────────────────────────────────────────────────┐
│                    SOLORA Presentation                     │
│ Menu Bar │ Dock │ Desktop │ Panels │ Finder │ Settings    │
├───────────────────────────────────────────────────────────┤
│                 Application / ViewModels                  │
│ Commands │ State │ Navigation │ Preferences │ Events      │
├───────────────────────────────────────────────────────────┤
│                       SOLORA Core                          │
│ Preference models │ JSON persistence │ Shared contracts   │
├───────────────────────────────────────────────────────────┤
│                    Feature Services                       │
│ Search │ Clipboard │ Notifications │ Window Manager       │
│ App Launcher │ Control Center │ File Browser │ Themes     │
├───────────────────────────────────────────────────────────┤
│                   Windows Platform                        │
│ WinUI │ Windows App SDK │ Win32 │ WinRT │ Shell APIs       │
└───────────────────────────────────────────────────────────┘
```

## Solution projects

- Solora.App: app lifecycle, WinUI window, presentation and Windows-specific services.
- Solora.Core: platform-independent models, preferences persistence and shared contracts.
- Solora.Core.Tests: unit tests for the Core layer.
- Solora.Platform.Windows (planned): Windows-specific APIs, startup integration, shell notifications and window enumeration.
- Solora.Features.* (planned): Dock, MenuBar, Search, ControlCenter, Notifications, Clipboard, Finder and Widgets.

The initial release keeps one deployable app. Additional modules and projects are introduced when their boundaries stabilize.

## Runtime model

1. SOLORA starts as a regular user-mode desktop app.
2. A single process owns the primary desktop window and feature panels.
3. Preferences load from the current user's local application-data folder.
4. Feature services are initialized lazily where practical.
5. UI state is owned by view models and updated on the UI dispatcher.
6. Windows integration is behind interfaces so it can be disabled or mocked.
7. Optional startup launch is user-controlled and reversible.

## Local data and diagnostics

- Preferences: %LOCALAPPDATA%\SOLORA\settings.json.
- Logs: %LOCALAPPDATA%\SOLORA\Logs\solora.log.
- Malformed preferences are moved aside with a timestamped .corrupt- suffix before defaults are used.
- The active log rotates at approximately 1 MB.
- Logging is best-effort; logging failures must not prevent application startup.
- Log entries must not include personal file names, clipboard contents or document content.

## Feature boundaries

### Desktop and shell chrome
- Menu bar: app menu, active app title, status items and clock.
- Dock: pinned apps, running-app indicators, launch and activation.
- Desktop surface: wallpaper, widgets and desktop shortcuts (later).
- Window manager: enumerate, focus, minimize, restore and arrange windows.

### System panels
- Control Center: network/volume/brightness where supported by public APIs.
- Notifications: Windows notification integration and SOLORA-owned notices.
- Search: app indexing first; file/content indexing later.
- Clipboard: history with privacy controls and exclusions.

### Built-in apps
- Finder-like file browser: filesystem browsing using normal user permissions.
- Settings: SOLORA preferences, appearance, startup and accessibility.
- Utilities: calculator, notes and lightweight system tools.

## Design system

- Visual direction: macOS-inspired, not a pixel-perfect copy.
- Layout: top menu bar, spacious desktop canvas, bottom floating Dock.
- Surfaces: layered dark translucent surfaces; fallback to opaque surfaces when composition effects are unavailable.
- Motion: short, interruptible transitions; reduced-motion preference supported.
- Input: mouse, keyboard, touch and accessibility automation.
- Scaling: DPI-aware layout and multi-monitor-aware positioning.
- Branding: original SOLORA icons, naming, sounds and assets only.

## Performance targets (initial engineering goals)

These are goals, not measured results:
- Idle CPU: near-zero when no animation or indexing is active.
- Memory: keep the base shell lean; load feature services on demand.
- Startup: avoid blocking the first visible frame on optional services.
- GPU: effects degrade gracefully on older GPUs and remote sessions.
- No permanent polling loops where event-driven APIs are available.

## Reliability and security

- No administrator privileges for normal operation.
- No drivers or Windows services in the initial product.
- Never overwrite system files or patch Explorer.
- Startup integration must be opt-in and removable.
- Shell replacement, if ever implemented, must include a tested recovery path and explicit confirmation.
- Clipboard and file indexing must be privacy-first, local by default and configurable.
- Log operational errors without collecting personal file contents.

## Testing strategy

- Unit tests for preferences, commands, search ranking and state transitions.
- Integration tests for Windows API adapters.
- UI smoke tests on Windows 11.
- Manual tests: multiple monitors, mixed DPI, sleep/resume, Explorer restart, app crash, reduced motion and low-end GPU.
- Release validation: install, upgrade, rollback and uninstall.

**Developed by Yasith Dissanayake.**
