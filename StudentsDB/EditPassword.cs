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
    public partial class EditPassword : Form
    {
        public EditPassword()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string old = textBox1.Text.Trim();
            string newPass = textBox2.Text.Trim();

            if (old != Database.GetPassword())
            {
                MessageBox.Show("Неверный текущий пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Database.SetPassword(newPass);
            MessageBox.Show("Пароль успешно изменён.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void EditPassword_Load(object sender, EventArgs e)
        {
            CenterToScreen();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter) // Enter
            {
                button1.PerformClick();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
