using System.Windows;
using System.Windows.Controls;

namespace PersonnelNotifier.Dialogs
{
    public partial class AddScheduleWindow : Window
    {
        public AddScheduleWindow() => InitializeComponent();

        private void RecipientType_Changed(object sender, RoutedEventArgs e)
        {
            if (CbRecipient == null) return;
            CbRecipient.Visibility = (RbDept?.IsChecked == true || RbEmp?.IsChecked == true)
                ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ScheduleType_Changed(object sender, RoutedEventArgs e)
        {
            if (TbDate == null || LblDate == null) return;
            if (RbOnce?.IsChecked == true)
            {
                LblDate.Text     = "Дата выполнения *";
                TbDate.IsEnabled = true;
            }
            else
            {
                LblDate.Text     = "Дата первого запуска";
                TbDate.IsEnabled = true;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Задача расписания создана и активирована.",
                            "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}
