using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class MainForm : Form
    {
        private CustomerForm? _customerForm;
        private ProductForm? _productForm;
        private readonly ILogger _logger;

        public MainForm()
        {
            InitializeComponent();
            _logger = new FileLogger();
        }

        private void customersMenuItem_Click(object sender, EventArgs e)
        {
            if (_customerForm == null || _customerForm.IsDisposed)
            {
                var repo = RepositoryFactory.CreateCustomerRepository(_logger);
                _customerForm = new CustomerForm(_logger, repo);
                _customerForm.FormClosed += (_, _) => _customerForm = null;
                _customerForm.Show(this);
            }
            else
            {
                _customerForm.Activate();
            }
        }

        private void productsMenuItem_Click(object sender, EventArgs e)
        {
            if (_productForm == null || _productForm.IsDisposed)
            {
                var repo = RepositoryFactory.CreateProductRepository(_logger);
                _productForm = new ProductForm(_logger, repo);
                _productForm.FormClosed += (_, _) => _productForm = null;
                _productForm.Show(this);
            }
            else
            {
                _productForm.Activate();
            }
        }
    }
}
