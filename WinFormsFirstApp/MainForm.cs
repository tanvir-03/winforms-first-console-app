namespace WinFormsFirstApp
{
    public partial class MainForm : Form
    {
        private CustomerForm? _customerForm;
        private ProductForm? _productForm;

        public MainForm()
        {
            InitializeComponent();
        }

        private void customersMenuItem_Click(object sender, EventArgs e)
        {
            if (_customerForm == null || _customerForm.IsDisposed)
            {
                _customerForm = new CustomerForm();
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
                _productForm = new ProductForm();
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

