namespace Employee_Management_System.Contracts.Salary
{
    public record SalaryDetails(int Id, decimal Amount, DateTime EffectiveFrom, DateTime? EffectiveTo);
   
}
