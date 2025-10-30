namespace Employee_Management_System.Services
{
    public interface IAuthService
    {
        Task<Result<AuthResponse>> GetTokenAsync(string email, string password, CancellationToken cancellationToken = default);
        Task<Result<UserResponse>> CreateUserAsync(RegisterEmployeeRequest request);
        Task<Result> DeactivateAsync(DeactivateRequest request);
        Task<Result<IEnumerable<DeactivatedUsersResponse>>> GetAllDeactivatedAsync(CancellationToken cancellationToken = default);
        Task<Result> ReactivateUserAsync(ReactivateUserRequest request,CancellationToken cancellationToken = default);
        Task<Result> UpdateEmailAsync(int id, UpdateEmailRequest request, CancellationToken cancellationToken = default);

    }
}
