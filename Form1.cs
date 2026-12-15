using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly TextBox textBox1 = new();
        private readonly ComboBox comboBox1 = new();
        private readonly ComboBox comboBox2 = new();
        private readonly CheckBox checkBox1 = new();
        private readonly RadioButton radioButton1 = new();
        private readonly CheckedListBox checkedListBox1 = new();
        private readonly NumericUpDown numericUpDown1 = new();
        private readonly MaskedTextBox maskedTextBox1 = new();
        private readonly DateTimePicker dateTimePicker1 = new();
        private readonly PictureBox pictureBox1 = new();
        private readonly ListView listView1 = new();
        private readonly TreeView treeView1 = new();
        private readonly RichTextBox richTextBox1 = new();
        private readonly ProgressBar progressBar1 = new();
        private readonly Label label1 = new();
        private readonly Button button1 = new();
        private readonly LinkLabel linkLabel1 = new();

        private readonly List<Student> students = new();

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            Text = "Оюутны бүртгэлийн программ";
            ClientSize = new Size(760, 850);
            MinimumSize = new Size(780, 890);
            StartPosition = FormStartPosition.CenterScreen;

            textBox1.Location = new Point(15, 55);
            textBox1.Size = new Size(165, 27);
            textBox1.PlaceholderText = "Овог нэр";
            textBox1.TextChanged += Input_Changed;
            Controls.Add(textBox1);

            label1.Location = new Point(230, 60);
            label1.AutoSize = true;
            label1.Text = "Нийт: 0";
            Controls.Add(label1);

            linkLabel1.Location = new Point(420, 60);
            linkLabel1.AutoSize = true;
            linkLabel1.Text = "Цэвэрлэх";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            Controls.Add(linkLabel1);

            checkBox1.Location = new Point(18, 123);
            checkBox1.AutoSize = true;
            checkBox1.Text = "Тэтгэлэгтэй";
            Controls.Add(checkBox1);

            radioButton1.Location = new Point(18, 158);
            radioButton1.AutoSize = true;
            radioButton1.Text = "Өдрийн сургалт";
            radioButton1.Checked = true;
            Controls.Add(radioButton1);

            checkedListBox1.Location = new Point(18, 218);
            checkedListBox1.Size = new Size(165, 130);
            checkedListBox1.Items.AddRange(new object[]
            {
                "Программчлал",
                "Өгөгдлийн бүтэц",
                "Алгоритм",
                "Өгөгдлийн сан",
                "Сүлжээ"
            });
            checkedListBox1.ItemCheck += checkedListBox1_ItemCheck;
            Controls.Add(checkedListBox1);

            numericUpDown1.Location = new Point(18, 375);
            numericUpDown1.Size = new Size(165, 27);
            numericUpDown1.Minimum = 16;
            numericUpDown1.Maximum = 100;
            numericUpDown1.Value = 18;
            Controls.Add(numericUpDown1);

            comboBox1.Location = new Point(18, 460);
            comboBox1.Size = new Size(165, 28);
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedIndexChanged += Input_Changed;
            Controls.Add(comboBox1);

            maskedTextBox1.Location = new Point(18, 502);
            maskedTextBox1.Size = new Size(165, 27);
            maskedTextBox1.Mask = "0000-0000";
            maskedTextBox1.TextChanged += Input_Changed;
            Controls.Add(maskedTextBox1);

            dateTimePicker1.Location = new Point(18, 540);
            dateTimePicker1.Size = new Size(190, 27);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.MaxDate = DateTime.Today;
            dateTimePicker1.Value = DateTime.Today.AddYears(-18);
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            Controls.Add(dateTimePicker1);

            button1.Location = new Point(18, 603);
            button1.Size = new Size(190, 55);
            button1.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            button1.ForeColor = Color.Blue;
            button1.Text = "Бүртгэх";
            button1.Click += button1_Click;
            Controls.Add(button1);

            comboBox2.Location = new Point(230, 136);
            comboBox2.Size = new Size(168, 28);
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Items.AddRange(new object[]
            {
                "Монгол", "Англи", "Орос", "Хятад", "Япон", "Солонгос"
            });
            comboBox2.SelectedIndex = 0;
            Controls.Add(comboBox2);

            AddLabel("Цээж зураг", 230, 275);
            pictureBox1.Location = new Point(230, 308);
            pictureBox1.Size = new Size(168, 185);
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Click += pictureBox1_Click;
            Controls.Add(pictureBox1);

            listView1.Location = new Point(420, 140);
            listView1.Size = new Size(278, 127);
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.MultiSelect = false;
            listView1.Columns.Add("Овог нэр", 125);
            listView1.Columns.Add("Утас", 85);
            listView1.Columns.Add("Нас", 55);
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            Controls.Add(listView1);

            treeView1.Location = new Point(420, 308);
            treeView1.Size = new Size(278, 185);
            treeView1.AfterSelect += treeView1_AfterSelect;
            Controls.Add(treeView1);

            richTextBox1.Location = new Point(230, 500);
            richTextBox1.Size = new Size(468, 290);
            richTextBox1.ReadOnly = true;
            richTextBox1.Text = "Бүртгэлийн мэдээлэл энд харагдана...";
            Controls.Add(richTextBox1);

            AddLabel("Бүртгэлийн явц", 30, 810);
            progressBar1.Location = new Point(30, 840);
            progressBar1.Size = new Size(680, 25);
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            Controls.Add(progressBar1);

            Load += Form1_Load;
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                AutoSize = true,
                Location = new Point(x, y),
                Text = text
            });
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            comboBox1.Items.AddRange(new object[]
            {
                "-- Тэнхим сонгох --",
                "Компьютерын ухаан",
                "Мэдээллийн технологи",
                "Программ хангамж",
                "Математик",
                "Физик"
            });

            comboBox1.SelectedIndex = 0;

            TreeNode root = treeView1.Nodes.Add("Тэнхимүүд");
            TreeNode computerScience = root.Nodes.Add("Компьютерын ухаан");
            computerScience.Nodes.Add("Мэдээллийн технологи");
            computerScience.Nodes.Add("Программ хангамж");

            TreeNode naturalScience = root.Nodes.Add("Байгалийн ухааны сургууль");
            naturalScience.Nodes.Add("Математик");
            naturalScience.Nodes.Add("Физик");

            treeView1.ExpandAll();
            UpdateProgress();
        }

        private void Input_Changed(object? sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void checkedListBox1_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            BeginInvoke(new Action(UpdateProgress));
        }

        private void dateTimePicker1_ValueChanged(object? sender, EventArgs e)
        {
            int age = DateTime.Today.Year - dateTimePicker1.Value.Year;

            if (dateTimePicker1.Value.Date > DateTime.Today.AddYears(-age))
            {
                age--;
            }

            if (age >= numericUpDown1.Minimum && age <= numericUpDown1.Maximum)
            {
                numericUpDown1.Value = age;
            }

            UpdateProgress();
        }

        private void treeView1_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            int index = comboBox1.Items.IndexOf(e.Node.Text);

            if (index > 0)
            {
                comboBox1.SelectedIndex = index;
            }
        }

        private void pictureBox1_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new()
            {
                Filter = "Зураг|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            using Image image = Image.FromFile(dialog.FileName);
            Image? oldImage = pictureBox1.Image;
            pictureBox1.Image = new Bitmap(image);
            oldImage?.Dispose();
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Овог нэрээ оруулна уу.");
                textBox1.Focus();
                return;
            }

            if (!maskedTextBox1.MaskCompleted)
            {
                MessageBox.Show("Утасны дугаараа бүрэн оруулна уу.");
                maskedTextBox1.Focus();
                return;
            }

            if (comboBox1.SelectedIndex <= 0)
            {
                MessageBox.Show("Тэнхимээ сонгоно уу.");
                comboBox1.Focus();
                return;
            }

            Student student = new()
            {
                Name = textBox1.Text.Trim(),
                Phone = maskedTextBox1.Text,
                Age = decimal.ToInt32(numericUpDown1.Value),
                Department = comboBox1.Text,
                Country = comboBox2.Text,
                StudyType = radioButton1.Checked ? "Өдрийн сургалт" : "Өдрийн сургалт",
                HasScholarship = checkBox1.Checked,
                BirthDate = dateTimePicker1.Value.Date,
                Courses = checkedListBox1.CheckedItems
                    .Cast<object>()
                    .Select(item => item.ToString() ?? string.Empty)
                    .ToList()
            };

            students.Add(student);

            ListViewItem row = new(student.Name);
            row.SubItems.Add(student.Phone);
            row.SubItems.Add(student.Age.ToString());
            row.Tag = student;
            listView1.Items.Add(row);

            label1.Text = $"Нийт: {students.Count}";
            ShowStudent(student);
            UpdateProgress();

            MessageBox.Show("Оюутны мэдээлэл бүртгэгдлээ.");
        }

        private void listView1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 1 &&
                listView1.SelectedItems[0].Tag is Student student)
            {
                ShowStudent(student);
            }
        }

        private void linkLabel1_LinkClicked(
            object? sender,
            LinkLabelLinkClickedEventArgs e)
        {
            textBox1.Clear();
            maskedTextBox1.Clear();
            numericUpDown1.Value = 18;
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            radioButton1.Checked = true;
            checkBox1.Checked = false;
            dateTimePicker1.Value = DateTime.Today.AddYears(-18);
            richTextBox1.Text = "Бүртгэлийн мэдээлэл энд харагдана...";
            listView1.SelectedItems.Clear();

            for (int index = 0; index < checkedListBox1.Items.Count; index++)
            {
                checkedListBox1.SetItemChecked(index, false);
            }

            Image? oldImage = pictureBox1.Image;
            pictureBox1.Image = null;
            oldImage?.Dispose();

            UpdateProgress();
        }

        private void ShowStudent(Student student)
        {
            richTextBox1.Text =
                $"Нэр: {student.Name}\n" +
                $"Утас: {student.Phone}\n" +
                $"Нас: {student.Age}\n" +
                $"Төрөл: {student.StudyType}\n" +
                $"Тэтгэлэгтэй: {(student.HasScholarship ? "Тийм" : "Үгүй")}\n" +
                $"Тэнхим: {student.Department}\n" +
                $"Улс: {student.Country}\n" +
                $"Төрсөн өдөр: {student.BirthDate.ToShortDateString()}\n" +
                $"Хичээл: {string.Join(", ", student.Courses)}";
        }

        private void UpdateProgress()
        {
            int completed = 0;

            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                completed++;
            }

            if (maskedTextBox1.MaskCompleted)
            {
                completed++;
            }

            if (comboBox1.SelectedIndex > 0)
            {
                completed++;
            }

            if (checkedListBox1.CheckedItems.Count > 0)
            {
                completed++;
            }

            progressBar1.Value = completed * 25;
        }
    }
}