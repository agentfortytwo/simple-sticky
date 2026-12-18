# Sticky42

Very simple sticky notes for Windows 10/11. No account, no cloud, no clutter —
just stickies that stay until you delete them.

## Features

- **New sticky via keyboard shortcut:** `Ctrl + Alt + N` works anywhere in
  Windows, even while the app only runs in the background. The shortcut can be
  changed in the overview.
- **Sticky from selection / clipboard:** Select text anywhere and press
  `Ctrl + Alt + V` to turn it into a sticky; with nothing selected, the
  current clipboard text is used. Your clipboard is left unchanged.
- **Text & links:** Just start typing. Links (`https://…` or `www.…`) are
  detected automatically, appear as buttons below the text, and can also be
  opened with `Ctrl + click` directly in the text.
- **Quick delete:** A trash icon in each sticky header deletes it after a
  confirmation that appears right at the sticky.
- **Nothing gets lost:** Stickies are stored locally, remember position, size,
  color and always-on-top, and reopen after a restart. The `X` only hides a
  sticky — deleting is always explicit, via the menu, with confirmation.
- **Overview:** All stickies with search, reachable from the tray icon or the
  sticky menu. Hide a single sticky with the minimize button, or hide and
  show all stickies at once from the tray menu or overview.
- **Background operation:** Runs in the system tray, with optional autostart
  with Windows (configurable in the overview).
- **Design:** Clean and modern, seven muted colors per sticky.

## Installation (no admin rights)

The installer installs per user to `%LocalAppData%\Programs\SimpleSticky` —
no administrator rights required. Alternatively, a portable ZIP version runs
without installation.

Downloads are built automatically by GitHub Actions for every release
(`v*` tag); every push to `main` also provides the installer and portable
version as build artifacts.

## Microsoft Store

The Store version is built as an MSIX package (`tools/build-msix.ps1`) and
signed by Microsoft — no SmartScreen warning for users. All submission steps,
listing texts and the privacy policy are in [`store/STORE.md`](store/STORE.md).

## Data & privacy

All stickies and settings live locally in
`%AppData%\SimpleSticky\data.json`. The app sends nothing over the network;
only clicking a link opens your browser. Uninstalling asks whether to delete
your stickies and settings too (deleting is the default), so you stay in
control of your data. For the Store version, Windows removes the data on
uninstall.

## Build it yourself

Requirements: Windows 10/11, .NET 8 SDK, optionally Inno Setup 6 for the
installer and the Windows SDK for the MSIX package.

```powershell
.\build.ps1
```

The script runs the tests, builds the portable single-file `.exe` (including
the .NET runtime, no prerequisites) as a ZIP, and — when the tools are
available — the installer and the Store MSIX package. Results land in
`artifacts\`.

## Tech

- C# / .NET 8, WPF (stickies & overview) + WinForms tray icon
- Global keyboard shortcut via Win32 `RegisterHotKey`
- Local JSON persistence with atomic writes
- Inno Setup per-user installer (`PrivilegesRequired=lowest`)
- MSIX package for the Microsoft Store with StartupTask autostart
