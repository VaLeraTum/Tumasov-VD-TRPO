using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Threading;

namespace WpfAppTumasov {
 public class WindowTumasov : Window {
    [STAThread] public static void Main() {
        new Application().Run(new WindowTumasov());
    }
    public WindowTumasov() {
        Title = "CheckWindowTumasov";
        Width = 460; Height = 245;
        var panel = new StackPanel { Margin = new Thickness(22) };
        Content = panel;
        var start = new Button { Content = "Запустить проверку", Height = 38 };
#if ORIGINAL
        start.Name = "button1Tumasov";
#else
        start.Name = "buttonATumasov";
#endif
        AutomationProperties.SetAutomationId(start,start.Name);
        var box = new CheckBox { Name="checkTumasov", Content="Подтвердить результат",
            IsEnabled=false, Margin=new Thickness(0,18,0,18) };
        AutomationProperties.SetAutomationId(box,box.Name);
        var result = new TextBlock { Text="Тумасов В. Д.   •   Ожидание запуска" };
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        start.Click += delegate { result.Text="Тумасов В. Д.   •   Подготовка"; timer.Start(); };
        timer.Tick += delegate { timer.Stop(); box.IsEnabled=true; };
        box.Checked += delegate { result.Text="Тумасов В. Д.   •   Подтверждено"; };
        panel.Children.Add(start); panel.Children.Add(box); panel.Children.Add(result);
    }
 }
}

