using System.ComponentModel;
using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class ProductForm : BaseForm
    {
        private readonly IProductRepository _repository;

        public ProductForm() : base() { }

        public ProductForm(ILogger logger, IProductRepository repository) : base(logger)
        {
            InitializeComponent();
            _repository = repository;

            SearchDebounceTimer.Tick += (s, e) =>
            {
                SearchDebounceTimer.Stop();
                ApplyFilters(resetPage: true);
            };

            ConfigureGrid();
            productTable.DataSource = BindingSource;

            Shown += ProductForm_Shown;
            searchTextBox.TextChanged += (_, _) => OnSearchTextChanged();
            typeFilterComboBox.SelectedIndexChanged += (_, _) => ApplyFilters(resetPage: true);
            sortComboBox.SelectedIndexChanged += (_, _) => ApplyFilters(resetPage: true);
            prevPageButton.Click += (_, _) => ChangePage(-1);
            nextPageButton.Click += (_, _) => ChangePage(1);
        }

        private void ProductForm_Shown(object? sender, EventArgs e)
        {
            ExecuteSafe(() =>
            {
                _repository.Load();
                PopulateTypeFilter();
                sortComboBox.SelectedIndex = 0;
            }, "Load Error");
        }

        private void PopulateTypeFilter()
        {
            var selected = typeFilterComboBox.SelectedItem?.ToString();
            typeFilterComboBox.Items.Clear();
            typeFilterComboBox.Items.Add("All");
            typeFilterComboBox.Items.AddRange(_repository.GetUniqueTypes().ToArray());

            if (selected != null && typeFilterComboBox.Items.Contains(selected)) typeFilterComboBox.SelectedItem = selected;
            else typeFilterComboBox.SelectedIndex = 0;
        }

        protected override void ApplyFilters(bool resetPage = false)
        {
            if (resetPage) CurrentPage = 1;

            var filtered = _repository.GetFiltered(searchTextBox.Text, typeFilterComboBox.SelectedItem?.ToString() ?? "All", sortComboBox.SelectedIndex);
            int totalCount = filtered.Count();

            UpdatePaginationControls(totalCount, pageLabel, prevPageButton, nextPageButton);

            var pageItems = GetPageItems(filtered);
            BindingSource.DataSource = new BindingList<Product>(pageItems);
        }

        protected override void LoadData()
        {
            _repository.Load();
            PopulateTypeFilter();
            ApplyFilters(resetPage: true);
        }

        private void addProductButton_Click(object sender, EventArgs e)
        {
            using var dialog = new ProductDetailForm();
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result != null)
            {
                ExecuteSafe(() =>
                {
                    _repository.Add(dialog.Result);
                    PopulateTypeFilter();
                    ApplyFilters(resetPage: true);
                }, "Save Error");
            }
        }

        private void editProductButton_Click(object sender, EventArgs e)
        {
            if (BindingSource.Current is not Product selected) return;
            using var dialog = new ProductDetailForm(selected);
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result != null)
            {
                ExecuteSafe(() =>
                {
                    _repository.Update(dialog.Result);
                    PopulateTypeFilter();
                    ApplyFilters();
                }, "Update Error");
            }
        }

        private void deleteProductButton_Click(object sender, EventArgs e)
        {
            if (BindingSource.Current is not Product selected) return;
            if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                ExecuteSafe(() =>
                {
                    _repository.Delete(selected);
                    PopulateTypeFilter();
                    ApplyFilters(resetPage: true);
                }, "Delete Error");
            }
        }

        private void ConfigureGrid()
        {
            productTable.AutoGenerateColumns = false;
            productTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productTable.ReadOnly = true;
        }
    }
}
