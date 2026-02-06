using CollegeManagementApp.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CollegeManagementApp
{
    public partial class StudentEditDialog : Window
    {
        public Student Student { get; private set; }
        public List<StudyGroup> AvailableGroups { get; set; }

        public StudentEditDialog(Student student, List<StudyGroup> groups)
        {
            InitializeComponent();

            AvailableGroups = groups;
            GroupComboBox.ItemsSource = AvailableGroups;

            if (student == null)
            {
                Student = new Student
                {
                    BirthDate = DateTime.Now.AddYears(-18),
                    EnrollmentDate = DateTime.Now,
                    StudyForm = "Очная",
                    IsActive = true
                };
                Title = "Добавление нового студента";

                if (groups.Count > 0)
                {
                    GroupComboBox.SelectedIndex = 0;
                }
                StudyFormComboBox.SelectedIndex = 0;
                BirthDatePicker.SelectedDate = Student.BirthDate;
                EnrollmentDatePicker.SelectedDate = Student.EnrollmentDate;
                IsActiveCheckBox.IsChecked = true;
            }
            else
            {
                Student = student;
                Title = "Редактирование студента";

                LastNameTextBox.Text = Student.LastName;
                FirstNameTextBox.Text = Student.FirstName;
                MiddleNameTextBox.Text = Student.MiddleName;
                BirthDatePicker.SelectedDate = Student.BirthDate;

                foreach (StudyGroup group in GroupComboBox.Items)
                {
                    if (group.GroupID == Student.GroupID)
                    {
                        GroupComboBox.SelectedItem = group;
                        break;
                    }
                }

                for (int i = 0; i < StudyFormComboBox.Items.Count; i++)
                {
                    if ((StudyFormComboBox.Items[i] as ComboBoxItem)?.Content.ToString() == Student.StudyForm)
                    {
                        StudyFormComboBox.SelectedIndex = i;
                        break;
                    }
                }

                EnrollmentDatePicker.SelectedDate = Student.EnrollmentDate;
                IsActiveCheckBox.IsChecked = Student.IsActive;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Student.LastName = LastNameTextBox.Text?.Trim();
            Student.FirstName = FirstNameTextBox.Text?.Trim();
            Student.MiddleName = MiddleNameTextBox.Text?.Trim();

            if (string.IsNullOrWhiteSpace(Student.LastName) || string.IsNullOrWhiteSpace(Student.FirstName))
            {
                MessageBox.Show("Фамилия и имя обязательны для заполнения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (BirthDatePicker.SelectedDate.HasValue)
            {
                Student.BirthDate = BirthDatePicker.SelectedDate.Value;
            }
            else
            {
                MessageBox.Show("Дата рождения обязательна", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (GroupComboBox.SelectedValue != null)
            {
                Student.GroupID = (int)GroupComboBox.SelectedValue;
            }
            else
            {
                MessageBox.Show("Необходимо выбрать группу", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (StudyFormComboBox.SelectedItem is ComboBoxItem selectedForm)
            {
                Student.StudyForm = selectedForm.Content.ToString();
            }

            if (EnrollmentDatePicker.SelectedDate.HasValue)
            {
                Student.EnrollmentDate = EnrollmentDatePicker.SelectedDate.Value;
            }
            else
            {
                MessageBox.Show("Дата зачисления обязательна", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Student.IsActive = IsActiveCheckBox.IsChecked ?? false;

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