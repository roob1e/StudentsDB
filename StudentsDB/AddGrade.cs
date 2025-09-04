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
    public partial class AddGrade : Form
    {
        private List<Group> groups;
        private List<Student> students;
        private List<Subject> subjects;
        private List<Teacher> teachers;

        public AddGrade()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxGroup.SelectedIndex < 0) return;

            string selectedGroup = comboBoxGroup.SelectedValue.ToString();
            students = Database.GetStudentsByGroup(selectedGroup);

            comboBoxStudent.DataSource = students;
            comboBoxStudent.DisplayMember = "FullName";
            comboBoxStudent.ValueMember = "Id";
            comboBoxStudent.SelectedIndex = -1;

            subjects = Database.GetSubjects();
            comboBoxSubject.DataSource = subjects;
            comboBoxSubject.DisplayMember = "Name";
            comboBoxSubject.ValueMember = "Id";
            comboBoxSubject.SelectedIndex = -1;

            comboBoxTeacher.DataSource = null;
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSubject.SelectedIndex < 0) return;

            int subjectId = ((Subject)comboBoxSubject.SelectedItem).Id;
            teachers = Database.GetTeachersBySubject(subjectId);

            comboBoxTeacher.DataSource = teachers;
            comboBoxTeacher.DisplayMember = "FullName";
            comboBoxTeacher.ValueMember = "Id";
            comboBoxTeacher.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxStudent.SelectedItem == null ||
                comboBoxSubject.SelectedItem == null ||
                comboBoxTeacher.SelectedItem == null ||
                string.IsNullOrWhiteSpace(textBoxGrade.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(textBoxGrade.Text.Trim(), out int grade) || grade < 1 || grade > 10)
            {
                MessageBox.Show("Введите корректную оценку от 1 до 10", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var student = (Student)comboBoxStudent.SelectedItem;
            var subject = (Subject)comboBoxSubject.SelectedItem;
            var teacher = (Teacher)comboBoxTeacher.SelectedItem;

            Database.AddGrade(student.Id, subject.Id, teacher.Id, grade);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void AddGrade_Load(object sender, EventArgs e)
        {
            CenterToScreen();

            groups = Database.GetGroups();
            comboBoxGroup.DataSource = groups;
            comboBoxGroup.DisplayMember = "Name";
            comboBoxGroup.ValueMember = "Name"; // Используем имя группы
            comboBoxGroup.SelectedIndex = -1;

            comboBoxStudent.DataSource = null;
            comboBoxSubject.DataSource = null;
            comboBoxTeacher.DataSource = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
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
