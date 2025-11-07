using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookStore.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PublishDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "/images/category/novel.jpg", "رمان و داستان" },
                    { 2, "/images/category/philosophy.jpg", "فلسفه و منطق" },
                    { 3, "/images/category/science.jpg", "علمی و تاریخی" },
                    { 4, "/images/category/kids.jpg", "کودک و نوجوان" },
                    { 5, "/images/category/art.jpg", "هنر و معماری" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedDate", "FullName", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "آریا فرامرزی", "123456", 1, "admin" },
                    { 2, new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "زهرا رضایی", "1234", 2, "zahra" },
                    { 3, new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "علی احمدی", "4321", 2, "ali" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "CategoryId", "CreatedAt", "Image", "Price", "PublishDate", "Summary", "Title" },
                values: new object[,]
                {
                    { 1, "خالد حسینی", 1, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book1.jpg", 120000m, new DateTime(2023, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "داستانی درباره دوستی و خیانت", "بادبادک‌باز" },
                    { 2, "گابریل گارسیا مارکز", 1, new DateTime(2025, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book2.jpg", 150000m, new DateTime(2023, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "رمانی مشهور از گابریل گارسیا مارکز", "صد سال تنهایی" },
                    { 3, "محمود دولت ابادی", 1, new DateTime(2025, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book3.jpg", 130000m, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "داستان عشقی و اجتماعی", "کلیدر" },
                    { 4, "ایمانوئل کانت", 2, new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book4.jpg", 110000m, new DateTime(2023, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "نگاهی به مسائل اخلاقی", "فلسفه اخلاق" },
                    { 5, "ریچارد پارکر", 2, new DateTime(2025, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book5.jpg", 95000m, new DateTime(2023, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "آموزش مهارت‌های استدلال", "تفکر نقاد" },
                    { 6, "احمد کسروی", 3, new DateTime(2025, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book6.jpg", 140000m, new DateTime(2022, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "مروری بر تاریخ ایران از گذشته تا حال", "تاریخ ایران" },
                    { 7, "ریچارد فاینمن", 3, new DateTime(2025, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book7.jpg", 160000m, new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "آموزش مفاهیم فیزیک مدرن", "فیزیک نوین" },
                    { 8, "عبدالحسین زرین کوب", 3, new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book8.jpg", 125000m, new DateTime(2023, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "سرگذشت و اوضاع تاریخ ایران", "دوقرن سکوت" },
                    { 9, "جی. کی. رولینگ", 4, new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book9.jpg", 130000m, new DateTime(2023, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "داستان جادویی برای نوجوانان", "هری پاتر و سنگ جادو" },
                    { 10, "گلستان", 4, new DateTime(2025, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book10.jpg", 80000m, new DateTime(2023, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "مجموعه قصه‌های کوتاه کودکانه", "قصه‌های شیرین" },
                    { 11, "لیلا کفاش زاده", 4, new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/bookv/book11.jpg", 120000m, new DateTime(2023, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "سرگذشت یک دختر را به تصویر میکشد", "ماه پری" },
                    { 12, "ارنست گومبریچ", 5, new DateTime(2025, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/book/book12.jpg", 150000m, new DateTime(2022, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "مروری بر هنر از دوران باستان تا معاصر", "تاریخ هنر" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_CategoryId",
                table: "Books",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
