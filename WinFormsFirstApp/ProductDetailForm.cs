using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class ProductDetailForm : Form
    {
        private readonly Product? _original;

        public ProductDetailForm(Product? product = null)
        {
            InitializeComponent();
            _original = product;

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

            var errors = ProductValidator.Validate(candidate);
            if (errors.Count > 0)
            {
                ApplyErrors(errors);
                return;
            }

            Result = candidate;
            DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void ApplyErrors(IEnumerable<ValidationError> errors)
        {
            foreach (var error in errors)
            {
                if (error.Field == nameof(Product.Name))
                {
                    errorProvider.SetError(nameTextBox, error.Message);
                }
                else if (error.Field == nameof(Product.Type))
                {
                    errorProvider.SetError(typeComboBox, error.Message);
                }
                else if (error.Field == nameof(Product.Quantity))
                {
                    errorProvider.SetError(quantityTextBox, error.Message);
                }
            }
        }
    }
}

