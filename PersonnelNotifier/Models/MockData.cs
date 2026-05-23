using System;
using System.Collections.ObjectModel;

namespace PersonnelNotifier.Models
{
    // ── Модели ──────────────────────────────────────────────
    public class Employee
    {
        public int    EmployeeID   { get; set; }
        public string LastName     { get; set; } = "";
        public string FirstName    { get; set; } = "";
        public string MiddleName   { get; set; } = "";
        public string FullName     => $"{LastName} {FirstName} {MiddleName}".Trim();
        public string Department   { get; set; } = "";
        public string Position     { get; set; } = "";
        public string Email        { get; set; } = "";
        public string Phone        { get; set; } = "";
        public string HireDate     { get; set; } = "";
        public bool   IsActive     { get; set; } = true;
        public string StatusText   => IsActive ? "Активен" : "Неактивен";
    }

    public class Notification
    {
        public int    NotificationID { get; set; }
        public string Title          { get; set; } = "";
        public string Body           { get; set; } = "";
        public string Category       { get; set; } = "";
        public string Priority       { get; set; } = "";
        public string CreatedAt      { get; set; } = "";
    }

    public class ScheduleTask
    {
        public int    ScheduleID      { get; set; }
        public string NotificationTitle { get; set; } = "";
        public string RecipientType   { get; set; } = "";
        public string Recipient       { get; set; } = "";
        public string ScheduleType    { get; set; } = "";
        public string ExecuteAt       { get; set; } = "";
        public string Status          { get; set; } = "";
        public string LastExecuted    { get; set; } = "";
    }

    public class LogEntry
    {
        public int    LogID        { get; set; }
        public string SentAt       { get; set; } = "";
        public string Recipient    { get; set; } = "";
        public string Department   { get; set; } = "";
        public string Title        { get; set; } = "";
        public string Category     { get; set; } = "";
        public string Status       { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
    }

    // ── Тестовые данные ─────────────────────────────────────
    public static class MockData
    {
        public static ObservableCollection<Employee> Employees =>
            new ObservableCollection<Employee>
            {
                new Employee { EmployeeID=1, LastName="Иванов",   FirstName="Иван",     MiddleName="Иванович",   Department="ИТ-отдел",    Position="Ведущий инженер-программист", Email="i.ivanov@corp.ru",   Phone="+7 (495) 123-45-61", HireDate="01.03.2021", IsActive=true  },
                new Employee { EmployeeID=2, LastName="Петров",   FirstName="Василий",  MiddleName="Сергеевич",  Department="ИТ-отдел",    Position="Менеджер проекта",            Email="v.petrov@corp.ru",   Phone="+7 (495) 123-45-62", HireDate="15.06.2020", IsActive=true  },
                new Employee { EmployeeID=3, LastName="Сидорова", FirstName="Анна",     MiddleName="Николаевна", Department="HR-отдел",    Position="HR-специалист",               Email="a.sidorova@corp.ru", Phone="+7 (495) 123-45-63", HireDate="10.01.2022", IsActive=true  },
                new Employee { EmployeeID=4, LastName="Козлов",   FirstName="Дмитрий",  MiddleName="Андреевич",  Department="Бухгалтерия", Position="Главный бухгалтер",           Email="d.kozlov@corp.ru",   Phone="+7 (495) 123-45-64", HireDate="05.09.2019", IsActive=true  },
                new Employee { EmployeeID=5, LastName="Морозова", FirstName="Елена",    MiddleName="Петровна",   Department="HR-отдел",    Position="Руководитель HR",             Email="e.morozova@corp.ru", Phone="+7 (495) 123-45-65", HireDate="20.11.2018", IsActive=true  },
                new Employee { EmployeeID=6, LastName="Волков",   FirstName="Алексей",  MiddleName="Викторович", Department="ИТ-отдел",    Position="Системный администратор",     Email="a.volkov@corp.ru",   Phone="+7 (495) 123-45-66", HireDate="12.04.2022", IsActive=true  },
                new Employee { EmployeeID=7, LastName="Новикова", FirstName="Мария",    MiddleName="Дмитриевна", Department="Бухгалтерия", Position="Бухгалтер",                   Email="m.novikova@corp.ru", Phone="+7 (495) 123-45-67", HireDate="03.07.2021", IsActive=true  },
                new Employee { EmployeeID=8, LastName="Фёдоров",  FirstName="Сергей",   MiddleName="Олегович",   Department="ИТ-отдел",    Position="Аналитик данных",             Email="s.fedorov@corp.ru",  Phone="+7 (495) 123-45-68", HireDate="28.02.2023", IsActive=true  },
                new Employee { EmployeeID=9, LastName="Белова",   FirstName="Татьяна",  MiddleName="Александровна", Department="Юридический отдел", Position="Юрисконсульт",      Email="t.belova@corp.ru",   Phone="+7 (495) 123-45-69", HireDate="14.08.2020", IsActive=true  },
                new Employee { EmployeeID=10,LastName="Смирнов",  FirstName="Николай",  MiddleName="Вячеславович",Department="Юридический отдел", Position="Старший юрист",        Email="n.smirnov@corp.ru",  Phone="+7 (495) 123-45-70", HireDate="07.05.2017", IsActive=false },
            };

        public static ObservableCollection<Notification> Notifications =>
            new ObservableCollection<Notification>
            {
                new Notification { NotificationID=1, Title="Приглашение на плановое совещание",          Category="Общее",        Priority="Обычный",  CreatedAt="20.05.2026", Body="Уважаемые коллеги! Приглашаем вас на плановое совещание, которое состоится 22 мая 2026 г. в 10:00 в конференц-зале № 2 (3 этаж). Просим подтвердить участие." },
                new Notification { NotificationID=2, Title="Приказ № 14 от 20.05.2026 об отпусках",      Category="Приказ",       Priority="Высокий",  CreatedAt="20.05.2026", Body="Во исполнение трудового законодательства РФ приказываю утвердить график очередных отпусков на 2026 год согласно приложению." },
                new Notification { NotificationID=3, Title="Напоминание: сдача ежемесячного отчёта",     Category="Напоминание",  Priority="Обычный",  CreatedAt="19.05.2026", Body="Напоминаем, что срок сдачи ежемесячного отчёта — 25 мая 2026 г. Просим своевременно передать документы в бухгалтерию." },
                new Notification { NotificationID=4, Title="Техническое обслуживание серверов 23.05",    Category="Техническое",  Priority="Высокий",  CreatedAt="18.05.2026", Body="23 мая 2026 г. с 22:00 до 02:00 будут проводиться регламентные работы. Корпоративная почта и внутренние сервисы будут недоступны." },
                new Notification { NotificationID=5, Title="Еженедельный дайджест новостей компании",    Category="Общее",        Priority="Низкий",   CreatedAt="17.05.2026", Body="Добрый день! Представляем еженедельный обзор ключевых событий компании за прошедшую неделю." },
                new Notification { NotificationID=6, Title="Поздравление с Днём рождения",               Category="Общее",        Priority="Низкий",   CreatedAt="15.05.2026", Body="Уважаемый коллега! Коллектив компании поздравляет вас с Днём рождения и желает здоровья и профессиональных успехов." },
            };

        public static ObservableCollection<ScheduleTask> ScheduleTasks =>
            new ObservableCollection<ScheduleTask>
            {
                new ScheduleTask { ScheduleID=1, NotificationTitle="Приглашение на плановое совещание", RecipientType="Все сотрудники",   Recipient="—",              ScheduleType="Разово",       ExecuteAt="22.05.2026 09:00", Status="Активна",    LastExecuted="—" },
                new ScheduleTask { ScheduleID=2, NotificationTitle="Еженедельный дайджест",             RecipientType="Все сотрудники",   Recipient="—",              ScheduleType="Еженедельно",  ExecuteAt="26.05.2026 08:00", Status="Активна",    LastExecuted="19.05.2026 08:00" },
                new ScheduleTask { ScheduleID=3, NotificationTitle="Напоминание: сдача отчёта",         RecipientType="Подразделение",    Recipient="Бухгалтерия",    ScheduleType="Ежемесячно",   ExecuteAt="25.05.2026 09:00", Status="Активна",    LastExecuted="25.04.2026 09:00" },
                new ScheduleTask { ScheduleID=4, NotificationTitle="Техническое обслуживание серверов", RecipientType="Все сотрудники",   Recipient="—",              ScheduleType="Разово",       ExecuteAt="23.05.2026 21:00", Status="Активна",    LastExecuted="—" },
                new ScheduleTask { ScheduleID=5, NotificationTitle="Приказ № 14 об отпусках",           RecipientType="Все сотрудники",   Recipient="—",              ScheduleType="Разово",       ExecuteAt="20.05.2026 08:00", Status="Выполнена",  LastExecuted="20.05.2026 08:00" },
                new ScheduleTask { ScheduleID=6, NotificationTitle="Поздравление с Днём рождения",      RecipientType="Сотрудник",        Recipient="Петров В.С.",    ScheduleType="Разово",       ExecuteAt="01.06.2026 09:00", Status="Активна",    LastExecuted="—" },
            };

        public static ObservableCollection<LogEntry> LogEntries =>
            new ObservableCollection<LogEntry>
            {
                new LogEntry { LogID=1,  SentAt="21.05.2026 09:00", Recipient="Иванов И.И.",    Department="ИТ-отдел",          Title="Приглашение на плановое совещание", Category="Общее",       Status="Успех",  ErrorMessage="" },
                new LogEntry { LogID=2,  SentAt="21.05.2026 09:00", Recipient="Петров В.С.",    Department="ИТ-отдел",          Title="Приглашение на плановое совещание", Category="Общее",       Status="Успех",  ErrorMessage="" },
                new LogEntry { LogID=3,  SentAt="21.05.2026 09:00", Recipient="Сидорова А.Н.",  Department="HR-отдел",          Title="Приглашение на плановое совещание", Category="Общее",       Status="Успех",  ErrorMessage="" },
                new LogEntry { LogID=4,  SentAt="21.05.2026 09:00", Recipient="Козлов Д.А.",    Department="Бухгалтерия",       Title="Приглашение на плановое совещание", Category="Общее",       Status="Успех",  ErrorMessage="" },
                new LogEntry { LogID=5,  SentAt="20.05.2026 08:00", Recipient="Иванов И.И.",    Department="ИТ-отдел",          Title="Приказ № 14 об отпусках",          Category="Приказ",      Status="Успех",  ErrorMessage="" },
                new LogEntry { LogID=6,  SentAt="20.05.2026 08:00", Recipient="Петров В.С.",    Department="ИТ-отдел",          Title="Приказ № 14 об отпусках",          Category="Приказ",      Status="Успех",  ErrorMessage="" },
                new LogEntry { LogID=7,  SentAt="20.05.2026 08:00", Recipient="Сидорова А.Н.",  Department="HR-отдел",          Title="Приказ № 14 об отпусках",          Category="Приказ",      Status="Ошибка", ErrorMessage="Connection timeout: невозможно подключиться к mail.corp.ru:465. Выполнено 3 попытки." },
                new LogEntry { LogID=8,  SentAt="20.05.2026 08:00", Recipient="Козлов Д.А.",    Department="Бухгалтерия",       Title="Приказ № 14 об отпусках",          Category="Приказ",      Status="Успех",  ErrorMessage="" },
                new LogEntry { LogID=9,  SentAt="19.05.2026 08:00", Recipient="Волков А.В.",    Department="ИТ-отдел",          Title="Еженедельный дайджест",            Category="Общее",       Status="Успех",  ErrorMessage="" },
                new LogEntry { LogID=10, SentAt="19.05.2026 08:00", Recipient="Морозова Е.П.",  Department="HR-отдел",          Title="Еженедельный дайджест",            Category="Общее",       Status="Успех",  ErrorMessage="" },
                new LogEntry { LogID=11, SentAt="19.05.2026 08:00", Recipient="Новикова М.Д.",  Department="Бухгалтерия",       Title="Еженедельный дайджест",            Category="Общее",       Status="Ошибка", ErrorMessage="SmtpException: Authentication failed. Invalid credentials for m.novikova@corp.ru" },
                new LogEntry { LogID=12, SentAt="18.05.2026 17:00", Recipient="Фёдоров С.О.",   Department="ИТ-отдел",          Title="Техническое обслуживание",         Category="Техническое", Status="Успех",  ErrorMessage="" },
            };

        public static string[] Departments => new[]
        {
            "ИТ-отдел", "HR-отдел", "Бухгалтерия", "Юридический отдел", "Отдел продаж"
        };

        public static string[] Categories => new[]
        {
            "Общее", "Приказ", "Напоминание", "Техническое"
        };

        public static string[] Priorities => new[]
        {
            "Низкий", "Обычный", "Высокий"
        };

        public static string[] ScheduleTypes => new[]
        {
            "Разово", "Ежедневно", "Еженедельно", "Ежемесячно"
        };

        public static string[] RecipientTypes => new[]
        {
            "Все сотрудники", "Подразделение", "Сотрудник"
        };
    }
}
