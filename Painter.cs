using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Kedi;

/// <summary>Sade şekiller, sol üstten vuran yumuşak ışıkla hafif hacimli. Birim: kedi ölçüsü, y yukarı.</summary>
public static class Painter
{
    static readonly Color Fur = Color.FromArgb(224, 146, 92), Far = Color.FromArgb(196, 120, 72), Stripe = Color.FromArgb(184, 104, 60),
        Cream = Color.FromArgb(247, 232, 212), Ink = Color.FromArgb(52, 42, 40), Pink = Color.FromArgb(226, 132, 128),
        Wool = Color.FromArgb(92, 146, 152), WoolDark = Color.FromArgb(68, 116, 124);

    static PointF P(float x, float y) => new(x, -y);
    static void Setup(Graphics g) { g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.TextRenderingHint = TextRenderingHint.AntiAlias; }
    static void Oval(Graphics g, Brush b, float x, float y, float rx, float ry) => g.FillEllipse(b, x - rx, -y - ry, rx * 2, ry * 2);

    static Color Mix(Color a, Color b, float t) => Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    static Color Light(Color c, float t) => Mix(c, Color.FromArgb(255, 238, 206), t);
    static Color Dark(Color c, float t) => Mix(c, Color.FromArgb(96, 42, 44), t);

    /// <summary>Yuvarlak hacim: ışık alan yer açık, kenarlar koyu. light: ışığın geldiği yan (-1 sol, 1 sağ).</summary>
    static void Ball(Graphics g, Color c, float x, float y, float rx, float ry, float light, float depth = 1)
    {
        using var around = new GraphicsPath();
        around.AddEllipse(x - rx * 1.08f, -y - ry * 1.08f, rx * 2.16f, ry * 2.16f);
        using var b = new PathGradientBrush(around)
        {
            CenterPoint = P(x + light * rx * 0.34f, y + ry * 0.42f),
            InterpolationColors = new ColorBlend { Colors = [Dark(c, 0.36f * depth), Dark(c, 0.13f * depth), c, Light(c, 0.38f * depth)], Positions = [0, 0.2f, 0.52f, 1] },
        };
        Oval(g, b, x, y, rx, ry);
    }

    /// <summary>Kenarı eriyen leke: parlama ya da gölge.</summary>
    static void Soft(Graphics g, Color c, float x, float y, float rx, float ry)
    {
        using var path = new GraphicsPath();
        path.AddEllipse(x - rx, -y - ry, rx * 2, ry * 2);
        using var b = new PathGradientBrush(path) { CenterColor = c, SurroundColors = [Color.FromArgb(0, c)] };
        g.FillPath(b, path);
    }

    public static Rectangle CatBounds(Cat c)
    {
        float u = c.Unit;
        return Rectangle.FromLTRB((int)(c.X - 44 * u), (int)(c.Floor - c.Y - 60 * u), (int)(c.X + 44 * u), (int)(c.Floor - c.Y + 5 * u));
    }

    public static void Cat(Graphics g, Cat c)
    {
        Setup(g);
        float u = c.Unit;
        var p = c.Pose;
        if (c.Y < 40 * u)
        {
            float k = 1 - c.Y / (40 * u);
            Soft(g, Color.FromArgb((int)(120 * k), 14, 10, 18), c.X + 2 * u, -c.Floor, (15 + 8 * MathF.Abs(c.Cos)) * u, 3.4f * u);
        }
        var st = g.Save();
        g.TranslateTransform(c.X, c.Floor - c.Y);
        if (MathF.Abs(c.Swing) > 0.002f)
        {
            // Ensesinden asılı gibi, tutulduğu nokta etrafında sallanır.
            g.TranslateTransform(0, -27 * u); g.RotateTransform(c.Swing * 180 / MathF.PI); g.TranslateTransform(0, 27 * u);
        }

        g.ScaleTransform(u, u);
        const float light = -1;
        float cos = c.Cos, sin = c.Sin;
        bool flop = c.Act == Act.Flop;

        // Her parçanın derinliği hesaplanır; uzaktaki önce çizilir. Kedi böylece gerçekten döner.
        var parts = new List<(float Depth, Action Draw)>
        {
            ((p.HipX + p.ChestX) / 2 * sin, () => Torso(g, c, p, flop, light)),
            (c.Act == Act.Sleep ? 9 : p.HipX * 1.6f * sin - 0.5f, () => Tail(g, c, p)),
            (p.HeadX * sin + 7, () => Head(g, c, p, light)),
        };
        void AddLeg(float jx, float jy, float fx, float fy, float side, float bias)
        {
            float jz = side * 2.7f, fz = side * 3.1f, depth = (jx * 0.4f + fx * 0.6f) * sin + fz * cos + bias;
            if (c.Act == Act.Groom && fy > 17) depth += 20;   // yalanırken pati yüzün önünde
            float near = 0.5f + 0.5f * side * cos;
            // Yandan bakınca duruşlar aynen, karşıdan bakınca bacaklar yan yana görünür.
            parts.Add((depth, () => Leg(g, jx * cos - jz * sin, jy, fx * cos - fz * sin, fy - depth * 0.05f * MathF.Abs(sin), near)));
        }
        AddLeg(p.ChestX + 0.5f, p.ChestY - 2, p.F1X, p.F1Y, -1, 0);
        AddLeg(p.ChestX + 0.5f, p.ChestY - 2, p.F2X, p.F2Y, 1, 0);
        AddLeg(p.HipX + 0.5f, p.HipY - 2, p.B1X, p.B1Y, -1, 0);
        AddLeg(p.HipX + 0.5f, p.HipY - 2, p.B2X, p.B2Y, 1, 0);
        if (flop) parts.Add((6, () => Ball(g, Cream, (p.HipX + p.ChestX) / 2 * cos, (p.HipY + p.ChestY) / 2 + 2.2f, 3.4f + 5.1f * MathF.Abs(cos), 3.4f, light, 0.6f)));
        foreach (var (_, draw) in parts.OrderBy(q => q.Depth)) draw();
        g.Restore(st);
        if (c.Says != null) Speech(g, c);
    }

    static void Tail(Graphics g, Cat c, Pose p)
    {
        var pts = c.Tail().Select(q => P(q.X, q.Y)).ToArray();
        // Koyudan açığa üst üste incelen katmanlar boru gibi yuvarlak gösterir.
        (float Width, float Up, float Tone)[] layers = [(4.3f, 0, -0.26f), (3.3f, 0.35f, 0), (1.5f, 0.85f, 0.26f)];
        foreach (bool end in (bool[])[false, true])
            foreach (var (w, up, tone) in layers)
            {
                using var pen = Tube(end ? Stripe : Fur, w * (1 + 0.75f * p.Puff), tone);
                var st = g.Save();
                g.TranslateTransform(0, -up);
                if (end) g.DrawLine(pen, Between(pts[3], pts[4], 0.55f), pts[4]); else g.DrawCurve(pen, pts, 0.5f);
                g.Restore(st);
            }
    }

    static Pen Tube(Color c, float w, float tone) =>
        new(tone < 0 ? Dark(c, -tone) : Light(c, tone), w) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

    static PointF Between(PointF a, PointF b, float t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

    /// <param name="near">0: uzak yandaki bacak, 1: bize yakın olan.</param>
    static void Leg(Graphics g, float x, float y, float fx, float fy, float near)
    {
        Color fur = Mix(Far, Fur, near), sock = Mix(Color.FromArgb(214, 194, 174), Cream, near);
        PointF top = P(x, y), foot = P(fx, fy + 2.4f);
        using (var shade = Tube(fur, 4.8f, -0.2f)) g.DrawLine(shade, Between(top, foot, 0.45f), foot);   // üst ucu gövdeye karışır
        using (var body = Tube(fur, 3.5f, 0)) g.DrawLine(body, top.X - 0.35f, top.Y - 0.3f, foot.X - 0.35f, foot.Y - 0.3f);
        Ball(g, sock, fx, fy + 1.9f, 3, 1.95f, 0, 0.5f + near * 0.15f);
    }

    static void Torso(Graphics g, Cat c, Pose p, bool belly, float light)
    {
        float cos = c.Cos, sin = c.Sin, hx = p.HipX * cos, cx = p.ChestX * cos;
        float dx = cx - hx, dy = p.ChestY - p.HipY, d = MathF.Max(MathF.Sqrt(dx * dx + dy * dy), 0.1f), nx = -dy / d, ny = dx / d;
        if (ny < 0) { nx = -nx; ny = -ny; }   // sırt hep üstte
        float top = MathF.Max(p.HipY + p.HipR, p.ChestY + p.ChestR) + 0.5f, low = MathF.Min(p.HipY - p.HipR, p.ChestY - p.ChestR) - 0.5f, hump = p.Arch * 4.5f * MathF.Abs(cos);
        using var fur = new LinearGradientBrush(P(0, top + hump), P(0, low), Fur, Fur)
        {
            InterpolationColors = new ColorBlend { Colors = [Light(Fur, 0.24f), Fur, Dark(Fur, 0.12f), Dark(Fur, 0.34f)], Positions = [0, 0.38f, 0.72f, 1] },
        };
        Color shine = Color.FromArgb(105, 255, 232, 196);
        void Hip()
        {
            Oval(g, fur, hx, p.HipY, p.HipR, p.HipR);
            Soft(g, shine, hx + light * p.HipR * 0.2f, p.HipY + p.HipR * 0.32f, p.HipR * 0.72f, p.HipR * 0.62f);
        }
        void Chest()
        {
            Oval(g, fur, cx, p.ChestY, p.ChestR, p.ChestR);
            Soft(g, shine, cx + light * p.ChestR * 0.2f, p.ChestY + p.ChestR * 0.3f, p.ChestR * 0.68f, p.ChestR * 0.6f);
        }
        using (var bridge = new GraphicsPath())
        {
            // Sırt hafif kavisli; korkunca kamburlaşır.
            bridge.AddClosedCurve([P(hx + nx * p.HipR, p.HipY + ny * p.HipR), P((hx + cx) / 2 + nx * (p.HipR + p.ChestR) * 0.5f, (p.HipY + p.ChestY) / 2 + ny * (p.HipR + p.ChestR) * 0.5f + hump),
                P(cx + nx * p.ChestR, p.ChestY + ny * p.ChestR), P(cx - nx * p.ChestR, p.ChestY - ny * p.ChestR), P(hx - nx * p.HipR, p.HipY - ny * p.HipR)], 0.15f + p.Arch * 0.25f);
            g.FillPath(fur, bridge);
        }
        if (sin >= 0) { Hip(); Chest(); } else { Chest(); Hip(); }

        // Göğüsteki beyazlık önden bakınca ortaya gelip genişler, arkadan görünmez.
        float front = Math.Clamp(1 + sin * 1.6f, 0, 1);
        if (!belly && front > 0.3f)
            Ball(g, Cream, cx + p.ChestR * 0.5f * cos, p.ChestY - 0.5f, p.ChestR * (0.42f + 0.2f * MathF.Max(0, sin)) * front, p.ChestR * 0.72f, light, 0.5f);
        if (belly) return;

        // Çizgiler sırtın iki yanından iner; gövdeyle birlikte döner, bize bakmayan yüz çizilmez.
        float sx = p.ChestX - p.HipX, len = MathF.Max(MathF.Sqrt(sx * sx + dy * dy), 0.1f), ux = -dy / len, uy = sx / len;
        for (int i = 0; i < 3; i++)
            foreach (int side in (int[])[-1, 1])
            {
                float k = 0.05f + i * 0.33f, r = p.HipR + (p.ChestR - p.HipR) * k, x = p.HipX + sx * k, y = p.HipY + dy * k + hump * MathF.Sin(k * MathF.PI);
                float facing = ux * 0.65f * sin + side * 0.76f * cos;
                if (facing < 0.12f) continue;
                using var pen = new Pen(Color.FromArgb((int)(255 * MathF.Min(1, facing * 2.4f)), Stripe), 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                PointF At(float up, float z) => P((x + ux * r * up) * cos - side * z * r * sin, y + uy * r * up);
                g.DrawLine(pen, At(0.88f, 0.45f), At(0.42f, 0.9f));
            }
    }

    static void Head(Graphics g, Cat c, Pose p, float light)
    {
        float hx = p.HeadX * c.Cos;
        // Başın gövdeye düşen gölgesi; yalnızca gövdenin üstünde görünür.
        if (c.Sin > -0.4f)
            using (var body = new GraphicsPath())
            {
                float r = p.ChestR - 0.4f;
                body.AddEllipse(p.ChestX * c.Cos - r, -p.ChestY - r, r * 2, r * 2);
                var clip = g.Save();
                g.SetClip(body, CombineMode.Intersect);
                Soft(g, Color.FromArgb(120, 84, 34, 36), hx, p.HeadY - 5.5f, 11.5f, 8);
                g.Restore(clip);
            }
        var st = g.Save();
        g.TranslateTransform(hx, -p.HeadY);
        g.RotateTransform(p.Tilt * c.Cos);
        using var inner = new LinearGradientBrush(P(0, 12), P(0, 5), Pink, Dark(Pink, 0.4f));
        using var pink = new SolidBrush(Pink);
        using var ink = new SolidBrush(Ink);
        using var line = new Pen(Ink, 1.05f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

        // Baş bir küre; yüzdeki her şey onun üstünde bir açıda durur ve başla birlikte döner.
        float yaw = c.HeadYaw * MathF.PI / 180, turn = MathF.Cos(yaw);
        float Across(float a) => MathF.Sin(yaw + a);
        float Toward(float a) => MathF.Cos(yaw + a);

        foreach (int s in (int[])[-1, 1])
        {
            float bx = s * 5.6f * turn, lean = s * (2 + p.Ears * 4) * turn, tipY = 13.2f - p.Ears * 5.5f, w = 2.2f + 1.4f * MathF.Abs(turn), side = MathF.Sign(bx == 0 ? s : bx);
            using var ear = new LinearGradientBrush(P(0, tipY + 0.5f), P(0, 1), side == light ? Light(Fur, 0.2f) : Fur, Dark(Fur, side == light ? 0.16f : 0.3f));
            g.FillPolygon(ear, [P(bx - w, side < 0 ? 5.2f : 4.6f), P(bx + lean, tipY), P(bx + w, side < 0 ? 4.6f : 5.2f), P(bx, 1)]);
            if (turn > 0.15f) g.FillPolygon(inner, [P(bx - 1.65f * turn, 6.1f), P(bx + lean * 0.8f, tipY - 2.4f), P(bx + 1.65f * turn, 6.1f)]);
        }
        Ball(g, Fur, 0, 0, 10, 8.4f, light);

        for (int i = -1; i <= 1; i++)
        {
            float a = i * 0.3f, see = Toward(a);
            // Alın çizgileri tepede olduğu için arkadan da görünür.
            using var stripe = new Pen(Stripe, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(stripe, P(Across(a) * 8.2f * 0.9f, 7.3f - MathF.Abs(i) * 0.5f), P(Across(a) * 8.2f, 4.6f + MathF.Abs(i) * 0.7f + (see < 0 ? 0.8f : 0)));
        }
        if (turn < -0.25f) { g.Restore(st); return; }

        float fy = c.LookY * 1.3f, fx = Across(0) * 10.4f, flat = 0.4f + 0.6f * MathF.Max(0, turn);
        Soft(g, Color.FromArgb(70, 96, 42, 44), fx, -4.2f + fy, 6.4f * flat, 4.4f);   // burnu öne çıkarır
        Ball(g, Cream, fx, -3.4f + fy, 5 * flat, 3.5f, light, 0.55f);
        foreach (int s in (int[])[-1, 1])
        {
            float a = s * 0.44f, see = Toward(a);
            if (see < 0.12f) continue;
            float ex = Across(a) * 10, ey = 0.9f + fy, open = p.Eye * (1 - c.Blink), n = MathF.Min(1, see * 1.12f);
            if (p.Smile > 0.5f) g.DrawArc(line, ex - 1.9f * n, -ey - 1.2f, 3.8f * n, 3.2f, 200, 140);
            else if (open < 0.3f) g.DrawArc(line, ex - 1.9f * n, -ey - 1.8f, 3.8f * n, 3, 20, 140);
            else
            {
                float w = 1.45f * (0.75f + 0.25f * p.Pupil) * n, h = 1.9f * MathF.Min(1.15f, open) * (0.8f + 0.2f * p.Pupil);
                Oval(g, ink, ex, ey, w, h);
                Oval(g, Brushes.White, ex - w * 0.3f, ey + h * 0.4f, 0.5f * n, 0.52f);
                if (p.Ears > 0.5f && p.Puff < 0.5f) g.DrawLine(line, P(ex - s * 2 * n, ey + 1.7f), P(ex + s * 1.8f * n, ey + 3));   // çatık kaş
            }
        }
        float nw = 1.2f * flat;
        g.FillPolygon(pink, [P(fx - nw, -1.7f + fy), P(fx + nw, -1.7f + fy), P(fx, -3 + fy)]);
        if (p.Mouth > 0.15f)
        {
            float m = p.Mouth;
            Oval(g, ink, fx, -3.7f - m * 1.4f + fy, (1.5f + m * 0.6f) * flat, 0.5f + m * 1.5f);
            Oval(g, pink, fx, -4.3f - m * 2 + fy, (0.9f + m * 0.4f) * flat, m * 0.7f);
        }
        else
        {
            using var thin = new Pen(Ink, 0.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            float mw = 2.4f * flat;
            g.DrawArc(thin, fx - mw, 2.5f - fy, mw, 2, 20, 150); g.DrawArc(thin, fx, 2.5f - fy, mw, 2, 10, 150);
        }
        g.Restore(st);
    }

    static void Speech(Graphics g, Cat c)
    {
        float u = c.Unit, t = c.SaysAge / 1.6f, a = MathF.Min(1, MathF.Min(t * 8, (1 - t) * 3));
        using var f = new Font("Segoe UI", 10.5f * u, FontStyle.Bold, GraphicsUnit.Pixel);
        using var path = new GraphicsPath();
        path.AddString(c.Says!, f.FontFamily, (int)FontStyle.Bold, 10.5f * u, new PointF(0, 0), StringFormat.GenericTypographic);
        var b = path.GetBounds();
        using var m = new Matrix();
        m.Translate(c.X - b.X - b.Width / 2 + c.Cos * 12 * u, c.Floor - c.Y - (c.Pose.HeadY + 17 + t * 5) * u - b.Bottom);
        path.Transform(m);
        // Koyu zeminde de açık zeminde de okunsun.
        using var rim = new Pen(Color.FromArgb((int)(210 * a), Ink), 2.6f * u) { LineJoin = LineJoin.Round };
        using var fill = new SolidBrush(Color.FromArgb((int)(255 * a), Cream));
        g.DrawPath(rim, path); g.FillPath(fill, path);
    }

    // ---- Yumak ----

    public static Rectangle YarnBounds(Yarn y, float floor, float u) =>
        Rectangle.FromLTRB((int)(y.X - y.R - 16 * u), (int)(floor - y.Y - y.R * 2 - 3), (int)(y.X + y.R + 16 * u), (int)(floor - y.Y + 4 * u));

    public static void Yarn(Graphics g, Yarn y, float floor, float u)
    {
        Setup(g);
        float r = y.R, cy = floor - y.Y - r;
        using var dark = new Pen(WoolDark, 0.95f * u) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        Soft(g, Color.FromArgb((int)(110 * MathF.Max(0, 1 - y.Y / (40 * u))), 14, 10, 18), y.X + u, -floor, r * 1.5f, 2.4f * u);
        // Ucu açılmış ip arkada sürünür.
        float s = y.Vx > 0 ? -1 : 1, lift = MathF.Min(6 * u, MathF.Abs(y.Vx) * 0.01f + y.Y * 0.2f);
        g.DrawCurve(dark, [new PointF(y.X + s * r * 0.6f, cy + r * 0.75f), new(y.X + s * (r + 4 * u), cy + r - 1 * u), new(y.X + s * (r + 8 * u), cy + r - 2.4f * u - lift), new(y.X + s * (r + 13 * u), cy + r - 0.6f * u - lift * 0.5f)]);
        Ball(g, Wool, y.X, -cy, r, r, -1);
        var st = g.Save();
        g.TranslateTransform(y.X, cy); g.RotateTransform(y.Angle * 180 / MathF.PI);
        g.DrawArc(dark, -r * 0.95f, -r * 0.55f, r * 1.9f, r * 1.5f, 200, 140);
        g.DrawArc(dark, -r * 0.9f, -r * 0.1f, r * 1.8f, r * 1.4f, 205, 130);
        g.DrawArc(dark, -r * 0.75f, -r * 0.95f, r * 1.2f, r * 1.8f, 290, 130);
        g.Restore(st);
        Soft(g, Color.FromArgb(95, 226, 248, 246), y.X - r * 0.32f, -cy + r * 0.4f, r * 0.55f, r * 0.45f);
    }

    // ---- Mama ve lazer ----

    public static Rectangle FoodBounds(Food f, float floor, float u) =>
        Rectangle.FromLTRB((int)(f.X - 14 * u), (int)(floor - f.Y - 14 * u), (int)(f.X + 14 * u), (int)(floor - f.Y + 4 * u));

    public static void Food(Graphics g, Food f, float floor, float u)
    {
        Setup(g);
        if (f.Left <= 0.02f) return;
        float k = 0.35f + 0.65f * f.Left;
        Soft(g, Color.FromArgb((int)(100 * MathF.Max(0, 1 - f.Y / (40 * u))), 14, 10, 18), f.X, -floor, 11 * u * k, 2 * u);
        var st = g.Save();
        g.TranslateTransform(f.X, floor - f.Y); g.ScaleTransform(u * k, u * k);
        Color fish = Color.FromArgb(126, 158, 186);
        using var fin = new SolidBrush(Dark(fish, 0.28f));
        using var ink = new SolidBrush(Ink);
        g.FillPolygon(fin, [P(4.5f, 3.6f), P(10, 7.2f), P(8.8f, 3.6f), P(10, 0.4f)]);
        g.FillPolygon(fin, [P(-2, 6), P(1.5f, 8.6f), P(3, 5.6f)]);
        Ball(g, fish, -1, 3.6f, 7, 3.6f, -1);
        Oval(g, ink, -4.6f, 4.4f, 0.75f, 0.85f);
        g.Restore(st);
    }

    public static Rectangle DotBounds(Point m, float u) => Rectangle.FromLTRB((int)(m.X - 12 * u), (int)(m.Y - 12 * u), (int)(m.X + 12 * u), (int)(m.Y + 12 * u));

    public static void Dot(Graphics g, Point m, float u)
    {
        Setup(g);
        Soft(g, Color.FromArgb(150, 255, 40, 40), m.X, -m.Y, 11 * u, 11 * u);
        using var red = new SolidBrush(Color.FromArgb(255, 48, 48));
        Oval(g, red, m.X, -m.Y, 3.4f * u, 3.4f * u);
        Oval(g, Brushes.White, m.X, -m.Y, 1.3f * u, 1.3f * u);
    }
}
