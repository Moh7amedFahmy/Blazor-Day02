using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class DepartmentService : IService<Department>
    {

        List<Department> departmentList;

        public DepartmentService()
        {
            departmentList = new List<Department>()
            {
                new Department() { Id = 1, Name = "SD" },
                new Department() { Id = 2, Name = "UI" },
                new Department() { Id = 3, Name = "OS" },
                new Department() { Id = 4, Name = "HR" }
            };
        }
        public List<Department> GetAll()
        {
            return departmentList;
        }

        public Department GetByID(int id)
        {
            return departmentList.FirstOrDefault(d => d.Id == id);
        }
    }
}
