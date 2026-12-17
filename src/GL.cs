using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

// Minimal OpenGL 4.5 binding (NVIDIA driver entry points loaded at run time).
public delegate void D0();
public delegate void D1i(int a);
public delegate void D1u(uint a);
public delegate void D2u(uint a, uint b);
public delegate void D2ii(int a, int b);
public delegate void D3i(int a, int b, int c);
public delegate void D4i(int a, int b, int c, int d);
public delegate void D4f(float a, float b, float c, float d);
public delegate void DGen(int n, out uint id);
public delegate void DDel(int n, ref uint id);
public delegate void DBufData(uint target, IntPtr size, IntPtr data, uint usage);
public delegate void DBufSub(uint target, IntPtr off, IntPtr size, IntPtr data);
public delegate void DBindBase(uint target, uint index, uint buf);
public delegate void DAttr(uint i, int size, uint type, byte norm, int stride, IntPtr off);
public delegate void DAttrI(uint i, int size, uint type, int stride, IntPtr off);
public delegate uint DCreate(uint type);
public delegate uint DCreate0();
public delegate void DShaderSource(uint s, int n, IntPtr[] str, int[] len);
public delegate void DGetiv(uint s, uint p, out int v);
public delegate void DLog(uint s, int max, out int len, byte[] log);
public delegate int DLoc(uint p, byte[] name);
public delegate void DU1i(int l, int v);
public delegate void DU1f(int l, float a);
public delegate void DU2f(int l, float a, float b);
public delegate void DU3f(int l, float a, float b, float c);
public delegate void DU4f(int l, float a, float b, float c, float d);
public delegate void DUfv(int l, int n, float[] v);
public delegate void DUm(int l, int n, byte tr, float[] v);
public delegate void DTexStorage2D(uint t, int levels, uint fmt, int w, int h);
public delegate void DTexStorage3D(uint t, int levels, uint fmt, int w, int h, int d);
public delegate void DTexParam(uint t, uint p, int v);
public delegate void DFboTex(uint target, uint att, uint textarget, uint tex, int level);
public delegate void DDrawBufs(int n, uint[] b);
public delegate uint DStatus(uint t);
public delegate void DBlit(int a, int b, int c, int d, int e, int f, int g, int h, uint mask, uint filter);
public delegate void DDrawArrays(uint mode, int first, int count);
public delegate void DDrawEl(uint mode, int count, uint type, IntPtr off);
public delegate void DDrawElI(uint mode, int count, uint type, IntPtr off, int inst);
public delegate void DImage(uint unit, uint tex, int level, byte layered, int layer, uint access, uint fmt);
public delegate void DDispatch(uint x, uint y, uint z);
public delegate void DQueryObj(uint id, uint p, out ulong v);
public delegate void DReadPix(int x, int y, int w, int h, uint f, uint t, byte[] d);
public delegate void DTexSub(uint t, int l, int x, int y, int w, int h, uint f, uint ty, byte[] d);
public delegate IntPtr DGetStr(uint n);
public delegate uint DErr();
public delegate void DMask4(byte a, byte b, byte c, byte d);
public delegate void DByte(byte a);
public delegate void DPolyOff(float a, float b);
public delegate void DDouble(double a);

[SuppressUnmanagedCodeSecurity]
public static class GL {
  public static D4i glViewport; public static D4f glClearColor; public static D1u glClear, glEnable, glDisable, glDepthFunc, glActiveTexture, glBindVertexArray, glUseProgram, glCompileShader, glLinkProgram, glGenerateMipmap, glEnableVertexAttribArray, glEndQuery, glDeleteShader, glMemoryBarrier, glCullFace, glReadBuffer;
  public static D2u glBindTexture, glBindBuffer, glBindFramebuffer, glAttachShader, glBlendFunc, glBeginQuery, glBindSampler;
  public static DByte glDepthMask; public static DMask4 glColorMask; public static D0 glFinish, glFlush; public static DPolyOff glPolygonOffset; public static DDouble glClearDepth;
  public static DGen glGenTextures, glGenBuffers, glGenVertexArrays, glGenFramebuffers, glGenQueries; public static DDel glDeleteTextures, glDeleteFramebuffers;
  public static DBufData glBufferData; public static DBufSub glBufferSubData; public static DBindBase glBindBufferBase; public static DAttr glVertexAttribPointer; public static DAttrI glVertexAttribIPointer;
  public static DCreate glCreateShader; public static DCreate0 glCreateProgram; public static DShaderSource glShaderSource; public static DGetiv glGetShaderiv, glGetProgramiv; public static DLog glGetShaderInfoLog, glGetProgramInfoLog; public static DLoc glGetUniformLocation;
  public static DU1i glUniform1i; public static DU1f glUniform1f; public static DU2f glUniform2f; public static DU3f glUniform3f; public static DU4f glUniform4f; public static DUfv glUniform4fv; public static DUm glUniformMatrix4fv;
  public static DTexStorage2D glTexStorage2D; public static DTexStorage3D glTexStorage3D; public static DTexParam glTexParameteri; public static DFboTex glFramebufferTexture2D; public static DDrawBufs glDrawBuffers; public static DStatus glCheckFramebufferStatus; public static DBlit glBlitFramebuffer;
  public static DDrawArrays glDrawArrays; public static DDrawEl glDrawElements; public static DDrawElI glDrawElementsInstanced; public static DImage glBindImageTexture; public static DDispatch glDispatchCompute; public static DQueryObj glGetQueryObjectui64v;
  public static DReadPix glReadPixels; public static DTexSub glTexSubImage2D; public static DGetStr glGetString; public static DErr glGetError;

  [DllImport("opengl32.dll")] public static extern IntPtr wglCreateContext(IntPtr dc);
  [DllImport("opengl32.dll")] public static extern bool wglMakeCurrent(IntPtr dc, IntPtr rc);
  [DllImport("opengl32.dll")] public static extern bool wglDeleteContext(IntPtr rc);
  [DllImport("opengl32.dll")] public static extern IntPtr wglGetProcAddress(string n);
  [DllImport("kernel32.dll")] static extern IntPtr GetProcAddress(IntPtr h, string n);
  [DllImport("kernel32.dll")] static extern IntPtr LoadLibrary(string n);
  [DllImport("gdi32.dll")] static extern int ChoosePixelFormat(IntPtr dc, byte[] p);
  [DllImport("gdi32.dll")] static extern bool SetPixelFormat(IntPtr dc, int f, byte[] p);
  [DllImport("gdi32.dll")] public static extern bool SwapBuffers(IntPtr dc);
  [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr w);
  delegate IntPtr DCtx(IntPtr dc, IntPtr share, int[] attr); public delegate bool DSwapInt(int i); public static DSwapInt wglSwapIntervalEXT;
  static T Ext<T>(string n) where T : class { IntPtr p = wglGetProcAddress(n); if (p == IntPtr.Zero) return null; return Marshal.GetDelegateForFunctionPointer(p, typeof(T)) as T; }

  public static IntPtr Create(IntPtr dc) {
    var pfd = new byte[40]; pfd[0] = 40; pfd[2] = 1; BitConverter.GetBytes(0x4 | 0x20 | 0x1).CopyTo(pfd, 4); pfd[9] = 32; pfd[23] = 0;
    int f = ChoosePixelFormat(dc, pfd); if (f == 0 || !SetPixelFormat(dc, f, pfd)) throw new Exception("No suitable OpenGL pixel format.");
    IntPtr tmp = wglCreateContext(dc); wglMakeCurrent(dc, tmp); var mk = Ext<DCtx>("wglCreateContextAttribsARB"); if (mk == null) throw new Exception("This graphics driver does not offer OpenGL 4.5.");
    IntPtr rc = mk(dc, IntPtr.Zero, new int[] { 0x2091, 4, 0x2092, 5, 0x9126, 1, 0 }); if (rc == IntPtr.Zero) throw new Exception("This graphics card does not support OpenGL 4.5."); wglMakeCurrent(dc, rc); wglDeleteContext(tmp);
    IntPtr lib = LoadLibrary("opengl32.dll");
    foreach (var fi in typeof(GL).GetFields(BindingFlags.Public | BindingFlags.Static)) { if (!fi.Name.StartsWith("gl")) continue; IntPtr p = wglGetProcAddress(fi.Name); if (p == IntPtr.Zero || (long)p <= 3) p = GetProcAddress(lib, fi.Name); if (p == IntPtr.Zero) throw new Exception("Missing OpenGL function " + fi.Name); fi.SetValue(null, Marshal.GetDelegateForFunctionPointer(p, fi.FieldType)); }
    wglSwapIntervalEXT = Ext<DSwapInt>("wglSwapIntervalEXT"); return rc;
  }
  public static byte[] Z(string s) { return Encoding.ASCII.GetBytes(s + "\0"); }
}

public class Prog {
  public uint id; System.Collections.Generic.Dictionary<string, int> loc = new System.Collections.Generic.Dictionary<string, int>();
  static uint Sh(uint type, string src, string name) {
    uint s = GL.glCreateShader(type); byte[] b = Encoding.UTF8.GetBytes(src); IntPtr p = Marshal.AllocHGlobal(b.Length); Marshal.Copy(b, 0, p, b.Length); GL.glShaderSource(s, 1, new IntPtr[] { p }, new int[] { b.Length }); Marshal.FreeHGlobal(p); GL.glCompileShader(s); int ok; GL.glGetShaderiv(s, 0x8B81, out ok);
    if (ok == 0) { var l = new byte[8192]; int n; GL.glGetShaderInfoLog(s, 8192, out n, l); throw new Exception("Shader " + name + ":\n" + Encoding.ASCII.GetString(l, 0, n)); } return s;
  }
  public Prog(string vs, string fs, string name) { id = GL.glCreateProgram(); GL.glAttachShader(id, Sh(0x8B31, vs, name + ".v")); GL.glAttachShader(id, Sh(0x8B30, fs, name + ".f")); Link(name); }
  public Prog(string cs, string name) { id = GL.glCreateProgram(); GL.glAttachShader(id, Sh(0x91B9, cs, name + ".c")); Link(name); }
  void Link(string name) { GL.glLinkProgram(id); int ok; GL.glGetProgramiv(id, 0x8B82, out ok); if (ok == 0) { var l = new byte[8192]; int n; GL.glGetProgramInfoLog(id, 8192, out n, l); throw new Exception("Link " + name + ":\n" + Encoding.ASCII.GetString(l, 0, n)); } }
  public int L(string n) { int v; if (!loc.TryGetValue(n, out v)) loc[n] = v = GL.glGetUniformLocation(id, GL.Z(n)); return v; }
  public Prog Use() { GL.glUseProgram(id); return this; }
  public Prog I(string n, int v) { GL.glUniform1i(L(n), v); return this; }
  public Prog F(string n, double v) { GL.glUniform1f(L(n), (float)v); return this; }
  public Prog F2(string n, double a, double b) { GL.glUniform2f(L(n), (float)a, (float)b); return this; }
  public Prog F3(string n, double a, double b, double c) { GL.glUniform3f(L(n), (float)a, (float)b, (float)c); return this; }
  public Prog M(string n, float[] m) { GL.glUniformMatrix4fv(L(n), 1, 0, m); return this; }
  public Prog T(string n, int unit, uint target, uint tex) { GL.glActiveTexture(0x84C0 + (uint)unit); GL.glBindTexture(target, tex); GL.glUniform1i(L(n), unit); return this; }
  public Prog T(string n, int unit, uint tex) { return T(n, unit, 0x0DE1, tex); }
}
