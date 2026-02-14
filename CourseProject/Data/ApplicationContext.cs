using CourseProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseProject.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<SupplyRequest> SupplyRequests { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Используем имя базы с суффиксом 2026, чтобы пересоздать её чистой
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=CourseProjectDB_BY2026;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Пользователи
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Login = "admin", Password = "123", FullName = "Главный Администратор", Role = "Admin" },
                new User { Id = 2, Login = "manager", Password = "123", FullName = "Менеджер Продаж", Role = "Manager" }
            );

            // 2. Категории (как в каталоге Onliner)
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Смартфоны и гаджеты" },
                new Category { Id = 2, Name = "Ноутбуки и компьютеры" },
                new Category { Id = 3, Name = "Бытовая техника (Atlant)" }, // Поддержка отечественного
                new Category { Id = 4, Name = "Телевизоры и видео" }
            );

            // 3. Товары (Цены прогнозные на 2026 год в BYN)
            modelBuilder.Entity<Product>().HasData(
                // Смартфоны
                new Product { Id = 1, Name = "Apple iPhone 17 Pro 256GB", Price = 5800, CurrentStock = 3, MinRecommendedStock = 5, CategoryId = 1 },
                new Product { Id = 2, Name = "Xiaomi Redmi Note 15 Pro", Price = 1450, CurrentStock = 15, MinRecommendedStock = 10, CategoryId = 1 },
                new Product { Id = 3, Name = "Samsung Galaxy S26 Ultra", Price = 5200, CurrentStock = 0, MinRecommendedStock = 3, CategoryId = 1 }, // Дефицит!

                // Ноутбуки
                new Product { Id = 4, Name = "MacBook Air M4 13\"", Price = 4900, CurrentStock = 2, MinRecommendedStock = 4, CategoryId = 2 },
                new Product { Id = 5, Name = "ASUS ZenBook Duo 2026", Price = 5100, CurrentStock = 5, MinRecommendedStock = 2, CategoryId = 2 },
                new Product { Id = 6, Name = "Игровой ноутбук MSI Katana", Price = 4200, CurrentStock = 1, MinRecommendedStock = 5, CategoryId = 2 },

                // Atlant (Беларусь)
                new Product { Id = 7, Name = "Холодильник ATLANT ХМ-4725-101", Price = 2100, CurrentStock = 20, MinRecommendedStock = 10, CategoryId = 3 },
                new Product { Id = 8, Name = "Стиральная машина ATLANT СМА-70У1214", Price = 1350, CurrentStock = 8, MinRecommendedStock = 5, CategoryId = 3 },

                // ТВ
                new Product { Id = 9, Name = "LG OLED evo 55\"", Price = 6500, CurrentStock = 2, MinRecommendedStock = 2, CategoryId = 4 }
            );

            // 4. Клиенты
            modelBuilder.Entity<Client>().HasData(
                new Client { Id = 1, FullName = "Иванов Сергей Петрович", Phone = "+375 (29) 111-22-33" },
                new Client { Id = 2, FullName = "ООО 'Айти-Софт'", Phone = "+375 (17) 200-00-00" },
                new Client { Id = 3, FullName = "Петрова Анна Сергеевна", Phone = "+375 (33) 654-32-10" },
                new Client { Id = 4, FullName = "ИП Сидоров В.В.", Phone = "+375 (29) 777-88-99" }
            );
        }
    }
}