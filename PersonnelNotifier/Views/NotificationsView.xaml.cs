using System.Windows;
using System.Windows.Controls;
using PersonnelNotifier.Dialogs;
using PersonnelNotifier.Models;

namespace PersonnelNotifier.Views
{
    public partial class NotificationsView : UserControl
    {
        public NotificationsView()
        {
            InitializeComponent();
            LbNotifications.ItemsSource = MockData.Notifications;
        }

        private void LbNotifications_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LbNotifications.SelectedItem is Notification n)
            {
                EmptyState.Visibility  = Visibility.Collapsed;
                DetailPanel.Visibility = Visibility.Visible;
                TbNotifTitle.Text = n.Title;
                TbCategory.Text   = n.Category;
                TbPriority.Text   = n.Priority;
                TbBody.Text       = n.Body;
                TbCreated.Text    = $"Создано: {n.CreatedAt}";
                BtnEditNotif.IsEnabled   = true;
                BtnDeleteNotif.IsEnabled = true;
            }
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new AddNotificationWindow { Owner = Window.GetWindow(this) };
            dlg.ShowDialog();
        }

        private void BtnSendNow_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Уведомление поставлено в очередь на немедленную отправку.",
                            "Отправка", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
