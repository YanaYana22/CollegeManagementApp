using System;
using System.Windows;
using CollegeManagementApp.ViewModels;

namespace CollegeManagementApp
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            DayFilterComboBox.ItemsSource = new string[]
            {
        "Понедельник",
        "Вторник",
        "Среда",
        "Четверг",
        "Пятница",
        "Суббота"
            };
            DayFilterComboBox.SelectedIndex = 0;

            Closing += (s, e) => _viewModel.Dispose();
        }

        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                    FileName = $"Отчет_{DateTime.Now:yyyyMMdd_HHmm}.csv"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    MessageBox.Show($"Функция экспорта в Excel будет реализована позже.\nФайл: {saveFileDialog.FileName}",
                        "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}