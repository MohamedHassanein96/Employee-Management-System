namespace Employee_Management_System.Contracts.Employee
{
    public class EmployeeRequestValidator : AbstractValidator<EmployeeRequest>
    {
        public EmployeeRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50).WithMessage("First name is required."); ;
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(50).WithMessage("First name is required."); ;
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Valid email is required."); ;
            RuleFor(x=>x.PhoneNumber).Matches(@"^(01)[0-9]{9}$").WithMessage("Phone number must be a valid Egyptian number (e.g. 01012345678).");
            
        }
    }
}