namespace BookStore.Models.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        public List<Book> books { get; set; } = new List<Book>();
    }
}
