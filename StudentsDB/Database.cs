using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace StudentsDB
{
    public static class Database
    {
        private const string connectionString = "Data Source=students.db";

        static Database()
        {
            EnsureSecurityTable();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var sql = @"
                    CREATE TABLE IF NOT EXISTS students (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        fullname TEXT NOT NULL,              
                        age INTEGER NOT NULL,
                        group_name TEXT NOT NULL,
                        phone TEXT,
                        birthdate TEXT NOT NULL
                );";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                sql = @"
                    CREATE TABLE IF NOT EXISTS groups (
                        name TEXT PRIMARY KEY,
                        amount INTEGER NOT NULL,
                        gpa FLOAT NOT NULL
                );";

                using (var cmd = new SQLiteCommand(sql,conn))
                {
                    cmd.ExecuteNonQuery();
                }

                sql = @"
                    CREATE TABLE IF NOT EXISTS teachers (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        fullname TEXT NOT NULL         
                );";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                sql = @"
                    CREATE TABLE IF NOT EXISTS subjects (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        name TEXT NOT NULL         
                );";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                sql = @"
                    CREATE TABLE IF NOT EXISTS teacher_subject (
                        teacher_id INTEGER NOT NULL,
                        subject_id INTEGER NOT NULL,
                        PRIMARY KEY (teacher_id, subject_id),
                        FOREIGN KEY (teacher_id) REFERENCES teachers(id),
                        FOREIGN KEY (subject_id) REFERENCES subjects(id) ON DELETE CASCADE        
                );";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                var metaSql = @"
                CREATE TABLE IF NOT EXISTS meta (
                    key TEXT PRIMARY KEY,
                    value TEXT
                );";

                using (var cmd = new SQLiteCommand(metaSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                sql = @"
                CREATE TABLE IF NOT EXISTS final_grades (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    student_id INTEGER NOT NULL,
                    subject_id INTEGER NOT NULL,
                    teacher_id INTEGER NOT NULL,
                    grade INTEGER NOT NULL CHECK (grade >= 1 AND grade <= 10),
                    FOREIGN KEY(student_id) REFERENCES students(id),
                    FOREIGN KEY(subject_id) REFERENCES subjects(id),
                    FOREIGN KEY(teacher_id) REFERENCES teachers(id)
                );";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // === STUDENT ===
        public static void AddStudent(Student student)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
            INSERT INTO students (fullname, birthdate, age, group_name, phone) 
            VALUES (@fullname, @birthdate, @age, @group_name, @phone)", conn);

                cmd.Parameters.AddWithValue("@fullname", student.FullName);
                cmd.Parameters.AddWithValue("@birthdate", student.BirthDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@age", CalculateAge(student.BirthDate));
                cmd.Parameters.AddWithValue("@group_name", student.GroupName);
                cmd.Parameters.AddWithValue("@phone", student.Phone);

                cmd.ExecuteNonQuery();
            }
        }

        public static List<Student> GetStudents()
        {
            var students = new List<Student>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM students", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            Id = reader.GetInt32(0),                         
                            FullName = reader.GetString(1),                  
                            GroupName = reader.GetString(3),                 
                            Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            BirthDate = reader.IsDBNull(5)
                                ? DateTime.MinValue
                                : DateTime.Parse(reader.GetString(5))        
                                                                             
                        });
                    }
                }
            }

            return students;
        }

        public static void DeleteStudent(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM students WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateStudent(Student student)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
            UPDATE students
            SET fullname = @fullname,
                birthdate = @birthdate,
                age = @age,
                group_name = @group_name,
                phone = @phone
            WHERE id = @id", conn);

                cmd.Parameters.AddWithValue("@fullname", student.FullName);
                cmd.Parameters.AddWithValue("@birthdate", student.BirthDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@age", CalculateAge(student.BirthDate));
                cmd.Parameters.AddWithValue("@group_name", student.GroupName);
                cmd.Parameters.AddWithValue("@phone", student.Phone);
                cmd.Parameters.AddWithValue("@id", student.Id);

                cmd.ExecuteNonQuery();
            }
        }

        public static List<Student> GetStudentsByGroup(string groupName)
        {
            var result = new List<Student>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT id, FullName, birthdate, group_name, phone FROM students WHERE group_name = @group", conn);
                cmd.Parameters.AddWithValue("@group", groupName);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new Student
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            BirthDate = DateTime.Parse(reader.GetString(2)),
                            GroupName = reader.GetString(3),
                            Phone = reader.GetString(4)
                        });
                    }
                }
            }

            return result;
        }

        public static Student GetStudentByName(string fullName)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT id, fullname, birthdate, group_name, phone FROM students WHERE fullname = @name", conn);
                cmd.Parameters.AddWithValue("@name", fullName);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Student
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            BirthDate = DateTime.Parse(reader.GetString(2)),
                            GroupName = reader.GetString(3),
                            Phone = reader.GetString(4)
                        };
                    }
                }
            }
            return null;
        }


        // === GROUP ===
        public static void AddGroup(Group group)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "INSERT INTO groups (name, amount, gpa) VALUES (@name, @amount, @gpa)", conn);

                cmd.Parameters.AddWithValue("@name", group.Name);
                cmd.Parameters.AddWithValue("@amount", group.Amount);
                cmd.Parameters.AddWithValue("@gpa", group.GPA);

                cmd.ExecuteNonQuery();
            }
        }

        public static List<Group> GetGroups()
        {
            var groups = new List<Group>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM groups", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        groups.Add(new Group
                        {
                            Name = reader.GetString(0),
                            Amount = reader.GetInt32(1),
                        });
                    }
                }
            }

            return groups;
        }

        public static void UpdateGroup(Group group)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "UPDATE groups SET amount=@amount, gpa=@gpa WHERE name=@name", conn);

                cmd.Parameters.AddWithValue("@name", group.Name);
                cmd.Parameters.AddWithValue("@amount", group.Amount);
                cmd.Parameters.AddWithValue("@gpa", group.GPA);

                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteGroup(string name)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM groups WHERE name=@name", conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateGroupAmounts()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var sql = @"
            UPDATE groups
            SET amount = (
                SELECT COUNT(*)
                FROM students
                WHERE students.group_name = groups.name
            );";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
        
        // === TEACHER ===
        public static List<Teacher> GetTeachers()
        {
            var teachers = new List<Teacher>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var cmd = new SQLiteCommand("SELECT * FROM teachers", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        teachers.Add(new Teacher
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.GetString(1)
                        });
                    }
                }
            }
            return teachers;
        }

        public static void AddTeacher(Teacher teacher)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var cmd = new SQLiteCommand("INSERT INTO teachers (fullname) VALUES (@fullname)", conn);
                cmd.Parameters.AddWithValue("@fullname", teacher.FullName);

                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteTeacher(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM teachers WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                Console.WriteLine($"id = {id}");
            }
        }

        public static void UpdateTeacher(Teacher teacher)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(
                    "UPDATE teachers SET fullname = @fullname WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", teacher.Id);
                    cmd.Parameters.AddWithValue("@fullname", teacher.FullName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Teacher> GetTeachersBySubject(int subjectId)
        {
            var list = new List<Teacher>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
            SELECT t.id, t.fullname
            FROM teachers t
            JOIN teacher_subject ts ON t.id = ts.teacher_id
            WHERE ts.subject_id = @subjectId", conn);
                cmd.Parameters.AddWithValue("@subjectId", subjectId);

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Teacher
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1)
                    });
                }
            }
            return list;
        }


        // === SUBJECT ===
        public static List<Subject> GetSubjects()
        {
            var subjects = new List<Subject>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var cmd = new SQLiteCommand("SELECT * FROM subjects", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        subjects.Add(new Subject
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
            }
            return subjects;
        }

        public static int AddSubject(string name)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("INSERT INTO subjects (name) VALUES (@name); SELECT last_insert_rowid();", conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void DeleteSubject(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var pragma = new SQLiteCommand("PRAGMA foreign_keys = ON", conn))
                {
                    pragma.ExecuteNonQuery();
                }

                using (var cmd = new SQLiteCommand("DELETE FROM subjects WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateSubject(Subject subject, List<string> teacherNames)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                using (var pragma = new SQLiteCommand("PRAGMA foreign_keys = ON", conn))
                    pragma.ExecuteNonQuery();

                using (var cmd = new SQLiteCommand(
                    "UPDATE subjects SET name = @name WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", subject.Id);
                    cmd.Parameters.AddWithValue("@name", subject.Name);
                    cmd.ExecuteNonQuery();
                }

                using (var del = new SQLiteCommand(
                    "DELETE FROM teacher_subject WHERE subject_id = @id", conn))
                {
                    del.Parameters.AddWithValue("@id", subject.Id);
                    del.ExecuteNonQuery();
                }

                var allTeachers = GetTeachers();

                foreach (var name in teacherNames)
                {
                    var match = allTeachers.FirstOrDefault(t => t.FullName == name.Trim());
                    if (match == null) continue;

                    using (var add = new SQLiteCommand(
                        "INSERT INTO teacher_subject (teacher_id, subject_id) VALUES (@tid, @sid)", conn))
                    {
                        add.Parameters.AddWithValue("@tid", match.Id);
                        add.Parameters.AddWithValue("@sid", subject.Id);
                        add.ExecuteNonQuery();
                    }
                }
            }
        }

        // === GRADE ===
        public static void AddGrade(int studentId, int subjectId, int teacherId, int grade)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(@"
            INSERT INTO final_grades (student_id, subject_id, teacher_id, grade)
            VALUES (@studentId, @subjectId, @teacherId, @grade)", conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", studentId);
                    cmd.Parameters.AddWithValue("@subjectId", subjectId);
                    cmd.Parameters.AddWithValue("@teacherId", teacherId);
                    cmd.Parameters.AddWithValue("@grade", grade);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateGrade(int id, int studentId, int subjectId, int teacherId, int grade)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(@"
            UPDATE final_grades
            SET student_id = @studentId,
                subject_id = @subjectId,
                teacher_id = @teacherId,
                grade = @grade
            WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@studentId", studentId);
                    cmd.Parameters.AddWithValue("@subjectId", subjectId);
                    cmd.Parameters.AddWithValue("@teacherId", teacherId);
                    cmd.Parameters.AddWithValue("@grade", grade);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteGrade(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("DELETE FROM final_grades WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static Grade GetGradeById(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var cmd = new SQLiteCommand(@"
            SELECT fg.id, s.fullname, sub.name, t.fullname, fg.grade
            FROM final_grades fg
            JOIN students s ON fg.student_id = s.id
            JOIN subjects sub ON fg.subject_id = sub.id
            JOIN teachers t ON fg.teacher_id = t.id
            WHERE fg.id = @id", conn);

                cmd.Parameters.AddWithValue("@id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Grade
                        {
                            Id = reader.GetInt32(0),
                            Student = reader.GetString(1),
                            Subject = reader.GetString(2),
                            Teacher = reader.GetString(3),
                            Value = reader.GetInt32(4)
                        };
                    }
                }
            }

            return null;
        }

        // =============================================== \\
        private static int CalculateAge(DateTime birth)
        {
            var today = DateTime.Today;
            int age = today.Year - birth.Year;
            if (birth > today.AddYears(-age)) age--;
            return age;
        }

        public static void PromoteOrGraduateStudents()
        {
            var today = DateTime.Today;
            int currentYear = today.Year;

            if (today < new DateTime(currentYear, 8, 1)) return;
            if (GetLastPromotionYear() == currentYear) return;

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var toDelete = new List<int>();
                var toUpdate = new Dictionary<int, string>();

                using (var selectCmd = new SQLiteCommand("SELECT id, group_name FROM students", conn))
                using (var reader = selectCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string group = reader.GetString(1);

                        var match = Regex.Match(group, @"^([А-Яа-яA-Za-z]+)-(\d+)(.*)$");
                        if (!match.Success) continue;

                        string prefix = match.Groups[1].Value;        
                        string number = match.Groups[2].Value;         
                        string postfix = match.Groups[3].Value;        

                        int course = int.Parse(number.Substring(0, 1));
                        string suffix = number.Substring(1);            

                        if (course == 3 || (prefix == "П" && course == 4))
                        {
                            toDelete.Add(id);
                            continue;
                        }

                        int nextCourse = course + 1;
                        string newGroup = $"{prefix}-{nextCourse}{suffix}{postfix}";
                        toUpdate[id] = newGroup;
                    }
                }

                foreach (int id in toDelete)
                {
                    using (var delCmd = new SQLiteCommand("DELETE FROM students WHERE id = @id", conn))
                    {
                        delCmd.Parameters.AddWithValue("@id", id);
                        delCmd.ExecuteNonQuery();
                    }
                }

                foreach (var pair in toUpdate)
                {
                    using (var updCmd = new SQLiteCommand("UPDATE students SET group_name = @group WHERE id = @id", conn))
                    {
                        updCmd.Parameters.AddWithValue("@group", pair.Value);
                        updCmd.Parameters.AddWithValue("@id", pair.Key);
                        updCmd.ExecuteNonQuery();
                    }
                }
            }

            UpdateGroupAmounts();
            SetLastPromotionYear(currentYear);
        }

        public static int GetLastPromotionYear()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var cmd = new SQLiteCommand("SELECT value FROM meta WHERE key = 'last_promotion'", conn);
                var result = cmd.ExecuteScalar();
                return result == null ? 0 : int.Parse(result.ToString());
            } 
        }

        public static void SetLastPromotionYear(int year)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var cmd = new SQLiteCommand("INSERT OR REPLACE INTO meta (key, value) VALUES ('last_promotion', @value)", conn);
                cmd.Parameters.AddWithValue("@value", year.ToString());
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetSubjectWithTeachers()
        {
            var table = new DataTable();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                var cmd = new SQLiteCommand(@"
            SELECT 
                s.id AS SubjectId,
                s.name AS SubjectName,
                GROUP_CONCAT(t.fullname, ', ') AS Teachers
            FROM subjects s
            LEFT JOIN teacher_subject ts ON s.id = ts.subject_id
            LEFT JOIN teachers t ON ts.teacher_id = t.id
            GROUP BY s.id, s.name
            ORDER BY s.id", conn);

                using (var adapter = new SQLiteDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        public static void AssignSubjectToTeacher(int teacherId, int subjectId)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                using (var cmd = new SQLiteCommand("INSERT OR IGNORE INTO teacher_subject (teacher_id, subject_id) VALUES (@t, @s)", conn))
                {
                    cmd.Parameters.AddWithValue("@t", teacherId);
                    cmd.Parameters.AddWithValue("@s", subjectId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void EnsureSecurityTable()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                using (var cmd = new SQLiteCommand(@"
            CREATE TABLE IF NOT EXISTS security (
                id INTEGER PRIMARY KEY CHECK(id = 1),
                password TEXT NOT NULL
            );", conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Вставка пароля по умолчанию "admin", если записи нет
                using (var check = new SQLiteCommand("SELECT COUNT(*) FROM security", conn))
                {
                    long count = (long)check.ExecuteScalar();
                    if (count == 0)
                    {
                        using (var insert = new SQLiteCommand("INSERT INTO security (id, password) VALUES (1, @p)", conn))
                        {
                            insert.Parameters.AddWithValue("@p", "admin");
                            insert.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public static string GetPassword()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT password FROM security WHERE id = 1", conn))
                {
                    return cmd.ExecuteScalar()?.ToString() ?? "admin";
                }
            }
        }

        public static void SetPassword(string newPassword)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("UPDATE security SET password = @p WHERE id = 1", conn))
                {
                    cmd.Parameters.AddWithValue("@p", newPassword);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}