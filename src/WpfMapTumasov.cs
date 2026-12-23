using System;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UITesting.WpfControls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace WpfChecksTumasov {
 public class WpfMapTumasov {
    public static int Main(string[] args) {
        Playback.Initialize();
        Playback.PlaybackSettings.SearchTimeout=2500;
        Playback.PlaybackSettings.WaitForReadyTimeout=4000;
        try {
            using(var app=ApplicationUnderTest.Launch(System.IO.Path.GetFullPath(args[0]))) {
                var win=new WpfWindow();
                win.SearchProperties["Name"]="CheckWindowTumasov";
                win.Find();
                var button=new WpfButton(win);
                button.SearchProperties["AutomationId"]=args[1];
                var box=new WpfCheckBox(win);
                box.SearchProperties["AutomationId"]="checkTumasov";
                Console.WriteLine("Tumasov {0} map={1} mode={2}",args[0],args[1],args[2]);
                if(!button.TryFind()) {Console.WriteLine("FAIL: button missing");return 2;}
                box.Find();
                var el = (System.Windows.Automation.AutomationElement)button.NativeElement;
                ((System.Windows.Automation.InvokePattern)el.GetCurrentPattern(
                    System.Windows.Automation.InvokePattern.Pattern)).Invoke();
                Console.WriteLine("CheckBox enabled before wait = "+box.Enabled);
                if(args[2]=="wait") Assert.IsTrue(box.WaitForControlEnabled(6000));
                if(!box.Enabled) {Console.WriteLine("FAIL: checkTumasov disabled");return 1;}
                var cb=(System.Windows.Automation.AutomationElement)box.NativeElement;
                ((System.Windows.Automation.TogglePattern)cb.GetCurrentPattern(
                    System.Windows.Automation.TogglePattern.Pattern)).Toggle();
                System.Threading.Thread.Sleep(250);
                Assert.IsTrue(box.Checked==true);
                Console.WriteLine("PASS: checkTumasov enabled and checked");
                return 0;
            }
        } catch(Exception ex){Console.WriteLine(ex);return 3;}
        finally { Playback.Cleanup(); }
    }
 }
}



