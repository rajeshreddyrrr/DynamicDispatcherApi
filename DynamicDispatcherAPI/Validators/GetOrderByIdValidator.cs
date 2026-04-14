using FluentValidation;

public class GetOrderByIdValidator : AbstractValidator<GetOrderByIdRequest>
{
    public GetOrderByIdValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
