using System.Windows;
using System.Windows.Controls;
using PersonnelNotifier.Models;

namespace PersonnelNotifier.Views
{
    public partial class LogView : UserControl
    {
        public LogView()
        {
            InitializeComponent();
            DgLog.ItemsSource = MockData.LogEntries;
        }

        private void DgLog_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgLog.SelectedItem is LogEntry entry && !string.IsNullOrEmpty(entry.ErrorMessage))
            {
                ErrorDetailPanel.Visibility = Visibility.Visible;
                TbErrorMsg.Text = entry.ErrorMessage;
            }
            else
            {
                ErrorDetailPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Журнал экспортирован в файл Log_21052026.csv",
                            "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
