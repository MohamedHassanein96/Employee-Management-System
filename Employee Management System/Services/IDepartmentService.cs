namespace Employee_Management_System.Services
{
    public interface IDepartmentService 
    {
        Task<Result<DepartmentResponse>> GetAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<DepartmentResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<DepartmentResponse>> AddAsync(DepartmentRequest request, CancellationToken cancellationToken = default);
        Task<Result> UpdateAsync(int id ,DepartmentRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(int id , string userId, CancellationToken cancellationToken = default);
    }
}
