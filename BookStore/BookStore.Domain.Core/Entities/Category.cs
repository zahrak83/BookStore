namespace BookStore.Domain.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Image { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
