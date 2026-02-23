using WinFormsFirstApp.Services;

namespace WinFormsFirstApp
{
    public partial class MainForm : Form
    {
        private CustomerForm? _customerForm;
        private ProductForm? _productForm;
        private readonly ILogger _logger;
        private readonly JsonDataStore _dataStore;

        public MainForm()
        {
            InitializeComponent();
            _logger = new FileLogger();
            _dataStore = new JsonDataStore();
        }

        private void customersMenuItem_Click(object sender, EventArgs e)
        {
            if (_customerForm == null || _customerForm.IsDisposed)
            {
                var repo = new CustomerRepository(_dataStore, Config.CustomersFile, _logger);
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
                var repo = new ProductRepository(_dataStore, Config.ProductsFile, _logger);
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
