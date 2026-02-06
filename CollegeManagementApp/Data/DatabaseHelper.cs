using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CollegeManagementApp.Models;

namespace CollegeManagementApp.Data
{
    public class DatabaseHelper : IDisposable
    {
        private SqlConnection _connection;
        private readonly string _connectionString;

        public DatabaseHelper()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["CollegeDB"].ConnectionString;
            _connection = new SqlConnection(_connectionString);
        }

        #region Подключение и управление соединением
        private void OpenConnection()
        {
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }
        }

        private void CloseConnection()
        {
            if (_connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
        #endregion

        #region CRUD для Студентов
        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();

            try
            {
                OpenConnection();
                string query = @"
                    SELECT s.*, g.GroupName 
                    FROM Students s
                    JOIN StudyGroups g ON s.GroupID = g.GroupID
                    ORDER BY s.LastName, s.FirstName";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            StudentID = (int)reader["StudentID"],
                            LastName = reader["LastName"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            MiddleName = reader["MiddleName"].ToString(),
                            BirthDate = (DateTime)reader["BirthDate"],
                            GroupID = (int)reader["GroupID"],
                            StudyForm = reader["StudyForm"].ToString(),
                            EnrollmentDate = (DateTime)reader["EnrollmentDate"],
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении списка студентов: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return students;
        }

        public int AddStudent(Student student)
        {
            try
            {
                OpenConnection();
                string query = @"
                    INSERT INTO Students (LastName, FirstName, MiddleName, BirthDate, GroupID, StudyForm, EnrollmentDate, IsActive)
                    VALUES (@LastName, @FirstName, @MiddleName, @BirthDate, @GroupID, @StudyForm, @EnrollmentDate, @IsActive);
                    SELECT SCOPE_IDENTITY();";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@LastName", student.LastName);
                    command.Parameters.AddWithValue("@FirstName", student.FirstName);
                    command.Parameters.AddWithValue("@MiddleName", student.MiddleName ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@BirthDate", student.BirthDate);
                    command.Parameters.AddWithValue("@GroupID", student.GroupID);
                    command.Parameters.AddWithValue("@StudyForm", student.StudyForm);
                    command.Parameters.AddWithValue("@EnrollmentDate", student.EnrollmentDate);
                    command.Parameters.AddWithValue("@IsActive", student.IsActive);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении студента: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool UpdateStudent(Student student)
        {
            try
            {
                OpenConnection();
                string query = @"
                    UPDATE Students 
                    SET LastName = @LastName,
                        FirstName = @FirstName,
                        MiddleName = @MiddleName,
                        BirthDate = @BirthDate,
                        GroupID = @GroupID,
                        StudyForm = @StudyForm,
                        EnrollmentDate = @EnrollmentDate,
                        IsActive = @IsActive
                    WHERE StudentID = @StudentID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@StudentID", student.StudentID);
                    command.Parameters.AddWithValue("@LastName", student.LastName);
                    command.Parameters.AddWithValue("@FirstName", student.FirstName);
                    command.Parameters.AddWithValue("@MiddleName", student.MiddleName ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@BirthDate", student.BirthDate);
                    command.Parameters.AddWithValue("@GroupID", student.GroupID);
                    command.Parameters.AddWithValue("@StudyForm", student.StudyForm);
                    command.Parameters.AddWithValue("@EnrollmentDate", student.EnrollmentDate);
                    command.Parameters.AddWithValue("@IsActive", student.IsActive);

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении студента: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool DeleteStudent(int studentId)
        {
            try
            {
                OpenConnection();
                string query = "DELETE FROM Students WHERE StudentID = @StudentID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@StudentID", studentId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении студента: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public Student GetStudentById(int studentId)
        {
            Student student = null;

            try
            {
                OpenConnection();
                string query = "SELECT * FROM Students WHERE StudentID = @StudentID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@StudentID", studentId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            student = new Student
                            {
                                StudentID = (int)reader["StudentID"],
                                LastName = reader["LastName"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                MiddleName = reader["MiddleName"].ToString(),
                                BirthDate = (DateTime)reader["BirthDate"],
                                GroupID = (int)reader["GroupID"],
                                StudyForm = reader["StudyForm"].ToString(),
                                EnrollmentDate = (DateTime)reader["EnrollmentDate"],
                                IsActive = (bool)reader["IsActive"]
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении студента: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return student;
        }
        #endregion

        #region CRUD для Групп
        public List<StudyGroup> GetAllGroups()
        {
            var groups = new List<StudyGroup>();

            try
            {
                OpenConnection();
                string query = @"
                    SELECT g.*, s.SpecialtyName 
                    FROM StudyGroups g
                    JOIN Specialties s ON g.SpecialtyID = s.SpecialtyID
                    ORDER BY g.GroupName";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        groups.Add(new StudyGroup
                        {
                            GroupID = (int)reader["GroupID"],
                            GroupName = reader["GroupName"].ToString(),
                            SpecialtyID = (int)reader["SpecialtyID"],
                            CourseNumber = (int)reader["CourseNumber"],
                            CreationYear = (int)reader["CreationYear"],
                            SpecialtyName = reader["SpecialtyName"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении списка групп: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return groups;
        }

        public int AddGroup(StudyGroup group)
        {
            try
            {
                OpenConnection();
                string query = @"
                    INSERT INTO StudyGroups (GroupName, SpecialtyID, CourseNumber, CreationYear)
                    VALUES (@GroupName, @SpecialtyID, @CourseNumber, @CreationYear);
                    SELECT SCOPE_IDENTITY();";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@GroupName", group.GroupName);
                    command.Parameters.AddWithValue("@SpecialtyID", group.SpecialtyID);
                    command.Parameters.AddWithValue("@CourseNumber", group.CourseNumber);
                    command.Parameters.AddWithValue("@CreationYear", group.CreationYear);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении группы: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }
        #endregion

        #region CRUD для Специальностей
        public List<Specialty> GetAllSpecialties()
        {
            var specialties = new List<Specialty>();

            try
            {
                OpenConnection();
                string query = "SELECT * FROM Specialties ORDER BY SpecialtyCode";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        specialties.Add(new Specialty
                        {
                            SpecialtyID = (int)reader["SpecialtyID"],
                            SpecialtyCode = reader["SpecialtyCode"].ToString(),
                            SpecialtyName = reader["SpecialtyName"].ToString(),
                            Qualification = reader["Qualification"].ToString(),
                            StudyDurationYears = (int)reader["StudyDurationYears"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении списка специальностей: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return specialties;
        }
        #endregion

        #region CRUD для Преподавателей
        public List<Teacher> GetAllTeachers()
        {
            var teachers = new List<Teacher>();

            try
            {
                OpenConnection();
                string query = "SELECT * FROM Teachers ORDER BY LastName, FirstName";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        teachers.Add(new Teacher
                        {
                            TeacherID = (int)reader["TeacherID"],
                            LastName = reader["LastName"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            MiddleName = reader["MiddleName"].ToString(),
                            Position = reader["Position"].ToString(),
                            HireDate = (DateTime)reader["HireDate"],
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении списка преподавателей: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return teachers;
        }
        #endregion

        #region CRUD для Дисциплин
        public List<Discipline> GetAllDisciplines()
        {
            var disciplines = new List<Discipline>();

            try
            {
                OpenConnection();
                string query = "SELECT * FROM Disciplines ORDER BY DisciplineCode";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        disciplines.Add(new Discipline
                        {
                            DisciplineID = (int)reader["DisciplineID"],
                            DisciplineCode = reader["DisciplineCode"].ToString(),
                            DisciplineName = reader["DisciplineName"].ToString(),
                            Hours = (int)reader["Hours"],
                            SemesterCount = (int)reader["SemesterCount"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении списка дисциплин: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return disciplines;
        }
        #endregion

        #region CRUD для Аудиторий
        public List<Classroom> GetAllClassrooms()
        {
            var classrooms = new List<Classroom>();

            try
            {
                OpenConnection();
                string query = "SELECT * FROM Classrooms ORDER BY RoomNumber";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        classrooms.Add(new Classroom
                        {
                            ClassroomID = (int)reader["ClassroomID"],
                            RoomNumber = reader["RoomNumber"].ToString(),
                            Capacity = (int)reader["Capacity"],
                            RoomType = reader["RoomType"].ToString(),
                            Description = reader["Description"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении списка аудиторий: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return classrooms;
        }
        #endregion

        #region CRUD для Расписания
        public List<Schedule> GetScheduleByGroup(int groupId)
        {
            var schedule = new List<Schedule>();

            try
            {
                OpenConnection();
                string query = @"
                    SELECT s.*, 
                           g.GroupName,
                           d.DisciplineName,
                           t.LastName + ' ' + LEFT(t.FirstName, 1) + '.' + LEFT(t.MiddleName, 1) + '.' as TeacherName,
                           c.RoomNumber
                    FROM Schedule s
                    JOIN StudyGroups g ON s.GroupID = g.GroupID
                    JOIN Disciplines d ON s.DisciplineID = d.DisciplineID
                    JOIN Teachers t ON s.TeacherID = t.TeacherID
                    JOIN Classrooms c ON s.ClassroomID = c.ClassroomID
                    WHERE s.GroupID = @GroupID
                    ORDER BY s.DayOfWeek, s.StartTime";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@GroupID", groupId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            schedule.Add(new Schedule
                            {
                                ScheduleID = (int)reader["ScheduleID"],
                                GroupID = (int)reader["GroupID"],
                                DisciplineID = (int)reader["DisciplineID"],
                                TeacherID = (int)reader["TeacherID"],
                                ClassroomID = (int)reader["ClassroomID"],
                                DayOfWeek = (int)reader["DayOfWeek"],
                                StartTime = (TimeSpan)reader["StartTime"],
                                EndTime = (TimeSpan)reader["EndTime"],
                                LessonType = reader["LessonType"].ToString(),
                                GroupName = reader["GroupName"].ToString(),
                                DisciplineName = reader["DisciplineName"].ToString(),
                                TeacherName = reader["TeacherName"].ToString(),
                                ClassroomNumber = reader["RoomNumber"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении расписания: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return schedule;
        }

        public bool ValidateSchedule(Schedule schedule)
        {
            try
            {
                OpenConnection();
                string query = @"
                    SELECT COUNT(*) FROM Schedule 
                    WHERE ClassroomID = @ClassroomID 
                      AND DayOfWeek = @DayOfWeek
                      AND (
                        (StartTime <= @StartTime AND EndTime > @StartTime) OR
                        (StartTime < @EndTime AND EndTime >= @EndTime) OR
                        (StartTime >= @StartTime AND EndTime <= @EndTime)
                      )
                      AND ScheduleID != @ScheduleID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@ClassroomID", schedule.ClassroomID);
                    command.Parameters.AddWithValue("@DayOfWeek", schedule.DayOfWeek);
                    command.Parameters.AddWithValue("@StartTime", schedule.StartTime);
                    command.Parameters.AddWithValue("@EndTime", schedule.EndTime);
                    command.Parameters.AddWithValue("@ScheduleID", schedule.ScheduleID);

                    int conflicts = Convert.ToInt32(command.ExecuteScalar());
                    return conflicts == 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при проверке расписания: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public int AddSchedule(Schedule schedule)
        {
            try
            {
                OpenConnection();
                string query = @"
                    INSERT INTO Schedule (GroupID, DisciplineID, TeacherID, ClassroomID, DayOfWeek, StartTime, EndTime, LessonType)
                    VALUES (@GroupID, @DisciplineID, @TeacherID, @ClassroomID, @DayOfWeek, @StartTime, @EndTime, @LessonType);
                    SELECT SCOPE_IDENTITY();";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@GroupID", schedule.GroupID);
                    command.Parameters.AddWithValue("@DisciplineID", schedule.DisciplineID);
                    command.Parameters.AddWithValue("@TeacherID", schedule.TeacherID);
                    command.Parameters.AddWithValue("@ClassroomID", schedule.ClassroomID);
                    command.Parameters.AddWithValue("@DayOfWeek", schedule.DayOfWeek);
                    command.Parameters.AddWithValue("@StartTime", schedule.StartTime);
                    command.Parameters.AddWithValue("@EndTime", schedule.EndTime);
                    command.Parameters.AddWithValue("@LessonType", schedule.LessonType ?? (object)DBNull.Value);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении занятия: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }
        #endregion

        #region CRUD для Успеваемости
        public List<Grade> GetGradesByStudent(int studentId)
        {
            var grades = new List<Grade>();

            try
            {
                OpenConnection();
                string query = @"
                    SELECT g.*, 
                           st.LastName + ' ' + st.FirstName + ' ' + st.MiddleName as StudentName,
                           d.DisciplineName
                    FROM Grades g
                    JOIN Students st ON g.StudentID = st.StudentID
                    JOIN Disciplines d ON g.DisciplineID = d.DisciplineID
                    WHERE g.StudentID = @StudentID
                    ORDER BY g.GradeDate DESC";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@StudentID", studentId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            grades.Add(new Grade
                            {
                                GradeID = (int)reader["GradeID"],
                                StudentID = (int)reader["StudentID"],
                                DisciplineID = (int)reader["DisciplineID"],
                                ScheduleID = (int)reader["ScheduleID"],
                                GradeValue = (int)reader["GradeValue"],
                                GradeDate = (DateTime)reader["GradeDate"],
                                GradeType = reader["GradeType"].ToString(),
                                StudentName = reader["StudentName"].ToString(),
                                DisciplineName = reader["DisciplineName"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении оценок: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return grades;
        }

        public bool AddGrade(Grade grade)
        {
            try
            {
                OpenConnection();
                string query = @"
                    INSERT INTO Grades (StudentID, DisciplineID, ScheduleID, GradeValue, GradeDate, GradeType)
                    VALUES (@StudentID, @DisciplineID, @ScheduleID, @GradeValue, @GradeDate, @GradeType)";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@StudentID", grade.StudentID);
                    command.Parameters.AddWithValue("@DisciplineID", grade.DisciplineID);
                    command.Parameters.AddWithValue("@ScheduleID", grade.ScheduleID);
                    command.Parameters.AddWithValue("@GradeValue", grade.GradeValue);
                    command.Parameters.AddWithValue("@GradeDate", grade.GradeDate);
                    command.Parameters.AddWithValue("@GradeType", grade.GradeType ?? (object)DBNull.Value);

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении оценки: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }
        #endregion

        #region Статистические запросы
        public int GetStudentCountByGroup(int groupId)
        {
            try
            {
                OpenConnection();
                string query = "SELECT COUNT(*) FROM Students WHERE GroupID = @GroupID AND IsActive = 1";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@GroupID", groupId);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении количества студентов: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public decimal GetAverageGradeByStudent(int studentId)
        {
            try
            {
                OpenConnection();
                string query = "SELECT AVG(CAST(GradeValue AS DECIMAL(3,2))) FROM Grades WHERE StudentID = @StudentID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@StudentID", studentId);
                    var result = command.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при расчете среднего балла: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public List<Student> SearchStudents(string searchText)
        {
            var students = new List<Student>();

            try
            {
                OpenConnection();
                string query = @"
                    SELECT s.*, g.GroupName 
                    FROM Students s
                    JOIN StudyGroups g ON s.GroupID = g.GroupID
                    WHERE s.LastName LIKE @SearchText + '%' 
                       OR s.FirstName LIKE @SearchText + '%'
                       OR g.GroupName LIKE @SearchText + '%'
                    ORDER BY s.LastName, s.FirstName";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@SearchText", searchText);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                StudentID = (int)reader["StudentID"],
                                LastName = reader["LastName"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                MiddleName = reader["MiddleName"].ToString(),
                                BirthDate = (DateTime)reader["BirthDate"],
                                GroupID = (int)reader["GroupID"],
                                StudyForm = reader["StudyForm"].ToString(),
                                EnrollmentDate = (DateTime)reader["EnrollmentDate"],
                                IsActive = (bool)reader["IsActive"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при поиске студентов: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return students;
        }
        #endregion

        #region CRUD для специальностей, дисциплин и аудиторий
        public int AddSpecialty(Specialty specialty)
        {
            try
            {
                OpenConnection();
                string query = @"
            INSERT INTO Specialties (SpecialtyCode, SpecialtyName, Qualification, StudyDurationYears)
            VALUES (@SpecialtyCode, @SpecialtyName, @Qualification, @StudyDurationYears);
            SELECT SCOPE_IDENTITY();";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@SpecialtyCode", specialty.SpecialtyCode);
                    command.Parameters.AddWithValue("@SpecialtyName", specialty.SpecialtyName);
                    command.Parameters.AddWithValue("@Qualification", specialty.Qualification);
                    command.Parameters.AddWithValue("@StudyDurationYears", specialty.StudyDurationYears);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении специальности: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public int AddDiscipline(Discipline discipline)
        {
            try
            {
                OpenConnection();
                string query = @"
            INSERT INTO Disciplines (DisciplineCode, DisciplineName, Hours, SemesterCount)
            VALUES (@DisciplineCode, @DisciplineName, @Hours, @SemesterCount);
            SELECT SCOPE_IDENTITY();";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@DisciplineCode", discipline.DisciplineCode);
                    command.Parameters.AddWithValue("@DisciplineName", discipline.DisciplineName);
                    command.Parameters.AddWithValue("@Hours", discipline.Hours);
                    command.Parameters.AddWithValue("@SemesterCount", discipline.SemesterCount);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении дисциплины: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public int AddClassroom(Classroom classroom)
        {
            try
            {
                OpenConnection();
                string query = @"
            INSERT INTO Classrooms (RoomNumber, Capacity, RoomType, Description)
            VALUES (@RoomNumber, @Capacity, @RoomType, @Description);
            SELECT SCOPE_IDENTITY();";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@RoomNumber", classroom.RoomNumber);
                    command.Parameters.AddWithValue("@Capacity", classroom.Capacity);
                    command.Parameters.AddWithValue("@RoomType", classroom.RoomType);
                    command.Parameters.AddWithValue("@Description", classroom.Description ?? (object)DBNull.Value);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении аудитории: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool UpdateSpecialty(Specialty specialty)
        {
            try
            {
                OpenConnection();
                string query = @"
            UPDATE Specialties 
            SET SpecialtyCode = @SpecialtyCode,
                SpecialtyName = @SpecialtyName,
                Qualification = @Qualification,
                StudyDurationYears = @StudyDurationYears
            WHERE SpecialtyID = @SpecialtyID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@SpecialtyID", specialty.SpecialtyID);
                    command.Parameters.AddWithValue("@SpecialtyCode", specialty.SpecialtyCode);
                    command.Parameters.AddWithValue("@SpecialtyName", specialty.SpecialtyName);
                    command.Parameters.AddWithValue("@Qualification", specialty.Qualification);
                    command.Parameters.AddWithValue("@StudyDurationYears", specialty.StudyDurationYears);

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении специальности: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool UpdateDiscipline(Discipline discipline)
        {
            try
            {
                OpenConnection();
                string query = @"
            UPDATE Disciplines 
            SET DisciplineCode = @DisciplineCode,
                DisciplineName = @DisciplineName,
                Hours = @Hours,
                SemesterCount = @SemesterCount
            WHERE DisciplineID = @DisciplineID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@DisciplineID", discipline.DisciplineID);
                    command.Parameters.AddWithValue("@DisciplineCode", discipline.DisciplineCode);
                    command.Parameters.AddWithValue("@DisciplineName", discipline.DisciplineName);
                    command.Parameters.AddWithValue("@Hours", discipline.Hours);
                    command.Parameters.AddWithValue("@SemesterCount", discipline.SemesterCount);

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении дисциплины: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool UpdateClassroom(Classroom classroom)
        {
            try
            {
                OpenConnection();
                string query = @"
            UPDATE Classrooms 
            SET RoomNumber = @RoomNumber,
                Capacity = @Capacity,
                RoomType = @RoomType,
                Description = @Description
            WHERE ClassroomID = @ClassroomID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@ClassroomID", classroom.ClassroomID);
                    command.Parameters.AddWithValue("@RoomNumber", classroom.RoomNumber);
                    command.Parameters.AddWithValue("@Capacity", classroom.Capacity);
                    command.Parameters.AddWithValue("@RoomType", classroom.RoomType);
                    command.Parameters.AddWithValue("@Description", classroom.Description ?? (object)DBNull.Value);

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении аудитории: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool DeleteSpecialty(int specialtyId)
        {
            try
            {
                OpenConnection();
                string query = "DELETE FROM Specialties WHERE SpecialtyID = @SpecialtyID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@SpecialtyID", specialtyId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении специальности: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool DeleteDiscipline(int disciplineId)
        {
            try
            {
                OpenConnection();
                string query = "DELETE FROM Disciplines WHERE DisciplineID = @DisciplineID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@DisciplineID", disciplineId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении дисциплины: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool DeleteClassroom(int classroomId)
        {
            try
            {
                OpenConnection();
                string query = "DELETE FROM Classrooms WHERE ClassroomID = @ClassroomID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@ClassroomID", classroomId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении аудитории: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }
        #endregion

        #region CRUD для Преподавателей
        public int AddTeacher(Teacher teacher)
        {
            try
            {
                OpenConnection();
                string query = @"
            INSERT INTO Teachers (LastName, FirstName, MiddleName, Position, HireDate, IsActive)
            VALUES (@LastName, @FirstName, @MiddleName, @Position, @HireDate, @IsActive);
            SELECT SCOPE_IDENTITY();";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@LastName", teacher.LastName);
                    command.Parameters.AddWithValue("@FirstName", teacher.FirstName);
                    command.Parameters.AddWithValue("@MiddleName", teacher.MiddleName ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Position", teacher.Position);
                    command.Parameters.AddWithValue("@HireDate", teacher.HireDate);
                    command.Parameters.AddWithValue("@IsActive", teacher.IsActive);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении преподавателя: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool UpdateTeacher(Teacher teacher)
        {
            try
            {
                OpenConnection();
                string query = @"
            UPDATE Teachers 
            SET LastName = @LastName,
                FirstName = @FirstName,
                MiddleName = @MiddleName,
                Position = @Position,
                HireDate = @HireDate,
                IsActive = @IsActive
            WHERE TeacherID = @TeacherID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@TeacherID", teacher.TeacherID);
                    command.Parameters.AddWithValue("@LastName", teacher.LastName);
                    command.Parameters.AddWithValue("@FirstName", teacher.FirstName);
                    command.Parameters.AddWithValue("@MiddleName", teacher.MiddleName ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Position", teacher.Position);
                    command.Parameters.AddWithValue("@HireDate", teacher.HireDate);
                    command.Parameters.AddWithValue("@IsActive", teacher.IsActive);

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении преподавателя: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool DeleteTeacher(int teacherId)
        {
            try
            {
                OpenConnection();
                string query = "DELETE FROM Teachers WHERE TeacherID = @TeacherID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@TeacherID", teacherId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении преподавателя: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public Teacher GetTeacherById(int teacherId)
        {
            Teacher teacher = null;

            try
            {
                OpenConnection();
                string query = "SELECT * FROM Teachers WHERE TeacherID = @TeacherID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@TeacherID", teacherId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            teacher = new Teacher
                            {
                                TeacherID = (int)reader["TeacherID"],
                                LastName = reader["LastName"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                MiddleName = reader["MiddleName"].ToString(),
                                Position = reader["Position"].ToString(),
                                HireDate = (DateTime)reader["HireDate"],
                                IsActive = (bool)reader["IsActive"]
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении преподавателя: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return teacher;
        }
        #endregion

        #region CRUD для Оборудования
        public int AddEquipment(Equipment equipment)
        {
            try
            {
                OpenConnection();
                string query = @"
            INSERT INTO Equipment (EquipmentName, InventoryNumber, ClassroomID, PurchaseDate, Condition)
            VALUES (@EquipmentName, @InventoryNumber, @ClassroomID, @PurchaseDate, @Condition);
            SELECT SCOPE_IDENTITY();";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@EquipmentName", equipment.EquipmentName);
                    command.Parameters.AddWithValue("@InventoryNumber", equipment.InventoryNumber);
                    command.Parameters.AddWithValue("@ClassroomID", equipment.ClassroomID > 0 ? (object)equipment.ClassroomID : DBNull.Value);
                    command.Parameters.AddWithValue("@PurchaseDate", equipment.PurchaseDate);
                    command.Parameters.AddWithValue("@Condition", equipment.Condition);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении оборудования: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool UpdateEquipment(Equipment equipment)
        {
            try
            {
                OpenConnection();
                string query = @"
            UPDATE Equipment 
            SET EquipmentName = @EquipmentName,
                InventoryNumber = @InventoryNumber,
                ClassroomID = @ClassroomID,
                PurchaseDate = @PurchaseDate,
                Condition = @Condition
            WHERE EquipmentID = @EquipmentID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@EquipmentID", equipment.EquipmentID);
                    command.Parameters.AddWithValue("@EquipmentName", equipment.EquipmentName);
                    command.Parameters.AddWithValue("@InventoryNumber", equipment.InventoryNumber);
                    command.Parameters.AddWithValue("@ClassroomID", equipment.ClassroomID > 0 ? (object)equipment.ClassroomID : DBNull.Value);
                    command.Parameters.AddWithValue("@PurchaseDate", equipment.PurchaseDate);
                    command.Parameters.AddWithValue("@Condition", equipment.Condition);

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении оборудования: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool DeleteEquipment(int equipmentId)
        {
            try
            {
                OpenConnection();
                string query = "DELETE FROM Equipment WHERE EquipmentID = @EquipmentID";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@EquipmentID", equipmentId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении оборудования: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }
        #endregion

        #region Транзакционные операции
        public bool TransferStudent(int studentId, int fromGroupId, int toGroupId, string reason)
        {
            SqlTransaction transaction = null;

            try
            {
                OpenConnection();
                transaction = _connection.BeginTransaction();

                string updateQuery = "UPDATE Students SET GroupID = @ToGroupID WHERE StudentID = @StudentID";
                using (var updateCommand = new SqlCommand(updateQuery, _connection, transaction))
                {
                    updateCommand.Parameters.AddWithValue("@ToGroupID", toGroupId);
                    updateCommand.Parameters.AddWithValue("@StudentID", studentId);
                    updateCommand.ExecuteNonQuery();
                }

                string historyQuery = @"
                    INSERT INTO StudentTransfers (StudentID, FromGroupID, ToGroupID, TransferDate, Reason)
                    VALUES (@StudentID, @FromGroupID, @ToGroupID, GETDATE(), @Reason)";

                using (var historyCommand = new SqlCommand(historyQuery, _connection, transaction))
                {
                    historyCommand.Parameters.AddWithValue("@StudentID", studentId);
                    historyCommand.Parameters.AddWithValue("@FromGroupID", fromGroupId);
                    historyCommand.Parameters.AddWithValue("@ToGroupID", toGroupId);
                    historyCommand.Parameters.AddWithValue("@Reason", reason ?? (object)DBNull.Value);
                    historyCommand.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                throw new Exception($"Ошибка при переводе студента: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }
        #endregion

        #region Дополнительные методы для полного покрытия ТЗ

        public List<Equipment> GetAllEquipment()
        {
            var equipment = new List<Equipment>();

            try
            {
                OpenConnection();
                string query = @"
                SELECT e.*, c.RoomNumber 
                FROM Equipment e
                LEFT JOIN Classrooms c ON e.ClassroomID = c.ClassroomID
                ORDER BY e.EquipmentName";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        equipment.Add(new Equipment
                        {
                            EquipmentID = (int)reader["EquipmentID"],
                            EquipmentName = reader["EquipmentName"].ToString(),
                            InventoryNumber = reader["InventoryNumber"].ToString(),
                            ClassroomID = reader["ClassroomID"] != DBNull.Value ? (int)reader["ClassroomID"] : 0,
                            PurchaseDate = reader["PurchaseDate"] != DBNull.Value ? (DateTime)reader["PurchaseDate"] : DateTime.MinValue,
                            Condition = reader["Condition"].ToString(),
                            ClassroomNumber = reader["RoomNumber"]?.ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении оборудования: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return equipment;
        }

        public List<LibraryItem> GetAllLibraryItems()
        {
            var items = new List<LibraryItem>();

            try
            {
                OpenConnection();
                string query = "SELECT * FROM LibraryItems ORDER BY Title";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new LibraryItem
                        {
                            ItemID = (int)reader["ItemID"],
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            ISBN = reader["ISBN"]?.ToString(),
                            ItemType = reader["ItemType"].ToString(),
                            TotalCopies = (int)reader["TotalCopies"],
                            AvailableCopies = (int)reader["AvailableCopies"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении материалов библиотеки: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return items;
        }

        public List<Curriculum> GetCurriculumBySpecialty(int specialtyId)
        {
            var curriculum = new List<Curriculum>();

            try
            {
                OpenConnection();
                string query = @"
                SELECT c.*, d.DisciplineName 
                FROM Curriculum c
                JOIN Disciplines d ON c.DisciplineID = d.DisciplineID
                WHERE c.SpecialtyID = @SpecialtyID
                ORDER BY c.SemesterNumber";

                using (var command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@SpecialtyID", specialtyId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            curriculum.Add(new Curriculum
                            {
                                CurriculumID = (int)reader["CurriculumID"],
                                SpecialtyID = (int)reader["SpecialtyID"],
                                DisciplineID = (int)reader["DisciplineID"],
                                HoursTotal = (int)reader["HoursTotal"],
                                SemesterNumber = (int)reader["SemesterNumber"],
                                DisciplineName = reader["DisciplineName"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении учебного плана: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return curriculum;
        }

        public Dictionary<int, int> GetTeacherWorkload(DateTime startDate, DateTime endDate)
        {
            var workload = new Dictionary<int, int>();

            try
            {
                OpenConnection();
                string query = @"
                SELECT t.TeacherID, COUNT(s.ScheduleID) as LessonCount
                FROM Teachers t
                LEFT JOIN Schedule s ON t.TeacherID = s.TeacherID
                GROUP BY t.TeacherID";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        workload.Add(
                            (int)reader["TeacherID"],
                            (int)reader["LessonCount"]
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении нагрузки преподавателей: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return workload;
        }

        public Dictionary<string, decimal> GetClassroomUtilization()
        {
            var utilization = new Dictionary<string, decimal>();

            try
            {
                OpenConnection();
                string query = @"
                SELECT 
                    c.RoomNumber,
                    COUNT(s.ScheduleID) as OccupiedSlots,
                    (COUNT(s.ScheduleID) * 100.0 / 40) as UtilizationPercent
                FROM Classrooms c
                LEFT JOIN Schedule s ON c.ClassroomID = s.ClassroomID
                GROUP BY c.RoomNumber";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        utilization.Add(
                            reader["RoomNumber"].ToString(),
                            Convert.ToDecimal(reader["UtilizationPercent"])
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении заполненности аудиторий: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return utilization;
        }

        public List<LibraryLoan> GetActiveLoans()
        {
            var loans = new List<LibraryLoan>();

            try
            {
                OpenConnection();
                string query = @"
                SELECT ll.*, 
                       li.Title,
                       s.LastName + ' ' + s.FirstName + ' ' + s.MiddleName as StudentName
                FROM LibraryLoans ll
                JOIN LibraryItems li ON ll.ItemID = li.ItemID
                JOIN Students s ON ll.StudentID = s.StudentID
                WHERE ll.ReturnDate IS NULL
                ORDER BY ll.DueDate";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        loans.Add(new LibraryLoan
                        {
                            LoanID = (int)reader["LoanID"],
                            ItemID = (int)reader["ItemID"],
                            StudentID = (int)reader["StudentID"],
                            LoanDate = (DateTime)reader["LoanDate"],
                            DueDate = (DateTime)reader["DueDate"],
                            ReturnDate = reader["ReturnDate"] != DBNull.Value ? (DateTime?)reader["ReturnDate"] : null,
                            ItemTitle = reader["Title"].ToString(),
                            StudentName = reader["StudentName"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении активных выдач: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return loans;
        }

        public Dictionary<string, int> GetGroupFillPercentage()
        {
            var result = new Dictionary<string, int>();

            try
            {
                OpenConnection();
                string query = @"
                SELECT 
                    g.GroupName,
                    COUNT(s.StudentID) as StudentCount,
                    (COUNT(s.StudentID) * 100 / 30) as FillPercentage
                FROM StudyGroups g
                LEFT JOIN Students s ON g.GroupID = s.GroupID AND s.IsActive = 1
                GROUP BY g.GroupName";

                using (var command = new SqlCommand(query, _connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(
                            reader["GroupName"].ToString(),
                            Convert.ToInt32(reader["FillPercentage"])
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении наполняемости групп: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }

            return result;
        }
        #endregion
    }

    public class Equipment
    {
        public int EquipmentID { get; set; }
        public string EquipmentName { get; set; }
        public string InventoryNumber { get; set; }
        public int ClassroomID { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Condition { get; set; }
        public string ClassroomNumber { get; set; }
    }

    public class LibraryItem
    {
        public int ItemID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string ItemType { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
    }

    public class LibraryLoan
    {
        public int LoanID { get; set; }
        public int ItemID { get; set; }
        public int StudentID { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string ItemTitle { get; set; }
        public string StudentName { get; set; }
    }

    public class Curriculum
    {
        public int CurriculumID { get; set; }
        public int SpecialtyID { get; set; }
        public int DisciplineID { get; set; }
        public int HoursTotal { get; set; }
        public int SemesterNumber { get; set; }
        public string DisciplineName { get; set; }
    }
}