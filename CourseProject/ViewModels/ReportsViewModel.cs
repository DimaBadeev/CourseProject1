using CourseProject.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
// Новые using:
using System.Windows;
using ClosedXML.Excel;
using Microsoft.Win32; // Для диалога сохранения файла

namespace CourseProject.ViewModels
{
    public class ReportItem
    {
        public string ProductName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime Date { get; set; }
    }

    public class ReportsViewModel : ViewModelBase
    {
        private ApplicationContext _db;
        public ObservableCollection<ReportItem> ShipmentReport { get; set; } = new();
        public ObservableCollection<string> LowStockWarnings { get; set; } = new();

        public RelayCommand RefreshCommand { get; }
        public RelayCommand ExportExcelCommand { get; } // Новая команда

        public ReportsViewModel()
        {
            _db = new ApplicationContext();
            RefreshCommand = new RelayCommand(_ => LoadReports());
            
            // Логика экспорта
            ExportExcelCommand = new RelayCommand(_ => ExportToExcel());

            LoadReports();
        }

        private void ExportToExcel()
        {
            if (ShipmentReport.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel файл (*.xlsx)|*.xlsx",
                FileName = $"Отчет_Отгрузки_{DateTime.Now:yyyy-MM-dd}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Отгрузки 2026");

                        // Заголовки
                        worksheet.Cell(1, 1).Value = "Дата";
                        worksheet.Cell(1, 2).Value = "Клиент";
                        worksheet.Cell(1, 3).Value = "Товар";
                        worksheet.Cell(1, 4).Value = "Кол-во";
                        worksheet.Cell(1, 5).Value = "Сумма (BYN)";

                        // Стили для заголовков
                        var headerRange = worksheet.Range("A1:E1");
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.Indigo;
                        headerRange.Style.Font.FontColor = XLColor.White;

                        // Данные
                        int row = 2;
                        foreach (var item in ShipmentReport)
                        {
                            worksheet.Cell(row, 1).Value = item.Date;
                            worksheet.Cell(row, 2).Value = item.ClientName;
                            worksheet.Cell(row, 3).Value = item.ProductName;
                            worksheet.Cell(row, 4).Value = item.Quantity;
                            worksheet.Cell(row, 5).Value = item.TotalPrice;
                            row++;
                        }

                        // Автоподбор ширины колонок
                        worksheet.Columns().AdjustToContents();

                        workbook.SaveAs(saveFileDialog.FileName);
                    }
                    MessageBox.Show("Файл успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}");
                }
            }
        }

        private void LoadReports()
        {
            // (Оставьте старый код загрузки данных без изменений)
            var shipments = _db.Orders
                .Where(o => o.Status == "Completed")
                .Include(o => o.Client)
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .ToList();

            ShipmentReport.Clear();
            foreach (var order in shipments)
            {
                foreach (var item in order.Items)
                {
                    if (item.Product != null && order.Client != null)
                    {
                        ShipmentReport.Add(new ReportItem
                        {
                            Date = order.OrderDate,
                            ClientName = order.Client.FullName,
                            ProductName = item.Product.Name,
                            Quantity = item.Quantity,
                            TotalPrice = item.Quantity * item.Product.Price
                        });
                    }
                }
            }

            LowStockWarnings.Clear();
            var lowStock = _db.Products
                .Where(p => p.CurrentStock < p.MinRecommendedStock)
                .ToList();

            foreach(var p in lowStock)
            {
                LowStockWarnings.Add($"ВНИМАНИЕ: Товар '{p.Name}' заканчивается! Остаток: {p.CurrentStock} (Норма: {p.MinRecommendedStock})");
            }
        }
    }
}