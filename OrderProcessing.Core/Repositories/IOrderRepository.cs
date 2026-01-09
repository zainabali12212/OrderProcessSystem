
using OrderProcessing.Core.Models;

namespace OrderProcessing.Core.Repositories
{
    public interface IOrderRepository
    {
        void Save(Order order);
        Order? GetById(Guid id);
        bool Exists(Guid id);
    }
}