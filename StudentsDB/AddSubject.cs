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
    public partial class AddSubject : Form
    {
        public AddSubject()
        {
            InitializeComponent();
        }

        private void LoadTeachers()
        {
            var teachers = Database.GetTeachers();
            checkedListBox1.Items.Clear();
            foreach (var teacher in teachers)
            {
                checkedListBox1.Items.Add(teacher, false);
            }
        }

        private void AddSubject_Load(object sender, EventArgs e)
        {
            CenterToScreen();
            LoadTeachers();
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

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название предмета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int subjectId = Database.AddSubject(name);

            foreach (var item in checkedListBox1.CheckedItems)
            {
                if (item is Teacher teacher)
                {
                    Database.AssignSubjectToTeacher(teacher.Id, subjectId);
                }
            }

            MessageBox.Show("Предмет успешно добавлен.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
