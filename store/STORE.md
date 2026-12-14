# Simple Sticky — Microsoft Store submission

Everything needed to publish Simple Sticky as an MSIX app in the Microsoft
Store. Microsoft re-signs the package after certification, so no code-signing
certificate is required and users see no SmartScreen warning.

## One-time setup (only you can do this)

1. Create the free developer account at <https://storedeveloper.microsoft.com>
   (start there, not via the legacy paid flow). Individual accounts verify
   with a government ID + selfie.
2. In Partner Center: **Apps and games → New product → MSIX or PWA app**,
   enter **Simple Sticky**, check availability, reserve the name.
   The reservation is held for 3 months.
3. Open the product → **Product management → Product identity** and copy the
   three values into `store/store-identity.json` (copy
   `store-identity.example.json` first). They must match the package manifest
   exactly, including case.
4. Publish the privacy policy (`store/privacy-policy.md`) at a public URL,
   e.g. on your website, and keep the URL ready for the submission.
   Desktop apps always need a privacy policy URL in the Store.

## Build the package

```powershell
./tools/build-msix.ps1            # -> artifacts/SimpleSticky_0.1.0.0_x64.msix
```

The GitHub Actions workflow also produces the `.msix` in the `SimpleSticky`
artifact. The package is uploaded unsigned; Partner Center signs it.

Bump `-Version` for every submission; the last part must stay `0`
(the Store reserves it), e.g. `0.2.0.0`.

## Submission fields

| Field | Value |
| --- | --- |
| Category | Productivity |
| Price | Free |
| Markets | All (or start with Germany + English-speaking markets) |
| Age rating | Complete the questionnaire; no objectionable content → expected 3+/Everyone |
| Privacy policy | URL of the published `privacy-policy.md` |
| Support contact | Your support email/website |
| System requirements | Windows 10 version 1809 (build 17763) or later, x64 |

Listing texts (German + English) are in `store/listing.md`.

### Screenshots

At least one desktop screenshot is required (1366×768 or larger, PNG).
Recommended set, captured from the running app:

1. A few colorful stickies on the desktop.
2. The overview window with search and several notes.
3. A sticky with a clickable link.
4. The tray menu.

### Notes for certification

Paste this into the submission so the reviewer understands the app:

> Simple Sticky is a local sticky-notes app. It has no account, no sign-in
> and makes no network requests; all notes are stored locally on the device.
> Press Ctrl+Alt+N anywhere in Windows to create a new sticky (global hotkey,
> changeable in the overview window). The app runs in the system tray;
> closing a sticky with X only hides it, deletion is explicit and asks for
> confirmation. Links in notes open in the default browser.
>
> The runFullTrust restricted capability is required because this is a
> packaged desktop (WPF) application that registers a global hotkey, shows a
> system-tray icon and multiple free-floating windows — functionality that
> is not available to sandboxed UWP apps.

## After certification

- The Store delivers updates automatically; just upload a new package with a
  higher version for each release.
- The direct-download installer/portable ZIP can stay available in parallel
  (unsigned, so SmartScreen may warn there).
- Note: uninstalling the Store version removes its local notes (Windows
  deletes the package data). The installer version keeps notes on uninstall.
