using OrderProcessing.Core.Models;
using OrderProcessing.Core.Repositories;

namespace OrderProcessing.Core.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public void PlaceOrder(Order order)
        {
            if (order.Quantity <= 0)
                throw new ArgumentException("Order quantity must be greater than 0");

            if (_repository.Exists(order.Id))
                throw new InvalidOperationException("Order ID must be unique");

            if (string.IsNullOrWhiteSpace(order.Name))
                throw new ArgumentException("Order data (Name) is required");

            _repository.Save(order);
        }

        public Order? GetOrder(Guid id)
        {
            return _repository.GetById(id);
        }
    }
}