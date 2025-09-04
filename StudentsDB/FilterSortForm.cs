using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text;
using System.Windows.Forms;
using OfficeOpenXml;

namespace StudentsDB
{
    public partial class FilterSortForm : Form
    {
        public FilterSortForm()
        {
            ExcelPackage.License.SetNonCommercialPersonal("StudentsDB Exporter");
            InitializeComponent();
            InitializeEvents();
            LoadGroups();
            LoadSubjects();
            LoadTeachers();
            InitSortCombos();
        }

        private void InitializeEvents()
        {
            button1.Click += (s, e) => ExecuteSafe(button1, ApplyFilters);
            button2.Click += (s, e) => ExecuteSafe(button2, ClearFilters);
            button3.Click += (s, e) => ExecuteSafe(button3, ExportToExcel);
            cmbTables.SelectedIndexChanged += (s, e) => UpdateTableSelection();
            chkUseGrade.CheckedChanged += (s, e) => ToggleGradeFields();
            chkUseDate.CheckedChanged += (s, e) => ToggleDateFields();
        }

        private void ExecuteSafe(Button btn, Action action)
        {
            btn.Enabled = false;
            try { action(); }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btn.Enabled = true; }
        }

        private void InitSortCombos()
        {
            cmbSortField.Items.Clear();
            if (cmbTables.Text == "Студенты")
                cmbSortField.Items.AddRange(new[] { "ФИО", "Дата рождения", "Возраст", "Группа" });
            else
                cmbSortField.Items.AddRange(new[] { "ФИО", "Группа", "Предмет", "Преподаватель", "Оценка" });

            cmbSortField.SelectedIndex = 0;
            cmbSortDirection.Items.Clear();
            cmbSortDirection.Items.AddRange(new[] { "По возрастанию", "По убыванию" });
            cmbSortDirection.SelectedIndex = 0;
        }

        private void UpdateTableSelection()
        {
            bool isStudents = cmbTables.Text == "Студенты";
            groupBox1.Enabled = isStudents;
            panel2.Enabled = !isStudents;
            InitSortCombos();
        }

        private void LoadGroups()
        {
            cmbGroup.Items.Clear();
            using (var conn = new SQLiteConnection("Data Source=students.db;Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT DISTINCT group_name FROM students ORDER BY group_name", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        cmbGroup.Items.Add(reader.GetString(0));
                }
            }
        }

        private void LoadSubjects()
        {
            cmbSubject.Items.Clear();
            using (var conn = new SQLiteConnection("Data Source=students.db;Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT name FROM subjects ORDER BY name", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        cmbSubject.Items.Add(reader.GetString(0));
                }
            }
        }

        private void LoadTeachers()
        {
            cmbTeacher.Items.Clear();
            using (var conn = new SQLiteConnection("Data Source=students.db;Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT fullname FROM teachers ORDER BY fullname", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        cmbTeacher.Items.Add(reader.GetString(0));
                }
            }
        }

        private FilterSortParams CollectParametersStudents()
        {
            var param = new FilterSortParams();
            string[] fieldMap = { "fullname", "birthdate", "age", "group_name" };
            param.SortColumn = fieldMap[cmbSortField.SelectedIndex];
            param.SortDirection = cmbSortDirection.SelectedIndex == 0 ? "ASC" : "DESC";

            if (!string.IsNullOrWhiteSpace(txtName.Text))
                param.Filters["fullname"] = txtName.Text;
            if (!string.IsNullOrWhiteSpace(cmbGroup.Text))
                param.Filters["group_name"] = cmbGroup.Text;
            if (chkUseDate.Checked)
            {
                param.Filters["birthdateFrom"] = dtBirthFrom.Value.Date;
                param.Filters["birthdateTo"] = dtBirthTo.Value.Date;
            }

            if (param.Filters.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один параметр фильтрации.");
                return null;
            }
            return param;
        }

        private FilterSortParams CollectParametersGrades()
        {
            var param = new FilterSortParams();
            string[] fieldMap = { "s.fullname", "s.group_name", "sub.name", "t.fullname", "fg.grade" };
            param.SortColumn = fieldMap[cmbSortField.SelectedIndex];
            param.SortDirection = cmbSortDirection.SelectedIndex == 0 ? "ASC" : "DESC";

            if (!string.IsNullOrWhiteSpace(txtName.Text))
                param.Filters["fullname"] = txtName.Text;
            if (!string.IsNullOrWhiteSpace(cmbGroup.Text))
                param.Filters["group_name"] = cmbGroup.Text;
            if (!string.IsNullOrWhiteSpace(cmbSubject.Text))
                param.Filters["subject_name"] = cmbSubject.Text;
            if (!string.IsNullOrWhiteSpace(cmbTeacher.Text))
                param.Filters["teacher_name"] = cmbTeacher.Text;
            if (chkUseGrade.Checked)
            {
                param.Filters["gradeFrom"] = (int)numGradeFrom.Value;
                param.Filters["gradeTo"] = (int)numGradeTo.Value;
            }

            if (param.Filters.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один параметр фильтрации.");
                return null;
            }
            return param;
        }

        private (string, Dictionary<string, object>) BuildSqlStudents(FilterSortParams p)
        {
            var sb = new StringBuilder("SELECT id, fullname, age, group_name, phone, birthdate FROM students WHERE 1=1 ");
            var sqlParams = new Dictionary<string, object>();

            if (p.Filters.ContainsKey("fullname"))
            {
                sb.Append("AND fullname LIKE @fullname ");
                sqlParams["@fullname"] = "%" + p.Filters["fullname"] + "%";
            }
            if (p.Filters.ContainsKey("birthdateFrom"))
            {
                sb.Append("AND DATE(birthdate) >= DATE(@birthdateFrom) ");
                sqlParams["@birthdateFrom"] = ((DateTime)p.Filters["birthdateFrom"]).ToString("yyyy-MM-dd");
            }
            if (p.Filters.ContainsKey("birthdateTo"))
            {
                sb.Append("AND DATE(birthdate) <= DATE(@birthdateTo) ");
                sqlParams["@birthdateTo"] = ((DateTime)p.Filters["birthdateTo"]).ToString("yyyy-MM-dd");
            }
            if (p.Filters.ContainsKey("group_name"))
            {
                sb.Append("AND group_name = @group_name ");
                sqlParams["@group_name"] = p.Filters["group_name"];
            }

            sb.Append($"ORDER BY {p.SortColumn} {p.SortDirection}");
            return (sb.ToString(), sqlParams);
        }

        private (string, Dictionary<string, object>) BuildSqlGrades(FilterSortParams p)
        {
            var sb = new StringBuilder(@"
        SELECT fg.id, s.fullname, s.group_name, sub.name AS subject_name, t.fullname AS teacher_name, fg.grade
        FROM final_grades fg
        JOIN students s ON fg.student_id = s.id
        JOIN subjects sub ON fg.subject_id = sub.id
        JOIN teachers t ON fg.teacher_id = t.id
        WHERE 1=1 ");
            var sqlParams = new Dictionary<string, object>();

            if (p.Filters.ContainsKey("fullname"))
            {
                sb.Append("AND s.fullname LIKE @fullname ");
                sqlParams["@fullname"] = "%" + p.Filters["fullname"] + "%";
            }
            if (p.Filters.ContainsKey("group_name"))
            {
                sb.Append("AND s.group_name = @group ");
                sqlParams["@group"] = p.Filters["group_name"];
            }
            if (p.Filters.ContainsKey("subject_name"))
            {
                sb.Append("AND sub.name = @subject ");
                sqlParams["@subject"] = p.Filters["subject_name"];
            }
            if (p.Filters.ContainsKey("teacher_name"))
            {
                sb.Append("AND t.fullname = @teacher ");
                sqlParams["@teacher"] = p.Filters["teacher_name"];
            }
            if (p.Filters.ContainsKey("gradeFrom"))
            {
                sb.Append("AND fg.grade >= @gradeFrom ");
                sqlParams["@gradeFrom"] = p.Filters["gradeFrom"];
            }
            if (p.Filters.ContainsKey("gradeTo"))
            {
                sb.Append("AND fg.grade <= @gradeTo ");
                sqlParams["@gradeTo"] = p.Filters["gradeTo"];
            }

            sb.Append($"ORDER BY {p.SortColumn} {p.SortDirection}");
            return (sb.ToString(), sqlParams);
        }

        private void ExecuteAndDisplay(string sql, Dictionary<string, object> sqlParams)
        {
            using (var conn = new SQLiteConnection("Data Source=students.db;Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    foreach (var pair in sqlParams)
                        cmd.Parameters.AddWithValue(pair.Key, pair.Value);

                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        var table = new DataTable();
                        adapter.Fill(table);
                        dgvResults.DataSource = table;

                        if (cmbTables.Text == "Студенты")
                        {
                            dgvResults.Columns["id"].HeaderText = "ID";
                            dgvResults.Columns["fullname"].HeaderText = "ФИО";
                            dgvResults.Columns["age"].HeaderText = "Возраст";
                            dgvResults.Columns["group_name"].HeaderText = "Группа";
                            dgvResults.Columns["phone"].HeaderText = "Телефон";
                            dgvResults.Columns["birthdate"].HeaderText = "Дата рождения";
                        }
                        else
                        {
                            dgvResults.Columns["id"].HeaderText = "ID";
                            dgvResults.Columns["fullname"].HeaderText = "ФИО";
                            dgvResults.Columns["group_name"].HeaderText = "Группа";
                            dgvResults.Columns["subject_name"].HeaderText = "Предмет";
                            dgvResults.Columns["teacher_name"].HeaderText = "Преподаватель";
                            dgvResults.Columns["grade"].HeaderText = "Оценка";
                        }

                        dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dgvResults.Columns["fullname"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    }
                }
            }
        }

        private void ApplyFilters()
        {
            if (cmbTables.Text == "Студенты")
            {
                var p = CollectParametersStudents();
                if (p == null) return;
                var (sql, sqlParams) = BuildSqlStudents(p);
                ExecuteAndDisplay(sql, sqlParams);
            }
            else if (cmbTables.Text == "Успеваемость")
            {
                var p = CollectParametersGrades();
                if (p == null) return;
                var (sql, sqlParams) = BuildSqlGrades(p);
                ExecuteAndDisplay(sql, sqlParams);
            }
        }

        private void ClearFilters()
        {
            txtName.Text = "";
            cmbGroup.SelectedIndex = -1;
            cmbSubject.SelectedIndex = -1;
            cmbTeacher.SelectedIndex = -1;
            chkUseDate.Checked = false;
            chkUseGrade.Checked = false;
            numGradeFrom.Value = 1;
            numGradeTo.Value = 10;
        }

        private void ExportToExcel()
        {
            if (dgvResults.DataSource == null)
            {
                MessageBox.Show("Нет данных для экспорта.");
                return;
            }

            using (var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var package = new ExcelPackage())
                    {
                        var ws = package.Workbook.Worksheets.Add("Export");

                        for (int i = 0; i < dgvResults.Columns.Count; i++)
                            ws.Cells[1, i + 1].Value = dgvResults.Columns[i].HeaderText;

                        for (int i = 0; i < dgvResults.Rows.Count; i++)
                            for (int j = 0; j < dgvResults.Columns.Count; j++)
                                ws.Cells[i + 2, j + 1].Value = dgvResults.Rows[i].Cells[j].Value;

                        File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());
                    }
                }
            }
        }

        private void ToggleGradeFields()
        {
            numGradeFrom.Enabled = numGradeTo.Enabled = chkUseGrade.Checked;
        }

        private void ToggleDateFields()
        {
            dtBirthFrom.Enabled = dtBirthTo.Enabled = chkUseDate.Checked;
        }

        private void FilterSortForm_Load(object sender, EventArgs e)
        {
            CenterToScreen();
            dtBirthFrom.Enabled = dtBirthTo.Enabled = false;
            panel2.Enabled = false;
            numGradeFrom.Enabled = numGradeTo.Enabled = false;
            cmbTables.SelectedIndex = 0;
            numGradeFrom.Value = 1;
            numGradeTo.Value = 10;
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}