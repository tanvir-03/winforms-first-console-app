using System.ComponentModel;
using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class ProductForm : Form
    {
        private readonly ProductRepository _repository;
        private readonly BindingSource _bindingSource;
        private readonly List<Product> _allProducts = new();
        private const int PageSize = 8;
        private int _currentPage = 1;

        public ProductForm()
        {
            InitializeComponent();

            _repository = new ProductRepository(new JsonDataStore());
            _bindingSource = new BindingSource();

            ConfigureGrid();
            Shown += ProductForm_Shown;
            searchTextBox.TextChanged += (_, _) => ApplyFilters();
            typeFilterComboBox.SelectedIndexChanged += (_, _) => ApplyFilters(resetPage: true);
            sortComboBox.SelectedIndexChanged += (_, _) => ApplyFilters(resetPage: true);
            prevPageButton.Click += (_, _) => ChangePage(-1);
            nextPageButton.Click += (_, _) => ChangePage(1);
        }

        private void ProductForm_Shown(object? sender, EventArgs e)
        {
            try
            {
                _repository.Load();
                LoadProductsFromRepository();
                PopulateTypeFilter();
                sortComboBox.SelectedIndex = 0;
                ApplyFilters(resetPage: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Failed to load products: {ex.Message}", "Load Error",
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

        private void addProductButton_Click(object sender, EventArgs e)
        {
            using var dialog = new ProductDetailForm();
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result != null)
            {
                try
                {
                    _repository.Add(dialog.Result);
                    LoadProductsFromRepository();
                    PopulateTypeFilter();
                    ApplyFilters(resetPage: true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Failed to save product: {ex.Message}", "Save Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void editProductButton_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedProduct();
            if (selected == null)
            {
                MessageBox.Show(this, "Select a product to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new ProductDetailForm(selected);
            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Result != null)
            {
                try
                {
                    _repository.Update(dialog.Result);
                    LoadProductsFromRepository();
                    PopulateTypeFilter();
                    ApplyFilters();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Failed to update product: {ex.Message}", "Save Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void deleteProductButton_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedProduct();
            if (selected == null)
            {
                MessageBox.Show(this, "Select a product to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(this, "Delete the selected product?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _repository.Delete(selected);
                    LoadProductsFromRepository();
                    PopulateTypeFilter();
                    ApplyFilters(resetPage: true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Failed to delete product: {ex.Message}", "Delete Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Product? GetSelectedProduct()
        {
            if (_bindingSource.Current is Product current)
            {
                return _repository.Items.FirstOrDefault(item => item.Id == current.Id);
            }

            return null;
        }

        private void LoadProductsFromRepository()
        {
            _allProducts.Clear();
            _allProducts.AddRange(_repository.Items);
        }

        private void PopulateTypeFilter()
        {
            var selected = typeFilterComboBox.SelectedItem?.ToString();
            var types = _allProducts.Select(product => product.Type)
                .Where(type => !string.IsNullOrWhiteSpace(type))
                .Distinct()
                .OrderBy(type => type)
                .ToList();

            typeFilterComboBox.Items.Clear();
            typeFilterComboBox.Items.Add("All");
            foreach (var type in types)
            {
                typeFilterComboBox.Items.Add(type);
            }

            if (selected != null && typeFilterComboBox.Items.Contains(selected))
            {
                typeFilterComboBox.SelectedItem = selected;
            }
            else
            {
                typeFilterComboBox.SelectedIndex = 0;
            }
        }

        private void ApplyFilters(bool resetPage = false)
        {
            if (resetPage)
            {
                _currentPage = 1;
            }

            var query = _allProducts.AsEnumerable();
            var search = searchTextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var lowered = search.ToLowerInvariant();
                query = query.Where(product =>
                    product.Name.ToLowerInvariant().Contains(lowered) ||
                    product.Type.ToLowerInvariant().Contains(lowered));
            }

            var typeFilter = typeFilterComboBox.SelectedItem?.ToString();
            if (!string.IsNullOrWhiteSpace(typeFilter) && typeFilter != "All")
            {
                query = query.Where(product => product.Type == typeFilter);
            }

            query = sortComboBox.SelectedIndex switch
            {
                1 => query.OrderByDescending(product => product.Name),
                2 => query.OrderBy(product => product.Quantity),
                3 => query.OrderByDescending(product => product.Quantity),
                _ => query.OrderBy(product => product.Name)
            };

            var filtered = query.ToList();
            var totalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)PageSize));
            _currentPage = Math.Min(_currentPage, totalPages);

            var pageItems = filtered
                .Skip((_currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            _bindingSource.DataSource = new BindingList<Product>(pageItems);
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
