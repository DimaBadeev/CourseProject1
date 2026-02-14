using MaterialDesignThemes.Wpf; // Обязательно добавить этот using
using System.Windows.Input;

namespace CourseProject.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private ViewModelBase _currentView;
        public ViewModelBase CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        // Команды навигации
        public ICommand ShowDashboardCommand { get; }
        public ICommand ShowProductsCommand { get; }
        public ICommand ShowOrdersCommand { get; }
        public ICommand ShowUsersCommand { get; }
        public ICommand ShowClientsCommand { get; }
        public ICommand ShowReportsCommand { get; }
        public ICommand LogoutCommand { get; }

        // Команда темы
        public ICommand ToggleThemeCommand { get; }

        public MainViewModel()
        {
            // Навигация
            ShowDashboardCommand = new RelayCommand(_ => CurrentView = new DashboardViewModel());
            ShowProductsCommand = new RelayCommand(_ => CurrentView = new ProductsViewModel());
            ShowOrdersCommand = new RelayCommand(_ => CurrentView = new OrdersViewModel());
            ShowUsersCommand = new RelayCommand(_ => CurrentView = new UsersViewModel());
            ShowClientsCommand = new RelayCommand(_ => CurrentView = new ClientsViewModel());
            ShowReportsCommand = new RelayCommand(_ => CurrentView = new ReportsViewModel());

            LogoutCommand = new RelayCommand(obj =>
            {
                new CourseProject.Views.LoginWindow().Show();
                if (obj is System.Windows.Window w) w.Close();
            });

            // Логика смены темы
            ToggleThemeCommand = new RelayCommand(obj => ToggleTheme((bool)obj));

            CurrentView = new DashboardViewModel();
        }

        private void ToggleTheme(bool isDark)
        {
            var paletteHelper = new PaletteHelper();
            var theme = paletteHelper.GetTheme();
            theme.SetBaseTheme(isDark ? Theme.Dark : Theme.Light);
            paletteHelper.SetTheme(theme);
        }
    }
}