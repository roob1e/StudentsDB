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
    public partial class EditTeacher : Form
    {
        private readonly Teacher _teacher;

        public EditTeacher(Teacher teacher)
        {
            InitializeComponent();
            _teacher = teacher;
        }

        private void EditTeacher_Load(object sender, EventArgs e)
        {
            textBox1.Text = _teacher.FullName;
            CenterToScreen();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fullname = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(fullname) )
            {
                MessageBox.Show("Введите ФИО преподавателя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _teacher.FullName = fullname;
            Database.UpdateTeacher(_teacher);

            DialogResult = DialogResult.OK;
            Close();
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