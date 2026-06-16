// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using PhotoCenter.Api.Models.Entities;
using PhotoCenter.Api.Models.Enums;

namespace PhotoCenter.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        // Адресные справочники
        public DbSet<City> Cities { get; set; }
        public DbSet<Street> Streets { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<CityStreet> CityStreets { get; set; }
        public DbSet<Address> Addresses { get; set; }
        
        // Точки продаж
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Kiosk> Kiosks { get; set; }
        
        // Пользователи и роли
        public DbSet<EmployeeRole> EmployeeRoles { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<StoreEmployee> StoreEmployees { get; set; }
        public DbSet<KioskEmployee> KioskEmployees { get; set; }
        public DbSet<ClientRole> ClientRoles { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<SystemUser> SystemUsers { get; set; }
        
        // Каталоги
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<Service> Services { get; set; }
        
        // Заказы
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderService> OrderServices { get; set; }
        public DbSet<OrderProduct> OrderProducts { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
    
    // ОТКЛЮЧАЕМ автоматическое преобразование в множественное число
    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
    {
        entityType.SetTableName(entityType.DisplayName());
    }
            // Композитные ключи
            modelBuilder.Entity<CityStreet>()
                .HasKey(cs => new { cs.CityId, cs.StreetId });
                
            modelBuilder.Entity<Address>()
                .HasKey(a => new { a.CityId, a.StreetId, a.BuildingId });
                
            modelBuilder.Entity<StoreEmployee>()
                .HasKey(se => new { se.StoreId, se.EmployeeId });
                
            modelBuilder.Entity<KioskEmployee>()
                .HasKey(ke => new { ke.KioskId, ke.EmployeeId });
                
            modelBuilder.Entity<OrderService>()
                .HasKey(os => new { os.OrderId, os.ServiceId });
                
            modelBuilder.Entity<OrderProduct>()
                .HasKey(op => new { op.OrderId, op.ProductId });
            
            // Уникальные индексы
            modelBuilder.Entity<SystemUser>()
                .HasIndex(u => u.Login)
                .IsUnique();
                
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Login)
                .IsUnique();
                
            
                
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();
            
            // Проверочные ограничения
            modelBuilder.Entity<Employee>()
                .ToTable(t => t.HasCheckConstraint("CK_Employee_OnePointOfSale", 
                    "(CASE WHEN \"BranchId\" IS NOT NULL THEN 1 ELSE 0 END + " +
                    "CASE WHEN \"StoreId\" IS NOT NULL THEN 1 ELSE 0 END + " +
                    "CASE WHEN \"KioskId\" IS NOT NULL THEN 1 ELSE 0 END) = 1"));
                    
            modelBuilder.Entity<SystemUser>()
                .ToTable(t => t.HasCheckConstraint("CK_SystemUser_OneEntity",
                    "(CASE WHEN \"EmployeeId\" IS NOT NULL THEN 1 ELSE 0 END + " +
                    "CASE WHEN \"ClientId\" IS NOT NULL THEN 1 ELSE 0 END) = 1"));
            
            // Конвертация enum в строки
            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasConversion<string>();
                
            modelBuilder.Entity<Branch>()
                .Property(b => b.Type)
                .HasConversion<string>();
                
            modelBuilder.Entity<Branch>()
                .Property(b => b.Status)
                .HasConversion<string>();
                
            modelBuilder.Entity<Employee>()
                .Property(e => e.Status)
                .HasConversion<string>();
            
            SeedData(modelBuilder);
        }
        
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Cities
            modelBuilder.Entity<City>().HasData(
                new City { Id = 1, Name = "Москва" }
            );
            
            // Streets
            modelBuilder.Entity<Street>().HasData(
                new Street { Id = 1, Name = "ул. Ленина" }
            );
            
            // Buildings
            modelBuilder.Entity<Building>().HasData(
                new Building { Id = 1, Name = "12" }
            );
            
            // CityStreet
            modelBuilder.Entity<CityStreet>().HasData(
                new CityStreet { CityId = 1, StreetId = 1 }
            );
            
            // Address
            modelBuilder.Entity<Address>().HasData(
                new Address { CityId = 1, StreetId = 1, BuildingId = 1 }
            );
            
            // Branches
            modelBuilder.Entity<Branch>().HasData(
                new Branch { Id = 1, Name = "Фотоцентр Центральный", CityId = 1, StreetId = 1, BuildingId = 1, OpenDate = new DateTime(2020, 1, 15), Phone = "+7 (495) 123-45-67", Email = "central@photocenter.ru", WorkingHours = "09:00 - 21:00", Status = "Активна", Type = "Филиал" }
            );
            
            // EmployeeRoles
            modelBuilder.Entity<EmployeeRole>().HasData(
                new EmployeeRole { Id = 1, Name = "Администратор", Description = "Полный доступ ко всем функциям системы" },
                new EmployeeRole { Id = 2, Name = "Управляющий", Description = "Управление точкой и сотрудниками" },
                new EmployeeRole { Id = 3, Name = "Сотрудник точки", Description = "Работа с заказами и клиентами" }
            );
            
            // Employees
            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович", Login = "admin", PasswordHash = "YWRtaW4xMjM=", Phone = "+7 (999) 111-22-33", Email = "ivanov@photocenter.ru", RoleId = 1, HireDate = new DateTime(2024, 1, 15), Status = "Активен", BranchId = 1 },
                new Employee { Id = 2, LastName = "Петров", FirstName = "Алексей", MiddleName = "Сергеевич", Login = "employee", PasswordHash = "ZW1wbG95ZWUxMjM=", Phone = "+7 (999) 222-33-44", Email = "petrov@photocenter.ru", RoleId = 3, HireDate = new DateTime(2024, 3, 20), Status = "Активен", BranchId = 1 }
            );
            
            // ClientRoles
            modelBuilder.Entity<ClientRole>().HasData(
                new ClientRole { Id = 1, Name = "Любитель", Description = "Обычный клиент", DefaultDiscount = 0 },
                new ClientRole { Id = 2, Name = "Профессионал", Description = "Профессиональный фотограф", DefaultDiscount = 10 }
            );
            
            // Clients
            modelBuilder.Entity<Client>().HasData(
                new Client { Id = 1, LastName = "Петров", FirstName = "Иван", MiddleName = "Сергеевич", Phone = "+7 (999) 123-45-67", Email = "ivan@mail.ru", RoleId = 2, RegistrationDate = new DateTime(2025, 1, 15), DiscountCard = false, PersonalDiscount = 5 },
                new Client { Id = 2, LastName = "Сидорова", FirstName = "Мария", MiddleName = "Алексеевна", Phone = "+7 (999) 234-56-78", Email = "maria@mail.ru", RoleId = 1, RegistrationDate = new DateTime(2025, 2, 20), DiscountCard = false, PersonalDiscount = 0 }
            );
            
            // SystemUsers
            modelBuilder.Entity<SystemUser>().HasData(
                new SystemUser { Id = 1, Login = "admin", PasswordHash = "YWRtaW4xMjM=", Role = "admin", FullName = "Главный администратор", Phone = "+7 (999) 111-22-33", Email = "admin@photocenter.ru", EmployeeId = 1, IsActive = true },
                new SystemUser { Id = 2, Login = "employee", PasswordHash = "ZW1wbG95ZWUxMjM=", Role = "employee", FullName = "Сотрудник фотоцентра", Phone = "+7 (999) 222-33-44", Email = "employee@photocenter.ru", EmployeeId = 2, IsActive = true },
                new SystemUser { Id = 3, Login = "ivan", PasswordHash = "aXZhbjEyMw==", Role = "client", FullName = "Иван Петров", Phone = "+7 (999) 123-45-67", Email = "ivan@mail.ru", ClientId = 1, IsActive = true },
                new SystemUser { Id = 4, Login = "maria", PasswordHash = "bWFyaWExMjM=", Role = "client", FullName = "Мария Сидорова", Phone = "+7 (999) 234-56-78", Email = "maria@mail.ru", ClientId = 2, IsActive = true }
            );
            
            // Services
            modelBuilder.Entity<ServiceCategory>().HasData(
                new ServiceCategory { Id = 1, Name = "Фотопечать", Description = "Услуги по печати фотографий" },
                new ServiceCategory { Id = 2, Name = "Документы", Description = "Фото на документы" }
            );
            
            modelBuilder.Entity<ServiceType>().HasData(
                new ServiceType { Id = 1, Name = "Стандартный", Description = "Стандартное качество" }
            );
            
            modelBuilder.Entity<Service>().HasData(
                new Service { Id = 1, Name = "Проявка пленки", Description = "Проявка фотопленок любых форматов", Price = 500, CategoryId = 1, TypeId = 1 },
                new Service { Id = 2, Name = "Печать фотографий", Description = "Печать фотографий на профессиональной бумаге (за 1 шт.)", Price = 15, CategoryId = 1, TypeId = 1 },
                new Service { Id = 3, Name = "Фото на документы", Description = "Фотографии на паспорт, визу и документы", Price = 450, CategoryId = 2, TypeId = 1 }
            );
            
            // Products
            modelBuilder.Entity<ProductType>().HasData(
                new ProductType { Id = 1, Name = "Фотопленки", Description = "Пленки для фотоаппаратов" },
                new ProductType { Id = 4, Name = "Фотобумага", Description = "Бумага для печати фотографий" }
            );
            
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Фотопленка Kodak Gold", Description = "Профессиональная цветная негативная пленка", Price = 1200, TypeId = 1, Quantity = 50 },
                new Product { Id = 4, Name = "Фотобумага A4", Description = "Глянцевая фотобумага, 20 листов", Price = 900, TypeId = 4, Quantity = 100 }
            );
        }
    }
}