using System;
using System.Drawing;
using System.Windows.Forms;

namespace NotebookApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        void BuildUI()
        {
            Text = "Тэмдэглэлийн дэвтэр";
            Size = new Size(810, 510);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            MenuStrip menu = new MenuStrip();

            string[] menus = {
                "Файл", "Засвар", "Үзэх",
                "Вэб Апп", "Цонх", "Тусламж", "Бусад"
            };

            foreach (string item in menus)
                menu.Items.Add(item);

            Controls.Add(menu);

            ToolStrip toolbar = new ToolStrip();
            string[] tools = {
                "Шинэ", "Нээх", "Хадгалах",
                "Хэвлэх", "Таслах", "Хуулах", "Буцаах"
            };

            foreach (string item in tools)
                toolbar.Items.Add(item);

            toolbar.Location = new Point(0, 25);
            Controls.Add(toolbar);

            Button info = new Button();
            info.Text = "Миний мэдээлэл";
            info.Location = new Point(675, 55);
            info.Size = new Size(115, 28);

            info.Click += (s, e) =>
            {
                new AboutForm().ShowDialog();
            };

            Controls.Add(info);

            TabControl tabs = new TabControl();
            tabs.Location = new Point(5, 90);
            tabs.Size = new Size(785, 350);

            TabPage page = new TabPage("Тэмдэглэл1");
            TabPage page2 = new TabPage("Тэмдэглэл2*");

            RichTextBox note = new RichTextBox();
            note.Dock = DockStyle.Fill;
            note.Font = new Font("Arial", 16);
            note.Text = "Сайн байна уу? 2026-12-06 16:22";

            page.Controls.Add(note);

            tabs.TabPages.Add(page);
            tabs.TabPages.Add(page2);

            Controls.Add(tabs);
        }
    }

    public class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "About";
            Size = new Size(450, 360);
            StartPosition = FormStartPosition.CenterParent;

            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = Color.Teal;
            Controls.Add(panel);

            Label title = new Label();
            title.Text = "Тэмдэглэлийн дэвтэр";
            title.ForeColor = Color.White;
            title.Font = new Font("Arial", 18);
            title.Location = new Point(25, 20);
            title.AutoSize = true;
            panel.Controls.Add(title);

            Label details = new Label();
            details.Text =
                "Version 1.0\n\n" +
                "Copyright : © 2026 ПХ-3 (МУБИС)\n\n" +
                "All rights reserved\n\n" +
                "Оюутан: Одцэцэг\n\n" +
                "Оюутны код: M.SW24D008";

            details.ForeColor = Color.White;
            details.Font = new Font("Arial", 13);
            details.Location = new Point(25, 75);
            details.AutoSize = true;
            panel.Controls.Add(details);

            Button ok = new Button();
            ok.Text = "OK";
            ok.Location = new Point(340, 280);
            ok.Click += (s, e) => Close();
            panel.Controls.Add(ok);
        }
    }
}