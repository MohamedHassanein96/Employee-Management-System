namespace Employee_Management_System.Services
{
    public interface IEmployeeService
    {
        Task<Result<EmployeeResponse>> GetAsync(int id, string roleClaim, string UserIdClaim, CancellationToken cancellationToken = default);

        Task<Result<EmployeeResponse>> AddAsync(int departmentId, RegisterEmployeeRequest request, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<EmployeeResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<EmployeeResponse>>> GetAllDeletedAsync(CancellationToken cancellationToken = default);
        Task<Result> UpdateAsync(int id, string roleClaim, string userClaim, UpdateEmployeeRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(int id,string userId ,CancellationToken cancellationToken = default); 

    }
}
