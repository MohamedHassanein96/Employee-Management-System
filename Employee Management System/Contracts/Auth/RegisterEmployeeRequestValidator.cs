namespace Employee_Management_System.Contracts.Auth
{
    public class RegisterEmployeeRequestValidator :AbstractValidator<RegisterEmployeeRequest>
    {
        public RegisterEmployeeRequestValidator()
        {
            RuleFor(x => x.Email).NotNull().EmailAddress();
            RuleFor(x => x.FirstName).NotNull().MaximumLength(50);
            RuleFor(x => x.LastName).NotNull().MaximumLength(50);
            RuleFor(x => x.Password).NotNull()
                .WithMessage("Password must be at least 8 characters, include an uppercase letter, lowercase letter, number, and special character.");
            
            RuleFor(x => x.Role).NotNull();

            RuleFor(x => x.WorkPhoneNumber).Matches(@"^(01)[0-9]{9}$").NotEmpty()
                .WithMessage("Phone number must be a valid Egyptian number (e.g. 01012345678).");
        }
    }
}
