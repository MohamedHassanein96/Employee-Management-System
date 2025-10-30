using System.Collections.Generic;

namespace Employee_Management_System.Services
{
    public class AuthService(UserManager<ApplicationUser> _userManager, SignInManager<ApplicationUser> _signInManager, RoleManager<ApplicationRole> _roleManager, IJwtProvider _jwtProvider) : IAuthService
    {

        public async Task<Result<AuthResponse>> GetTokenAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            if (await _userManager.FindByEmailAsync(email) is not { } user)
                return Result.Failure<AuthResponse>(UserErrors.UserNotFound);

            if (user.IsDisabled)
                return Result.Failure<AuthResponse>(UserErrors.DisabledUser);

            var result = await _signInManager.PasswordSignInAsync(user, password, false, false); // Review
            if (result.Succeeded)
            {
                var userRoles = await _userManager.GetRolesAsync(user);

                var (token, expiresIn) = _jwtProvider.GenerateJwtToken(user, userRoles);

                var authResponse = new AuthResponse(user.Id, user.Email, user.FirstName, user.LastName, token, expiresIn);
                return Result.Success(authResponse);
            }

            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);
        }
        public async Task<Result<UserResponse>> CreateUserAsync(RegisterEmployeeRequest request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser is not null)
                return Result.Failure<UserResponse>(UserErrors.DuplicatedEmail);

            var user = request.Adapt<ApplicationUser>();
            user.EmailConfirmed = true;


            var roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

            if (!roles.Contains(request.Role))
                return Result.Failure<UserResponse>(RoleErrors.RoleNotFound);



            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var error = result.Errors.First();
                return Result.Failure<UserResponse>(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
            }

            await _userManager.AddToRoleAsync(user, request.Role);


            return Result.Success(user.Adapt<UserResponse>());
        }
        public async Task<Result> DeactivateAsync(DeactivateRequest request)
        {
            if (await _userManager.Users.FirstOrDefaultAsync(x => x.Email == request.Email && !x.IsDisabled) is not { } user)
                return Result.Failure(UserErrors.UserNotFound);

            user.IsDisabled = true;
            await _userManager.UpdateAsync(user);

            return Result.Success();

        }
        public async Task<Result<IEnumerable<DeactivatedUsersResponse>>> GetAllDeactivatedAsync(CancellationToken cancellationToken = default)
        {
            return Result.Success<IEnumerable<DeactivatedUsersResponse>>(
                 await _userManager.Users.AsNoTracking()
                 .Where(x=>x.IsDisabled)
                 .Select(x=> new DeactivatedUsersResponse(x.Id ,x.FirstName ,x.LastName ,x.Email!))
                 .ToListAsync(cancellationToken));


        }
        public async Task<Result> ReactivateUserAsync( ReactivateUserRequest request,CancellationToken cancellationToken = default)
        {
           var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Email == request.Email && x.IsDisabled,cancellationToken);
            if (user is null)
                return Result.Failure(UserErrors.UserNotFound);

            user.IsDisabled = false;

            await _userManager.UpdateAsync(user);
            return Result.Success();
        }

    }
}
