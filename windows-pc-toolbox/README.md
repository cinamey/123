# Windows 电脑工具箱

一个中文桌面工具箱，解决六个日常问题。想看电脑配置、找出占内存的程序或查询局域网地址，直接双击即可。每个功能也能单独运行。

使用 C# 和 Windows Forms 编写，面向 Windows 10 / 11 和 .NET Framework 4.8。无需安装 Python、Node.js 或第三方运行库。

**[下载仓库源码 ZIP](https://github.com/cinamey/123/archive/refs/heads/master.zip)** · [构建脚本](./build.cmd) · [查看所有源码](./src)

解压后进入 `123-master/windows-pc-toolbox`，双击 `build.cmd`，编译结束后打开 `bin/PcToolbox.exe`。

## 选择一个入口

整合版是 **PcToolbox.exe**。六个独立版使用同一套源码，启动时只显示对应功能，可单独复制到其他兼容电脑上使用。

| 独立程序 | 功能 | 怎么用 |
| --- | --- | --- |
| PcHardware.exe | 电脑配置 | 查看处理器、显卡、主板、内存和磁盘，可复制或导出为 TXT |
| PcDefender.exe | 病毒检查 | 查看 Defender 状态和上次扫描时间，确认后启动快速扫描 |
| PcTemp.exe | 临时文件 | 按大小列出候选文件，勾选并确认后请求移至回收站 |
| PcMemory.exe | 内存管理 | 按内存占用找出有窗口的应用，保存工作后请求正常退出 |
| PcSpeed.exe | 下载测速 | 下载 10 MB 测试数据，显示 Mbps、MB/s 和耗时 |
| PcAddress.exe | IP 查询 | 查看网卡、IPv4、IPv6 和网关，可选查询公网出口，双击复制 |

## 下载与构建

本目录提供可以自行编译的完整源码。程序未做数字签名。请检查代码并从可信来源获取。

如果拿到的是源码包，解压后在项目目录运行以下命令。构建使用 .NET Framework 自带的 C# 编译器和系统程序集，无需联网下载依赖。

```powershell
.\build.cmd
.\bin\PcToolbox.exe
```

编译结果在 `bin` 和 `bin\standalone`。如遇找不到编译器，请检查机器是否安装了 [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48)。构建前先退出上次打开的程序。

## 操作边界

**病毒检查**　程序读取本机 Defender 服务的状态，调用 [Start-MpScan](https://learn.microsoft.com/powershell/module/defender/start-mpscan) 执行快速扫描。扫描可能按系统策略处理威胁。结果以 Windows 安全中心的保护历史记录为准。没有扫描记录、权限受限、服务停用或使用其他安全软件时，部分字段可能显示“未能读取”。关闭工具窗口不会取消系统扫描。

**临时文件**　只检查 `%LOCALAPPDATA%\Temp` 顶层至少 7 天未修改的 `.tmp` 文件。跳过隐藏、系统、只读文件和重解析点，默认不勾选。处理前再核对路径、大小以及创建和修改时间。请仔细核对文件用途。若 Windows 提示只能永久删除，请选择取消。回收站中的文件仍占磁盘空间。

**内存管理**　只显示当前会话中有主窗口的应用，数值是主进程工作集，不合并全部子进程。程序仅发出[正常关闭请求](https://learn.microsoft.com/dotnet/api/system.diagnostics.process.closemainwindow)，不会强制结束应用或清空系统缓存。请先保存工作，关闭后再刷新。内存占用率高本身不代表故障。

## 网络与隐私

工具箱没有遥测和自动更新，启动时不主动向外部服务发请求。硬件清单只有在你选择复制或保存时才导出。测速和公网查询由用户手动触发，支持取消，请求超时设为 30 秒。

| 操作 | 外部服务 | 说明 |
| --- | --- | --- |
| 下载测速 | [Cloudflare Speed Test](https://github.com/cloudflare/speedtest) | 从 `speed.cloudflare.com/__down` 单次下载 10,000,000 字节，含建连耗时，不测上传，结果保留在本次运行的内存中 |
| 查询公网 IP | [ipify](https://www.ipify.org/) | 向 `api64.ipify.org` 发起 HTTPS 请求，显示服务看到的出口 IPv4 或 IPv6 |

这两个服务能看到请求的来源 IP。请留意流量费用和当地网络可达性。测速结果受线路、代理和节点影响。Defender 自身是否联网由 Windows 安全策略决定。

## 验证

```powershell
.\build.cmd test
.\bin\Tests.exe --read-only
```

第一条命令先构建再运行 54 项检查，包含临时文件筛选、模拟 HTTP、六个界面渲染和七个 EXE 的启动入口。测试文件仅写入构建输出目录，结束时只移除测试自己创建的样本。界面示例图保存在 `bin\view-0.png` 至 `bin\view-5.png`。

第二条命令另外检查硬件、Defender 状态、网卡和应用列表，共 58 项。它会报告未读到的硬件及 Defender 字段数，不输出具体配置或 IP。通过表示查询和降级显示正常，不代表每个字段都有值。两组测试均不访问外部测速站点、不发起查杀、不关闭应用、不清理真实临时文件。

## 代码导航

- [入口与编译模式](src/Program.cs) · [窗体交互](src/ToolboxForm.cs) · [控件样式](src/Appearance.cs)
- [系统信息、Defender 与内存](src/Computer.cs) · [临时文件筛选](src/Cleanup.cs) · [网络功能](src/NetworkTools.cs)
- [图标生成](tools/Icons.cs) · [测试程序](tests/Tests.cs) · [构建脚本](build.cmd)
