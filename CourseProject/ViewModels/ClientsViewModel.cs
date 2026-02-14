using CourseProject.Data;
using CourseProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace CourseProject.ViewModels
{
    public class ClientsViewModel : ViewModelBase
    {
        private ApplicationContext _db;
        public ObservableCollection<Client> Clients { get; set; } = new();

        private Client? _selectedClient;
        public Client? SelectedClient
        {
            get => _selectedClient;
            set { _selectedClient = value; OnPropertyChanged(); }
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public ClientsViewModel()
        {
            _db = new ApplicationContext();
            LoadData();

            AddCommand = new RelayCommand(_ => SelectedClient = new Client());

            SaveCommand = new RelayCommand(_ =>
            {
                if (SelectedClient == null) return;

                if (string.IsNullOrWhiteSpace(SelectedClient.FullName))
                {
                    MessageBox.Show("Введите ФИО клиента!");
                    return;
                }

                if (SelectedClient.Id == 0) _db.Clients.Add(SelectedClient);

                try
                {
                    _db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Клиент успешно сохранен.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
            });

            DeleteCommand = new RelayCommand(_ =>
            {
                if (SelectedClient == null || SelectedClient.Id == 0) return;

                // Проверка: нельзя удалить клиента, если у него есть заказы
                bool hasOrders = _db.Orders.Any(o => o.ClientId == SelectedClient.Id);
                if (hasOrders)
                {
                    MessageBox.Show("Нельзя удалить этого клиента, так как у него есть история заказов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show($"Удалить клиента '{SelectedClient.FullName}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _db.Clients.Remove(SelectedClient);
                    _db.SaveChanges();
                    LoadData();
                    SelectedClient = null; // Сброс выбора
                }
            });
        }

        private void LoadData()
        {
            _db.Clients.Load();
            Clients = _db.Clients.Local.ToObservableCollection();
        }
    }
}