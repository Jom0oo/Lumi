using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Net.Http;
using System.Web;
using System.Web.Script.Serialization;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using System.Collections.Generic;

// Browser-based desktop OAuth. No embedded client credentials.
class Gmail
{
    static readonly HttpClient http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(25)
    };
    static string Encode(byte[] b)
    {
        return Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    static string RandomText()
    {
        byte[] b = new byte[32];
        using (var r = RandomNumberGenerator.Create())
            r.GetBytes(b);
        return Encode(b);
    }

    static string Q(string s)
    {
        return Uri.EscapeDataString(s);
    }

    static JavaScriptSerializer Json()
    {
        return new JavaScriptSerializer();
    }

    string file, id, secret, refresh, access;
    DateTime expires;
    public string address;
    public Gmail(string path)
    {
        file = path;
    }

    public bool Connected
    {
        get
        {
            return File.Exists(file);
        }
    }

    public void Forget()
    {
        if (HasClient) File.Delete(ClientFile);
        if (Connected)
            File.Delete(file);
        access = refresh = secret = id = address = null;
    }

    string ClientFile { get { return file + ".client"; } }
    public bool HasClient { get { return File.Exists(ClientFile); } }

    static void Store(string path, string[] fields)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var bytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(Json().Serialize(fields)), null, DataProtectionScope.CurrentUser);
        string tmp = path + ".tmp";
        File.WriteAllBytes(tmp, bytes);
        if (File.Exists(path)) File.Replace(tmp, path, null);
        else File.Move(tmp, path);
    }

    public void Import(string path)
    {
        if (new FileInfo(path).Length > 65536) throw new InvalidDataException();
        var cfg = Json().Deserialize<Dictionary<string, Dictionary<string, object>>>(File.ReadAllText(path))["installed"];
        string client = (string)cfg["client_id"], value = (string)cfg["client_secret"];
        if (String.IsNullOrWhiteSpace(client) || !client.EndsWith(".apps.googleusercontent.com", StringComparison.OrdinalIgnoreCase)
            || String.IsNullOrWhiteSpace(value)) throw new InvalidDataException();
        Store(ClientFile, new[] { client, value });
    }

    public void UseClientFrom(Gmail source)
    {
        if (Connected) throw new InvalidOperationException();
        var bytes = File.ReadAllBytes(source.HasClient ? source.ClientFile : source.file);
        var config = Json().Deserialize<string[]>(Encoding.UTF8.GetString(ProtectedData.Unprotect(bytes, null, DataProtectionScope.CurrentUser)));
        Store(ClientFile, new[] {config[0], config[1]});
    }

    public sealed class SameAccountException : Exception {}
    public async Task Connect(Gmail existing)
    {
        var config = Json().Deserialize<string[]>(Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(ClientFile), null, DataProtectionScope.CurrentUser)));
        id = config[0];
        secret = config[1];
        refresh = access = null;
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try
        {
            var redirect = "http://127.0.0.1:" + ((IPEndPoint)listener.LocalEndpoint).Port + "/";
            string state = RandomText(), verifier = RandomText(), challenge;
            using (var sha = SHA256.Create())
                challenge = Encode(sha.ComputeHash(Encoding.ASCII.GetBytes(verifier)));
            System.Diagnostics.Process.Start("https://accounts.google.com/o/oauth2/v2/auth?client_id=" + Q(id) + "&redirect_uri=" + Q(redirect) + "&response_type=code&access_type=offline&prompt=select_account%20consent&scope=" + Q("https://www.googleapis.com/auth/gmail.readonly") + "&state=" + state + "&code_challenge=" + challenge + "&code_challenge_method=S256");
            var accept = listener.AcceptTcpClientAsync();
            if (await Task.WhenAny(accept, Task.Delay(180000)) != accept)
                throw new TimeoutException();
            using (var client = await accept)
            {
                var stream = client.GetStream();
                var buf = new byte[8192];
                int count = 0;
                while (count < buf.Length)
                {
                    var read = stream.ReadAsync(buf, count, buf.Length - count);
                    if (await Task.WhenAny(read, Task.Delay(5000)) != read || read.Result == 0)
                        throw new IOException();
                    count += read.Result;
                    if (Encoding.ASCII.GetString(buf, 0, count).Contains("\r\n\r\n"))
                        break;
                }

                string target = Encoding.ASCII.GetString(buf, 0, count).Split(' ')[1];
                if (!target.StartsWith("/?"))
                    throw new IOException();
                var query = HttpUtility.ParseQueryString(target.Substring(2));
                if (query["state"] == state && query["error"] == "access_denied") throw new OperationCanceledException();
                if (query["state"] != state || String.IsNullOrEmpty(query["code"]))
                    throw new IOException();
                var response = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nConnection: close\r\n\r\nZurueck zu Lumi. Du kannst diesen Tab schliessen.");
                await stream.WriteAsync(response, 0, response.Length);
                await Token(new Dictionary<string, string> { { "code", query["code"] }, { "code_verifier", verifier }, { "redirect_uri", redirect }, { "grant_type", "authorization_code" } });
                if (String.IsNullOrEmpty(refresh))
                    throw new IOException();
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                address = (await Get<Dictionary<string, object>>("profile"))["emailAddress"].ToString();
                if (existing != null && existing.Connected)
                {
                    if (String.IsNullOrEmpty(existing.address)) await existing.Profile();
                    if (String.Equals(existing.address, address, StringComparison.OrdinalIgnoreCase))
                    {
                        access = refresh = address = null;
                        throw new SameAccountException();
                    }
                }
                Store(file, new[] { id, secret, refresh });
            }
        }
        finally
        {
            listener.Stop();
        }
    }

    async Task Token(Dictionary<string, string> values)
    {
        values.Add("client_id", id);
        values.Add("client_secret", secret);
        using (var response = await http.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(values)))
        {
            response.EnsureSuccessStatusCode();
            var obj = Json().Deserialize<Dictionary<string, object>>(await response.Content.ReadAsStringAsync());
            access = (string)obj["access_token"];
            expires = DateTime.UtcNow.AddSeconds(Convert.ToInt32(obj["expires_in"]) - 90);
            if (obj.ContainsKey("refresh_token"))
                refresh = (string)obj["refresh_token"];
        }
    }

    async Task<T> Get<T>(string route)
    {
        using (var req = new HttpRequestMessage(HttpMethod.Get, "https://gmail.googleapis.com/gmail/v1/users/me/" + route))
        {
            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", access);
            using (var res = await http.SendAsync(req))
            {
                res.EnsureSuccessStatusCode();
                return Json().Deserialize<T>(await res.Content.ReadAsStringAsync());
            }
        }
    }

    public class Message
    {
        public string id { get; set; }
        public string[] labelIds { get; set; }
        public string snippet { get; set; }
        public Payload payload { get; set; }
    }

    public class Payload
    {
        public Header[] headers { get; set; }
    }

    public class Header
    {
        public string name { get; set; }
        public string value { get; set; }
    }

    public class Page
    {
        public Message[] messages { get; set; }
        public string nextPageToken { get; set; }
    }

    async Task Profile()
    {
        if (access == null || expires < DateTime.UtcNow)
        {
            var a = Json().Deserialize<string[]>(Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(file), null, DataProtectionScope.CurrentUser)));
            id = a[0];
            secret = a[1];
            refresh = a[2];
            await Token(new Dictionary<string, string> { { "refresh_token", refresh }, { "grant_type", "refresh_token" } });
        }

        address = (await Get<Dictionary<string, object>>("profile"))["emailAddress"].ToString();
    }

    public async Task<Page> Load(string page)
    {
        await Profile();
        var p = await Get<Page>("messages?labelIds=INBOX&maxResults=10" + (String.IsNullOrEmpty(page) ? "" : "&pageToken=" + Q(page)));
        p.messages = await Task.WhenAll((p.messages ?? new Message[0]).Select(m => Get<Message>("messages/" + Q(m.id) + "?format=metadata&metadataHeaders=Subject&metadataHeaders=From&fields=id,labelIds,snippet,payload(headers)")));
        return p;
    }
}
