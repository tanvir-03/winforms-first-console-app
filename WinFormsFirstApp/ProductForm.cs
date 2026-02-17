using System.ComponentModel;
using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class ProductForm : Form
    {
        private readonly ProductRepository _repository;
        private readonly BindingSource _bindingSource = new();
        private readonly System.Windows.Forms.Timer _searchDebounceTimer;
        private const int PageSize = 8;
        private int _currentPage = 1;

        public ProductForm()
        {
            InitializeComponent();
            _repository = new ProductRepository(new JsonDataStore());

            _searchDebounceTimer = new System.Windows.Forms.Timer { Interval = 300 };
            _searchDebounceTimer.Tick += (s, e) =>
            {
                _searchDebounceTimer.Stop();
                ApplyFilters(resetPage: true);
            };

            ConfigureGrid();
            dataGridView1.DataSource = _bindingSource;

            Shown += ProductForm_Shown;
            searchTextBox.TextChanged += (_, _) =>
            {
                _searchDebounceTimer.Stop();
                _searchDebounceTimer.Start();
            };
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

        private void ApplyFilters(bool resetPage = false)
        {
            if (resetPage) _currentPage = 1;

            var filtered = _repository.GetFiltered(searchTextBox.Text, typeFilterComboBox.SelectedItem?.ToString() ?? "All", sortComboBox.SelectedIndex);
            int totalCount = filtered.Count();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);

            var pageItems = filtered.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList();
            _bindingSource.DataSource = new BindingList<Product>(pageItems);

            pageLabel.Text = $"Page {_currentPage} of {totalPages}";
            prevPageButton.Enabled = _currentPage > 1;
            nextPageButton.Enabled = _currentPage < totalPages;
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
            if (_bindingSource.Current is not Product selected) return;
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
            if (_bindingSource.Current is not Product selected) return;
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

        private void ChangePage(int delta)
        {
            _currentPage += delta;
            ApplyFilters();
        }

        private void ExecuteSafe(Action action, string errorTitle)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, errorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ConfigureGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
        }
    }
}
