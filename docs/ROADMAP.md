# SOLORA OS — Roadmap

## Phase 1 — Foundation (current)

- [x] Define product scope and architecture
- [x] Create WinUI 3 app scaffold
- [x] Add initial menu bar / desktop / Dock composition
- [ ] Build and run on Windows 11
- [ ] Add logging, settings persistence and automated tests
- [ ] Confirm baseline memory and idle CPU

**Exit criteria:** app builds on Windows, launches reliably as a normal app, renders the shell layout, and closes without changing Windows shell configuration.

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
