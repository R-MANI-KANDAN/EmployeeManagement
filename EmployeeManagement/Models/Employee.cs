namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public long PhnNo { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? City{ get; set; }
        public string? State{ get; set; }


    }
}
