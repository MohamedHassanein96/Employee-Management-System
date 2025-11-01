namespace Employee_Management_System.Contracts.Salary
{
    public record SalaryResponse(int Id ,int EmployeeId, decimal Amount, DateTime EffectiveFrom, DateTime? EffectiveTo);
    
}
