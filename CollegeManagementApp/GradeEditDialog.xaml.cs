using CollegeManagementApp.Models;
using System;
using System.Collections.Generic;
using System.Windows;

namespace CollegeManagementApp
{
    public partial class GradeEditDialog : Window
    {
        public Grade Grade { get; private set; }
        public List<Discipline> AvailableDisciplines { get; set; }

        public GradeEditDialog(int studentId, List<Discipline> disciplines)
        {
            InitializeComponent();
            DataContext = this;

            AvailableDisciplines = disciplines;

            Grade = new Grade
            {
                StudentID = studentId,
                GradeValue = 5,
                GradeType = "Экзамен",
                GradeDate = DateTime.Now
            };
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (Grade.DisciplineID == 0)
            {
                MessageBox.Show("Необходимо выбрать дисциплину", "Ошибка",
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