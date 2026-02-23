namespace WinFormsFirstApp
{
    partial class CustomerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            addCustomerButton = new Button();
            editCustomerButton = new Button();
            deleteCustomerButton = new Button();
            searchLabel = new Label();
            searchTextBox = new TextBox();
            sortLabel = new Label();
            sortComboBox = new ComboBox();
            customerTable = new DataGridView();
            customerName = new DataGridViewTextBoxColumn();
            customerEmail = new DataGridViewTextBoxColumn();
            customerAddress = new DataGridViewTextBoxColumn();
            customerPhoneNumber = new DataGridViewTextBoxColumn();
            prevPageButton = new Button();
            nextPageButton = new Button();
            pageLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)customerTable).BeginInit();
            SuspendLayout();
            // 
            // addCustomerButton
            // 
            addCustomerButton.Location = new Point(20, 15);
            addCustomerButton.Name = "addCustomerButton";
            addCustomerButton.Size = new Size(110, 30);
            addCustomerButton.TabIndex = 0;
            addCustomerButton.Text = "Add";
            addCustomerButton.UseVisualStyleBackColor = true;
            addCustomerButton.Click += addCustomerButton_Click;
            // 
            // editCustomerButton
            // 
            editCustomerButton.Location = new Point(140, 15);
            editCustomerButton.Name = "editCustomerButton";
            editCustomerButton.Size = new Size(110, 30);
            editCustomerButton.TabIndex = 1;
            editCustomerButton.Text = "Edit";
            editCustomerButton.UseVisualStyleBackColor = true;
            editCustomerButton.Click += editCustomerButton_Click;
            // 
            // deleteCustomerButton
            // 
            deleteCustomerButton.Location = new Point(260, 15);
            deleteCustomerButton.Name = "deleteCustomerButton";
            deleteCustomerButton.Size = new Size(110, 30);
            deleteCustomerButton.TabIndex = 2;
            deleteCustomerButton.Text = "Delete";
            deleteCustomerButton.UseVisualStyleBackColor = true;
            deleteCustomerButton.Click += deleteCustomerButton_Click;
            // 
            // searchLabel
            // 
            searchLabel.AutoSize = true;
            searchLabel.Location = new Point(390, 20);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(53, 20);
            searchLabel.TabIndex = 3;
            searchLabel.Text = "Search";
            // 
            // searchTextBox
            // 
            searchTextBox.Location = new Point(450, 16);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Name, email, phone";
            searchTextBox.Size = new Size(160, 27);
            searchTextBox.TabIndex = 4;
            // 
            // sortLabel
            // 
            sortLabel.AutoSize = true;
            sortLabel.Location = new Point(620, 20);
            sortLabel.Name = "sortLabel";
            sortLabel.Size = new Size(35, 20);
            sortLabel.TabIndex = 5;
            sortLabel.Text = "Sort";
            // 
            // sortComboBox
            // 
            sortComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            sortComboBox.FormattingEnabled = true;
            sortComboBox.Items.AddRange(new object[] { "Name (A-Z)", "Name (Z-A)", "Email (A-Z)", "Email (Z-A)" });
            sortComboBox.Location = new Point(660, 16);
            sortComboBox.Name = "sortComboBox";
            sortComboBox.Size = new Size(120, 28);
            sortComboBox.TabIndex = 6;
            // 
            // customerTable
            // 
            customerTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            customerTable.Columns.AddRange(new DataGridViewColumn[] { customerName, customerEmail, customerAddress, customerPhoneNumber });
            customerTable.Location = new Point(20, 60);
            customerTable.Name = "customerTable";
            customerTable.RowHeadersWidth = 51;
            customerTable.Size = new Size(760, 340);
            customerTable.TabIndex = 7;
            // 
            // customerName
            // 
            customerName.DataPropertyName = "Name";
            customerName.HeaderText = "Name";
            customerName.MinimumWidth = 6;
            customerName.Name = "customerName";
            customerName.Width = 150;
            // 
            // customerEmail
            // 
            customerEmail.DataPropertyName = "Email";
            customerEmail.HeaderText = "Email";
            customerEmail.MinimumWidth = 6;
            customerEmail.Name = "customerEmail";
            customerEmail.Width = 200;
            // 
            // customerAddress
            // 
            customerAddress.DataPropertyName = "Address";
            customerAddress.HeaderText = "Address";
            customerAddress.MinimumWidth = 6;
            customerAddress.Name = "customerAddress";
            customerAddress.Width = 200;
            // 
            // customerPhoneNumber
            // 
            customerPhoneNumber.DataPropertyName = "FullPhone";
            customerPhoneNumber.HeaderText = "Phone";
            customerPhoneNumber.MinimumWidth = 6;
            customerPhoneNumber.Name = "customerPhoneNumber";
            customerPhoneNumber.Width = 150;
            // 
            // prevPageButton
            // 
            prevPageButton.Location = new Point(20, 415);
            prevPageButton.Name = "prevPageButton";
            prevPageButton.Size = new Size(80, 28);
            prevPageButton.TabIndex = 8;
            prevPageButton.Text = "Prev";
            prevPageButton.UseVisualStyleBackColor = true;
            // 
            // nextPageButton
            // 
            nextPageButton.Location = new Point(110, 415);
            nextPageButton.Name = "nextPageButton";
            nextPageButton.Size = new Size(80, 28);
            nextPageButton.TabIndex = 9;
            nextPageButton.Text = "Next";
            nextPageButton.UseVisualStyleBackColor = true;
            // 
            // pageLabel
            // 
            pageLabel.AutoSize = true;
            pageLabel.Location = new Point(210, 420);
            pageLabel.Name = "pageLabel";
            pageLabel.Size = new Size(88, 20);
            pageLabel.TabIndex = 10;
            pageLabel.Text = "Page 1 of 1";
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 470);
            Controls.Add(pageLabel);
            Controls.Add(nextPageButton);
            Controls.Add(prevPageButton);
            Controls.Add(customerTable);
            Controls.Add(sortComboBox);
            Controls.Add(sortLabel);
            Controls.Add(searchTextBox);
            Controls.Add(searchLabel);
            Controls.Add(deleteCustomerButton);
            Controls.Add(editCustomerButton);
            Controls.Add(addCustomerButton);
            Name = "CustomerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Customers";
            ((System.ComponentModel.ISupportInitialize)customerTable).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button addCustomerButton;
        private Button editCustomerButton;
        private Button deleteCustomerButton;
        private Label searchLabel;
        private TextBox searchTextBox;
        private Label sortLabel;
        private ComboBox sortComboBox;
        private DataGridView customerTable;
        private DataGridViewTextBoxColumn customerName;
        private DataGridViewTextBoxColumn customerAddress;
        private DataGridViewTextBoxColumn customerPhoneNumber;
        private DataGridViewTextBoxColumn customerEmail;
        private Button prevPageButton;
        private Button nextPageButton;
        private Label pageLabel;
    }
}
