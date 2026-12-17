using System;
using System.Collections.Generic;

// Software pixel canvas: colour layer + light-emitting layer.
public class Px {
  public const int W = 540, H = 960;
  public uint[] C = new uint[W * H], G = new uint[W * H];
  public double gl = 0; public bool mir = false; public int cx0 = 0, cy0 = 0, cx1 = W, cy1 = H;
  public static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
  public static double Sat(double x) { return x < 0 ? 0 : x > 1 ? 1 : x; }
  public static double SS(double a, double b, double x) { x = Sat((x - a) / (b - a)); return x * x * (3 - 2 * x); }
  public static double Tri(double x) { x = Mod(x, 1); return x < .5 ? x * 2 : 2 - x * 2; }
  public static int I(double x) { return (int)Math.Floor(x + .5); }
  public static int Hs(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (int)((h ^ (h >> 16)) & 0x7fffffff); } }
  public static uint Mul(uint c, double k) { int r = (int)(((c >> 16) & 255) * k), g = (int)(((c >> 8) & 255) * k), b = (int)((c & 255) * k); return (uint)((Math.Min(255, r) << 16) | (Math.Min(255, g) << 8) | Math.Min(255, b)); }
  public static uint Mix(uint a, uint b, double t) { t = Sat(t); int r = (int)(((a >> 16) & 255) * (1 - t) + ((b >> 16) & 255) * t), g = (int)(((a >> 8) & 255) * (1 - t) + ((b >> 8) & 255) * t), l = (int)((a & 255) * (1 - t) + (b & 255) * t); return (uint)((r << 16) | (g << 8) | l); }
  public static uint Hue(double h, double s, double v) { h = Mod(h, 1) * 6; int i = (int)h; double f = h - i, p = v * (1 - s), q = v * (1 - s * f), w = v * (1 - s * (1 - f)), r, g, b; switch (i) { case 0: r = v; g = w; b = p; break; case 1: r = q; g = v; b = p; break; case 2: r = p; g = v; b = w; break; case 3: r = p; g = q; b = v; break; case 4: r = w; g = p; b = v; break; default: r = v; g = p; b = q; break; } return ((uint)(r * 255) << 16) | ((uint)(g * 255) << 8) | (uint)(b * 255); }
  public void Clip(int a, int b, int c, int d) { if (mir) { cx0 = W - c; cx1 = W - a; } else { cx0 = a; cx1 = c; } cy0 = b; cy1 = d; cx0 = Math.Max(0, cx0); cy0 = Math.Max(0, cy0); cx1 = Math.Min(W, cx1); cy1 = Math.Min(H, cy1); }
  public void NoClip() { cx0 = cy0 = 0; cx1 = W; cy1 = H; }
  public void P(int x, int y, uint c) { if (mir) x = W - 1 - x; if (x < cx0 || y < cy0 || x >= cx1 || y >= cy1) return; int i = y * W + x; C[i] = c; G[i] = gl > 0 ? (gl >= 1 ? c : Mul(c, gl)) : 0; }
  // translucent: blends colour, keeps what is behind, adds light
  public void A(int x, int y, uint c, double a) { if (mir) x = W - 1 - x; if (x < cx0 || y < cy0 || x >= cx1 || y >= cy1) return; int i = y * W + x; C[i] = Mix(C[i], c, a); if (gl > 0) G[i] = Mix(G[i], c, a * gl); else if (G[i] != 0) G[i] = Mul(G[i], 1 - a); }
  public void R(int x, int y, int w, int h, uint c) { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) P(x + i, y + j, c); }
  public void RA(int x, int y, int w, int h, uint c, double a) { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) A(x + i, y + j, c, a); }
  public void Ho(int x0, int x1, int y, uint c) { if (x1 < x0) { int t = x0; x0 = x1; x1 = t; } for (int x = x0; x <= x1; x++) P(x, y, c); }
  public void Ve(int x, int y0, int y1, uint c) { if (y1 < y0) { int t = y0; y0 = y1; y1 = t; } for (int y = y0; y <= y1; y++) P(x, y, c); }
  public void L(int x0, int y0, int x1, int y1, uint c) { int dx = Math.Abs(x1 - x0), dy = -Math.Abs(y1 - y0), sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1, e = dx + dy; for (; ; ) { P(x0, y0, c); if (x0 == x1 && y0 == y1) break; int f = 2 * e; if (f >= dy) { e += dy; x0 += sx; } if (f <= dx) { e += dx; y0 += sy; } } }
  public void L2(int a, int b, int c, int d, uint col) { L(a, b, c, d, col); L(a + 1, b, c + 1, d, col); }
  public void Frame(int x, int y, int w, int h, uint c) { Ho(x, x + w - 1, y, c); Ho(x, x + w - 1, y + h - 1, c); Ve(x, y, y + h - 1, c); Ve(x + w - 1, y, y + h - 1, c); }
  // shaded metal box with outline
  public void B(int x, int y, int w, int h, uint c) { Frame(x, y, w, h, Mul(c, .28)); if (w < 3 || h < 3) return; R(x + 1, y + 1, w - 2, h - 2, c); Ho(x + 1, x + w - 2, y + 1, Mul(c, 1.42)); Ve(mir ? x + w - 2 : x + 1, y + 1, y + h - 2, Mul(c, 1.2)); if (h > 4) Ho(x + 1, x + w - 2, y + h - 2, Mul(c, .62)); if (w > 4) Ve(mir ? x + 1 : x + w - 2, y + 2, y + h - 2, Mul(c, .75)); }
  public void Riv(int x, int y, int w, int h, uint c) { P(x + 2, y + 2, c); P(x + w - 3, y + 2, c); P(x + 2, y + h - 3, c); P(x + w - 3, y + h - 3, c); }
  // vertical / horizontal shaded cylinders
  public void CV(int x, int y, int w, int h, uint c) { for (int i = 0; i < w; i++) { double u = (i + .5) / w; if (mir) u = 1 - u; double k = i == 0 || i == w - 1 ? .35 : u < .22 ? .8 : u < .42 ? 1.35 : u < .7 ? 1 : .68; Ve(x + i, y, y + h - 1, Mul(c, k)); } }
  public void CH(int x, int y, int w, int h, uint c) { for (int i = 0; i < h; i++) { double u = (i + .5) / h; double k = i == 0 || i == h - 1 ? .35 : u < .22 ? 1 : u < .42 ? 1.35 : u < .7 ? 1 : .68; Ho(x, x + w - 1, y + i, Mul(c, k)); } }
  public void Disc(double cx, double cy, double r, uint c) { for (int y = I(cy - r); y <= I(cy + r); y++) for (int x = I(cx - r); x <= I(cx + r); x++) if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r + .3) P(x, y, c); }
  public void DiscA(double cx, double cy, double r, uint c, double a) { for (int y = I(cy - r); y <= I(cy + r); y++) for (int x = I(cx - r); x <= I(cx + r); x++) if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r + .3) A(x, y, c, a); }
  public void Ball(double cx, double cy, double r, uint c) { for (int y = I(cy - r); y <= I(cy + r); y++) for (int x = I(cx - r); x <= I(cx + r); x++) { double dx = (x - cx) * (mir ? -1 : 1), dy = y - cy, d = dx * dx + dy * dy; if (d > r * r + .3) continue; double e = Math.Sqrt((dx + r * .35) * (dx + r * .35) + (dy + r * .4) * (dy + r * .4)) / r; double k = d > (r - .9) * (r - .9) ? .38 : e < .28 ? 1.6 : e < .7 ? 1.15 : e < 1.05 ? .9 : .66; P(x, y, Mul(c, k)); } }
  public void Ring(double cx, double cy, double r0, double r1, uint c) { for (int y = I(cy - r1); y <= I(cy + r1); y++) for (int x = I(cx - r1); x <= I(cx + r1); x++) { double d = (x - cx) * (x - cx) + (y - cy) * (y - cy); if (d <= r1 * r1 && d >= r0 * r0) P(x, y, c); } }
  public void RingA(double cx, double cy, double r0, double r1, uint c, double a) { if (r0 < 0) r0 = 0; for (int y = I(cy - r1); y <= I(cy + r1); y++) for (int x = I(cx - r1); x <= I(cx + r1); x++) { double d = (x - cx) * (x - cx) + (y - cy) * (y - cy); if (d <= r1 * r1 && d >= r0 * r0) A(x, y, c, a); } }
  public void Gear(double cx, double cy, double r, int teeth, double ang, uint c) { if (mir) ang = -ang; for (int y = I(cy - r - 2); y <= I(cy + r + 2); y++) for (int x = I(cx - r - 2); x <= I(cx + r + 2); x++) { double dx = x - cx, dy = y - cy, d = Math.Sqrt(dx * dx + dy * dy); double a = Math.Atan2(dy, dx) + ang; double e = Mod(a * teeth / (2 * Math.PI), 1) < .5 ? r + 1.4 : r - .6; if (d > e) continue; double s = Mod(a * (r > 7 ? 5 : 4) / (2 * Math.PI), 1); if (d < r * .68 && d > r * .34 && s > .28 && r > 4) continue; P(x, y, d < r * .16 ? Mul(c, .35) : d < r * .34 ? Mul(c, 1.35) : d > r - 1.2 ? Mul(c, .72) : dy < -d * .4 ? Mul(c, 1.22) : c); } }
  public void Spokes(double cx, double cy, double r, int n, double ang, uint c) { if (mir) ang = -ang; for (int i = 0; i < n; i++) { double a = ang + 2 * Math.PI * i / n; L(I(cx), I(cy), I(cx + Math.Cos(a) * r), I(cy + Math.Sin(a) * r), c); } }
  // crackling bolt; changes 15 times a second but only depends on loop time
  public void Bolt(int x0, int y0, int x1, int y1, double t, int seed, uint c) { double g = gl; gl = 1; int fr = (int)Math.Floor(Mod(t, 3600.0) * 15 + 1e-6); int n = Math.Max(2, (Math.Abs(x1 - x0) + Math.Abs(y1 - y0)) / 5); int px = x0, py = y0; for (int i = 1; i <= n; i++) { int q = Hs(fr * 31 + i, seed); int nx = i == n ? x1 : x0 + (x1 - x0) * i / n + q % 7 - 3, ny = i == n ? y1 : y0 + (y1 - y0) * i / n + (q / 7) % 7 - 3; L(px, py, nx, ny, c); px = nx; py = ny; } gl = g; }
  public void Flame(int x, int y, int w, int h, double t, int seed) { double g = gl; gl = 1; int fr = (int)Math.Floor(Mod(t, 3600.0) * 12 + 1e-6); for (int i = 0; i < w; i++) { double e = 1 - Math.Abs((i + .5) / w * 2 - 1); int k = (int)(h * (.35 + .65 * e) * (.6 + (Hs(fr, seed + i / 2) % 100) / 250.0)); for (int j = 0; j < k; j++) { double v = (double)j / h; P(x + i, y - j, v < .25 ? 0xfff3b0u : v < .5 ? 0xffc23du : v < .75 ? 0xf47a22u : 0xc9331eu); } } gl = g; }

  static readonly string F = "A25755B65656C34443D65556E74647F74644G34553H55755I72227J11152K55655L44447M57755N65555O25552P65644Q25563R65655S34216T72222U55557V55552W55775X55255Y55222Z71247075557126227271747371317455711574717674757771122875757975717.00002-00700/11244:02020%51245+02720 00000!22202#57575=07070?61202";
  static readonly int[,] fnt = Fnt();
  static int[,] Fnt() { var o = new int[128, 5]; for (int i = 0; i + 5 < F.Length; i += 6) for (int k = 0; k < 5; k++) o[F[i], k] = F[i + 1 + k] - '0'; return o; }
  public static int TW(string s) { return s.Length * 4 - 1; }
  public void T(string s, int x, int y, uint c) { T(s, x, y, c, 1); }
  public void T(string s, int x, int y, uint c, int k) { bool m = mir; mir = false; if (m) x = W - x - TW(s) * k; foreach (char ch in s) { for (int j = 0; j < 5; j++) for (int i = 0; i < 3; i++) if ((fnt[ch & 127, j] >> (2 - i) & 1) != 0) R(x + i * k, y + j * k, k, k, c); x += 4 * k; } mir = m; }
  public void TC(string s, int cx, int y, uint c) { T(s, cx - TW(s) / 2, y, c, 1); }
}
