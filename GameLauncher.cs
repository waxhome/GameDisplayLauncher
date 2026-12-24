using System.Diagnostics;

namespace GameDisplayLauncher;

internal static class GameLauncher
{
    public static string Launch(string targetPath, string mode, string? displayName, int waitSeconds)
    {
        if (string.IsNullOrWhiteSpace(targetPath))
            throw new ArgumentException("Не передан путь к ярлыку или EXE.");

        var displays = DisplayService.GetDisplays();
        if (displays.Count < 2)
            throw new InvalidOperationException("Обнаружен только один дисплей. Подключите телевизор и включите режим «Расширить эти экраны».");

        var targetDisplay = displayName is null
            ? displays.FirstOrDefault(d => !d.Primary) ?? displays[0]
            : displays.FirstOrDefault(d => d.DeviceName.Equals(displayName, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException("Выбранный дисплей больше не обнаружен.");

        var originalPrimary = displays.FirstOrDefault(d => d.Primary) ?? displays[0];
        bool compatibility = mode.Equals("compatibility", StringComparison.OrdinalIgnoreCase);
        bool changedPrimary = false;

        if (compatibility && !targetDisplay.Primary)
        {
            if (!DisplayService.TrySetPrimary(targetDisplay, out var error))
                throw new InvalidOperationException(error);
            changedPrimary = true;
            Thread.Sleep(1200);
        }

        try
        {
            var launch = ShortcutResolver.Resolve(targetPath);
            var psi = new ProcessStartInfo
            {
                FileName = launch.FileName,
                Arguments = launch.Arguments,
                WorkingDirectory = launch.WorkingDirectory,
                UseShellExecute = true
            };

            var process = Process.Start(psi) ??
                throw new InvalidOperationException("Windows не смогла запустить игру.");

            IntPtr hwnd = WindowMover.WaitForMainWindow(process, waitSeconds);
            if (hwnd == IntPtr.Zero)
                return "Игра запущена, но её главное окно не удалось обнаружить за отведённое время. Возможно, игра использует отдельный лаунчер или окно создаётся позже.";

            // Wait briefly for the game to finish initial window creation before positioning it.
            Thread.Sleep(900);
            WindowMover.MoveBorderless(hwnd, targetDisplay.Bounds);

            return $"Игра запущена в режиме {(compatibility ? "Compatibility" : "Native")}.\n" +
                   $"Целевой дисплей: {targetDisplay.FriendlyName}\n" +
                   $"Область окна: {targetDisplay.Width}×{targetDisplay.Height}\n\n" +
                   "Примечание: перенос окна не гарантирует, что игра обновит список разрешений или перейдёт в настоящий эксклюзивный полноэкранный режим.";
        }
        finally
        {
            if (changedPrimary)
            {
                Thread.Sleep(700);
                DisplayService.RestorePrimary(originalPrimary);
            }
        }
    }
}
