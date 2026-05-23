using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using PersonnelNotifier.Views;

namespace PersonnelNotifier
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer = new();

        public MainWindow()
        {
            InitializeComponent();
            ShowView("Employees");
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (_, _) => TbDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy   HH:mm:ss");
            _timer.Start();
            TbDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy   HH:mm:ss");
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
                ShowView(btn.Tag?.ToString() ?? "");
        }

        private void ShowView(string view)
        {
            // Сброс стилей всех кнопок
            BtnEmployees.Style     = (Style)Resources["NavButton"];
            BtnNotifications.Style = (Style)Resources["NavButton"];
            BtnScheduler.Style     = (Style)Resources["NavButton"];
            BtnLog.Style           = (Style)Resources["NavButton"];

            switch (view)
            {
                case "Employees":
                    MainContent.Content = new EmployeesView();
                    TbPageTitle.Text    = "Сотрудники";
                    BtnEmployees.Style  = (Style)Resources["NavButtonActive"];
                    break;
                case "Notifications":
                    MainContent.Content    = new NotificationsView();
                    TbPageTitle.Text       = "Уведомления";
                    BtnNotifications.Style = (Style)Resources["NavButtonActive"];
                    break;
                case "Scheduler":
                    MainContent.Content = new SchedulerView();
                    TbPageTitle.Text    = "Расписание";
                    BtnScheduler.Style  = (Style)Resources["NavButtonActive"];
                    break;
                case "Log":
                    MainContent.Content = new LogView();
                    TbPageTitle.Text    = "Журнал уведомлений";
                    BtnLog.Style        = (Style)Resources["NavButtonActive"];
                    break;
            }
        }
    }
}
