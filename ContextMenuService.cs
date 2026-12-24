using Microsoft.Win32;

namespace GameDisplayLauncher;

internal static class ContextMenuService
{
    private static readonly (string path, string label, string mode)[] Entries =
    {
        (@"lnkfile\shell\GameDisplayNative", "Запустить на ТВ (Native)", "native"),
        (@"lnkfile\shell\GameDisplayCompatibility", "Запустить на ТВ (Compatibility)", "compatibility"),
        (@"exefile\shell\GameDisplayNative", "Запустить на ТВ (Native)", "native"),
        (@"exefile\shell\GameDisplayCompatibility", "Запустить на ТВ (Compatibility)", "compatibility")
    };

    public static void Install()
    {
        string exe = Environment.ProcessPath
            ?? throw new InvalidOperationException("Не удалось определить путь к EXE.");
        foreach (var entry in Entries)
        {
            using var key = Registry.CurrentUser.CreateSubKey(
                @"Software\Classes\" + entry.path + @"\command");
            key.SetValue("", $"\"{exe}\" --launch \"%1\" --mode {entry.mode}");
            using var parent = Registry.CurrentUser.CreateSubKey(
                @"Software\Classes\" + entry.path);
            parent.SetValue("", entry.label);
            parent.SetValue("Icon", exe);
        }
    }

    public static void Uninstall()
    {
        foreach (var entry in Entries)
            Registry.CurrentUser.DeleteSubKeyTree(
                @"Software\Classes\" + entry.path, throwOnMissingSubKey: false);
    }
}
