
namespace Employee_Management_System.Contracts.Department
{
    public class DepartmentRequestValidator:AbstractValidator<DepartmentRequest>
    {
        public DepartmentRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Description).MaximumLength(1000);
        }
    }
}
