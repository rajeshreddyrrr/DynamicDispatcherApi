using System.Text.Json;

public interface IActionRegistry
{
    ActionDescriptor Get(string className, string methodName);
    IEnumerable<(string Class, string Method)> GetAll();
    void RegisterAction(string className, string methodName, ActionDescriptor descriptor);
}

public class ActionRegistry : IActionRegistry
{
    private readonly Dictionary<string, ActionDescriptor> _actions = new(StringComparer.OrdinalIgnoreCase);

    public ActionDescriptor Get(string className, string methodName)
    {
        var key = $"{className}.{methodName}";
        if (!_actions.TryGetValue(key, out var d))
            throw new Exception("Not found");
        return d;
    }

    public IEnumerable<(string Class, string Method)> GetAll()
        => _actions.Keys.Select(k => (k.Split('.')[0], k.Split('.')[1]));

    public void RegisterAction(string className, string methodName, ActionDescriptor descriptor)
    {
        var key = $"{className}.{methodName}";
        _actions[key] = descriptor;
    }
}

public class ActionDescriptor
{
    public Func<IServiceProvider, object, Task<object>> Executor { get; set; }
    public Type RequestType { get; set; }
}