using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Pages.ProductPages
{
    public partial class ProductsComponent
    {


       List<Product> ProductList { get; set; }
        [Inject]
        public IService<Product> ProductService { get; set; }


        protected override void OnInitialized()
        {
            ProductList = ProductService.GetAll();
            base.OnInitialized();
        }
    }
}
