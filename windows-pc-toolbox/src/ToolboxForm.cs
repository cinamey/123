using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PcTools
{
    internal sealed class ToolboxForm : Form
    {
        internal static readonly string[] Names = { "电脑配置", "病毒检查", "临时文件", "内存管理", "下载测速", "IP 查询" };
        private static readonly string[] Notes = {
            "查看型号和容量，可导出不含序列号的配置清单。",
            "使用 Microsoft Defender。扫描结果和处置记录请到 Windows 安全中心查看。",
            "仅检查本地临时目录中超过 7 天未修改的 .tmp 文件，不进入子目录。",
            "查看有窗口的应用。关闭前请先保存工作，程序不会强制结束进程。",
            "向 Cloudflare 下载 10 MB 测试数据，耗时包含建立连接，每次测试会消耗流量。",
            "本机地址从网卡读取。仅点击查询公网 IP 时访问 ipify，请勿公开完整地址。"
        };
        private readonly ToolButton[] tabs = new ToolButton[6];
        private readonly ToolButton primary, secondary, refresh;
        private readonly Label title, note, summary, detail, status;
        private readonly ResultList list;
        private readonly List<Entry> samples = new List<Entry>();
        private readonly bool solo;
        private readonly int logicalCpus;
        private int page;
        private bool busy;
        private CancellationTokenSource request;
        private readonly int x;
        private const int W = 690;

        internal ToolboxForm(int mode, bool loadOnShow = true, int? previewCpus = null)
        {
            solo = mode >= 0;
            logicalCpus=previewCpus ?? Environment.ProcessorCount;
            x = solo ? 28 : 230;
            AutoScaleMode = AutoScaleMode.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(x+W+28,628);
            BackColor = Style.Base;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = Style.Font(14,false);
            DoubleBuffered = true;
            if (!solo)
            {
                var rail = new Panel { BackColor=Color.White, Bounds=new Rectangle(0,0,202,Height) };
                Controls.Add(rail);
                rail.Paint += (s,e) => Style.Glyph(e.Graphics,-1,25,35,Style.Teal);
                Caption(rail,"电脑工具箱",55,24,145,43,22,Style.Ink,true);
                Caption(rail,"系统与维护",27,96,150,25,13,Style.Gray,false);
                Caption(rail,"网络诊断",27,380,150,25,13,Style.Gray,false);
                for(int i=0; i<6; i++)
                {
                    int id=i;
                    var b=Button(rail,Names[i],14,i<4?132+i*55:416+(i-4)*55,174,48);
                    b.Module=i;
                    b.Click += async (s,e) => { if (!busy && id != page) { SelectPage(id); await Reload(); } };
                    tabs[i]=b;
                }
                Caption(rail,"WINDOWS    /    1.0",27,570,168,26,12,Style.Gray,true);
            }
            title=Caption(this,"",x,22,500,44,28,Style.Ink,true);
            note=Caption(this,"",x,69,W,27,15,Style.Gray,false);
            refresh=Button(this,"刷新",x+W-94,26,94,38);
            var hero = new Panel { Bounds=new Rectangle(x,110,W,87), BackColor=Style.Mint };
            Controls.Add(hero);
            summary=Caption(hero,"",17,9,W-34,35,21,Style.Teal,true);
            detail=Caption(hero,"",18,47,W-36,29,14,Style.Gray,false);
            list=new ResultList { Bounds=new Rectangle(x,213,W,279), BackColor=Color.White, ForeColor=Style.Ink,
                Font=Style.Font(15,false), View=View.Details, BorderStyle=BorderStyle.None, FullRowSelect=true,
                MultiSelect=false, HeaderStyle=ColumnHeaderStyle.Nonclickable, HideSelection=false, ShowItemToolTips=true,
                SmallImageList=new ImageList { ImageSize=new Size(1,28) }, AccessibleName="检查结果" };
            Controls.Add(list);
            status=Caption(this,"",x,497,W,40,14,Style.Gray,false);
            primary=Button(this,"",x+W-168,553,168,46);
            primary.Primary=true;
            secondary=Button(this,"",x,553,172,46);
            list.ItemChecked += (s,e) => {
                if(page==2 && !busy && IsHandleCreated) BeginInvoke((Action)SelectionInfo);
            };
            list.MouseDoubleClick += (s,e) => { if (!busy && page==5 && list.GetItemAt(e.X,e.Y)!=null) CopySelected(); };
            refresh.Click += async (s,e) => {
                if (request!=null) request.Cancel();
                else if(!busy) await Reload();
            };
            primary.Click += async (s,e) => await RunAction(true);
            secondary.Click += async (s,e) => await RunAction(false);
            if(loadOnShow)Shown += async (s,e) => await Reload();
            FormClosed += (s,e) => { if(request!=null)request.Cancel(); };
            SelectPage(solo ? mode : 0);
        }
        private static Label Caption(Control parent, string text, int x, int y, int width, int height, int size, Color color, bool bold)
        {
            var label=new Label { Text=text, Bounds=new Rectangle(x,y,width,height), Font=Style.Font(size,bold),
                ForeColor=color, TextAlign=ContentAlignment.MiddleLeft, AutoEllipsis=true, UseMnemonic=false };
            parent.Controls.Add(label);return label;
        }
        private static ToolButton Button(Control parent, string text, int x, int y, int w, int h)
        {
            var b=new ToolButton { Bounds=new Rectangle(x,y,w,h), Text=text };
            parent.Controls.Add(b);return b;
        }

        private void LayoutPage(string main, string other, string[] headings, params int[] widths)
        {
            primary.Text=main;secondary.Text=other;
            for(int n=0;n<headings.Length;n++)list.Columns.Add(headings[n],widths[n]);
        }
        internal void SelectPage(int number)
        {
            page=number;
            Text=Names[page]+"  ·  电脑工具箱";
            title.Text=Names[page];
            note.Text=Notes[page];
            if (!solo) for(int n=0;n<6;n++){tabs[n].Selected=n==page;tabs[n].Invalidate();}
            list.Clear();
            list.CheckBoxes=page==2;
            switch(page)
            {
                case 0:LayoutPage("导出配置清单","复制全部","项目|配置详情".Split('|'),150,516);break;
                case 1:LayoutPage("开始快速扫描","打开安全中心","检查项|当前状态".Split('|'),220,446);break;
                case 2:LayoutPage("移至回收站","打开临时目录","文件名|大小|上次修改".Split('|'),341,136,189);break;
                case 3:LayoutPage("请求关闭所选应用","任务管理器","应用进程|进程 ID|主进程工作集".Split('|'),320,140,206);break;
                case 4:LayoutPage("开始下载测速","清空记录","测试时间|平均下载速度|每秒下载量|用时".Split('|'),146,199,177,144);break;
                case 5:LayoutPage("查询公网 IP","复制选中地址","网卡|类型|地址".Split('|'),182,94,390);break;
            }
            summary.Text="正在读取…";detail.Text=status.Text="";
            primary.Enabled=page!=2;
            secondary.Enabled=true;
            refresh.Text="刷新";
            refresh.Visible=page!=4;
        }
        internal void RenderRows(List<Entry> data, RamUsage memory)
        {
            list.BeginUpdate();
            try
            {
                list.Items.Clear();
                foreach(var row in data)
                {
                    var item=new ListViewItem(row.Cells) { Tag=row, ToolTipText=String.Join("    ",row.Cells) };
                    if(list.Items.Count%2==1)item.BackColor=Color.FromArgb(249,251,252);
                    list.Items.Add(item);
                }
            }
            finally { list.EndUpdate(); }
            string timestamp=DateTime.Now.ToString("HH:mm:ss");
            status.Text="上次更新  "+timestamp;
            switch(page)
            {
                case 0:
                    summary.Text=memory==null?"配置清单":Units.Bytes(memory.Total)+" 内存    ·    "+logicalCpus+" 个逻辑处理器";
                    detail.Text="共 "+data.Count+" 项信息。长内容可悬停查看，导出的文件保存在你选择的位置。";
                    if(data.Any(row=>row.Cells[1].Contains("未能读取")))status.Text="部分信息受系统权限或 WMI 服务限制。";
                    break;
                case 1:
                    summary.Text="Microsoft Defender";
                    detail.Text="读取状态不触发扫描。快速扫描由系统安全服务执行，可能需要几分钟。";
                    status.Text="“未能读取”可能是无访问权限、没有扫描记录或服务不可用。";
                    break;
                case 2:
                    long total=data.Sum(e=>((TempItem)e.Data).Size);
                    summary.Text=data.Count+" 个候选文件    ·    "+Units.Bytes(total);
                    detail.Text="候选文件默认都不选中。回收站仍占用磁盘空间。";
                    SelectionInfo();break;
                case 3:
                    summary.Text="已使用 "+memory.Percent+"%    ·    可用 "+Units.Bytes(memory.Available);
                    detail.Text="物理内存共 "+Units.Bytes(memory.Total)+"。列表按主进程工作集排序，不合并子进程。";
                    status.Text=data.Count==0?"没有可列出的应用窗口。":"选中一个应用即可请求关闭。正在工作的应用可能弹出保存提示。";
                    break;
                case 4:
                    summary.Text=data.Count==0?"准备测速":data[0].Cells[1]+"    ·    "+data[0].Cells[2];
                    detail.Text="本次运行保留最近 20 条记录。结果反映当前到测试节点的下载表现。";
                    status.Text=data.Count==0?"建议先暂停其他下载。同一位置多测几次，结果更有参考价值。":"最近一次测速  "+data[0].Cells[0];
                    break;
                case 5:
                    summary.Text=data.Count>0 && data[0].Cells[0]=="公网出口"?data[0].Cells[2]:"本机网络地址";
                    detail.Text="局域网共享通常用对应网卡的 IPv4 地址。网关通常是路由器的地址。";
                    status.Text=data.Count==0?"未找到已连接的网卡。":"双击一行复制地址。不同网络或代理下的出口 IP 可能不同。";
                    break;
            }
        }
        private void SelectionInfo()
        {
            if (page!=2 || IsDisposed) return;
            var selected=SelectedTemp();
            status.Text=list.Items.Count==0?"没有符合条件的文件。":"已选 "+selected.Count+" 项    ·    "+Units.Bytes(selected.Sum(f=>f.Size));
            primary.Enabled=!busy && selected.Count>0;
        }
        private List<TempItem> SelectedTemp()
        {
            return list.CheckedItems.Cast<ListViewItem>().Select(i=>(TempItem)((Entry)i.Tag).Data).ToList();
        }
        private void Busy(bool value, bool cancelable)
        {
            busy=value;
            primary.Enabled=secondary.Enabled=list.Enabled=!value;
            refresh.Visible=page!=4 || cancelable;
            refresh.Enabled=!value || cancelable;
            refresh.Text=cancelable?"取消":"刷新";
            if(!solo) foreach(var b in tabs)b.Enabled=!value;
            if(!value && page==2) SelectionInfo();
            if(!value && page==0 && list.Items.Count==0)primary.Enabled=secondary.Enabled=false;
        }
        private async Task Reload()
        {
            if(busy)return;
            Busy(true,false);
            try
            {
                status.Text="正在读取本机数据…";
                int selected=page;
                RamUsage mem=null;
                var data=await Task.Run(delegate {
                    switch(selected)
                    {
                        case 0: mem=RamUsage.Read();return Computer.Hardware(mem);
                        case 1: return Computer.Protection();
                        case 2: return TempItem.Find(TempItem.Folder,DateTime.UtcNow).Select(f =>
                            new Entry(Path.GetFileName(f.FullName),Units.Bytes(f.Size),f.Modified.ToLocalTime().ToString("yyyy-MM-dd HH:mm")) { Data=f }).ToList();
                        case 3: mem=RamUsage.Read();return AppWindow.List();
                        case 4: return samples;
                        default: return NetworkTools.Local();
                    }
                });
                if(!IsDisposed)RenderRows(data,mem);
            }
            catch(Exception ex)
            {
                if(!IsDisposed){list.Items.Clear(); summary.Text="读取受限";detail.Text="可稍后刷新重试。";ShowError(ex);}
            }
            finally { if(!IsDisposed)Busy(false,false); }
        }
        private bool Confirm(string msg)
        {
            return MessageBox.Show(this,msg,Names[page],MessageBoxButtons.OKCancel,MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)==DialogResult.OK;
        }
        private void ShowError(Exception ex)
        {
            string message=ex is HttpRequestException?"无法连接到测试服务，请检查网络后重试。":ex.Message;
            status.Text=message;
            MessageBox.Show(this,message,Names[page],MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
        private Entry Selected()
        {
            if(list.SelectedItems.Count==0)throw new InvalidOperationException("请先选中列表中的一行。");
            return (Entry)list.SelectedItems[0].Tag;
        }
        private void CopySelected()
        {
            try{Clipboard.SetText(Selected().Cells[2]);status.Text="地址已复制。";}catch(Exception ex){ShowError(ex);}
        }
        private void ExportHardware(bool save)
        {
            string text=String.Join(Environment.NewLine,list.Items.Cast<ListViewItem>().Select(i=>String.Join("    ",((Entry)i.Tag).Cells)));
            if(!save){Clipboard.SetText(text);status.Text="配置清单已复制。";return;}
            using(var dialog=new SaveFileDialog { Filter="文本文件 (*.txt)|*.txt", FileName="电脑配置.txt", AddExtension=true, OverwritePrompt=true })
            {
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                File.WriteAllText(dialog.FileName,text,new UTF8Encoding(true));
                status.Text="已保存至 "+dialog.FileName;
            }
        }
        private async Task RecycleSelected()
        {
            var items=SelectedTemp();
            if(items.Count==0 || !Confirm("将选中的 "+items.Count+" 个临时文件移到回收站？\n\n若 Windows 提示永久删除，请点取消。"))return;
            int done=0, skipped=0;
            Busy(true,false);
            try
            {
                foreach(var file in items)
                {
                    try{file.Recycle();done++;}
                    catch(OperationCanceledException){break;}
                    catch(IOException){skipped++;}
                    catch(UnauthorizedAccessException){skipped++;}
                }
            }
            finally {Busy(false,false);}
            await Reload();
            if(!IsDisposed)status.Text="已处理 "+done+" 项，跳过 "+skipped+" 项，未操作 "+(items.Count-done-skipped)+" 项。";
        }
        private async Task Online(bool speed)
        {
            request = new CancellationTokenSource();
            Busy(true,true);
            status.Text=speed?"正在下载测试数据…":"正在查询公网出口…";
            try
            {
                using(var client=NetworkTools.MakeClient(speed?NetworkTools.TestSize:128))
                {
                    if(speed)
                    {
                        var sample=await NetworkTools.Download(client,request.Token);
                        if(IsDisposed)return;
                        samples.Insert(0,sample.Row());
                        if(samples.Count>20)samples.RemoveAt(20);
                        RenderRows(samples,null);
                    }
                    else
                    {
                        var address=await NetworkTools.PublicIp(client,request.Token);
                        if(IsDisposed)return;
                        var rows=list.Items.Cast<ListViewItem>().Select(i=>(Entry)i.Tag).Where(r=>r.Cells[0]!="公网出口").ToList();
                        rows.Insert(0,new Entry("公网出口",address.GetAddressBytes().Length==4?"IPv4":"IPv6",address.ToString()));
                        RenderRows(rows,null);
                    }
                }
            }
            catch(OperationCanceledException){if(!IsDisposed)status.Text=request.IsCancellationRequested?"本次请求已取消。":"请求超时，请检查网络。";}
            finally {request.Dispose();request=null;if(!IsDisposed)Busy(false,false);}
        }
        private async Task RunAction(bool main)
        {
            if(busy)return;
            try
            {
                switch(page)
                {
                    case 0: ExportHardware(main);break;
                    case 1:
                        if(!main){Process.Start("windowsdefender:");break;}
                        if(!Confirm("启动 Microsoft Defender 快速扫描？\n系统可能按现有策略处置检测到的威胁。"))return;
                        Busy(true,false);
                        status.Text="正在等待 Defender 扫描。关闭工具窗口不会停止系统扫描。";
                        try{await Task.Run((Action)Computer.QuickScan);}
                        finally{if(!IsDisposed)Busy(false,false);}
                        if(IsDisposed)return;
                        await Reload();
                        if(!IsDisposed)status.Text="扫描命令已返回，请在 Windows 安全中心核对扫描结果。";
                        break;
                    case 2:
                        if(!main)Process.Start(new ProcessStartInfo(TempItem.Folder){UseShellExecute=true});
                        else await RecycleSelected();
                        break;
                    case 3:
                        if(!main){Process.Start(Path.Combine(Environment.SystemDirectory,"Taskmgr.exe"));break;}
                        var app=(AppWindow)Selected().Data;
                        if(!Confirm("已保存工作吗？\n将向 "+app.Name+"  (PID "+app.Id+") 发送正常关闭请求。"))return;
                        bool sent=app.RequestClose();
                        await Reload();
                        if(!IsDisposed)status.Text=sent?"已发出关闭请求。请处理应用的保存提示，稍后刷新。":"应用暂时无法正常关闭。";
                        break;
                    case 4:
                        if(main)await Online(true);
                        else{samples.Clear();RenderRows(samples,null);}
                        break;
                    case 5:
                        if(main)await Online(false);else CopySelected();break;
                }
            }
            catch(Exception ex){if(!IsDisposed)ShowError(ex);}
        }
    }
}
