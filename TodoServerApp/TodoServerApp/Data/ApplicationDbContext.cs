using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TodoServerApp.Data
{
    // Контекст базы данных (пользователи + таблица товаров/заказов)
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public virtual DbSet<Taskitem> Taskitems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Начальные товары на складе при создании БД
            builder.Entity<Taskitem>().HasData([
                new () { Id = 1, Title = "Ноутбук ASUS VivoBook", Description = "Арт. NB-104 | Склад №1", Price = 54000, Quantity = 1, PaymentType = "Банковская карта", CreatedDate = DateTime.Now },
                new () { Id = 2, Title = "Беспроводная мышь Logitech", Description = "Арт. MS-202 | Склад №1", Price = 2500, Quantity = 2, PaymentType = "СБП (Система быстрых платежей)", CreatedDate = DateTime.Now },
                new () { Id = 3, Title = "Офисная бумага А4 (упаковка)", Description = "Арт. PP-015 | Склад №2", Price = 450, Quantity = 1, PaymentType = "Банковский перевод", CreatedDate = DateTime.Now },
                new () { Id = 4, Title = "Клавиатура механическая", Description = "Арт. KB-88 | Склад №1", Price = 6200, Quantity = 1, PaymentType = "Наличные на кассе", CreatedDate = DateTime.Now },
            ]);
        }
    }
}
