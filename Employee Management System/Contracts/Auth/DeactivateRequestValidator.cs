namespace Employee_Management_System.Contracts.Auth
{
    public class DeactivateRequestValidator:AbstractValidator<DeactivateRequest>
    {
        public DeactivateRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
}
