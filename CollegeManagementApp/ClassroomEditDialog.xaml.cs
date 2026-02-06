using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class ClassroomEditDialog : Window
    {
        public Classroom Classroom { get; private set; }

        public ClassroomEditDialog()
        {
            InitializeComponent();
            DataContext = this;

            Classroom = new Classroom
            {
                RoomType = "Лекционная",
                Capacity = 30
            };

            Title = "Добавление аудитории";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Classroom.RoomNumber))
            {
                MessageBox.Show("Номер аудитории обязателен", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Classroom.Capacity <= 0)
            {
                MessageBox.Show("Вместимость должна быть больше 0", "Ошибка",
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