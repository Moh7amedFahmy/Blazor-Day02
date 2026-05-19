using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Pages.EmpPages
{
    public partial class EmpEditComponent
    {
        [Parameter]
        public int Id { get; set; }

        public Employee EmpObj { get; set; } = null;


        public List<Department> DeptList { get; set; }

        [Inject]// This property will be automatically populated by the Blazor framework with an instance of the service.
        public IService<Employee> EmpService { get; set; }

        [Inject]
        public IService<Department> DeptService { get; set; }

        public NavigationManager NavManager { get; private set; }

        //public EmployeeService EmpService { get; set; } = new EmployeeService();

        protected override void OnInitialized()
        {


            Console.WriteLine($"id={Id}");
           
            
            DeptList = DeptService.GetAll().ToList();
            EmpObj = EmpService.GetByID(Id);
            base.OnInitialized();

        }

        public void Save()
        {

            //Call Api to save the updated employee details. You can use HttpClient to send a PUT or POST request to your API endpoint, passing the updated employee object as the request body.
            // Here you would typically call a method on your service to save the updated employee details.
            // For example: EmpService.Update(EmpObj);
            Console.WriteLine("Employee details saved:");
            Console.WriteLine(EmpObj);
            // After saving, you can navigate back to the employee list or details page. You can use the NavigationManager to navigate to a different route.
            NavManager.NavigateTo("/Emps");


            //Assignmt
            /**************************************************************/
            //Category Service
            //Product Service
            //--------------------
            //Show all Product
            //Details of a product
            //Edit a product  


        }


    }
}
