using FluentValidation;

public class DeleteOrderValidator : AbstractValidator<DeleteOrderRequest>
{
    public DeleteOrderValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
