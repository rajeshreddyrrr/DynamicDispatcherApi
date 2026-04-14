
# Upgraded Dynamic Dispatcher API

A dynamic, multi-tenant ASP.NET Core API that uses a registry pattern to dynamically dispatch requests to service methods without explicit route definitions. Built with .NET 10, FluentValidation, and multi-authentication support.

## Features
- **Multi-Auth Support**: Azure AD and Google OAuth2 authentication
- **Multi-Tenant Architecture**: Tenant-aware request routing using `X-Tenant-Id` header or claims
- **Dynamic API Dispatcher**: Register and execute service methods dynamically via REST API
- **FluentValidation Integration**: Automatic validation for request payloads
- **Swagger Documentation**: Dynamically generated OpenAPI documentation for registered endpoints
- **Exception Handling**: Global middleware for consistent error responses
- **JWT Bearer Authentication**: Secured endpoints with token-based access control

## Quick Start

### Prerequisites
- .NET 10 SDK
- Visual Studio 2026 or compatible IDE

### Installation & Running
```bash
dotnet restore
dotnet run
```

The API will be available at `https://localhost:<port>`

### Access Swagger
Navigate to `https://localhost:<port>/swagger/index.html`

## API Usage

### Sample Request - Create Order
```http
POST /api/dynamic/order/create HTTP/1.1
Host: localhost:5001
Authorization: Bearer <your-jwt-token>
X-Tenant-Id: tenant-123
Content-Type: application/json

{
  "customerId": 1,
  "amount": 100.50
}
```

### Response
```json
{
  "message": "Order Created",
  "customerId": 1,
  "amount": 100.50
}
```

## Architecture & Class Reference

### Core Classes

#### **Controllers/DynamicController.cs**
- **Purpose**: HTTP endpoint handler for dynamic API requests
- **Attributes**: `[Authorize]`, `[ApiController]`, `[Route("api/dynamic")]`
- **Endpoints**:
  - `POST /api/dynamic/{className}/{methodName}` - Execute with JSON body payload
  - `GET /api/dynamic/{className}/{methodName}` - Execute with query parameters
- **Dependencies**: `IActionDispatcher`
- **Responsibility**: Route incoming HTTP requests to the dispatcher and return results

#### **Core/ActionDispatcher.cs**
- **Purpose**: Core orchestrator that executes registered actions
- **Interface**: `IActionDispatcher`
- **Key Method**: `ExecuteAsync(string className, string methodName, JsonElement payload)`
- **Process Flow**:
  1. Look up action descriptor in registry
  2. Deserialize JSON payload to request type
  3. Validate request using FluentValidation
  4. Execute the registered executor function
  5. Return result or throw ValidationException
- **Dependencies**: `IActionRegistry`, `IValidatorFactory`, `TenantContext`, `IServiceProvider`

#### **Core/ActionRegistry.cs**
- **Purpose**: Registry of available dynamic actions (singleton)
- **Interface**: `IActionRegistry`
- **Key Methods**:
  - `Get(string className, string methodName)` - Retrieve action descriptor
  - `GetAll()` - Get list of all registered actions
- **ActionDescriptor**: Contains:
  - `RequestType` - Type to deserialize payload to
  - `Executor` - Async delegate that performs the action
- **Usage**: Stores mapping of "class.method" keys to action handlers

#### **Services/OrderService.cs**
- **Purpose**: Business logic for order operations
- **Method**: `CreateOrder(CreateOrderRequest request)`
- **Responsibility**: Processes order creation and returns order summary
- **Returns**: `Task<object>` with order confirmation and details

#### **Models/CreateOrderRequest.cs**
- **Purpose**: Data model for order creation requests
- **Properties**:
  - `CustomerId` (int) - ID of the customer
  - `Amount` (decimal) - Order amount

#### **Validators/CreateOrderValidator.cs**
- **Purpose**: FluentValidation rules for `CreateOrderRequest`
- **Validation Rules**:
  - `CustomerId` must be greater than 0
  - `Amount` must be greater than 0
- **Inheritance**: `AbstractValidator<CreateOrderRequest>`

#### **Core/ValidatorFactory.cs**
- **Purpose**: Factory to retrieve validators from DI container
- **Class**: `ServiceProviderValidatorFactory`
- **Implements**: `IValidatorFactory`
- **Key Methods**:
  - `GetValidator<T>()` - Generic method to get typed validator
  - `GetValidator(Type type)` - Reflection-based generic type resolution

#### **Middleware/ExceptionMiddleware.cs**
- **Purpose**: Global exception handler
- **Catches**:
  - `ValidationException` → Returns 400 Bad Request with error details
  - `General Exception` → Returns 500 Internal Server Error
- **Execution**: Invoked before request reaches controller

#### **MultiTenancy/TenantContext.cs**
- **Purpose**: Holds tenant information for the current request
- **Scope**: Scoped to HTTP request
- **Property**: `TenantId` (string) - Current tenant identifier

#### **MultiTenancy/TenantResolver.cs**
- **Purpose**: Determines tenant ID from request
- **Interface**: `ITenantResolver`
- **Logic** (in priority order):
  1. Check `X-Tenant-Id` header
  2. Extract `tid` claim from JWT token
  3. Default to "default" tenant
- **Used By**: `TenantMiddleware`

#### **MultiTenancy/TenantMiddleware.cs**
- **Purpose**: Middleware that resolves and sets tenant context
- **Execution**: Early in pipeline (after exception middleware)
- **Process**:
  1. Calls `ITenantResolver` to get tenant ID
  2. Sets `TenantContext.TenantId`
  3. Passes control to next middleware

#### **Core/DynamicApiDocumentFilter.cs**
- **Purpose**: Dynamically generates Swagger/OpenAPI documentation
- **Implements**: `IDocumentFilter` (Swashbuckle)
- **Process**:
  1. Reads all registered actions from `IActionRegistry`
  2. Creates OpenAPI path items for each action
  3. Generates POST operation definitions
  4. Injects into Swagger document at runtime

#### **Program.cs**
- **Purpose**: Application startup and dependency injection configuration
- **Configuration**:
  - Controllers and HTTP context accessor
  - DI registration for services, middleware, and factories
  - JWT Bearer authentication schemes (Azure AD, Google)
  - Swagger/OpenAPI with dynamic document filter
  - Middleware pipeline setup
- **Authentication Schemes**:
  - **AzureAD**: Authority from `login.microsoftonline.com`
  - **Google**: Authority from `accounts.google.com`

---

## Data Flow Diagram

```
HTTP Request (POST /api/dynamic/order/create)
    ↓
ExceptionMiddleware (Catch & handle exceptions)
    ↓
TenantMiddleware (Resolve & set TenantContext)
    ↓
Authentication Middleware (Validate JWT token)
    ↓
Authorization Middleware (Check [Authorize] attribute)
    ↓
DynamicController.Post()
    ├─ Extract className, methodName, payload
    └─ Call IActionDispatcher.ExecuteAsync()
        ↓
ActionDispatcher.ExecuteAsync()
    ├─ IActionRegistry.Get() → Retrieve ActionDescriptor
    │   ├─ Lookup: "order.create"
    │   └─ Return: Descriptor with Executor & RequestType
    │
    ├─ JsonElement.Deserialize() → Convert to CreateOrderRequest
    │
    ├─ IValidatorFactory.GetValidator() → Get CreateOrderValidator
    │   └─ validator.ValidateAsync() → Validate CustomerId & Amount
    │       ├─ If Invalid → throw ValidationException (400 response)
    │       └─ If Valid → Continue
    │
    └─ Executor() → Call OrderService.CreateOrder()
        ↓
OrderService.CreateOrder(request)
    └─ Return order confirmation object
        ↓
ActionDispatcher → Return result
    ↓
DynamicController → Ok(result) [200 response]
    ↓
ExceptionMiddleware (Pass through on success)
    ↓
HTTP Response [200 OK with JSON]
    └─ { "message": "Order Created", "customerId": 1, "amount": 100.50 }

Error Path (ValidationException):
ExceptionMiddleware.Invoke()
    ├─ Catch ValidationException
    ├─ context.Response.StatusCode = 400
    └─ WriteAsJsonAsync({ error: "validation error message" })
        ↓
HTTP Response [400 Bad Request]
```

---

## Debugging Steps

### 1. **Enable Debug Logging**
Add to `Program.cs` before `var app = builder.Build()`:
```csharp
builder.Logging.AddConsole().SetMinimumLevel(LogLevel.Debug);
```

### 2. **Set Breakpoints in Key Flow Points**
- **DynamicController.Post()** - Verify incoming request parameters
- **ActionDispatcher.ExecuteAsync()** - Check registry lookup and deserialization
- **CreateOrderValidator** - Trace validation logic
- **OrderService.CreateOrder()** - Confirm business logic execution

### 3. **Inspect Tenant Resolution**
In `TenantMiddleware` or `TenantResolver`, add logging:
```csharp
_logger.LogInformation($"Resolved TenantId: {context.TenantContext.TenantId}");
```
Check the `X-Tenant-Id` header and JWT claims in request.

### 4. **Test Registry Lookup**
To verify `ActionRegistry` contains expected actions:
```csharp
var allActions = _registry.GetAll();
// Breakpoint here to inspect registered actions
foreach (var action in allActions)
{
    Debug.WriteLine($"Registered: {action.Class}.{action.Method}");
}
```

### 5. **Test API via Swagger UI**
1. Navigate to `/swagger/index.html`
2. Click **Authorize** button
3. Paste a valid JWT token
4. Click **Try it out** on any dynamic endpoint
5. Check **Response** for errors or results

### 6. **Test via cURL or Postman**
```bash
# Get JWT token first (example for testing)
curl -X POST "https://login.microsoftonline.com/common/oauth2/v2.0/token" \
  -d "client_id=YOUR_CLIENT_ID&client_secret=YOUR_CLIENT_SECRET&grant_type=client_credentials"

# Call API with token
curl -X POST "https://localhost:5001/api/dynamic/order/create" \
  -H "Authorization: Bearer <token>" \
  -H "X-Tenant-Id: tenant-123" \
  -H "Content-Type: application/json" \
  -d '{"customerId": 1, "amount": 100.50}'
```

### 7. **Validation Failure Debugging**
If validation fails:
- Check `CreateOrderValidator` rules
- Verify `CustomerId > 0` and `Amount > 0`
- Response will show: `{ "error": "ValidationException: ..." }`

### 8. **Action Not Found Debugging**
If "Not found" exception occurs in `ActionRegistry.Get()`:
- Verify `className` and `methodName` parameters match registered key format
- Check registry: is "order.create" entry present?
- Key comparison is **case-insensitive** (OrdinalIgnoreCase)

### 9. **Authentication Issues Debugging**
- Check JWT token expiration
- Verify token audience matches configured audience
- Review `AzureAD` or `Google` scheme configuration in `Program.cs`
- Use JWT decoder at https://jwt.io to inspect claims

### 10. **Monitor Output Window**
In Visual Studio:
- **View** → **Output** → Select debug pane
- Filter by project name to see logging output
- Look for tenant resolution, validation results, and execution trace

### 11. **Exception Details in Middleware**
Modify `ExceptionMiddleware` temporarily for detailed debugging:
```csharp
catch (Exception ex)
{
    context.Response.StatusCode = 500;
    await context.Response.WriteAsJsonAsync(new 
    { 
        error = "Internal Server Error",
        details = ex.Message,  // Add for debugging
        stackTrace = ex.StackTrace  // Add for debugging
    });
}
```
**Note**: Remove details/stackTrace in production for security.

### 12. **View All Registered Endpoints**
Create a debug endpoint in `DynamicController`:
```csharp
[HttpGet("debug/registered")]
public IActionResult GetRegistered()
{
    var actions = _dispatcher._registry.GetAll();
    return Ok(actions);
}
```

---

## Configuration & Customization

### Add New Dynamic Action
1. **Create request model** in `Models/` folder
2. **Create validator** in `Validators/` folder (inherit from `AbstractValidator<T>`)
3. **Create service method** in `Services/`
4. **Register in `ActionRegistry`**:
```csharp
["namespace.methodname"] = new ActionDescriptor
{
    RequestType = typeof(YourRequestModel),
    Executor = async (sp, payload) =>
    {
        var svc = sp.GetRequiredService<YourService>();
        var req = payload.Deserialize<YourRequestModel>();
        return await svc.YourMethod(req);
    }
}
```
5. **Validate** via Swagger UI at `/swagger`

### Change Authentication Scheme
Edit `Program.cs` to modify or add authentication schemes for Azure AD, Google, or other OAuth2 providers.

### Modify Validation Rules
Update `CreateOrderValidator` or create new validators for new request types. FluentValidation provides fluent API for rule definition.

---

## Dependencies
- **AspNetCore**: Framework for web API
- **FluentValidation**: Input validation
- **Swashbuckle**: Swagger/OpenAPI documentation
- **Microsoft.IdentityModel.Tokens**: JWT token handling
- **.NET 10**: Target framework

## License
Internal POC Project
