using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class ProductService : IService<Product>
    {

        List<Product> products;

        public ProductService()
        {
            products = new List<Product>()
            {
                new Product() { Id = 1, Name = "iPhone", Price = 50000, Image = "iPhone.jpg", CatId = 1 },
                new Product() { Id = 2, Name = "Samsung", Price = 30000, Image = "Samsung.jpg", CatId = 1 },
                new Product() { Id = 3, Name = "Dell Laptop", Price = 40000, Image = "Dell Laptop.jpg", CatId = 2 },
                new Product() { Id = 4, Name = "HP Laptop", Price = 35000, Image = "HP Laptop.jpg", CatId = 2 },
                new Product() { Id = 5, Name = "T-Shirt", Price = 500, Image = "T-Shirt.jpg", CatId = 3 },
                new Product() { Id = 6, Name = "Nike Shoes", Price = 2500, Image = "Nike Shoes.jpg", CatId = 4 }
            };
        }



        public List<Product> GetAll()
        {
           return products;
        }

        public Product GetByID(int id)
        {
           return products.FirstOrDefault(p => p.Id == id);
        }
    }
}
