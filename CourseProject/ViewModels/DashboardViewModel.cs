using CourseProject.Data;
using LiveCharts;
using LiveCharts.Wpf;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace CourseProject.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int LowStockCount { get; set; }

        public SeriesCollection ChartSeries { get; set; } = new();
        public ObservableCollection<string> ChartLabels { get; set; } = new();

        public DashboardViewModel()
        {
            using (var db = new ApplicationContext())
            {
                TotalOrders = db.Orders.Count();
                PendingOrders = db.Orders.Count(o => o.Status == "Waiting");
                LowStockCount = db.Products.AsEnumerable().Count(p => p.IsLowStock);

                var data = db.Orders
                    .Where(o => o.OrderDate.Year == DateTime.Now.Year)
                    .GroupBy(o => o.OrderDate.Month)
                    .Select(g => new { Month = g.Key, Count = g.Count() })
                    .OrderBy(x => x.Month)
                    .ToList();

                ChartSeries.Add(new ColumnSeries
                {
                    Title = "Заказы",
                    Values = new ChartValues<int>(data.Select(x => x.Count))
                });

                foreach (var item in data)
                {
                    ChartLabels.Add(System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(item.Month));
                }
            }
        }
    }
}