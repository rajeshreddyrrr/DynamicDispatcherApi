public class OrderService : IOrderService
{
    private static readonly List<OrderDto> SampleOrders =
    [
        new() { Id = 1, CustomerId = 101, Amount = 99.99m, Status = "Created" },
        new() { Id = 2, CustomerId = 102, Amount = 149.50m, Status = "Processing" },
        new() { Id = 3, CustomerId = 103, Amount = 250.00m, Status = "Shipped" }
    ];

    public Task<OrderDto> CreateOrder(CreateOrderRequest request)
    {
        var nextId = SampleOrders.Count == 0 ? 1 : SampleOrders.Max(x => x.Id) + 1;
        var order = new OrderDto
        {
            Id = nextId,
            CustomerId = request.CustomerId,
            Amount = request.Amount,
            Status = "Created"
        };

        SampleOrders.Add(order);
        return Task.FromResult(order);
    }

    public Task<OrderDto?> GetOrderById(GetOrderByIdRequest request)
    {
        var order = SampleOrders.FirstOrDefault(x => x.Id == request.Id);
        return Task.FromResult(order);
    }

    public Task<IReadOnlyList<OrderDto>> GetAllOrders()
    {
        IReadOnlyList<OrderDto> orders = SampleOrders.ToList();
        return Task.FromResult(orders);
    }

    public Task<DeleteOrderResponse> DeleteOrder(DeleteOrderRequest request)
    {
        var order = SampleOrders.FirstOrDefault(x => x.Id == request.Id);
        if (order is null)
        {
            return Task.FromResult(new DeleteOrderResponse
            {
                Id = request.Id,
                Deleted = false,
                Message = "Order not found"
            });
        }

        SampleOrders.Remove(order);

        return Task.FromResult(new DeleteOrderResponse
        {
            Id = request.Id,
            Deleted = true,
            Message = "Order deleted"
        });
    }
}
