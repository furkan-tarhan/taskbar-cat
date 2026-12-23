namespace Kedi;

static class Program
{
    [STAThread]
    static void Main()
    {
        using var one = new Mutex(true, "HamurOyuncagi.Kedi", out bool first);
        if (!first) return;
        ApplicationConfiguration.Initialize();
        Application.Run(new App());
    }
}
