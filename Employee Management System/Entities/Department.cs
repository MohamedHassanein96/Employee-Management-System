
using Employee_Management_System.Abstractions;

namespace Employee_Management_System.Entities
{
    public class Department :ISoftDeletable
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<Employee> Employees { get; set; } = [] ;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DateDeleted { get; set; }
        public string? DeletedBy { get; set; }
    }
}
