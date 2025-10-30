namespace Employee_Management_System.Contracts.Employee
{
    public class UpdateEmployeeRequestValidator :AbstractValidator<UpdateEmployeeRequest>
    {
        public UpdateEmployeeRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50).WithMessage("First name is required."); 
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(50).WithMessage("First name is required."); 
            RuleFor(x => x.DepartmentId).NotEmpty().GreaterThan(0).WithMessage("Must be greater than 0.");
            RuleFor(x => x.WorkPhoneNumber).NotEmpty()
                   .Matches(@"^(01)[0-9]{9}$")
                   .WithMessage("Phone number must be a valid Egyptian number (e.g. 01012345678).");
           
        }
    }
}
