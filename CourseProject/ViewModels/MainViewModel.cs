using CourseProject.Data;
using CourseProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using LiveCharts;
using LiveCharts.Wpf;

namespace CourseProject.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private ApplicationContext _db;

        // Инициализируем коллекции сразу, чтобы убрать предупреждения CS8618
        public ObservableCollection<Product> Products { get; set; } = new();
        public ObservableCollection<Order> Orders { get; set; } = new();
        public ObservableCollection<SupplyRequest> SupplyRequests { get; set; } = new();

        public SeriesCollection ChartSeries { get; set; } = new();
        public List<string> ChartLabels { get; set; } = new();

        // Добавляем '?', так как товар может быть не выбран
        public Product? SelectedProduct { get; set; }
        public int OrderQuantity { get; set; } = 1;

        public RelayCommand CreateOrderCommand { get; }
        public RelayCommand ProcessSupplyCommand { get; }

        public MainViewModel()
        {
            _db = new ApplicationContext();
            _db.Database.EnsureCreated();
            LoadData();

            CreateOrderCommand = new RelayCommand(_ => CreateOrder());
            ProcessSupplyCommand = new RelayCommand(_ => ProcessSupply());

            GenerateChart();
        }

        private void LoadData()
        {
            _db.Products.Include(p => p.Category).Load();
            Products = _db.Products.Local.ToObservableCollection();

            _db.Orders.Include(o => o.Client).Include(o => o.Items).Load();
            Orders = _db.Orders.Local.ToObservableCollection();

            _db.SupplyRequests.Include(s => s.Product).Load();
            SupplyRequests = _db.SupplyRequests.Local.ToObservableCollection();
        }

        private void CreateOrder()
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            var order = new Order
            {
                ClientId = 1,
                OrderDate = DateTime.Now,
                Items = new List<OrderItem> { new OrderItem { ProductId = SelectedProduct.Id, Quantity = OrderQuantity } }
            };

            if (SelectedProduct.CurrentStock >= OrderQuantity)
            {
                SelectedProduct.CurrentStock -= OrderQuantity;
                order.Status = "Completed";
                MessageBox.Show("Заказ успешно оформлен!");
            }
            else
            {
                order.Status = "Waiting";
                int deficit = OrderQuantity - SelectedProduct.CurrentStock;

                var supply = new SupplyRequest
                {
                    ProductId = SelectedProduct.Id,
                    QuantityNeeded = deficit,
                    IsFulfilled = false
                };
                _db.SupplyRequests.Add(supply);

                MessageBox.Show($"Нехватка товара! Заказ в ожидании. Сформирована заявка на закупку {deficit} шт.");
            }

            _db.Orders.Add(order);
            _db.SaveChanges();

            OnPropertyChanged(nameof(Orders));
            OnPropertyChanged(nameof(Products));
            OnPropertyChanged(nameof(SupplyRequests));
            GenerateChart();
        }

        private void ProcessSupply()
        {
            var supplies = _db.SupplyRequests.Where(s => !s.IsFulfilled).Include(s => s.Product).ToList();

            if (!supplies.Any())
            {
                MessageBox.Show("Нет активных заявок на закупку.");
                return;
            }

            foreach (var sup in supplies)
            {
                sup.IsFulfilled = true;

                // Проверка на null (решает CS8602)
                if (sup.Product != null)
                {
                    sup.Product.CurrentStock += sup.QuantityNeeded;

                    var waitingOrders = _db.Orders
                        .Include(o => o.Items)
                        .Where(o => o.Status == "Waiting" && o.Items.Any(i => i.ProductId == sup.ProductId))
                        .ToList();

                    if (waitingOrders.Any())
                    {
                        MessageBox.Show($"Товар '{sup.Product.Name}' поступил! Заявок в ожидании: {waitingOrders.Count}.");
                    }
                }
            }
            _db.SaveChanges();

            OnPropertyChanged(nameof(Products));
            OnPropertyChanged(nameof(SupplyRequests));
            MessageBox.Show("Все поставки приняты на склад.");
        }

        private void GenerateChart()
        {
            var data = _db.Orders
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .OrderBy(x => x.Month)
                .ToList();

            ChartSeries = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Заказы",
                    Values = new ChartValues<int>(data.Select(x => x.Count))
                }
            };
            ChartLabels = data.Select(x => x.Month.ToString()).ToList();
            OnPropertyChanged(nameof(ChartSeries));
            OnPropertyChanged(nameof(ChartLabels));
        }
    }
}