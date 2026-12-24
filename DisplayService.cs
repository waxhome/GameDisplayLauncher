using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GameDisplayLauncher;

internal sealed record DisplayInfo(string DeviceName, string FriendlyName, Rectangle Bounds,
    bool Primary, int Width, int Height, float RefreshRate)
{
    public override string ToString() =>
        $"{(Primary ? "★ " : "")}{FriendlyName} — {Width}×{Height} @ {RefreshRate:0.##} Гц" +
        (Primary ? " (основной)" : "");
}

internal static class DisplayService
{
    public static List<DisplayInfo> GetDisplays()
    {
        var result = new List<DisplayInfo>();
        foreach (var s in Screen.AllScreens)
        {
            var b = s.Bounds;
            var name = s.DeviceName;
            float hz = 0;
            try
            {
                var dm = new DEVMODE();
                dm.dmDeviceName = new string('\0', 32);
                dm.dmFormName = new string('\0', 32);
                dm.dmSize = (short)Marshal.SizeOf<DEVMODE>();
                if (EnumDisplaySettings(name, ENUM_CURRENT_SETTINGS, ref dm))
                    hz = dm.dmDisplayFrequency;
            }
            catch { }
            result.Add(new DisplayInfo(name, name, b, s.Primary, b.Width, b.Height, hz));
        }
        return result;
    }

    public static bool TrySetPrimary(DisplayInfo display, out string error)
    {
        error = "";
        var dm = new DEVMODE();
        dm.dmDeviceName = new string('\0', 32);
        dm.dmFormName = new string('\0', 32);
        dm.dmSize = (short)Marshal.SizeOf<DEVMODE>();
        if (!EnumDisplaySettings(display.DeviceName, ENUM_CURRENT_SETTINGS, ref dm))
        {
            error = $"Не удалось прочитать режим дисплея {display.DeviceName}.";
            return false;
        }

        int rc = ChangeDisplaySettingsEx(display.DeviceName, ref dm, IntPtr.Zero,
            CDS_SET_PRIMARY, IntPtr.Zero);
        if (rc != DISP_CHANGE_SUCCESSFUL)
        {
            error = $"Windows не смогла назначить дисплей основным (код {rc}).";
            return false;
        }
        return true;
    }

    public static void RestorePrimary(DisplayInfo original)
    {
        var dm = new DEVMODE();
        dm.dmDeviceName = new string('\0', 32);
        dm.dmFormName = new string('\0', 32);
        dm.dmSize = (short)Marshal.SizeOf<DEVMODE>();
        if (EnumDisplaySettings(original.DeviceName, ENUM_CURRENT_SETTINGS, ref dm))
            ChangeDisplaySettingsEx(original.DeviceName, ref dm, IntPtr.Zero,
                CDS_SET_PRIMARY, IntPtr.Zero);
    }

    private const int ENUM_CURRENT_SETTINGS = -1;
    private const int CDS_SET_PRIMARY = 0x10;
    private const int DISP_CHANGE_SUCCESSFUL = 0;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int ChangeDisplaySettingsEx(string deviceName, ref DEVMODE devMode,
        IntPtr hwnd, int flags, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
        public short dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
        public int dmFields, dmPositionX, dmPositionY, dmDisplayOrientation, dmDisplayFixedOutput;
        public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
        public short dmLogPixels;
        public int dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags, dmDisplayFrequency;
        public int dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
    }
}
