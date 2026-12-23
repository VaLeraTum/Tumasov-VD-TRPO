using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics;
namespace RowsTumasov {
 [TestClass] public class UiRowsTumasov {
    public TestContext TestContext {get;set;}
    [TestMethod,DeploymentItem("UiDataTumasov.xml")]
    [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML",
        "|DataDirectory|\\UiDataTumasov.xml","RowTumasov",DataAccessMethod.Sequential)]
    public void VerifyWindowTumasov(){
        var r = TestContext.DataRow;
        string args = String.Format("\"{0}\" \"{1}\" \"{2}\"",
            r["FirstTumasov"],r["SecondTumasov"],r["ExpectedTumasov"]);
        var folder = FolderTumasov();
        var start = new ProcessStartInfo(System.IO.Path.Combine(folder,"PlayTumasov.exe"),args);
        start.WorkingDirectory=folder;
        start.UseShellExecute=false;
        start.RedirectStandardOutput=true;
        start.CreateNoWindow=true;
        using(var p=Process.Start(start)) {
            string log=p.StandardOutput.ReadToEnd();
            p.WaitForExit();
            TestContext.WriteLine(log);
            Assert.AreEqual(0,p.ExitCode,log);
        }
    }

    private static string FolderTumasov([System.Runtime.CompilerServices.CallerFilePath] string file="") {
        return Environment.GetEnvironmentVariable("PLAY_TUMASOV") ??
            System.IO.Path.Combine(System.IO.Path.GetDirectoryName(file),"PlaybackTumasov");
    }
#if EXPLORER
    private void CheckTumasov(string args,int expected) {
        string dir=FolderTumasov();
        var info=new ProcessStartInfo(System.IO.Path.Combine(dir,"RunWpfTumasov.exe"),args);
        info.WorkingDirectory=dir;
        info.UseShellExecute=false;
        info.CreateNoWindow=true;
        info.RedirectStandardOutput=true;
        using(var p=Process.Start(info)) {
            var log=p.StandardOutput.ReadToEnd();
            p.WaitForExit();
            TestContext.WriteLine(log);
            Assert.AreEqual(expected,p.ExitCode,log);
        }
    }
    [TestMethod] public void EarlyTumasov() {
        CheckTumasov("InitialWpfTumasov.exe button1Tumasov immediate",1);
    }
    [TestMethod] public void ReadyTumasov() {
        CheckTumasov("InitialWpfTumasov.exe button1Tumasov wait",0);
    }
    [TestMethod] public void OldMapTumasov() {
        CheckTumasov("NewWpfTumasov.exe button1Tumasov wait",2);
    }
    [TestMethod] public void NewMapTumasov() {
        CheckTumasov("NewWpfTumasov.exe buttonATumasov wait",0);
    }
#endif
 }
}
