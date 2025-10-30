namespace Employee_Management_System.Services
{
    public interface IEmployeeService
    {
        Task<Result<EmployeeResponse>> AddAsync(int departmentId, RegisterEmployeeRequest request, CancellationToken cancellationToken = default);
        Task<Result<EmployeeResponse>> GetAsync(int id, string roleClaim, string UserIdClaim, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<EmployeeResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result> UpdateAsync(int id, string roleClaim, string emailClaim, UpdateEmployeeRequest request, CancellationToken cancellationToken = default);
        Task<Result> UpdateEmailAsync(int id,UpdateEmailRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(int id,string userId ,CancellationToken cancellationToken = default);
    }
}
