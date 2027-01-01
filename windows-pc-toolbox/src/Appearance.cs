using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PcTools
{
    internal static class Style
    {
        internal static readonly Color Ink = Color.FromArgb(24, 42, 60);
        internal static readonly Color Gray = Color.FromArgb(82, 101, 119);
        internal static readonly Color Teal = Color.FromArgb(0, 109, 98);
        internal static readonly Color Mint = Color.FromArgb(218, 244, 237);
        internal static readonly Color Base = Color.FromArgb(244, 247, 249);
        internal static Font Font(float size, bool bold)
        {
            return new Font("Microsoft YaHei UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
        }
        internal static GraphicsPath Round(Rectangle rect, int r)
        {
            int d = 2 * r;
            var path = new GraphicsPath();
            path.AddArc(rect.X,rect.Y,d,d,180,90);
            path.AddArc(rect.Right-d,rect.Y,d,d,270,90);
            path.AddArc(rect.Right-d,rect.Bottom-d,d,d,0,90);
            path.AddArc(rect.X,rect.Bottom-d,d,d,90,90);
            path.CloseFigure();
            return path;
        }

        internal static void Glyph(Graphics g, int i, int x, int y, Color c)
        {
            var state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(x,y);
            using (var p = new Pen(c,1.8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                switch (i)
                {
                    case 0:
                        g.DrawRectangle(p,1,2,20,14); g.DrawLine(p,11,16,11,20); g.DrawLine(p,6,20,16,20); break;
                    case 1:
                        g.DrawPolygon(p,new Point[] {new Point(11,1),new Point(20,5),new Point(19,14),new Point(16,18),
                            new Point(11,21),new Point(6,18),new Point(3,14),new Point(2,5)});
                        g.DrawLines(p,new Point[] {new Point(7,11),new Point(10,14),new Point(15,8)});break;
                    case 2:
                        g.DrawLine(p,2,5,20,5);g.DrawLine(p,8,2,14,2);
                        g.DrawLines(p,new Point[]{new Point(4,5),new Point(5,20),new Point(17,20),new Point(18,5)});
                        g.DrawLine(p,9,9,9,16);g.DrawLine(p,13,9,13,16);break;
                    case 3:
                        g.DrawRectangle(p,1,5,20,12);
                        for(int a=5;a<=17;a+=4){g.DrawLine(p,a,9,a,12);g.DrawLine(p,a,17,a,20);} break;
                    case 4:
                        g.DrawArc(p,1,3,20,20,150,240);g.DrawLine(p,10,14,16,8);
                        g.DrawEllipse(p,8,13,3,3);g.DrawLine(p,4,18,18,18);break;
                    case 5:
                        g.DrawEllipse(p,1,1,20,20);g.DrawEllipse(p,6,1,10,20);g.DrawLine(p,1,11,21,11);break;
                    default:
                        using(var brush=new SolidBrush(c)) {
                            g.FillRectangle(brush,1,1,9,9);g.FillRectangle(brush,13,1,9,9);
                            g.FillRectangle(brush,1,13,9,9);g.FillEllipse(brush,13,13,9,9);
                        } break;
                }
            }
            g.Restore(state);
        }
    }
    internal sealed class ToolButton : Button
    {
        internal bool Primary { get; set; }
        internal bool Selected { get; set; }
        internal int Module = -1;
        private bool over;
        internal ToolButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            Font = Style.Font(15,true);
        }
        protected override void OnMouseEnter(EventArgs e) { over = true; base.OnMouseEnter(e); Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { over = false; base.OnMouseLeave(e); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            bool nav = Module >= 0;
            Color bg = nav ? (Selected ? Style.Mint : over ? Style.Base : Color.White) :
                Primary ? (over ? Color.FromArgb(0,85,77) : Style.Teal) : over ? Style.Mint : Color.White;
            Color fg = nav ? (Selected ? Style.Teal : Style.Gray) : Primary ? Color.White : Style.Teal;
            if(!Enabled) { bg=Color.FromArgb(227,233,237);fg=Style.Gray; }
            using(var path=Style.Round(new Rectangle(1,1,Width-3,Height-3),9))
            using(var brush=new SolidBrush(bg))
            using(var pen=new Pen(Color.FromArgb(190,208,213))) {
                g.FillPath(brush,path);
                if(!nav && !Primary)g.DrawPath(pen,path);
            }
            if(nav) Style.Glyph(g,Module,14,(Height-22)/2,fg);
            var area=nav?new Rectangle(48,0,Width-50,Height):ClientRectangle;
            TextRenderer.DrawText(g,Text,Font,area,fg,TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|
                (nav ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter));
            if(Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g,new Rectangle(5,5,Width-11,Height-11),fg,bg);
        }
    }
    internal sealed class ResultList : ListView
    {
        internal ResultList() { DoubleBuffered = true; }
    }
}
