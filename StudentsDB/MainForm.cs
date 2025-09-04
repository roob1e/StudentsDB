using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentsDB
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void RefreshDataGrid()
        {
            dataGridViewStudents.DataSource = Database.GetStudents();
            dataGridViewGroups.DataSource = Database.GetGroups();
            dataGridViewTeachers.DataSource = Database.GetTeachers();
            dataGridViewSubjects.DataSource = Database.GetSubjects();

            dataGridViewSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSubjects.MultiSelect = false;


            // === STUDENTS ===
            var dgv = dataGridViewStudents;

            if (dgv.Columns.Contains("Id"))
            {
                dgv.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgv.Columns["Id"].Width = 50;
            }

            if (dgv.Columns.Contains("FullName"))
            {
                dgv.AutoResizeColumn(dgv.Columns["FullName"].Index, DataGridViewAutoSizeColumnMode.AllCells);
            }

            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (column.Name != "Id" && column.Name != "FullName")
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            dgv.Columns["Id"].HeaderText = "ID";
            dgv.Columns["FullName"].HeaderText = "ФИО";
            dgv.Columns["BirthDate"].HeaderText = "Дата рождения";
            dgv.Columns["GroupName"].HeaderText = "Группа";
            dgv.Columns["Phone"].HeaderText = "Телефон";
            dgv.Columns["Age"].HeaderText = "Возраст";

            dgv.ReadOnly = true;

            // === GROUPS ===
            var dgvG = dataGridViewGroups;

            dgvG.AutoResizeColumns();
            if (dgvG.Columns.Contains("Name"))
            {
                dgvG.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvG.Columns["Name"].Width = 50;
            }

            foreach (DataGridViewColumn column in dgvG.Columns)
            {
                if (column.Name != "Name")
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            dgvG.Columns["Name"].HeaderText = "Группа";
            dgvG.Columns["Amount"].HeaderText = "Количество учащихся";
            dgvG.Columns["GPA"].HeaderText = "Средний балл";

            dgvG.ReadOnly = true;

            // === TEACHERS ===
            var dgvT = dataGridViewTeachers;

            if (dgvT.Columns.Contains("Id"))
            {
                dgvT.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvT.Columns["Id"].Width = 50;
            }

            if (dgvT.Columns.Contains("FullName"))
            {
                dgvT.AutoResizeColumn(dgvT.Columns["FullName"].Index, DataGridViewAutoSizeColumnMode.AllCells);
            }

            foreach (DataGridViewColumn column in dgvT.Columns)
            {
                if (column.Name != "Id")
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            dgvT.Columns["Id"].HeaderText = "ID";
            dgvT.Columns["FullName"].HeaderText = "ФИО";

            dgvT.ReadOnly = true;

            // === SUBJECTS === 
            dataGridViewSubjects.DataSource = Database.GetSubjectWithTeachers();

            // Настройка ширины столбцов
            dataGridViewSubjects.Columns["SubjectId"].Width = 60;
            dataGridViewSubjects.Columns["SubjectId"].HeaderText = "ID";
            dataGridViewSubjects.Columns["SubjectName"].HeaderText = "Предмет";
            dataGridViewSubjects.Columns["Teachers"].HeaderText = "Преподаватели";

            dataGridViewSubjects.Columns["SubjectName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewSubjects.Columns["Teachers"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dataGridViewSubjects.ReadOnly = true;

            // === GRADES ===
            using (var conn = new SQLiteConnection("Data Source=students.db"))
            {
                conn.Open();

                string query = @"
            SELECT 
                g.id AS ID,
                s.fullname AS Студент,
                sub.name AS Предмет,
                t.fullname AS Преподаватель,
                g.grade AS Оценка
            FROM final_grades g
            JOIN students s ON g.student_id = s.id
            JOIN subjects sub ON g.subject_id = sub.id
            JOIN teachers t ON g.teacher_id = t.id
        ";

                var table = new DataTable();

                using (var adapter = new SQLiteDataAdapter(query, conn))
                {
                    adapter.Fill(table);
                }

                dataGridViewGrades.DataSource = null;
                dataGridViewGrades.DataSource = table;

                // Настройка колонок
                foreach (DataGridViewColumn col in dataGridViewGrades.Columns)
                {
                    if (col.Name == "Студент" || col.Name == "Преподаватель")
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    else
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                // Установка фиксированной ширины для ID
                if (dataGridViewGrades.Columns["ID"] != null)
                {
                    dataGridViewGrades.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dataGridViewGrades.Columns["ID"].Width = 60;
                }
                dataGridViewGrades.ReadOnly = true;
                dataGridViewGrades.Refresh();
            }
        }


        private void dataGridViewStudents_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridViewStudents.Rows[e.RowIndex];
                var student = new Student
                {
                    Id = Convert.ToInt32(row.Cells["Id"].Value),
                    FullName = row.Cells["FullName"].Value.ToString(),
                    BirthDate = DateTime.Parse(row.Cells["BirthDate"].Value.ToString()),
                    GroupName = row.Cells["GroupName"].Value.ToString(),
                    Phone = row.Cells["Phone"].Value?.ToString() ?? ""
                };

                Database.UpdateStudent(student);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Show();
            this.CenterToScreen();
            RefreshDataGrid();
            Database.PromoteOrGraduateStudents();

            dataGridViewStudents.Columns["Id"].ReadOnly = true;
            dataGridViewStudents.Columns["FullName"].ReadOnly = true;

            dataGridViewGroups.Columns["Name"].ReadOnly = true;
            dataGridViewGroups.Columns["Amount"].ReadOnly = true;

            dataGridViewTeachers.Columns["Id"].ReadOnly = true;

            dataGridViewStudents.CellValueChanged += dataGridViewStudents_CellValueChanged;
            dataGridViewStudents.UserAddedRow += (s, ev) => { /* опционально */ };
            dataGridViewStudents.CellEndEdit += (s, ev) => dataGridViewStudents.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F)) // Ctrl + F
            {
                Search();
                return true;
            }

            if (keyData == (Keys.Control | Keys.N)) // Ctrl + N
            {
                AddRecord();
                return true;
            }

            if (keyData == Keys.Delete) // Del
            {
                DeleteRecord();
                return true;
            }

            if (keyData == Keys.F5) // F5
            {
                Refresh();
                return true;
            }

            if (keyData == Keys.F1) // F1
            {
                Help_();
                return true;
            }

            if (keyData == (Keys.Alt | Keys.F4)) // Alt + F4
            {
                Exit();
                return true;
            }

            if (keyData == (Keys.Control | Keys.E))
            {
                EditRecord();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void обновитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Refresh();
        }

        private void удалитьЗаписьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteRecord();
        }

        private void поискПоГруппеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Search();
        }

        private void добавитьЗаписьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddRecord();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Exit();
        }

        private void AddRecord()
        {
            string currentTab = tabControl1.SelectedTab.Text;

            if (currentTab == "Студенты")
            {
                var newForm = new AddStudent();
                if (newForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid();
                }

            }
            else if (currentTab == "Группы")
            {
                var newForm = new AddGroup();
                if (newForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid();
                }

            }
            else if (currentTab == "Преподаватели")
            {
                var newForm = new AddTeacher();
                if (newForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid();
                }
            }
            else if (currentTab == "Предметы")
            {
                var newForm = new AddSubject();
                if (newForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid();
                }
            }
            else if (currentTab == "Успеваемость")
            {
                var newForm = new AddGrade();
                if (newForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid();
                }
            }
        }

        private void DeleteRecord()
        {
            string currentTab = tabControl1.SelectedTab.Text;

            if (currentTab == "Студенты")
            {
                if (dataGridViewStudents.SelectedRows.Count > 0)
                {
                    int id = (int)dataGridViewStudents.SelectedRows[0].Cells["Id"].Value;
                    Database.DeleteStudent(id);
                    RefreshDataGrid();
                    Database.UpdateGroupAmounts();
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (currentTab == "Группы")
            {
                if (dataGridViewGroups.SelectedRows.Count > 0)
                {
                    string group_name = (string)dataGridViewGroups.SelectedRows[0].Cells["Name"].Value;
                    Database.DeleteGroup(group_name);
                    RefreshDataGrid();
                    Database.UpdateGroupAmounts();
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (currentTab == "Преподаватели")
            {
                if (dataGridViewTeachers.SelectedRows.Count >= 0)
                {
                    int id = (int)dataGridViewTeachers.SelectedRows[0].Cells["Id"].Value;
                    Database.DeleteTeacher(id);
                    RefreshDataGrid();
                    Database.UpdateGroupAmounts();
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (currentTab == "Предметы")
            {
                if (dataGridViewSubjects.SelectedRows.Count > 0)
                {
                    var row = dataGridViewSubjects.SelectedRows[0];
                    int id = Convert.ToInt32(row.Cells["SubjectId"].Value);

                    Database.DeleteSubject(id);
                    RefreshDataGrid();
                }
                else
                {
                    MessageBox.Show("Выберите строку для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else if (currentTab == "Оценки")
            {
                if (dataGridViewGrades.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите запись для удаления.");
                    return;
                }

                var row = dataGridViewGrades.SelectedRows[0];
                int gradeId = Convert.ToInt32(row.Cells["ID"].Value);

                var confirm = MessageBox.Show("Вы уверены, что хотите удалить эту оценку?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    Database.DeleteGrade(gradeId);
                    RefreshDataGrid();
                }
            }
        }

        private void EditRecord()
        {
            string currentTab = tabControl1.SelectedTab.Text;

            if (currentTab == "Студенты")
            {
                if (dataGridViewStudents.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите студента для редактирования.");
                    return;
                }

                var row = dataGridViewStudents.SelectedRows[0];
                var student = new Student
                {
                    Id = Convert.ToInt32(row.Cells["Id"].Value),
                    FullName = row.Cells["FullName"].Value.ToString(),
                    BirthDate = DateTime.Parse(row.Cells["BirthDate"].Value.ToString()),
                    GroupName = row.Cells["GroupName"].Value.ToString(),
                    Phone = row.Cells["Phone"].Value?.ToString() ?? ""
                };

                var form = new EditStudent(student);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid();
                }
            }
            else if (currentTab == "Преподаватели")
            {
                if (dataGridViewTeachers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите преподавателя для редактирования.");
                    return;
                }

                var row = dataGridViewTeachers.SelectedRows[0];
                var teacher = new Teacher
                {
                    Id = Convert.ToInt32(row.Cells["id"].Value),
                    FullName = row.Cells["fullname"].Value.ToString()
                };

                var form = new EditTeacher(teacher);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid();
                }
            }
            else if (currentTab == "Предметы")
            {
                if (dataGridViewSubjects.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите предмет для редактирования.");
                    return;
                }

                var row = dataGridViewSubjects.SelectedRows[0];

                var subject = new Subject
                {
                    Id = Convert.ToInt32(row.Cells["SubjectId"].Value),
                    Name = row.Cells["SubjectName"].Value.ToString()
                };

                var teacherStr = row.Cells["teachers"].Value?.ToString() ?? "";
                var teacherNames = teacherStr.Split(',')
                    .Select(t => t.Trim())
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .ToList();

                var form = new EditSubject(subject, teacherNames);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid();
                }
            }
            else if (currentTab == "Успеваемость")
            {
                if (dataGridViewGrades.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите запись для редактирования.");
                    return;
                }

                var row = dataGridViewGrades.SelectedRows[0];

                var grade = new Grade
                {
                    Id = Convert.ToInt32(row.Cells["ID"].Value),
                    Student = row.Cells["Студент"].Value.ToString(),
                    Subject = row.Cells["Предмет"].Value.ToString(),
                    Teacher = row.Cells["Преподаватель"].Value.ToString(),
                    Value = Convert.ToInt32(row.Cells["Оценка"].Value)
                };

                var form = new EditGrade(grade);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid();
                }
            }
        }


        private new void Refresh()
        {
            RefreshDataGrid();
            Database.UpdateGroupAmounts();
        }

        private void Search()
        {
            var newForm = new SearchForm();
            newForm.ShowDialog();
        }

        private void Exit()
        {
            Close();
            Application.Exit();
        }

        private void справкаToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void изменитьЗаписьCtrlEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditRecord();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTab = tabControl1.SelectedTab.Text;

            if (selectedTab == "Группы")
            {
                изменитьЗаписьCtrlEToolStripMenuItem.Enabled = false;
                toolStripButton3.Enabled = false;
                toolStripTextBox1.Enabled = false;
            } 
            else
            {
                изменитьЗаписьCtrlEToolStripMenuItem.Enabled = true;
                toolStripButton3.Enabled = true;
                toolStripTextBox1.Enabled = true;
            }
        }

        private void сменитьПарольToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var newForm = new EditPassword();
            newForm.ShowDialog();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            AddRecord();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            DeleteRecord();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            EditRecord();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Refresh();
        }

        private void toolStripTextBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = toolStripTextBox1.Text.Trim();

            HighlightMatchingRows(dataGridViewStudents, searchText, "FullName");
            HighlightMatchingRows(dataGridViewTeachers, searchText, "FullName");
            HighlightMatchingRows(dataGridViewGrades, searchText, "Студент");
            HighlightMatchingRows(dataGridViewSubjects, searchText, "SubjectName");
        }

        private void HighlightMatchingRows(DataGridView dgv, string searchText, string columnName)
        {
            bool resetHighlight = string.IsNullOrEmpty(searchText);
            bool firstMatchFound = false;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                if (resetHighlight)
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
                else
                {
                    var cellValue = row.Cells[columnName].Value?.ToString();
                    bool isMatch = !string.IsNullOrEmpty(cellValue) &&
                                   cellValue.ToLower().Contains(searchText.ToLower());

                    row.DefaultCellStyle.BackColor = isMatch ? Color.Yellow : Color.White;

                    // автоскролл к первой найденной строке
                    if (isMatch && !firstMatchFound)
                    {
                        dgv.FirstDisplayedScrollingRowIndex = row.Index;
                        firstMatchFound = true;
                    }
                }
            }
        }



        private void ExportCurrentTable()
        {
            string folderPath = SelectDirectory();
            if (string.IsNullOrEmpty(folderPath)) return;

            string filePath = Path.Combine(folderPath, $"{tabControl1.SelectedTab.Text}_{DateTime.Now:yyyy.MM.dd}.xlsx");

            ExcelPackage.License.SetNonCommercialPersonal("StudentsDB Exporter");
            using (var package = new ExcelPackage())
            {
                var dgv = GetCurrentDataGridView();
                if (dgv == null) return;

                var worksheet = package.Workbook.Worksheets.Add("Export");
                ExportDataGridViewToWorksheet(dgv, worksheet);

                package.SaveAs(new FileInfo(filePath));
            }

            MessageBox.Show("Экспорт текущей таблицы завершён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private DataGridView GetCurrentDataGridView()
        {
            // Пример: предполагается что на каждой вкладке TabPage есть только один DataGridView
            var selectedTab = tabControl1.SelectedTab;
            return selectedTab?.Controls.OfType<DataGridView>().FirstOrDefault();
        }

        private void ExportDataGridViewToWorksheet(DataGridView dgv, ExcelWorksheet worksheet)
        {
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                worksheet.Cells[1, i + 1].Value = dgv.Columns[i].HeaderText;
            }

            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    worksheet.Cells[i + 2, j + 1].Value = dgv.Rows[i].Cells[j].Value?.ToString();
                }
            }

            worksheet.Cells.AutoFitColumns();
        }

        private void ExportEntireDatabase()
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel файлы (*.xlsx)|*.xlsx";
                sfd.FileName = $"База данных от {DateTime.Now:yyyy.MM.dd}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.License.SetNonCommercialPersonal("StudentsDB Exporter");
                    using (var package = new ExcelPackage())
                    {
                        foreach (TabPage tab in tabControl1.TabPages)
                        {
                            var dgv = tab.Controls.OfType<DataGridView>().FirstOrDefault();
                            if (dgv == null) continue;

                            var worksheet = package.Workbook.Worksheets.Add(tab.Text);
                            ExportDataGridViewToWorksheet(dgv, worksheet);
                        }

                        package.SaveAs(new FileInfo(sfd.FileName));
                    }
                    MessageBox.Show("Экспорт всей базы завершён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private string SelectDirectory()
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    return folderDialog.SelectedPath;
                }
            }
            return null;
        }

        private void экспортВExcelТаблицаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportCurrentTable();
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            ExportCurrentTable();
        }

        private void экспортиВExcelБДToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportEntireDatabase();
        }

        private void расширенныйПоискToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var newForm = new FilterSortForm();
            newForm.ShowDialog();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var newForm = new About();
            newForm.ShowDialog();
        }

        private void помощьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Help_();
        }

        private void Help_()
        {
            string helpFilePath = Path.Combine(Application.StartupPath, "help.chm");

            if (File.Exists(helpFilePath))
            {
                Help.ShowHelp(this, helpFilePath);
            }
            else
            {
                MessageBox.Show("Файл справки не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            Help_();
        }
    }
}