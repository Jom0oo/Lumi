# Lumi · 0.3.0 Beta

Ein kompakter Windows-Launcher für den oberen Bildschirmrand. Öffne ihn mit der Windows-Taste oder Strg + Leertaste. Mit Esc schließt du die Suche und die Seitenleiste.

[Versionen und Download](https://github.com/Jom0oo/Lumi/releases)

## Neu in 0.3.0

Dashboard, App-Suche und Posteingang verwenden halbtransparente Flächen und feine Lichtkanten. Die Suche passt ihre Höhe an die Trefferzahl an. Der erste Treffer ist hervorgehoben und öffnet sich mit Enter. Der schmale Mail-Scrollbalken wird beim Darüberfahren breiter.

## Einstieg

1. Beende eine laufende ältere Version per Rechtsklick auf das Symbol. Starte die neue Lumi.exe. Die Beta ist nicht digital signiert.
2. Füge mit + oder per Rechtsklick auf ein Suchergebnis bis zu sechs Programme hinzu. Rechtsklick auf einen Favoriten entfernt ihn.
3. Das Menü am oberen Symbol enthält den Schalter für die Windows-Taste, den automatischen Gmail-Abruf, die Codex-Limits und den Einstellungsordner.

Lumi zeigt CPU, RAM, Medienwiedergabe und die Windows-Lautstärke. Die iPhone-Anzeige hängt von den in Smartphone-Link verfügbaren Informationen ab. Zum Anzeigen der Codex-Limits muss die angemeldete Codex-CLI als codex.exe im PATH liegen. Alternativ kann codex.path im Einstellungsordner den absoluten Programmpfad enthalten. Die Prozentwerte beziehen sich auf Nutzungsfenster.

## Gmail

Diese Beta unterstützt ein Gmail-Konto je Windows-Profil. Der Zugriff ist optional. Jeder Nutzer richtet einen eigenen OAuth-Desktop-Client ein. Die App enthält keine gemeinsamen Zugangsdaten.

1. In der [Google Cloud Console](https://console.cloud.google.com/) ein Projekt auswählen und die [Gmail API aktivieren](https://console.cloud.google.com/apis/library/gmail.googleapis.com).
2. In Google Auth Platform die App konfigurieren. Bei externer Zielgruppe im Testbetrieb das eigene Google-Konto als Testnutzer hinzufügen. Unter Datenzugriff den Bereich gmail.readonly wählen.
3. Unter [Clients](https://console.cloud.google.com/auth/clients) einen OAuth-Client vom Typ Desktop-App anlegen und dessen JSON-Datei lokal speichern. Diese Datei privat halten.
4. In Lumi E-Mails öffnen, bei vorhandener lokaler Übersicht zunächst Live verbinden wählen. Auf Gmail verbinden klicken, die JSON-Datei auswählen und im normalen Browser bei Google anmelden. Die App nimmt über die lokale Loopback-Adresse die Antwort entgegen.
5. Die rechte Spalte zeigt zehn Nachrichten mit Betreff, Absender und kurzer Vorschau. Ältere Nachrichten und Aktualisieren wechseln die Seite. Klick auf eine Nachricht öffnet Gmail. Die Zahl am Mailknopf zählt ungelesene Nachrichten unter den letzten zehn.
6. Bei laufender App aktualisiert Lumi die erste Seite etwa jede Minute. Beim Lesen älterer Seiten pausiert der Abruf. Keine Push-Benachrichtigungen. Testkonten müssen unter Umständen erneut autorisiert werden.

Lokal trennen löscht die lokale Anmeldung. Den Zugriff kannst du zusätzlich im [Google-Konto](https://myaccount.google.com/connections) widerrufen. Die App fordert Lesezugriff an, sendet keine E-Mails und ändert keinen Lesestatus. Nachrichten werden direkt bei Google abgerufen. Es gibt keine automatische KI-Auswertung.

## Lokale Dateien

Unter %LOCALAPPDATA%\Lumi liegen settings.json mit Favoriten und Schaltern, settings.json.bak als vorheriger Stand und bei Anmeldung gmail.bin mit Windows-Datenschutz für den aktuellen Nutzer. Die Lautstärke bleibt eine Windows-Einstellung. Beim ersten Start übernimmt Lumi eine vorhandene meine-apps.txt neben der EXE. Lokale Dateien nicht veröffentlichen.

Optional zeigt Lumi vor der Anmeldung eine manuelle briefing.txt im Einstellungsordner an. Die erste Zeile enthält den Stand, jede weitere Zeile hat das Format GmailID|Titel|Kurztext. lumi-mail.txt wählt die zugehörige Adresse. Mit einer aktiven Verbindung ersetzt der Live-Posteingang diese Momentaufnahme. Zusätzliche Apps lassen sich über apps.tsv neben der EXE ergänzen (Name, Tabulator, Pfad oder App-ID).

## Entwicklung

Windows 10/11 x64 mit .NET Framework 4.8 und Windows-Metadaten. bauen.bat kompiliert und startet Lumi. Mit bauen.bat build nur kompilieren. bauen.bat test prüft Speicherung, Hinzufügen, Entfernen und die Mailansicht mit Testdaten. Die echte Google-Anmeldung ist separat zu testen.

Die Windows-Taste wird über einen abschaltbaren Tastatur-Hook erkannt. Tastatureingaben werden weder protokolliert noch übertragen. Beim Beenden wird der Hook entfernt.

MIT-Lizenz. Entstanden mit Unterstützung von KI.
