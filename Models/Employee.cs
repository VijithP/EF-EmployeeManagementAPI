namespace EmployeeManagementAPI.Models
{
    public class Employee
    {
        public int Id { set; get; }
        public string? Name { set; get; }
        public string? Email { set; get; }
        public decimal Salary { set; get; }
        public int DepartmentId { set; get; }
        public Department? Department { set; get; }
    }
}