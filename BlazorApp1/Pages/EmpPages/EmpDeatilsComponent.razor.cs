using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Pages.EmpPages
{
    public partial class EmpDeatilsComponent
    {
        [Parameter]
        public int Id { get; set; }

        public Employee EmpObj { get; set; } = null;


        // First way to inject the service using the interface type. This is a common practice as it promotes loose coupling and makes it easier to swap out implementations if needed.
        // In a real application, you would typically inject the service using dependency injection.
        [Inject]// This property will be automatically populated by the Blazor framework with an instance of the service.
                //You need to ensure that the service is registered in the dependency injection container, usually in the Program.cs or Startup.cs file.
        public IService<Employee> EmpService { get; set; } 

        //public EmployeeService EmpService { get; set; } = new EmployeeService();

        protected override void OnInitialized()
        {


            Console.WriteLine($"id={Id}");

            EmpObj = EmpService.GetByID(Id);
            base.OnInitialized();

        }

    }
}
