using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualBasic.FileIO;

namespace PcTools
{
    internal sealed class TempItem
    {
        internal string FullName { get; private set; }
        internal long Size { get; private set; }
        internal DateTime Modified { get; private set; }
        internal DateTime Created { get; private set; }

        internal static string Folder
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp"); }
        }

        private static bool RegularFolder(string root)
        {
            if (!Path.IsPathRooted(root) || !Directory.Exists(root)) return false;
            for (var dir = new DirectoryInfo(root); dir != null; dir = dir.Parent)
                if ((dir.Attributes & FileAttributes.ReparsePoint) != 0) return false;
            return true;
        }

        internal static bool IsCandidate(string root, FileInfo file, DateTime utcNow)
        {
            const FileAttributes skip = FileAttributes.Directory | FileAttributes.ReparsePoint |
                FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReadOnly;
            return String.Equals(new DirectoryInfo(root).FullName, file.DirectoryName, StringComparison.OrdinalIgnoreCase)
                && String.Equals(file.Extension, ".tmp", StringComparison.OrdinalIgnoreCase)
                && file.Exists && (file.Attributes & skip) == 0
                && file.LastWriteTimeUtc <= utcNow.AddDays(-7);
        }

        internal static List<TempItem> Find(string root, DateTime utcNow)
        {
            if (!RegularFolder(root)) throw new InvalidOperationException("临时目录不存在或包含链接，已跳过。");
            var items = new List<TempItem>();
            foreach (FileInfo f in new DirectoryInfo(root).EnumerateFiles("*.tmp", System.IO.SearchOption.TopDirectoryOnly))
            {
                try
                {
                    if (!IsCandidate(root,f,utcNow)) continue;
                    items.Add(new TempItem { FullName = f.FullName, Size = f.Length, Modified = f.LastWriteTimeUtc, Created = f.CreationTimeUtc });
                }
                catch (UnauthorizedAccessException) { }
                catch (IOException) { }
            }
            return items.OrderByDescending(i => i.Size).ToList();
        }

        internal bool Unchanged(string root)
        {
            var f = new FileInfo(FullName);
            return RegularFolder(root) && IsCandidate(root, f, DateTime.UtcNow) &&
                f.Length == Size && f.LastWriteTimeUtc == Modified && f.CreationTimeUtc == Created;
        }

        internal void Recycle()
        {
            string root = Folder;
            if (!Unchanged(root)) throw new IOException("文件已变动或不在清理范围内。");
            // Do not silently fall back to File.Delete. Keep Windows shell warnings visible.
            FileSystem.DeleteFile(FullName, UIOption.AllDialogs, RecycleOption.SendToRecycleBin, UICancelOption.ThrowException);
        }
    }
}
