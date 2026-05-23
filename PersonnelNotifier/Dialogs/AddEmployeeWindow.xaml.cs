using System.Windows;

namespace PersonnelNotifier.Dialogs
{
    public partial class AddEmployeeWindow : Window
    {
        private readonly bool _isEdit;

        public AddEmployeeWindow(bool isEdit = false)
        {
            InitializeComponent();
            _isEdit = isEdit;
            if (isEdit)
            {
                TbDialogTitle.Text = "✎  Редактирование сотрудника";
                Title = "Редактирование сотрудника";
                // Заполняем тестовыми данными
                TbLastName.Text   = "Сидорова";
                TbFirstName.Text  = "Анна";
                TbMiddleName.Text = "Николаевна";
                TbPosition.Text   = "HR-специалист";
                TbEmail.Text      = "a.sidorova@corp.ru";
                TbPhone.Text      = "+7 (495) 123-45-63";
                TbHireDate.Text   = "10.01.2022";
                CbDept.SelectedIndex = 1;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbLastName.Text) ||
                string.IsNullOrWhiteSpace(TbFirstName.Text) ||
                string.IsNullOrWhiteSpace(TbEmail.Text))
            {
                MessageBox.Show("Заполните все обязательные поля (*).",
                                "Ошибка валидации",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MessageBox.Show(_isEdit ? "Данные сотрудника обновлены." : "Сотрудник добавлен в систему.",
                            "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}
