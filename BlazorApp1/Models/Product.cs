namespace BlazorApp1.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public decimal Price { get; set; }

        public string Image { get; set; } = "1.jpg";

        public int CatId { get; set; }
    }
}