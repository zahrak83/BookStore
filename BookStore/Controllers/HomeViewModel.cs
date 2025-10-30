using BookStore.Models.Dtos;

namespace BookStore.Controllers
{
    public class HomeViewModel
    {
        public List<CategoryDto>? Categories { get; set; }
        public List<BookDto>? LatestBooks { get; set; }
    }
}
