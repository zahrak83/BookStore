using BookStore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models.Database
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-DG1LLR4\SQLEXPRESS;Database=BookStore;Integrated Security=true;TrustServerCertificate=true;");
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "رمان و داستان", ImageUrl = "/images/category/novel.jpg" },
                new Category { Id = 2, Name = "فلسفه و منطق", ImageUrl = "/images/category/philosophy.jpg" },
                new Category { Id = 3, Name = "علمی و تاریخی", ImageUrl = "/images/category/science.jpg" },
                new Category { Id = 4, Name = "کودک و نوجوان", ImageUrl = "/images/category/kids.jpg" },
                new Category { Id = 5, Name = "هنر و معماری", ImageUrl = "/images/category/art.jpg" }
            );

            modelBuilder.Entity<Book>().HasData(

                new Book { Id = 1, Title = "بادبادک‌باز", Summary = "داستانی درباره دوستی و خیانت", Author = "خالد حسینی", PublishDate = DateTime.Parse("2023-01-10"), Price = 120000, ImageUrl = "/images/Book/book1.jpg", CategoryId = 1, CreatedAt = DateTime.Parse("2025-01-10") },
                new Book { Id = 2, Title = "صد سال تنهایی", Summary = "رمانی مشهور از گابریل گارسیا مارکز", Author = "گابریل گارسیا مارکز", PublishDate = DateTime.Parse("2023-02-05"), Price = 150000, ImageUrl = "/images/Book/book2.jpg", CategoryId = 1, CreatedAt = DateTime.Parse("2025-09-10") },
                new Book { Id = 3, Title = "کلیدر", Summary = "داستان عشقی و اجتماعی", Author = "محمود دولت ابادی", PublishDate = DateTime.Parse("2023-03-01"), Price = 130000, ImageUrl = "/images/Book/book3.jpg", CategoryId = 1, CreatedAt = DateTime.Parse("2025-10-10") },

                new Book { Id = 4, Title = "فلسفه اخلاق", Summary = "نگاهی به مسائل اخلاقی", Author = "ایمانوئل کانت", PublishDate = DateTime.Parse("2023-01-20"), Price = 110000, ImageUrl = "/images/Book/book4.jpg", CategoryId = 2, CreatedAt = DateTime.Parse("2025-08-25") },
                new Book { Id = 5, Title = "تفکر نقاد", Summary = "آموزش مهارت‌های استدلال", Author = "ریچارد پارکر", PublishDate = DateTime.Parse("2023-02-28"), Price = 95000, ImageUrl = "/images/Book/book5.jpg", CategoryId = 2, CreatedAt = DateTime.Parse("2025-10-09") },

                new Book { Id = 6, Title = "تاریخ ایران", Summary = "مروری بر تاریخ ایران از گذشته تا حال", Author = "احمد کسروی", PublishDate = DateTime.Parse("2022-12-15"), Price = 140000, ImageUrl = "/images/Book/book6.jpg", CategoryId = 3, CreatedAt = DateTime.Parse("2025-10-08") },
                new Book { Id = 7, Title = "فیزیک نوین", Summary = "آموزش مفاهیم فیزیک مدرن", Author = "ریچارد فاینمن", PublishDate = DateTime.Parse("2023-03-10"), Price = 160000, ImageUrl = "/images/Book/book7.jpg", CategoryId = 3, CreatedAt = DateTime.Parse("2025-09-09") },
                new Book { Id = 8, Title = "دوقرن سکوت", Summary = "سرگذشت و اوضاع تاریخ ایران", Author = "عبدالحسین زرین کوب", PublishDate = DateTime.Parse("2023-01-30"), Price = 125000, ImageUrl = "/images/Book/book8.jpg", CategoryId = 3, CreatedAt = DateTime.Parse("2025-07-10") },

                new Book { Id = 9, Title = "هری پاتر و سنگ جادو", Summary = "داستان جادویی برای نوجوانان", Author = "جی. کی. رولینگ", PublishDate = DateTime.Parse("2023-02-15"), Price = 130000, ImageUrl = "/images/Book/book9.jpg", CategoryId = 4, CreatedAt = DateTime.Parse("2025-03-10") },
                new Book { Id = 10, Title = "قصه‌های شیرین", Summary = "مجموعه قصه‌های کوتاه کودکانه", Author = "گلستان", PublishDate = DateTime.Parse("2023-01-25"), Price = 80000, ImageUrl = "/images/Book/book10.jpg", CategoryId = 4, CreatedAt = DateTime.Parse("2025-10-10") },
                new Book { Id = 11, Title = "ماه پری", Summary = "سرگذشت یک دختر را به تصویر میکشد", Author = "لیلا کفاش زاده", PublishDate = DateTime.Parse("2023-03-05"), Price = 120000, ImageUrl = "/images/Book/book11.jpg", CategoryId = 4, CreatedAt = DateTime.Parse("2025-07-10") },

                new Book { Id = 12, Title = "تاریخ هنر", Summary = "مروری بر هنر از دوران باستان تا معاصر", Author = "ارنست گومبریچ", PublishDate = DateTime.Parse("2022-12-20"), Price = 150000, ImageUrl = "/images/Book/book12.jpg", CategoryId = 5, CreatedAt = DateTime.Parse("2025-10-08") }
    );
        }
    }
}
