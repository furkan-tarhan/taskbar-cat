namespace Kedi;

public enum Act { Sit, Groom, Yawn, Walk, Run, Sleep, Stretch, Meow, Swipe, Grump, Purr, Flop, Held, Fall, Land, Stalk, Pounce, Bat, Sneeze, Startle, Eat }

/// <summary>Kedinin duruşu. Hepsi sayı olduğu için duruşlar birbirine yumuşakça karışır. x ileri, y yukarı.</summary>
public struct Pose
{
    public float HipX, HipY, HipR, ChestX, ChestY, ChestR, HeadX, HeadY, Tilt, Ears;
    public float Tail1, Tail2, Tail3;                     // kuyruk parçalarının açısı: 0 ileri, 90 yukarı, 180 geri
    public float F1X, F1Y, F2X, F2Y, B1X, B1Y, B2X, B2Y;  // patiler
    public float Eye, Smile, Mouth, Pupil, Away, Arch, Puff;   // Arch: sırt kamburu, Puff: kabaran kuyruk

    public static Pose Mix(Pose a, Pose b, float t)
    {
        var x = System.Runtime.InteropServices.MemoryMarshal.Cast<Pose, float>(new Span<Pose>(ref a));
        var y = System.Runtime.InteropServices.MemoryMarshal.Cast<Pose, float>(new Span<Pose>(ref b));
        for (int i = 0; i < x.Length; i++) x[i] += (y[i] - x[i]) * t;
        return a;
    }

    public static readonly Pose Sit = new()
    {
        HipX = -5, HipY = 8.5f, HipR = 8.5f, ChestX = 2.5f, ChestY = 15.5f, ChestR = 6.6f, HeadX = 5, HeadY = 28,
        Tail1 = 185, Tail2 = 172, Tail3 = 130, F1X = 5.5f, F2X = 8.5f, B1X = -1, B2X = 1.5f, Eye = 1, Pupil = 1,
    };
    public static readonly Pose Stand = new()
    {
        HipX = -10, HipY = 13, HipR = 6.6f, ChestX = 7, ChestY = 13.5f, ChestR = 6.4f, HeadX = 14, HeadY = 22.5f,
        Tail1 = 140, Tail2 = 105, Tail3 = 75, F1X = 7, F2X = 10, B1X = -12, B2X = -9, Eye = 1, Pupil = 1,
    };
    public static readonly Pose Sleep = new()
    {
        HipX = -5, HipY = 7.6f, HipR = 7.8f, ChestX = 4, ChestY = 6.8f, ChestR = 7, HeadX = 10, HeadY = 7.8f, Tilt = 14,
        Tail1 = 215, Tail2 = 350, Tail3 = 362, F1X = 8, F2X = 11, B1X = -3, B2X = 0, Pupil = 1,
    };
    public static readonly Pose Stretch = new()
    {
        HipX = -9, HipY = 16, HipR = 6.6f, ChestX = 6, ChestY = 7.5f, ChestR = 6, HeadX = 13, HeadY = 11, Tilt = -12, Ears = 0.3f,
        Tail1 = 115, Tail2 = 85, Tail3 = 55, F1X = 17, F2X = 20, B1X = -11, B2X = -8, Mouth = 0.7f, Pupil = 1,
    };
    public static readonly Pose Crouch = new()
    {
        HipX = -9, HipY = 10.5f, HipR = 7, ChestX = 6, ChestY = 7, ChestR = 6.2f, HeadX = 14, HeadY = 11.5f, Ears = 0.15f,
        Tail1 = 180, Tail2 = 178, Tail3 = 165, F1X = 9, F2X = 13, B1X = -10, B2X = -6, Eye = 1.1f, Pupil = 1.5f,
    };
    public static readonly Pose Leap = new()
    {
        HipX = -10, HipY = 11, HipR = 6.3f, ChestX = 7, ChestY = 15, ChestR = 6, HeadX = 14.5f, HeadY = 22, Ears = 0.2f,
        Tail1 = 190, Tail2 = 175, Tail3 = 160, F1X = 18, F1Y = 13, F2X = 20, F2Y = 17, B1X = -19, B1Y = 3, B2X = -17, B2Y = 0, Eye = 1.1f, Pupil = 1.5f,
    };
    public static readonly Pose Held = new()
    {
        HipX = 1, HipY = 9, HipR = 7.4f, ChestX = 0, ChestY = 21, ChestR = 6.2f, HeadX = 2.5f, HeadY = 32, Ears = 0.35f,
        Tail1 = 265, Tail2 = 285, Tail3 = 320, F1X = 5.5f, F1Y = 13, F2X = 8, F2Y = 14.5f, B1X = 5, B1Y = 0, B2X = 8, B2Y = 1.5f, Eye = 1.1f, Pupil = 1.3f,
    };
    public static readonly Pose Flop = new()
    {
        HipX = -8, HipY = 7, HipR = 7.4f, ChestX = 5, ChestY = 6.4f, ChestR = 6.6f, HeadX = 15, HeadY = 8, Tilt = 38,
        Tail1 = 190, Tail2 = 176, Tail3 = 150, F1X = 5, F1Y = 16, F2X = 11, F2Y = 15, B1X = -9, B1Y = 16, B2X = -3, B2Y = 15, Smile = 1, Pupil = 1,
    };
    public static readonly Pose Startle = new()
    {
        HipX = -8, HipY = 16.5f, HipR = 6.6f, ChestX = 6, ChestY = 15.5f, ChestR = 6.2f, HeadX = 12, HeadY = 20, Ears = 0.8f, Arch = 1, Puff = 1,
        Tail1 = 110, Tail2 = 92, Tail3 = 86, F1X = 6, F2X = 9, B1X = -10, B2X = -7, Eye = 1.15f, Pupil = 1.7f, Mouth = 0.6f,
    };
    public static readonly Pose Eat = Stand with { HeadX = 16, HeadY = 10.5f, ChestY = 10.5f, F1X = 6, F2X = 9, Eye = 0, Tilt = 8 };
    public static readonly Pose Grump = Sit with { HeadY = 27, HeadX = 2, Ears = 0.85f, Away = 1, Tail1 = 180, Tail2 = 178, Tail3 = 175, F1X = 3, F2X = 6 };
}

/// <summary>Yün yumağı: tutulup atılabilir, kedi peşinden koşar.</summary>
public sealed class Yarn
{
    public float X, Y, Vx, Vy, Angle, R;   // Y: yerden yükseklik
    public bool Held;
    public bool Moving => Held || MathF.Abs(Vx) > 30 || Y > 2;

    public void Update(float dt, float unit, float left, float right)
    {
        if (Held) return;
        Vy -= 1500 * unit * dt;
        X += Vx * dt; Y += Vy * dt;
        if (Y <= 0)
        {
            Y = 0;
            Vy = Vy < -90 * unit ? -Vy * 0.45f : 0;
            Vx *= MathF.Exp(-dt * 1.3f);
            if (MathF.Abs(Vx) < 6 * unit) Vx = 0;
        }
        if (X < left + R) { X = left + R; Vx = MathF.Abs(Vx) * 0.6f; }
        if (X > right - R) { X = right - R; Vx = -MathF.Abs(Vx) * 0.6f; }
        Angle += Vx * dt / R;
    }
}

/// <summary>Yere düşen minik balık maması.</summary>
public sealed class Food
{
    public float X, Y, Vy, Left = 1;   // Left: kalan kısmı (1..0)
    public void Update(float dt, float unit)
    {
        if (Y <= 0 && Vy <= 0) { Y = 0; return; }
        Vy -= 1500 * unit * dt; Y += Vy * dt;
        if (Y <= 0) { Y = 0; Vy = Vy < -120 * unit ? -Vy * 0.3f : 0; }
    }
}

/// <summary>Kedinin huyları ve hareketleri.</summary>
public sealed class Cat
{
    readonly Random rnd;
    public float Unit { get; }
    public float Left, Right, Floor;
    public float X, Y;                     // Y: yerden yükseklik
    /// <summary>Gövdenin yönü, derece: 0 sağ, 90 yüzü bize dönük, 180 sol, 270 sırtı bize dönük.</summary>
    public float Yaw { get; private set; }
    public float Cos => MathF.Cos(Yaw * MathF.PI / 180);
    public float Sin => MathF.Sin(Yaw * MathF.PI / 180);
    /// <summary>Başın sağa (+) ya da sola (-) dönüklüğü, derece; 180 ensesi.</summary>
    public float HeadYaw => LookX * 21 + Pose.Away * 180 * (dir > 0 ? 1 : -1);
    public float Swing { get; private set; }       // tutulurken sallanma (radyan)
    public Act Act { get; private set; } = Act.Sit;
    public Pose Pose { get; private set; } = Pose.Sit;
    public float LookX { get; private set; }
    public float LookY { get; private set; }
    public float Blink { get; private set; }
    /// <summary>Kedinin söylediği şey ve ne kadardır havada olduğu.</summary>
    public string? Says { get; private set; }
    public float SaysAge { get; private set; }
    public Yarn? Toy;
    public Food? Meal;
    /// <summary>İmleç şu an lazer noktası mı?</summary>
    public bool Laser;

    float time, t, dur = 5, vx, vy, goal, stride, lonely, bored, nextBlink = 2;
    float anger, love, wagSpeed = 1.5f, wag = 8;
    int dir = 1, bats, lastTurn, turns;
    float turnAge, turnX, huntRest, toyRest;
    float gripX, swingV;
    bool zoom;

    public Cat(float unit, float left, float right, float floor, float x, int? seed = null)
    {
        Unit = unit; Left = left; Right = right; Floor = floor; X = x;
        rnd = seed is { } s ? new Random(s) : new Random();
    }

    float Any(float a, float b) => a + rnd.NextSingle() * (b - a);
    void Go(Act a, float seconds) { Act = a; t = 0; dur = seconds; }
    void Rest() { zoom = false; Go(Act.Sit, Any(4, 12)); }
    void Say(string s) { Says = s; SaysAge = 0; }
    void FaceTo(float x) { if (MathF.Abs(x - X) > 4 * Unit) dir = x > X ? 1 : -1; }

    /// <summary>Kuyruğun noktaları; ekran yönünde, kedi ölçüsünde, y yukarı.</summary>
    public PointF[] Tail()
    {
        var p = Pose;
        var pts = new PointF[5];
        float x = p.HipX - p.HipR * 0.62f, y = MathF.Max(2, p.HipY - p.HipR * 0.35f);
        pts[0] = new(x * Cos, y);
        float[] a = [p.Tail1, (p.Tail1 + p.Tail2) / 2, p.Tail2, p.Tail3];
        for (int i = 0; i < 4; i++)
        {
            x += MathF.Cos(a[i] * MathF.PI / 180) * 5.2f; y = MathF.Max(2, y + MathF.Sin(a[i] * MathF.PI / 180) * 5.2f);
            // Bize dönükken kuyruk tam arkada kalmaz, yandan görünür.
            pts[i + 1] = new(x * Cos - (i + 1) * 1.5f * Sin, y);
        }
        return pts;
    }

    // ---- Dokunuşlar ----

    /// <summary>Üstüne tıklandı; nereye tıklandığı önemlidir.</summary>
    public void Poke(float mx, float my = float.NaN)
    {
        lonely = 0;
        bool belly = Act == Act.Flop;
        if (Act is Act.Held or Act.Fall or Act.Pounce or Act.Startle or Act.Eat) return;
        float px = (mx - X) / Unit, py = (Floor - Y - my) / Unit;
        bool nose = MathF.Abs(px - Pose.HeadX * Cos - LookX * 3.6f) < 4.2f && MathF.Abs(py - Pose.HeadY + 2) < 4;
        if (Tail().Skip(2).Any(q => MathF.Abs(q.X - px) < 4.5f && MathF.Abs(q.Y - py) < 4.5f) && Act != Act.Flop)
        {
            // Kuyruğuna basılınca tüyleri kabarıp havaya sıçrar.
            Say("hiii!"); vy = 330 * Unit; vx = 0; anger += 1; fleeFrom = mx; Go(Act.Startle, 0.95f); return;
        }
        if (Act == Act.Sleep) { Go(Act.Stretch, 1.5f); return; }
        if (nose && anger < 1.8f && (Act is Act.Sit or Act.Meow or Act.Purr or Act.Walk)) { Go(Act.Sneeze, 1.35f); return; }
        FaceTo(mx);
        anger += belly ? 1.5f : 1;
        // Küsken dürtmek küslüğü uzatır; aşırı dürtünce sırtını döner.
        if (Act == Act.Grump) { t = MathF.Min(t, 1); dir = mx > X ? -1 : 1; return; }
        if (anger > 4.5f) { anger = 2; dir = mx > X ? -1 : 1; Say("hıh"); Go(Act.Grump, 9); }
        else if (anger > 1.8f || belly) Go(Act.Swipe, 0.55f);
        else { Say(rnd.Next(4) == 0 ? "mırnav" : "miyav"); Go(Act.Meow, 1); }
    }

    /// <summary>Basmadan üstünde gezdirildi.</summary>
    public void Stroke(float distance)
    {
        lonely = 0;
        if (Act is Act.Sit or Act.Groom or Act.Meow or Act.Walk or Act.Yawn or Act.Purr or Act.Grump or Act.Sleep)
        {
            love += distance / (26 * Unit);
            if (Act == Act.Sleep) return;   // uyurken okşanınca uyanmaz, yalnızca gülümser
            if (Act == Act.Grump) { if (love > 9) { love = 3; anger = 0; Say("mırr"); Go(Act.Purr, 3); } return; }
            if (Act == Act.Purr) { t = MathF.Min(t, 1); if (love > 22) { love = 0; Go(Act.Flop, 6); } }
            else if (love > 4) { Say("mırr"); Go(Act.Purr, 2.5f); }
        }
        else if (Act == Act.Flop) t = MathF.Min(t, 3);
    }

    public void Grab(float mx) { lonely = 0; chasing = hunting = eating = false; gripX = mx; swingV = 0; Go(Act.Held, 0); }

    public void Drop(float speedX)
    {
        if (Act != Act.Held) return;
        vx = Math.Clamp(speedX, -900 * Unit, 900 * Unit) * 0.6f; vy = 0;
        Go(Act.Fall, 0);
    }

    /// <summary>Uzun bir aradan sonra geri dönüldü.</summary>
    public void WelcomeBack() { lonely = 0; if (Act is Act.Sleep or Act.Sit or Act.Groom) { welcome = true; Go(Act.Stretch, 1.6f); } }
    bool welcome;
    float fleeFrom;

    public void ComeTo(float x) { if (Act is Act.Held or Act.Fall or Act.Pounce or Act.Startle) return; lonely = 0; chasing = false; goal = Clamp(x); zoom = false; Go(Act.Run, 9); }
    float Clamp(float x) => Math.Clamp(x, Left + 26 * Unit, Right - 26 * Unit);

    // ---- Zaman ----

    public void Update(float dt, float mx, float my)
    {
        time += dt; t += dt; lonely += dt; bored += dt;
        huntRest -= dt; toyRest -= dt;
        anger = MathF.Max(0, anger - dt * 0.3f); love = MathF.Max(0, love - dt * 1.2f);
        if (Says != null && (SaysAge += dt) > 1.6f) Says = null;

        Wiggled(dt, mx, my);
        Step(dt, mx, my);
        X = Math.Clamp(X, Left + 20 * Unit, Right - 20 * Unit);

        // Dönerken yüzü bize bakan taraftan geçer; küsünce öbür taraftan, sırtını döner.
        float aim = dir > 0 ? (Act == Act.Grump ? -62 : 0) : (Act == Act.Grump ? 242 : 180), turn = aim - Yaw;
        // Önden geçiş yalnızca sağ-sol arasında; sırtı dönükken hep kısa yoldan, arkadan döner.
        if (Yaw is < 0 or > 180 || aim is < 0 or > 180) turn = MathF.IEEERemainder(turn, 360);
        Yaw += MathF.Sign(turn) * MathF.Min(MathF.Abs(turn), dt * (Act == Act.Run ? 900 : 170 + MathF.Min(MathF.Abs(turn), 90) * 4));
        if (Yaw <= -90) Yaw += 360; else if (Yaw > 270) Yaw -= 360;
        Animate(dt);

        // İlgisini ne çekiyorsa ona bakar.
        float lx = mx, ly = my;
        if (Toy is { Moving: true } y && toyRest <= 0) { lx = y.X; ly = Floor - y.Y; }
        if (Meal is { } f) { lx = f.X; ly = Floor - f.Y; }
        float dx = lx - X, dy = Floor - Y - 28 * Unit - ly, d = MathF.Max(MathF.Sqrt(dx * dx + dy * dy), 1), near = MathF.Min(1, d / (60 * Unit));
        if (Act is Act.Walk or Act.Run) { dx = d * dir; dy = 0; }
        float ease = 1 - MathF.Exp(-dt * 7);
        LookX += (dx / d * near - LookX) * ease; LookY += (dy / d * near - LookY) * ease;

        lastX = mx; lastY = my;
        nextBlink -= dt;
        if (nextBlink < -0.16f) nextBlink = Any(2, 6);
        Blink = nextBlink < 0 && Act is not (Act.Swipe or Act.Stalk or Act.Pounce) ? MathF.Sin(-nextBlink / 0.16f * MathF.PI) : 0;
    }

    /// <summary>İmleç kedinin önünde sağa sola oynatılıyor mu? Düz geçişler sayılmaz.</summary>
    void Wiggled(float dt, float mx, float my)
    {
        turnAge += dt;
        if (turnAge > 0.7f) { turns = 0; turnAge = 0; turnX = mx; lastTurn = 0; }
        float d = mx - turnX;
        if (MathF.Abs(d) > 14 * Unit)
        {
            int s = MathF.Sign(d);
            if (s != lastTurn) { turns++; turnAge = 0; lastTurn = s; }
            turnX = mx;
        }
        bool close = MathF.Abs(mx - X) is var gap && gap < 280 * Unit && gap > 24 * Unit && Floor - my < 150 * Unit;
        if (turns >= 4 && close && huntRest <= 0 && (Act is Act.Sit or Act.Groom or Act.Walk or Act.Meow or Act.Yawn))
        { turns = 0; lonely = 0; FaceTo(mx); Go(Act.Stalk, Any(0.9f, 1.4f)); }
    }

    void Step(float dt, float mx, float my)
    {
        float u = Unit;
        bool free = Act is Act.Sit or Act.Groom or Act.Walk or Act.Yawn or Act.Meow or Act.Purr or Act.Land;
        // Mama kokusu uyuyan kediyi bile kaldırır.
        if (Meal is { Y: <= 0 } && !eating && (free || Act is Act.Sleep or Act.Flop or Act.Grump)) { lonely = 0; anger = 0; chasing = false; eating = true; Go(Act.Run, 15); }
        else if (Laser && Meal == null && (free && Act != Act.Land || Act == Act.Sleep) && laserRest <= 0) { lonely = 0; chasing = false; hunting = true; Go(Act.Run, 30); }
        laserRest -= dt;
        if ((Act is Act.Sit or Act.Groom or Act.Walk or Act.Yawn or Act.Meow) && toyRest <= 0
            && Toy is { Moving: true, Held: false } toy && MathF.Abs(toy.X - X) < 900 * u)
        { lonely = 0; bats = rnd.Next(3, 7); chasing = true; Go(Act.Run, 12); }

        switch (Act)
        {
            case Act.Sit:
                if (t < dur) break;
                Choose();
                break;
            case Act.Groom: case Act.Meow: case Act.Purr:
                if (t > dur) Rest();
                break;
            case Act.Yawn:
                if (t > dur) { if (lonely > 60) Go(Act.Sleep, Any(120, 400)); else Rest(); }
                break;
            case Act.Swipe:
                if (t > dur) Rest();
                break;
            case Act.Grump:
                if (t > dur) { anger = 0; Rest(); }
                break;
            case Act.Flop:
                if (t > dur) Go(Act.Stretch, 1.2f);
                break;
            case Act.Sleep:
                if (t > dur) { lonely = 0; Go(Act.Stretch, 1.6f); }
                break;
            case Act.Stretch:
                if (t <= dur) break;
                if (welcome) { welcome = false; FaceTo(mx); Say("miyav"); Go(Act.Meow, 1.2f); } else Rest();
                break;
            case Act.Walk: case Act.Run:
                Travel(dt);
                break;
            case Act.Stalk:
                FaceTo(mx);
                if (t > dur) { Spring(Clamp(mx), Math.Clamp(Floor - my, 14 * u, 110 * u)); }
                break;
            case Act.Pounce: case Act.Fall:
                vy -= 1700 * u * dt;
                X += vx * dt; Y += vy * dt;
                if (Y > 0 || vy > 0) break;
                Y = 0; vx = 0;
                huntRest = 7;
                Go(Act.Land, Act == Act.Fall ? 0.45f : 0.3f);
                break;
            case Act.Land:
                if (t > dur) { if (!Laser && MathF.Abs(mx - X) < 34 * u && Floor - my < 50 * u) { FaceTo(mx); Go(Act.Swipe, 0.55f); } else Rest(); }
                break;
            case Act.Bat:
                if (Toy is { } b && t - dt < 0.16f && t >= 0.16f && !b.Held && MathF.Abs(b.X - X) < 40 * u)
                {
                    int away = rnd.Next(5) == 0 ? -dir : dir;
                    b.Vx = away * Any(130, 330) * u; b.Vy = Any(60, 220) * u;
                }
                if (t < dur) break;
                if (--bats <= 0) { chasing = false; toyRest = Any(15, 40); Go(rnd.Next(3) == 0 ? Act.Groom : Act.Sit, 4); }
                else Go(Act.Run, 12);
                break;
            case Act.Sneeze:
                if (t - dt < 0.75f && t >= 0.75f) Say("hapşu!");
                if (t > dur) Rest();
                break;
            case Act.Startle:
                vy -= 1700 * u * dt; Y = MathF.Max(0, Y + vy * dt);
                if (t < dur || Y > 0) break;
                goal = Clamp(X + (X > fleeFrom ? 1 : -1) * Any(130, 230) * u);
                if (MathF.Abs(goal - X) < 60 * u) goal = Clamp(X - (goal - X) - MathF.Sign(goal - (Left + Right) / 2) * 180 * u);
                Go(Act.Run, 6);
                break;
            case Act.Eat:
                if (Meal is { } meal) meal.Left = MathF.Max(0, 1 - t / dur);
                if (t < dur) break;
                Meal = null; eating = false; Say("mırr");
                Go(Act.Groom, 5);
                break;
            case Act.Held:
                // Ensesinden asılı; sallantısı sarkaç gibi söner.
                float pull = (mx - gripX) / MathF.Max(dt, 0.001f); gripX = mx;
                swingV += (-Swing * 90 - swingV * 5 - pull * 0.035f / u) * dt;
                Swing = Math.Clamp(Swing + swingV * dt, -1.1f, 1.1f);
                X = mx; Y = MathF.Max(0, Floor - my - 27 * u);
                break;
        }
        if (Act != Act.Held) Swing *= MathF.Exp(-dt * 14);
    }
    bool chasing, eating, hunting;
    float laserRest;

    void Choose()
    {
        float r = rnd.NextSingle();
        if (lonely > 100 && r < 0.45f) { Go(Act.Yawn, 1.7f); return; }
        if (bored > 700 && r < 0.12f)
        {
            // Durup dururken bir uçtan bir uca koşturur; nadirdir.
            bored = 0; zoom = true;
            goal = Clamp(X < (Left + Right) / 2 ? X + Any(400, 800) * Unit : X - Any(400, 800) * Unit);
            Go(Act.Run, 12); return;
        }
        if (r < 0.38f) Go(Act.Groom, Any(3, 6));
        else if (r < 0.48f) Go(Act.Yawn, 1.7f);
        else if (r < 0.75f)
        {
            goal = Clamp(X + (rnd.Next(2) * 2 - 1) * Any(50, 260) * Unit);
            if (MathF.Abs(goal - X) < 25 * Unit) { Rest(); return; }
            Go(Act.Walk, 20);
        }
        else Rest();
    }

    void Travel(float dt)
    {
        float u = Unit;
        if (eating)
        {
            if (Meal is not { } meal) { eating = false; Rest(); return; }
            float gap = 17 * u, side = MathF.Abs(meal.X - X) < 2 * u ? dir : MathF.Sign(meal.X - X);
            if (meal.X - gap < Left + 20 * u) side = -1; else if (meal.X + gap > Right - 20 * u) side = 1;
            goal = meal.X - side * gap;
            if (MathF.Abs(goal - X) < 2.5f * u) { dir = side > 0 ? 1 : -1; Say("ham ham"); Go(Act.Eat, 2.8f); return; }
        }
        else if (hunting)
        {
            // Lazer noktası: altına koşar, yetişince üstüne atlar.
            if (!Laser) { hunting = false; Rest(); return; }
            goal = Clamp(lastX);
            if (MathF.Abs(goal - X) < 46 * u) { hunting = false; laserRest = 0.35f; FaceTo(lastX); Spring(goal, Math.Clamp(Floor - lastY - 12 * u, 12 * u, 130 * u)); return; }
        }
        else if (chasing)
        {
            if (Toy is not { } toy || toy.Held || t > dur) { chasing = false; Rest(); return; }
            float side = toy.X > X ? -1 : 1;
            goal = toy.X + side * 15 * u;
            if (MathF.Abs(toy.X - X) < 21 * u && toy.Y < 26 * u) { FaceTo(toy.X); Go(Act.Bat, 0.45f); return; }
        }
        float left = goal - X, speed = (Act == Act.Run ? 210 : 42) * u;
        if (MathF.Abs(left) > 2 * u) dir = left > 0 ? 1 : -1;
        // Dönüşünü bitirmeden hızlanmaz; geri geri kaymaz.
        float move = MathF.Min(MathF.Abs(left), speed * dt * Math.Clamp(Cos * dir, 0.05f, 1));
        X += dir * move;
        stride += move / u;
        if (MathF.Abs(left) < 2 * u && !chasing && !hunting && !eating || t > dur)
        {
            chasing = hunting = eating = false;
            if (zoom && rnd.Next(2) == 0) { goal = Clamp(X - dir * Any(200, 500) * u); zoom = false; Go(Act.Run, 8); }
            else Rest();
        }
    }

    void Spring(float x, float height)
    {
        float g = 1700 * Unit;
        vy = MathF.Sqrt(2 * g * height);
        vx = Math.Clamp((x - X) / (2 * vy / g), -900 * Unit, 900 * Unit);
        Go(Act.Pounce, 0);
    }

    // ---- Duruş ----

    void Animate(float dt)
    {
        var p = Pose.Sit;
        float rate = 11, swish = 7, speed = 1.5f;
        float breath = MathF.Sin(time * 2.2f);
        switch (Act)
        {
            case Act.Sit: break;
            case Act.Meow:
                p.Mouth = MathF.Sin(Math.Clamp(t / 0.7f, 0, 1) * MathF.PI); p.HeadY += p.Mouth * 1.2f; p.Tilt = -6 * p.Mouth; break;
            case Act.Groom:
            {
                // Patisini yalar, kulağının arkasını siler.
                float lick = MathF.Sin(t * 7); bool wipe = t % 3 > 1.9f;
                p.F2X = 11; p.F2Y = wipe ? 27 + lick * 3 : 20 + lick * 1.3f;
                p.HeadX += 1; p.HeadY -= 1.5f - lick * 0.5f; p.Tilt = wipe ? 16 : 10 + lick * 3; p.Eye = 0; break;
            }
            case Act.Yawn:
            {
                float y = MathF.Sin(Math.Clamp(t / 1.5f, 0, 1) * MathF.PI);
                p.Mouth = y * 1.6f; p.Eye = 1 - y; p.Tilt = -13 * y; p.HeadY += y; p.Ears = 0.4f * y; break;
            }
            case Act.Swipe:
            {
                float s = MathF.Sin(Math.Clamp(t / 0.35f, 0, 1) * MathF.PI);
                p.F2X = 9 + 11 * s; p.F2Y = 15 * s; p.ChestX += 1.5f * s; p.HeadX += s; p.Ears = 0.6f; p.Pupil = 1.3f; rate = 32; speed = 7; swish = 16; break;
            }
            case Act.Bat:
            {
                float s = MathF.Sin(Math.Clamp(t / 0.32f, 0, 1) * MathF.PI);
                p = Pose.Stand; p.F2X = 11 + 9 * s; p.F2Y = 7 * s; p.HeadY -= 4; p.HeadX += 1; p.ChestY -= 1.5f; p.Pupil = 1.4f; rate = 26; speed = 6; swish = 14; break;
            }
            case Act.Grump: p = Pose.Grump; speed = 8; swish = MathF.Sin(time * 1.3f) > 0.2f ? 20 : 2; break;
            case Act.Purr:
                p.Smile = 1; p.HeadY += 0.8f + MathF.Sin(time * 60) * 0.18f; p.Tilt = 7 * MathF.Sin(time * 1.4f); speed = 2.2f; swish = 16; p.Tail3 = 100; break;
            case Act.Flop:
                p = Pose.Flop; p.F1Y += MathF.Sin(time * 3) * 1.6f; p.F2Y += MathF.Sin(time * 3 + 2) * 1.6f; p.B1Y += MathF.Sin(time * 2) * 1.2f; rate = 8; speed = 2; swish = 14; break;
            case Act.Sleep:
                p = Pose.Sleep; breath = MathF.Sin(time * 1.3f) * 2; p.Smile = MathF.Min(1, love / 5); rate = 4; swish = MathF.Sin(time * 0.31f) > 0.93f ? 6 : 0; break;
            case Act.Stretch:
            {
                p = Pose.Stretch; float k = MathF.Sin(Math.Clamp(t / dur, 0, 1) * MathF.PI);
                p = Pose.Mix(Pose.Stand, p, MathF.Min(1, k * 1.5f)); rate = 9; break;
            }
            case Act.Walk: case Act.Run:
            {
                p = Pose.Stand;
                bool run = Act == Act.Run;
                float len = run ? 9 : 4.6f, lift = run ? 5 : 3, w = stride / (run ? 9.5f : 4.6f);
                (p.F1X, p.F1Y) = Foot(7.5f, w); (p.F2X, p.F2Y) = Foot(9.5f, w + (run ? 0.7f : MathF.PI));
                (p.B1X, p.B1Y) = Foot(-11, w + (run ? MathF.PI : MathF.PI * 1.5f)); (p.B2X, p.B2Y) = Foot(-9, w + (run ? MathF.PI + 0.7f : MathF.PI * 0.5f));
                p.HipY += MathF.Sin(w * (run ? 1 : 2)) * (run ? 2 : 0.5f); p.ChestY -= MathF.Sin(w * (run ? 1 : 2)) * (run ? 1.6f : 0.4f); p.HeadY += MathF.Sin(w * 2) * 0.6f;
                if (run) { p.HeadY -= 2; p.HeadX += 1.5f; p.Ears = 0.25f; p.Tail1 = 160; p.Tail2 = 150; p.Tail3 = 140; p.Pupil = 1.3f; }
                rate = 28; speed = 3;
                break;
                (float, float) Foot(float x, float a) => (x + MathF.Cos(a) * len, MathF.Max(0, -MathF.Sin(a)) * lift);
            }
            case Act.Stalk:
                p = Pose.Crouch;
                if (t > 0.35f) { float w = MathF.Sin(t * 26); p.HipX += w * 1.4f; p.HipY += MathF.Abs(w) * 0.8f; }
                speed = 6; swish = 18; rate = 16; break;
            case Act.Pounce: p = Pose.Leap; rate = 24; break;
            case Act.Fall: p = Pose.Leap with { F1X = 9, F1Y = 2, F2X = 12, F2Y = 3, B1X = -12, B1Y = 1, B2X = -9, B2Y = 2, Tail1 = 120, Tail2 = 95, Tail3 = 80 }; rate = 16; break;
            case Act.Land: p = Pose.Crouch; rate = 30; break;
            case Act.Sneeze:
            {
                // Şaşı bakar, geriye çekilir, hapşırır.
                float wind = Math.Clamp((t - 0.3f) / 0.4f, 0, 1), burst = t > 0.75f ? MathF.Exp(-(t - 0.75f) * 7) : 0;
                p.Eye = t < 0.3f ? 0.8f : t > 1.1f ? 1 : 0; p.Ears = 0.5f * wind;
                if (t < 0.75f) { p.Tilt = -13 * wind; p.HeadX -= 2 * wind; p.HeadY += wind; p.Mouth = 0.5f * wind; }
                else { p.Tilt = 20 * burst; p.HeadX += 4 * burst; p.HeadY -= 5 * burst; p.Mouth = 1.1f * burst; }
                rate = 26; break;
            }
            case Act.Startle: p = Pose.Startle; if (Y > 0) { p.F1Y = p.F2Y = p.B1Y = p.B2Y = 1.5f; } rate = 30; speed = 14; swish = 5; break;
            case Act.Eat: p = Pose.Eat; p.HeadY += MathF.Sin(t * 13) * 1.1f; p.Mouth = 0.35f + 0.35f * MathF.Sin(t * 13); speed = 2; swish = 14; rate = 14; break;
            case Act.Held:
                p = Pose.Held; p.F1Y += MathF.Sin(time * 4) * 0.8f; p.B2Y += MathF.Sin(time * 3.3f) * 1.1f; rate = 15; speed = 2.5f; swish = 14; break;
        }
        // Dönerken ayaklarını oynatır, yerinde kaymaz.
        float mid = MathF.Abs(Sin);
        if (mid > 0.1f && Y <= 0 && Act is not (Act.Grump or Act.Sleep or Act.Flop or Act.Held)) { p.F2Y += mid * 2.4f; p.B1Y += mid * 1.4f; p.HeadY += mid * 0.8f; }
        // 1 numaralı patiler kedinin sol yanı. Sola bakarken öndeki pati öbürü olur.
        if (dir < 0) (p.F1X, p.F1Y, p.F2X, p.F2Y, p.B1X, p.B1Y, p.B2X, p.B2Y) = (p.F2X, p.F2Y, p.F1X, p.F1Y, p.B2X, p.B2Y, p.B1X, p.B1Y);
        p.HipR += breath * 0.14f; p.ChestR += breath * 0.1f; p.HeadY += breath * 0.2f;
        wagSpeed += (speed - wagSpeed) * (1 - MathF.Exp(-dt * 4)); wag += (swish - wag) * (1 - MathF.Exp(-dt * 5));
        phase += wagSpeed * dt;
        p.Tail2 += MathF.Sin(phase) * wag * 0.6f; p.Tail3 += MathF.Sin(phase - 0.9f) * wag * 1.5f;
        Pose = Pose.Mix(Pose, p, 1 - MathF.Exp(-dt * rate));
    }
    float phase, lastX, lastY;
}
