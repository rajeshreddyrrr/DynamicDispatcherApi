using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

public class ServiceProviderValidatorFactory : IValidatorFactory
{
    private readonly IServiceProvider _sp;
    public ServiceProviderValidatorFactory(IServiceProvider sp) { _sp = sp; }

    public IValidator<T> GetValidator<T>() => _sp.GetService<IValidator<T>>();
    public IValidator GetValidator(Type type)
    {
        var t = typeof(IValidator<>).MakeGenericType(type);
        return (IValidator)_sp.GetService(t);
    }
}