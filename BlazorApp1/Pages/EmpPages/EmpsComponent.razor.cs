using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Pages.EmpPages
{
    public partial class EmpsComponent
    {

        public List<Employee> EmpList { get; set; }

        [Inject]
        public IService<Employee> EmpService { get; set; }


        protected override void OnInitialized()
        {
            EmpList = EmpService.GetAll();
            base.OnInitialized();
        }

    }
}
