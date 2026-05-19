using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class CategoryService : IService<Category>
    {

        List<Category> CatList;

        public CategoryService()
        {
            CatList = new List<Category>()
            {
                new Category() { Id = 1, Name = "Mobile" },
                new Category() { Id = 2, Name = "Laptop" },
                new Category() { Id = 3, Name = "Clothes" },
                new Category() { Id = 4, Name = "Shoes" }
            };


        }
        public List<Category> GetAll()
        {
            return CatList;
        }

        public Category GetByID(int id)
        {
           return CatList.FirstOrDefault(c => c.Id == id);
        }
    }
}
