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
[assembly:System.Reflection.AssemblyProduct("PixelMint")]
namespace PixelMint
{
class App : Form
{
    const string Brand = "PixelMint";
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
                 Accent = ColorTranslator.FromHtml("#acdf73");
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
            TextRenderer.DrawText(g, "P", f, new Rectangle(28, 24, 53, 53), Navy,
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
        L(T("Çevrimdışı arka plan kaldırma", "Local background removal"), 99, 55, 575, 28, 15, false, Stone);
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

    const string Origin = "https://github.com/danielgatis/rembg/releases/download/v0.0.0/u2netp.onnx";
    const string Digest = "309c8469258dda742793dce0ebea8e6dd393174f89934733ecc8b14c76f4ddd8";
    const int Side = 320, N = 102400;
    Bitmap source, output;
    PictureBox preview;
    bool busy;
    static bool ValidModel(string p)
    {
        if (!File.Exists(p))
            return false;
        using (var h = SHA256.Create()) using (var f = File.OpenRead(p)) return BitConverter
                .ToString(h.ComputeHash(f))
                .Replace("-", "")
                .ToLowerInvariant() == Digest;
    }
    static float[] Prepare(Bitmap src)
    {
        float[] x = new float[N * 3];
        using (var b = new Bitmap(src, Side, Side))
        {
            for (int i = 0; i < N; i++)
            {
                var c = b.GetPixel(i % Side, i / Side);
                x[i] = (c.R / 255f - .485f) / .229f;
                x[i + N] = (c.G / 255f - .456f) / .224f;
                x[i + 2 * N] = (c.B / 255f - .406f) / .225f;
            }
        }
        return x;
    }
    static float[] Infer(string path, float[] data)
    {
        using (var model = Windows.AI.MachineLearning.LearningModel.LoadFromFilePath(path)) using (
            var sess = new Windows.AI.MachineLearning.LearningModelSession(model))
        {
            var bindings = new Windows.AI.MachineLearning.LearningModelBinding(sess);
            var tensor =
                Windows.AI.MachineLearning.TensorFloat.CreateFromArray(new long[] { 1, 3, Side, Side }, data);
            bindings.Bind("input.1", tensor);
            var result = sess.Evaluate(bindings, "PixelMint");
            return ((Windows.AI.MachineLearning.TensorFloat)result.Outputs["1959"])
                .GetAsVectorView()
                .ToArray();
        }
    }
    static Bitmap Apply(Bitmap src, float[] values)
    {
        if (values.Length != N)
            throw new InvalidDataException();
        using (var m = new Bitmap(Side, Side))
        {
            for (int i = 0; i < N; i++)
            {
                int c = Math.Max(0, Math.Min(255, (int)Math.Round(values[i] * 255)));
                m.SetPixel(i % Side, i / Side, Color.FromArgb(c, c, c));
            }
            using (var mask = new Bitmap(src.Width, src.Height))
            {
                using (var g = Graphics.FromImage(mask))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    using (var a = new ImageAttributes())
                    {
                        a.SetWrapMode(WrapMode.TileFlipXY);
                        g.DrawImage(m, new Rectangle(0, 0, src.Width, src.Height), 0, 0, Side, Side,
                                    GraphicsUnit.Pixel, a);
                    }
                }
                var b = new Bitmap(src);
                var rect = new Rectangle(Point.Empty, src.Size);
                var px = b.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
                var mp = mask.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    var row = new byte[src.Width * 4];
                    var alpha = new byte[row.Length];
                    for (int y = 0; y < src.Height; y++)
                    {
                        var pos = IntPtr.Add(px.Scan0, y * px.Stride);
                        Marshal.Copy(pos, row, 0, row.Length);
                        Marshal.Copy(IntPtr.Add(mp.Scan0, y * mp.Stride), alpha, 0, row.Length);
                        for (int k = 3; k < row.Length; k += 4)
                            row[k] = (byte)(row[k] * alpha[k - 3] / 255);
                        Marshal.Copy(row, 0, pos, row.Length);
                    }
                }
                finally
                {
                    b.UnlockBits(px);
                    mask.UnlockBits(mp);
                }
                return b;
            }
        }
    }
    async void Cut()
    {
        if (busy || source == null)
            return;
        busy = true;
        try
        {
            string model = FileAt("u2netp.onnx");
            if (!ValidModel(model))
            {
                if (!Ask(T("İlk kullanım için GitHub’dan 4,4 MB U²-Net modelini indir? Fotoğraf gönderilmez.",
                           "Download the 4.4 MB U²-Net model from GitHub? No photo is sent.")))
                    return;
                Say(T("Model indiriliyor…", "Downloading model…"));
                string tmp = model + ".download";
                using (var c = new WebClient()) await c.DownloadFileTaskAsync(new Uri(Origin), tmp);
                if (!ValidModel(tmp))
                {
                    File.Delete(tmp);
                    throw new InvalidDataException("SHA-256 mismatch");
                }
                if (File.Exists(model))
                    File.Replace(tmp, model, null);
                else
                    File.Move(tmp, model);
            }
            Say(T("Yerel model çalışıyor…", "Running locally…"));
            var result = await Task.Run(() => Apply(source, Infer(model, Prepare(source))));
            preview.Image = result;
            if (output != null)
                output.Dispose();
            output = result;
            Say(T("PNG olarak kaydedebilirsin.", "Ready to export as PNG."));
        }
        catch (Exception e)
        {
            Say(T("İşlem başarısız", "Operation failed"));
            Error(e);
        }
        finally
        {
            busy = false;
        }
    }
    void Setup()
    {
        preview =
            Put(new PictureBox { SizeMode = PictureBoxSizeMode.Zoom, BackColor = Card }, 28, 126, 470, 336);
        var empty = L(T("JPG veya PNG seç", "Choose a JPG or PNG"), 65, 263, 340, 55, 24, true, Stone);
        empty.BackColor = Card;
        empty.BringToFront();
        L(T("GÖRSEL", "IMAGE"), 526, 124, 260, 32, 14, true, Accent);
        B(T("Görsel aç", "Open image"), 526, 171, 266,
          () =>
          {
              if (busy)
                  return;
              var path = Pick("JPEG / PNG|*.jpg;*.jpeg;*.png");
              if (path == null)
                  return;
              using (var img = Image.FromFile(path))
              {
                  if ((long)img.Width * img.Height > 24000000)
                      throw new Exception("Max 24 MP");
                  var fresh = new Bitmap(img);
                  empty.Hide();
                  preview.Image = fresh;
                  if (source != null)
                      source.Dispose();
                  if (output != null)
                      output.Dispose();
                  output = null;
                  source = fresh;
                  Say(img.Width + " × " + img.Height);
              }
          });
        B(T("Arka planı kaldır", "Remove background"), 526, 227, 266, Cut, true);
        B(T("Önce / sonra", "Before / after"), 526, 283, 266,
          () =>
          {
              if (output != null && !busy)
                  preview.Image = preview.Image == source ? output : source;
          });
        B(T("PNG kaydet", "Save PNG"), 526, 339, 266,
          () =>
          {
              if (output == null || busy)
                  return;
              using (var d = new SaveFileDialog { Filter = "PNG|*.png",
                                                  FileName = "PixelMint.png" }) if (d.ShowDialog() ==
                                                                                    DialogResult.OK)
              {
                  using (var f = new FileStream(d.FileName, FileMode.CreateNew))
                      output.Save(f, ImageFormat.Png);
                  Say(d.FileName);
              }
          });
        L(T("İlk kullanımda model indirilir. Sonraki işlemler çevrimdışı.",
            "One model download. Works offline afterwards."),
          526, 394, 265, 72, 14, false, Stone);
        FormClosing += (s, e) => e.Cancel = busy;
        FormClosed += (s, e) =>
        {
            if (source != null)
                source.Dispose();
            if (output != null)
                output.Dispose();
        };
    }
    static void Test()
    {
        using (var b = new Bitmap(32, 32))
        {
            b.SetPixel(14, 14, Color.Red);
            Assert(Prepare(b).Length == N * 3);
            using (var dest = Apply(b, new float[N])) Assert(dest.GetPixel(14, 14).A == 0);
            using (var dest = Apply(b, Enumerable.Repeat(1f, N).ToArray()))
                Assert(dest.GetPixel(14, 14).A >= 250);
        }
    }
}
}
