using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;

namespace PcTools
{
    internal sealed class Entry
    {
        internal readonly string[] Cells;
        internal object Data;
        internal Entry(params string[] cells) { Cells = cells; }
    }

    internal static class Units
    {
        internal static string Bytes(long n)
        {
            if (n < 0) return "不可用";
            string[] suffix = { "B", "KiB", "MiB", "GiB", "TiB", "PiB" };
            int k = 0;
            double size = n;
            while (size >= 1024 && k < suffix.Length - 1) { size /= 1024; k++; }
            return size.ToString("0.##", CultureInfo.InvariantCulture) + " " + suffix[k];
        }
    }

    internal sealed class RamUsage
    {
        internal long Total, Available;
        internal int Percent;
        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryStatus
        {
            public uint Size, Load;
            public ulong Total, Available, PageTotal, PageAvailable, VirtualTotal, VirtualAvailable, Extended;
        }
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);

        internal static RamUsage Read()
        {
            var m = new MemoryStatus();
            m.Size = (uint)Marshal.SizeOf(typeof(MemoryStatus));
            if (!GlobalMemoryStatusEx(ref m)) throw new InvalidOperationException("系统未返回内存信息。");
            return new RamUsage { Total = (long)m.Total, Available = (long)m.Available, Percent = (int)m.Load };
        }
    }

    internal static class Computer
    {
        private static string ReadWmi(string scope, string type, string key, Func<object, string> format)
        {
            try
            {
                using (var query = new ManagementObjectSearcher(scope, "SELECT " + key + " FROM " + type))
                {
                    query.Options.Timeout = TimeSpan.FromSeconds(6);
                    using (var results = query.Get())
                    {
                        var values = new List<string>();
                        foreach (ManagementObject item in results)
                        using (item)
                        {
                            object value = item[key];
                            if (value != null) values.Add(format(value).Trim());
                        }
                        string text = String.Join(" / ", values.Where(s => s.Length > 0).Distinct());
                        if (text.Length > 0) return text;
                    }
                }
            }
            catch (ManagementException) { }
            catch (UnauthorizedAccessException) { }
            catch (COMException) { }
            catch (ArgumentException) { }
            catch (System.Security.SecurityException) { }
            return "未能读取";
        }
        private static string Info(string type, string key)
        {
            return ReadWmi(@"root\cimv2", "Win32_" + type, key, o => o.ToString());
        }
        internal static List<Entry> Hardware(RamUsage mem)
        {
            string arch = Environment.Is64BitOperatingSystem ? "64 位" : "32 位";
            string cpu = Info("Processor", "Name");
            if (cpu == "未能读取") cpu = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? cpu;
            var rows = new List<Entry> {
                new Entry("操作系统", Info("OperatingSystem","Caption") + "  ·  " + arch),
                new Entry("电脑型号", Info("ComputerSystem","Model")),
                new Entry("处理器", cpu),
                new Entry("逻辑处理器", Environment.ProcessorCount.ToString()),
                new Entry("显卡", Info("VideoController","Name")),
                new Entry("物理内存", Units.Bytes(mem.Total) + "  ·  当前可用 " + Units.Bytes(mem.Available)),
                new Entry("主板", Info("BaseBoard","Product")),
                new Entry("硬盘型号", Info("DiskDrive","Model"))
            };
            foreach (DriveInfo disk in DriveInfo.GetDrives())
            {
                try
                {
                    if (disk.DriveType == DriveType.Fixed && disk.IsReady)
                        rows.Add(new Entry("本地磁盘 " + disk.Name,
                            Units.Bytes(disk.TotalSize) + "  ·  剩余 " + Units.Bytes(disk.AvailableFreeSpace)));
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return rows;
        }
        internal static List<Entry> Protection()
        {
            const string scope = @"root\Microsoft\Windows\Defender";
            const string type = "MSFT_MpComputerStatus";
            Func<object,string> enabled = x => Convert.ToBoolean(x) ? "已开启" : "未开启";
            Func<object,string> date = x => ManagementDateTimeConverter.ToDateTime(x.ToString()).ToString("yyyy-MM-dd HH:mm");
            return new List<Entry> {
                new Entry("防病毒服务", ReadWmi(scope,type,"AntivirusEnabled",enabled)),
                new Entry("实时防护", ReadWmi(scope,type,"RealTimeProtectionEnabled",enabled)),
                new Entry("病毒库版本", ReadWmi(scope,type,"AntivirusSignatureVersion",x=>x.ToString())),
                new Entry("病毒库更新", ReadWmi(scope,type,"AntivirusSignatureLastUpdated",date)),
                new Entry("上次快速扫描", ReadWmi(scope,type,"QuickScanEndTime",date)),
                new Entry("上次完整扫描", ReadWmi(scope,type,"FullScanEndTime",date))
            };
        }

        // No user-controlled text is interpolated into the PowerShell command.
        internal static void QuickScan()
        {
            string ps = Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe");
            var start = new ProcessStartInfo(ps, "-NoLogo -NoProfile -NonInteractive -Command \"Start-MpScan -ScanType QuickScan -ErrorAction Stop\"")
            { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Environment.SystemDirectory };
            using (var process = Process.Start(start))
            {
                process.WaitForExit();
                if (process.ExitCode != 0)
                    throw new InvalidOperationException("Defender 未完成扫描。请在 Windows 安全中心检查权限、服务和其他杀毒软件的状态。");
            }
        }
    }

    internal sealed class AppWindow
    {
        internal string Name;
        internal int Id;
        internal long Started, Memory;
        internal IntPtr Handle;

        internal static bool Eligible(string name, int id, int self, IntPtr handle)
        {
            string[] excluded = { "explorer", "shellexperiencehost", "startmenuexperiencehost",
                "applicationframehost", "systemsettings", "taskmgr", "searchhost", "lockapp", "dwm" };
            return id != self && handle != IntPtr.Zero && !excluded.Contains(name, StringComparer.OrdinalIgnoreCase);
        }

        internal static List<Entry> List()
        {
            int self, session;
            using (var p = Process.GetCurrentProcess()) { self = p.Id; session = p.SessionId; }
            var apps = new List<AppWindow>();
            foreach (var p in Process.GetProcesses())
            using (p)
            {
                try
                {
                    if (p.SessionId != session || !Eligible(p.ProcessName, p.Id, self, p.MainWindowHandle)) continue;
                    apps.Add(new AppWindow { Name = p.ProcessName, Id = p.Id, Started = p.StartTime.ToFileTimeUtc(),
                        Handle = p.MainWindowHandle, Memory = p.WorkingSet64 });
                }
                catch (InvalidOperationException) { }
                catch (System.ComponentModel.Win32Exception) { }
                catch (NotSupportedException) { }
            }
            return apps.OrderByDescending(p => p.Memory).Select(p =>
                new Entry(p.Name, p.Id.ToString(), Units.Bytes(p.Memory)) { Data = p }).ToList();
        }

        internal bool RequestClose()
        {
            using (Process p = Process.GetProcessById(Id))
            using (Process self = Process.GetCurrentProcess())
            {
                if (p.StartTime.ToFileTimeUtc() != Started || p.SessionId != self.SessionId ||
                    p.MainWindowHandle != Handle || !Eligible(p.ProcessName, Id, self.Id, Handle))
                    throw new InvalidOperationException("进程或窗口已变化，请刷新后再操作。");
                return p.CloseMainWindow();
            }
        }
    }
}
