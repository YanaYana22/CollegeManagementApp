using System;
using System.Collections.Generic;
using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class ScheduleEditDialog : Window
    {
        public Schedule Schedule { get; private set; }
        public List<Discipline> AvailableDisciplines { get; set; }
        public List<Teacher> AvailableTeachers { get; set; }
        public List<Classroom> AvailableClassrooms { get; set; }

        private int _groupId;

        public ScheduleEditDialog(int groupId, List<StudyGroup> groups,
            List<Discipline> disciplines, List<Teacher> teachers, List<Classroom> classrooms)
        {
            InitializeComponent();

            _groupId = groupId;
            AvailableDisciplines = disciplines;
            AvailableTeachers = teachers;
            AvailableClassrooms = classrooms;

            DayComboBox.ItemsSource = new List<string>
{
    "Понедельник",
    "Вторник",
    "Среда",
    "Четверг",
    "Пятница",
    "Суббота"
};
            DayComboBox.SelectedIndex = 0;

            var selectedGroup = groups.Find(g => g.GroupID == groupId);
            GroupNameText.Text = selectedGroup?.GroupName ?? "Неизвестная группа";

            DisciplineComboBox.ItemsSource = AvailableDisciplines;
            TeacherComboBox.ItemsSource = AvailableTeachers;
            ClassroomComboBox.ItemsSource = AvailableClassrooms;

            if (DisciplineComboBox.Items.Count > 0)
                DisciplineComboBox.SelectedIndex = 0;

            if (TeacherComboBox.Items.Count > 0)
                TeacherComboBox.SelectedIndex = 0;

            if (ClassroomComboBox.Items.Count > 0)
                ClassroomComboBox.SelectedIndex = 0;

            Schedule = new Schedule
            {
                GroupID = groupId,
                DayOfWeek = 1, 
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 30, 0)
            };

            Title = $"Добавление занятия для группы {GroupNameText.Text}";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Schedule.DayOfWeek = DayComboBox.SelectedIndex + 1; 

            if (TimeSpan.TryParse(StartTimeTextBox.Text, out TimeSpan startTime))
            {
                Schedule.StartTime = startTime;
            }
            else
            {
                MessageBox.Show("Неверный формат времени начала", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TimeSpan.TryParse(EndTimeTextBox.Text, out TimeSpan endTime))
            {
                Schedule.EndTime = endTime;
            }
            else
            {
                MessageBox.Show("Неверный формат времени окончания", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DisciplineComboBox.SelectedValue != null)
            {
                Schedule.DisciplineID = (int)DisciplineComboBox.SelectedValue;
            }

            if (TeacherComboBox.SelectedValue != null)
            {
                Schedule.TeacherID = (int)TeacherComboBox.SelectedValue;
            }

            if (ClassroomComboBox.SelectedValue != null)
            {
                Schedule.ClassroomID = (int)ClassroomComboBox.SelectedValue;
            }

            if (Schedule.DisciplineID == 0)
            {
                MessageBox.Show("Необходимо выбрать дисциплину", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Schedule.TeacherID == 0)
            {
                MessageBox.Show("Необходимо выбрать преподавателя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Schedule.ClassroomID == 0)
            {
                MessageBox.Show("Необходимо выбрать аудиторию", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Schedule.StartTime >= Schedule.EndTime)
            {
                MessageBox.Show("Время начала должно быть меньше времени окончания", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}