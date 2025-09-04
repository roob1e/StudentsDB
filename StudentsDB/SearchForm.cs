using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StudentsDB
{
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
        }

        private void SearchForm_Load(object sender, EventArgs e)
        {
            var groups = Database.GetGroups();
            progressBar1.Value = 0;
            comboBox1.DataSource = groups;
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "Name";
            CenterToScreen();

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (column.Name != "FullName")
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            progressBar1.Show();
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh();

            string selected_group = comboBox1.SelectedValue.ToString();
            var students = Database.GetStudents()
                       .Where(s => s.GroupName == selected_group)
                       .ToList();
            progressBar1.Maximum = students.Count;

            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("BirthDate", typeof(DateTime));
            table.Columns.Add("Age", typeof(int));
            table.Columns.Add("GroupName", typeof(string));
            table.Columns.Add("Phone", typeof(string));

            await Task.Run(() =>
            {
                for (int i = 0; i < students.Count; i++)
                {
                    var s = students[i];
                    Invoke((MethodInvoker)(() =>
                    {
                        table.Rows.Add(s.Id, s.FullName, s.BirthDate, s.Age, s.GroupName, s.Phone);
                        progressBar1.Value = i + 1;
                    }));

                    Thread.Sleep(5);
                }
            });
            progressBar1.Hide();

            dataGridView1.DataSource = table;

            dataGridView1.Columns["Id"].HeaderText = "ID";
            dataGridView1.Columns["FullName"].HeaderText = "ФИО";
            dataGridView1.Columns["BirthDate"].HeaderText = "Дата рождения";
            dataGridView1.Columns["Age"].HeaderText = "Возраст";
            dataGridView1.Columns["GroupName"].HeaderText = "Группа";
            dataGridView1.Columns["Phone"].HeaderText = "Телефон";

            dataGridView1.AllowUserToAddRows = false;
            AdjustStudentGridColumns(dataGridView1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AdjustStudentGridColumns(DataGridView grid)
        {
            grid.AutoResizeColumn(
                grid.Columns["FullName"].Index,
                DataGridViewAutoSizeColumnMode.AllCells);

            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Name != "FullName")
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) // Esc
            {
                button2.PerformClick();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
