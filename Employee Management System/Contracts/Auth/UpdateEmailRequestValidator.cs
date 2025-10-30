namespace Employee_Management_System.Contracts.Auth
{
    public class UpdateEmailRequestValidator :AbstractValidator<UpdateEmailRequest>
    {
        public UpdateEmailRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
}
