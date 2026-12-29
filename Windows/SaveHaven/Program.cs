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
[assembly:System.Reflection.AssemblyProduct("SaveHaven")]
namespace SaveHaven
{
class App : Form
{
    const string Brand = "SaveHaven";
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
                 Accent = ColorTranslator.FromHtml("#60e2ba");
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
            TextRenderer.DrawText(g, "S", f, new Rectangle(28, 24, 53, 53), Navy,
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
        L(T("Oyun kayıtları için sürümlü ZIP yedekleri", "Versioned ZIP backups for game saves"), 99, 55, 575,
          28, 15, false, Stone);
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

    string source;
    ListBox versions;
    Label target;
    bool busy;
    static bool Inside(string parent, string child)
    {
        return (Path.GetFullPath(child).TrimEnd('\\', '/') + Path.DirectorySeparatorChar)
            .StartsWith(Path.GetFullPath(parent).TrimEnd('\\', '/') + Path.DirectorySeparatorChar,
                        StringComparison.OrdinalIgnoreCase);
    }
    static IEnumerable<string> Walk(string root)
    {
        foreach (string s in Directory.EnumerateFileSystemEntries(root))
        {
            var a = File.GetAttributes(s);
            if ((a & FileAttributes.ReparsePoint) != 0)
                continue;
            if ((a & FileAttributes.Directory) != 0)
            {
                foreach (var f in Walk(s))
                    yield return f;
            }
            else
                yield return s;
        }
    }
    static string Snapshot(string root, string dest)
    {
        if (Inside(root, dest) || Inside(dest, root))
            throw new IOException(
                T("Kayıt ve yedek klasörlerini ayır.", "Choose separate source and backup folders."));
        Directory.CreateDirectory(dest);
        string path = Path.Combine(dest, DateTime.Now.ToString("yyyy-MM-dd  HH-mm-ss") + "_" +
                                             Guid.NewGuid().ToString("N").Substring(0, 6) + ".zip");
        string tmp = path + ".partial";
        try
        {
            long total = 0;
            int count = 0;
            using (var z = ZipFile.Open(tmp, ZipArchiveMode.Create))
            {
                foreach (var f in Walk(root))
                {
                    total += new FileInfo(f).Length;
                    if (total > 2147483648L || ++count > 10000)
                        throw new IOException(
                            T("Sınır 2 GiB ve 10.000 dosya.", "Limit of 2 GiB and 10,000 files."));
                    z.CreateEntryFromFile(f,
                                          f.Substring(root.TrimEnd('\\', '/').Length + 1).Replace('\\', '/'));
                }
                if (count == 0)
                    throw new IOException(T("Klasör boş.", "Empty folder."));
            }
            File.Move(tmp, path);
            return path;
        }
        finally
        {
            if (File.Exists(tmp))
                File.Delete(tmp);
        }
    }
    static string Restore(string zip, string dir)
    {
        string dest = Path.Combine(dir, "SaveHaven-" + Guid.NewGuid().ToString("N").Substring(0, 10));
        using (var z = ZipFile.OpenRead(zip))
        {
            long n = 0;
            if (z.Entries.Count > 10000)
                throw new InvalidDataException();
            foreach (var e in z.Entries)
            {
                if (e.FullName.Contains(":") || e.FullName.Split('/', '\\').Any(v => v == ".." || v == "") ||
                    !Inside(dest, Path.Combine(dest, e.FullName)) || e.Length > 2147483648L - n)
                    throw new InvalidDataException();
                n += e.Length;
            }
            if (Directory.Exists(dest))
                throw new IOException();
            z.ExtractToDirectory(dest);
        }
        return dest;
    }
    string Vault()
    {
        using (var h = SHA256.Create()) return Path.Combine(
            Home, "Backups",
            BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(source.ToUpperInvariant())))
                .Replace("-", "")
                .Substring(0, 20));
    }
    void ReloadList()
    {
        versions.Items.Clear();
        target.Text =
            source == "" ? T("Bir oyunun kayıt klasörünü seç", "Select one game's save folder") : source;
        if (source != "" && Directory.Exists(Vault()))
            foreach (string p in Directory.GetFiles(Vault(), "*.zip").OrderByDescending(x => x))
                versions.Items.Add(Path.GetFileName(p));
        if (versions.Items.Count > 0)
            versions.SelectedIndex = 0;
    }
    async void Work(bool restore)
    {
        if (busy || source == "" || restore && versions.SelectedIndex < 0)
            return;
        busy = true;
        try
        {
            string path = source, store = Vault();
            string selected = restore ? Path.Combine(store, versions.SelectedItem.ToString()) : null;
            string folder =
                restore ? Folder(T("Yeni klasör buraya oluşturulacak.", "A new folder will be created here."))
                        : null;
            if (restore && (folder == null || Inside(path, folder) || Inside(store, folder)))
            {
                Say(T("Kayıt ve yedeklerin dışında bir konum seç.",
                      "Choose a location outside saves and backups."));
                return;
            }
            Say(T("İşleniyor…", "Working…"));
            var result = await Task.Run(() => restore ? Restore(selected, folder) : Snapshot(path, store));
            ReloadList();
            Say(T("Tamamlandı • ", "Finished • ") + result);
            if (restore)
                OpenDir(result);
        }
        catch (Exception e)
        {
            Say(e.Message);
            if (restore)
                Error(e);
        }
        finally
        {
            busy = false;
        }
    }
    void Setup()
    {
        source = Read("folder");
        L(T("KAYIT KLASÖRÜ", "SAVE FOLDER"), 28, 117, 400, 23, 13, true, Accent);
        target = L("", 28, 143, 556, 38, 17, true);
        B(T("Klasörü seç", "Browse"), 610, 132, 182,
          () =>
          {
              if (busy)
                  return;
              string p = Folder(T("Yalnızca oyun kayıtlarını seç", "Choose only a game's saves"));
              if (p == null || Inside(p, Home) || Inside(Home, p))
                  return;
              Keep("folder", p);
              source = p;
              ReloadList();
          });
        L(T("Sürüm geçmişi", "Version history"), 28, 199, 305, 36, 20, true);
        versions = Put(new ListBox { BackColor = Card, ForeColor = Ink, BorderStyle = BorderStyle.None,
                                     IntegralHeight = false, Font = Face(17) },
                       28, 246, 443, 212);
        B(T("Şimdi yedekle", "Back up now"), 494, 246, 298, () => Work(false), true);
        B(T("Yeni klasöre geri yükle", "Restore to a new folder"), 494, 302, 298, () => Work(true));
        B(T("Yedekleri göster", "Show backups"), 494, 357, 298,
          () =>
          {
              if (source != "")
                  OpenDir(Vault());
          });
        var auto =
            Check(T("Açıkken 30 dakikada bir yedekle", "Back up every 30 min while open"), 494, 420, 298);
        TickEvery(1800000, () =>
                           {
                               if (auto.Checked)
                                   Work(false);
                           });
        FormClosing += (s, e) =>
        {
            if (busy)
                e.Cancel = true;
        };
        ReloadList();
        Say(T("Yedekler yerel diskte tutulur. Eski sürümler otomatik silinmez.",
              "Backups stay on your drive. Old versions are kept."));
    }
    static void Test()
    {
        string tmp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        string root = Path.Combine(tmp, "game");
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "slot.dat"), "a");
            var z = Snapshot(root, Path.Combine(tmp, "z"));
            File.WriteAllText(Path.Combine(root, "slot.dat"), "b");
            string d = Restore(z, tmp);
            Assert(File.ReadAllText(Path.Combine(d, "slot.dat")) == "a" &&
                   File.ReadAllText(Path.Combine(root, "slot.dat")) == "b");
            Assert(!Inside(root, tmp));
            bool failed = false;
            try
            {
                Snapshot(root, Path.Combine(root, "nested"));
            }
            catch (IOException)
            {
                failed = true;
            }
            Assert(failed);
            var bad = Path.Combine(tmp, "bad.zip");
            using (var a = ZipFile.Open(bad, ZipArchiveMode.Create)) a.CreateEntry("../escape");
            failed = false;
            try
            {
                Restore(bad, tmp);
            }
            catch (InvalidDataException)
            {
                failed = true;
            }
            Assert(failed);
        }
        finally
        {
            Directory.Delete(tmp, true);
        }
    }
}
}
