using System;
using System.Runtime.InteropServices;

// Uploads the pixel canvas, spreads its light on the graphics card, and scales it up with crisp pixels.
public class Show {
  const uint T2 = 0x0DE1, FB = 0x8D40; const string V = "#version 450 core\n";
  const string VS = V + "out vec2 uv; void main(){ vec2 p=vec2((gl_VertexID<<1)&2,gl_VertexID&2); uv=p; gl_Position=vec4(p*2.-1.,0,1); }";
  const string DOWN = V + "in vec2 uv; out vec4 o; uniform sampler2D src; uniform int first; void main(){ vec2 d=.5/vec2(textureSize(src,0)); vec3 c=vec3(0); for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){ vec3 s=texture(src,uv+2.*d*vec2(i,j)).rgb; if(first==1)s=s*s; c+=s*(i==0?2.:1.)*(j==0?2.:1.); } o=vec4(c/16.,1); }";
  const string UP = V + "in vec2 uv; out vec4 o; uniform sampler2D src; uniform float k; void main(){ vec2 d=1./vec2(textureSize(src,0)); vec3 c=vec3(0); for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++) c+=texture(src,uv+d*vec2(i,j)).rgb*(i==0?2.:1.)*(j==0?2.:1.); o=vec4(c/16.*k,1); }";
  // light is worked out once per art pixel, then rounded to steps with an ordered dither, so it stays pixel art
  const string LIT = V + "in vec2 uv; out vec4 o; uniform sampler2D col,glow,bl; uniform float k; float B(ivec2 p){ int m[16]=int[16](0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5); return (float(m[(p.y&3)*4+(p.x&3)])+.5)/16.-.5; }"
    + " void main(){ ivec2 p=ivec2(gl_FragCoord.xy); vec3 c=texelFetch(col,p,0).rgb,g=texelFetch(glow,p,0).rgb,b=texture(bl,uv).rgb; c*=c; g*=g; vec3 l=c*(mix(1.25,.98,k)+b*5.*k)+b*.55*k+g*.75*k; l=l/(1.+max(max(l.r,l.g),l.b)*.22)*1.12; l=sqrt(l); l=floor(l*36.+.5+B(p)*.8)/36.; o=vec4(l,1); }";
  const string FIN = V + "in vec2 uv; out vec4 o; uniform sampler2D src; uniform vec2 sc; void main(){ vec2 s=vec2(textureSize(src,0)),p=vec2(uv.x,1.-uv.y)*s; vec2 f=fract(p),r=.5-.5/sc; vec2 q=floor(p)+clamp((f-r)*sc,0.,1.)*.5+clamp((f-.5)*sc,0.,.5); q=floor(p)+(clamp(f*sc,0.,.5)+clamp((f-1.)*sc+.5,0.,.5)); o=texture(src,q/s); }";
  Prog pD, pU, pL, pF; uint vao, tC, tG, tL, fL; uint[] tb = new uint[5], fb = new uint[5]; int[] bw = new int[5], bh = new int[5]; byte[] buf = new byte[Px.W * Px.H * 4]; uint[] q = new uint[6]; long fr = 0; int W, H; uint oF, oT;
  public double gpuMs = 0; public string GpuName; public float glow = 1; public string msg; public float msgA;
  public Show() {
    GpuName = Marshal.PtrToStringAnsi(GL.glGetString(0x1F01)); pD = new Prog(VS, DOWN, "down"); pU = new Prog(VS, UP, "up"); pL = new Prog(VS, LIT, "lit"); pF = new Prog(VS, FIN, "fin"); GL.glGenVertexArrays(1, out vao); tC = Tex(Px.W, Px.H, 0x8058); tG = Tex(Px.W, Px.H, 0x8058); tL = Tex(Px.W, Px.H, 0x8058); fL = Fbo(tL);
    for (int i = 0; i < 5; i++) { bw[i] = Px.W >> (i + 1); bh[i] = Px.H >> (i + 1); tb[i] = Tex(bw[i], bh[i], 0x881A); fb[i] = Fbo(tb[i]); } for (int i = 0; i < 6; i++) GL.glGenQueries(1, out q[i]);
  }
  uint Tex(int w, int h, uint f) { uint t; GL.glGenTextures(1, out t); GL.glBindTexture(T2, t); GL.glTexStorage2D(T2, 1, f, w, h); GL.glTexParameteri(T2, 0x2801, 0x2601); GL.glTexParameteri(T2, 0x2800, 0x2601); GL.glTexParameteri(T2, 0x2802, 0x812F); GL.glTexParameteri(T2, 0x2803, 0x812F); return t; }
  uint Fbo(uint t) { uint f; GL.glGenFramebuffers(1, out f); GL.glBindFramebuffer(FB, f); GL.glFramebufferTexture2D(FB, 0x8CE0, T2, t, 0); if (GL.glCheckFramebufferStatus(FB) != 0x8CD5) throw new Exception("Framebuffer incomplete"); return f; }
  public void Resize(int w, int h, bool off) { W = w; H = h; if (off) { oT = Tex(w, h, 0x8058); oF = Fbo(oT); } }
  void Up(uint t, uint[] d) { Buffer.BlockCopy(d, 0, buf, 0, buf.Length); GL.glActiveTexture(0x84C0); GL.glBindTexture(T2, t); GL.glTexSubImage2D(T2, 0, 0, 0, Px.W, Px.H, 0x80E1, 0x1401, buf); }
  public void Frame(double t, double dt, double sub) {
    Dr.Frame(t, dt, sub); if (msg != null && msgA > 0) Dr.Message(msg, msgA); int qs = (int)(fr % 6); if (fr >= 6) { ulong ns; GL.glGetQueryObjectui64v(q[qs], 0x8866, out ns); gpuMs = gpuMs == 0 ? ns / 1e6 : gpuMs * .92 + ns / 1e6 * .08; } fr++; GL.glBeginQuery(0x88BF, q[qs]);
    Up(tC, Dr.p.C); Up(tG, Dr.p.G); GL.glDisable(0x0B71); GL.glDisable(0x0BE2); GL.glBindVertexArray(vao);
    pD.Use(); for (int i = 0; i < 5; i++) { GL.glBindFramebuffer(FB, fb[i]); GL.glViewport(0, 0, bw[i], bh[i]); pD.T("src", 0, i == 0 ? tG : tb[i - 1]).I("first", i == 0 ? 1 : 0); GL.glDrawArrays(4, 0, 3); }
    GL.glEnable(0x0BE2); GL.glBlendFunc(1, 1); pU.Use(); for (int i = 3; i >= 0; i--) { GL.glBindFramebuffer(FB, fb[i]); GL.glViewport(0, 0, bw[i], bh[i]); pU.T("src", 0, tb[i + 1]).F("k", .75); GL.glDrawArrays(4, 0, 3); } GL.glDisable(0x0BE2);
    GL.glBindFramebuffer(FB, fL); GL.glViewport(0, 0, Px.W, Px.H); pL.Use().T("col", 0, tC).T("glow", 1, tG).T("bl", 2, tb[0]).F("k", glow); GL.glDrawArrays(4, 0, 3);
    double s = Math.Min(W / (double)Px.W, H / (double)Px.H); int vw = (int)Math.Round(Px.W * s), vh = (int)Math.Round(Px.H * s); GL.glBindFramebuffer(FB, oF); GL.glViewport(0, 0, W, H); GL.glClearColor(.03f, .03f, .06f, 1); GL.glClear(0x4000); GL.glViewport((W - vw) / 2, (H - vh) / 2, vw, vh); pF.Use().T("src", 0, tL).F2("sc", s, s); GL.glDrawArrays(4, 0, 3); GL.glEndQuery(0x88BF);
  }
  public byte[] Read() { GL.glBindFramebuffer(FB, oF); var b = new byte[W * H * 4]; GL.glReadPixels(0, 0, W, H, 0x80E1, 0x1401, b); return b; }
}
