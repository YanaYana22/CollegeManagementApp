using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class SpecialtyEditDialog : Window
    {
        public Specialty Specialty { get; private set; }

        public SpecialtyEditDialog()
        {
            InitializeComponent();
            DataContext = this;

            Specialty = new Specialty
            {
                StudyDurationYears = 3
            };

            Title = "Добавление специальности";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Specialty.SpecialtyCode) ||
                string.IsNullOrWhiteSpace(Specialty.SpecialtyName) ||
                string.IsNullOrWhiteSpace(Specialty.Qualification))
            {
                MessageBox.Show("Все поля обязательны для заполнения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Specialty.StudyDurationYears <= 0)
            {
                MessageBox.Show("Срок обучения должен быть больше 0", "Ошибка",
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