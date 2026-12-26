# Lumi · 0.6.0 Beta

Lumi is a compact Windows launcher that opens from the top of your screen. Press the Windows key or Ctrl + Space, type an app name and press Enter to launch the first match. Press Esc to clear the search or close the panel. The interface is currently in German.

[Download Lumi for Windows x64](https://github.com/Jom0oo/Lumi/releases/tag/v0.6.0-beta) · [All releases](https://github.com/Jom0oo/Lumi/releases)

## What's new in 0.6.0

A light translucent dashboard with a new Favorites sidebar, larger app icons and matching search, media, mail and control surfaces. Use the colored buttons to hide Lumi (red), return to Overview (yellow) or open Control Center (green). Downloads, Documents and Desktop open through Windows.

## Features

- **Dynamic Island** shows the current Windows media session with artwork, play/pause and skip buttons. Click the title to open Lumi. The compact view checks for media every four seconds when enabled.
- **Kontrollzentrum** controls volume and supported built-in display brightness. Tiles open Wi-Fi, Bluetooth, sound, display, Windows settings and Task Manager. Unsupported displays get a settings shortcut.
- **Smart Search** matches apps and settings. After two characters it also searches common documents, media and folders on Desktop, in Documents and in the default Downloads folder, including one subfolder level. This optional in-memory scan skips hidden entries and reparse points, stops at 3,000 entries or approximately 1.5 seconds and refreshes on demand after a minute. Try (1,5 + 2) * 4 and press Enter to copy the result.
- **Einstellungen** saves your preferences for the music island, glass transparency, local search, Windows key and Gmail polling.

## Mail accounts

Switch between two Gmail inboxes without signing out. Existing sign-ins stay in place. Lumi remembers the last connected inbox you selected. Each account has its own protected credentials, message list and unread count.

## Getting started

1. Close any running copy from the top icon's right-click menu. Replace Lumi.exe and launch it. This beta is unsigned.
2. Use + or right-click a search result to pin up to six apps. Right-click a favorite to remove it.
3. Right-click the top icon to toggle the Windows key, manage Gmail polling, check Codex limits or open the settings folder.

The dashboard includes CPU and RAM usage, media controls and Windows volume. iPhone battery information depends on what Phone Link exposes. The optional Codex view requires a signed-in Codex CLI. Put codex.exe on PATH or save its absolute path in codex.path in the settings folder. Percentages refer to the remaining allowance in each usage window.

## Gmail

Lumi supports up to two optional Gmail accounts per Windows profile. Each user supplies a Google OAuth desktop client. No shared credentials are bundled.

1. Choose a project in [Google Cloud Console](https://console.cloud.google.com/) and [enable the Gmail API](https://console.cloud.google.com/apis/library/gmail.googleapis.com).
2. Configure Google Auth Platform. Add your Google account as a test user if your external app is in testing. Add the gmail.readonly scope under Data Access.
3. Under [Clients](https://console.cloud.google.com/auth/clients), create a Desktop app client. Download its JSON file and keep it private.
4. Open **E-Mails** in Lumi. If you see a local summary, choose **Gmail verbinden**. Use **JSON wählen und anmelden** or drag the JSON file onto the setup panel. Sign in through your browser and approve read-only access. No code needs to be copied. The app receives the reply through a local loopback address.
5. The sidebar shows ten messages per page with subject, sender and a short preview. Click a message to open it in Gmail. **Ältere Nachrichten** shows older messages. **Aktualisieren** returns to the latest page. The unread count covers only the latest ten messages.

### Second account

In the first inbox, click **+ Konto** and then **Mit Google anmelden**. Choose a different Google account and approve read-only access. Lumi reuses your desktop client configuration. If your Google project is in testing, add both addresses as test users in [Audience](https://console.cloud.google.com/auth/audience).

Use **Konto 1** or **Konto 2** to switch. **Lokal trennen** removes only the selected account from this Windows profile. The second account uses gmail-2.bin and gmail-2.bin.client. Only the selected inbox refreshes automatically.

Automatic refresh checks for mail about once a minute while Lumi is running. It pauses while you browse older pages. Test accounts may need to authorize again. Lumi stores the imported client separately in gmail.bin.client using Windows data protection. Keep the downloaded JSON private. Use **Client entfernen** before sign-in or **Lokal trennen** after sign-in to remove the local configuration and [Google Account connections](https://myaccount.google.com/connections) to revoke access. Lumi reads previews directly from Gmail. It does not send mail, change read status or send messages to an AI service.

## Local data

%LOCALAPPDATA%\Lumi contains settings.json, its previous version settings.json.bak and, when connected, gmail.bin protected for the current Windows user. Windows manages the volume setting. On first launch Lumi imports meine-apps.txt if it exists next to the executable. Keep local files private.

Before connecting Gmail you can put a manual briefing.txt in the settings folder. Use a date on the first line and GmailID|Title|Summary on subsequent lines. lumi-mail.txt selects the account. The live inbox replaces this snapshot after sign-in. To add custom apps, place apps.tsv next to Lumi.exe with a name and a path or app ID separated by a tab on each line.

## Build and test

Use Windows 10 or 11 x64 with .NET Framework 4.8 and Windows metadata. Run `bauen.bat` to compile and launch, `bauen.bat build` to compile only, or `bauen.bat test` to run the local checks. The checks cover settings, favorites, search and the mail sidebar with sample data. Test live Google sign-in separately.

The optional Windows-key shortcut uses a keyboard hook. Lumi does not log or transmit keystrokes. The hook is removed on exit.

MIT license. Built with AI assistance.
