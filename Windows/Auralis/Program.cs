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
[assembly:System.Reflection.AssemblyProduct("Auralis")]
namespace Auralis
{
class App : Form
{
    const string Brand = "Auralis";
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
                 Accent = ColorTranslator.FromHtml("#83dbfe");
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
            TextRenderer.DrawText(g, "A", f, new Rectangle(28, 24, 53, 53), Navy,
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
        L(T("Canlı mikrofon filtresi ve ses yönlendirme", "Live microphone filtering and audio routing"), 99,
          55, 575, 28, 15, false, Stone);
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

    const string DLL = "winmm.dll";
    const int Samples = 1024;
    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    struct Format
    {
        public ushort pcm, channels;
        public uint rate, bytes;
        public ushort align, bits, extra;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Header
    {
        public IntPtr ptr;
        public uint size, used;
        public UIntPtr user;
        public uint flags, loops;
        public IntPtr next, reserved;
    }
    [DllImport(DLL)]
    static extern uint waveInOpen(out IntPtr h, uint id, ref Format fmt, IntPtr cb, IntPtr ctx, uint flags);
    [DllImport(DLL)]
    static extern uint waveOutOpen(out IntPtr h, uint id, ref Format fmt, IntPtr cb, IntPtr ctx, uint flags);
    [DllImport(DLL)]
    static extern uint waveOutGetNumDevs();
    [DllImport(DLL)]
    static extern uint waveOutGetDevCapsW(UIntPtr id, IntPtr caps, uint size);
    [DllImport(DLL)]
    static extern uint waveInPrepareHeader(IntPtr h, IntPtr p, int n);
    [DllImport(DLL)]
    static extern uint waveOutPrepareHeader(IntPtr h, IntPtr p, int n);
    [DllImport(DLL)]
    static extern uint waveInUnprepareHeader(IntPtr h, IntPtr p, int n);
    [DllImport(DLL)]
    static extern uint waveOutUnprepareHeader(IntPtr h, IntPtr p, int n);
    [DllImport(DLL)]
    static extern uint waveInAddBuffer(IntPtr h, IntPtr p, int n);
    [DllImport(DLL)]
    static extern uint waveOutWrite(IntPtr h, IntPtr p, int n);
    [DllImport(DLL)]
    static extern uint waveInStart(IntPtr h);
    [DllImport(DLL)]
    static extern uint waveInReset(IntPtr h);
    [DllImport(DLL)]
    static extern uint waveOutReset(IntPtr h);
    [DllImport(DLL)]
    static extern uint waveInClose(IntPtr h);
    [DllImport(DLL)]
    static extern uint waveOutClose(IntPtr h);
    static int H = Marshal.SizeOf(typeof(Header));
    class Buffer
    {
        public IntPtr ptr = Marshal.AllocHGlobal(Samples * 2), header = Marshal.AllocHGlobal(H);
        public bool prepared, played;
        public Buffer()
        {
            Marshal.StructureToPtr(new Header { ptr = ptr, size = Samples * 2 }, header, false);
        }
        public Header Value
        {
            get {
                return (Header)Marshal.PtrToStructure(header, typeof(Header));
            }
        }
        public bool Done
        {
            get {
                return (Value.flags & 1) != 0;
            }
        }
        public void Free()
        {
            Marshal.FreeHGlobal(ptr);
            Marshal.FreeHGlobal(header);
        }
    }
    class Gate
    {
        double previous, high, gain;
        public double Filter(short[] x, double threshold)
        {
            double sum = 0;
            for (int i = 0; i < x.Length; i++)
            {
                double y = .987 * (high + x[i] - previous);
                previous = x[i];
                high = y;
                sum += y * y;
                x[i] = (short)Math.Max(-32768, Math.Min(32767, y));
            }
            double rms = Math.Sqrt(sum / x.Length) / 32768.0;
            double target = Math.Min(1, Math.Pow(rms / Math.Pow(10, threshold / 20), 2));
            double k = target > gain ? .02 : .00055;
            for (int i = 0; i < x.Length; i++)
            {
                gain += (target - gain) * k;
                x[i] = (short)(x[i] * gain);
            }
            return 20 * Math.Log10(Math.Max(0.00001, rms));
        }
    }
    IntPtr input, output;
    List<Buffer> ins = new List<Buffer>(), outs = new List<Buffer>();
    int cursor;

    // Two 512-sample hops per buffer. A square-root Hann window is used
    // twice so adjacent frames sum to unity when attenuation is disabled.
    class NoisePrint
    {
        const int Half = Samples / 2;
        readonly double[] re = new double[Samples], im = new double[Samples], window = new double[Samples],
                          prev = new double[Half], tail = new double[Half], profile = new double[Samples],
                          cos = new double[Half], sin = new double[Half], smooth = new double[Samples];
        public int Remaining = 188;
        public NoisePrint()
        {
            for (int j = 0; j < Samples; j++)
            {
                window[j] = Math.Sin(Math.PI * j / Samples);
                smooth[j] = 1;
                if (j < Half)
                {
                    cos[j] = Math.Cos(2 * Math.PI * j / Samples);
                    sin[j] = Math.Sin(2 * Math.PI * j / Samples);
                }
            }
        }
        void Fft(bool inverse)
        {
            for (int i = 1, j = 0; i < Samples; i++)
            {
                int b = Half;
                while ((j & b) != 0)
                {
                    j ^= b;
                    b >>= 1;
                }
                j ^= b;
                if (i < j)
                {
                    double r = re[i], v = im[i];
                    re[i] = re[j];
                    im[i] = im[j];
                    re[j] = r;
                    im[j] = v;
                }
            }
            for (int size = 2; size <= Samples; size *= 2)
            {
                for (int a = 0; a < Samples; a += size)
                    for (int k = 0; k < size / 2; k++)
                    {
                        int x = a + k, y = x + size / 2, t = k * Samples / size;
                        double c = cos[t], s = inverse ? sin[t] : -sin[t];
                        double r = c * re[y] - s * im[y], v = c * im[y] + s * re[y];
                        re[y] = re[x] - r;
                        im[y] = im[x] - v;
                        re[x] += r;
                        im[x] += v;
                    }
            }
        }
        public void Clean(short[] samples)
        {
            for (int start = 0; start < Samples; start += Half)
            {
                Array.Clear(im, 0, Samples);
                for (int j = 0; j < Half; j++)
                {
                    re[j] = prev[j] * window[j];
                    prev[j] = samples[start + j];
                    re[j + Half] = prev[j] * window[j + Half];
                }
                Fft(false);
                for (int j = 0; j < Samples; j++)
                {
                    double power = re[j] * re[j] + im[j] * im[j];
                    if (Remaining > 0)
                        profile[j] += power / 188;
                    else
                    {
                        double mask = Math.Max(.08, 1 - 1.65 * profile[j] / (power + 1));
                        smooth[j] += (mask - smooth[j]) * .48;
                        re[j] *= smooth[j];
                        im[j] *= smooth[j];
                    }
                }
                Fft(true);
                for (int j = 0; j < Half; j++)
                {
                    double v = tail[j] + re[j] * window[j] / Samples;
                    tail[j] = re[j + Half] * window[j + Half] / Samples;
                    samples[start + j] = (short)Math.Max(-32768, Math.Min(32767, v));
                }
                if (Remaining > 0)
                    Remaining--;
            }
        }
    }

    NoisePrint profile;
    Gate gate;
    ComboBox devices;
    TrackBar threshold;
    Label db, meter, level;
    Button start;
    CheckBox listen;
    static void Ok(uint n)
    {
        if (n != 0)
            throw new InvalidOperationException(T("Ses aygıtı hatası • ", "Audio device error • ") + n);
    }
    void BeginAudio()
    {
        if (input != IntPtr.Zero)
        {
            StopAudio();
            return;
        }
        if (listen.Checked &&
            !Ask(T("Geri beslemeyi önlemek için kulaklık veya sanal ses kablosu kullan. Çıkışı başlat?",
                   "Use headphones or a virtual cable to avoid feedback. Start output?")))
            return;
        try
        {
            Format fmt =
                new Format { pcm = 1, channels = 1, rate = 48000, bytes = 96000, align = 2, bits = 16 };
            Ok(waveInOpen(out input, uint.MaxValue, ref fmt, IntPtr.Zero, IntPtr.Zero, 0));
            if (listen.Checked)
                Ok(waveOutOpen(out output, unchecked((uint)(devices.SelectedIndex - 1)), ref fmt, IntPtr.Zero,
                               IntPtr.Zero, 0));
            profile = null;
            gate = new Gate();
            cursor = 0;
            for (int i = 0; i < 8; i++)
            {
                var b = new Buffer();
                ins.Add(b);
                Ok(waveInPrepareHeader(input, b.header, H));
                b.prepared = true;
                Ok(waveInAddBuffer(input, b.header, H));
                if (output != IntPtr.Zero)
                {
                    b = new Buffer();
                    outs.Add(b);
                    Ok(waveOutPrepareHeader(output, b.header, H));
                    b.prepared = true;
                }
            }
            Ok(waveInStart(input));
            devices.Enabled = listen.Enabled = false;
            start.Text = T("Durdur", "Stop");
            Say(T("Mikrofon açık • Ses diske kaydedilmez", "Microphone on • No recording to disk"));
        }
        catch
        {
            StopAudio();
            throw;
        }
    }
    void StopAudio()
    {
        if (input != IntPtr.Zero)
            waveInReset(input);
        if (output != IntPtr.Zero)
            waveOutReset(output);
        foreach (var b in ins)
            if (!b.prepared || waveInUnprepareHeader(input, b.header, H) == 0)
                b.Free();
        foreach (var b in outs)
            if (!b.prepared || waveOutUnprepareHeader(output, b.header, H) == 0)
                b.Free();
        ins.Clear();
        outs.Clear();
        if (input != IntPtr.Zero)
            waveInClose(input);
        if (output != IntPtr.Zero)
            waveOutClose(output);
        input = output = IntPtr.Zero;
        devices.Enabled = listen.Enabled = true;
        start.Text = T("Başlat", "Start");
        Say(T("Mikrofon kapalı", "Microphone off"));
        meter.Width = 0;
        level.Text = "— dB";
    }
    short[] samples = new short[Samples];
    void Pump()
    {
        if (input == IntPtr.Zero)
            return;
        try
        {
            for (int k = 0; k < 8; k++)
            {
                var b = ins[cursor];
                if (!b.Done)
                    break;
                if (b.Value.used == Samples * 2)
                {
                    Marshal.Copy(b.ptr, samples, 0, Samples);
                    if (profile != null)
                    {
                        int before = profile.Remaining;
                        profile.Clean(samples);
                        if (before > 0 && profile.Remaining == 0)
                            Say(T("Ortam filtresi etkin • Mikrofon açık",
                                  "Noise profile applied • Microphone on"));
                    }
                    double v = gate.Filter(samples, threshold.Value);
                    meter.Width = Math.Max(0, Math.Min(600, (int)((v + 70) * 600 / 70)));
                    level.Text = v.ToString("0.0") + " dB";
                    var o = outs.FirstOrDefault(a => !a.played || a.Done);
                    if (o != null)
                    {
                        Marshal.Copy(samples, 0, o.ptr, Samples);
                        Ok(waveOutWrite(output, o.header, H));
                        o.played = true;
                    }
                }
                Ok(waveInAddBuffer(input, b.header, H));
                cursor = (cursor + 1) % 8;
            }
        }
        catch (Exception e)
        {
            StopAudio();
            Error(e);
        }
    }
    void Setup()
    {
        L(T("GİRİŞ   /   VARSAYILAN MİKROFON", "INPUT   /   DEFAULT MICROPHONE"), 28, 123, 530, 34, 14, true,
          Accent);
        level = L("— dB", 667, 155, 120, 40, 21, true);
        var track = Put(new Panel { BackColor = Card }, 28, 170, 600, 14);
        meter = new Label { BackColor = Accent, Height = 14, Width = 0 };
        track.Controls.Add(meter);
        L(T("Gürültü eşiği", "Noise threshold"), 28, 213, 295, 36, 19, true);
        db = L("−39 dB", 663, 213, 129, 40, 18, true, Accent);
        threshold = Put(new TrackBar { Minimum = -65, Maximum = -15, Value = -39, TickFrequency = 5 }, 20,
                        256, 765, 49);
        threshold.ValueChanged += (s, e) => db.Text = threshold.Value + " dB";
        listen = Check(T("Filtreli sesi çıkışa yönlendir", "Route filtered sound to output"), 28, 321, 330);
        devices = Choices(370, 321, 422, T("Varsayılan çıkış", "Default output"));
        if (Environment.OSVersion.Platform == PlatformID.Win32NT)
        {
            IntPtr p = Marshal.AllocHGlobal(84);
            try
            {
                for (uint i = 0; i < waveOutGetNumDevs(); i++)
                    devices.Items.Add(waveOutGetDevCapsW(new UIntPtr(i), p, 84) == 0
                                          ? Marshal.PtrToStringUni(IntPtr.Add(p, 8))
                                          : ("#" + i));
            }
            finally
            {
                Marshal.FreeHGlobal(p);
            }
        }
        start = B(T("Başlat", "Start"), 28, 406, 185, BeginAudio, true);
        B(T("Ortamı öğren • 2 sn", "Learn noise • 2 sec"), 231, 406, 210,
          () =>
          {
              if (input == IntPtr.Zero)
              {
                  Say(T("Önce mikrofonu başlat.", "Start the microphone first."));
                  return;
              }
              profile = new NoisePrint();
              Say(T("İki saniye sessiz kal • Ortam sesi ölçülüyor",
                    "Stay silent for two seconds • Learning room noise"));
          });
        L(T("Kulaklık kullan. Çıkış kapalıysa ses iletilmez.", "Use headphones. Routing starts off."), 460,
          391, 330, 70, 14, false, Stone);
        TickEvery(10, Pump);
        FormClosing += (s, e) => StopAudio();
        Say(T("48 kHz   /   16 bit   /   Mono", "48 kHz   /   16 bit   /   Mono"));
    }
    static void Test()
    {
        Assert(H == 48);
        var profile = new NoisePrint();
        var hum = Enumerable.Range(0, Samples)
                      .Select(i => (short)(4000 * Math.Sin(i * 2 * Math.PI * 7 / Samples)))
                      .ToArray();
        short[] frame = null;
        for (int i = 0; i < 118; i++)
        {
            frame = (short[])hum.Clone();
            profile.Clean(frame);
        }
        Assert(profile.Remaining == 0 && frame.Max() < 800);
        var speech = Enumerable.Range(0, Samples)
                         .Select(i => (short)(6500 * Math.Sin(i * 2 * Math.PI * 53 / Samples)))
                         .ToArray();
        for (int i = 0; i < 15; i++)
        {
            frame = (short[])speech.Clone();
            profile.Clean(frame);
        }
        Assert(frame.Max() > 5000);
        var gate = new Gate();
        short[] noise = Enumerable.Repeat((short)10, Samples).ToArray();
        gate.Filter(noise, -38);
        Assert(noise.All(x => Math.Abs((int)x) < 3));
        var a = Enumerable.Range(0, Samples).Select(i => (short)(13000 * Math.Sin(i * .06))).ToArray();
        gate.Filter(a, -38);
        Assert(a.Max() > 10000);
    }
}
}
