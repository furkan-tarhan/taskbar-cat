using System.Runtime.InteropServices;
using System.Text;

namespace Kedi;

static class Native
{
    [StructLayout(LayoutKind.Sequential)] public struct Pt { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)] public struct Rc { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential, Pack = 1)] public struct Blend { public byte Op, Flags, Alpha, Format; }
    [StructLayout(LayoutKind.Sequential)]
    public struct BmpInfo
    {
        public int Size, Width, Height; public short Planes, Bits;
        public int Compression, ImageSize, Xppm, Yppm, Used, Important, Color;
    }

    [DllImport("user32.dll")] public static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref Pt pos, ref Pt size, IntPtr src, ref Pt srcPos, int key, ref Blend blend, int flags);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Rc r);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int max);
    [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr h);
    [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] public static extern IntPtr CreateDIBSection(IntPtr dc, ref BmpInfo bi, int usage, out IntPtr bits, IntPtr section, int offset);
    [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);

    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);

    /// <summary>Sol tuş gerçekten basılı mı (pencere odağından ve tuş değişiminden bağımsız)?</summary>
    public static bool LeftDown => (GetAsyncKeyState(GetSystemMetrics(23) != 0 ? 2 : 1) & 0x8000) != 0;

    [StructLayout(LayoutKind.Sequential)] struct LastInput { public uint Size, Time; }
    [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LastInput i);

    /// <summary>Fareye/klavyeye kaç saniyedir dokunulmadı (neye basıldığı bilinmez).</summary>
    public static float IdleSeconds
    {
        get
        {
            var i = new LastInput { Size = 8 };
            return GetLastInputInfo(ref i) ? unchecked((uint)Environment.TickCount - i.Time) / 1000f : 0;
        }
    }

    /// <summary>Verilen ekranda tam ekran bir uygulama (oyun, video) önde mi?</summary>
    public static bool FullscreenAppOn(Rectangle screen)
    {
        var h = GetForegroundWindow();
        if (h == IntPtr.Zero || !GetWindowRect(h, out var r)) return false;
        if (r.L > screen.Left || r.T > screen.Top || r.R < screen.Right || r.B < screen.Bottom) return false;
        var s = new StringBuilder(128);
        GetClassName(h, s, s.Capacity);
        return s.ToString() is not ("Progman" or "WorkerW" or "Shell_TrayWnd" or "XamlExplorerHostIslandWindow"
            or "Windows.UI.Core.CoreWindow" or "ForegroundStaging" or "MultitaskingViewFrame");
    }
}
