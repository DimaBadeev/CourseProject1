using CourseProject.Data;
using CourseProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace CourseProject.ViewModels
{
    public class OrdersViewModel : ViewModelBase
    {
        private ApplicationContext _db;

        public ObservableCollection<Order> Orders { get; set; } = new();
        public ObservableCollection<SupplyRequest> SupplyRequests { get; set; } = new();
        public ObservableCollection<Product> Products { get; set; } = new();
        public ObservableCollection<Client> Clients { get; set; } = new();

        // Поля для создания заказа
        public Product? SelectedProductForOrder { get; set; }
        public Client? SelectedClientForOrder { get; set; }
        public int OrderQuantity { get; set; } = 1;

        public RelayCommand CreateOrderCommand { get; }
        public RelayCommand ProcessSupplyCommand { get; }

        public OrdersViewModel()
        {
            _db = new ApplicationContext();
            LoadData();

            CreateOrderCommand = new RelayCommand(_ => CreateOrder());
            ProcessSupplyCommand = new RelayCommand(_ => ProcessSupply());
        }

        private void LoadData()
        {
            _db.Orders.Include(o => o.Client).Include(o => o.Items).Load();
            Orders = _db.Orders.Local.ToObservableCollection();

            _db.SupplyRequests.Include(s => s.Product).Load();
            SupplyRequests = _db.SupplyRequests.Local.ToObservableCollection();

            _db.Products.Load();
            Products = _db.Products.Local.ToObservableCollection();

            _db.Clients.Load();
            Clients = _db.Clients.Local.ToObservableCollection();
        }

        private void CreateOrder()
        {
            if (SelectedProductForOrder == null || SelectedClientForOrder == null)
            {
                MessageBox.Show("Выберите клиента и товар!");
                return;
            }

            var order = new Order
            {
                ClientId = SelectedClientForOrder.Id,
                OrderDate = DateTime.Now,
                Items = new List<OrderItem> { new OrderItem { ProductId = SelectedProductForOrder.Id, Quantity = OrderQuantity } }
            };

            if (SelectedProductForOrder.CurrentStock >= OrderQuantity)
            {
                SelectedProductForOrder.CurrentStock -= OrderQuantity;
                order.Status = "Completed";
                MessageBox.Show("Заказ оформлен! Товар списан.");
            }
            else
            {
                order.Status = "Waiting";
                int deficit = OrderQuantity - SelectedProductForOrder.CurrentStock;

                var supply = new SupplyRequest
                {
                    ProductId = SelectedProductForOrder.Id,
                    QuantityNeeded = deficit,
                    IsFulfilled = false
                };
                _db.SupplyRequests.Add(supply);

                MessageBox.Show($"Нехватка! Заказ в ожидании. Создана заявка на закупку {deficit} шт.");
            }

            _db.Orders.Add(order);
            _db.SaveChanges();

            // Обновляем списки
            LoadData();
        }

        private void ProcessSupply()
        {
            var unfulfilled = _db.SupplyRequests
                .Where(s => !s.IsFulfilled)
                .Include(s => s.Product)
                .ToList();

            if (!unfulfilled.Any())
            {
                MessageBox.Show("Нет активных заявок на закупку.");
                return;
            }

            foreach (var req in unfulfilled)
            {
                req.IsFulfilled = true;
                if (req.Product != null)
                {
                    req.Product.CurrentStock += req.QuantityNeeded;

                    // Проверка ожидающих заказов
                    var waiting = _db.Orders
                        .Include(o => o.Items)
                        .Where(o => o.Status == "Waiting" && o.Items.Any(i => i.ProductId == req.ProductId))
                        .ToList();

                    if (waiting.Any())
                    {
                        MessageBox.Show($"Товар '{req.Product.Name}' прибыл! Ожидают клиенты: {waiting.Count} чел.");
                    }
                }
            }
            _db.SaveChanges();
            LoadData();
            MessageBox.Show("Поставки приняты на склад.");
        }
    }
}