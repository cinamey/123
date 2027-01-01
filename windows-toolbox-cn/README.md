# GitHub 电脑工具箱

C 盘快满了，先看是哪几个文件占地方。视频会议总卡，换个房间再测一次。整理了 10 个能在 Windows 上用的 GitHub 项目，从检查下载文件到手机传视频，按需挑一个就行。测速和查公网 IP 这两项，打开网页就能用。

[阅读 PDF 图卡](./GitHub电脑工具箱·10张图卡.pdf) · [下载 10 张 PNG](./10张竖版图卡PNG.zip?raw=true) · [查看纯文字版](./10篇电脑工具分享文案.txt) · [下载 Word 文案](./10篇电脑工具分享文案.docx?raw=true)

![清理浏览器缓存、测网速和查看磁盘占用的三张示例图卡](./图卡预览.png)

## 按用途找工具

| 用途 | GitHub 项目 | 上手方式 | 入口 |
| --- | --- | --- | --- |
| 病毒扫描 | [ClamAV](https://github.com/Cisco-Talos/clamav) | Windows · 命令行 | [官方下载](https://www.clamav.net/downloads) |
| 垃圾清理 | [BleachBit](https://github.com/bleachbit/bleachbit) | Windows · 图形界面 | [官方下载](https://www.bleachbit.org/download/windows) |
| 查看配置 | [NWinfo](https://github.com/a1ive/nwinfo) | Windows · 图形界面 | [下载版本](https://github.com/a1ive/nwinfo/releases/latest) |
| 内存清理 | [WinMemoryCleaner](https://github.com/IgorMundstein/WinMemoryCleaner) | Windows · 需管理员权限 | [下载版本](https://github.com/IgorMundstein/WinMemoryCleaner/releases/latest) |
| 网络测速 | [LibreSpeed](https://github.com/librespeed/speedtest) | 浏览器 · 免安装 | [在线测速](https://librespeed.org/) |
| 查询 IP | [MyIP](https://github.com/jason5ng32/MyIP) | 浏览器 · 免安装 | [在线查询](https://ipcheck.ing/) |
| 查找大文件 | [WinDirStat](https://github.com/windirstat/windirstat) | Windows · 图形界面 | [官方下载](https://windirstat.net/download.html) |
| 文件去重 | [Krokiet](https://github.com/qarmin/czkawka) | Windows · 图形界面 | [下载版本](https://github.com/qarmin/czkawka/releases/latest) |
| 硬盘健康 | [CrystalDiskInfo](https://github.com/hiyohiyo/CrystalDiskInfo) | Windows · 图形界面 | [官方下载](https://crystalmark.info/en/software/crystaldiskinfo/) |
| 手机电脑互传 | [LocalSend](https://github.com/localsend/localsend) | 手机 + 电脑 · 局域网 | [官方下载](https://localsend.org/zh-CN/download) |

在 GitHub 发布页下载时，展开 **Assets**，选适合自己系统的安装包或便携包。标着 **Source code** 的是源码包。图卡里的硬件配置、网速和文件大小均为示例。

## 10 篇使用小贴士

### 01 · ClamAV ｜ 群里发来的安装包，先别急着双击

工作群里有人丢了个“最新版.exe”，还催你赶紧装？先去软件官网核对来源。如果 Windows 正在使用 Microsoft Defender，可以右键文件，选“显示更多选项”里的“使用 Microsoft Defender 扫描”。

想给整个下载文件夹多做一次检查，可以用开源的 ClamAV。按官方指南完成首次配置后，在安装目录打开 PowerShell。先运行 `.\freshclam.exe` 更新病毒库，更新成功后再运行 `.\clamscan.exe -r "$HOME\Downloads"`。如果下载目录改过位置，换成实际路径。

看报告时也要留意扫描错误和跳过的文件。即使没有报毒，来源不明的程序也别直接运行。

[GitHub](https://github.com/Cisco-Talos/clamav) · [官方下载](https://www.clamav.net/downloads) · [首次配置](https://docs.clamav.net/manual/Usage/Configuration.html#windows) · [扫描指南](https://docs.clamav.net/manual/Usage/Scanning.html#clamscan) · [右键扫描](https://support.microsoft.com/zh-cn/windows/experience/scan-an-item-with-windows-security)

### 02 · BleachBit ｜ 清完垃圾，怎么所有网站都要重新登录？

只想给 C 盘腾点空间，结果邮箱、网盘、购物网站全都要重新登录？清理时顺手勾了 Cookies，就可能遇到这种情况。

用 BleachBit，第一遍只试一项。先关掉浏览器，找到对应浏览器下面的“缓存”，勾上后点“预览”。看看准备删除哪些文件、能腾出多少空间，确认后再点“清理”。

想保留登录状态，就先别勾 Cookies，也别动保存的密码。预览发现缓存很小，就去找占空间的大文件，没必要为了多清一点把选项全勾上。

[GitHub](https://github.com/bleachbit/bleachbit) · [官方下载](https://www.bleachbit.org/download/windows) · [清理指南](https://docs.bleachbit.org/) · [Cookies 说明](https://docs.bleachbit.org/doc/cookie-manager/)

### 03 · NWinfo ｜ 买二手电脑，卖家只写了“i7 + 独显”怎么办？

二手电脑的介绍里写着“i7 处理器、独立显卡、超大内存”。先别急着比价，光看这三个词，你还不知道自己买到的具体型号。

现场看机时，可以打开 NWinfo 的图形界面。把处理器完整型号、显卡名称、内存容量和硬盘型号逐项对照商品页。比如写着 i7-12700H，就把连字符后面的数字和字母也核对一遍。

这张配置单只能帮你核对硬件信息。屏幕有没有坏点、电池续航怎么样，还得另外检查。发截图时记得遮住序列号和网卡地址。

[GitHub](https://github.com/a1ive/nwinfo) · [下载版本](https://github.com/a1ive/nwinfo/releases/latest) · [项目说明](https://a1ive.github.io/nwinfo/) · [硬件信息](https://a1ive.github.io/nwinfo/docs/)

### 04 · WinMemoryCleaner ｜ 内存占了 90%，有必要马上清理吗？

剪完视频，任务管理器里内存占用还在 90%。先看电脑有没有持续卡顿。如果切换窗口、打开文件都很流畅，可以先让 Windows 自己管理内存。

如果确实卡，按 Ctrl + Shift + Esc，在“进程”里按“内存”从高到低排序。保存好工作，关掉暂时不用的大程序。想进一步排查缓存的影响，可以用管理员权限打开 WinMemoryCleaner，单选 Standby List，点一次 Optimize。

清完再切回刚才的窗口试试。频繁清缓存可能让程序重新读取数据，别只看占用率就设置定时清理。

[GitHub](https://github.com/IgorMundstein/WinMemoryCleaner) · [下载版本](https://github.com/IgorMundstein/WinMemoryCleaner/releases/latest) · [任务管理器](https://support.microsoft.com/zh-cn/windows/experience/performance-optimization/tips-to-improve-pc-performance-in-windows) · [内存工作集](https://learn.microsoft.com/en-us/windows/desktop/Memory/working-set)

### 05 · LibreSpeed ｜ 客厅刷视频很顺，卧室开会却卡？试试这样测速

坐在路由器旁边测速很快，一回卧室开会就断断续续。想知道位置有没有影响，带上同一台笔记本，在两个地方各测两次。

打开 LibreSpeed，暂停网盘同步和大文件下载。连同一个 Wi-Fi，固定同一个测速节点，分别记录下载、上传、延迟和抖动。如果开会时别人总听不清你说话，重点比较上传速度和抖动。

如果每次都是卧室的结果更差，可以挪一下路由器，再按原方法复测。一次测速只能反映当时到该节点的连接情况。

[GitHub](https://github.com/librespeed/speedtest) · [在线测速](https://librespeed.org/)

### 06 · MyIP ｜ 网页和电脑查出的 IP 不一样，哪个才该发给同事？

同事想在办公室访问你电脑上的共享文件夹，你把网页查到的 IP 发过去，对方却连不上。先问清楚用途，两个地址可能都没查错。

想看外部网站看到的公网出口，打开 MyIP，可以查看 IPv4、IPv6 和网络归属信息。想找电脑在当前局域网里的地址，按 Win + R，输入 cmd 并回车，再输入 `ipconfig`。

用无线网就看正在连接的 Wi-Fi 适配器，用网线就看对应的以太网适配器。找到“IPv4 地址”这一行，别抄成“默认网关”。公开晒截图时把完整 IP 打码。

[GitHub](https://github.com/jason5ng32/MyIP) · [在线查询](https://ipcheck.ing/) · [ipconfig 说明](https://learn.microsoft.com/zh-cn/windows-server/administration/windows-commands/ipconfig)

### 07 · WinDirStat ｜ C 盘又红了，先看这张“占地面积图”

删了几十张截图，C 盘还是红的。一个忘了挪走的录屏文件，可能比整个月的截图加起来都大。

用 WinDirStat 扫描 C 盘，切到矩形树图。每个色块代表一个文件，面积越大，占的空间越多。点一下大色块，查清文件名和完整路径，再决定怎么处理。

优先检查下载目录里的旧安装包、桌面录屏和重复导出的视频。遇到陌生的系统文件就先停手。剪辑素材挪盘前，也记得确认工程还用不用它。

[GitHub](https://github.com/windirstat/windirstat) · [官方下载](https://windirstat.net/download.html)

### 08 · Krokiet ｜ 照片改过名字，还能找出重复的那一份吗？

同一张照片，手机里叫 IMG_0826.jpg，拷到电脑后改成了“海边日落.jpg”。按名字搜，两个文件看起来毫无关系。

在 Czkawka 项目的发布页找图形版 Krokiet，添加存照片的文件夹。打开 Duplicate Files，选 Hash 按文件内容查重。想挑出连拍、裁剪或调过色的近似照片，再用 Similar Images 并排比较。

相似照片里可能有你最想保留的表情。先备份，再核对路径和画质，尤其别把专门留在另一块硬盘上的备份当成多余副本。

[GitHub](https://github.com/qarmin/czkawka) · [下载版本](https://github.com/qarmin/czkawka/releases/latest) · [使用指南](https://github.com/qarmin/czkawka/blob/master/instructions/INSTRUCTION_KROKIET.md)

### 09 · CrystalDiskInfo ｜ 硬盘亮黄灯，别急着跑测速

电脑里存着几年的照片和没交付的项目，硬盘突然提示“注意”。这时最值得做的事，是先把没有第二份的文件保住。

打开 CrystalDiskInfo，按型号和容量选对硬盘，查看健康状态、温度和 S.M.A.R.T. 信息。看到黄色 Caution 或红色 Bad，先把还能正常读取的重要资料复制到另一块可靠的硬盘上。

D 盘和 E 盘可能只是同一块硬盘上的两个分区。备份前先确认目标盘是另一块物理硬盘。即使状态显示“良好”，重要文件也要定期备份。

[GitHub](https://github.com/hiyohiyo/CrystalDiskInfo) · [官方下载](https://crystalmark.info/en/software/crystaldiskinfo/) · [健康状态](https://crystalmark.info/en/software/crystaldiskinfo/crystaldiskinfo-health-status/) · [告警处理](https://crystalmark.info/en/2026/07/18/crystaldiskinfo-caution-bad/)

### 10 · LocalSend ｜ 手机拍了几段大视频，没带数据线怎么传电脑？

手机拍了一下午素材，回到工位要剪片，才发现数据线落在家里。只要手机和电脑能在同一个局域网里互相访问，就可以试试 LocalSend。

两台设备都装好并打开应用。手机上点“发送”，选择视频文件，再点电脑显示的设备名。电脑端核对发送方和文件名，确认接收。文件直接在局域网里传，不用先上传网盘。

如果搜不到设备，检查手机的本地网络权限，再确认两台设备没有接入互相隔离的访客网络。传完先在电脑上打开文件，确认完整后再整理手机。

[GitHub](https://github.com/localsend/localsend) · [官方下载](https://localsend.org/zh-CN/download) · [使用说明](https://localsend.org/zh-CN)
