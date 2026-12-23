using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CalculatorTumasov;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FormTestsTumasov
{
    public static class FormTestsTumasov
    {
        private static void CaptureTumasov(CalculatorFormTumasov f, string name)
        {
            f.Refresh();
            using (var bmp = new Bitmap(f.Width, f.Height))
            {
                f.DrawToBitmap(bmp, new Rectangle(Point.Empty, f.Size));
                bmp.Save(name + "Tumasov.png", System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        [STAThread]
        public static int Main()
        {
            Application.EnableVisualStyles();
            using (var form = new CalculatorFormTumasov())
            {
                form.ShowInTaskbar = false;
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-12000, -12000);
                form.Show();
                try
                {
                    form.FirstTumasov.Text = "7";
                    form.SecondTumasov.Text = "2";
                    CaptureTumasov(form, "Input");
                    form.AddTumasov.PerformClick();
                    Assert.AreEqual("9", form.ResultTumasov.Text);
                    CaptureTumasov(form, "Sum");
                    form.ClearTumasov.PerformClick();
                    Assert.AreEqual("", form.FirstTumasov.Text);
                    Assert.AreEqual("", form.SecondTumasov.Text);
                    Assert.AreEqual("", form.ResultTumasov.Text);
                    CaptureTumasov(form, "Clear");
                    Console.WriteLine("Tumasov FIXED 7+2=9 and CLEAR: PASS");
                    string[] rows = File.ReadAllLines("UiDataTumasov.csv");
                    Assert.AreEqual(9, rows.Length);
                    for (int i = 1; i < rows.Length; i++)
                    {
                        string[] r = rows[i].Split(',');
                        Assert.AreEqual(3, r.Length);
                        form.ClearTumasov.PerformClick();
                        form.FirstTumasov.Text = r[0];
                        form.SecondTumasov.Text = r[1];
                        form.AddTumasov.PerformClick();
                        string actual = form.ResultTumasov.Text;
                        CaptureTumasov(form, "Row" + i);
                        Assert.AreEqual(r[2], actual, "Tumasov CSV row " + i);
                        Console.WriteLine("Tumasov CSV #{0}: {1},{2} expected={3} actual={4} PASS",
                                          i,r[0],r[1],r[2],actual);
                    }
                    return 0;
                }
                catch (Exception e) { Console.WriteLine(e); return 1; }
                finally { form.Close(); }
            }
        }
    }
}
