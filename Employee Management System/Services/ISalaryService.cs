namespace Employee_Management_System.Services
{
    public interface ISalaryService 
    {
        Task<Result<SalaryResponse>> AddAsync(int employeeId, SalaryRequest request,CancellationToken cancellationToken=default);
        Task<Result> UpdateAsync(int employeeId, int salaryId, SalaryRequest request,CancellationToken cancellationToken=default);
        Task<Result<EmployeeSalaryResponse>> GetAsync(int employeeId,CancellationToken cancellationToken=default);
    }
}
