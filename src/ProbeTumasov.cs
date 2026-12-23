using System;
using System.Collections.Generic;
using System.IO;
namespace Microsoft.CodeAnalysis.Runtime {
 [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage] public static class Instrumentation {
    static Dictionary<int,bool[]> hits = new Dictionary<int,bool[]>();
    static Instrumentation() {
        AppDomain.CurrentDomain.DomainUnload += SaveTumasov;
        AppDomain.CurrentDomain.ProcessExit += SaveTumasov;
    }
    public static bool[] CreatePayload(Guid m, int id, int file, ref bool[] dst,int size) {
        lock(hits) { if(dst==null) hits[id]=dst=new bool[size]; return dst; }
    }
    public static bool[] CreatePayload(Guid m, int id, int[] files, ref bool[] dst,int size) {
        return CreatePayload(m,id,0,ref dst,size);
    }
    static void SaveTumasov(object sender, EventArgs e) {
        var file=Path.Combine(Environment.GetEnvironmentVariable("COVER_TUMASOV"),
            typeof(Instrumentation).Assembly.GetName().Name+".hits");
        using(var writer=new StreamWriter(file,false))
            foreach(var h in hits) writer.WriteLine(h.Key+" "+String.Join("",Array.ConvertAll(h.Value,x=>x?"1":"0")));
    }
 }
}

