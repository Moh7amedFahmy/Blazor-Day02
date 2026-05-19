using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace BlazorApp1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            //App is custom component 
            //Css Selector #app means search in index.html for any element have #app id 
            //Remove this part and add custom compnenet 
            builder.RootComponents.Add<App>("#app");
            //For changing title 
            builder.RootComponents.Add<HeadOutlet>("head::after");

            //Day02 Injection 
            //In Blazor WebAssembly, you typically register services in the Program.cs file using the dependency injection (DI) container.
            //El add scoped fe elblazor webassembly means that the service will be created once per user session.
            //This is suitable for services that maintain state or need to be shared across multiple components during a user's interaction with the application.
            builder.Services.AddScoped<IService<Employee>, EmployeeService>();
            builder.Services.AddScoped<IService<Department>, DepartmentService>();
            builder.Services.AddScoped<IService<Product>, ProductService>();
            builder.Services.AddScoped<IService<Category>, CategoryService>();


            //Day03 
            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            await builder.Build().RunAsync();
        }
    }
}
