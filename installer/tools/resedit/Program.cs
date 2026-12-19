using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.Resources;

static class Program
{
    static int Main(string[] a)
    {
        switch (a[0])
        {
            // zipput <zip> <entry> <file>: replace one entry, keeping the others byte for byte
            case "zipput":
                using (var z = ZipFile.Open(a[1], ZipArchiveMode.Update))
                {
                    var old = z.GetEntry(a[2]);
                    var when = old?.LastWriteTime ?? DateTimeOffset.Now;
                    old?.Delete();
                    var e = z.CreateEntryFromFile(a[3], a[2], CompressionLevel.Optimal);
                    e.LastWriteTime = File.GetLastWriteTime(a[3]);
                }
                return 0;
            // resput <in.resources> <out.resources> name=file ...: replace byte[] resources
            case "resput":
            {
                var rr = new ResourceReader(a[1]);
                var rw = new ResourceWriter(a[2]);
                var repl = new Hashtable();
                for (int i = 3; i < a.Length; i++) { var p = a[i].Split(new[] { '=' }, 2); repl[p[0]] = p[1]; }
                foreach (DictionaryEntry d in rr)
                {
                    var name = (string)d.Key;
                    if (repl.ContainsKey(name)) { var file = (string)repl[name]; if (file.EndsWith(".png")) rw.AddResource(name, new Bitmap(file)); else rw.AddResource(name, File.ReadAllBytes(file)); Console.WriteLine("replaced " + name); }
                    else if (d.Value is byte[] || d.Value is string) rw.AddResource(name, d.Value);
                    else { rr.GetResourceData(name, out var type, out var data); rw.AddResourceData(name, type, data); }
                }
                rw.Generate(); rw.Close(); rr.Close();
                return 0;
            }
            // resdiff <a.resources> <b.resources>: list resources whose values differ
            case "resdiff":
            {
                var x = Load(a[1]); var y = Load(a[2]);
                foreach (string k in x.Keys) if (!y.ContainsKey(k)) Console.WriteLine("missing " + k); else if ((string)x[k] != (string)y[k]) Console.WriteLine("differs " + k);
                foreach (string k in y.Keys) if (!x.ContainsKey(k)) Console.WriteLine("added " + k);
                return 0;
            }
            // panel <in.png> <out.png> <x> <y> <w> <h> <textfile>: clear a box to the background and write lines
            // A line starting "#" is a heading, "-" a smaller note, "" a gap
            case "panel":
            {
                using var src = new Bitmap(a[1]);
                using var bmp = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
                using var g = Graphics.FromImage(bmp);
                g.DrawImage(src, 0, 0, src.Width, src.Height);
                int x = int.Parse(a[3]), y = int.Parse(a[4]), w = int.Parse(a[5]), h = int.Parse(a[6]);
                using (var clean = new Bitmap(a[8])) g.DrawImage(clean, new Rectangle(x, y, w, h), new Rectangle(x, y, w, h), GraphicsUnit.Pixel);
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float ty = y + 4;
                using var head = new Font("Calibri", float.Parse(a[9]), FontStyle.Regular, GraphicsUnit.Pixel);
                using var note = new Font("Calibri", float.Parse(a[9]) * 0.62f, FontStyle.Regular, GraphicsUnit.Pixel);
                foreach (var raw in File.ReadAllLines(a[7]))
                {
                    if (raw.Length == 0) { ty += head.Height * 0.55f; continue; }
                    bool small = raw.StartsWith("-");
                    var text = small ? raw.Substring(1).TrimStart() : raw;
                    var f = small ? note : head;
                    var size = g.MeasureString(text, f, w - 8);
                    g.DrawString(text, f, Brushes.White, new RectangleF(x + 4, ty, w - 8, size.Height));
                    ty += size.Height;
                }
                if (ty > y + h) Console.WriteLine("text overflows the box by " + (ty - y - h) + " px");
                bmp.Save(a[2], ImageFormat.Png);
                return 0;
            }
        }
        return 1;
    }

    static Hashtable Load(string path)
    {
        var t = new Hashtable();
        using var r = new ResourceReader(path);
        var e = r.GetEnumerator();
        while (e.MoveNext())
        {
            r.GetResourceData((string)e.Key, out var type, out var data);
            t[(string)e.Key] = type + ":" + Convert.ToBase64String(System.Security.Cryptography.SHA256.Create().ComputeHash(data));
        }
        return t;
    }
}
