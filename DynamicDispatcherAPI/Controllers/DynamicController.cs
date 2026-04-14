
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;

//[Authorize]
[ApiController]
[Route("api/dynamic")]
public class DynamicController : ControllerBase
{
    private readonly IActionDispatcher _dispatcher;

    public DynamicController(IActionDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpPost("{className}/{methodName}")]
    public async Task<IActionResult> Post(string className, string methodName, [FromBody] JsonElement payload)
        => Ok(await _dispatcher.ExecuteAsync(className, methodName, payload));

    [HttpGet("{className}/{methodName}")]
    public async Task<IActionResult> Get(string className, string methodName)
    {
        var dict = HttpContext.Request.Query.ToDictionary(k => k.Key, v => (object)v.Value.ToString());
        var options = new JsonSerializerOptions 
        { 
            PropertyNameCaseInsensitive = true,
            NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
        };
        var payload = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(dict, options), options);
        return Ok(await _dispatcher.ExecuteAsync(className, methodName, payload));
    }

    [HttpDelete("{className}/{methodName}")]
    public async Task<IActionResult> Delete(string className, string methodName)
    {
        var dict = HttpContext.Request.Query.ToDictionary(k => k.Key, v => (object)v.Value.ToString());
        var options = new JsonSerializerOptions 
        { 
            PropertyNameCaseInsensitive = true,
            NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
        };
        var payload = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(dict, options), options);
        return Ok(await _dispatcher.ExecuteAsync(className, methodName, payload));
    }
}
