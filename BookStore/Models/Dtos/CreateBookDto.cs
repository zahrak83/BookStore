using BookStore.Models.Entities;

namespace BookStore.Models.Dtos
{
    public class CreateBookDto
    {
        public string? Title { get; set; }
        public string? Summary { get; set; }
        public string? Author { get; set; }
        public decimal? Price { get; set; }        
        public DateTime PublishDate { get; set; }
        public int CategoryId { get; set; }
        public IFormFile? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
