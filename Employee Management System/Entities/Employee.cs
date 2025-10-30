namespace Employee_Management_System.Entities
{
    public class Employee : ISoftDeletable
    {
        public int Id { get; set; }
        public string WorkPhoneNumber { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Salary> Salaries { get; set; } = [];
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = default!;
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = default!;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DateDeleted { get; set; }
        public string? DeletedBy { get; set; }
    }
}
