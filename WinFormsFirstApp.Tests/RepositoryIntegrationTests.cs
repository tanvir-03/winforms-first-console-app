using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;
using Xunit;

namespace WinFormsFirstApp.Tests
{
    public sealed class RepositoryIntegrationTests
    {
        private readonly FileLogger _logger;

        public RepositoryIntegrationTests()
        {
            _logger = new FileLogger();
        }

        #region Customer Repository Tests

        [Fact]
        public void CustomerRepository_Add_Should_Store_Customer()
        {
            // Arrange
            var repository = new CustomerRepository(_logger);
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Name = "John Doe",
                Email = "john@example.com",
                Address = "123 Main St",
                DialCode = "+1",
                PhoneNumber = "5551234567"
            };

            // Act
            repository.Add(customer);

            // Assert
            var all = repository.GetAll().ToList();
            Assert.NotEmpty(all);
            var found = all.FirstOrDefault(c => c.Id == customer.Id);
            Assert.NotNull(found);
            Assert.Equal(customer.Name, found.Name);
            Assert.Equal(customer.Email, found.Email);
        }

        [Fact]
        public void CustomerRepository_Update_Should_Modify_Customer()
        {
            // Arrange
            var repository = new CustomerRepository(_logger);
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Name = "Jane Doe",
                Email = "jane@example.com",
                Address = "456 Oak St",
                DialCode = "+1",
                PhoneNumber = "5559876543"
            };
            repository.Add(customer);

            // Act
            customer.Name = "Jane Smith";
            customer.Email = "jane.smith@example.com";
            repository.Update(customer);

            // Assert
            var updated = repository.GetAll().FirstOrDefault(c => c.Id == customer.Id);
            Assert.NotNull(updated);
            Assert.Equal("Jane Smith", updated.Name);
            Assert.Equal("jane.smith@example.com", updated.Email);
        }

        [Fact]
        public void CustomerRepository_Delete_Should_Remove_Customer()
        {
            // Arrange
            var repository = new CustomerRepository(_logger);
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Name = "Bob Johnson",
                Email = "bob@example.com",
                Address = "789 Elm St",
                DialCode = "+1",
                PhoneNumber = "5551112222"
            };
            repository.Add(customer);

            // Act
            repository.Delete(customer);

            // Assert
            var deleted = repository.GetAll().FirstOrDefault(c => c.Id == customer.Id);
            Assert.Null(deleted);
        }

        [Fact]
        public void CustomerRepository_GetFiltered_Should_Return_Matching_Results()
        {
            // Arrange
            var repository = new CustomerRepository(_logger);
            var customer1 = new Customer
            {
                Id = Guid.NewGuid(),
                Name = "Alice Anderson",
                Email = "alice@example.com",
                Address = "100 Pine St",
                DialCode = "+1",
                PhoneNumber = "5552223333"
            };
            var customer2 = new Customer
            {
                Id = Guid.NewGuid(),
                Name = "Bob Baker",
                Email = "bob@example.com",
                Address = "200 Birch St",
                DialCode = "+1",
                PhoneNumber = "5553334444"
            };
            var customer3 = new Customer
            {
                Id = Guid.NewGuid(),
                Name = "Charlie Brown",
                Email = "charlie@example.com",
                Address = "300 Cedar St",
                DialCode = "+1",
                PhoneNumber = "5554445555"
            };

            repository.Add(customer1);
            repository.Add(customer2);
            repository.Add(customer3);

            // Act
            var results = repository.GetFiltered("Alice", 0).ToList();

            // Assert
            Assert.Single(results);
            Assert.Equal("Alice Anderson", results[0].Name);
        }

        [Fact]
        public void CustomerRepository_GetFiltered_Should_Sort_Correctly()
        {
            // Arrange
            var repository = new CustomerRepository(_logger);
            var customers = new List<Customer>
            {
                new Customer { Id = Guid.NewGuid(), Name = "Zebra", Email = "z@test.com", Address = "Addr Z", DialCode = "+1", PhoneNumber = "9999999999" },
                new Customer { Id = Guid.NewGuid(), Name = "Apple", Email = "a@test.com", Address = "Addr A", DialCode = "+1", PhoneNumber = "1111111111" },
                new Customer { Id = Guid.NewGuid(), Name = "Mango", Email = "m@test.com", Address = "Addr M", DialCode = "+1", PhoneNumber = "5555555555" }
            };

            foreach (var customer in customers)
            {
                repository.Add(customer);
            }

            // Act - Sort ascending (sortIndex = 0)
            var sortedAsc = repository.GetFiltered("", 0).ToList();

            // Assert
            Assert.Equal("Apple", sortedAsc[0].Name);
            Assert.Equal("Mango", sortedAsc[1].Name);
            Assert.Equal("Zebra", sortedAsc[2].Name);
        }

        #endregion

        #region Product Repository Tests

        [Fact]
        public void ProductRepository_Add_Should_Store_Product()
        {
            // Arrange
            var repository = new ProductRepository(_logger);
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Laptop",
                Type = "Electronics",
                Quantity = 10
            };

            // Act
            repository.Add(product);

            // Assert
            var all = repository.GetAll().ToList();
            Assert.NotEmpty(all);
            var found = all.FirstOrDefault(p => p.Id == product.Id);
            Assert.NotNull(found);
            Assert.Equal(product.Name, found.Name);
            Assert.Equal(product.Type, found.Type);
            Assert.Equal(product.Quantity, found.Quantity);
        }

        [Fact]
        public void ProductRepository_Update_Should_Modify_Product()
        {
            // Arrange
            var repository = new ProductRepository(_logger);
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Mouse",
                Type = "Accessory",
                Quantity = 50
            };
            repository.Add(product);

            // Act
            product.Name = "Wireless Mouse";
            product.Quantity = 45;
            repository.Update(product);

            // Assert
            var updated = repository.GetAll().FirstOrDefault(p => p.Id == product.Id);
            Assert.NotNull(updated);
            Assert.Equal("Wireless Mouse", updated.Name);
            Assert.Equal(45, updated.Quantity);
        }

        [Fact]
        public void ProductRepository_Delete_Should_Remove_Product()
        {
            // Arrange
            var repository = new ProductRepository(_logger);
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Keyboard",
                Type = "Accessory",
                Quantity = 25
            };
            repository.Add(product);

            // Act
            repository.Delete(product);

            // Assert
            var deleted = repository.GetAll().FirstOrDefault(p => p.Id == product.Id);
            Assert.Null(deleted);
        }

        [Fact]
        public void ProductRepository_GetFiltered_Should_Return_Matching_Results()
        {
            // Arrange
            var repository = new ProductRepository(_logger);
            var products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Laptop Dell", Type = "Electronics", Quantity = 5 },
                new Product { Id = Guid.NewGuid(), Name = "Laptop HP", Type = "Electronics", Quantity = 8 },
                new Product { Id = Guid.NewGuid(), Name = "Mouse Logitech", Type = "Accessory", Quantity = 50 }
            };

            foreach (var product in products)
            {
                repository.Add(product);
            }

            // Act
            var results = repository.GetFiltered("Laptop", "", 0).ToList();

            // Assert
            Assert.Equal(2, results.Count);
            Assert.All(results, p => Assert.True(p.Name.Contains("Laptop")));
        }

        [Fact]
        public void ProductRepository_GetFiltered_Should_Filter_By_Type()
        {
            // Arrange
            var repository = new ProductRepository(_logger);
            var products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Laptop", Type = "Electronics", Quantity = 5 },
                new Product { Id = Guid.NewGuid(), Name = "Mouse", Type = "Accessory", Quantity = 50 },
                new Product { Id = Guid.NewGuid(), Name = "Monitor", Type = "Electronics", Quantity = 12 }
            };

            foreach (var product in products)
            {
                repository.Add(product);
            }

            // Act
            var results = repository.GetFiltered("", "Electronics", 0).ToList();

            // Assert
            Assert.Equal(2, results.Count);
            Assert.All(results, p => Assert.Equal("Electronics", p.Type));
        }

        [Fact]
        public void ProductRepository_GetFiltered_Should_Sort_By_Quantity()
        {
            // Arrange
            var repository = new ProductRepository(_logger);
            var products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Product A", Type = "Type1", Quantity = 30 },
                new Product { Id = Guid.NewGuid(), Name = "Product B", Type = "Type1", Quantity = 10 },
                new Product { Id = Guid.NewGuid(), Name = "Product C", Type = "Type1", Quantity = 50 }
            };

            foreach (var product in products)
            {
                repository.Add(product);
            }

            // Act - Sort by quantity ascending (sortIndex = 2)
            var sortedAsc = repository.GetFiltered("", "All", 2).ToList();

            // Assert
            Assert.Equal(10, sortedAsc[0].Quantity);
            Assert.Equal(30, sortedAsc[1].Quantity);
            Assert.Equal(50, sortedAsc[2].Quantity);
        }

        [Fact]
        public void ProductRepository_GetUniqueTypes_Should_Return_Distinct_Types()
        {
            // Arrange
            var repository = new ProductRepository(_logger);
            var products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Laptop", Type = "Electronics", Quantity = 5 },
                new Product { Id = Guid.NewGuid(), Name = "Mouse", Type = "Accessory", Quantity = 50 },
                new Product { Id = Guid.NewGuid(), Name = "Monitor", Type = "Electronics", Quantity = 12 },
                new Product { Id = Guid.NewGuid(), Name = "Charger", Type = "Accessory", Quantity = 100 }
            };

            foreach (var product in products)
            {
                repository.Add(product);
            }

            // Act
            var types = repository.GetUniqueTypes();

            // Assert
            Assert.Equal(2, types.Count);
            Assert.Contains("Accessory", types);
            Assert.Contains("Electronics", types);
        }

        #endregion

        #region Integration Scenarios

        [Fact]
        public void Repository_Should_Handle_Multiple_Operations_Correctly()
        {
            // Arrange
            var customerRepo = new CustomerRepository(_logger);
            var productRepo = new ProductRepository(_logger);

            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Name = "Test Customer",
                Email = "test@example.com",
                Address = "Test Address",
                DialCode = "+1",
                PhoneNumber = "5551234567"
            };

            var products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Product A", Type = "Type 1", Quantity = 10 },
                new Product { Id = Guid.NewGuid(), Name = "Product B", Type = "Type 2", Quantity = 20 }
            };

            // Act
            customerRepo.Add(customer);
            foreach (var product in products)
            {
                productRepo.Add(product);
            }

            // Assert - Verify all data is stored
            var storedCustomers = customerRepo.GetAll().ToList();
            var storedProducts = productRepo.GetAll().ToList();

            Assert.Single(storedCustomers);
            Assert.Equal(2, storedProducts.Count);
            Assert.Equal("Test Customer", storedCustomers[0].Name);
        }

        [Fact]
        public void Repositories_Should_Handle_Empty_Operations()
        {
            // Arrange
            var customerRepo = new CustomerRepository(_logger);
            var productRepo = new ProductRepository(_logger);

            // Act
            var customers = customerRepo.GetFiltered("NonExistent", 0).ToList();
            var products = productRepo.GetFiltered("NonExistent", "All", 0).ToList();

            // Assert
            Assert.Empty(customers);
            Assert.Empty(products);
        }

        [Fact]
        public void Repositories_Should_Preserve_Data_After_Update()
        {
            // Arrange
            var customerRepo = new CustomerRepository(_logger);
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Name = "Original Name",
                Email = "original@example.com",
                Address = "Original Address",
                DialCode = "+1",
                PhoneNumber = "1111111111"
            };
            customerRepo.Add(customer);

            // Act
            customer.Name = "Updated Name";
            customer.Address = "Updated Address";
            customerRepo.Update(customer);

            // Assert
            var updated = customerRepo.GetAll().FirstOrDefault(c => c.Id == customer.Id);
            Assert.NotNull(updated);
            Assert.Equal("Updated Name", updated.Name);
            Assert.Equal("Updated Address", updated.Address);
            Assert.Equal("original@example.com", updated.Email); // Email should not change
        }

        #endregion
    }
}
