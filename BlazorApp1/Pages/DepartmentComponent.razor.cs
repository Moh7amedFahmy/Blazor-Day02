using BlazorApp1.Models;

namespace BlazorApp1.Pages
{
    public partial class DepartmentComponent
    {

        public int SelectedID { get; set; }
        public Department DeptObj { get; set; }

        public List <Department> DeptList{ get; set; }
        public DepartmentComponent()
        {
        
           DeptList = new List<Department>() {
          new Department() { Id = 1, Name = "IT" },
          new Department() { Id = 2, Name = "OS" },
          new Department() { Id = 3, Name = "AI" },
          new Department() { Id = 4, Name = "UI" }
            };



            }



        public void LoadDept()
        {

            DeptObj = DeptList.FirstOrDefault(d => d.Id == SelectedID);
        }
    }
}
