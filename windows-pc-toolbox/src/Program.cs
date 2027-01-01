using System;
using System.Windows.Forms;
using System.Runtime.Versioning;
using System.Reflection;

[assembly: TargetFramework(".NETFramework,Version=v4.8")]
[assembly: AssemblyProduct("Windows 电脑工具箱")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace PcTools
{
    internal static class Program
    {
        internal static int StartMode()
        {
#if HARDWARE
            return 0;
#elif DEFENDER
            return 1;
#elif TEMP
            return 2;
#elif MEMORY
            return 3;
#elif SPEED
            return 4;
#elif ADDRESS
            return 5;
#else
            return -1;
#endif
        }
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ToolboxForm(StartMode()));
        }
    }
}
