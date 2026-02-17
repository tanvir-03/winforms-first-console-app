using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerRepository _repository;
        private readonly BindingSource _bindingSource;

        public CustomerForm()
        {
            InitializeComponent();

            _repository = new CustomerRepository(new JsonDataStore());
            _bindingSource = new BindingSource();

            ConfigureGrid();
            Shown += CustomerForm_Shown;
        }

        private void CustomerForm_Shown(object? sender, EventArgs e)
        {
            try
            {
                _repository.Load();
                _bindingSource.DataSource = _repository.Items;
                dataGridView1.DataSource = _bindingSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Failed to load customers: {ex.Message}", "Load Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void addCustomerButton_Click(object sender, EventArgs e)
        {
            using var dialog = new CustomerDetailForm();
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result != null)
            {
                try
                {
                    _repository.Add(dialog.Result);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Failed to save customer: {ex.Message}", "Save Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void editCustomerButton_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedCustomer();
            if (selected == null)
            {
                MessageBox.Show(this, "Select a customer to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new CustomerDetailForm(selected);
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result != null)
            {
                try
                {
                    _repository.Update(dialog.Result);
                    _bindingSource.ResetBindings(false);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Failed to update customer: {ex.Message}", "Save Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void deleteCustomerButton_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedCustomer();
            if (selected == null)
            {
                MessageBox.Show(this, "Select a customer to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(this, "Delete the selected customer?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _repository.Delete(selected);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Failed to delete customer: {ex.Message}", "Delete Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Customer? GetSelectedCustomer()
        {
            if (_bindingSource.Current is Customer current)
            {
                return current;
            }

            return null;
        }
    }
}
