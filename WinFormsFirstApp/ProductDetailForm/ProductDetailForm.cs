using WinFormsFirstApp.Models;
using WinFormsFirstApp.Native;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class ProductDetailForm : Form
    {
        private readonly Product? _original;
        private readonly ProductValidator _validator;

        public ProductDetailForm(Product? product = null)
        {
            InitializeComponent();
            _original = product;
            _validator = new ProductValidator();

            if (product != null)
            {
                nameTextBox.Text = product.Name;
                typeComboBox.SelectedItem = product.Type;
                quantityTextBox.Text = product.Quantity.ToString();
            }

            if (typeComboBox.SelectedIndex < 0 && typeComboBox.Items.Count > 0)
            {
                typeComboBox.SelectedIndex = 0;
            }
        }

        public Product? Result { get; private set; }

        private void saveButton_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            _ = int.TryParse(quantityTextBox.Text.Trim(), out var quantity);
            var candidate = new Product
            {
                Id = _original?.Id ?? Guid.NewGuid(),
                Name = nameTextBox.Text.Trim(),
                Type = typeComboBox.Text,
                Quantity = quantity
            };

            var validationResult = _validator.Validate(candidate);
            if (!validationResult.IsValid)
            {
                ApplyErrors(validationResult);
                return;
            }

            var discountPercent = NativeDiscountInterop.GetDiscountPercent(candidate.Quantity);
            if (discountPercent > 0)
            {
                MessageBox.Show(
                    this,
                    $"Native discount for quantity {candidate.Quantity}: {discountPercent}%",
                    "Discount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            Result = candidate;
            DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void ApplyErrors(FluentValidation.Results.ValidationResult result)
        {
            foreach (var error in result.Errors)
            {
                switch (error.PropertyName)
                {
                    case nameof(Product.Name):
                        errorProvider.SetError(nameTextBox, error.ErrorMessage);
                        break;
                    case nameof(Product.Type):
                        errorProvider.SetError(typeComboBox, error.ErrorMessage);
                        break;
                    case nameof(Product.Quantity):
                        errorProvider.SetError(quantityTextBox, error.ErrorMessage);
                        break;
                }
            }
        }
    }
}
