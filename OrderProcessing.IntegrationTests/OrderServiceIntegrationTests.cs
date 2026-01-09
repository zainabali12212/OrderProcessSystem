using OrderProcessing.Core.Models;
using OrderProcessing.Core.Services;
using OrderProcessing.Infrastructure;

namespace OrderProcessing.IntegrationTests
{
    [TestFixture]
    public class OrderServiceIntegrationTests
    {
        private readonly string _testFilePath = "test_orders.json";
        private OrderService _service;

        [SetUp]
        public void Setup()
        {
            if (File.Exists(_testFilePath)) File.Delete(_testFilePath);

            var repository = new FileOrderRepository(_testFilePath);
            _service = new OrderService(repository);
        }

        [Test]
        public void PlaceOrder_ValidOrder_ShouldSaveAndRetrieveCorrectly()
        {
            var order = new Order { Id = Guid.NewGuid(), Name = "Laptop", Quantity = 5 };

            _service.PlaceOrder(order);
            var retrieved = _service.GetOrder(order.Id);

            Assert.That(retrieved, Is.Not.Null);
            Assert.That(retrieved.Name, Is.EqualTo(order.Name));
            Assert.That(File.Exists(_testFilePath), Is.True);
        }

        [Test]
        public void PlaceOrder_QuantityIsZero_ShouldThrowArgumentException()
        {
            var order = new Order { Id = Guid.NewGuid(), Name = "Monitor", Quantity = 0 };

            var ex = Assert.Throws<ArgumentException>(() => _service.PlaceOrder(order));
            Assert.That(ex.Message, Is.EqualTo("Order quantity must be greater than 0"));
        }

        [Test]
        public void PlaceOrder_QuantityIsNegative_ShouldThrowArgumentException()
        {
            var order = new Order { Id = Guid.NewGuid(), Name = "Mouse", Quantity = -1 };

            Assert.Throws<ArgumentException>(() => _service.PlaceOrder(order));
        }

        [Test]
        public void PlaceOrder_NameIsEmpty_ShouldThrowArgumentException()
        {
            var order = new Order { Id = Guid.NewGuid(), Name = "", Quantity = 1 };

            var ex = Assert.Throws<ArgumentException>(() => _service.PlaceOrder(order));
            Assert.That(ex.Message, Is.EqualTo("Order data (Name) is required"));
        }

        [Test]
        public void PlaceOrder_DuplicateId_ShouldThrowInvalidOperationException()
        {
            var sharedId = Guid.NewGuid();
            var order1 = new Order { Id = sharedId, Name = "Product1", Quantity = 1 };
            var order2 = new Order { Id = sharedId, Name = "Product2", Quantity = 2 };

            _service.PlaceOrder(order1);

            var ex = Assert.Throws<InvalidOperationException>(() => _service.PlaceOrder(order2));
            Assert.That(ex.Message, Is.EqualTo("Order ID must be unique"));
        }

        [Test]
        public void GetOrder_WhenIdDoesNotExist_ShouldReturnNull()
        {
            var result = _service.GetOrder(Guid.NewGuid());
            Assert.That(result, Is.Null);
        }

        [TearDown]
        public void Cleanup()
        {
            if (File.Exists(_testFilePath)) File.Delete(_testFilePath);
        }
    }
}