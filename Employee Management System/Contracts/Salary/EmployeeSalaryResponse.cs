namespace Employee_Management_System.Contracts.Salary
{
    public record EmployeeSalaryResponse(string FullName,int EmployeeId , IEnumerable<SalaryDetails> Salaries);
    
    
}
