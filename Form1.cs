
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyApp;

public partial class Form1 : Form
{
    TextBox txtCode = new TextBox();
    TextBox txtSurname = new TextBox();
    TextBox txtName = new TextBox();
    TextBox txtPhone = new TextBox();

    CheckedListBox lstMajor = new CheckedListBox();
    NumericUpDown numAge = new NumericUpDown();
    ComboBox cmbGender = new ComboBox();
    MaskedTextBox txtBirth = new MaskedTextBox();
    DateTimePicker dtBirth = new DateTimePicker();
    ListBox lstLanguage = new ListBox();
    PictureBox picture = new PictureBox();

    DataGridView table = new DataGridView();
    TreeView tree = new TreeView();
    RichTextBox details = new RichTextBox();

    CheckBox chkScholarship = new CheckBox();
    RadioButton radDay = new RadioButton();
    RadioButton radEvening = new RadioButton();

    Label lblTotal = new Label();

    public Form1()
    {
        InitializeComponent();
        Controls.Clear();

        Text = "Оюутны бүртгэл";
        ClientSize = new Size(1080, 700);
        MinimumSize = new Size(900, 650);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 245, 245);
        Font = new Font("Arial", 10);

        // ЗҮҮН ТАЛ - ОЮУТНЫ КОД
        txtCode.Location = new Point(10, 55);
        txtCode.Size = new Size(140, 27);
        txtCode.Text = "М.IT24D019";
        Controls.Add(txtCode);

        // ТЭТГЭЛЭГ
        chkScholarship.Text = "Тэтгэлэгтэй";
        chkScholarship.Checked = true;
        chkScholarship.Location = new Point(20, 95);
        chkScholarship.AutoSize = true;
        Controls.Add(chkScholarship);

        // СУРГАЛТЫН ТӨРӨЛ
        radDay.Text = "Өдрийн сургалт";
        radDay.Location = new Point(20, 125);
        radDay.AutoSize = true;
        radDay.Checked = true;
        Controls.Add(radDay);

        radEvening.Text = "Оройн сургалт";
        radEvening.Location = new Point(20, 155);
        radEvening.AutoSize = true;
        Controls.Add(radEvening);

        // МЭРГЭЖИЛ
        lstMajor.Location = new Point(10, 190);
        lstMajor.Size = new Size(250, 140);

        lstMajor.Items.AddRange(new object[]
        {
            "Программчлал",
            "Өгөгдлийн сан",
            "Компьютерын сүлжээ",
            "Мэдээллийн технологи",
            "Вэб программчлал"
        });

        Controls.Add(lstMajor);

        // НАС
        numAge.Location = new Point(10, 345);
        numAge.Size = new Size(150, 28);
        numAge.Minimum = 16;
        numAge.Maximum = 60;
        numAge.Value = 18;
        Controls.Add(numAge);

        // ХҮЙС
        cmbGender.Location = new Point(10, 390);
        cmbGender.Size = new Size(150, 28);
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;

        cmbGender.Items.AddRange(new object[]
        {
            "Эрэгтэй",
            "Эмэгтэй"
        });

        Controls.Add(cmbGender);

        // ТӨРСӨН ОГНОО
        dtBirth.Location = new Point(10, 435);
        dtBirth.Size = new Size(230, 28);
        dtBirth.Format = DateTimePickerFormat.Short;
        Controls.Add(dtBirth);

        // БҮРТГЭХ
        Button btnRegister = new Button();
        btnRegister.Text = "Бүртгэх";
        btnRegister.Location = new Point(70, 490);
        btnRegister.Size = new Size(140, 45);
        Controls.Add(btnRegister);

        btnRegister.Click += RegisterStudent;

        // ГОЛ ХЭСЭГ - ОВOГ НЭР УТАС
        AddInput("Овог:", txtSurname, 290, 45);
        AddInput("Нэр:", txtName, 290, 85);
        AddInput("Утас:", txtPhone, 290, 125);

        // НИЙТ
        lblTotal.Text = "Нийт: 0";
        lblTotal.Location = new Point(680, 55);
        lblTotal.Size = new Size(150, 25);
        Controls.Add(lblTotal);

        // ХЭЛНИЙ ЖАГСААЛТ
        lstLanguage.Location = new Point(290, 185);
        lstLanguage.Size = new Size(180, 120);

        lstLanguage.Items.AddRange(new object[]
        {
            "Монгол",
            "Англи",
            "Орос",
            "Хятад",
            "Япон"
        });

        lstLanguage.SelectionMode =
            SelectionMode.MultiExtended;

        Controls.Add(lstLanguage);

        // ЗУРАГ
        picture.Location = new Point(290, 335);
        picture.Size = new Size(190, 150);
        picture.BorderStyle = BorderStyle.FixedSingle;
        picture.SizeMode = PictureBoxSizeMode.Zoom;
        picture.BackColor = Color.White;
        picture.Cursor = Cursors.Hand;
        picture.Click += SelectPhoto;

        Controls.Add(picture);

        Label photoLabel = new Label();
        photoLabel.Text = "Зураг оруулахын тулд дарна уу";
        photoLabel.Location = new Point(285, 490);
        photoLabel.Size = new Size(240, 25);
        Controls.Add(photoLabel);

        // ЦЭВЭРЛЭХ
        LinkLabel clearLink = new LinkLabel();
        clearLink.Text = "Цэвэрлэх";
        clearLink.Location = new Point(850, 55);
        clearLink.Size = new Size(100, 25);
        Controls.Add(clearLink);

        clearLink.Click += (s, e) => ClearForm();

        // ОЮУТНЫ ХҮСНЭГТ
        table.Location = new Point(650, 90);
        table.Size = new Size(400, 165);

        table.AllowUserToAddRows = false;
        table.ReadOnly = true;
        table.RowHeadersVisible = false;
        table.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        table.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        table.Columns.Add("Surname", "Овог нэр");
        table.Columns.Add("Phone", "Утас");
        table.Columns.Add("Age", "Нас");

        Controls.Add(table);

        // СУРГУУЛИЙН БҮТЭЦ
        tree.Location = new Point(650, 275);
        tree.Size = new Size(400, 190);

        TreeNode school =
            new TreeNode("Байгалийн ухааны сургууль");

        school.Nodes.Add("Компьютерын ухаан");
        school.Nodes.Add("Мэдээллийн технологи");
        school.Nodes.Add("Програм хангамж");
        school.Nodes.Add("Node4");

        tree.Nodes.Add(school);
        tree.ExpandAll();

        Controls.Add(tree);

        // ДЭЛГЭРЭНГҮЙ МЭДЭЭЛЭЛ
        details.Location = new Point(290, 530);
        details.Size = new Size(760, 125);
        details.ReadOnly = true;
        details.Font = new Font("Arial", 10);

        details.Text = "ОЮУТНЫ БҮРТГЭЛ";

        Controls.Add(details);

        // НОГООН ЗУРВАС
        Panel bottom = new Panel();
        bottom.Location = new Point(10, 675);
        bottom.Size = new Size(1040, 15);
        bottom.BackColor = Color.Green;

        Controls.Add(bottom);
    }

    // ОРУУЛАХ ТАЛБАР ҮҮСГЭХ
    private void AddInput(
        string title,
        TextBox box,
        int x,
        int y)
    {
        Label label = new Label();

        label.Text = title;
        label.Location = new Point(x, y);
        label.Size = new Size(70, 25);

        box.Location = new Point(x + 75, y - 3);
        box.Size = new Size(180, 27);

        Controls.Add(label);
        Controls.Add(box);
    }

    // ЗУРАГ СОНГОХ
    private void SelectPhoto(object? sender, EventArgs e)
    {
        using OpenFileDialog open = new OpenFileDialog();

        open.Filter =
            "Зургийн файл|*.jpg;*.jpeg;*.png;*.bmp";

        if (open.ShowDialog() == DialogResult.OK)
        {
            Image? oldImage = picture.Image;

            picture.Image = Image.FromFile(open.FileName);

            oldImage?.Dispose();
        }
    }

    // ОЮУТАН БҮРТГЭХ
    private void RegisterStudent(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCode.Text) ||
            string.IsNullOrWhiteSpace(txtSurname.Text) ||
            string.IsNullOrWhiteSpace(txtName.Text) ||
            string.IsNullOrWhiteSpace(txtPhone.Text))
        {
            MessageBox.Show(
                "Оюутны код, овог, нэр, утсаа бүрэн оруулна уу!",
                "Анхааруулга"
            );

            return;
        }

        if (cmbGender.SelectedIndex == -1)
        {
            MessageBox.Show("Хүйсээ сонгоно уу!");
            return;
        }

        string code = txtCode.Text;
        string surname = txtSurname.Text;
        string name = txtName.Text;
        string phone = txtPhone.Text;
        string age = numAge.Value.ToString();

        string major = "";

        foreach (var item in lstMajor.CheckedItems)
        {
            major += item.ToString() + ", ";
        }

        string languages = "";

        foreach (var item in lstLanguage.SelectedItems)
        {
            languages += item.ToString() + ", ";
        }

        string study = radDay.Checked
            ? "Өдрийн сургалт"
            : "Оройн сургалт";
             "Эчнээ анги";


        string gender = cmbGender.Text;

        string birth =
            dtBirth.Value.ToString("yyyy-MM-dd");

        // ХҮСНЭГТЭД НЭМЭХ
        int rowIndex = table.Rows.Add(
            surname + " " + name,
            phone,
            age
        );

        // ДЭЛГЭРЭНГҮЙ МЭДЭЭЛЭЛ
        details.Text =
            "ОЮУТНЫ БҮРТГЭЛ\n\n" +
            "Код: " + code + "\n" +
            "Овог: " + surname + "\n" +
            "Нэр: " + name + "\n" +
            "Утас: " + phone + "\n" +
            "Нас: " + age + "\n" +
            "Төрсөн огноо: " + birth + "\n" +
            "Сургалт: " + study + "\n" +
            "Хүйс: " + gender + "\n" +
            "Мэргэжил: " + major + "\n" +
            "Хэл: " + languages + "\n" +
            "Тэтгэлэг: " +
            (chkScholarship.Checked ? "Тийм" : "Үгүй");

        lblTotal.Text =
            "Нийт: " + table.Rows.Count;

        table.ClearSelection();
        table.Rows[rowIndex].Selected = true;

        MessageBox.Show(
            "Оюутан амжилттай бүртгэгдлээ!",
            "Амжилттай"
        );
    }

    // ЦЭВЭРЛЭХ
    private void ClearForm()
    {
        txtCode.Clear();
        txtSurname.Clear();
        txtName.Clear();
        txtPhone.Clear();

        lstMajor.ClearSelected();

        for (int i = 0; i < lstMajor.Items.Count; i++)
        {
            lstMajor.SetItemChecked(i, false);
        }

        lstLanguage.ClearSelected();

        cmbGender.SelectedIndex = -1;

        numAge.Value = 18;

        dtBirth.Value = DateTime.Today;

        chkScholarship.Checked = false;

        radDay.Checked = true;
        radEvening.Checked = false;

        Image? oldImage = picture.Image;
        picture.Image = null;
        oldImage?.Dispose();

        details.Text = "ОЮУТНЫ БҮРТГЭЛ";
    }
}
