using WinFormsFirstApp.Models;
using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class ProductForm : Form
    {
        private readonly ProductRepository _repository;
        private readonly BindingSource _bindingSource;

        public ProductForm()
        {
            InitializeComponent();

            _repository = new ProductRepository(new JsonDataStore());
            _bindingSource = new BindingSource();

            ConfigureGrid();
            Shown += ProductForm_Shown;
        }

        private void ProductForm_Shown(object? sender, EventArgs e)
        {
            try
            {
                _repository.Load();
                _bindingSource.DataSource = _repository.Items;
                dataGridView1.DataSource = _bindingSource;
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
                    _bindingSource.ResetBindings(false);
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
                return current;
            }

            return null;
        }
    }
}
