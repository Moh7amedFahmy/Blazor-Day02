using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Pages.ProductPages
{
    public partial class ProductEditComponent
    {
        [Parameter]
        public int Id { get; set; }

        public Product ProductObj { get; set; }

        public List<Category> CatList { get; set; }

        [Inject]
        public IService<Product> ProductService { get; set; }

        [Inject]
        public IService<Category> CatService { get; set; }

        [Inject]
        public NavigationManager NavManager { get; set; }

        protected override void OnInitialized()
        {
            CatList = CatService.GetAll();
            ProductObj = ProductService.GetByID(Id);
            base.OnInitialized();
        }

        public void Save()
        {
            // In a real app you'd call ProductService.Update(ProductObj) or an API endpoint.
            Console.WriteLine("Product saved:");
            Console.WriteLine(ProductObj);
            NavManager.NavigateTo("/products");
        }
    }
}
