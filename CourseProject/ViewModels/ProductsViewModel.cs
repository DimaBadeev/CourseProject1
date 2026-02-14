using CourseProject.Data;
using CourseProject.Models;
using MaterialDesignThemes.Wpf;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq; // Для поиска
using System.Windows;
using System.Windows.Media.Imaging;
using CourseProject.Views;

namespace CourseProject.ViewModels
{
    public class ProductsViewModel : ViewModelBase
    {
        private ApplicationContext _db;
        private ObservableCollection<Product> _allProducts = new(); // Храним всё
        public ObservableCollection<Product> Products { get; set; } = new(); // Показываем отфильтрованное
        public ObservableCollection<Category> Categories { get; set; } = new();

        // ФИШКА: Живой поиск
        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ApplyFilter(); // Фильтруем при каждом вводе буквы
            }
        }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                GenerateQrCode();
            }
        }

        private BitmapImage? _qrCodeImage;
        public BitmapImage? QrCodeImage
        {
            get => _qrCodeImage;
            set { _qrCodeImage = value; OnPropertyChanged(); }
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public ProductsViewModel()
        {
            _db = new ApplicationContext();
            LoadData();

            AddCommand = new RelayCommand(_ => {
                SelectedProduct = new Product { Name = "Новый товар", Price = 0 };
            });

            SaveCommand = new RelayCommand(_ => {
                if (SelectedProduct == null) return;
                if (SelectedProduct.Id == 0) _db.Products.Add(SelectedProduct);
                _db.SaveChanges();
                LoadData();
                MessageBox.Show("Данные синхронизированы с БД");
                var snackbar = (Application.Current.MainWindow as MainWindow)?.MainSnackbar;
                snackbar?.MessageQueue?.Enqueue("Товар успешно синхронизирован с базой данных!");
            });

            DeleteCommand = new RelayCommand(_ => {
                if (SelectedProduct != null && SelectedProduct.Id != 0)
                {
                    if (MessageBox.Show("Удалить товар из каталога?", "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        _db.Products.Remove(SelectedProduct);
                        _db.SaveChanges();
                        LoadData();
                    }
                }
            });
        }

        private void LoadData()
        {
            _db.Products.Include(p => p.Category).Load();
            _db.Categories.Load();
            _allProducts = new ObservableCollection<Product>(_db.Products.ToList());
            Categories = new ObservableCollection<Category>(_db.Categories.ToList());
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var filtered = _allProducts.Where(p => p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();
            Products.Clear();
            foreach (var p in filtered) Products.Add(p);
        }

        private void GenerateQrCode()
        {
            if (SelectedProduct == null || SelectedProduct.Id == -1) { QrCodeImage = null; return; }

            string payload = $"PRODUCT_ID:{SelectedProduct.Id}\nNAME:{SelectedProduct.Name}\nPRICE:{SelectedProduct.Price} BYN";
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
                PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
                byte[] qrCodeBytes = qrCode.GetGraphic(20);
                using (MemoryStream ms = new MemoryStream(qrCodeBytes))
                {
                    var image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = ms;
                    image.EndInit();
                    image.Freeze();
                    QrCodeImage = image;
                }
            }
        }
    }
}