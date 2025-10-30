namespace Employee_Management_System.Abstractions
{
    public interface ISoftDeletable
    {
        public bool IsDeleted { get; set; }
        public DateTime? DateDeleted { get; set; }
        string? DeletedBy { get; set; }
    }
}
