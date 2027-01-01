using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PcTools
{
    internal static class Tests
    {
        private static int count;
        private static void Check(bool condition, string label)
        {
            if (!condition) throw new Exception("FAIL: " + label);
            count++;
            Console.WriteLine("PASS: " + label);
        }
        private static void Reject<T>(Action attempt, string label) where T:Exception
        {
            try { attempt(); }
            catch(T) { Check(true,label);return; }
            Check(false,label);
        }
        private static void CleanRules()
        {
            string root=Path.GetFullPath(Path.Combine("bin","test-"+Guid.NewGuid().ToString("N")));
            Directory.CreateDirectory(root);
            string child=Directory.CreateDirectory(Path.Combine(root,"subdir")).FullName;
            DateTime now=DateTime.UtcNow;
            var paths=new [] { "old.TMP","fresh.tmp","other.txt","subdir\\nested.tmp","locked.tmp","report.tmp.bak" }
                .Select(name => Path.Combine(root,name)).ToArray();
            try
            {
                foreach (string file in paths)
                {
                    File.WriteAllText(file,"sample");
                    if(file!=paths[1])File.SetLastWriteTimeUtc(file,now.AddDays(-9));
                }
                File.SetAttributes(paths[4],FileAttributes.ReadOnly);
                var found=TempItem.Find(root,now);
                Check(found.Count==1 && found[0].FullName==paths[0],"only old top-level tmp files are offered");
                Check(found[0].Unchanged(root),"unchanged candidate");
                Check(!found[0].Unchanged(child),"different parent rejected");
                Check(!TempItem.IsCandidate(root,new FileInfo(paths[3]),now),"subdirectory rejected");
                File.AppendAllText(paths[0],"changed");
                Check(!found[0].Unchanged(root),"re-check before action");
                File.SetLastWriteTimeUtc(paths[0],now.AddDays(-7).AddSeconds(1));
                Check(!TempItem.IsCandidate(root,new FileInfo(paths[0]),now),"files younger than seven days rejected");
            }
            finally
            {
                // Remove only the files created by this test, never a recursive directory tree.
                foreach(string path in paths)if(File.Exists(path)){
                    File.SetAttributes(path,FileAttributes.Normal);File.Delete(path);
                }
                Directory.Delete(child);Directory.Delete(root);
            }
        }

        private sealed class FakeHttp : HttpMessageHandler
        {
            internal HttpStatusCode Code=HttpStatusCode.OK;
            internal byte[] Data;
            internal Uri Last;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage msg, CancellationToken token)
            {
                Last=msg.RequestUri;
                token.ThrowIfCancellationRequested();
                return Task.FromResult(new HttpResponseMessage(Code){Content=new ByteArrayContent(Data)});
            }
        }
        private static void Network()
        {
            Check(NetworkTools.ValidateAddress(" 203.0.113.9\n").ToString()=="203.0.113.9","IPv4 response");
            Check(NetworkTools.ValidateAddress("2001:db8::5").ToString()=="2001:db8::5","IPv6 response");
            Reject<FormatException>(()=>NetworkTools.ValidateAddress("<html>login required</html>"),"reject non-address page");
            Reject<FormatException>(()=>NetworkTools.ValidateAddress("123456"),"reject abbreviated IPv4");
            Check(SpeedSample.From(10000000,2).Mbps==40,"bytes to Mbps");
            Reject<ArgumentOutOfRangeException>(()=>SpeedSample.From(1,0),"invalid timing rejected");
            var fake=new FakeHttp();
            using(var client=new HttpClient(fake))
            {
                var token=CancellationToken.None;
                fake.Data=Encoding.ASCII.GetBytes("192.0.2.42");
                Check(NetworkTools.PublicIp(client,token).GetAwaiter().GetResult().ToString()=="192.0.2.42" &&
                    fake.Last.Host=="api64.ipify.org","mock public IP request");
                Reject<FormatException>(()=>NetworkTools.Download(client,token).GetAwaiter().GetResult(),"incomplete download");
                fake.Code=HttpStatusCode.BadGateway;
                Reject<HttpRequestException>(()=>NetworkTools.Download(client,token).GetAwaiter().GetResult(),"HTTP error");
                fake.Code=HttpStatusCode.OK;
                fake.Data=new byte[NetworkTools.TestSize];
                Check(NetworkTools.Download(client,token).GetAwaiter().GetResult().Mbps>0 &&
                    fake.Last.Host=="speed.cloudflare.com","mock 10 MB download");
                Reject<OperationCanceledException>(()=>NetworkTools.Download(client,new CancellationToken(true)).GetAwaiter().GetResult(),"canceled download");
            }
        }
        private static void Views()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var memory=new RamUsage { Total=17179869184L,Available=8589934592L,Percent=50 };
            var configs=new List<Entry> {
                new Entry("操作系统","Windows 11 专业版  ·  64 位"),
                new Entry("电脑型号","示例设备  /  演示数据"),
                new Entry("处理器","Intel Core i5-12400"),
                new Entry("逻辑处理器","12"),
                new Entry("显卡","Intel UHD Graphics 730"),
                new Entry("物理内存","16 GiB  ·  当前可用 8 GiB"),
                new Entry("主板","B660"),
                new Entry("硬盘型号","NVMe SSD"),
                new Entry("本地磁盘 C:\\","476.94 GiB  ·  剩余 125.80 GiB")
            };
            using (var window=new ToolboxForm(-1,false,12))
            {
                window.ShowInTaskbar=false;
                window.StartPosition=FormStartPosition.Manual;
                window.Location=new Point(-25000,-25000);
                window.FormBorderStyle=FormBorderStyle.None;
                window.Opacity=0;
                window.Show();
                for (int i=0;i<6;i++)
                {
                    window.SelectPage(i);
                    var rows=i==0?configs:new List<Entry>();
                    if(i==1) rows.AddRange(new [] {
                        new Entry("防病毒服务","已开启"),new Entry("实时防护","已开启"),new Entry("病毒库版本","演示数据"),
                        new Entry("病毒库更新","2026-12-01 09:30"),new Entry("上次快速扫描","2026-12-01 10:15"),
                        new Entry("上次完整扫描","未能读取") });
                    if(i==3) rows.AddRange(new [] { new Entry("示例浏览器","1200","410 MiB"),new Entry("示例编辑器","1340","250 MiB") });
                    if(i==4) rows.Add(SpeedSample.From(10000000,1.25).Row());
                    if(i==5) rows.Add(new Entry("示例无线网络","IPv4","192.0.2.42"));
                    window.RenderRows(rows,memory);
                    Application.DoEvents();
                    using (var bmp=new Bitmap(window.Width,window.Height))
                    {
                        window.DrawToBitmap(bmp,window.ClientRectangle);
                        Check(bmp.GetPixel(25,35).ToArgb()!=bmp.GetPixel(220,35).ToArgb(),"rendered sidebar "+i);
                        bmp.Save("bin/view-"+i+".png",ImageFormat.Png);
                    }
                    Check(window.Controls.OfType<ListView>().Single().Items.Count==rows.Count,"window "+i);
                    Check(window.Controls.OfType<ToolButton>().Single(b=>b.Primary).Enabled==(i!=2),"primary button "+i);
                }
            }
            for (int i=0;i<6;i++)
            using (var form=new ToolboxForm(i))
                Check(form.Text.StartsWith(ToolboxForm.Names[i]),"standalone "+i);
        }
        private static void Executables()
        {
            string[] names={"Toolbox","Hardware","Defender","Temp","Memory","Speed","Address"};
            for(int i=0; i<names.Length; i++)
            {
                string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    i==0?"":"standalone","Pc"+names[i]+".exe");
                var assembly=Assembly.LoadFile(file);
                var mode=assembly.GetType("PcTools.Program").GetMethod("StartMode",BindingFlags.Static|BindingFlags.NonPublic);
                Check(assembly.EntryPoint!=null && (int)mode.Invoke(null,null)==i-1,"startup mode "+names[i]);
            }
        }
        [STAThread]
        public static int Main(string[] args)
        {
            try
            {
                Check(Units.Bytes(1536)=="1.5 KiB" && Units.Bytes(0)=="0 B","byte formatting");
                Check(!AppWindow.Eligible("EXPLORER",1,2,new IntPtr(1)),"shell excluded");
                Check(!AppWindow.Eligible("test",2,2,new IntPtr(1)),"own process excluded");
                Check(!AppWindow.Eligible("test",1,2,IntPtr.Zero),"background process excluded");
                Check(AppWindow.Eligible("editor",1,2,new IntPtr(3)),"non-system window");
                CleanRules();Network();
                var mem=RamUsage.Read();
                Check(mem.Total>0 && mem.Available<=mem.Total && mem.Percent<=100,"local memory counters");
                Views();Executables();
                if(args.Contains("--read-only"))
                {
                    var hw=Computer.Hardware(mem);
                    var security=Computer.Protection();
                    Check(hw.Count>=8,"hardware inventory");
                    Check(security.Count==6,"Defender status query");
                    Console.WriteLine("Fields unavailable (hardware, Defender): {0}, {1}",
                        hw.Count(r=>r.Cells[1].Contains("未能读取")),security.Count(r=>r.Cells[1].Contains("未能读取")));
                    Check(NetworkTools.Local()!=null,"local network list");
                    Check(AppWindow.List()!=null,"application window list");
                }
                Console.WriteLine("{0} checks passed",count);
                return 0;
            }
            catch(Exception error){ Console.Error.WriteLine(error);return 1; }
        }
    }
}
