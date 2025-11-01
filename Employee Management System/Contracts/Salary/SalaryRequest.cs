namespace Employee_Management_System.Contracts.Salary
{
    public record SalaryRequest(decimal Amount, DateTime EffectiveFrom, DateTime? EffectiveTo);
      
}
