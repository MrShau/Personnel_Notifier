using System.Windows;
using System.Windows.Controls;
using PersonnelNotifier.Dialogs;
using PersonnelNotifier.Models;

namespace PersonnelNotifier.Views
{
    public partial class EmployeesView : UserControl
    {
        public EmployeesView()
        {
            InitializeComponent();
            DgEmployees.ItemsSource = MockData.Employees;
        }

        private void DgEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = DgEmployees.SelectedItem != null;
            BtnEdit.IsEnabled   = hasSelection;
            BtnDelete.IsEnabled = hasSelection;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new AddEmployeeWindow { Owner = Window.GetWindow(this) };
            dlg.ShowDialog();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new AddEmployeeWindow(isEdit: true) { Owner = Window.GetWindow(this) };
            dlg.ShowDialog();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите деактивировать выбранного сотрудника?\nЗапись останется в архиве.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
                MessageBox.Show("Сотрудник деактивирован (IsActive = 0).", "Готово",
                                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
