using System.ComponentModel;
using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class CustomerForm : BaseForm
    {
        private readonly ICustomerRepository _repository;

        public CustomerForm() : base() { }

        public CustomerForm(ILogger logger, ICustomerRepository repository) : base(logger)
        {
            InitializeComponent();
            _repository = repository;

            SearchDebounceTimer.Tick += (s, e) =>
            {
                SearchDebounceTimer.Stop();
                ApplyFilters(resetPage: true);
            };

            ConfigureGrid();
            customerTable.DataSource = BindingSource;

            Shown += CustomerForm_Shown;
            searchTextBox.TextChanged += (_, _) => OnSearchTextChanged();
            sortComboBox.SelectedIndexChanged += (_, _) => ApplyFilters(resetPage: true);
            prevPageButton.Click += (_, _) => ChangePage(-1);
            nextPageButton.Click += (_, _) => ChangePage(1);
        }

        private void CustomerForm_Shown(object? sender, EventArgs e)
        {
            ExecuteSafe(() =>
            {
                _repository.Load();
                sortComboBox.SelectedIndex = 0;
            }, "Load Error");
        }

        protected override void ApplyFilters(bool resetPage = false)
        {
            if (resetPage) CurrentPage = 1;

            var filtered = _repository.GetFiltered(searchTextBox.Text, sortComboBox.SelectedIndex);
            int totalCount = filtered.Count();

            UpdatePaginationControls(totalCount, pageLabel, prevPageButton, nextPageButton);

            var pageItems = GetPageItems(filtered);
            BindingSource.DataSource = new BindingList<Customer>(pageItems);
        }

        protected override void LoadData()
        {
            _repository.Load();
            ApplyFilters(resetPage: true);
        }

        private void addCustomerButton_Click(object sender, EventArgs e)
        {
            using var dialog = new CustomerDetailForm();
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result != null)
            {
                ExecuteSafe(() =>
                {
                    _repository.Add(dialog.Result);
                    ApplyFilters(resetPage: true);
                }, "Save Error");
            }
        }

        private void editCustomerButton_Click(object sender, EventArgs e)
        {
            if (BindingSource.Current is not Customer selected) return;
            using var dialog = new CustomerDetailForm(selected);
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result != null)
            {
                ExecuteSafe(() =>
                {
                    _repository.Update(dialog.Result);
                    ApplyFilters();
                }, "Update Error");
            }
        }

        private void deleteCustomerButton_Click(object sender, EventArgs e)
        {
            if (BindingSource.Current is not Customer selected) return;
            if (MessageBox.Show("Delete selected customer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                ExecuteSafe(() =>
                {
                    _repository.Delete(selected);
                    ApplyFilters(resetPage: true);
                }, "Delete Error");
            }
        }

        private void ConfigureGrid()
        {
            customerTable.AutoGenerateColumns = false;
            customerTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            customerTable.ReadOnly = true;
        }
    }
}
