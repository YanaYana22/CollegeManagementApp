using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class DisciplineEditDialog : Window
    {
        public Discipline Discipline { get; private set; }

        public DisciplineEditDialog()
        {
            InitializeComponent();
            DataContext = this;

            Discipline = new Discipline
            {
                Hours = 108,
                SemesterCount = 1
            };

            Title = "Добавление дисциплины";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Discipline.DisciplineCode) ||
                string.IsNullOrWhiteSpace(Discipline.DisciplineName))
            {
                MessageBox.Show("Код и название дисциплины обязательны", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Discipline.Hours <= 0)
            {
                MessageBox.Show("Количество часов должно быть больше 0", "Ошибка",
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