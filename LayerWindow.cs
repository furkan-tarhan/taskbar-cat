using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Kedi;

/// <summary>
/// Çizildiği kadar yer kaplayan saydam pencere. Saydam pikseller tıklamayı
/// alttaki pencereye geçirir; odak hiçbir zaman çalınmaz.
/// </summary>
sealed class LayerWindow : Form
{
    readonly bool ghost;
    IntPtr dc, dib, oldObj;
    Bitmap? canvas;
    public event Action? Pressed, MenuAsked;
    public bool Hovering { get; private set; }

    /// <param name="ghost">Doğruysa fare bu pencereyi hiç görmez.</param>
    public LayerWindow(bool ghost = false)
    {
        this.ghost = ghost;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        Text = "Kedi";
        Cursor = Cursors.Hand;
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000 | 0x80 | 0x8 | 0x8000000; // LAYERED | TOOLWINDOW | TOPMOST | NOACTIVATE
            if (ghost) p.ExStyle |= 0x20;                  // TRANSPARENT
            return p;
        }
    }
    protected override bool ShowWithoutActivation => true;

    /// <param name="erase">Verilirse yalnızca bu bölgeler silinir, gerisi olduğu gibi kalır.</param>
    public void Present(Rectangle b, Action<Graphics> draw, List<RectangleF>? erase = null)
    {
        if (b.Width <= 0 || b.Height <= 0) return;
        bool fresh = EnsureCanvas(b.Width, b.Height);
        using (var g = Graphics.FromImage(canvas!))
        {
            if (erase == null || fresh) { g.SetClip(new Rectangle(0, 0, b.Width, b.Height)); g.Clear(Color.Transparent); }
            g.TranslateTransform(-b.X, -b.Y);
            if (erase is { Count: > 0 } && !fresh)
            {
                g.CompositingMode = CompositingMode.SourceCopy;
                g.FillRectangles(Brushes.Transparent, erase.ToArray());
                g.CompositingMode = CompositingMode.SourceOver;
            }
            draw(g);
            g.Flush(FlushIntention.Sync);
        }
        var pos = new Native.Pt { X = b.X, Y = b.Y };
        var size = new Native.Pt { X = b.Width, Y = b.Height };
        var zero = new Native.Pt();
        var blend = new Native.Blend { Alpha = 255, Format = 1 };
        Native.UpdateLayeredWindow(Handle, IntPtr.Zero, ref pos, ref size, dc, ref zero, 0, ref blend, 2);
    }

    bool EnsureCanvas(int w, int h)
    {
        if (canvas != null && canvas.Width >= w && canvas.Height >= h) return false;
        w = (Math.Max(w, canvas?.Width ?? 0) + 31) & ~31;
        h = (Math.Max(h, canvas?.Height ?? 0) + 31) & ~31;
        FreeCanvas();
        var bi = new Native.BmpInfo { Size = 40, Width = w, Height = -h, Planes = 1, Bits = 32 };
        dc = Native.CreateCompatibleDC(IntPtr.Zero);
        dib = Native.CreateDIBSection(dc, ref bi, 0, out var bits, IntPtr.Zero, 0);
        oldObj = Native.SelectObject(dc, dib);
        canvas = new Bitmap(w, h, w * 4, PixelFormat.Format32bppPArgb, bits);
        return true;
    }

    void FreeCanvas()
    {
        if (canvas == null) return;
        canvas.Dispose(); canvas = null;
        Native.SelectObject(dc, oldObj);
        Native.DeleteObject(dib);
        Native.DeleteDC(dc);
    }

    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) Pressed?.Invoke(); }
    protected override void OnMouseUp(MouseEventArgs e) { if (e.Button == MouseButtons.Right) MenuAsked?.Invoke(); }
    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); Hovering = true; }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Hovering = false; }
    protected override void Dispose(bool disposing) { FreeCanvas(); base.Dispose(disposing); }
}
