using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentsDB
{
    public partial class AddStudent : Form
    {
        public AddStudent()
        {
            InitializeComponent();
        }

        private void AddStudent_Load(object sender, EventArgs e)
        {
            CenterToScreen();
            LoadGroupsToComboBox();

            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Value = DateTime.Today.AddYears(-16);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LoadGroupsToComboBox()
        {
            List<Group> groups = Database.GetGroups();

            comboBoxGroups.DataSource = groups;
            comboBoxGroups.DisplayMember = "Name";
            comboBoxGroups.ValueMember = "Name";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fullname = textBox1.Text.Trim();
            string phone = textBox4.Text.Trim();
            string group = comboBoxGroups.Text;
            DateTime birthdate = dateTimePicker1.Value.Date;


            if (string.IsNullOrWhiteSpace(fullname) || string.IsNullOrWhiteSpace(group))
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student student = new Student
            {
                FullName = fullname,
                BirthDate = birthdate,
                GroupName = group,
                Phone = phone
            };

            Database.AddStudent(student);
            Database.UpdateGroupAmounts();
            MessageBox.Show("Студент успешно добавлен!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter) // Enter
            {
                button1.PerformClick();
                return true;
            }

            if (keyData == Keys.Escape) // Esc
            {
                button2.PerformClick();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
