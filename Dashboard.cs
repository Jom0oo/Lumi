using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Web.Script.Serialization;

partial class Lumi
{
    static void SelfTest()
    {
        data = Path.Combine(Path.GetTempPath(), "Lumi-test-" + Guid.NewGuid().ToString("N"));
        settingsFile = Path.Combine(data, "settings.json");
        Directory.CreateDirectory(data);
        File.WriteAllText(settingsFile, "{}");
        var a = new Lumi();
        a.prefs.WindowsKey = false;
        a.prefs.AutoMail = false;
        a.prefs.DarkMode=true; a.prefs.LightGlass = true; a.Pin("Editor", "notepad.exe");
        var b = new Lumi();
        if (!b.prefs.DarkMode || !b.prefs.LightGlass || b.prefs.WindowsKey || b.prefs.AutoMail || b.Favs().Count != 1)
            throw new Exception("Save");
        b.Unpin("notepad.exe");
        var c = new Lumi();
        if (c.Favs().Count != 0)
            throw new Exception("Remove");
        var ink=(SolidColorBrush)c.time.Foreground;
        var night=ink.Color;
        c.prefs.DarkMode=false;c.ApplyLook();
        if(ink.Color==night)throw new Exception("Light mode");
        c.prefs.DarkMode=true;c.ApplyLook();
        if(ink.Color!=night)throw new Exception("Dark mode");
        c.Reveal();
        if(SystemParameters.ClientAreaAnimation && !(c.sheet.RenderTransform is TransformGroup))throw new Exception("Reveal");
        c.Quick();
        if(!c.side.Children.OfType<Slider>().Any())throw new Exception("Quick controls");
        c.Personalize();
        if(c.side.Children.Count!=9)throw new Exception("Options");
        c.SetIsland(true);
        if(c.island.Width!=354)throw new Exception("Music");
        c.SetIsland(false);
        c.search.Text="(1,5+2)*4-6/2";
        if(c.answer!="11"||Calculation.Solve("1/0")!="Rechenfehler"||Calculation.Solve("2+(")!=null)throw new Exception("Math");
        c.files.Add(Path.Combine(data,"sample789.pdf"));
        c.search.Text="sample789";
        if(c.first!=c.files[0])throw new Exception("Files");
        c.search.Text="a";
        if(c.results.Children.Count!=4||c.dock.Visibility!=Visibility.Collapsed||c.popup.Background!=null)throw new Exception("Search surface");
        c.search.Text="WLAN";
        if(c.results.Children.Count!=1||c.mainPanel.Height!=362)throw new Exception("Single result");
        c.search.Text="no-match-7863210";
        if(c.first!=null)throw new Exception("No matches");
        c.search.Clear();
        if(c.mainPanel.Height!=362||c.dock.Visibility!=Visibility.Visible)throw new Exception("Restore");
        c.Mail();
        if (Canvas.GetLeft(c.brief) < 680)
            throw new Exception("Panel");
        File.WriteAllLines(Path.Combine(data, "briefing.txt"), new[] { "Test", "id|Test|Text" });
        c.brief.Visibility = Visibility.Collapsed;
        c.Mail();
        if (!c.side.Children.OfType<TextBlock>().Any(x => x.Text == "Wichtige E-Mails"))
            throw new Exception("Summary");
        var sample = Path.Combine(data,"sample.json");
        File.WriteAllText(sample,"{\"installed\":{\"client_id\":\"sample.apps.googleusercontent.com\",\"client_secret\":\"sample-only\"}}");
        c.gmail.Import(sample);
        if (!c.gmail.HasClient || c.gmail.Connected) throw new Exception("Client import");
        var protectedBytes = File.ReadAllBytes(Path.Combine(data, "gmail.bin.client"));
        if (System.Text.Encoding.UTF8.GetString(protectedBytes).Contains("sample-only")) throw new Exception("Plaintext");
        var decoded = System.Security.Cryptography.ProtectedData.Unprotect(protectedBytes,null,System.Security.Cryptography.DataProtectionScope.CurrentUser);
        if (!System.Text.Encoding.UTF8.GetString(decoded).Contains("sample-only")) throw new Exception("Client restore");
        File.WriteAllText(sample,"{}");
        bool rejected=false;
        try { c.gmail.Import(sample); } catch { rejected=true; }
        if (!rejected || !protectedBytes.SequenceEqual(File.ReadAllBytes(Path.Combine(data, "gmail.bin.client")))) throw new Exception("Invalid import");
        c.Inbox();
        c.other.UseClientFrom(c.gmail);
        if (!c.other.HasClient || c.other.Connected) throw new Exception("Client reuse");
        c.other.Forget();
        c.gmail.Forget();
        if (c.gmail.HasClient) throw new Exception("Client removal");
        // Offline fixtures in the isolated test directory. No API calls.
        File.WriteAllText(Path.Combine(data, "gmail.bin"),"first");
        File.WriteAllText(Path.Combine(data, "gmail-2.bin"),"second");
        c.cached = new Gmail.Page();
        c.mailText.Text="Mail · 4";
        c.ChangeAccount();
        if (c.slot!=1 || c.cached!=null || c.currentList!=null || c.mailText.Text.Contains("4"))
            throw new Exception("Account separation");
        var restored=new Lumi();
        if (restored.slot!=1) throw new Exception("Restore selected mailbox");
        restored.gmail.Forget();
        restored.ChangeAccount();
        if(restored.slot!=0 || !restored.gmail.Connected || restored.other.Connected)
            throw new Exception("Independent disconnect");
        restored.gmail.Forget();
        var testList=new StackPanel();
        for(int i=0;i<20;i++)testList.Children.Add(T("Nachricht "+i,16));
        var viewer=MailViewer(testList);
        viewer.Measure(new Size(297,225));viewer.Arrange(new Rect(0,0,297,225));viewer.UpdateLayout();
        var bar=(System.Windows.Controls.Primitives.ScrollBar)viewer.Template.FindName("PART_VerticalScrollBar",viewer);
        bar.ApplyTemplate();
        var track=(System.Windows.Controls.Primitives.Track)bar.Template.FindName("PART_Track",bar);
        if(track==null||bar.Width!=15||viewer.ScrollableHeight<=0)throw new Exception("Glass scrollbar");
        viewer.ScrollToEnd(); viewer.UpdateLayout();
        if(viewer.VerticalOffset<=0)throw new Exception("Scroll offset");
        Console.WriteLine("OK: settings, pin/unpin, Gmail setup, right summary");
    }

    static string data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lumi");
    static string settingsFile = Path.Combine(data, "settings.json");
    public class Preferences
    {
        public bool HideIsland { get; set; }
        public bool DarkMode { get; set; }
        public bool LightGlass { get; set; }
        public bool NoFiles { get; set; }
        public bool WindowsKey { get; set; }
        public bool AutoMail { get; set; }
        public int MailSlot { get; set; }
        public List<string[]> Favorites { get; set; }

        public Preferences()
        {
            WindowsKey = true;
            AutoMail = true;
            Favorites = new List<string[]>();
        }
    }

    Preferences prefs = new Preferences();
    void Restore()
    {
        Directory.CreateDirectory(data);
        foreach (var f in new[]
        {
            settingsFile,
            settingsFile + ".bak"
        }

        )
        {
            if (!File.Exists(f))
                continue;
            try
            {
                var saved = new JavaScriptSerializer().Deserialize<Preferences>(File.ReadAllText(f));
                if (saved == null || saved.Favorites == null || saved.Favorites.Any(a => a == null || a.Length != 2 || a.Any(String.IsNullOrWhiteSpace)))
                    continue;
                prefs = saved;
                return;
            }
            catch (Exception e)
            {
                Log(e);
            }
        }

        var legacy = Path.Combine(root, "meine-apps.txt");
        if (File.Exists(legacy))
            prefs.Favorites = File.ReadAllLines(legacy).Select(line => line.Split('|')).Where(x => x.Length == 2).Take(6).ToList();
        Persist();
    }

    void Persist()
    {
        try
        {
            string tmp = settingsFile + ".tmp";
            File.WriteAllText(tmp, new JavaScriptSerializer().Serialize(prefs));
            if (File.Exists(settingsFile))
                File.Replace(tmp, settingsFile, settingsFile + ".bak");
            else
                File.Move(tmp, settingsFile);
        }
        catch (Exception e)
        {
            Log(e);
            hint.Text = "Speichern fehlgeschlagen";
        }
    }

    List<string[]> Favs()
    {
        return prefs.Favorites.ToList();
    }

    void Save(List<string[]> values)
    {
        prefs.Favorites = values;
        Persist();
        FillDock();
    }

    Canvas side = new Canvas();
    bool dialog, loading, mailActive, latest;
    readonly Gmail[] accounts = {
        new Gmail(Path.Combine(data, "gmail.bin")),
        new Gmail(Path.Combine(data, "gmail-2.bin"))
    };
    int slot;
    Gmail gmail { get { return accounts[slot]; } }
    Gmail other { get { return accounts[1-slot]; } }
    readonly bool[] fetching = new bool[2];

    void RestoreAccount()
    {
        slot = prefs.MailSlot == 1 ? 1 : 0;
        if (!gmail.Connected && other.Connected) slot = 1-slot;
    }

    void ChangeAccount()
    {
        if (loading) return;
        slot = 1-slot;
        cached = null;
        currentList = null;
        account = null;
        status = "";
        mailText.Text = "E-Mails  ›";
        mailText.ToolTip = null;
        if (gmail.Connected)
        {
            prefs.MailSlot = slot;
            Persist();
        }
    }

    void SwitchMailbox()
    {
        if (loading) return;
        ChangeAccount();
        if (!gmail.Connected && !gmail.HasClient && other.Connected)
        {
            try { gmail.UseClientFrom(other); }
            catch { status = "Bitte den Desktop-Client erneut wählen."; }
        }
        Inbox();
    }
    TextBlock mailText;
    Gmail.Page cached;
    string status = "";
    Border Mini(string text, double w, Action action)
    {
        var b = Button(text, w, action, text);
        b.Height = 32;
        b.CornerRadius = new CornerRadius(8);
        var t = (TextBlock)b.Child;
        t.FontSize = 13;
        t.MaxWidth = w - 10;
        return b;
    }

    void Side(string title)
    {
        search.Clear();
        side.Children.Clear();
        brief.Visibility = Visibility.Visible;
        selectNav(title=="Lumi anpassen"?"Einstellungen":title); var h = T(title, 18);
        h.FontWeight = FontWeights.SemiBold;
        Put(side, h, 18, 17);
        Put(side, Mini("×", 30, () =>
        {
            brief.Visibility = Visibility.Collapsed;
            search.Focus();
        }), 278, 8);
    }

    void MailRow(StackPanel list, string title, string body, string url)
    {
        var row = new StackPanel
        {
            Margin = new Thickness(5, 6, 6, 8),
            Cursor = Cursors.Hand,
            Background = Brushes.Transparent
        };
        var h = T(title, 14);
        h.FontWeight = FontWeights.SemiBold;
        h.Width = 254;
        row.ToolTip = title + Environment.NewLine + body;
        row.Children.Add(h);
        var t = T(body, 13, "#E5E5E5");
        t.Width = 254;
        t.TextWrapping = TextWrapping.Wrap;
        t.MaxHeight = 54;
        t.Margin = new Thickness(0, 3, 0, 5);
        row.Children.Add(t);
        row.Children.Add(new Border { Height = 1, Background = B("#23293B50") });
        row.MouseLeftButtonUp += (s, e) => Launch(url);
        var tile = new Border { Child=row, CornerRadius=new CornerRadius(10), Background=Brushes.Transparent, Padding=new Thickness(3,0,3,0) };
        tile.MouseEnter+=(s,e)=>tile.Background=B("#13FFFFFF");
        tile.MouseLeave+=(s,e)=>tile.Background=Brushes.Transparent;
        list.Children.Add(tile);
    }

    StackPanel MailList()
    {
        var list = new StackPanel();
        Put(side, MailViewer(list), 14, 75);
        return list;
    }

    void Mail()
    {
        if (brief.IsVisible && mailActive)
        {
            brief.Visibility = Visibility.Collapsed;
            return;
        }

        mailActive = true;
        var path = Path.Combine(data, "briefing.txt");
        if (!File.Exists(path))
            path = Path.Combine(root, "briefing.txt");
        if (gmail.Connected || other.Connected || !File.Exists(path))
        {
            Inbox();
            return;
        }

        latest = false;
        Side("Wichtige E-Mails");
        var list = MailList();
        try
        {
            var lines = File.ReadAllLines(path);
            var acc = Path.Combine(Path.GetDirectoryName(path), "lumi-mail.txt");
            string user = File.Exists(acc) ? File.ReadAllText(acc).Trim() : "";
            string prefix = "https://mail.google.com/mail/u/?authuser=" + Uri.EscapeDataString(user) + "#";
            Put(side, T(lines.Length == 0 ? "Keine Daten" : lines[0], 12, "#DDDDDD"), 18, 50);
            foreach (var line in lines.Skip(1))
            {
                var f = line.Split('|');
                if (f.Length >= 2)
                    MailRow(list, f.Length > 2 ? f[1] : "Hinweis", f.Last(), prefix + "all/" + Uri.EscapeDataString(f[0]));
            }

            Put(side, Mini("Gmail öffnen", 123, () => Launch(prefix + "inbox")), 12, 310);
        }
        catch
        {
            list.Children.Add(T("Übersicht nicht lesbar", 14));
        }

        Put(side, Mini("Gmail verbinden", 140, Inbox), 150, 310);
    }

    void Inbox()
    {
        ShowMail("");
    }

    void PickClient()
    {
        if (loading) return;
        var picker = new Microsoft.Win32.OpenFileDialog {
            Title = "Google-Desktop-Client auswählen",
            Filter = "Google OAuth (*.json)|*.json",
            InitialDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")
        };
        dialog = true;
        bool picked;
        try { picked = picker.ShowDialog(this) == true; }
        finally { dialog = false; }
        if (picked) ImportClient(picker.FileName);
    }

    void ImportClient(string path)
    {
        if (loading) return;
        try { gmail.Import(path); }
        catch { status = "Bitte die Desktop-Client-JSON wählen."; Inbox(); return; }
        LinkGmail();
    }

    async void LinkGmail()
    {
        if (loading) return;
        loading = true;
        status = "Bitte die Anmeldung im Browser bestätigen.";
        Inbox();
        try {
            await gmail.Connect(other);
            prefs.MailSlot = slot;
            Persist();
            status = "";
        }
        catch (Gmail.SameAccountException) { status = "Dieses Konto ist bereits verbunden."; }
        catch (TimeoutException) { status = "Zeit abgelaufen. Bitte erneut anmelden."; }
        catch (OperationCanceledException) { status = "Anmeldung abgebrochen."; }
        catch { status = "Anmeldung fehlgeschlagen. Client prüfen."; }
        finally
        {
            loading = false;
            if (open && mailActive) Inbox();
        }
    }

    void SetupGmail()
    {
        var label = T(other.Connected ? "Zweites Gmail-Konto  ·  Nur lesen" : "Google-Konto  ·  Nur Lesezugriff", 13, "#DDDDDD");
        Put(side, label, 18, 50);
        var text = T(loading ? "Nach der Bestätigung kannst du zu Lumi zurückkehren. Du musst keinen Code einfügen." :
            gmail.HasClient ? "Dein Google-Client ist gespeichert. Wähle dein Konto im Browser und bestätige den Zugriff." :
            "Einmalig die Gmail API aktivieren und einen Desktop-Client erstellen. Ziehe seine JSON-Datei hierher oder wähle sie aus.", 13);
        text.Width = 263;
        text.TextWrapping = TextWrapping.Wrap;
        text.Margin = new Thickness(0, 0, 0, 5);
        currentList.Children.Add(text);
        if (!loading)
        {
            if (gmail.HasClient)
            {
                currentList.Children.Add(Mini("Mit Google anmelden", 255, LinkGmail));
                currentList.Children.Add(Mini("Andere JSON auswählen", 255, PickClient));
                currentList.Children.Add(Mini("Client entfernen", 255, () => {
                    try { gmail.Forget(); status = ""; } catch { status = "Entfernen fehlgeschlagen."; }
                    Inbox();
                }));
            }
            else
            {
                currentList.Children.Add(Mini("1   Gmail API aktivieren  ↗", 255, () => Launch("https://console.cloud.google.com/apis/library/gmail.googleapis.com")));
                currentList.Children.Add(Mini("2   Desktop-Client erstellen  ↗", 255, () => Launch("https://console.cloud.google.com/auth/clients")));
                currentList.Children.Add(Mini("3   JSON wählen und anmelden", 255, PickClient));
            }
            currentList.Background = Brushes.Transparent;
            currentList.AllowDrop = true;
            currentList.DragOver += (sender, e) => {
                e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
                e.Handled = true;
            };
            currentList.Drop += (sender,e) => {
                var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null && files.Length == 1 && files[0].EndsWith(".json", StringComparison.OrdinalIgnoreCase)) ImportClient(files[0]);
                e.Handled = true;
            };
        }
        var note = T(status, 12, "#F2E0C8");
        note.Width = 275;
        Put(side, note, 18, 288);
        Put(side, Mini("Einrichtung im Detail  ↗", 255, () => Launch("https://github.com/Jom0oo/Lumi#gmail")), 22, 312);
    }
    void Populate(StackPanel list, Gmail.Page batch)
    {
        list.Children.Clear();
        foreach (var m in batch.messages)
        {
            var headers = m.payload == null ? new Gmail.Header[0] : m.payload.headers ?? new Gmail.Header[0];
            var subject = headers.FirstOrDefault(x => x.name == "Subject");
            var from = headers.FirstOrDefault(x => x.name == "From");
            var title = (m.labelIds ?? new string[0]).Contains("UNREAD") ? "●  " : "";
            title += subject == null ? "Ohne Betreff" : subject.value;
            var sender = from == null ? "" : from.value.Split('<')[0].Trim(' ', '"');
            MailRow(list, title, (sender == "" ? "" : sender + " · ") + System.Net.WebUtility.HtmlDecode(m.snippet ?? ""), "https://mail.google.com/mail/u/?authuser=" + Uri.EscapeDataString(gmail.address) + "#all/" + m.id);
        }

        if (batch.messages.Length == 0)
            list.Children.Add(T("Posteingang leer", 14));
        if (!String.IsNullOrEmpty(batch.nextPageToken))
            list.Children.Add(Mini("Ältere Nachrichten", 245, () => ShowMail(batch.nextPageToken)));
    }

    StackPanel currentList;
    TextBlock account;
    void ShowMail(string page)
    {
        mailActive = true;
        latest = page == "";
        Side(gmail.Connected ? "Postfach " + (slot+1) : "Posteingang");
        if ((gmail.Connected || other.Connected) && !loading)
        {
            var switcher = Mini(other.Connected ? "⇄  Konto " + (2-slot) : "+  Konto", 106, SwitchMailbox);
            switcher.ToolTip = other.Connected ? other.address ?? "Postfach wechseln" : "Zweites Gmail-Konto hinzufügen";
            Put(side, switcher, 162, 8);
        }
        currentList = MailList();
        if (!gmail.Connected)
        {
            SetupGmail();
            return;
        }

        account = T("Lade Nachrichten …", 12, "#CCCCCC");
        account.Width = 273;
        Put(side, account, 18, 51);
        if (cached != null && latest)
            Populate(currentList, cached);
        Put(side, Mini("Aktualisieren", 124, Inbox), 12, 310);
        Put(side, Mini("Lokal trennen", 137, () =>
        {
            if (loading || fetching[slot])
            {
                account.Text = "Bitte warte auf den Abruf.";
                return;
            }

            try
            {
                gmail.Forget();
                if (other.Connected) ChangeAccount();
                cached = null;
                mailText.Text = "E-Mails  ›";
                Inbox();
            }
            catch
            {
                account.Text = "Trennen fehlgeschlagen";
            }
        }), 151, 310);
        Fetch(page);
    }

    async void Fetch(string page)
    {
        if (loading || fetching[slot] || !gmail.Connected)
            return;
        int owner = slot;
        var source = gmail;
        fetching[owner] = true;
        try
        {
            var batch = await source.Load(page);
            if (source != gmail) return;
            if (page == "")
            {
                cached = batch;
                int unread = batch.messages.Count(m => (m.labelIds ?? new string[0]).Contains("UNREAD"));
                mailText.Text = unread == 0 ? "E-Mails  ›" : "Mail · " + unread;
                mailText.ToolTip = "Ungelesen unter den letzten zehn E-Mails";
            }

            if (mailActive && latest == (page == "") && currentList != null)
            {
                account.Text = gmail.address + "  ·  " + DateTime.Now.ToString("HH:mm");
                Populate(currentList, batch);
            }
        }
        catch
        {
            if (source != gmail) return;
            if (account != null)
                account.Text = "Abruf fehlgeschlagen · Anmeldung prüfen";
            mailText.Text = "Mail  !";
        }
        finally
        {
            fetching[owner] = false;
            if(source == gmail && page != "" && latest && mailActive && currentList != null) Fetch("");
        }
    }

    void Poll()
    {
        if (prefs.AutoMail && gmail.Connected && (!open || !brief.IsVisible || !mailActive || latest))
            Fetch("");
    }

    TextBlock[] usage =
    {
        T("5 Std.   —", 13),
        T("Woche   —", 13)
    };
    Border[] meters = new Border[2];
    DateTime next;
    bool pending;
    void Meter(Canvas host, int index, int x)
    {
        Put(host, usage[index], x, 9);
        Put(host, new Border { Width = 189, Height = 4, Background = B("#494949"), CornerRadius = new CornerRadius(2) }, x, 36);
        meters[index] = new Border
        {
            Width = 0,
            Height = 4,
            Background = B(index == 0 ? "#9DDCD3" : "#C5B9F2"),
            CornerRadius = new CornerRadius(2)
        };
        Put(host, meters[index], x, 36);
    }

    async void Usage()
    {
        if (pending || DateTime.UtcNow < next)
            return;
        pending = true;
        try
        {
            var values = await System.Threading.Tasks.Task.Run(() => ReadUsage());
            for (int i = 0; i < 2; i++)
            {
                var v = values[i];
                if (v == null || v.usedPercent == null)
                    throw new InvalidOperationException();
                int left = Math.Max(0, Math.Min(100, 100 - v.usedPercent.Value));
                string label = v.windowDurationMins == 10080 ? "Woche" : v.windowDurationMins == 300 ? "5 Std." : v.windowDurationMins + " Min.";
                string reset = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(v.resetsAt).ToLocalTime().ToString(i == 0 ? "HH:mm" : "dd.MM.");
                usage[i].Text = label + "   " + left + " % frei   ·   " + reset;
                usage[i].ToolTip = "Zurücksetzung " + reset;
                meters[i].Width = 1.89 * left;
            }
        }
        catch
        {
            for (int i = 0; i < 2; i++)
            {
                usage[i].Text = i == 0 ? "Keine Daten" : "Codex-Anmeldung prüfen";
                meters[i].Width = 0;
            }
        }
        finally
        {
            pending = false;
            next = DateTime.UtcNow.AddMinutes(2);
        }
    }

    class Limit
    {
        public int? usedPercent { get; set; }
        public int windowDurationMins { get; set; }
        public long resetsAt { get; set; }
    }

    class Bucket
    {
        public Limit primary { get; set; }
        public Limit secondary { get; set; }
    }

    class UsageResult
    {
        public Bucket rateLimits { get; set; }
        public Dictionary<string, Bucket> rateLimitsByLimitId { get; set; }
    }

    class Response
    {
        public int? id { get; set; }
        public UsageResult result { get; set; }
    }

    static Limit[] ReadUsage()
    {
        var cli = Environment.GetEnvironmentVariable("PATH").Split(Path.PathSeparator).Where(Path.IsPathRooted).Select(d => Path.Combine(d, "codex.exe")).FirstOrDefault(File.Exists) ?? "";
        if (File.Exists(Path.Combine(data, "codex.path")))
            cli = File.ReadAllText(Path.Combine(data, "codex.path")).Trim();
        if (cli.StartsWith(root, StringComparison.OrdinalIgnoreCase) || cli.StartsWith(@"\\"))
            throw new IOException();
        if (!Path.IsPathRooted(cli) || !File.Exists(cli) || !Path.GetFileName(cli).Equals("codex.exe", StringComparison.OrdinalIgnoreCase))
            throw new IOException();
        using (var p = new Process())
        {
            p.StartInfo = new ProcessStartInfo(cli, "app-server")
            {
                WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            p.Start();
            p.BeginErrorReadLine();
            try
            {
                p.StandardInput.WriteLine("{\"method\":\"initialize\",\"id\":1,\"params\":{\"clientInfo\":{\"name\":\"luma\",\"title\":\"Luma\",\"version\":\"1.0\"}}}");
                var deadline = Stopwatch.StartNew();
                while (deadline.ElapsedMilliseconds < 15000)
                {
                    var read = p.StandardOutput.ReadLineAsync();
                    if (!read.Wait(15000) || read.Result == null)
                        break;
                    var r = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Response>(read.Result);
                    if (r.id == 1)
                    {
                        p.StandardInput.WriteLine("{\"method\":\"initialized\"}");
                        p.StandardInput.WriteLine("{\"method\":\"account/rateLimits/read\",\"id\":2,\"params\":{}}");
                    }

                    if (r.id == 2)
                    {
                        Bucket b;
                        if (r.result.rateLimitsByLimitId == null || !r.result.rateLimitsByLimitId.TryGetValue("codex", out b))
                            b = r.result.rateLimits;
                        return new[]
                        {
                            b.primary,
                            b.secondary
                        };
                    }
                }

                throw new IOException();
            }
            finally
            {
                p.StandardInput.Close();
                if (!p.WaitForExit(800))
                    p.Kill();
            }
        }
    }

    void Limits()
    {
        ShowPanel();
        mailActive = false;
        Side("Codex · Verfügbar");
        var host = new Canvas();
        Put(side, host, 24, 90);
        for (int i = 0; i < 2; i++)
        {
            if (usage[i].Parent is Canvas)
                ((Canvas)usage[i].Parent).Children.Remove(usage[i]);
            Meter(host, i, 0);
            Canvas.SetTop(usage[i], 9 + 90 * i);
            Canvas.SetTop(meters[i], 36 + 90 * i);
            Canvas.SetTop(host.Children[host.Children.Count - 2], 36 + 90 * i);
        }

        next = DateTime.MinValue;
        Usage();
    }
}
