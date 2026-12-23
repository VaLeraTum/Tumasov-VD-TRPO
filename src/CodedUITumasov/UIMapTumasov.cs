using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UITesting.WinControls;

namespace CodedUITumasov
{
    public sealed class UIMapTumasov
    {
        public readonly WinWindow WindowTumasov = new WinWindow();
        public readonly WinEdit FirstTumasov, SecondTumasov, ResultTumasov;
        public readonly WinButton AddTumasov, ClearTumasov;

        public UIMapTumasov()
        {
            WindowTumasov.SearchProperties[UITestControl.PropertyNames.Name] = "CalculatorTumasov";
            WindowTumasov.Find();
            FirstTumasov = EditTumasov("FirstTumasov");
            SecondTumasov = EditTumasov("SecondTumasov");
            ResultTumasov = EditTumasov("ResultTumasov");
            AddTumasov = ButtonTumasov("AddTumasov");
            ClearTumasov = ButtonTumasov("ClearTumasov");
        }

        private WinEdit EditTumasov(string name)
        {
            var edit = new WinEdit(WindowTumasov);
            edit.SearchProperties[UITestControl.PropertyNames.Name] = name;
            return edit;
        }

        private WinButton ButtonTumasov(string name)
        {
            var button = new WinButton(WindowTumasov);
            button.SearchProperties[UITestControl.PropertyNames.Name] = name;
            return button;
        }

        public bool UseAutomationTumasov { get; set; }
        private System.Windows.Automation.AutomationElement ElementTumasov(WinControl c)
        {
            c.Find();
            return System.Windows.Automation.AutomationElement.FromHandle(c.WindowHandle);
        }
        public void ClickTumasov(WinButton b)
        {
            if (!UseAutomationTumasov) { Mouse.Click(b); return; }
            var el = ElementTumasov(b);
            var pattern = (System.Windows.Automation.InvokePattern)el.GetCurrentPattern(
                System.Windows.Automation.InvokePattern.Pattern);
            for(int attempt=0;;attempt++) {
                try { pattern.Invoke(); break; }
                catch(System.InvalidOperationException) {
                    if(attempt>=4) throw;
                    System.Threading.Thread.Sleep(250);
                }
            }
            System.Threading.Thread.Sleep(150);
        }
        private void SetTumasov(WinEdit e, string value)
        {
            if (!UseAutomationTumasov) { e.Text = value; return; }
            var el = ElementTumasov(e);
            var pattern = (System.Windows.Automation.ValuePattern)el.GetCurrentPattern(
                System.Windows.Automation.ValuePattern.Pattern);
            pattern.SetValue(value);
        }
        public void CalculateTumasov(string first, string second)
        {
            ClickTumasov(ClearTumasov);
            SetTumasov(FirstTumasov, first);
            SetTumasov(SecondTumasov, second);
            ClickTumasov(AddTumasov);
        }
    }
}



