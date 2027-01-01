using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace PcTools
{
    internal sealed class SpeedSample
    {
        internal double Mbps, Seconds;
        internal static SpeedSample From(long bytes, double seconds)
        {
            if (bytes <= 0 || seconds <= 0) throw new ArgumentOutOfRangeException();
            return new SpeedSample { Mbps = bytes * 8.0 / seconds / 1000000.0, Seconds = seconds };
        }
        internal Entry Row()
        {
            return new Entry(DateTime.Now.ToString("HH:mm:ss"), Mbps.ToString("0.00") + " Mbps",
                (Mbps / 8).ToString("0.00") + " MB/s", Seconds.ToString("0.00") + " 秒");
        }
    }

    internal static class NetworkTools
    {
        internal const int TestSize = 10000000;
        internal static List<Entry> Local()
        {
            var rows = new List<Entry>();
            foreach (NetworkInterface adapter in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (adapter.OperationalStatus != OperationalStatus.Up ||
                    adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                try
                {
                    var props = adapter.GetIPProperties();
                    foreach (var ip in props.UnicastAddresses.OrderBy(a => (int)a.Address.AddressFamily))
                    {
                        string kind = ip.Address.AddressFamily == AddressFamily.InterNetwork ? "IPv4" : "IPv6";
                        rows.Add(new Entry(adapter.Name, kind, ip.Address.ToString()));
                    }
                    foreach (var gateway in props.GatewayAddresses)
                        rows.Add(new Entry(adapter.Name,"网关",gateway.Address.ToString()));
                }
                catch (NetworkInformationException) { }
            }
            return rows;
        }

        internal static IPAddress ValidateAddress(string text)
        {
            IPAddress addr;
            text = text.Trim();
            if (text.Length > 45 || text.IndexOf('%') >= 0 || !IPAddress.TryParse(text, out addr) ||
                (addr.AddressFamily == AddressFamily.InterNetwork && addr.ToString() != text))
                throw new FormatException("服务返回的内容不是有效 IP 地址。");
            return addr;
        }

        internal static HttpClient MakeClient(int limit)
        {
            var handler = new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false };
            return new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30), MaxResponseContentBufferSize = limit };
        }
        internal static async Task<IPAddress> PublicIp(HttpClient client, CancellationToken cancel)
        {
            using (var r = await client.GetAsync("https://api64.ipify.org/", cancel).ConfigureAwait(false))
            {
                r.EnsureSuccessStatusCode();
                return ValidateAddress(await r.Content.ReadAsStringAsync().ConfigureAwait(false));
            }
        }
        internal static async Task<SpeedSample> Download(HttpClient client, CancellationToken cancel)
        {
            string url = "https://speed.cloudflare.com/__down?bytes=" + TestSize.ToString(CultureInfo.InvariantCulture)
                + "&nonce=" + Guid.NewGuid().ToString("N");
            var timer = Stopwatch.StartNew();
            using (var r = await client.GetAsync(url, HttpCompletionOption.ResponseContentRead, cancel).ConfigureAwait(false))
            {
                timer.Stop();
                r.EnsureSuccessStatusCode();
                var bytes = await r.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                if (bytes.Length != TestSize || r.Content.Headers.ContentEncoding.Count != 0)
                    throw new FormatException("下载数据大小或编码异常，本次测速无效。");
                return SpeedSample.From(bytes.Length, timer.Elapsed.TotalSeconds);
            }
        }
    }
}
