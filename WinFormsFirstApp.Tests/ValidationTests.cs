using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;
using Xunit;

namespace WinFormsFirstApp.Tests
{
    public sealed class ValidationTests
    {
        private CustomerValidator _customerValidator;
        private ProductValidator _productValidator;

        public ValidationTests()
        {
            _customerValidator = new CustomerValidator();
            _productValidator = new ProductValidator();
        }

        [Fact]
        public void CustomerValidator_Rejects_Invalid_Fields()
        {
            var customer = new Customer
            {
                Name = "",
                Email = "bad-email",
                Address = "",
                DialCode = "",
                PhoneNumber = "12"
            };

            var result = _customerValidator.Validate(customer);

            Assert.True(result.Errors.Count >= 5);
        }

        [Fact]
        public void CustomerValidator_Allows_Valid_Customer()
        {
            var customer = new Customer
            {
                Name = "Ada",
                Email = "ada@example.com",
                Address = "Dhaka",
                DialCode = "+880",
                PhoneNumber = "01712345678"
            };

            var result = _customerValidator.Validate(customer);

            Assert.Equal(0, result.Errors.Count);
        }

        [Fact]
        public void ProductValidator_Rejects_Invalid_Fields()
        {
            var product = new Product
            {
                Name = "",
                Type = "",
                Quantity = 0
            };

            var result = _productValidator.Validate(product);

            Assert.True(result.Errors.Count >= 3);
        }

        [Fact]
        public void ProductValidator_Allows_Valid_Product()
        {
            var product = new Product
            {
                Name = "Rice",
                Type = "Grocery",
                Quantity = 10
            };

            var result = _productValidator.Validate(product);

            Assert.Equal(0, result.Errors.Count);
        }
    }
}
