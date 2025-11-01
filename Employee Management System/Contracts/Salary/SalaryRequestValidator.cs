namespace Employee_Management_System.Contracts.Salary
{
    public class SalaryRequestValidator : AbstractValidator<SalaryRequest>
    {
        public SalaryRequestValidator()
        {
            RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Salary amount must be greater than 0.");

            RuleFor(x => x.EffectiveFrom).NotEmpty();
            //.LessThanOrEqualTo(DateTime.UtcNow).WithMessage("EffectiveFrom cannot be in the future.");

            RuleFor(x => x.EffectiveTo)
            .GreaterThan(x => x.EffectiveFrom)
            .When(x => x.EffectiveTo.HasValue)
            .WithMessage("EffectiveTo must be later than EffectiveFrom.");

            RuleFor(x => x)
          .Must(x => x.EffectiveTo == null || x.EffectiveTo > x.EffectiveFrom)
          .WithMessage("EffectiveTo must be greater than EffectiveFrom if provided.");
        }
    }
}
