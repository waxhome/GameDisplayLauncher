using System.Diagnostics;
using System.Runtime.InteropServices;

namespace GameDisplayLauncher;

internal sealed record LaunchTarget(string FileName, string Arguments, string WorkingDirectory);

internal static class ShortcutResolver
{
    public static LaunchTarget Resolve(string path)
    {
        path = Environment.ExpandEnvironmentVariables(path.Trim().Trim('"'));
        if (!File.Exists(path))
            throw new FileNotFoundException("Файл или ярлык не найден.", path);

        if (Path.GetExtension(path).Equals(".lnk", StringComparison.OrdinalIgnoreCase))
        {
            Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType is null) throw new InvalidOperationException("Не удалось прочитать ярлык Windows.");
            dynamic shell = Activator.CreateInstance(shellType)!;
            dynamic shortcut = shell.CreateShortcut(path);
            string target = (string)shortcut.TargetPath;
            string args = (string)shortcut.Arguments;
            string cwd = (string)shortcut.WorkingDirectory;
            Marshal.FinalReleaseComObject(shortcut);
            Marshal.FinalReleaseComObject(shell);
            if (string.IsNullOrWhiteSpace(target))
                throw new InvalidOperationException("В ярлыке не указан исполняемый файл.");
            return new LaunchTarget(target, args ?? "", string.IsNullOrWhiteSpace(cwd) ? Path.GetDirectoryName(target)! : cwd);
        }

        return new LaunchTarget(path, "", Path.GetDirectoryName(path)!);
    }
}
