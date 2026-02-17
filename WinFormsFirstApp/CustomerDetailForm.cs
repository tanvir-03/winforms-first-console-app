using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class CustomerDetailForm : Form
    {
        private readonly Customer? _original;

        public CustomerDetailForm(Customer? customer = null)
        {
            InitializeComponent();
            _original = customer;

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

            var errors = CustomerValidator.Validate(candidate);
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
                if (error.Field == nameof(Customer.Name))
                {
                    errorProvider.SetError(nameTextBox, error.Message);
                }
                else if (error.Field == nameof(Customer.Email))
                {
                    errorProvider.SetError(emailTextBox, error.Message);
                }
                else if (error.Field == nameof(Customer.Address))
                {
                    errorProvider.SetError(addressTextBox, error.Message);
                }
                else if (error.Field == nameof(Customer.DialCode))
                {
                    errorProvider.SetError(dialCodeComboBox, error.Message);
                }
                else if (error.Field == nameof(Customer.PhoneNumber))
                {
                    errorProvider.SetError(phoneTextBox, error.Message);
                }
            }
        }
    }
}

