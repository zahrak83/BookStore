using BookStore.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Database.Data
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-DG1LLR4\SQLEXPRESS;Database=BookShop;Integrated Security=true;TrustServerCertificate=true;");
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "رمان و داستان", Image = "/images/category/novel.jpg" },
                new Category { Id = 2, Name = "فلسفه و منطق", Image = "/images/category/philosophy.jpg" },
                new Category { Id = 3, Name = "علمی و تاریخی", Image = "/images/category/science.jpg" },
                new Category { Id = 4, Name = "کودک و نوجوان", Image = "/images/category/kids.jpg" },
                new Category { Id = 5, Name = "هنر و معماری", Image = "/images/category/art.jpg" }
            );

            modelBuilder.Entity<Book>().HasData(

                new Book { Id = 1, Title = "بادبادک‌باز", Summary = "داستانی درباره دوستی و خیانت", Author = "خالد حسینی", PublishDate = DateTime.Parse("2023-01-10"), Price = 120000, Image = "/images/book/book1.jpg", CategoryId = 1, CreatedAt = DateTime.Parse("2025-01-10") },
                new Book { Id = 2, Title = "صد سال تنهایی", Summary = "رمانی مشهور از گابریل گارسیا مارکز", Author = "گابریل گارسیا مارکز", PublishDate = DateTime.Parse("2023-02-05"), Price = 150000, Image = "/images/book/book2.jpg", CategoryId = 1, CreatedAt = DateTime.Parse("2025-09-10") },
                new Book { Id = 3, Title = "کلیدر", Summary = "داستان عشقی و اجتماعی", Author = "محمود دولت ابادی", PublishDate = DateTime.Parse("2023-03-01"), Price = 130000, Image = "/images/book/book3.jpg", CategoryId = 1, CreatedAt = DateTime.Parse("2025-10-10") },

                new Book { Id = 4, Title = "فلسفه اخلاق", Summary = "نگاهی به مسائل اخلاقی", Author = "ایمانوئل کانت", PublishDate = DateTime.Parse("2023-01-20"), Price = 110000, Image = "/images/book/book4.jpg", CategoryId = 2, CreatedAt = DateTime.Parse("2025-08-25") },
                new Book { Id = 5, Title = "تفکر نقاد", Summary = "آموزش مهارت‌های استدلال", Author = "ریچارد پارکر", PublishDate = DateTime.Parse("2023-02-28"), Price = 95000, Image = "/images/book/book5.jpg", CategoryId = 2, CreatedAt = DateTime.Parse("2025-10-09") },

                new Book { Id = 6, Title = "تاریخ ایران", Summary = "مروری بر تاریخ ایران از گذشته تا حال", Author = "احمد کسروی", PublishDate = DateTime.Parse("2022-12-15"), Price = 140000, Image = "/images/book/book6.jpg", CategoryId = 3, CreatedAt = DateTime.Parse("2025-10-08") },
                new Book { Id = 7, Title = "فیزیک نوین", Summary = "آموزش مفاهیم فیزیک مدرن", Author = "ریچارد فاینمن", PublishDate = DateTime.Parse("2023-03-10"), Price = 160000, Image = "/images/book/book7.jpg", CategoryId = 3, CreatedAt = DateTime.Parse("2025-09-09") },
                new Book { Id = 8, Title = "دوقرن سکوت", Summary = "سرگذشت و اوضاع تاریخ ایران", Author = "عبدالحسین زرین کوب", PublishDate = DateTime.Parse("2023-01-30"), Price = 125000, Image = "/images/book/book8.jpg", CategoryId = 3, CreatedAt = DateTime.Parse("2025-07-10") },

                new Book { Id = 9, Title = "هری پاتر و سنگ جادو", Summary = "داستان جادویی برای نوجوانان", Author = "جی. کی. رولینگ", PublishDate = DateTime.Parse("2023-02-15"), Price = 130000, Image = "/images/book/book9.jpg", CategoryId = 4, CreatedAt = DateTime.Parse("2025-03-10") },
                new Book { Id = 10, Title = "قصه‌های شیرین", Summary = "مجموعه قصه‌های کوتاه کودکانه", Author = "گلستان", PublishDate = DateTime.Parse("2023-01-25"), Price = 80000, Image = "/images/book/book10.jpg", CategoryId = 4, CreatedAt = DateTime.Parse("2025-10-10") },
                new Book { Id = 11, Title = "ماه پری", Summary = "سرگذشت یک دختر را به تصویر میکشد", Author = "لیلا کفاش زاده", PublishDate = DateTime.Parse("2023-03-05"), Price = 120000, Image = "/images/bookv/book11.jpg", CategoryId = 4, CreatedAt = DateTime.Parse("2025-07-10") },

                new Book { Id = 12, Title = "تاریخ هنر", Summary = "مروری بر هنر از دوران باستان تا معاصر", Author = "ارنست گومبریچ", PublishDate = DateTime.Parse("2022-12-20"), Price = 150000, Image = "/images/book/book12.jpg", CategoryId = 5, CreatedAt = DateTime.Parse("2025-10-08") }
    );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, FullName = "آریا فرامرزی", Username = "admin", Password = "123456", Role = Domain.Core.Enums.RoleEnum.Admin, CreatedDate = DateTime.Parse("2025-11-6") },
                new User { Id = 2, FullName = "زهرا رضایی", Username = "zahra", Password = "1234", Role = Domain.Core.Enums.RoleEnum.Customer, CreatedDate = DateTime.Parse("2025-11-6") },
                new User { Id = 3, FullName = "علی احمدی", Username = "ali", Password = "4321", Role = Domain.Core.Enums.RoleEnum.Customer, CreatedDate = DateTime.Parse("2025-11-6") }
            );
        }
    }
}
