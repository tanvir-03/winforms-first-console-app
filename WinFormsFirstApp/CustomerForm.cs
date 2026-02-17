using System.ComponentModel;
using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerRepository _repository;
        private readonly BindingSource _bindingSource;
        private readonly List<Customer> _allCustomers = new();
        private const int PageSize = 8;
        private int _currentPage = 1;

        public CustomerForm()
        {
            InitializeComponent();

            _repository = new CustomerRepository(new JsonDataStore());
            _bindingSource = new BindingSource();

            ConfigureGrid();
            Shown += CustomerForm_Shown;
            searchTextBox.TextChanged += (_, _) => ApplyFilters();
            sortComboBox.SelectedIndexChanged += (_, _) => ApplyFilters(resetPage: true);
            prevPageButton.Click += (_, _) => ChangePage(-1);
            nextPageButton.Click += (_, _) => ChangePage(1);
        }

        private void CustomerForm_Shown(object? sender, EventArgs e)
        {
            try
            {
                _repository.Load();
                LoadCustomersFromRepository();
                sortComboBox.SelectedIndex = 0;
                ApplyFilters(resetPage: true);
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
                    LoadCustomersFromRepository();
                    ApplyFilters(resetPage: true);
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
                    LoadCustomersFromRepository();
                    ApplyFilters();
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
                    LoadCustomersFromRepository();
                    ApplyFilters(resetPage: true);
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
                return _repository.Items.FirstOrDefault(item => item.Id == current.Id);
            }

            return null;
        }

        private void LoadCustomersFromRepository()
        {
            _allCustomers.Clear();
            _allCustomers.AddRange(_repository.Items);
        }

        private void ApplyFilters(bool resetPage = false)
        {
            if (resetPage)
            {
                _currentPage = 1;
            }

            var query = _allCustomers.AsEnumerable();
            var search = searchTextBox.Text.Trim();
            var searchDigits = new string(search.Where(char.IsDigit).ToArray());
            if (!string.IsNullOrWhiteSpace(search))
            {
                var lowered = search.ToLowerInvariant();
                query = query.Where(customer =>
                    customer.Name.ToLowerInvariant().Contains(lowered) ||
                    customer.Email.ToLowerInvariant().Contains(lowered) ||
                    customer.Address.ToLowerInvariant().Contains(lowered) ||
                    customer.FullPhone.ToLowerInvariant().Contains(lowered));
            }

            if (!string.IsNullOrWhiteSpace(searchDigits))
            {
                query = query.Where(customer =>
                {
                    var phoneDigits = new string($"{customer.DialCode}{customer.PhoneNumber}".Where(char.IsDigit).ToArray());
                    return phoneDigits.Contains(searchDigits);
                });
            }

            query = sortComboBox.SelectedIndex switch
            {
                1 => query.OrderByDescending(customer => customer.Name),
                2 => query.OrderBy(customer => customer.Email),
                3 => query.OrderByDescending(customer => customer.Email),
                _ => query.OrderBy(customer => customer.Name)
            };

            var filtered = query.ToList();
            var totalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)PageSize));
            _currentPage = Math.Min(_currentPage, totalPages);

            var pageItems = filtered
                .Skip((_currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            _bindingSource.DataSource = new BindingList<Customer>(pageItems);
            dataGridView1.DataSource = _bindingSource;

            pageLabel.Text = $"Page {_currentPage} of {totalPages}";
            prevPageButton.Enabled = _currentPage > 1;
            nextPageButton.Enabled = _currentPage < totalPages;
        }

        private void ChangePage(int delta)
        {
            _currentPage += delta;
            ApplyFilters();
        }
    }
}
