using System.Windows;
using System.Windows.Controls;

namespace PersonnelNotifier.Dialogs
{
    public partial class AddNotificationWindow : Window
    {
        public AddNotificationWindow() => InitializeComponent();

        private void RecipientType_Changed(object sender, RoutedEventArgs e)
        {
            if (CbRecipient == null) return;
            CbRecipient.Visibility = (RbDept.IsChecked == true || RbEmp.IsChecked == true)
                ? Visibility.Visible : Visibility.Collapsed;

            if (RbEmp.IsChecked == true)
            {
                CbRecipient.Items.Clear();
                CbRecipient.Items.Add(new ComboBoxItem { Content = "Иванов И.И." });
                CbRecipient.Items.Add(new ComboBoxItem { Content = "Петров В.С." });
                CbRecipient.Items.Add(new ComboBoxItem { Content = "Сидорова А.Н." });
                CbRecipient.Items.Add(new ComboBoxItem { Content = "Козлов Д.А." });
            }
            else if (RbDept.IsChecked == true)
            {
                CbRecipient.Items.Clear();
                CbRecipient.Items.Add(new ComboBoxItem { Content = "ИТ-отдел" });
                CbRecipient.Items.Add(new ComboBoxItem { Content = "HR-отдел" });
                CbRecipient.Items.Add(new ComboBoxItem { Content = "Бухгалтерия" });
                CbRecipient.Items.Add(new ComboBoxItem { Content = "Юридический отдел" });
            }
        }

        private void ScheduleType_Changed(object sender, RoutedEventArgs e)
        {
            if (TbDate == null) return;
            TbDate.IsEnabled = (RbOnce?.IsChecked == true);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Уведомление создано и поставлено в расписание.",
                            "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}
