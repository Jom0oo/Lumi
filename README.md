# Lumi

Ein kleiner Launcher für Windows, der als Symbol am oberen Bildschirmrand sitzt und sich mit der Windows-Taste oder Strg + Leertaste öffnet.

- Apps und Einstellungen suchen
- Bis zu 6 eigene Apps in der Leiste
- Spotify und Browser-Medien (z. B. YouTube) mit Songbild steuern
- Lautstärkeregler im Stil von Windows 11
- CPU-, RAM- und iPhone-Akkuanzeige

Geschrieben in C# (WPF), entstanden mit Hilfe von KI.

## Bauen
`bauen.bat` doppelklicken (Windows 10/11 mit .NET Framework 4).

## Bedienung
- Windows-Taste oder Strg + Leertaste öffnet Lumi
- `+` fügt ein Programm hinzu, Rechtsklick auf ein Suchergebnis auch
- Rechtsklick in der Leiste entfernt eine App
- Rechtsklick auf das Symbol oben: Windows-Taste abschalten oder beenden

## Optionale Dateien (nicht hochladen)
- `briefing.txt`: erste Zeile Stand, danach bis zu drei Zeilen `GmailID|Text`
- `lumi-mail.txt`: deine Gmail-Adresse
- `apps.tsv`: zusätzliche Apps als `Name<Tab>Pfad oder App-ID`

## Hinweis
Lumi nutzt für die Windows-Taste einen Tastatur-Hook. Virenscanner können deshalb warnen.
<img width="648" height="358" alt="image" src="https://github.com/user-attachments/assets/4151fc29-047d-4d34-8f89-0ec8ee58f121" />
