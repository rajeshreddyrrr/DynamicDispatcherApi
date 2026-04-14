public interface IOrderService
{
    Task<OrderDto> CreateOrder(CreateOrderRequest request);
    Task<DeleteOrderResponse> DeleteOrder(DeleteOrderRequest request);
    Task<IReadOnlyList<OrderDto>> GetAllOrders();
    Task<OrderDto?> GetOrderById(GetOrderByIdRequest request);
}