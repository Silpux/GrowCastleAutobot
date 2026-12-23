using gca.Classes.SettingsScripts;
using Microsoft.Win32;
using System;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;

namespace gca.Classes
{
    public class WinAPI
    {

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        public static void ForceBringWindowToFront(Window window)
        {
            nint hWnd = 0;

            window.Dispatcher.Invoke(() =>
            {
                hWnd = new System.Windows.Interop.WindowInteropHelper(window).Handle;
                if (hWnd == 0)
                {
                    return;
                }

                window.Topmost = true;
                window.Topmost = false;
                window.Activate();
            });

            if (window.WindowState == WindowState.Minimized)
            {
                ShowWindow(hWnd, SW_RESTORE);
            }
            else
            {
                ShowWindow(hWnd, SW_SHOW);
            }
            SetForegroundWindow(hWnd);
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        public const int SW_MINIMIZE = 6;
        public const int SW_MAXIMIZE = 3;
        public const int SW_RESTORE = 9;
        public const int SW_SHOW = 5;

        public const int SW_SHOWMINIMIZED = 2;
        public const int SW_SHOWMAXIMIZED = 3;
        public const int SW_SHOWNORMAL = 1;

        public const int KEYEVENTF_KEYDOWN = 0x0000;
        public const int KEYEVENTF_KEYUP = 0x0002;

        public const uint WM_KEYDOWN = 0x0100;
        public const uint WM_KEYUP = 0x0101;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        public const int MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const int MOUSEEVENTF_LEFTUP = 0x0004;

        public const int MOUSEEVENTF_RIGHTDOWN = 0x08;
        public const int MOUSEEVENTF_RIGHTUP = 0x10;

        public const int WM_MOUSEMOVE = 0x0200;

        public const uint WM_LBUTTONDOWN = 0x0201;
        public const uint WM_LBUTTONUP = 0x0202;

        public const int WM_RBUTTONDOWN = 0x0204;
        public const int WM_RBUTTONUP = 0x0205;

        public const uint WM_MOUSEWHEEL = 0x020A;

        public const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
        public const uint MOUSEEVENTF_MIDDLEUP = 0x0040;

        public const uint MOUSEEVENTF_WHEEL = 0x0800;
        public const uint MOUSEEVENTF_ABSOLUTE = 0x8000;

        [DllImport("user32.dll")]
        public static extern bool SetCursorPos(int X, int Y);

        [StructLayout(LayoutKind.Sequential)]
        public struct Point
        {
            public int X;
            public int Y;
        }

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out Point lpPoint);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        public static void MinimizeWindow(IntPtr hWnd)
        {
            ShowWindow(hWnd, SW_MINIMIZE);
        }

        public static void MaximizeWindow(IntPtr hWnd)
        {
            ShowWindow(hWnd, SW_MAXIMIZE);
        }

        public static void RestoreWindow(IntPtr hWnd)
        {
            ShowWindow(hWnd, SW_RESTORE);
        }

        [DllImport("user32.dll")]
        static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

        public static string GetWindowState(IntPtr hWnd)
        {
            WINDOWPLACEMENT placement = new WINDOWPLACEMENT();
            placement.length = Marshal.SizeOf(typeof(WINDOWPLACEMENT));

            if (GetWindowPlacement(hWnd, ref placement))
            {
                switch (placement.showCmd)
                {
                    case SW_SHOWMINIMIZED:
                        return "Minimized";
                    case SW_SHOWMAXIMIZED:
                        return "Maximized";
                    case SW_SHOWNORMAL:
                    default:
                        return "Normal";
                }
            }

            return "Unknown";
        }

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool PrintWindow(IntPtr hWnd, IntPtr hdcBlt, int nFlags);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public int Width => Right - Left;
            public int Height => Bottom - Top;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct WINDOWPLACEMENT
        {
            public int length;
            public int flags;
            public int showCmd;
            public Point ptMinPosition;
            public Point ptMaxPosition;
            public RECT rcNormalPosition;
        }

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool SetFocus(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(
            IntPtr hWnd,
            IntPtr hWndInsertAfter,
            int X,
            int Y,
            int cx,
            int cy,
            uint uFlags);

        public static readonly IntPtr HWND_TOP = 0;
        public static readonly IntPtr HWND_BOTTOM = 1;

        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_HIDEWINDOW = 0x0080;
        public const uint SWP_SHOWWINDOW = 0x0040;

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public const int MOD_ALT = 0x1;
        public const int MOD_CONTROL = 0x2;
        public const int MOD_SHIFT = 0x4;
        public const int MOD_WIN = 0x8;

        public const int WM_HOTKEY = 0x0312;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool EnumChildWindows(IntPtr hWndParent, EnumWindowsProc lpEnumFunc, IntPtr lParam);

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        public static void SetPos(IntPtr hwnd, int posx, int posy, int width, int height)
        {
            Utils.SetDefaultWindowState(hwnd, posx, posy, width, height);
            WinAPI.RestoreWindow(hwnd);
            WinAPI.SetWindowPos(hwnd, hwnd, posx, posy, width + 1, height + 1, WinAPI.SWP_NOZORDER);
            Utils.SetDefaultWindowState(hwnd, posx, posy, width, height);
        }

        public static IntPtr FindChildWindowByClass(IntPtr parent, string className)
        {
            IntPtr result = IntPtr.Zero;

            EnumChildWindows(parent, (hwnd, _) =>
            {
                StringBuilder name = new(256);

                GetClassName(hwnd, name, name.Capacity);

                if (name.ToString() == className)
                {
                    result = hwnd;
                    return false;
                }

                return true;
            }, IntPtr.Zero);

            return result;
        }

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool IsWindow(IntPtr hWnd);

        public static bool WindowExists(IntPtr hwnd)
        {
            return hwnd != IntPtr.Zero && IsWindow(hwnd);
        }

        public static string GetInfo()
        {

            const int indent = 16;

            string windows = WinAPI.GetWindowsVersion().Replace("\n", "\n" + new string(' ', indent)) + " " + GetID()[..8].ToLower();
            string cpu = WinAPI.GetCpu().Replace("\n", "\n" + new string(' ', indent));
            string gpu = WinAPI.GetGpu().Replace("\n", "\n" + new string(' ', indent));
            string ram = WinAPI.GetRam();
            string architecture = WinAPI.GetArchitecture();
            string resolution = WinAPI.GetScreenResolution().Replace("\n", "\n" + new string(' ', indent));
            string virtualization = WinAPI.GetVirtualizationEnabled();
            string hypervisor = WinAPI.GetHypervisorPresent();

            return $"""
                {"Windows:",-indent}{windows}
                {"CPU:",-indent}{cpu}
                {"GPU:",-indent}{gpu}
                {"RAM:",-indent}{ram}
                {"Architecture:",-indent}{architecture}
                {"Resolution:",-indent}{resolution}
                {"Virtualization:",-indent}{virtualization}
                {"Hypervisor:",-indent}{hypervisor}
                """;
        }

        public static string GetWindowsVersion()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Caption, Version, BuildNumber, OSArchitecture FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject os in searcher.Get())
                    {
                        return $"{os["Caption"]?.ToString()?.Trim()}\nVersion {os["Version"]?.ToString()?.Trim()}\nBuild {os["BuildNumber"]?.ToString()?.Trim()} ({os["OSArchitecture"]?.ToString()?.Trim()})";
                    }
                }
            }
            catch { }

            return "Unknown";
        }

        public static string GetCpu()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Name, NumberOfCores, NumberOfLogicalProcessors FROM Win32_Processor"))
                {
                    foreach (ManagementObject cpu in searcher.Get())
                    {
                        return $"{cpu["Name"]?.ToString()?.Trim()}\nCores: {cpu["NumberOfCores"]?.ToString()?.Trim()}\nLogical processors: {cpu["NumberOfLogicalProcessors"]?.ToString()?.Trim()}";
                    }
                }
            }
            catch
            {

            }

            return "Unknown";
        }

        public static string GetRam()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject system in searcher.Get())
                    {
                        ulong bytes = Convert.ToUInt64(system["TotalPhysicalMemory"]);
                        double gb = bytes / 1024.0 / 1024.0 / 1024.0;
                        return $"{gb:F1} GB";
                    }
                }
            }
            catch
            {

            }

            return "Unknown";
        }

        public static string GetGpu()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Name, DriverVersion FROM Win32_VideoController"))
                {
                    var result = "";

                    foreach (ManagementObject gpu in searcher.Get())
                    {
                        if (result.Length > 0)
                        {
                            result += Environment.NewLine;
                        }

                        result += $"{gpu["Name"]}\nDriver: {gpu["DriverVersion"]}".Trim();
                    }

                    return string.IsNullOrWhiteSpace(result) ? "Unknown" : result;
                }
            }
            catch
            {

            }

            return "Unknown";
        }

        public static string GetArchitecture()
        {
            return Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit";
        }

        public static string GetScreenResolution()
        {
            try
            {
                var screens = Screen.AllScreens;

                var result = "";

                foreach (var screen in screens)
                {
                    if (result.Length > 0)
                    {
                        result += Environment.NewLine;
                    }

                    result += $"{screen.DeviceName}: " + $"{screen.Bounds.Width}x{screen.Bounds.Height}" + (screen.Primary ? " (Primary)" : "");
                }

                return result.Trim();
            }
            catch
            {
                return "Unknown";
            }
        }

        public static List<DisplayInfo> GetDisplays()
        {
            return Screen.AllScreens.Select((display, index) => new DisplayInfo
                {
                    Index = index,
                    Name = display.DeviceName,
                    X = display.Bounds.X,
                    Y = display.Bounds.Y,
                    Width = display.Bounds.Width,
                    Height = display.Bounds.Height,
                    Primary = display.Primary
                }).ToList();
        }

        public static string GetVirtualizationEnabled()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT VirtualizationFirmwareEnabled FROM Win32_Processor"))
                {
                    foreach (ManagementObject cpu in searcher.Get())
                    {
                        var value = cpu["VirtualizationFirmwareEnabled"];

                        if (value != null)
                        {
                            return Convert.ToBoolean(value) ? "Enabled" : "Disabled";
                        }
                    }
                }
            }
            catch
            {

            }

            return "Unknown";
        }

        public static string GetHypervisorPresent()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT HypervisorPresent FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject system in searcher.Get())
                    {
                        var value = system["HypervisorPresent"];

                        if (value != null)
                        {
                            return Convert.ToBoolean(value) ? "Enabled" : "Disabled";
                        }
                    }
                }
            }
            catch
            {

            }

            return "Unknown";
        }

        public static string GetComputerName()
        {
            return Environment.MachineName;
        }

        public static string GetUserName()
        {
            return Environment.UserName;
        }

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        public static DateTime GetLastInputTime()
        {
            LASTINPUTINFO lastInput = new LASTINPUTINFO
            {
                cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>()
            };

            if (!GetLastInputInfo(ref lastInput))
            {
                return DateTime.Now;
            }

            uint currentTick = unchecked((uint)Environment.TickCount);
            uint elapsedMilliseconds = currentTick - lastInput.dwTime;

            DateTime result = DateTime.Now - TimeSpan.FromMilliseconds(elapsedMilliseconds);
            return result;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        public static string GetID()
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
            string? machineGuid = key?.GetValue("MachineGuid")?.ToString();

            if (machineGuid != null)
            {
                var input = $"gca:{machineGuid}";
                var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(input));
                return Convert.ToHexString(hash)[..16];
            }

            return "sentinel";
        }
    }
}
