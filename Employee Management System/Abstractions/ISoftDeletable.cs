namespace Employee_Management_System.Abstractions
{
    public interface ISoftDeletable
    {
        public DateTime? DateDeleted { get; set; }
        string? DeletedBy { get; set; }
    }
}
