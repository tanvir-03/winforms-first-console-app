namespace WinFormsFirstApp
{
    partial class ProductForm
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
            addProductButton = new Button();
            editProductButton = new Button();
            deleteProductButton = new Button();
            searchLabel = new Label();
            searchTextBox = new TextBox();
            typeFilterLabel = new Label();
            typeFilterComboBox = new ComboBox();
            sortLabel = new Label();
            sortComboBox = new ComboBox();
            productTable = new DataGridView();
            prevPageButton = new Button();
            nextPageButton = new Button();
            pageLabel = new Label();
            productName = new DataGridViewTextBoxColumn();
            productType = new DataGridViewTextBoxColumn();
            productQuantity = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)BindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productTable).BeginInit();
            SuspendLayout();
            // 
            // addProductButton
            // 
            addProductButton.Location = new Point(20, 15);
            addProductButton.Name = "addProductButton";
            addProductButton.Size = new Size(110, 30);
            addProductButton.TabIndex = 0;
            addProductButton.Text = "Add";
            addProductButton.UseVisualStyleBackColor = true;
            addProductButton.Click += addProductButton_Click;
            // 
            // editProductButton
            // 
            editProductButton.Location = new Point(140, 15);
            editProductButton.Name = "editProductButton";
            editProductButton.Size = new Size(110, 30);
            editProductButton.TabIndex = 1;
            editProductButton.Text = "Edit";
            editProductButton.UseVisualStyleBackColor = true;
            editProductButton.Click += editProductButton_Click;
            // 
            // deleteProductButton
            // 
            deleteProductButton.Location = new Point(260, 15);
            deleteProductButton.Name = "deleteProductButton";
            deleteProductButton.Size = new Size(110, 30);
            deleteProductButton.TabIndex = 2;
            deleteProductButton.Text = "Delete";
            deleteProductButton.UseVisualStyleBackColor = true;
            deleteProductButton.Click += deleteProductButton_Click;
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
            searchTextBox.PlaceholderText = "Name or type";
            searchTextBox.Size = new Size(150, 27);
            searchTextBox.TabIndex = 4;
            // 
            // typeFilterLabel
            // 
            typeFilterLabel.AutoSize = true;
            typeFilterLabel.Location = new Point(610, 20);
            typeFilterLabel.Name = "typeFilterLabel";
            typeFilterLabel.Size = new Size(40, 20);
            typeFilterLabel.TabIndex = 5;
            typeFilterLabel.Text = "Type";
            // 
            // typeFilterComboBox
            // 
            typeFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeFilterComboBox.FormattingEnabled = true;
            typeFilterComboBox.Location = new Point(660, 16);
            typeFilterComboBox.Name = "typeFilterComboBox";
            typeFilterComboBox.Size = new Size(120, 28);
            typeFilterComboBox.TabIndex = 6;
            // 
            // sortLabel
            // 
            sortLabel.AutoSize = true;
            sortLabel.Location = new Point(20, 55);
            sortLabel.Name = "sortLabel";
            sortLabel.Size = new Size(36, 20);
            sortLabel.TabIndex = 7;
            sortLabel.Text = "Sort";
            // 
            // sortComboBox
            // 
            sortComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            sortComboBox.FormattingEnabled = true;
            sortComboBox.Items.AddRange(new object[] { "Name (A-Z)", "Name (Z-A)", "Quantity (Low-High)", "Quantity (High-Low)" });
            sortComboBox.Location = new Point(60, 51);
            sortComboBox.Name = "sortComboBox";
            sortComboBox.Size = new Size(200, 28);
            sortComboBox.TabIndex = 8;
            // 
            // productTable
            // 
            productTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productTable.Columns.AddRange(new DataGridViewColumn[] { productName, productType, productQuantity });
            productTable.Location = new Point(20, 89);
            productTable.Name = "productTable";
            productTable.RowHeadersWidth = 51;
            productTable.Size = new Size(760, 320);
            productTable.TabIndex = 9;
            // 
            // prevPageButton
            // 
            prevPageButton.Location = new Point(20, 415);
            prevPageButton.Name = "prevPageButton";
            prevPageButton.Size = new Size(80, 28);
            prevPageButton.TabIndex = 10;
            prevPageButton.Text = "Prev";
            prevPageButton.UseVisualStyleBackColor = true;
            // 
            // nextPageButton
            // 
            nextPageButton.Location = new Point(110, 415);
            nextPageButton.Name = "nextPageButton";
            nextPageButton.Size = new Size(80, 28);
            nextPageButton.TabIndex = 11;
            nextPageButton.Text = "Next";
            nextPageButton.UseVisualStyleBackColor = true;
            // 
            // pageLabel
            // 
            pageLabel.AutoSize = true;
            pageLabel.Location = new Point(210, 420);
            pageLabel.Name = "pageLabel";
            pageLabel.Size = new Size(83, 20);
            pageLabel.TabIndex = 12;
            pageLabel.Text = "Page 1 of 1";
            // 
            // productName
            // 
            productName.DataPropertyName = "Name";
            productName.HeaderText = "Name";
            productName.MinimumWidth = 6;
            productName.Name = "productName";
            productName.Width = 200;
            // 
            // productType
            // 
            productType.DataPropertyName = "Type";
            productType.HeaderText = "Type";
            productType.MinimumWidth = 6;
            productType.Name = "productType";
            productType.Width = 200;
            // 
            // productQuantity
            // 
            productQuantity.DataPropertyName = "Quantity";
            productQuantity.HeaderText = "Quantity";
            productQuantity.MinimumWidth = 6;
            productQuantity.Name = "productQuantity";
            productQuantity.Width = 120;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 470);
            Controls.Add(pageLabel);
            Controls.Add(nextPageButton);
            Controls.Add(prevPageButton);
            Controls.Add(productTable);
            Controls.Add(sortComboBox);
            Controls.Add(sortLabel);
            Controls.Add(typeFilterComboBox);
            Controls.Add(typeFilterLabel);
            Controls.Add(searchTextBox);
            Controls.Add(searchLabel);
            Controls.Add(deleteProductButton);
            Controls.Add(editProductButton);
            Controls.Add(addProductButton);
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Products";
            ((System.ComponentModel.ISupportInitialize)BindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)productTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button addProductButton;
        private Button editProductButton;
        private Button deleteProductButton;
        private Label searchLabel;
        private TextBox searchTextBox;
        private Label typeFilterLabel;
        private ComboBox typeFilterComboBox;
        private Label sortLabel;
        private ComboBox sortComboBox;
        private DataGridView productTable;
        private Button prevPageButton;
        private Button nextPageButton;
        private Label pageLabel;
        private DataGridViewTextBoxColumn productName;
        private DataGridViewTextBoxColumn productType;
        private DataGridViewTextBoxColumn productQuantity;
    }
}
