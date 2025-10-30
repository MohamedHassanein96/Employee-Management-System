using FluentValidation;

namespace Employee_Management_System.Contracts.Department
{
    public class DepartmentRequestValidator:AbstractValidator<DepartmentRequest>
    {
        public DepartmentRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Description).MaximumLength(1000);
        }
    }
}
