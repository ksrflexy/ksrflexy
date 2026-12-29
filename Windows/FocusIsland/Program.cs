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
[assembly:System.Reflection.AssemblyProduct("FocusIsland")]
namespace FocusIsland
{
class App : Form
{
    const string Brand = "FocusIsland";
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
                 Accent = ColorTranslator.FromHtml("#f7c571");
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
            TextRenderer.DrawText(g, "F", f, new Rectangle(28, 24, 53, 53), Navy,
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
        L(T("Odak sayacı, medya tuşları ve pil durumu", "Focus timer, media keys and battery status"), 99, 55,
          575, 28, 15, false, Stone);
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

    [DllImport("user32.dll")]
    static extern void keybd_event(byte key, byte scan, uint flags, UIntPtr extra);
    static void Media(byte key)
    {
        keybd_event(key, 0, 1, UIntPtr.Zero);
        keybd_event(key, 0, 3, UIntPtr.Zero);
    }
    Form island;
    Label mini, time, battery;
    Button play;
    Stopwatch watch = new Stopwatch();
    int minutes = 25;
    bool completed;
    static string Format(int seconds)
    {
        seconds = Math.Max(0, seconds);
        return (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
    }
    void ResetClock(int m)
    {
        minutes = m;
        if (island != null)
            island.BackColor = Navy;
        watch.Reset();
        completed = false;
        RefreshClock();
    }
    void Toggle()
    {
        if (completed)
            ResetClock(minutes);
        if (watch.IsRunning)
            watch.Stop();
        else
            watch.Start();
        RefreshClock();
    }
    void RefreshClock()
    {
        int left = minutes * 60 - (int)watch.Elapsed.TotalSeconds;
        if (left <= 0 && !completed)
        {
            watch.Stop();
            completed = true;
            System.Media.SystemSounds.Asterisk.Play();
            if (island != null)
            {
                island.BackColor = Mix(Accent, Navy, 25);
                island.BringToFront();
            }
            Say(T("Süre doldu. Kısa bir mola ver!", "Time's up. Take a break!"));
        }
        time.Text = Format(left);
        play.Text = watch.IsRunning ? T("Duraklat", "Pause")
                    : completed     ? T("Tekrar", "Repeat")
                                    : T("Başlat", "Start");
        float b = -1;
        if (Environment.OSVersion.Platform == PlatformID.Win32NT &&
            SystemInformation.PowerStatus.BatteryChargeStatus != BatteryChargeStatus.NoSystemBattery)
            b = SystemInformation.PowerStatus.BatteryLifePercent;
        battery.Text = b >= 0 && b <= 1 ? Math.Round(b * 100) + "%" : T("Masaüstü", "Desktop");
        if (island != null)
        {
            mini.Text = (completed ? T("Bitti", "Done") : time.Text) + "    •    " + battery.Text;
            mini.ForeColor = watch.IsRunning ? Accent : Ink;
        }
    }
    void MakeIsland()
    {
        if (island != null)
        {
            island.Close();
            return;
        }
        island = new Form { FormBorderStyle = FormBorderStyle.None,
                            BackColor = Navy,
                            Size = new Size(412, 64),
                            TopMost = true,
                            ShowInTaskbar = false,
                            StartPosition = FormStartPosition.Manual,
                            Text = Brand };
        var area = Screen.FromControl(this).WorkingArea;
        island.Location = new Point(area.X + (area.Width - 412) / 2, area.Y + 12);
        using (var path = Round(new Rectangle(0, 0, 412, 64), 56)) island.Region = new Region(path);
        mini = new Label { Location = new Point(14, 5), Size = new Size(163, 54),
                           TextAlign = ContentAlignment.MiddleCenter, Font = Face(15, true),
                           Cursor = Cursors.SizeAll };
        island.Controls.Add(mini);
        Point start = Point.Empty;
        mini.MouseDown += (s, e) => start = e.Location;
        mini.MouseMove += (s, e) =>
        {
            if (e.Button == MouseButtons.Left)
                island.Location = new Point(island.Left + e.X - start.X, island.Top + e.Y - start.Y);
        };
        string[] labels = { "◀", "▶Ⅱ", "▶", "◷", "×" };
        Action[] ops = { () => Media(177), () => Media(179), () => Media(176), Toggle, () => island.Close() };
        for (int i = 0; i < 5; i++)
        {
            Action fn = ops[i];
            var k = new Button { Bounds = new Rectangle(179 + i * 43, 11, 40, 42),
                                 FlatStyle = FlatStyle.Flat,
                                 BackColor = Navy,
                                 ForeColor = i == 3 ? Accent : Ink,
                                 Text = labels[i],
                                 Font = Face(16, true) };
            k.FlatAppearance.BorderSize = 0;
            k.Click += (s, e) => Run(fn);
            island.Controls.Add(k);
        }
        island.FormClosed += (s, e) => island = null;
        island.Show();
        RefreshClock();
    }
    void Setup()
    {
        L(T("ODAK SÜRESİ", "FOCUS SESSION"), 28, 126, 420, 30, 14, true, Accent);
        time = L("25:00", 22, 153, 405, 120, 73, true);
        battery = L("", 496, 166, 262, 54, 32, true);
        L(T("PİL DURUMU", "BATTERY"), 496, 126, 260, 30, 14, true, Accent);
        L(T("Müzik kontrolü", "Media controls"), 496, 230, 280, 36, 17, true);
        B("◀", 496, 275, 89, () => Media(177));
        B("▶Ⅱ", 599, 275, 89, () => Media(179));
        B("▶", 702, 275, 90, () => Media(176));
        int i = 0;
        foreach (int t in new[] { 5, 15, 25, 50 })
        {
            int m = t;
            B(m + T(" dk", " min"), 28 + 103 * i++, 275, 91, () => ResetClock(m));
        }
        play = B("", 28, 338, 194, Toggle, true);
        B(T("Sıfırla", "Reset"), 234, 338, 194, () => ResetClock(minutes));
        B(T("Adayı aç / kapat", "Toggle island"), 496, 338, 296, MakeIsland, true);
        L(T("Ada açıkken ana pencereyi küçültebilirsin. Taşımak için süreyi sürükle. ◷ sayacı yönetir.",
            "Minimize this window while the island is open. Drag the time to move it. ◷ toggles the timer."),
          28, 407, 755, 58, 15, false, Stone);
        TickEvery(400, RefreshClock);
        Shown += (s, e) => Run(RefreshClock);
        FormClosed += (s, e) =>
        {
            if (island != null)
                island.Close();
        };
    }
    static void Test() { Assert(Format(1500) == "25:00" && Format(-1) == "00:00" && Format(59) == "00:59"); }
}
}
