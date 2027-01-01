using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace PcTools
{
    // Build multi-resolution Windows icons from the same glyphs used in the sidebar.
    internal static class Icons
    {
        private static byte[] Draw(int kind,int edge)
        {
            using(var image=new Bitmap(edge,edge,PixelFormat.Format32bppArgb))
            using(var g=Graphics.FromImage(image))
            using(var buffer=new MemoryStream())
            using(var bg=new SolidBrush(Style.Teal))
            using(var path=Style.Round(new Rectangle(0,0,32,32),7))
            {
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.ScaleTransform(edge/32f,edge/32f);
                g.FillPath(bg,path);
                Style.Glyph(g,kind,5,5,Color.White);
                image.Save(buffer,ImageFormat.Png);
                return buffer.ToArray();
            }
        }
        public static void Main()
        {
            string[] names={"Toolbox","Hardware","Defender","Temp","Memory","Speed","Address"};
            int[] sizes={16,24,32,48,64,128,256};
            for(int i=0;i<names.Length;i++)
            using(var file=new BinaryWriter(File.Create(Path.Combine("bin","Pc"+names[i]+".ico"))))
            {
                var images=new byte[sizes.Length][];
                file.Write((ushort)0);file.Write((ushort)1);file.Write((ushort)sizes.Length);
                int offset=6+sizes.Length*16;
                for(int j=0;j<sizes.Length;j++)
                {
                    images[j]=Draw(i-1,sizes[j]);
                    file.Write((byte)(sizes[j]%256));file.Write((byte)(sizes[j]%256));
                    file.Write((ushort)0);file.Write((ushort)1);file.Write((ushort)32);
                    file.Write(images[j].Length);file.Write(offset);
                    offset+=images[j].Length;
                }
                foreach(byte[] image in images)file.Write(image);
            }
        }
    }
}
