using BookStore.Models.Entities;

namespace BookStore.Models.Dtos
{
    public class BookDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Summary { get; set; }
        public DateTime PublishDate { get; set; }
        public string? ImageUrl { get; set; }
        public string? Author { get; set; }
        public decimal? Price { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
