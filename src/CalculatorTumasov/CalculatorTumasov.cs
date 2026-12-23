using System;
using System.Drawing;
using System.Windows.Forms;
using BankDbTumasov;

namespace CalculatorTumasov
{
    public sealed class CalculatorFormTumasov : Form
    {
        public readonly TextBox FirstTumasov = new TextBox();
        public readonly TextBox SecondTumasov = new TextBox();
        public readonly TextBox ResultTumasov = new TextBox();
        public readonly Button AddTumasov = new Button();
        public readonly Button ClearTumasov = new Button();

        public CalculatorFormTumasov()
        {
            Text = "CalculatorTumasov";
            Name = "CalculatorFormTumasov";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(690, 302);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 13);
            LabelTumasov("TitleTumasov", "CalculatorTumasov    /    Сложение целых чисел", 24, 15, 640);
            LabelTumasov("LeftTitleTumasov", "Первое число", 24, 71, 162);
            LabelTumasov("RightTitleTumasov", "Второе число", 228, 71, 162);
            LabelTumasov("ResultTitleTumasov", "Результат", 432, 71, 224);
            LabelTumasov("PlusTumasov", "+", 192, 110, 34);
            LabelTumasov("EqualsTumasov", "=", 396, 110, 34);
            SetupTumasov(FirstTumasov, "FirstTumasov", 26, 108, 155, 40);
            SetupTumasov(SecondTumasov, "SecondTumasov", 230, 108, 155, 40);
            SetupTumasov(ResultTumasov, "ResultTumasov", 434, 108, 230, 40);
            ResultTumasov.ReadOnly = true;
            ResultTumasov.BackColor = Color.AliceBlue;
            SetupTumasov(AddTumasov, "AddTumasov", 26, 171, 220, 48);
            SetupTumasov(ClearTumasov, "ClearTumasov", 258, 171, 170, 48);
            AddTumasov.Text = "Вычислить";
            ClearTumasov.Text = "Очистить";
            AddTumasov.BackColor = Color.FromArgb(22, 71, 102);
            AddTumasov.ForeColor = Color.White;
            AddTumasov.FlatStyle = FlatStyle.Flat;
            ClearTumasov.BackColor = Color.WhiteSmoke;
            LabelTumasov("NoteTumasov", "Тумасов В. Д.     •     1мАУД1     •     Лабораторная работа № 3", 24, 245, 647);
            AddTumasov.Click += CalculateTumasov;
            ClearTumasov.Click += delegate {
                FirstTumasov.Clear();
                SecondTumasov.Clear();
                ResultTumasov.Clear();
                FirstTumasov.Focus();
            };
            AcceptButton = AddTumasov;
        }

        private void SetupTumasov(Control c, string name, int x, int y, int w, int h)
        {
            c.Name = c.AccessibleName = name;
            c.SetBounds(x,y,w,h);
            Controls.Add(c);
        }
        private void LabelTumasov(string name, string text, int x, int y, int w)
        {
            var label = new Label { Text = text, ForeColor = Color.FromArgb(26,64,85) };
            SetupTumasov(label,name,x,y,w,42);
        }
        private void CalculateTumasov(object sender, EventArgs args)
        {
            int a, b;
            if (!int.TryParse(FirstTumasov.Text, out a) ||
                !int.TryParse(SecondTumasov.Text, out b))
            {
                ResultTumasov.Text = "Ошибка ввода";
                return;
            }
            try { ResultTumasov.Text = new MathsTumasov().AddIntegers(a,b).ToString(); }
            catch (OverflowException) { ResultTumasov.Text = "Переполнение"; }
        }
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new CalculatorFormTumasov());
        }
    }
}
