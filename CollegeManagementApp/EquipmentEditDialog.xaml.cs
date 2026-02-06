using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class EquipmentEditDialog : Window
    {
        public Equipment Equipment { get; private set; }
        public List<Classroom> AvailableClassrooms { get; set; }

        public EquipmentEditDialog(Equipment equipment = null, List<Classroom> classrooms = null)
        {
            InitializeComponent();

            AvailableClassrooms = classrooms ?? new List<Classroom>();

            var emptyClassroom = new Classroom { ClassroomID = 0, RoomNumber = "Не установлено" };
            var classroomList = new List<Classroom> { emptyClassroom };
            classroomList.AddRange(AvailableClassrooms);

            ClassroomComboBox.ItemsSource = classroomList;
            ClassroomComboBox.DisplayMemberPath = "RoomNumber";
            ClassroomComboBox.SelectedValuePath = "ClassroomID";

            if (equipment == null)
            {
                Equipment = new Equipment
                {
                    PurchaseDate = DateTime.Now,
                    Condition = "Отличное"
                };
                Title = "Добавление оборудования";

                PurchaseDatePicker.SelectedDate = Equipment.PurchaseDate;
                ConditionComboBox.SelectedIndex = 0;
                ClassroomComboBox.SelectedIndex = 0;
            }
            else
            {
                Equipment = equipment;
                Title = "Редактирование оборудования";

                NameTextBox.Text = Equipment.EquipmentName;
                InventoryTextBox.Text = Equipment.InventoryNumber;
                PurchaseDatePicker.SelectedDate = Equipment.PurchaseDate;

                for (int i = 0; i < ConditionComboBox.Items.Count; i++)
                {
                    if ((ConditionComboBox.Items[i] as ComboBoxItem)?.Content.ToString() == Equipment.Condition)
                    {
                        ConditionComboBox.SelectedIndex = i;
                        break;
                    }
                }

                foreach (Classroom classroom in ClassroomComboBox.Items)
                {
                    if (classroom.ClassroomID == Equipment.ClassroomID)
                    {
                        ClassroomComboBox.SelectedItem = classroom;
                        break;
                    }
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Equipment.EquipmentName = NameTextBox.Text?.Trim();
            Equipment.InventoryNumber = InventoryTextBox.Text?.Trim();

            if (string.IsNullOrWhiteSpace(Equipment.EquipmentName))
            {
                MessageBox.Show("Название оборудования обязательно", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(Equipment.InventoryNumber))
            {
                MessageBox.Show("Инвентарный номер обязателен", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ClassroomComboBox.SelectedValue != null)
            {
                Equipment.ClassroomID = (int)ClassroomComboBox.SelectedValue;
            }

            if (PurchaseDatePicker.SelectedDate.HasValue)
            {
                Equipment.PurchaseDate = PurchaseDatePicker.SelectedDate.Value;
            }
            else
            {
                MessageBox.Show("Дата приобретения обязательна", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ConditionComboBox.SelectedItem is ComboBoxItem selectedCondition)
            {
                Equipment.Condition = selectedCondition.Content.ToString();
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

    public class Equipment
    {
        public int EquipmentID { get; set; }
        public string EquipmentName { get; set; }
        public string InventoryNumber { get; set; }
        public int ClassroomID { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Condition { get; set; }
        public string ClassroomNumber { get; set; }
    }
}