using System;
using System.Windows;
using System.Windows.Controls;

namespace CollegeManagementApp
{
    public partial class LibraryEditDialog : Window
    {
        public LibraryItem Item { get; private set; }

        public LibraryEditDialog(LibraryItem item = null)
        {
            InitializeComponent();

            if (item == null)
            {
                Item = new LibraryItem
                {
                    ItemType = "Книга",
                    TotalCopies = 1,
                    AvailableCopies = 1
                };
                Title = "Добавление материала";

                TypeComboBox.SelectedIndex = 0;
            }
            else
            {
                Item = item;
                Title = "Редактирование материала";

                TitleTextBox.Text = Item.Title;
                AuthorTextBox.Text = Item.Author;
                ISBNTextBox.Text = Item.ISBN;
                TotalCopiesTextBox.Text = Item.TotalCopies.ToString();
                AvailableCopiesTextBox.Text = Item.AvailableCopies.ToString();

                for (int i = 0; i < TypeComboBox.Items.Count; i++)
                {
                    if ((TypeComboBox.Items[i] as ComboBoxItem)?.Content.ToString() == Item.ItemType)
                    {
                        TypeComboBox.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Item.Title = TitleTextBox.Text?.Trim();
            Item.Author = AuthorTextBox.Text?.Trim();
            Item.ISBN = ISBNTextBox.Text?.Trim();

            if (string.IsNullOrWhiteSpace(Item.Title))
            {
                MessageBox.Show("Название обязательно", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(Item.Author))
            {
                MessageBox.Show("Автор обязателен", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TypeComboBox.SelectedItem is ComboBoxItem selectedType)
            {
                Item.ItemType = selectedType.Content.ToString();
            }

            if (int.TryParse(TotalCopiesTextBox.Text, out int totalCopies))
            {
                Item.TotalCopies = totalCopies;
            }
            else
            {
                MessageBox.Show("Неверное количество экземпляров", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (int.TryParse(AvailableCopiesTextBox.Text, out int availableCopies))
            {
                Item.AvailableCopies = availableCopies;
            }
            else
            {
                MessageBox.Show("Неверное количество доступных экземпляров", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Item.AvailableCopies > Item.TotalCopies)
            {
                MessageBox.Show("Доступных экземпляров не может быть больше общего количества", "Ошибка",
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
}