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
[assembly:System.Reflection.AssemblyProduct("Glassora")]
namespace Glassora
{
class App : Form
{
    const string Brand = "Glassora";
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
                 Accent = ColorTranslator.FromHtml("#f8a6cb");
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
        L(T("Masaüstüne özel saat ve uygulama çubuğu", "Custom desktop clock and app dock"), 99, 55, 575, 28,
          15, false, Stone);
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

    Form dock;
    ListBox items;
    ComboBox palette, edge;
    TrackBar opacity;
    CheckBox top;
    Label clock;
    static Color[] colors = { Color.FromArgb(41, 36, 65), Color.FromArgb(20, 45, 61),
                              Color.FromArgb(48, 32, 41), Color.FromArgb(15, 17, 23) };
    void CloseDock()
    {
        if (dock != null)
            dock.Close();
    }
    static int Span(int n) { return 174 + Math.Min(8, n) * 66; }
    void Apply()
    {
        CloseDock();
        int w = Span(items.Items.Count);
        dock = new Form { FormBorderStyle = FormBorderStyle.None,
                          Text = Brand,
                          ShowInTaskbar = false,
                          Size = new Size(w, 78),
                          StartPosition = FormStartPosition.Manual,
                          TopMost = top.Checked,
                          Opacity = opacity.Value / 100.0,
                          BackColor = colors[palette.SelectedIndex] };
        var area = Screen.FromControl(this).WorkingArea;
        dock.Location = new Point(area.Left + (area.Width - w) / 2,
                                  edge.SelectedIndex == 0 ? area.Bottom - 96 : area.Top + 18);
        using (var r = Round(new Rectangle(0, 0, w, 78), 36)) dock.Region = new Region(r);
        clock = new Label { Text = DateTime.Now.ToString("HH:mm"),     ForeColor = Ink,
                            TextAlign = ContentAlignment.MiddleCenter, Font = Face(26, true),
                            Bounds = new Rectangle(9, 5, 108, 68),     Cursor = Cursors.SizeAll };
        dock.Controls.Add(clock);
        Point pt = Point.Empty;
        clock.MouseDown += (s, e) => pt = e.Location;
        clock.MouseMove += (s, e) =>
        {
            if (e.Button == MouseButtons.Left)
                dock.Location = new Point(dock.Left + e.X - pt.X, dock.Top + e.Y - pt.Y);
        };
        var tip = new ToolTip();
        dock.FormClosed += (s, e) =>
        {
            tip.Dispose();
            dock = null;
        };
        int i = 0;
        foreach (string p in items.Items)
        {
            string file = p;
            var b = new Button { Bounds = new Rectangle(118 + i++ * 66, 11, 56, 56),
                                 FlatStyle = FlatStyle.Flat,
                                 ForeColor = Ink,
                                 BackColor = Mix(Ink, dock.BackColor, 10),
                                 Text = Path.GetFileName(p).Substring(0, 1).ToUpperInvariant(),
                                 Font = Face(21, true) };
            b.FlatAppearance.BorderSize = 0;
            if (File.Exists(p))
            {
                using (var icon = Icon.ExtractAssociatedIcon(p)) if (icon != null)
                {
                    b.Text = "";
                    b.Image = icon.ToBitmap();
                    b.Disposed += (s, e) => b.Image.Dispose();
                }
            }
            b.Click += (s, e) =>
                Run(() =>
                    {
                        if (Valid(file) && File.Exists(file) && Ask(T("Açılsın mı?", "Open?") + "\n" + file))
                            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
                        else
                            Say(T("Dosya bulunamadı.", "File missing."));
                    });
            dock.Controls.Add(b);
            tip.SetToolTip(b, Path.GetFileName(file));
        }
        var x = new Button { Text = "×", FlatStyle = FlatStyle.Flat, Font = Face(20), ForeColor = Ink,
                             Bounds = new Rectangle(w - 51, 18, 40, 42) };
        x.FlatAppearance.BorderSize = 0;
        x.Click += (s, e) => CloseDock();
        dock.Controls.Add(x);
        dock.Show();
        Keep("settings",
             string.Join(",", palette.SelectedIndex, edge.SelectedIndex, opacity.Value, top.Checked ? 1 : 0));
        Keep("pins", string.Join("\n", items.Items.Cast<string>()));
        Say(T("Saati sürükleyerek taşı. Ayarlar kaydedildi.", "Drag the clock to move. Settings saved."));
    }
    static bool Valid(string p)
    {
        return Path.IsPathRooted(p) &&
               new[] { ".exe", ".lnk" }.Contains(Path.GetExtension(p).ToLowerInvariant());
    }
    void Setup()
    {
        L(T("Görünüm", "Appearance"), 28, 116, 320, 45, 22, true);
        L(T("Renk", "Color"), 28, 178, 105, 32);
        palette = Choices(139, 179, 217, "Iris", "Glacier", "Rose", "Carbon");
        L(T("Yerleşim", "Position"), 28, 236, 108, 32);
        edge = Choices(139, 238, 217, T("Alt", "Bottom"), T("Üst", "Top"));
        L(T("Opaklık", "Opacity"), 28, 294, 110, 30);
        opacity = Put(new TrackBar { Minimum = 55, Maximum = 100, Value = 95, TickFrequency = 5 }, 136, 291,
                      223, 42);
        top = Check(T("Her zaman üstte", "Always on top"), 28, 344, 326, true);
        L(T("Kısayollar   /   en çok 8", "Shortcuts   /   up to 8"), 397, 116, 395, 45, 20, true);
        items = Put(new ListBox { BackColor = Card, ForeColor = Ink, BorderStyle = BorderStyle.None,
                                  IntegralHeight = false, HorizontalScrollbar = true },
                    397, 174, 395, 195);
        foreach (var p in Read("pins").Split('\n').Where(Valid).Take(8))
            items.Items.Add(p);
        var opts = Read("settings").Split(',');
        if (opts.Length == 4 && opts.All(s => Regex.IsMatch(s, @"^\d{1,3}$")))
        {
            palette.SelectedIndex = Math.Min(3, int.Parse(opts[0]));
            edge.SelectedIndex = Math.Min(1, int.Parse(opts[1]));
            opacity.Value = Math.Max(55, Math.Min(100, int.Parse(opts[2])));
            top.Checked = opts[3] == "1";
        }
        B(T("Çubuğu uygula", "Apply dock"), 28, 412, 211, Apply, true);
        B(T("Gizle", "Hide"), 250, 412, 106, CloseDock);
        B(T("Kısayol ekle", "Add shortcut"), 397, 412, 192,
          () =>
          {
              if (items.Items.Count >= 8)
                  return;
              using (var d =
                         new OpenFileDialog {
                             Filter = "Windows|*.exe;*.lnk", DereferenceLinks = false
                         }) if (d.ShowDialog() == DialogResult.OK && Valid(d.FileName) &&
                                !items.Items.Contains(d.FileName)) items.Items.Add(d.FileName);
          });
        B(T("Listeden kaldır", "Unpin"), 600, 412, 192,
          () =>
          {
              if (items.SelectedIndex >= 0)
                  items.Items.RemoveAt(items.SelectedIndex);
          });
        TickEvery(1000, () =>
                        {
                            if (dock != null)
                                clock.Text = DateTime.Now.ToString("HH:mm");
                        });
        FormClosed += (s, e) => CloseDock();
        Say(T("Güvendiğin uygulamaları ekle. Uygula ile düzeni kaydet.",
              "Add trusted apps. Apply to save your layout."));
    }
    static void Test()
    {
        Assert(Span(0) == 174 && Span(9) == 702);
        Assert(!Valid("x.cmd") && Valid(Path.GetFullPath("tool.EXE")));
    }
}
}
