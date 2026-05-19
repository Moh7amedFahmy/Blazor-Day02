using BlazorApp1.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Pages
{
    public partial class CategoryProducts
    {
        public int CatId { get; set; }

        public Category? SelectedCategory { get; set; }

        public List<Category> CatAll { get; set; } = new();

        public List<Product> AllProduct { get; set; } = new();

        public List<Product> ProductResult { get; set; } = new();

        public CategoryProducts()
        {
            CatAll = new List<Category>()
            {
                new Category() { Id = 1, Name = "Mobile" },
                new Category() { Id = 2, Name = "Laptop" },
                new Category() { Id = 3, Name = "Clothes" },
                new Category() { Id = 4, Name = "Shoes" }
            };

            AllProduct = new List<Product>()
            {
                new Product() { Id = 1, Name = "iPhone", Price = 50000, Image = "iPhone.jpg", CatId = 1 },
                new Product() { Id = 2, Name = "Samsung", Price = 30000, Image = "Samsung.jpg", CatId = 1 },
                new Product() { Id = 3, Name = "Dell Laptop", Price = 40000, Image = "Dell Laptop.jpg", CatId = 2 },
                new Product() { Id = 4, Name = "HP Laptop", Price = 35000, Image = "HP Laptop.jpg", CatId = 2 },
                new Product() { Id = 5, Name = "T-Shirt", Price = 500, Image = "T-Shirt.jpg", CatId = 3 },
                new Product() { Id = 6, Name = "Nike Shoes", Price = 2500, Image = "Nike Shoes.jpg", CatId = 4 }
            };
        }

        public void LoadProducts(ChangeEventArgs e)
        {
            CatId = int.Parse(e.Value?.ToString() ?? "0");

            SelectedCategory = CatAll.FirstOrDefault(c => c.Id == CatId);
            //Array of selected products from this category
            ProductResult = AllProduct
                .Where(p => p.CatId == CatId)
                .ToList();
        }
    }
}