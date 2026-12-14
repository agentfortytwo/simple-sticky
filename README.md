# Simple Sticky

Eine sehr einfache Sticky-Notes-App für Windows 10/11. Kein Konto, keine Cloud,
kein Schnickschnack — nur Stickies, die bleiben, bis du sie löschst.

*Very simple sticky notes for Windows. No account, no cloud — just stickies
that stay until you delete them. The UI follows your Windows language (DE/EN).*

## Funktionen

- **Neues Sticky per Tastenkombination:** `Strg + Alt + N` funktioniert überall
  in Windows, auch wenn die App nur im Hintergrund läuft. Die Kombination ist
  in der Übersicht änderbar.
- **Text & Links:** Einfach lostippen. Links (`https://…` oder `www.…`) werden
  automatisch erkannt, erscheinen als Schaltfläche unter dem Text und lassen
  sich auch mit `Strg + Klick` direkt im Text öffnen.
- **Bleibt erhalten:** Stickies werden lokal gespeichert, merken sich Position,
  Größe, Farbe und „immer im Vordergrund“ und erscheinen nach einem Neustart
  wieder. Das `X` blendet ein Sticky nur aus — gelöscht wird nur ausdrücklich
  über das Menü (mit Rückfrage).
- **Übersicht:** Alle Stickies mit Suche, über das Tray-Icon oder das
  Sticky-Menü erreichbar.
- **Hintergrundbetrieb:** Läuft im System-Tray, optionaler Autostart mit
  Windows (in der Übersicht einstellbar).
- **Design:** Schlicht und modern, sieben dezente Farben pro Sticky.

## Installation (ohne Admin-Rechte)

Der Installer installiert nur für den aktuellen Benutzer nach
`%LocalAppData%\Programs\SimpleSticky` — keine Administratorrechte nötig.
Alternativ gibt es eine portable Version als ZIP, die ohne Installation läuft.

Fertige Downloads entstehen bei jedem Release (Tag `v*`) automatisch über
GitHub Actions; bei jedem Push auf `main` liegen Installer und portable
Version zusätzlich als Build-Artefakte bereit.

## Microsoft Store

Die Store-Version wird als MSIX-Paket gebaut (`tools/build-msix.ps1`) und von
Microsoft signiert — keine SmartScreen-Warnung für Nutzer. Alle Schritte zur
Einreichung, Listing-Texte und die Datenschutzerklärung stehen in
[`store/STORE.md`](store/STORE.md).

## Daten & Privatsphäre

Alle Stickies und Einstellungen liegen lokal in
`%AppData%\SimpleSticky\data.json`. Die App sendet nichts ins Netz; nur wenn
du einen Link anklickst, öffnet sich dein Browser. Beim Deinstallieren bleiben
die Stickies erhalten, damit sie nach einer Neuinstallation wieder da sind.
Bei der Store-Version entfernt Windows die Daten beim Deinstallieren.

## Selbst bauen

Voraussetzungen: Windows 10/11, .NET 8 SDK, optional Inno Setup 6 für den
Installer.

```powershell
.\build.ps1
```

Das Skript führt die Tests aus, erstellt die portable Single-File-`.exe`
(inkl. .NET-Runtime, keine Vorinstallation nötig) als ZIP und — falls Inno
Setup vorhanden ist — den Installer. Ergebnisse landen in `artifacts\`.

## Technik

- C# / .NET 8, WPF (Stickies & Übersicht) + WinForms-Tray-Icon
- Globale Tastenkombination per Win32 `RegisterHotKey`
- Lokale JSON-Persistenz mit atomaren Schreibvorgängen
- Inno-Setup-Installer pro Benutzer (`PrivilegesRequired=lowest`)
