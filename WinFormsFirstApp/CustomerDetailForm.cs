using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class CustomerDetailForm : Form
    {
        private readonly Customer? _original;
        private readonly CustomerValidator _validator;

        public CustomerDetailForm(Customer? customer = null)
        {
            InitializeComponent();
            _original = customer;
            _validator = new CustomerValidator();

            if (customer != null)
            {
                nameTextBox.Text = customer.Name;
                emailTextBox.Text = customer.Email;
                addressTextBox.Text = customer.Address;
                dialCodeComboBox.SelectedItem = customer.DialCode;
                phoneTextBox.Text = customer.PhoneNumber;
            }

            if (dialCodeComboBox.SelectedIndex < 0 && dialCodeComboBox.Items.Count > 0)
            {
                dialCodeComboBox.SelectedIndex = 0;
            }
        }

        public Customer? Result { get; private set; }

        private void saveButton_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            var candidate = new Customer
            {
                Id = _original?.Id ?? Guid.NewGuid(),
                Name = nameTextBox.Text.Trim(),
                Email = emailTextBox.Text.Trim(),
                Address = addressTextBox.Text.Trim(),
                DialCode = dialCodeComboBox.Text,
                PhoneNumber = phoneTextBox.Text.Trim()
            };

            var validationResult = _validator.Validate(candidate);
            if (!validationResult.IsValid)
            {
                ApplyErrors(validationResult);
                return;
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
                    case nameof(Customer.Name):
                        errorProvider.SetError(nameTextBox, error.ErrorMessage);
                        break;
                    case nameof(Customer.Email):
                        errorProvider.SetError(emailTextBox, error.ErrorMessage);
                        break;
                    case nameof(Customer.Address):
                        errorProvider.SetError(addressTextBox, error.ErrorMessage);
                        break;
                    case nameof(Customer.DialCode):
                        errorProvider.SetError(dialCodeComboBox, error.ErrorMessage);
                        break;
                    case nameof(Customer.PhoneNumber):
                        errorProvider.SetError(phoneTextBox, error.ErrorMessage);
                        break;
                }
            }
        }
    }
}
