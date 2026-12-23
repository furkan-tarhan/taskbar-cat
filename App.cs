using System.Diagnostics;

namespace Kedi;

/// <summary>Pencereleri, bildirim simgesini ve zamanı yönetir.</summary>
sealed class App : ApplicationContext
{
    readonly Settings settings = Settings.Load();
    readonly System.Windows.Forms.Timer timer = new() { Interval = 15 };
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly NotifyIcon tray = new() { Text = "Kedi" };
    readonly ContextMenuStrip menu = new();
    readonly LayerWindow catWindow = new(), yarnWindow = new(), foodWindow = new(ghost: true), dotWindow = new(ghost: true);
    float laserLeft;
    bool wasDown;
    readonly Cat cat;
    readonly Yarn yarn;
    readonly float unit;
    RectangleF room;
    double last, nextCheck, nextSave;
    bool hidden, pressed, yarnDirty = true;
    float pressAge, idle;
    Point pressAt, lastMouse;
    PointF grip, speed;
    IntPtr iconHandle;

    public App()
    {
        using (var probe = new Form()) unit = probe.DeviceDpi / 96f;
        room = Room();
        cat = new Cat(unit, room.Left, room.Right, room.Bottom, room.Left + Share(settings.CatAt, 0.7f) * room.Width);
        yarn = new Yarn { R = 6.5f * unit, X = room.Left + Share(settings.YarnAt, 0.62f) * room.Width };
        cat.Toy = settings.Yarn ? yarn : null;

        BuildMenu();
        catWindow.Pressed += () => { if (Native.LeftDown) { pressed = true; pressAge = 0; pressAt = Control.MousePosition; } };
        yarnWindow.Pressed += () =>
        {
            if (!Native.LeftDown) return;
            var m = Control.MousePosition;
            yarn.Held = true; speed = default;
            grip = new(yarn.X - m.X, room.Bottom - yarn.Y - m.Y);
        };
        catWindow.MenuAsked += OpenMenu; yarnWindow.MenuAsked += OpenMenu;
        catWindow.Show(); yarnWindow.Show();
        yarnWindow.Visible = settings.Yarn;
        tray.ContextMenuStrip = menu;
        tray.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) cat.ComeTo(Control.MousePosition.X); };
        MakeIcon();
        tray.Visible = true;
        Microsoft.Win32.SystemEvents.SessionEnding += OnSessionEnding;
        timer.Tick += (_, _) => Frame();
        last = clock.Elapsed.TotalSeconds;
        nextSave = last + 20;
        lastMouse = Control.MousePosition;
        Frame();
        timer.Start();
    }

    static float Share(float v, float otherwise) => v is >= 0 and <= 1 ? v : otherwise;

    static RectangleF Room()
    {
        var s = Screen.PrimaryScreen!;
        return RectangleF.FromLTRB(s.Bounds.Left, s.Bounds.Top, s.Bounds.Right, s.WorkingArea.Bottom);
    }

    void OnSessionEnding(object? s, Microsoft.Win32.SessionEndingEventArgs e) => Store();

    void Store()
    {
        settings.CatAt = (cat.X - room.Left) / room.Width;
        settings.YarnAt = (yarn.X - room.Left) / room.Width;
        settings.Save();
    }

    void Frame()
    {
        double now = clock.Elapsed.TotalSeconds;
        float dt = (float)Math.Clamp(now - last, 0.001, 0.05);
        last = now;
        var m = Control.MousePosition;
        bool down = Native.LeftDown;

        if (now > nextCheck)
        {
            nextCheck = now + 1;
            if (Room() is var r && r != room)
            {
                float k = r.Width / room.Width;
                cat.X = r.Left + (cat.X - room.Left) * k; yarn.X = r.Left + (yarn.X - room.Left) * k;
                room = r; cat.Left = r.Left; cat.Right = r.Right; cat.Floor = r.Bottom; yarnDirty = true;
            }
            bool full = Native.FullscreenAppOn(Screen.PrimaryScreen!.Bounds);
            if (full != hidden)
            {
                hidden = full;
                catWindow.Visible = !full; yarnWindow.Visible = !full && settings.Yarn;
                if (full) { foodWindow.Hide(); dotWindow.Hide(); cat.Laser = false; }
                if (!full) foreach (var w in new[] { catWindow, yarnWindow }) { w.TopMost = false; w.TopMost = true; }
            }
            // Uzun süre yokken dönünce gerinip karşılar.
            float i = Native.IdleSeconds;
            if (idle > 300 && i < 5) cat.WelcomeBack();
            idle = i;
        }
        if (hidden) { timer.Interval = 500; return; }

        Hands(dt, m, down);
        if (cat.Toy != null)
        {
            bool moving = yarn.Moving || yarn.Vx != 0 || yarn.Vy != 0;
            yarn.Update(dt, unit, room.Left, room.Right);
            if (moving || yarnDirty) { yarnDirty = false; yarnWindow.Present(Painter.YarnBounds(yarn, room.Bottom, unit), g => Painter.Yarn(g, yarn, room.Bottom, unit)); }
        }
        Treats(dt, m, down);
        cat.Update(dt, m.X, m.Y);
        catWindow.Present(Painter.CatBounds(cat), g => Painter.Cat(g, cat));

        bool lively = yarn.Moving || cat.Meal != null || cat.Laser || pressed || cat.Act is not (Act.Sit or Act.Sleep or Act.Grump or Act.Groom);
        timer.Interval = lively ? 15 : cat.Act == Act.Sleep ? 60 : 31;
        if (now > nextSave) { nextSave = now + 60; Store(); }
        lastMouse = m;
    }

    /// <summary>Mama ve lazer.</summary>
    void Treats(float dt, Point m, bool down)
    {
        if (cat.Meal is { } f)
        {
            f.Update(dt, unit);
            if (!foodWindow.Visible) foodWindow.Show();
            foodWindow.Present(Painter.FoodBounds(f, room.Bottom, unit), g => Painter.Food(g, f, room.Bottom, unit));
        }
        else if (foodWindow.Visible) foodWindow.Hide();

        if (cat.Laser)
        {
            // Bir tık ya da yarım dakika lazeri kapatır.
            laserLeft -= dt;
            if (laserLeft <= 0 || down && !wasDown) cat.Laser = false;
            else
            {
                if (!dotWindow.Visible) dotWindow.Show();
                dotWindow.Present(Painter.DotBounds(m, unit), g => Painter.Dot(g, m, unit));
            }
        }
        if (!cat.Laser && dotWindow.Visible) dotWindow.Hide();
        wasDown = down;
    }

    void Hands(float dt, Point m, bool down)
    {
        var v = new PointF((m.X - lastMouse.X) / dt, (m.Y - lastMouse.Y) / dt);
        float k = 1 - MathF.Exp(-dt * 18);
        speed = new(speed.X + (v.X - speed.X) * k, speed.Y + (v.Y - speed.Y) * k);

        if (yarn.Held)
        {
            yarn.X = Math.Clamp(m.X + grip.X, room.Left + yarn.R, room.Right - yarn.R);
            yarn.Y = MathF.Max(0, room.Bottom - (m.Y + grip.Y));
            yarn.Vx = 0;
            if (!down)
            {
                yarn.Held = false;
                yarn.Vx = Math.Clamp(speed.X, -1500 * unit, 1500 * unit); yarn.Vy = Math.Clamp(-speed.Y, -900 * unit, 900 * unit);
            }
        }
        if (pressed)
        {
            // Kısa dokunuş dürtmek, sürüklemek ya da basılı tutmak kucağa almaktır.
            pressAge += dt;
            float far = MathF.Abs(m.X - pressAt.X) + MathF.Abs(m.Y - pressAt.Y);
            if (!down)
            {
                pressed = false;
                if (cat.Act == Act.Held) cat.Drop(speed.X); else cat.Poke(pressAt.X, pressAt.Y);
            }
            else if (cat.Act != Act.Held && (far > 7 * unit || pressAge > 0.3f)) cat.Grab(m.X);
        }
        else if (catWindow.Hovering && !down && !cat.Laser)
            cat.Stroke(MathF.Abs(m.X - lastMouse.X) + MathF.Abs(m.Y - lastMouse.Y));
    }

    void OpenMenu()
    {
        Native.SetForegroundWindow(catWindow.Handle); // menü dışına tıklanınca kapanabilsin
        menu.Show(Control.MousePosition);
    }

    void BuildMenu()
    {
        ToolStripMenuItem Item(string text, Action act) => new(text, null, (_, _) => act());
        var toy = Item("Yumak", () =>
        {
            settings.Yarn = !settings.Yarn;
            cat.Toy = settings.Yarn ? yarn : null;
            yarnWindow.Visible = settings.Yarn; yarnDirty = true;
            Store();
        });
        var food = Item("Mama ver", () => cat.Meal ??= new Food { X = Math.Clamp(Control.MousePosition.X, room.Left + 30 * unit, room.Right - 30 * unit), Y = 130 * unit });
        var laser = Item("Lazer tut", () => { cat.Laser = true; laserLeft = 30; wasDown = true; });
        var startup = Item("Windows ile başlasın", () => Settings.RunAtStartup = !Settings.RunAtStartup);
        menu.Items.AddRange([Item("Pisi pisi (yanıma gel)", () => cat.ComeTo(Control.MousePosition.X)), food, laser, toy, new ToolStripSeparator(), startup, Item("Çıkış", ExitThread)]);
        menu.Opening += (_, _) => { toy.Checked = settings.Yarn; food.Enabled = cat.Meal == null; startup.Checked = Settings.RunAtStartup; };
    }

    void MakeIcon()
    {
        using var bmp = new Bitmap(32, 32);
        var c = new Cat(1.35f, -100, 100, 0, 0);
        using (var g = Graphics.FromImage(bmp)) { g.TranslateTransform(9.5f, 53); Painter.Cat(g, c); }
        tray.Icon = Icon.FromHandle(iconHandle = bmp.GetHicon());
    }

    protected override void ExitThreadCore()
    {
        timer.Stop();
        Microsoft.Win32.SystemEvents.SessionEnding -= OnSessionEnding;
        Store();
        tray.Visible = false;
        tray.Dispose();
        if (iconHandle != 0) Native.DestroyIcon(iconHandle);
        catWindow.Dispose(); yarnWindow.Dispose(); foodWindow.Dispose(); dotWindow.Dispose();
        base.ExitThreadCore();
    }
}
