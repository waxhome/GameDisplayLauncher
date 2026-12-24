using System.Diagnostics;
using System.Windows.Forms;

namespace GameDisplayLauncher;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Length > 0 && args[0].Equals("--launch", StringComparison.OrdinalIgnoreCase))
        {
            string target = args.Length > 1 ? args[1] : "";
            string mode = GetArg(args, "--mode") ?? "native";
            string? display = GetArg(args, "--display");
            int wait = int.TryParse(GetArg(args, "--wait"), out var w) ? Math.Clamp(w, 5, 180) : 45;

            try
            {
                var result = GameLauncher.Launch(target, mode, display, wait);
                MessageBox.Show(result, "Game Display Launcher", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Game Display Launcher — ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return;
        }

        Application.Run(new LauncherForm());
    }

    private static string? GetArg(string[] args, string key)
    {
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i].Equals(key, StringComparison.OrdinalIgnoreCase))
                return args[i + 1];
        return null;
    }
}
