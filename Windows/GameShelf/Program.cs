using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Text;
using System.IO.Compression;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Net;
using System.Security.Cryptography;
using Microsoft.Win32;
[assembly:System.Reflection.AssemblyVersion("0.1.0.0")]
[assembly:System.Reflection.AssemblyCompany("Batuhan Keser")]
[assembly:System.Reflection.AssemblyProduct("GameShelf")]
namespace GameShelf
{
class App : Form
{
    const string Brand = "GameShelf";
    static string Home =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Brand);
    static bool en = File.Exists(Path.Combine(Home, "EN"));
    static string T(string tr, string eng) { return en ? eng : tr; }
    static string FileAt(string n)
    {
        Directory.CreateDirectory(Home);
        return Path.Combine(Home, n);
    }
    static void Keep(string n, string s)
    {
        string p = FileAt(n), tmp = p + ".new";
        File.WriteAllText(tmp, s);
        if (File.Exists(p))
            File.Replace(tmp, p, null);
        else
            File.Move(tmp, p);
    }
    static string Read(string n)
    {
        string p = FileAt(n);
        return File.Exists(p) ? File.ReadAllText(p) : "";
    }
    static Color Ink = Color.FromArgb(241, 244, 250), Stone = Color.FromArgb(166, 180, 201),
                 Navy = Color.FromArgb(15, 19, 29), Card = Color.FromArgb(30, 37, 52),
                 Accent = ColorTranslator.FromHtml("#b69afb");
    static Font Face(float s, bool b = false)
    {
        return new Font("Segoe UI", s, b ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
    }
    Label Info;
    static Color Mix(Color x, Color y, int f)
    {
        return Color.FromArgb((x.R * f + y.R * (100 - f)) / 100, (x.G * f + y.G * (100 - f)) / 100,
                              (x.B * f + y.B * (100 - f)) / 100);
    }
    U Put<U>(U c, int x, int y, int w, int h)
        where U : Control
    {
        c.SetBounds(x, y, w, h);
        Controls.Add(c);
        return c;
    }
    Label L(string s, int x, int y, int w, int h, int size = 15, bool bold = false, Color? color = null)
    {
        return Put(new Label { Text = s, ForeColor = color ?? Ink, BackColor = Color.Transparent,
                               Font = Face(size, bold), TextAlign = ContentAlignment.MiddleLeft,
                               AutoEllipsis = true, UseMnemonic = false },
                   x, y, w, h);
    }
    Button B(string s, int x, int y, int w, Action action, bool primary = false, int h = 41)
    {
        var b = Put(new Button { Font = Face(14, true), Text = s, FlatStyle = FlatStyle.Flat,
                                 BackColor = primary ? Accent : Card, ForeColor = primary ? Navy : Ink,
                                 Cursor = Cursors.Hand },
                    x, y, w, h);
        b.FlatAppearance.BorderSize = 0;
        b.Click += (o, e) => Run(action);
        return b;
    }
    void Run(Action a)
    {
        try
        {
            a();
        }
        catch (Exception e)
        {
            Error(e);
        }
    }
    void Error(Exception e)
    {
        if (!IsDisposed)
            MessageBox.Show(this, e.Message, Brand, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    void Say(string s) { Info.Text = s; }
    CheckBox Check(string s, int x, int y, int w, bool enabled = false)
    {
        return Put(new CheckBox { Text = s, ForeColor = Ink, Checked = enabled }, x, y, w, 32);
    }
    ComboBox Choices(int x, int y, int w, params string[] opts)
    {
        var c =
            Put(new ComboBox { BackColor = Card, ForeColor = Ink, DropDownStyle = ComboBoxStyle.DropDownList,
                               FlatStyle = FlatStyle.Flat, Font = Face(16) },
                x, y, w, 32);
        c.Items.AddRange(opts);
        if (opts.Length > 0)
            c.SelectedIndex = 0;
        return c;
    }
    Timer TickEvery(int t, Action a)
    {
        var z = new Timer { Interval = t };
        z.Tick += (s, e) =>
        {
            try
            {
                a();
            }
            catch (Exception err)
            {
                z.Stop();
                Error(err);
            }
        };
        FormClosed += (s, e) => z.Dispose();
        z.Start();
        return z;
    }
    string Folder(string heading)
    {
        using (var d = new FolderBrowserDialog { Description = heading }) return d.ShowDialog(this) ==
                DialogResult.OK
            ? d.SelectedPath
            : null;
    }
    string Pick(string filter)
    {
        using (var d = new OpenFileDialog { Filter = filter }) return d.ShowDialog(this) == DialogResult.OK
            ? d.FileName
            : null;
    }
    bool Ask(string message)
    {
        return MessageBox.Show(this, message, Brand, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                               MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }
    static void OpenDir(string dir)
    {
        if (Directory.Exists(dir))
            Process.Start(new ProcessStartInfo(dir) { UseShellExecute = true });
    }
    static GraphicsPath Round(Rectangle r, int d)
    {
        var p = new GraphicsPath();
        p.AddArc(r.Left, r.Top, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var p = Round(new Rectangle(28, 24, 53, 53), 25)) using (
            var brush = new LinearGradientBrush(new Rectangle(28, 24, 53, 53), Accent, Mix(Accent, Navy, 55),
                                                50)) g.FillPath(brush, p);
        using (var f = Face(31, true))
            TextRenderer.DrawText(g, "G", f, new Rectangle(28, 24, 53, 53), Navy,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        using (var h = Face(27, true)) TextRenderer.DrawText(g, Brand, h, new Point(95, 18), Ink);
        using (var pen = new Pen(Card))
        {
            g.DrawLine(pen, 28, 100, 792, 100);
            g.DrawLine(pen, 28, 490, 792, 490);
        }
    }
    App()
    {
        Text = Brand;
        if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        AutoScaleMode = AutoScaleMode.None;
        DoubleBuffered = true;
        ClientSize = new Size(820, 544);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Navy;
        ForeColor = Ink;
        Font = Face(15);
        L(T("Steam, Epic Games ve yerel oyunlar", "Steam, Epic Games and local games"), 99, 55, 575, 28, 15,
          false, Stone);
        B(en ? "TR" : "EN", 730, 29, 62,
          () =>
          {
              if (en)
                  File.Delete(FileAt("EN"));
              else
                  Keep("EN", "1");
              Say(T("Dil değişikliği için yeniden aç.", "Reopen to switch language."));
          },
          false, 36);
        Info = L(T("Hazır", "Ready"), 28, 495, 670, 44, 14, false, Stone);
        L("v0.1.0", 740, 495, 60, 44, 13, true, Accent);
        Setup();
    }

    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--test")
        {
            Test();
            Console.WriteLine(Brand + " OK");
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        try
        {
            using (var single = new System.Threading.Mutex(true, @"Local\Batuhan." + Brand, out bool created))
            {
                if (!created)
                {
                    MessageBox.Show(Brand + T(" zaten açık.", " is already running."));
                    return;
                }
                Application.Run(new App());
            }
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message, Brand);
        }
    }
    static void Assert(bool ok)
    {
        if (!ok)
            throw new Exception(Brand + " test failed");
    }

    class Game
    {
        public string Title, Store, Link;
        public override string ToString() { return Title; }
    }
    List<Game> games = new List<Game>();
    ListBox list;
    TextBox filter;
    CheckBox only;
    HashSet<string> stars = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    static string Field(string data, string field)
    {
        var m = Regex.Match(data, "\"" + field + "\"\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value : "";
    }
    static Game Steam(string s)
    {
        string id = Field(s, "appid");
        return Regex.IsMatch(id, @"^\d+$")
                   ? new Game { Title = Field(s, "name"), Link = "steam://rungameid/" + id, Store = "Steam" }
                   : null;
    }
    static Game Epic(string s)
    {
        var d = new System.Web.Script.Serialization.JavaScriptSerializer()
                    .Deserialize<Dictionary<string, object>>(s);
        if (!d.ContainsKey("DisplayName") || !d.ContainsKey("AppName") ||
            d.ContainsKey("bIsIncompleteInstall") && true.Equals(d["bIsIncompleteInstall"]))
            return null;
        return new Game { Title = d["DisplayName"].ToString(),
                          Link = "com.epicgames.launcher://apps/" +
                                 Uri.EscapeDataString(d["AppName"].ToString()) + "?action=launch&silent=true",
                          Store = "Epic Games" };
    }
    void Add(Game g)
    {
        if (g != null && !string.IsNullOrWhiteSpace(g.Title) &&
            !games.Any(x => x.Link.Equals(g.Link, StringComparison.OrdinalIgnoreCase)))
            games.Add(g);
    }
    void Manual(string f)
    {
        if (File.Exists(f) && f.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && Path.IsPathRooted(f))
            Add(new Game { Title = Path.GetFileNameWithoutExtension(f), Link = f,
                           Store = T("Yerel", "Local") });
    }
    void Scan()
    {
        games.Clear();
        foreach (var f in Read("manual").Split('\n'))
            Manual(f);
        string steam =
            Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string;
        if (steam != null)
        {
            var paths = new HashSet<string> { steam };
            string vdf = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
            if (File.Exists(vdf))
                foreach (string line in File.ReadLines(vdf))
                {
                    string path = Field(line, "path");
                    if (path != "")
                        paths.Add(path.Replace(@"\\", @"\"));
                }
            foreach (var p in paths)
            {
                string dir = Path.Combine(p, "steamapps");
                if (Directory.Exists(dir))
                    foreach (string f in Directory.GetFiles(dir, "appmanifest_*.acf"))
                        try
                        {
                            Add(Steam(File.ReadAllText(f)));
                        }
                        catch (IOException)
                        {
                        }
            }
        }
        string ep = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                                 @"Epic\EpicGamesLauncher\Data\Manifests");
        if (Directory.Exists(ep))
            foreach (string f in Directory.GetFiles(ep, "*.item"))
                try
                {
                    Add(Epic(File.ReadAllText(f)));
                }
                catch (Exception)
                {
                    continue;
                }
        ShowGames();
    }
    void ShowGames()
    {
        list.Items.Clear();
        foreach (var g in games
                     .Where(a => (!only.Checked || stars.Contains(a.Link)) &&
                                 a.Title.IndexOf(filter.Text, StringComparison.CurrentCultureIgnoreCase) >= 0)
                     .OrderByDescending(a => stars.Contains(a.Link))
                     .ThenBy(a => a.Title))
            list.Items.Add(g);
        if (list.Items.Count > 0)
            list.SelectedIndex = 0;
        Say(list.Items.Count +
            T(" oyun   •   Çift tıklayarak başlat", " games   •   Double click to launch"));
    }
    void StartGame()
    {
        var g = list.SelectedItem as Game;
        if (g != null && Ask(T("Başlatılsın mı?", "Launch this game?") + "\n\n" + g.Title + "\n" + g.Link))
            Process.Start(new ProcessStartInfo(g.Link) { UseShellExecute = true });
    }
    void Setup()
    {
        stars.UnionWith(Read("stars").Split('\n'));
        L(T("Kütüphane", "Library"), 28, 114, 225, 44, 22, true);
        L(T("Ara", "Search"), 263, 118, 66, 36, 14, true, Stone);
        filter = Put(new TextBox { BackColor = Card, ForeColor = Ink, Font = Face(17),
                                   BorderStyle = BorderStyle.FixedSingle },
                     330, 123, 261, 32);
        only = Check(T("Sadece favoriler", "Favorites only"), 621, 120, 170);
        list =
            Put(new ListBox { BorderStyle = BorderStyle.None, BackColor = Card, ForeColor = Ink,
                              DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 46, IntegralHeight = false },
                28, 174, 550, 288);
        list.DrawItem += (s, e) =>
        {
            if (e.Index < 0)
                return;
            var a = (Game)list.Items[e.Index];
            var r = e.Bounds;
            bool sel = (e.State & DrawItemState.Selected) != 0;
            using (var fill = new SolidBrush(sel ? Mix(Accent, Card, 19) : Card))
                e.Graphics.FillRectangle(fill, r);
            TextRenderer.DrawText(e.Graphics, stars.Contains(a.Link) ? "★" : "•", Font,
                                  new Point(12, r.Top + 12), Accent);
            TextRenderer.DrawText(e.Graphics, a.Title, Font, new Rectangle(43, r.Top, 337, r.Height), Ink,
                                  TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                                      TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(e.Graphics, a.Store, Font, new Point(396, r.Top + 12), Stone);
        };
        list.DoubleClick += (s, e) => Run(StartGame);
        filter.TextChanged += (s, e) => ShowGames();
        only.CheckedChanged += (s, e) => ShowGames();
        B(T("Oyunu başlat", "Launch game"), 598, 174, 194, StartGame, true);
        B(T("Favoriyi değiştir", "Toggle favorite"), 598, 229, 194,
          () =>
          {
              Game a = list.SelectedItem as Game;
              if (a == null)
                  return;
              if (!stars.Add(a.Link))
                  stars.Remove(a.Link);
              Keep("stars", string.Join("\n", stars));
              ShowGames();
              list.SelectedItem = a;
          });
        B(T("EXE ekle", "Add EXE"), 598, 284, 194,
          () =>
          {
              string p = Pick("Windows|*.exe");
              if (p == null)
                  return;
              Manual(p);
              Keep("manual",
                   string.Join("\n",
                               games.Where(a => a.Link.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                                   .Select(a => a.Link)));
              ShowGames();
          });
        B(T("Yeniden tara", "Rescan"), 598, 339, 194, Scan);
        L("Steam  +  Epic Games", 598, 397, 195, 46, 14, true, Accent);
        Shown += (s, e) => Run(Scan);
    }
    static void Test()
    {
        Assert(Steam("\"appid\" \"456\" \"name\" \"One\"").Link == "steam://rungameid/456");
        Assert(Steam("\"appid\" \"bad\"") == null);
        Assert(Epic("{\"AppName\":\"App X\",\"DisplayName\":\"X\"}").Link.Contains("App%20X"));
        Assert(Epic("{}") == null);
    }
}
}
