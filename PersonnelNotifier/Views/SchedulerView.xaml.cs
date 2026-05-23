using System.Windows;
using System.Windows.Controls;
using PersonnelNotifier.Dialogs;
using PersonnelNotifier.Models;

namespace PersonnelNotifier.Views
{
    public partial class SchedulerView : UserControl
    {
        public SchedulerView()
        {
            InitializeComponent();
            DgTasks.ItemsSource = MockData.ScheduleTasks;
        }

        private void DgTasks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool has = DgTasks.SelectedItem != null;
            BtnPause.IsEnabled      = has;
            BtnDeleteTask.IsEnabled = has;
        }

        private void BtnNewTask_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new AddScheduleWindow { Owner = Window.GetWindow(this) };
            dlg.ShowDialog();
        }
    }
}
