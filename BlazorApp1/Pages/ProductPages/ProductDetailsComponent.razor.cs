using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Pages.ProductPages
{
    public partial class ProductDetailsComponent
    {

        public Product product { get; set; }

        [Parameter]
        public int id { get; set; }

        [Inject]
        public IService<Product> ProductService { get; set; }


        protected override void OnInitialized()
        {
            product = ProductService.GetByID(id);
            base.OnInitialized();
        }
    }
}
