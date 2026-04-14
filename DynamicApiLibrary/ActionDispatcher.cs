using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;

public interface IActionDispatcher
{
    Task<object> ExecuteAsync(string className, string methodName, JsonElement payload);
}

public class ActionDispatcher : IActionDispatcher
{
    private readonly IServiceProvider _sp;
    private readonly IActionRegistry _registry;
    private readonly IValidatorFactory _validatorFactory;

    public ActionDispatcher(IServiceProvider sp, IActionRegistry registry, IValidatorFactory validatorFactory)
    {
        _sp = sp;
        _registry = registry;
        _validatorFactory = validatorFactory;
    }

    public async Task<object> ExecuteAsync(string className, string methodName, JsonElement payload)
    {
        var descriptor = _registry.Get(className, methodName);

        object request;
        try
        {
            request = payload.Deserialize(descriptor.RequestType, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            });
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException(
                $"Failed to deserialize payload to '{descriptor.RequestType.Name}'. " +
                $"Payload: {payload}. Error: {ex.Message}", ex);
        }

        var validator = _validatorFactory.GetValidator(descriptor.RequestType);
        if (validator != null)
        {
            var result = await validator.ValidateAsync(new ValidationContext<object>(request));
            if (!result.IsValid)
                throw new ValidationException(result.Errors);
        }

        return await descriptor.Executor(_sp, request);
    }
}