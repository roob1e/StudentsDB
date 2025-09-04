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
    public partial class EditGrade : Form
    {
        private readonly Grade gradeToEdit;
        private List<Group> groups;
        private List<Student> students;
        private List<Subject> subjects;
        private List<Teacher> teachers;

        public EditGrade(Grade grade)
        {
            InitializeComponent();
            this.gradeToEdit = grade;
        }

        private void EditGrade_Load(object sender, EventArgs e)
        {
            CenterToScreen();

            // Загрузка групп
            groups = Database.GetGroups();
            comboBoxGroup.DataSource = groups;
            comboBoxGroup.DisplayMember = "Name";
            comboBoxGroup.ValueMember = "Name"; // Идентификатор по Name

            // Получаем студента
            Student student = Database.GetStudentByName(gradeToEdit.Student);
            if (student == null)
            {
                MessageBox.Show("Студент не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            comboBoxGroup.SelectedItem = groups.Find(g => g.Name == student.GroupName);

            // Загрузка студентов этой группы
            UpdateStudentList(student.GroupName);
            comboBoxStudent.SelectedItem = students.Find(s => s.Id == student.Id);

            // Загрузка предметов
            subjects = Database.GetSubjects();
            comboBoxSubject.DataSource = subjects;
            comboBoxSubject.DisplayMember = "Name";
            comboBoxSubject.ValueMember = "Id";
            Subject subject = subjects.Find(s => s.Name == gradeToEdit.Subject);
            comboBoxSubject.SelectedItem = subject;

            // Загрузка преподавателей по предмету
            UpdateTeacherList(subject.Id);
            comboBoxTeacher.SelectedItem = teachers.Find(t => t.FullName == gradeToEdit.Teacher);

            textBoxGrade.Text = gradeToEdit.Value.ToString();
        }

        private void UpdateStudentList(string groupName)
        {
            students = Database.GetStudentsByGroup(groupName);
            comboBoxStudent.DataSource = students;
            comboBoxStudent.DisplayMember = "FullName";
            comboBoxStudent.ValueMember = "Id";
        }

        private void UpdateTeacherList(int subjectId)
        {
            teachers = Database.GetTeachersBySubject(subjectId);
            comboBoxTeacher.DataSource = teachers;
            comboBoxTeacher.DisplayMember = "FullName";
            comboBoxTeacher.ValueMember = "Id";
        }

        private void comboBoxGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxGroup.SelectedItem is Group group)
                UpdateStudentList(group.Name);
        }

        private void comboBoxSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSubject.SelectedItem is Subject subject)
                UpdateTeacherList(subject.Id);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxStudent.SelectedItem == null ||
                comboBoxSubject.SelectedItem == null ||
                comboBoxTeacher.SelectedItem == null ||
                !int.TryParse(textBoxGrade.Text, out int gradeValue) ||
                gradeValue < 1 || gradeValue > 10)
            {
                MessageBox.Show("Проверьте заполнение всех полей и диапазон оценки (1–10)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var student = (Student)comboBoxStudent.SelectedItem;
            var subject = (Subject)comboBoxSubject.SelectedItem;
            var teacher = (Teacher)comboBoxTeacher.SelectedItem;

            Database.UpdateGrade(gradeToEdit.Id, student.Id, subject.Id, teacher.Id, gradeValue);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
