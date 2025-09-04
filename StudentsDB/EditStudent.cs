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
    public partial class EditStudent : Form
    {
        private readonly Student _student;

        public EditStudent(Student student)
        {
            InitializeComponent();
            _student = student;
        }

        private void EditStudent_Load(object sender, EventArgs e)
        {
            CenterToScreen();

            textBox1.Text = _student.FullName;
            textBox4.Text = _student.Phone;
            dateTimePicker1.Value = _student.BirthDate;

            var groups = Database.GetGroups();
            comboBoxGroups.DataSource = groups;
            comboBoxGroups.DisplayMember = "Name";
            comboBoxGroups.ValueMember = "Name";
            comboBoxGroups.SelectedValue = _student.GroupName;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _student.FullName = textBox1.Text.Trim();
            _student.Phone = textBox4.Text.Trim();
            _student.BirthDate = dateTimePicker1.Value;
            _student.GroupName = comboBoxGroups.SelectedValue.ToString();

            Database.UpdateStudent(_student);
            Database.UpdateGroupAmounts();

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
