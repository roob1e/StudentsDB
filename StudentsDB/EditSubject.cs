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
    public partial class EditSubject : Form
    {
        private readonly Subject _subject;
        private readonly List<string> _currentTeachers;

        public EditSubject(Subject subject, List<string> currentTeachers)
        {
            InitializeComponent();
            _subject = subject;
            _currentTeachers = currentTeachers;
        }

        private void EditSubject_Load(object sender, EventArgs e)
        {
            CenterToScreen();

            textBox1.Text = _subject.Name;

            var allTeachers = Database.GetTeachers();
            foreach (var teacher in allTeachers)
            {
                int index = checkedListBox1.Items.Add(teacher.FullName);
                if (_currentTeachers.Contains(teacher.FullName))
                {
                    checkedListBox1.SetItemChecked(index, true);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _subject.Name = textBox1.Text.Trim();
            var selectedTeachers = checkedListBox1.CheckedItems
                .Cast<string>()
                .ToList();

            Database.UpdateSubject(_subject, selectedTeachers);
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
