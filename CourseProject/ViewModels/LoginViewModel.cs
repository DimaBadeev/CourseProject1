using CourseProject.Data;
using CourseProject.Views;
using System.Windows;
using System.Windows.Controls;
using System.Linq;

namespace CourseProject.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private string _login = string.Empty;
        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        public RelayCommand LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(obj =>
            {
                // 1. Получаем объект окна из параметра команды
                var window = obj as Window;
                if (window == null) return;

                // 2. Находим PasswordBox по имени "PBox", которое мы дали в XAML
                var passwordBox = window.FindName("PBox") as PasswordBox;
                if (passwordBox == null) return;

                // Извлекаем реальный пароль
                string actualPassword = passwordBox.Password;

                using (var db = new ApplicationContext())
                {
                    // ВНИМАНИЕ: EnsureDeleted удалит все ваши данные! 
                    // Раскомментируйте ТОЛЬКО если нужно один раз сбросить базу.
                    // db.Database.EnsureDeleted(); 

                    db.Database.EnsureCreated();

                    // 3. Ищем пользователя по логину И актуальному паролю
                    var user = db.Users.FirstOrDefault(u => u.Login == Login && u.Password == actualPassword);

                    if (user != null)
                    {
                        // 4. Если успех — открываем главное окно
                        var mainWindow = new MainWindow();
                        mainWindow.Show();

                        // 5. Закрываем текущее окно авторизации
                        window.Close();
                    }
                    else
                    {
                        MessageBox.Show($"Доступ запрещен! {Login} ввел неверный пароль.");
                    }
                }
            });
        }
    }
}