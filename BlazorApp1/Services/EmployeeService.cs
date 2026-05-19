using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class EmployeeService : IService<Employee>
    {
        List<Employee> employees;

        public EmployeeService()
        {
            employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "John Doe", Salary=10000,DepartmentId=1 },
                new Employee { Id = 2, Name = "Jane Smith", Salary=10000, DepartmentId=2  },
                new Employee { Id = 3, Name = "Bob Johnson", Salary=10000, DepartmentId = 3 },
                   new Employee { Id = 4, Name = "Sponge Bob", Salary=10000, DepartmentId = 4 }
            };
        }



        public List<Employee> GetAll()
        {
           return employees;
        }

        public Employee GetByID(int id)
        {
          return employees.FirstOrDefault(e => e.Id == id);
        }
    }
}
