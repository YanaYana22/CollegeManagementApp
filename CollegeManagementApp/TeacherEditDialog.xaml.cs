using System;
using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class TeacherEditDialog : Window
    {
        public Teacher Teacher { get; private set; }

        public TeacherEditDialog(Teacher teacher = null)
        {
            InitializeComponent();

            if (teacher == null)
            {
                Teacher = new Teacher
                {
                    HireDate = DateTime.Now,
                    IsActive = true
                };
                Title = "Добавление нового преподавателя";

                HireDatePicker.SelectedDate = Teacher.HireDate;
                IsActiveCheckBox.IsChecked = true;
            }
            else
            {
                Teacher = teacher;
                Title = "Редактирование преподавателя";

                LastNameTextBox.Text = Teacher.LastName;
                FirstNameTextBox.Text = Teacher.FirstName;
                MiddleNameTextBox.Text = Teacher.MiddleName;
                PositionTextBox.Text = Teacher.Position;
                HireDatePicker.SelectedDate = Teacher.HireDate;
                IsActiveCheckBox.IsChecked = Teacher.IsActive;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Teacher.LastName = LastNameTextBox.Text?.Trim();
            Teacher.FirstName = FirstNameTextBox.Text?.Trim();
            Teacher.MiddleName = MiddleNameTextBox.Text?.Trim();
            Teacher.Position = PositionTextBox.Text?.Trim();

            if (string.IsNullOrWhiteSpace(Teacher.LastName) || string.IsNullOrWhiteSpace(Teacher.FirstName))
            {
                MessageBox.Show("Фамилия и имя обязательны для заполнения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(Teacher.Position))
            {
                MessageBox.Show("Должность обязательна", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (HireDatePicker.SelectedDate.HasValue)
            {
                Teacher.HireDate = HireDatePicker.SelectedDate.Value;
            }
            else
            {
                MessageBox.Show("Дата приема обязательна", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Teacher.IsActive = IsActiveCheckBox.IsChecked ?? false;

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