// Original SessionLaunch vector artwork. Run in assets after compiling with
// csc /r:System.Drawing.dll MakeIcon.cs. No external artwork or fonts.
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class MakeIcon {
    static Color Hex(string s) { return ColorTranslator.FromHtml("#"+s); }
    static GraphicsPath Folder(float top, float bottom, bool tab) {
        var p = new GraphicsPath();
        p.AddArc(3,top,12,12,180,90);
        if (tab) {
            p.AddLine(9,top,22,top);
            p.AddBezier(22,top,26,top,27,top+7,31,top+7);
            top += 7;
        }
        p.AddLine(tab?31:9,top,55,top);
        p.AddArc(49,top,12,12,270,90);
        p.AddArc(49,bottom-12,12,12,0,90);
        p.AddArc(3,bottom-12,12,12,90,90);
        p.CloseFigure();
        return p;
    }
    static void Layer(Graphics g, float y, float b, bool tab, string start, string end) {
        using(var p = Folder(y,b,tab))
        using(var fill = new LinearGradientBrush(new Point(0,(int)y-2),new Point(0,(int)b+2),Hex(start),Hex(end)))
        using(var line = new Pen(Hex("102B52"),2)) {
            g.FillPath(fill,p);
            g.DrawPath(line,p);
        }
    }
    static byte[] Draw(int size) {
        using(var bitmap = new Bitmap(size,size,PixelFormat.Format32bppArgb))
        using(var g = Graphics.FromImage(bitmap))
        using(var stream = new MemoryStream()) {
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            g.ScaleTransform(size/64f,size/64f);
            Layer(g,6,55,true,"FFCF59","FF742E");
            Layer(g,17,56,false,"E3FFFD","78E4EF");
            Layer(g,23,58,false,"04AAD7","1542BF");
            using(var stroke=new Pen(Color.White,size<=24?6:5)) {
                stroke.StartCap=stroke.EndCap=LineCap.Round;
                stroke.LineJoin=LineJoin.Round;
                g.DrawLine(stroke,23,49,41,31);
                g.DrawLines(stroke,new Point[]{new Point(26,31),new Point(41,31),new Point(41,46)});
            }
            bitmap.Save(stream,ImageFormat.Png);
            return stream.ToArray();
        }
    }
    static void Main() {
        int[] sizes={16,20,24,32,40,48,64,96,128,256};
        var frames=Array.ConvertAll(sizes,Draw);
        using(var w=new BinaryWriter(File.Create("SessionLaunch.ico"))) {
            w.Write((ushort)0); w.Write((ushort)1); w.Write((ushort)sizes.Length);
            int offset=6+16*sizes.Length;
            for(int i=0;i<sizes.Length;i++) {
                byte n=(byte)(sizes[i]%256);
                w.Write(n);w.Write(n);w.Write((ushort)0);w.Write((ushort)1);w.Write((ushort)32);
                w.Write(frames[i].Length);w.Write(offset);offset+=frames[i].Length;
            }
            foreach(var png in frames)w.Write(png);
        }
    }
}
