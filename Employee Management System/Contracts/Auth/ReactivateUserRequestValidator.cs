namespace Employee_Management_System.Contracts.Auth
{
    public class ReactivateUserRequestValidator: AbstractValidator<ReactivateUserRequest>
    {
        public ReactivateUserRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
    
}
