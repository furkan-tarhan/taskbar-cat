using System.Drawing;
using Kedi;

// Kediyi penceresiz, hızlandırılmış zamanda çalıştırır: dotnet run --project test
int fail = 0;
float mx = 0, my = 0;
Cat cat = null!;
Yarn yarn = null!;
const float Floor = 1032;

void Check(string name, bool ok, string info = "")
{
    Console.WriteLine($"{(ok ? "OK  " : "FAIL")} {name}  {info}");
    if (!ok) fail++;
}
void New(int seed = 1)
{
    cat = new Cat(1, 0, 1920, Floor, 900, seed);
    yarn = new Yarn { R = 6.5f, X = 400 };
    (mx, my) = (1100, 600);
}
void Run(float seconds, Func<bool>? stop = null)
{
    for (float k = 0; k < seconds && !(stop?.Invoke() ?? false); k += 1 / 60f)
    {
        if (cat.Toy != null) yarn.Update(1 / 60f, 1, 0, 1920);
        cat.Meal?.Update(1 / 60f, 1);
        cat.Update(1 / 60f, mx, my);
    }
}
bool Until(Act act, float seconds = 10) { Run(seconds, () => cat.Act == act); return cat.Act == act; }
void PokeAt(float x, float y) => cat.Poke(cat.X + x, Floor - cat.Y - y);

// ---- Dokunma ----
New(); Run(1);
cat.Poke(1000); Run(.35f);
Check("tık: miyavlar", cat.Act == Act.Meow && cat.Says != null);
cat.Poke(1000); Run(.05f); cat.Poke(1000); Run(.17f);
Check("üst üste tık: pati atar", cat.Act == Act.Swipe);
for (int i = 0; i < 4; i++) { cat.Poke(1000); Run(.1f); }
Run(.8f);
Check("çok dürtünce küser", cat.Act == Act.Grump);
Check("sonra barışır", Until(Act.Sit, 12));

New();
for (int i = 0; i < 30 && cat.Act != Act.Purr; i++) { cat.Stroke(9); Run(.03f); }
Check("okşayınca mırlar", cat.Act == Act.Purr);
for (int i = 0; i < 200 && cat.Act != Act.Flop; i++) { cat.Stroke(9); Run(.03f); }
Check("uzun okşayınca göbeğini açar", cat.Act == Act.Flop);
cat.Poke(mx);
Check("göbeğe basınca pati atar", cat.Act == Act.Swipe);

New(); Run(1);
PokeAt(cat.Pose.HeadX * cat.Cos + cat.LookX * 3.6f, cat.Pose.HeadY - 2);
Check("burun: hapşırır", cat.Act == Act.Sneeze);

New(); Run(1);
var tip = cat.Tail()[4];
PokeAt(tip.X, tip.Y); Run(.15f);
Check("kuyruk: sıçrar", cat.Act == Act.Startle && cat.Y > 5);
float before = cat.X;
Check("kuyruk: kaçar", Until(Act.Run, 2)); Run(3);
Check("kuyruk: uzaklaşıp durur", MathF.Abs(cat.X - before) > 50 && cat.Act != Act.Run);

New(); cat.Grab(900); (mx, my) = (900, 800); Run(.6f);
Check("tutunca havaya kalkar", cat.Y > 100);
cat.Drop(0);
Check("dört ayak üstüne düşer", Until(Act.Land, 3) && cat.Y == 0);

// ---- Dönüş ----
New(); Run(2);
float fastest = 0; mx = 500; cat.Poke(500);
for (int i = 0; i < 60; i++) { float o = cat.Yaw; Run(1 / 60f); fastest = MathF.Max(fastest, MathF.Abs(cat.Yaw - o)); }
Check("sola akıcı döner", MathF.Abs(cat.Yaw - 180) < 1 && fastest < 25);
New();
for (int i = 0; i < 6; i++) { cat.Poke(1000); Run(.05f); }
bool back = true;
for (int i = 0; i < 30; i++) { Run(1 / 60f); back &= cat.Sin < .05f; }
Check("küsünce arkadan dolanır", back && cat.Sin < -.5f);

// ---- Oyun ----
New(); for (int i = 0; i < 12; i++) { (mx, my) = (1000 + i % 2 * 60, 980); Run(.1f); }
Check("imleç oynatılınca pusuya yatar", cat.Act == Act.Stalk);
Check("imlece atlar", Until(Act.Pounce) && Until(Act.Land) && MathF.Abs(cat.X - mx) < 40);
New(); for (float x = 300; x < 1700; x += 40) { (mx, my) = (x, 1000); Run(1 / 60f); }
Check("imlecin düz geçişi kandırmaz", cat.Act != Act.Stalk);

New(); cat.Toy = yarn; (yarn.X, yarn.Vx, yarn.Vy) = (1200, 400, 300); Run(.4f);
Check("yumağı kovalar", cat.Act == Act.Run);
Check("yumağa vurur", Until(Act.Bat)); Run(25);
Check("yumaktan sıkılır", cat.Act is not (Act.Run or Act.Bat));

foreach (float x in new[] { 1300f, 500f, 900f, 35f, 1885f })
{
    New(); cat.Meal = new Food { X = x, Y = 130 };
    bool ate = Until(Act.Eat, 20); Run(1.2f);
    bool faces = (cat.Meal!.X - cat.X) * cat.Cos > 0; Run(3);
    Check($"mama x={x}: yüzü mamaya dönük yer ve bitirir", ate && faces && cat.Meal == null);
}

New(); cat.Laser = true; (mx, my) = (1400, 1000);
int hops = 0; bool was = false;
for (int i = 0; i < 900; i++) { mx = 1000 + 400 * MathF.Sin(i * .02f); my = 940; Run(1 / 60f); bool now = cat.Act == Act.Pounce; if (now && !was) hops++; was = now; }
Check("lazerin peşini bırakmaz", hops >= 3, $"{hops} atlayış");
cat.Laser = false; Run(5);
Check("lazer kapanınca durur", cat.Y == 0 && cat.Act is not (Act.Run or Act.Pounce));

// ---- Kendi hali ve dayanıklılık ----
New(); bool sane = true; var seen = new HashSet<Act>();
for (int i = 0; i < 60 * 3600; i++) { Run(1 / 60f); seen.Add(cat.Act); sane &= float.IsFinite(cat.Pose.HeadY + cat.X) && cat.X is >= 0 and <= 1920 && cat.Y == 0; }
Check("bir saat kendi halinde yaşar", sane && seen.IsSupersetOf([Act.Sit, Act.Groom, Act.Walk, Act.Yawn, Act.Sleep, Act.Stretch]));

var rnd = new Random(2); sane = true; New(); cat.Toy = yarn;
for (int i = 0; i < 20000; i++)
{
    (mx, my) = (rnd.Next(1920), rnd.Next(1040));
    switch (rnd.Next(12))
    {
        case 0: cat.Poke(mx, my); break;
        case 1: cat.Grab(mx); break;
        case 2: cat.Drop(rnd.Next(-3000, 3000)); break;
        case 3: cat.Stroke(rnd.Next(200)); break;
        case 4: cat.WelcomeBack(); break;
        case 5: cat.ComeTo(mx); break;
        case 6: yarn.Vx = rnd.Next(-900, 900); break;
        case 7: cat.Meal ??= new Food { X = mx, Y = 100 }; break;
        case 8: cat.Laser = !cat.Laser; break;
        case 9: var q = cat.Tail()[3]; PokeAt(q.X, q.Y); break;
    }
    Run(.1f);
    sane &= float.IsFinite(cat.Pose.HeadY + cat.X + cat.Y + cat.Yaw) && cat.X is >= 0 and <= 1920;
}
cat.Laser = false; if (cat.Act == Act.Held) cat.Drop(0);
(mx, my) = (900, 100); Run(90);
Check("20.000 rastgele hareketten sonra ayakta", sane && cat.Y == 0 && cat.Meal == null && cat.Act != Act.Run);

// Çizim hiçbir duruşta hata vermemeli.
using (var bmp = new Bitmap(300, 300))
using (var g = Graphics.FromImage(bmp))
    foreach (int seed in Enumerable.Range(1, 5)) { New(seed); for (int i = 0; i < 200; i++) { if (i % 9 == 0) cat.Poke(rnd.Next(1920)); Run(.05f); Painter.Cat(g, cat); } }

Console.WriteLine(fail == 0 ? "Hepsi geçti." : $"{fail} test kaldı.");
return fail == 0 ? 0 : 1;
