
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace toli_bichig
{
    [Serializable]
    public class Word
    {
        public int Id { get; set; }
        public string English { get; set; }
        public string Mongolian { get; set; }
        public string Russian { get; set; }
        public bool Memorized { get; set; }
    }

    public partial class Form1 : Form
    {
        private List<Word> words = new List<Word>();

        private DataGridView dgvWords;
        private ListBox lstSaved;
        private TextBox txtSearch;
        private TextBox txtEnglish;
        private TextBox txtMongolian;
        private TextBox txtRussian;
        private ComboBox cmbFilter;
        private Label lblCount;

        private string dataFile = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "TolBichig", "words.xml");

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
            LoadWords();
            RefreshGrid();
            UpdateCount();
        }

        // ПРОГРАММЫН ЗАГВАР
        private void BuildInterface()
        {
            Text = "Толь бичиг";
            Size = new Size(980, 650);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);

            txtSearch = new TextBox();
            txtSearch.Name = "txtSearch";
            txtSearch.Location = new Point(12, 15);
            txtSearch.Size = new Size(300, 25);
            txtSearch.TextChanged += SearchChanged;
            Controls.Add(txtSearch);

            cmbFilter = new ComboBox();
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Location = new Point(322, 15);
            cmbFilter.Size = new Size(120, 25);
            cmbFilter.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbFilter.Items.AddRange(new object[]
            {
                "Бүгд", "Англи", "Монгол", "Орос"
            });

            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += SearchChanged;
            Controls.Add(cmbFilter);

            dgvWords = new DataGridView();
            dgvWords.Name = "dgvWords";
            dgvWords.Location = new Point(12, 50);
            dgvWords.Size = new Size(620, 380);
            dgvWords.BackgroundColor = Color.LightGray;
            dgvWords.AllowUserToAddRows = false;
            dgvWords.AllowUserToDeleteRows = false;
            dgvWords.ReadOnly = true;
            dgvWords.MultiSelect = false;
            dgvWords.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvWords.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvWords.RowHeadersVisible = false;

            dgvWords.Columns.Add("Id", "№");
            dgvWords.Columns.Add("English", "Англи");
            dgvWords.Columns.Add("Mongolian", "Монгол");
            dgvWords.Columns.Add("Russian", "Орос");

            dgvWords.Columns["Id"].FillWeight = 20;
            dgvWords.SelectionChanged += WordSelected;
            Controls.Add(dgvWords);

            Label savedTitle = new Label();
            savedTitle.Text = "Цээжилсэн үгс";
            savedTitle.Location = new Point(645, 30);
            savedTitle.AutoSize = true;
            Controls.Add(savedTitle);

            lstSaved = new ListBox();
            lstSaved.Name = "lstSaved";
            lstSaved.Location = new Point(645, 50);
            lstSaved.Size = new Size(307, 380);
            lstSaved.HorizontalScrollbar = true;
            Controls.Add(lstSaved);

            Button btnSave = CreateButton(
                "Цээжлэх", 645, 440, 127);
            btnSave.Click += SaveWord;

            Button btnAbout = CreateButton(
                "Тухай", 784, 440, 127);
            btnAbout.Click += ShowAbout;

            CreateLabel("Англи:", 14, 475);
            CreateLabel("Монгол:", 225, 475);
            CreateLabel("Орос:", 435, 475);

            txtEnglish = CreateTextBox(
                "txtEnglish", 12, 495, 200);
            txtMongolian = CreateTextBox(
                "txtMongolian", 223, 495, 200);
            txtRussian = CreateTextBox(
                "txtRussian", 434, 495, 198);

            Button btnAdd = CreateButton(
                "Нэмэх", 12, 535, 77);
            btnAdd.Click += AddWord;

            Button btnEdit = CreateButton(
                "Засах", 102, 535, 77);
            btnEdit.Click += EditWord;

            Button btnDelete = CreateButton(
                "Устгах", 192, 535, 77);
            btnDelete.Click += DeleteWord;

            Button btnClear = CreateButton(
                "Цэвэрлэх", 282, 535, 90);
            btnClear.Click += ClearFields;

            lblCount = new Label();
            lblCount.Name = "lblCount";
            lblCount.Location = new Point(12, 580);
            lblCount.AutoSize = true;
            Controls.Add(lblCount);
        }

        private Button CreateButton(
            string text, int x, int y, int width)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, 30);
            Controls.Add(btn);
            return btn;
        }

        private TextBox CreateTextBox(
            string name, int x, int y, int width)
        {
            TextBox txt = new TextBox();
            txt.Name = name;
            txt.Location = new Point(x, y);
            txt.Size = new Size(width, 25);
            Controls.Add(txt);
            return txt;
        }

        private void CreateLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            Controls.Add(lbl);
        }

        // ӨГӨГДӨЛ УНШИХ
        private void LoadWords()
        {
            try
            {
                if (File.Exists(dataFile))
                {
                    XmlSerializer serializer =
                        new XmlSerializer(typeof(List<Word>));

                    using (FileStream fs =
                        new FileStream(dataFile, FileMode.Open))
                    {
                        words = (List<Word>)
                            serializer.Deserialize(fs);
                    }
                }
                else
                {
                    words = new List<Word>();

                    string[,] data =
                    {
                        {"book", "ном", "книга"},
                        {"friend", "найз", "друг"},
                        {"hello", "сайн уу", "привет"},
                        {"house", "байшин", "дом"},
                        {"water", "ус", "вода"},
                        {"school", "сургууль", "школа"},
                        {"computer", "компьютер", "компьютер"},
                        {"apple", "алим", "яблоко"},
                        {"car", "машин", "машина"},
                        {"student", "оюутан", "студент"}
                    };

                    for (int i = 0; i < data.GetLength(0); i++)
                    {
                        words.Add(new Word
                        {
                            Id = i + 1,
                            English = data[i, 0],
                            Mongolian = data[i, 1],
                            Russian = data[i, 2],
                            Memorized = false
                        });
                    }

                    SaveData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Унших алдаа: " + ex.Message);
                words = new List<Word>();
            }

            if (words == null)
                words = new List<Word>();

            UpdateSavedList();
        }

        // ӨГӨГДӨЛ ХАДГАЛАХ
        private void SaveData()
        {
            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(dataFile));

                XmlSerializer serializer =
                    new XmlSerializer(typeof(List<Word>));

                using (FileStream fs =
                    new FileStream(dataFile, FileMode.Create))
                {
                    serializer.Serialize(fs, words);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Хадгалах алдаа: " + ex.Message);
            }
        }

        // ХҮСНЭГТ ШИНЭЧЛЭХ
        private void RefreshGrid()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string filter = cmbFilter.Text;

            var result = words.Where(word =>
            {
                if (filter == "Англи")
                    return (word.English ?? "")
                        .ToLower().Contains(search);

                if (filter == "Монгол")
                    return (word.Mongolian ?? "")
                        .ToLower().Contains(search);

                if (filter == "Орос")
                    return (word.Russian ?? "")
                        .ToLower().Contains(search);

                return (word.English ?? "")
                           .ToLower().Contains(search)
                    || (word.Mongolian ?? "")
                           .ToLower().Contains(search)
                    || (word.Russian ?? "")
                           .ToLower().Contains(search);
            }).ToList();

            dgvWords.Rows.Clear();

            foreach (Word item in result)
            {
                int index = dgvWords.Rows.Add(
                    item.Id,
                    item.English,
                    item.Mongolian,
                    item.Russian);

                if (item.Memorized)
                {
                    dgvWords.Rows[index]
                        .DefaultCellStyle.BackColor =
                        Color.LightGreen;
                }
            }

            UpdateCount();
        }

        // ХАЙЛТ
        private void SearchChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        // СОНГОСОН ҮГ
        private Word GetSelectedWord()
        {
            if (dgvWords.CurrentRow == null)
                return null;

            if (dgvWords.CurrentRow.Index < 0)
                return null;

            int id = Convert.ToInt32(
                dgvWords.CurrentRow.Cells[0].Value);

            return words.FirstOrDefault(word => word.Id == id);
        }

        private void WordSelected(object sender, EventArgs e)
        {
            Word selected = GetSelectedWord();

            if (selected == null)
                return;

            txtEnglish.Text = selected.English;
            txtMongolian.Text = selected.Mongolian;
            txtRussian.Text = selected.Russian;
        }

        // ҮГ НЭМЭХ
        private void AddWord(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEnglish.Text) ||
                string.IsNullOrWhiteSpace(txtMongolian.Text) ||
                string.IsNullOrWhiteSpace(txtRussian.Text))
            {
                MessageBox.Show("Бүх талбарыг бөглөнө үү!");
                return;
            }

            int newId = words.Count == 0
                ? 1 : words.Max(word => word.Id) + 1;

            Word newWord = new Word
            {
                Id = newId,
                English = txtEnglish.Text.Trim(),
                Mongolian = txtMongolian.Text.Trim(),
                Russian = txtRussian.Text.Trim(),
                Memorized = false
            };

            words.Add(newWord);
            SaveData();
            RefreshGrid();
            ClearFields(null, null);

            MessageBox.Show("Үг амжилттай нэмэгдлээ!");
        }

        // ҮГ ЗАСАХ
        private void EditWord(object sender, EventArgs e)
        {
            Word selected = GetSelectedWord();

            if (selected == null)
            {
                MessageBox.Show("Засах үгээ сонгоно уу!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEnglish.Text) ||
                string.IsNullOrWhiteSpace(txtMongolian.Text) ||
                string.IsNullOrWhiteSpace(txtRussian.Text))
            {
                MessageBox.Show("Бүх талбарыг бөглөнө үү!");
                return;
            }

            selected.English = txtEnglish.Text.Trim();
            selected.Mongolian = txtMongolian.Text.Trim();
            selected.Russian = txtRussian.Text.Trim();

            SaveData();
            RefreshGrid();

            MessageBox.Show("Мэдээлэл засагдлаа!");
        }

        // ҮГ УСТГАХ
        private void DeleteWord(object sender, EventArgs e)
        {
            Word selected = GetSelectedWord();

            if (selected == null)
            {
                MessageBox.Show("Устгах үгээ сонгоно уу!");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Сонгосон үгийг устгах уу?",
                "Баталгаажуулалт",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                words.Remove(selected);
                SaveData();
                RefreshGrid();
                ClearFields(null, null);
            }
        }

        // ЦЭЭЖЛЭХ
        private void SaveWord(object sender, EventArgs e)
        {
            Word selected = GetSelectedWord();

            if (selected == null)
            {
                MessageBox.Show("Цээжлэх үгээ сонгоно уу!");
                return;
            }

            if (selected.Memorized)
            {
                MessageBox.Show("Энэ үг аль хэдийн цээжилсэн байна!");
                return;
            }

            selected.Memorized = true;

            SaveData();
            RefreshGrid();
            UpdateSavedList();

            MessageBox.Show("Цээжлэх жагсаалтад нэмэгдлээ!");
        }

        private void UpdateSavedList()
        {
            if (lstSaved == null)
                return;

            lstSaved.Items.Clear();

            foreach (Word item in words.Where(word => word.Memorized))
            {
                lstSaved.Items.Add(
                    item.English + " - " +
                    item.Mongolian + " - " +
                    item.Russian);
            }
        }

        // ТАЛБАР ЦЭВЭРЛЭХ
        private void ClearFields(object sender, EventArgs e)
        {
            txtEnglish.Clear();
            txtMongolian.Clear();
            txtRussian.Clear();
            dgvWords.ClearSelection();
        }

        // ТУХАЙ
        private void ShowAbout(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Англи - Монгол - Орос толь бичиг\n\n" +
                "Хичээл: Толь бичиг программ\n" +
                "Хөгжүүлсэн орчин: Visual Studio 2022\n" +
                "Програмчлалын хэл: C#\n" +
                "Оюутны код:M.SW24D008 C#\n" +
                "Оюутан:Одцэцэг C#\n" +
                ".NET Framework 4.8",
                "Тухай",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // НИЙТ ҮГИЙН ТОО
        private void UpdateCount()
        {
            if (lblCount == null)
                return;

            int total = words.Count;
            int saved = words.Count(word => word.Memorized);

            lblCount.Text =
                "Нийт: " + total +
                " үг | Цээжилсэн: " + saved;
        }
    }
}
