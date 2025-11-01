namespace Employee_Management_System.Services
{
    public class EmployeeService(ApplicationDbContext _context, IAuthService _authService) : IEmployeeService
    {
        public async Task<Result<EmployeeResponse>> GetAsync(int id, string roleClaim, string userIdClaim, CancellationToken cancellationToken = default)
        {

            var employee = await _context.Employees.Where(x => x.Id == id)
                .Include(x => x.User)
                .FirstOrDefaultAsync(cancellationToken);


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
                   employee.IsDeleted,
                   employee.DepartmentId
           );



            return Result.Success(employeeResponse);
        }
        public async Task<Result<IEnumerable<EmployeeResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var employees = await _context.Employees
                 .AsNoTracking()
                 .Select(x => 
                 new EmployeeResponse(
                     x.Id,
                     x.User.FirstName,
                     x.User.LastName,
                     x.User.Email!,
                     x.WorkPhoneNumber,
                     DateOnly.FromDateTime(x.JoiningDate),
                     x.IsDeleted,
                     x.DepartmentId)
                 ).ToListAsync(cancellationToken);


            return Result.Success<IEnumerable<EmployeeResponse>>(employees);



        }
        public async Task<Result<IEnumerable<EmployeeResponse>>> GetAllDeletedAsync(CancellationToken cancellationToken = default)
        {
            var employees = await _context.Employees
                 .AsNoTracking()
                 .Where(x=>x.IsDeleted)
                 .Select(x =>
                 new EmployeeResponse(
                     x.Id,
                     x.User.FirstName,
                     x.User.LastName,
                     x.User.Email!,
                     x.WorkPhoneNumber,
                     DateOnly.FromDateTime(x.JoiningDate),
                     x.IsDeleted,
                     x.DepartmentId)
                 ).ToListAsync(cancellationToken);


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
                employee.IsDeleted,
                employee.DepartmentId
            );

            return Result.Success(employeeResponse);

        }   
        public async Task<Result> UpdateAsync(int id, string roleClaim, string userIdClaim, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
        {

            if (!await _context.Departments.AnyAsync(x => x.Id == request.DepartmentId, cancellationToken))
                return Result.Failure(DepartmentErrors.DepartmentNotFound);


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
            if (await _context.Employees.FirstOrDefaultAsync(x => x.Id == id,  cancellationToken) is not { } employee)
                return Result.Failure(EmployeeErrors.EmployeeNotFound);

            employee.IsDeleted = true;
            employee.DeletedBy = userId;
            employee.DateDeleted = DateTime.UtcNow;

            _context.Update(employee);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
       
    }
}
