namespace Employee_Management_System.Contracts.Employee
{
    public record EmployeeResponse(int Id, string FirstName, string LastName, string Email, string PhoneNumber, DateOnly JoiningDate, bool IsDeleted, int DepartmentId);



}
