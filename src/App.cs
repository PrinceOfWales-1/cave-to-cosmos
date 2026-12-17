using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Cave to Cosmos")]
[assembly: AssemblyProduct("Cave to Cosmos")]
[assembly: AssemblyVersion("1.0.0.0")]

public static class Native {
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int l, t, r, b; }
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] public struct MIX { public int cb; public RECT m, w; public int flags; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dev; }
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] public struct DM { [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dn; public short sv, dv, size, de; public int fields, x, y, orient, fo; public short c, d, yr, tt, co; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string fn; public short lp; public int bpp, w, h, fl, freq, a, b, cc, dd, e, f, g, hh; }
  public delegate bool MEnum(IntPtr m, IntPtr dc, ref RECT r, IntPtr p);
  [DllImport("user32.dll")] public static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr clip, MEnum cb, IntPtr p);
  [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMonitorInfoW")] public static extern bool GetMonitorInfo(IntPtr m, ref MIX i);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool EnumDisplaySettingsExW(string d, int m, ref DM dm, int f);
  [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr w, IntPtr a, int x, int y, int cx, int cy, uint f);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr w);
  [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr w);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string c, string t);
  [DllImport("gdi32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr CreateDC(string drv, string dev, string o, IntPtr dm);
  [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);
  [StructLayout(LayoutKind.Sequential)] public struct OA { public IntPtr hDc; public uint hAdapter; public uint luidL; public int luidH; public uint src; }
  [StructLayout(LayoutKind.Sequential)] public struct WV { public uint hAdapter, hDevice, src; }
  [DllImport("gdi32.dll")] public static extern int D3DKMTOpenAdapterFromHdc(ref OA a);
  [DllImport("gdi32.dll")] public static extern int D3DKMTWaitForVerticalBlankEvent(ref WV w);
  [DllImport("winmm.dll")] public static extern int timeBeginPeriod(int ms);
  public class Mon { public RECT r; public string dev; public bool primary; public int hz; public int W { get { return r.r - r.l; } } public int H { get { return r.b - r.t; } } }
  public static List<Mon> Monitors() {
    var l = new List<Mon>(); MEnum cb = delegate (IntPtr m, IntPtr dc, ref RECT r, IntPtr p) { var i = new MIX(); i.cb = Marshal.SizeOf(typeof(MIX)); if (GetMonitorInfo(m, ref i)) { var q = new Mon(); q.r = i.m; q.dev = i.dev; q.primary = (i.flags & 1) != 0; var d = new DM(); d.size = (short)Marshal.SizeOf(typeof(DM)); if (EnumDisplaySettingsExW(i.dev, -1, ref d, 0)) q.hz = d.freq; if (q.hz < 24) q.hz = 60; l.Add(q); } return true; };
    EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, cb, IntPtr.Zero); return l;
  }
  public static bool NoPortrait; public static Mon Portrait(List<Mon> l) { Mon b = null; if (NoPortrait) return b; foreach (var m in l) if (m.H > m.W && (b == null || (long)m.W * m.H > (long)b.W * b.H)) b = m; return b; }
}

public static class App {
  public static volatile bool paused; public static double speed = 1; static readonly double[] SP = { .25, .5, 1, 2, 4, 8, 20 }; public static string toast; public static int toastMs; public static string Dir = AppDomain.CurrentDomain.BaseDirectory;
  public static void Say(string s, int ms = 1400) { toastMs = ms; toast = s; } public static void Speed(int d) { int i = 0; for (int k = 0; k < SP.Length; k++) if (Math.Abs(SP[k] - speed) < .01) i = k; speed = SP[Math.Max(0, Math.Min(SP.Length - 1, i + d))]; paused = false; } public static void SetSpeed(double v) { speed = v; paused = false; }
  static string SaveF => Path.Combine(Dir, "CaveToCosmos.save");
  [Serializable] class Box { public World w; public DateTime at; public double speed; }
  public static double lastSaveMs; public static bool Save() { var sw = Stopwatch.StartNew(); try { string t = SaveF + ".tmp"; using (var f = new BufferedStream(File.Create(t), 1 << 20)) new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter().Serialize(f, new Box { w = Sim.w, at = DateTime.UtcNow, speed = speed }); if (File.Exists(SaveF)) File.Replace(t, SaveF, SaveF + ".bak"); else File.Move(t, SaveF); lastSaveMs = sw.ElapsedMilliseconds; return true; } catch (Exception) { return false; } }
  public static bool Load() { foreach (var fn in new[] { SaveF, SaveF + ".bak" }) { if (!File.Exists(fn)) continue; try { Box b; using (var f = new BufferedStream(File.OpenRead(fn), 1 << 20)) b = (Box)new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter().Deserialize(f); Sim.w = b.w; Txt.R = b.w.r; speed = b.speed; Sim.fx.Clear(); double away = Math.Max(0, (DateTime.UtcNow - b.at).TotalMinutes); int yrs = (int)Math.Min(80, away / 3), y0 = Sim.Y; if (yrs > 1) { Sim.quiet = true; while (Sim.Y < y0 + yrs && Sim.w.endAt < 0) Sim.Step(); Sim.quiet = false; Sim.Fx(0, -1, 3, 0, "Welcome back. " + (Sim.Y - y0) + " years went by while you were away. The news page has the worst of it."); } return true; } catch (Exception) { } } return false; }
  public static void NewWorld(World old) { Sim.New(Environment.TickCount & 0x7fffffff, old); Pages.Reset(); }
}
public class Win : Form {
  Show R; Thread th; volatile bool glow = true; volatile bool quit, resized = true; volatile int cw, ch, hz = 60; volatile string dev; volatile string fail; readonly Queue<Action> q = new Queue<Action>(); volatile bool stats, tour; System.Windows.Forms.Timer idle; Point lastM; int lastMove; bool hidden; public bool full; double bench; string benchLog; bool fresh; int askN;
  public Win(double bench, string log, bool fresh) {
    this.bench = bench; benchLog = log; this.fresh = fresh; Text = "Cave to Cosmos"; BackColor = Color.Black; StartPosition = FormStartPosition.Manual; KeyPreview = true; AutoScaleMode = AutoScaleMode.None; try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
    SetStyle(ControlStyles.Opaque | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true); Place(); idle = new System.Windows.Forms.Timer(); idle.Interval = 200; idle.Tick += delegate { Tick(); }; idle.Start(); Microsoft.Win32.SystemEvents.DisplaySettingsChanged += delegate { try { BeginInvoke((Action)Place); } catch { } };
  }
  protected override CreateParams CreateParams { get { var c = base.CreateParams; c.ClassStyle |= 0x20; return c; } } protected override void OnPaintBackground(PaintEventArgs e) { if (R == null) e.Graphics.Clear(Color.Black); } protected override void OnPaint(PaintEventArgs e) { if (R == null) e.Graphics.Clear(Color.Black); }
  void Place() { // portrait monitor: cover it exactly. Otherwise a normal portrait window on the main screen.
    var l = Native.Monitors(); var p = Native.Portrait(l); if (p != null) { full = true; FormBorderStyle = FormBorderStyle.None; dev = p.dev; hz = p.hz; Native.SetWindowPos(Handle, IntPtr.Zero, p.r.l, p.r.t, p.W, p.H, 0x14); cw = p.W; ch = p.H; }
    else { Native.Mon m0 = l[0]; foreach (var m in l) if (m.primary) m0 = m; full = false; dev = m0.dev; hz = m0.hz; FormBorderStyle = FormBorderStyle.Sizable; int h = (int)(m0.H * .86), ww = h * 9 / 16; ClientSize = new Size(ww, h); Location = new Point(m0.r.l + (m0.W - Width) / 2, m0.r.t + Math.Max(0, (m0.H - Height) / 2 - 10)); cw = ClientSize.Width; ch = ClientSize.Height; } resized = true;
  }
  protected override void OnResize(EventArgs e) { base.OnResize(e); if (WindowState != FormWindowState.Minimized && ClientSize.Width > 32 && ClientSize.Height > 32) { cw = ClientSize.Width; ch = ClientSize.Height; resized = true; } }
  protected override void OnShown(EventArgs e) { base.OnShown(e); Activate(); lastMove = Environment.TickCount; lastM = Cursor.Position; IntPtr hw = Handle; th = new Thread(delegate () { Loop(hw); }, 64 * 1024 * 1024); th.IsBackground = true; th.Priority = ThreadPriority.AboveNormal; th.Start(); }
  void Do(Action a) { lock (q) q.Enqueue(a); }
  void Tick() {
    if (fail != null) { string f = fail; fail = null; idle.Stop(); if (hidden) Cursor.Show(); if (bench > 0) File.WriteAllText(benchLog, "FAILED " + f); else MessageBox.Show("Cave to Cosmos ran into a problem and has to close. Your world was saved at its last save point.\n\n" + f, "Cave to Cosmos"); Close(); return; } if (bench > 0 && quit) { Close(); return; }
    Point p = Cursor.Position; if (Math.Abs(p.X - lastM.X) + Math.Abs(p.Y - lastM.Y) > 2) { lastM = p; lastMove = Environment.TickCount; } bool inside = full && Bounds.Contains(p) && Environment.TickCount - lastMove > 5000; if (inside && !hidden) { Cursor.Hide(); hidden = true; Do(() => { Dr.mx = Dr.my = -99; }); } else if (!inside && hidden) { Cursor.Show(); hidden = false; }
  }
  Point Lg(MouseEventArgs e) { double s = Math.Min(cw / (double)Px.W, ch / (double)Px.H); return new Point((int)Math.Floor((e.X - (cw - Px.W * s) / 2) / s), (int)Math.Floor((e.Y - (ch - Px.H * s) / 2) / s)); }
  protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if (hidden) { Point c = Cursor.Position; if (Math.Abs(c.X - lastM.X) + Math.Abs(c.Y - lastM.Y) <= 2) return; Cursor.Show(); hidden = false; lastM = c; } lastMove = Environment.TickCount; var l = Lg(e); Do(() => { Dr.mx = l.X; Dr.my = l.Y; }); } protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Do(() => { Dr.mx = Dr.my = -99; }); }
  protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); lastMove = Environment.TickCount; var l = Lg(e); if (e.Button == MouseButtons.Left) Do(() => { tour = false; Dr.mx = l.X; Dr.my = l.Y; Dr.Click(l.X, l.Y); }); else if (e.Button == MouseButtons.Right || e.Button == MouseButtons.XButton1) Do(() => { Dr.tool = -1; if (Pages.cur != null) Pages.Back(); }); } protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); int d = -e.Delta / 3; Do(() => { tour = false; Pages.Scroll(d); }); }
  protected override bool ProcessCmdKey(ref Message m, Keys k) {
    switch (k & Keys.KeyCode) {
      case Keys.Escape: Close(); return true; case Keys.Space: case Keys.P: App.paused = !App.paused; return true; case Keys.Up: case Keys.Oemplus: case Keys.Add: Do(() => App.Speed(1)); return true; case Keys.Down: case Keys.OemMinus: case Keys.Subtract: Do(() => App.Speed(-1)); return true;
      case Keys.D1: case Keys.D2: case Keys.D3: case Keys.D4: case Keys.D5: { double v = new double[] { 1, 2, 4, 8, 20 }[(k & Keys.KeyCode) - Keys.D1]; Do(() => App.SetSpeed(v)); return true; }
      case Keys.PageDown: Do(() => Pages.Scroll(380)); return true; case Keys.PageUp: Do(() => Pages.Scroll(-380)); return true; case Keys.M: Do(Pages.Close); return true; case Keys.Back: Do(Pages.Back); return true; case Keys.T: tour = !tour; App.Say(tour ? "TOUR ON" : "TOUR OFF"); if (!tour) Do(Pages.Close); return true;
      case Keys.L: glow = !glow; App.Say(glow ? "GLOW ON" : "GLOW OFF"); return true; case Keys.F: stats = !stats; return true; case Keys.H: case Keys.F1: Do(() => Pages.Open("H0")); return true;
      case Keys.N: if (Environment.TickCount - askN < 5000 && askN != 0) { askN = 0; Do(() => { App.NewWorld(null); App.Say("A NEW WORLD"); }); } else { askN = Environment.TickCount; App.Say("PRESS N AGAIN TO ABANDON THIS WORLD", 5000); } return true;
    } return base.ProcessCmdKey(ref m, k);
  }
  protected override void OnFormClosing(FormClosingEventArgs e) { quit = true; if (th != null) th.Join(8000); if (hidden) { Cursor.Show(); hidden = false; } base.OnFormClosing(e); }
  static readonly string[] TOUR = { null, "n0", null, "c0", "r0", null, "e0", null, "w0", "l0", null, "s0", "a1", null, "m0" };
  void Loop(IntPtr hw) {
    bool ready = false; try {
      IntPtr dc = GL.GetDC(hw); IntPtr rc = GL.Create(dc); Dr.Init(); var r = new Show(); GL.wglSwapIntervalEXT(0); Native.timeBeginPeriod(1); if (fresh || !App.Load()) App.NewWorld(null); if (bench > 0) { Sim.quiet = true; while (Sim.Y < 1250) Sim.Step(); Sim.quiet = false; App.speed = 2; } ready = true;
      var sw = Stopwatch.StartNew(); double last = 0, T = 0, acc = 0, toastEnd = 0, nextSave = 180, tourAt = 0; int tourI = 0; var wv = new Native.WV(); string wvDev = null; bool wvOk = false; var iv = new List<double>(); double cpu = 0; int cpuN = 0; double fps = 0, bench0 = -1; int bad = 0, logged = 0; R = r; if (bench <= 0) App.Say("H FOR HELP    ESC TO CLOSE", 5000);
      while (!quit) {
        for (; ; ) { Action a = null; lock (q) if (q.Count > 0) a = q.Dequeue(); if (a == null) break; a(); }
        if (Native.IsIconic(hw)) { Thread.Sleep(60); last = sw.Elapsed.TotalSeconds; continue; } if (resized) { resized = false; r.Resize(cw, ch, false); } r.glow = glow ? 1 : 0;
        double now = sw.Elapsed.TotalSeconds, raw = now - last; last = now; double dt = Math.Min(.1, raw), period = 1.0 / hz; fps = fps == 0 ? raw : fps * .95 + raw * .05; T += dt; double c0 = now;
        if (!App.paused) { acc += dt * App.speed * 8 / 3.0; int n = 0; while (acc >= 1 && n++ < 40) { acc -= 1; Sim.Step(); if (Sim.Over) { App.NewWorld(Sim.w); App.Save(); acc = 0; break; } } if (acc > 1) acc = 1; }
        if (tour && now > tourAt) { tourAt = now + 16; string pg = TOUR[tourI++ % TOUR.Length]; if (pg == null) Pages.Close(); else Pages.Open(pg); } if (now > nextSave && bench <= 0) { nextSave = now + 300; App.Save(); last = sw.Elapsed.TotalSeconds; }
        string ts = App.toast; if (ts != null) { App.toast = null; r.msg = ts; toastEnd = now + App.toastMs / 1000.0; } else if (stats && now > toastEnd - .1) { r.msg = string.Format("{0:F0} FPS  DRAW {1:F1} MS  SAVE {2:F0} MS", 1 / fps, cpu / Math.Max(1, cpuN) * 1000, App.lastSaveMs); toastEnd = now + .6; } r.msgA = (float)Px.Sat((toastEnd - now) / .25); try { r.Frame(T, dt, App.paused ? 0 : acc); bad = 0; } catch (Exception e) when (bench <= 0 && ++bad < 20) { Dr.p.NoClip(); Dr.p.gl = 0; Pages.Reset(); if (logged++ < 5) try { File.AppendAllText(Path.Combine(App.Dir, "CaveToCosmos-error.txt"), "Year " + Sim.Y + "\r\n" + e + "\r\n\r\n"); } catch { } } cpu = cpu * .98 + (sw.Elapsed.TotalSeconds - c0); cpuN = 50;
        if (wvDev != dev) { wvDev = dev; IntPtr mdc = Native.CreateDC(null, dev, null, IntPtr.Zero); var oa = new Native.OA(); oa.hDc = mdc; wvOk = Native.D3DKMTOpenAdapterFromHdc(ref oa) == 0; wv.hAdapter = oa.hAdapter; wv.src = oa.src; wv.hDevice = 0; Native.DeleteDC(mdc); } GL.glFlush(); if (!wvOk || Native.D3DKMTWaitForVerticalBlankEvent(ref wv) != 0) Thread.Sleep((int)(800 * period));
        GL.SwapBuffers(dc); double el = sw.Elapsed.TotalSeconds - now; if (el < period * .3) Thread.Sleep((int)(period * 700)); if (bench > 0) { if (bench0 < 0) { if (now > 3) bench0 = now; } else { iv.Add(raw * 1000); if (now - bench0 > bench) break; } }
      }
      if (bench > 0) { iv.Sort(); double s = 0; foreach (var x in iv) s += x; int n = iv.Count, late = 0; foreach (var x in iv) if (x > 1500.0 / hz) late++; App.Dir = Path.GetDirectoryName(benchLog); App.Save(); File.WriteAllText(benchLog, string.Format("{0}x{1} at {2} Hz\nframes {3}, average {4:F1} fps, median {5:F2} ms, 99% {6:F2}, max {7:F2}, late {8}\nwork per frame {9:F2} ms, GPU {10:F2} ms, save {11:F0} ms, memory {12} MB, year {13}\n", cw, ch, hz, n, 1000 * n / s, iv[n / 2], iv[n * 99 / 100], iv[n - 1], late, 1000 * cpu / cpuN, r.gpuMs, App.lastSaveMs, Process.GetCurrentProcess().PrivateMemorySize64 >> 20, Sim.Y)); quit = true; } else App.Save();
      GL.wglMakeCurrent(IntPtr.Zero, IntPtr.Zero); GL.wglDeleteContext(rc);
    } catch (Exception e) { try { File.WriteAllText(Path.Combine(App.Dir, "CaveToCosmos-error.txt"), "Year " + (ready ? Sim.Y : -1) + "\r\n" + e); } catch { } fail = e.Message + (bench > 0 ? e.ToString() : ""); }
  }
}
public static class Program {
  static void SaveP(byte[] b, int w, int h, string f) { using (var bm = new Bitmap(w, h, PixelFormat.Format32bppRgb)) { var d = bm.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb); for (int y = 0; y < h; y++) Marshal.Copy(b, (h - 1 - y) * w * 4, new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), w * 4); bm.UnlockBits(d); bm.Save(f, ImageFormat.Png); } }
  [STAThread] static int Main(string[] a) {
    try { if (!Native.SetProcessDpiAwarenessContext((IntPtr)(-4))) Native.SetProcessDPIAware(); } catch { try { Native.SetProcessDPIAware(); } catch { } } Application.EnableVisualStyles(); var ci = System.Globalization.CultureInfo.InvariantCulture; System.Globalization.CultureInfo.DefaultThreadCurrentCulture = ci; Thread.CurrentThread.CurrentCulture = ci;
    if (a.Length > 0 && a[0] == "-shots") { // development stills: -shots dir seed year[:page[:scroll[:secs]]] ...
      try { var f = new Form(); f.FormBorderStyle = FormBorderStyle.None; f.Size = new Size(16, 16); IntPtr dc = GL.GetDC(f.Handle); GL.Create(dc); Dr.Init(); var R = new Show(); R.Resize(1080, 1920, true); Sim.New(int.Parse(a[2])); double T = 40; for (int i = 3; i < a.Length; i++) { var q = a[i].Split(':'); int yr = int.Parse(q[0]); Sim.quiet = true; while (Sim.Y < yr - 3) Sim.Step(); Sim.quiet = false; Pages.Reset(); if (q.Length > 3) T = double.Parse(q[3], ci); for (int k = 0; k < 90; k++) { if (k % 4 == 0 && Sim.Y < yr) Sim.Step(); if (k == 80 && q.Length > 1 && q[1] != "") { string pg = q[1]; if (pg == "P") pg = "P" + Sim.Live.First(c => c.ruler != null && c.ruler.dad != null && c.ruler.kids.Count > 0).ruler.id; if (pg == "D") pg = "D" + Sim.w.dyns.OrderByDescending(d => d.rulers.Count).First().id; if (pg == "C") pg = "C" + Sim.Live.OrderByDescending(c => c.power).First().id; if (pg == "W") pg = "W" + Sim.w.wars.OrderByDescending(x => x.battles.Count).First().id; if (pg == "X") pg = "X" + Sim.w.battles.Last(b => b.done && b.gb != null).id; if (pg == "F") pg = "F0"; if (pg == "T") pg = "T" + Sim.Live.First(c => c.cap != null).cap.id; if (pg == "S") pg = "S" + Sim.w.sys.First(s => s.owner >= 0).id; Pages.Open(pg); } if (k == 88 && q.Length > 2 && q[2] != "") Pages.Scroll(int.Parse(q[2])); T += .05; R.Frame(T, .05, .5); } SaveP(R.Read(), 1080, 1920, Path.Combine(a[1], i.ToString("00") + "_" + yr + (q.Length > 1 ? q[1] : "") + ".png")); } return 0; } catch (Exception e) { File.WriteAllText(Path.Combine(a[1], "fail.txt"), e.ToString()); return 1; }
    }
    if (a.Length > 0 && a[0] == "-soak") { // draws whole histories, opening every page and clicking everywhere: -soak log seeds firstSeed
      var sb = new System.Text.StringBuilder(); try { var f = new Form(); IntPtr dc = GL.GetDC(f.Handle); GL.Create(dc); Dr.Init(); int errs = 0, pages = 0, frames = 0, clicks = 0; var rnd = new Random(5); var sw = Stopwatch.StartNew(); double T = 0, worst = 0; World old = null; var dist = new Dictionary<string, int>();
        for (int sd = 0; sd < int.Parse(a[2]); sd++) { Sim.New(int.Parse(a[3]) + sd, old); Pages.Reset(); while (!Sim.Over && Sim.Y < 2600) { Sim.Step(); T += .13; if (Sim.w.step % 3 != 0) continue; try { if (rnd.Next(5) == 0) { string pg; var w = Sim.w; string R(string k, int n) => n == 0 ? "n0" : k + rnd.Next(n); switch (rnd.Next(14)) { case 0: pg = R("P", w.people.Count); break; case 1: pg = R("C", w.civs.Count); break; case 2: pg = R("T", w.cities.Count); break; case 3: pg = R("D", w.dyns.Count); break; case 4: pg = R("W", w.wars.Count); break; case 5: pg = R("X", w.battles.Count); break; case 6: pg = R("F", w.faiths.Count); break; case 7: pg = R("S", w.sys.Count); break; case 8: pg = R("B", w.beasts.Count); break; case 9: pg = R("R", w.relics.Count); break; case 10: pg = "K" + rnd.Next(72); break; case 11: Pages.Close(); pg = null; break; default: pg = new[] { "n0", "c0", "r0", "e0", "w0", "k0", "f0", "s0", "l0", "m0", "a0", "a1", "H0", "A0" }[rnd.Next(14)]; break; } if (pg != null) { Pages.Open(pg); Pages.Scroll(rnd.Next(3) * 500); pages++; } } if (rnd.Next(4) == 0) { if (rnd.Next(6) == 0) Dr.tool = rnd.Next(6); Dr.mx = rnd.Next(Px.W); Dr.my = rnd.Next(Px.H); Dr.Click(Dr.mx, Dr.my); clicks++; } App.paused = false; App.speed = 1; double t0 = sw.Elapsed.TotalMilliseconds; Dr.Frame(T, .13, rnd.NextDouble()); worst = Math.Max(worst, sw.Elapsed.TotalMilliseconds - t0); frames++; } catch (Exception e) { errs++; string k = e.ToString(); dist[k] = dist.TryGetValue(k, out var q) ? q + 1 : 1; Pages.Reset(); } } sb.AppendLine("seed " + (int.Parse(a[3]) + sd) + " ended in year " + Sim.Y + ", world " + Sim.w.cycle + ", settled stars " + Sim.w.sys.Count(s => s.owner >= 0)); old = Sim.Over ? Sim.w : null; App.Dir = Path.GetDirectoryName(Path.GetFullPath(a[1])); int y0 = Sim.Y, n0 = Sim.w.people.Count; bool ok = App.Save(); bool ok2 = App.Load(); sb.AppendLine("  save " + ok + " " + App.lastSaveMs + " ms, " + new FileInfo(Path.Combine(App.Dir, "CaveToCosmos.save")).Length / 1024 + " KB, load " + ok2 + ", same world " + (Sim.Y == y0 && Sim.w.people.Count == n0)); old = old == null ? null : Sim.w; }
        sb.AppendLine(frames + " frames, " + pages + " pages, " + clicks + " clicks, " + errs + " errors, worst frame " + worst.ToString("0.0") + " ms, total " + sw.Elapsed.TotalSeconds.ToString("0") + " s"); foreach (var k in dist.OrderByDescending(q => q.Value).Take(12)) sb.AppendLine(k.Value + "x " + k.Key); } catch (Exception e) { sb.AppendLine("FATAL " + e); } File.WriteAllText(a[1], sb.ToString()); return 0; }
    double bench = 0; string log = null; bool fresh = false; for (int i = 0; i < a.Length; i++) { if (a[i] == "-bench") { bench = double.Parse(a[i + 1], ci); log = a[i + 2]; fresh = true; } if (a[i] == "-window") Native.NoPortrait = true; if (a[i] == "-new") fresh = true; }
    bool first; using (var mx = new Mutex(true, "CaveToCosmosSingle", out first)) { if (!first && bench <= 0) { IntPtr w = Native.FindWindow(null, "Cave to Cosmos"); if (w != IntPtr.Zero) Native.SetForegroundWindow(w); return 0; } Application.Run(new Win(bench, log, fresh)); } return 0;
  }
}
