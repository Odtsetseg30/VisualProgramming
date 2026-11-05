
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Form form = new Form();
            form.Text = "Хоёр тоо нэмэх";
            form.Width = 400;
            form.Height = 300;

            TextBox textBox1 = new TextBox();
            textBox1.Location = new Point(50, 30);
            textBox1.Width = 100;

            TextBox textBox2 = new TextBox();
            textBox2.Location = new Point(50, 70);
            textBox2.Width = 100;

            Label resultLabel = new Label();
            resultLabel.Location = new Point(50, 160);
            resultLabel.Width = 250;
            resultLabel.Text = "Үр дүн: ";

            Button button = new Button();
            button.Text = "Нэмэх";
            button.Location = new Point(50, 110);
            button.Width = 100;

            button.Click += (sender, e) =>
            {
                if (int.TryParse(textBox1.Text, out int a) &&
                    int.TryParse(textBox2.Text, out int b))
                {
                    resultLabel.Text = "Үр дүн: " + (a + b);
                }
                else
                {
                    resultLabel.Text = "Зөв тоо оруулна уу!";
                }
            };

            form.Controls.Add(textBox1);
            form.Controls.Add(textBox2);
            form.Controls.Add(button);
            form.Controls.Add(resultLabel);

            Application.Run(form);
        }
    }
}
