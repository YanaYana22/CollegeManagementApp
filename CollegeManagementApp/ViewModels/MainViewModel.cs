using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CollegeManagementApp.Data;
using CollegeManagementApp.Models;

namespace CollegeManagementApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged, IDisposable
    {
        private DatabaseHelper _dbHelper;

        public MainViewModel()
        {

            _dbHelper = new DatabaseHelper();
            LoadInitialData();
        }

        private ObservableCollection<Student> _students;
        public ObservableCollection<Student> Students
        {
            get => _students;
            set
            {
                _students = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<string> _reportTypes;
        public ObservableCollection<string> ReportTypes
        {
            get
            {
                if (_reportTypes == null)
                {
                    _reportTypes = new ObservableCollection<string>
            {
                "Успеваемость по группам",
                "Нагрузка преподавателей",
                "Статистика по библиотеке",
                "Заполненность аудиторий"
            };
                }
                return _reportTypes;
            }
        }

        private ObservableCollection<Teacher> _teachers;
        public ObservableCollection<Teacher> Teachers
        {
            get => _teachers;
            set
            {
                _teachers = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<StudyGroup> _groups;
        public ObservableCollection<StudyGroup> Groups
        {
            get => _groups;
            set
            {
                _groups = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Specialty> _specialties;
        public ObservableCollection<Specialty> Specialties
        {
            get => _specialties;
            set
            {
                _specialties = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Discipline> _disciplines;
        public ObservableCollection<Discipline> Disciplines
        {
            get => _disciplines;
            set
            {
                _disciplines = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Classroom> _classrooms;
        public ObservableCollection<Classroom> Classrooms
        {
            get => _classrooms;
            set
            {
                _classrooms = value;
                OnPropertyChanged();
            }
        }

        private Student _selectedStudent;
        public Student SelectedStudent
        {
            get => _selectedStudent;
            set
            {
                _selectedStudent = value;
                OnPropertyChanged();
                if (value != null)
                {
                    LoadStudentGrades();
                    LoadStudentSchedule();
                }
            }
        }

        private ObservableCollection<Grade> _studentGrades;
        public ObservableCollection<Grade> StudentGrades
        {
            get => _studentGrades;
            set
            {
                _studentGrades = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Schedule> _studentSchedule;
        public ObservableCollection<Schedule> StudentSchedule
        {
            get => _studentSchedule;
            set
            {
                _studentSchedule = value;
                OnPropertyChanged();
            }
        }

        private StudyGroup _selectedGroup;
        public StudyGroup SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                _selectedGroup = value;
                OnPropertyChanged();
                if (value != null)
                {
                    LoadGroupSchedule();
                    LoadGroupStudents();
                }
            }
        }

        private ObservableCollection<Schedule> _groupSchedule;
        public ObservableCollection<Schedule> GroupSchedule
        {
            get => _groupSchedule;
            set
            {
                _groupSchedule = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Student> _groupStudents;
        public ObservableCollection<Student> GroupStudents
        {
            get => _groupStudents;
            set
            {
                _groupStudents = value;
                OnPropertyChanged();
            }
        }

        private string _statusMessage = "Готово";
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                SearchStudents();
            }
        }

        private void LoadInitialData()
        {
            try
            {
                Students = new ObservableCollection<Student>(_dbHelper.GetAllStudents());
                Teachers = new ObservableCollection<Teacher>(_dbHelper.GetAllTeachers());
                Groups = new ObservableCollection<StudyGroup>(_dbHelper.GetAllGroups());
                Specialties = new ObservableCollection<Specialty>(_dbHelper.GetAllSpecialties());
                Disciplines = new ObservableCollection<Discipline>(_dbHelper.GetAllDisciplines());
                Classrooms = new ObservableCollection<Classroom>(_dbHelper.GetAllClassrooms());

                LoadEquipment();

                StatusMessage = $"Загружено: {Students.Count} студентов, {Teachers.Count} преподавателей, {EquipmentList.Count} единиц оборудования";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки данных: {ex.Message}";
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStudentGrades()
        {
            if (SelectedStudent == null) return;

            try
            {
                var grades = _dbHelper.GetGradesByStudent(SelectedStudent.StudentID);
                StudentGrades = new ObservableCollection<Grade>(grades);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки оценок: {ex.Message}";
            }
        }

        private void LoadStudentSchedule()
        {
            if (SelectedStudent == null || SelectedStudent.GroupID == 0) return;

            try
            {
                var schedule = _dbHelper.GetScheduleByGroup(SelectedStudent.GroupID);
                StudentSchedule = new ObservableCollection<Schedule>(schedule);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки расписания: {ex.Message}";
            }
        }

        private void LoadGroupSchedule()
        {
            if (SelectedGroup == null) return;

            try
            {
                var schedule = _dbHelper.GetScheduleByGroup(SelectedGroup.GroupID);
                GroupSchedule = new ObservableCollection<Schedule>(schedule);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки расписания группы: {ex.Message}";
            }
        }

        private void LoadGroupStudents()
        {
            if (SelectedGroup == null) return;

            try
            {
                var students = Students.Where(s => s.GroupID == SelectedGroup.GroupID);
                GroupStudents = new ObservableCollection<Student>(students);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки студентов группы: {ex.Message}";
            }
        }

        private void SearchStudents()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                LoadInitialData();
                return;
            }

            try
            {
                var foundStudents = _dbHelper.SearchStudents(SearchText);
                Students = new ObservableCollection<Student>(foundStudents);
                StatusMessage = $"Найдено студентов: {Students.Count}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка поиска: {ex.Message}";
            }
        }

        #region Команды
        private RelayCommand _addStudentCommand;
        public RelayCommand AddStudentCommand
        {
            get
            {
                return _addStudentCommand ?? (_addStudentCommand = new RelayCommand(_ => AddStudent()));
            }
        }

        private RelayCommand _editStudentCommand;
        public RelayCommand EditStudentCommand
        {
            get
            {
                return _editStudentCommand ?? (_editStudentCommand = new RelayCommand(
                    _ => EditStudent(),
                    _ => SelectedStudent != null));
            }
        }

        private RelayCommand _deleteStudentCommand;
        public RelayCommand DeleteStudentCommand
        {
            get
            {
                return _deleteStudentCommand ?? (_deleteStudentCommand = new RelayCommand(
                    _ => DeleteStudent(),
                    _ => SelectedStudent != null));
            }
        }

        private RelayCommand _addGradeCommand;
        public RelayCommand AddGradeCommand
        {
            get
            {
                return _addGradeCommand ?? (_addGradeCommand = new RelayCommand(
                    _ => AddGrade(),
                    _ => SelectedStudent != null));
            }
        }

        private RelayCommand _addScheduleCommand;
        public RelayCommand AddScheduleCommand
        {
            get
            {
                return _addScheduleCommand ?? (_addScheduleCommand = new RelayCommand(
                    _ => AddSchedule(),
                    _ => SelectedGroup != null));
            }
        }

        private RelayCommand _addSpecialtyCommand;
        public RelayCommand AddSpecialtyCommand
        {
            get
            {
                return _addSpecialtyCommand ?? (_addSpecialtyCommand = new RelayCommand(_ => AddSpecialty()));
            }
        }

        private RelayCommand _addDisciplineCommand;
        public RelayCommand AddDisciplineCommand
        {
            get
            {
                return _addDisciplineCommand ?? (_addDisciplineCommand = new RelayCommand(_ => AddDiscipline()));
            }
        }

        private RelayCommand _addClassroomCommand;
        public RelayCommand AddClassroomCommand
        {
            get
            {
                return _addClassroomCommand ?? (_addClassroomCommand = new RelayCommand(_ => AddClassroom()));
            }
        }

        private RelayCommand _refreshCommand;
        public RelayCommand RefreshCommand
        {
            get
            {
                return _refreshCommand ?? (_refreshCommand = new RelayCommand(_ => LoadInitialData()));
            }
        }
        #endregion

        #region Команды для преподавателей
        private RelayCommand _addTeacherCommand;
        public RelayCommand AddTeacherCommand
        {
            get
            {
                return _addTeacherCommand ?? (_addTeacherCommand = new RelayCommand(_ => AddTeacher()));
            }
        }

        private RelayCommand _editTeacherCommand;
        public RelayCommand EditTeacherCommand
        {
            get
            {
                return _editTeacherCommand ?? (_editTeacherCommand = new RelayCommand(
                    _ => EditTeacher(),
                    _ => SelectedTeacher != null));
            }
        }

        private RelayCommand _deleteTeacherCommand;
        public RelayCommand DeleteTeacherCommand
        {
            get
            {
                return _deleteTeacherCommand ?? (_deleteTeacherCommand = new RelayCommand(
                    _ => DeleteTeacher(),
                    _ => SelectedTeacher != null));
            }
        }

        private Teacher _selectedTeacher;
        public Teacher SelectedTeacher
        {
            get => _selectedTeacher;
            set
            {
                _selectedTeacher = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Методы для преподавателей
        private void AddTeacher()
        {
            var dialog = new TeacherEditDialog();
            if (dialog.ShowDialog() == true)
            {
                var teacher = dialog.Teacher;
                try
                {
                    int newId = _dbHelper.AddTeacher(teacher);
                    teacher.TeacherID = newId;
                    Teachers.Add(teacher);
                    StatusMessage = "Преподаватель успешно добавлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении преподавателя: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditTeacher()
        {
            if (SelectedTeacher == null) return;

            var dialog = new TeacherEditDialog(SelectedTeacher);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    bool success = _dbHelper.UpdateTeacher(dialog.Teacher);
                    if (success)
                    {
                        var index = Teachers.IndexOf(SelectedTeacher);
                        Teachers[index] = dialog.Teacher;
                        SelectedTeacher = dialog.Teacher;
                        StatusMessage = "Данные преподавателя обновлены";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении преподавателя: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteTeacher()
        {
            if (SelectedTeacher == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить преподавателя {SelectedTeacher.FullName}?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = _dbHelper.DeleteTeacher(SelectedTeacher.TeacherID);
                    if (success)
                    {
                        Teachers.Remove(SelectedTeacher);
                        StatusMessage = "Преподаватель удален";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении преподавателя: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        #endregion

        #region Отчеты
        private ObservableCollection<object> _reportData;
        public ObservableCollection<object> ReportData
        {
            get => _reportData;
            set
            {
                _reportData = value;
                OnPropertyChanged();
            }
        }

        private string _selectedReportType;
        public string SelectedReportType
        {
            get => _selectedReportType;
            set
            {
                _selectedReportType = value;
                OnPropertyChanged();
                GenerateReport();
            }
        }

        private DateTime _reportStartDate = DateTime.Now.AddMonths(-1);
        public DateTime ReportStartDate
        {
            get => _reportStartDate;
            set
            {
                _reportStartDate = value;
                OnPropertyChanged();
            }
        }

        private DateTime _reportEndDate = DateTime.Now;
        public DateTime ReportEndDate
        {
            get => _reportEndDate;
            set
            {
                _reportEndDate = value;
                OnPropertyChanged();
            }
        }

        private RelayCommand _generateReportCommand;
        public RelayCommand GenerateReportCommand
        {
            get
            {
                return _generateReportCommand ?? (_generateReportCommand = new RelayCommand(_ => GenerateReport()));
            }
        }

        private void GenerateReport()
        {
            if (string.IsNullOrEmpty(SelectedReportType))
                return;

            var reportsVM = new ReportsViewModel();

            switch (SelectedReportType)
            {
                case "Успеваемость по группам":
                    var gradesReport = reportsVM.GetGradesReport(null, ReportStartDate, ReportEndDate);
                    ReportData = new ObservableCollection<object>(gradesReport.Cast<object>());
                    StatusMessage = $"Сформирован отчет по успеваемости: {gradesReport.Count} записей";
                    break;

                case "Нагрузка преподавателей":
                    var loadReport = reportsVM.GetTeacherLoadReport();
                    ReportData = new ObservableCollection<object>(loadReport.Cast<object>());
                    StatusMessage = $"Сформирован отчет по нагрузке: {loadReport.Count} записей";
                    break;

                case "Статистика по библиотеке":
                    var libraryReport = reportsVM.GetLibraryReport();
                    ReportData = new ObservableCollection<object>(libraryReport.Cast<object>());
                    StatusMessage = "Сформирован отчет по библиотеке";
                    break;
            }
        }
        #endregion

        #region Оборудование
        private ObservableCollection<Equipment> _equipment;
        public ObservableCollection<Equipment> EquipmentList
        {
            get => _equipment;
            set
            {
                _equipment = value;
                OnPropertyChanged();
            }
        }

        private Equipment _selectedEquipment;
        public Equipment SelectedEquipment
        {
            get => _selectedEquipment;
            set
            {
                _selectedEquipment = value;
                OnPropertyChanged();
            }
        }

        private RelayCommand _addEquipmentCommand;
        public RelayCommand AddEquipmentCommand
        {
            get
            {
                return _addEquipmentCommand ?? (_addEquipmentCommand = new RelayCommand(_ => AddEquipment()));
            }
        }

        private RelayCommand _editEquipmentCommand;
        public RelayCommand EditEquipmentCommand
        {
            get
            {
                return _editEquipmentCommand ?? (_editEquipmentCommand = new RelayCommand(
                    _ => EditEquipment(),
                    _ => SelectedEquipment != null));
            }
        }

        private RelayCommand _deleteEquipmentCommand;
        public RelayCommand DeleteEquipmentCommand
        {
            get
            {
                return _deleteEquipmentCommand ?? (_deleteEquipmentCommand = new RelayCommand(
                    _ => DeleteEquipment(),
                    _ => SelectedEquipment != null));
            }
        }

        private void LoadEquipment()
        {
            try
            {
                EquipmentList = new ObservableCollection<Equipment>
        {
            new Equipment { EquipmentID = 1, EquipmentName = "Проектор Epson", InventoryNumber = "INV-001", ClassroomID = 1, Condition = "Отличное" },
            new Equipment { EquipmentID = 2, EquipmentName = "Компьютер Dell", InventoryNumber = "INV-002", ClassroomID = 2, Condition = "Хорошее" },
            new Equipment { EquipmentID = 3, EquipmentName = "Микроскоп", InventoryNumber = "INV-003", ClassroomID = 3, Condition = "Удовлетворительное" }
        };
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки оборудования: {ex.Message}";
            }
        }

        private void AddEquipment()
        {
            var dialog = new EquipmentEditDialog(null, Classrooms.ToList());
            if (dialog.ShowDialog() == true)
            {
                var equipment = dialog.Equipment;
                try
                {
                    equipment.EquipmentID = EquipmentList.Count + 1; 
                    EquipmentList.Add(equipment);
                    StatusMessage = "Оборудование успешно добавлено";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении оборудования: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditEquipment()
        {
            if (SelectedEquipment == null) return;

            var dialog = new EquipmentEditDialog(SelectedEquipment, Classrooms.ToList());
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var index = EquipmentList.IndexOf(SelectedEquipment);
                    EquipmentList[index] = dialog.Equipment;
                    SelectedEquipment = dialog.Equipment;
                    StatusMessage = "Данные оборудования обновлены";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении оборудования: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteEquipment()
        {
            if (SelectedEquipment == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить оборудование {SelectedEquipment.EquipmentName}?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    EquipmentList.Remove(SelectedEquipment);
                    StatusMessage = "Оборудование удалено";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении оборудования: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        #endregion

        #region Методы действий
        private void AddStudent()
        {
            var dialog = new StudentEditDialog(null, Groups.ToList());
            if (dialog.ShowDialog() == true)
            {
                var student = dialog.Student;
                try
                {
                    int newId = _dbHelper.AddStudent(student);
                    student.StudentID = newId;
                    Students.Add(student);
                    StatusMessage = "Студент успешно добавлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении студента: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditStudent()
        {
            if (SelectedStudent == null) return;

            var dialog = new StudentEditDialog(SelectedStudent, Groups.ToList());
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    bool success = _dbHelper.UpdateStudent(dialog.Student);
                    if (success)
                    {
                        var index = Students.IndexOf(SelectedStudent);
                        Students[index] = dialog.Student;
                        SelectedStudent = dialog.Student;
                        StatusMessage = "Данные студента обновлены";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении студента: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteStudent()
        {
            if (SelectedStudent == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить студента {SelectedStudent.FullName}?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = _dbHelper.DeleteStudent(SelectedStudent.StudentID);
                    if (success)
                    {
                        Students.Remove(SelectedStudent);
                        StatusMessage = "Студент удален";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении студента: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddGrade()
        {
            if (SelectedStudent == null) return;

            var dialog = new GradeEditDialog(SelectedStudent.StudentID, Disciplines.ToList());
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    bool success = _dbHelper.AddGrade(dialog.Grade);
                    if (success)
                    {
                        LoadStudentGrades(); 
                        StatusMessage = "Оценка добавлена";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении оценки: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddSchedule()
        {
            if (SelectedGroup == null) return;

            var dialog = new ScheduleEditDialog(
                SelectedGroup.GroupID,
                Groups.ToList(),
                Disciplines.ToList(),
                Teachers.ToList(),
                Classrooms.ToList());

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    if (_dbHelper.ValidateSchedule(dialog.Schedule))
                    {
                        int newId = _dbHelper.AddSchedule(dialog.Schedule);
                        dialog.Schedule.ScheduleID = newId;
                        GroupSchedule.Add(dialog.Schedule);
                        StatusMessage = "Занятие добавлено в расписание";
                    }
                    else
                    {
                        MessageBox.Show("Конфликт расписания! Аудитория уже занята в это время.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении занятия: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddSpecialty()
        {
            var dialog = new SpecialtyEditDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var specialty = dialog.Specialty;
                    int newId = _dbHelper.AddSpecialty(specialty);
                    specialty.SpecialtyID = newId;
                    Specialties.Add(specialty);
                    StatusMessage = "Специальность добавлена";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении специальности: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddDiscipline()
        {
            var dialog = new DisciplineEditDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var discipline = dialog.Discipline;
                    int newId = _dbHelper.AddDiscipline(discipline);
                    discipline.DisciplineID = newId;
                    Disciplines.Add(discipline);
                    StatusMessage = "Дисциплина добавлена";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении дисциплины: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddClassroom()
        {
            var dialog = new ClassroomEditDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var classroom = dialog.Classroom;
                    int newId = _dbHelper.AddClassroom(classroom);
                    classroom.ClassroomID = newId;
                    Classrooms.Add(classroom);
                    StatusMessage = "Аудитория добавлена";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении аудитории: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        #endregion

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Dispose()
        {
            _dbHelper?.Dispose();
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}