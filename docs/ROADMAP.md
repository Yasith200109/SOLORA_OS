# SOLORA OS — Roadmap

## Phase 1 — Foundation

**Implementation and automated validation complete; manual desktop launch and DPI checks remain on the target PC.**

- [x] Define product scope and architecture
- [x] Create WinUI 3 app scaffold
- [x] Add menu bar / desktop / Dock composition
- [x] Add live local clock
- [x] Create platform-independent Core project
- [x] Add versioned JSON preferences model and atomic persistence
- [x] Add malformed-settings recovery
- [x] Add best-effort local logging and log rotation
- [x] Add automated preferences unit tests
- [x] Add Windows GitHub Actions restore/build/test workflow
- [x] Verify Windows CI is green using .NET 10.0.405 (0 warnings, 0 errors; 4/4 tests passed)
- [ ] Launch manually on Windows 11 and complete display-scaling checks

**Exit criteria:** CI build and tests pass; the app launches reliably as a normal Windows application, renders the shell layout, and closes without changing Windows shell configuration.

## Phase 2 — Desktop experience

- Real menu bar with clock and status items
- Dock app model, pinning and running indicators
- App launch/activation integration
- Wallpaper and appearance settings
- Multi-monitor and DPI-aware placement

## Phase 3 — Productivity and system panels

- Spotlight-style app search
- Control Center
- Notifications panel
- Clipboard history with exclusions and clear controls
- Keyboard shortcut manager

## Phase 4 — Finder and built-in apps

- File browser
- Settings app
- Notes and calculator
- Widgets framework

## Phase 5 — Advanced Windows integration

- Optional startup integration
- Window enumeration and management
- Better taskbar coexistence/hide modes
- Accessibility and reduced-motion support
- Recovery/diagnostics utility

## Phase 6 — Release engineering

- Installer and uninstaller
- Signed builds
- Update channel
- Crash diagnostics (opt-in)
- Performance, security and compatibility testing

## Non-goals for early versions

- Replacing Explorer or Winlogon
- Kernel drivers or system services
- Modifying Windows system files
- Copying proprietary third-party source code or assets

**Developed by Yasith Dissanayake.**
