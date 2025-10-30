namespace Employee_Management_System.Services
{
    public class EmployeeService(ApplicationDbContext _context, IAuthService _authService) : IEmployeeService
    {
        public async Task<Result<EmployeeResponse>> GetAsync(int id, string roleClaim, string userIdClaim, CancellationToken cancellationToken = default)
        {

            var employee = await _context.Employees.Where(x => x.Id == id).Include(x => x.User).FirstOrDefaultAsync(cancellationToken);
            if (employee is null)
                return Result.Failure<EmployeeResponse>(EmployeeErrors.EmployeeNotFound);

            if (roleClaim == DefaultRoles.Member && userIdClaim != employee.UserId)
                return Result.Failure<EmployeeResponse>(EmployeeErrors.ForbiddenAccess);

            var employeeResponse = new EmployeeResponse
           (
                   employee.Id,
                   employee.User.FirstName,
                   employee.User.LastName,
                   employee.User.Email!,
                   employee.WorkPhoneNumber,
                   DateOnly.FromDateTime(employee.JoiningDate),
                   employee.IsActive
           );



            return Result.Success(employeeResponse);
        }
        public async Task<Result<IEnumerable<EmployeeResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var employees = await _context.Employees
                 .AsNoTracking()
                 .Select(x => new EmployeeResponse(x.Id, x.User.FirstName, x.User.LastName, x.User.Email!, x.WorkPhoneNumber, DateOnly.FromDateTime(x.JoiningDate), x.IsActive))
                 .ToListAsync(cancellationToken);

            return Result.Success<IEnumerable<EmployeeResponse>>(employees);



        }
        public async Task<Result<EmployeeResponse>> AddAsync(int departmentId, RegisterEmployeeRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Departments.AnyAsync(x => x.Id == departmentId, cancellationToken))
                return Result.Failure<EmployeeResponse>(DepartmentErrors.DepartmentNotFound);


            var result = await _authService.CreateUserAsync(request);
            if (!result.IsSuccess)
                return Result.Failure<EmployeeResponse>(result.Error);


            var employee = request.Adapt<Employee>();
            employee.DepartmentId = departmentId;
            employee.UserId = result.Value.ID;



            await _context.AddAsync(employee, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);


            var employeeResponse = new EmployeeResponse
            (
                employee.Id,
                request.FirstName,
                request.LastName,
                request.Email,
                request.WorkPhoneNumber,
                DateOnly.FromDateTime(employee.JoiningDate),
                employee.IsActive
            );

            return Result.Success(employeeResponse);

        }
        public async Task<Result> UpdateEmailAsync(int id, UpdateEmailRequest request, CancellationToken cancellationToken = default)
        {

            var employee = await _context.Employees.Where(x => x.Id == id).Include(x => x.User).FirstOrDefaultAsync(cancellationToken);
            if (employee is null)
                return Result.Failure(EmployeeErrors.EmployeeNotFound);

            var isDuplicatedEmail = await _context.Users.AnyAsync(x => x.Email == request.Email, cancellationToken);
            if (isDuplicatedEmail)
                return Result.Failure(UserErrors.DuplicatedEmail);

            employee.User.Email = request.Email;
            _context.Users.Update(employee.User);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        public async Task<Result> UpdateAsync(int id, string roleClaim, string userIdClaim, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees.Where(x => x.Id == id).Include(x => x.User).FirstOrDefaultAsync(cancellationToken);
            if (employee is null)
                return Result.Failure<EmployeeResponse>(EmployeeErrors.EmployeeNotFound);

            if (roleClaim == DefaultRoles.Member && userIdClaim != employee.UserId)
                return Result.Failure<EmployeeResponse>(EmployeeErrors.ForbiddenAccess);


            employee.User.FirstName = request.FirstName;
            employee.User.LastName = request.LastName;
            employee.DepartmentId = request.DepartmentId;
            employee.WorkPhoneNumber = request.WorkPhoneNumber!;



            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();

        }
        public async Task<Result> DeleteAsync(int id, string userId , CancellationToken cancellationToken = default)
        {
            if (await _context.Employees.FirstOrDefaultAsync(x => x.Id == id && x.IsActive,  cancellationToken) is not { } employee)
                return Result.Failure(EmployeeErrors.EmployeeNotFound);

            employee.IsActive = false;
            employee.DeletedBy = userId;
            employee.DateDeleted = DateTime.UtcNow;

            _context.Update(employee);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

    }
}
