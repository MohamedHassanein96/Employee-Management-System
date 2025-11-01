namespace Employee_Management_System.Services
{
    public class SalaryService(ApplicationDbContext _context) : ISalaryService
    {
        public async Task<Result<SalaryResponse>> AddAsync(int employeeId, SalaryRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _context.Employees.AnyAsync(e => e.Id == employeeId, cancellationToken))
                return Result.Failure<SalaryResponse>(EmployeeErrors.EmployeeNotFound);

            var salary = request.Adapt<Salary>();
            salary.EmployeeId = employeeId;

            await _context.AddAsync(salary, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success(salary.Adapt<SalaryResponse>());
        }

        public async Task<Result> UpdateAsync(int employeeId, int salaryId, SalaryRequest request, CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees
               .Include(e => e.Salaries)
               .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);


            if (employee is null)
                return Result.Failure(EmployeeErrors.EmployeeNotFound);


            var salary = employee.Salaries.FirstOrDefault(s => s.Id == salaryId);
            if (salary is null)
                return Result.Failure(SalaryErrors.SalaryNotFound);

            salary = request.Adapt(salary);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success(salary.Adapt<SalaryResponse>());
        }

        public async Task<Result<EmployeeSalaryResponse>> GetAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees
                       .Include(e => e.User)
                       .Include(e => e.Salaries)
                       .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);

            if (employee is null)
                return Result.Failure<EmployeeSalaryResponse>(EmployeeErrors.EmployeeNotFound);

            var employeeSalaryResponse = new EmployeeSalaryResponse(
                $"{employee!.User.FirstName} {employee!.User.LastName}",
                employee.Id,
                employee.Salaries.Select(x => new SalaryDetails(
                    x.Id,
                    x.Amount,
                    x.EffectiveFrom,
                    x.EffectiveTo
                    )
                )
            );
            return Result.Success(employeeSalaryResponse);

        }
    }
}
