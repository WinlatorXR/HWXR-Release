using System;
using System.IO;
using System.Reflection;
var asm = Assembly.LoadFile(args[0]);
foreach (var name in asm.GetManifestResourceNames()) {
    using var s = asm.GetManifestResourceStream(name)!;
    using var f = File.Create(Path.Combine(args[1], name));
    s.CopyTo(f);
    Console.WriteLine($"{name} {f.Length}");
}
