using CourseProject.Data;
using CourseProject.Views; // <--- ЭТО РЕШАЕТ ОШИБКУ CS0246
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace CourseProject.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        // Инициализируем свойства, чтобы убрать предупреждения CS8618
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public RelayCommand LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(obj =>
            {
                using (var db = new ApplicationContext())
                {
                    db.Database.EnsureCreated();

                    var user = db.Users.FirstOrDefault(u => u.Login == Login && u.Password == Password);
                    if (user != null)
                    {
                        // Теперь MainWindow видно благодаря using CourseProject.Views;
                        var mainWindow = new MainWindow();
                        mainWindow.Show();

                        if (obj is Window window) window.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль! (Попробуйте admin/123)");
                    }
                }
            });
        }
    }
}