namespace DynamicDispatcherApi.Services
{
    public class RegisterServices : IRegisterServices
    {
        private readonly IActionRegistry _actionRegistry;

        public RegisterServices(IActionRegistry actionRegistry)
        {
            _actionRegistry = actionRegistry;
        }

        public void RegisterOrderActions()
        {
            _actionRegistry.RegisterAction("order", "create", new ActionDescriptor
            {
                RequestType = typeof(CreateOrderRequest),
                Executor = async (sp, request) =>
                {
                    var svc = sp.GetRequiredService<IOrderService>();
                    return await svc.CreateOrder((CreateOrderRequest)request);
                }
            });

            _actionRegistry.RegisterAction("order", "getorderbyid", new ActionDescriptor
            {
                RequestType = typeof(GetOrderByIdRequest),
                Executor = async (sp, request) =>
                {
                    var svc = sp.GetRequiredService<IOrderService>();
                    return await svc.GetOrderById((GetOrderByIdRequest)request);
                }
            });

            _actionRegistry.RegisterAction("order", "getallorders", new ActionDescriptor
            {
                RequestType = typeof(GetAllOrdersRequest),
                Executor = async (sp, request) =>
                {
                    var svc = sp.GetRequiredService<IOrderService>();
                    return await svc.GetAllOrders();
                }
            });

            _actionRegistry.RegisterAction("order", "deleteorder", new ActionDescriptor
            {
                RequestType = typeof(DeleteOrderRequest),
                Executor = async (sp, request) =>
                {
                    var svc = sp.GetRequiredService<IOrderService>();
                    return await svc.DeleteOrder((DeleteOrderRequest)request);
                }
            });
        }
    }
}
