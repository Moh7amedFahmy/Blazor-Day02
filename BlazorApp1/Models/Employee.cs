namespace BlazorApp1.Models
{
    public class Employee
    {


        public int Id { get; set; }

        public string Name { get; set; }

        public int Salary { get; set; }

        public int DepartmentId { get; set; }


        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Salary: {Salary}, DepartmentId: {DepartmentId}";
        }
    }
}
