using System.Text.Json;
using OrderProcessing.Core.Models;
using OrderProcessing.Core.Repositories;

namespace OrderProcessing.Infrastructure
{
    public class FileOrderRepository : IOrderRepository
    {
        private readonly string _filePath;

        public FileOrderRepository(string filePath)
        {
            _filePath = filePath;
        }

        public void Save(Order order)
        {
            var orders = ReadAll();
            orders.Add(order);
            File.WriteAllText(_filePath, JsonSerializer.Serialize(orders));
        }

        public Order? GetById(Guid id)
        {
            return ReadAll().FirstOrDefault(o => o.Id == id);
        }

        public bool Exists(Guid id)
        {
            return ReadAll().Any(o => o.Id == id);
        }

        private List<Order> ReadAll()
        {
            if (!File.Exists(_filePath))
                return new List<Order>();

            var content = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Order>>(content) ?? new List<Order>();
        }
    }
}