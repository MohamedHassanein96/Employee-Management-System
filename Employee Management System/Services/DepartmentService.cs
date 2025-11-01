namespace Employee_Management_System.Services
{
    public class DepartmentService(ApplicationDbContext _context) : IDepartmentService
    {
        public async Task<Result<DepartmentResponse>> GetAsync(int id, CancellationToken cancellationToken = default)
        {
            if (await _context.Departments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken) is not Department department)
                return Result.Failure<DepartmentResponse>(DepartmentErrors.DepartmentNotFound);

            return Result.Success(department.Adapt<DepartmentResponse>());

        }
        public async Task<Result<DepartmentResponse>> AddAsync(DepartmentRequest request, CancellationToken cancellationToken = default)
        {
            var isDuplicatedDepartmentTitle = await _context.Departments.IgnoreQueryFilters().AnyAsync(d=>d.Name == request.Name,cancellationToken);
            if (isDuplicatedDepartmentTitle)
                return Result.Failure<DepartmentResponse>(DepartmentErrors.DuplicatedDepartmentTitle);

            var department = request.Adapt<Department>();

            await _context.AddAsync(department, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success(department.Adapt<DepartmentResponse>());
        }
        public async Task<Result> DeleteAsync(int id,string userId, CancellationToken cancellationToken = default)
        {          
            var rowsAffected = await _context.Departments
                .Where(x => x.Id == id && !x.IsDeleted)
                .ExecuteUpdateAsync(
                 setters => setters
                .SetProperty(x => x.IsDeleted,true)
                .SetProperty(x => x.DateDeleted,DateTime.UtcNow)
                .SetProperty(x => x.DeletedBy, userId)
                
                ,cancellationToken
                );
            if (rowsAffected > 0)
                return Result.Success();


            return Result.Failure(DepartmentErrors.DepartmentNotFound);
        }
        public async Task<IEnumerable<DepartmentResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
           return await _context.Departments.AsNoTracking().ProjectToType<DepartmentResponse>().ToListAsync(cancellationToken);
        }
       

        public async Task<Result> UpdateAsync(int id,DepartmentRequest request, CancellationToken cancellationToken = default)
        {
            var isDuplicatedDepartmentTitle = await _context.Departments.IgnoreQueryFilters().AnyAsync(d => d.Name == request.Name && d.Id !=id, cancellationToken);
            if (isDuplicatedDepartmentTitle)
                return Result.Failure(DepartmentErrors.DuplicatedDepartmentTitle);


            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id,cancellationToken);
            if (department is null)
                return Result.Failure(DepartmentErrors.DepartmentNotFound);


            department = request.Adapt(department);

            _context.Departments.Update(department);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();

        }
    }
}
