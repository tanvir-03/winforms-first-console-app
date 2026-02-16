namespace WinFormsFirstApp
{
    partial class ProductForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            productNameLabel = new Label();
            productName = new TextBox();
            productTypeLabel = new Label();
            productQuantityLabel = new Label();
            productQuantity = new TextBox();
            productTypeList = new ComboBox();
            addProductButton = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // productNameLabel
            // 
            productNameLabel.AutoSize = true;
            productNameLabel.Location = new Point(33, 13);
            productNameLabel.Name = "productNameLabel";
            productNameLabel.Size = new Size(49, 20);
            productNameLabel.TabIndex = 1;
            productNameLabel.Text = "Name";
            productNameLabel.Click += label1_Click;
            // 
            // productName
            // 
            productName.Location = new Point(155, 10);
            productName.Name = "productName";
            productName.PlaceholderText = "Product Name";
            productName.Size = new Size(634, 27);
            productName.TabIndex = 0;
            // 
            // productTypeLabel
            // 
            productTypeLabel.AutoSize = true;
            productTypeLabel.Location = new Point(33, 50);
            productTypeLabel.Name = "productTypeLabel";
            productTypeLabel.Size = new Size(40, 20);
            productTypeLabel.TabIndex = 3;
            productTypeLabel.Text = "Type";
            productTypeLabel.Click += label2_Click;
            // 
            // productQuantityLabel
            // 
            productQuantityLabel.AutoSize = true;
            productQuantityLabel.Location = new Point(33, 89);
            productQuantityLabel.Name = "productQuantityLabel";
            productQuantityLabel.Size = new Size(65, 20);
            productQuantityLabel.TabIndex = 6;
            productQuantityLabel.Text = "Quantity";
            // 
            // productQuantity
            // 
            productQuantity.Location = new Point(155, 86);
            productQuantity.Name = "productQuantity";
            productQuantity.PlaceholderText = "Product Quantity";
            productQuantity.Size = new Size(634, 27);
            productQuantity.TabIndex = 5;
            // 
            // productTypeList
            // 
            productTypeList.FormattingEnabled = true;
            productTypeList.Items.AddRange(new object[] { "Grocery", "Fish-and-Meat", "Bevarage" });
            productTypeList.Location = new Point(155, 50);
            productTypeList.Name = "productTypeList";
            productTypeList.Size = new Size(634, 28);
            productTypeList.TabIndex = 11;
            productTypeList.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // addProductButton
            // 
            addProductButton.Location = new Point(33, 128);
            addProductButton.Name = "addProductButton";
            addProductButton.Size = new Size(118, 29);
            addProductButton.TabIndex = 10;
            addProductButton.Text = "Add Product";
            addProductButton.UseVisualStyleBackColor = true;
            addProductButton.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column3, Column4 });
            dataGridView1.Location = new Point(33, 172);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(756, 188);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Name";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Type";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Quantity";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 450);
            Controls.Add(dataGridView1);
            Controls.Add(productTypeList);
            Controls.Add(addProductButton);
            Controls.Add(productQuantityLabel);
            Controls.Add(productQuantity);
            Controls.Add(productTypeLabel);
            Controls.Add(productNameLabel);
            Controls.Add(productName);
            Name = "ProductForm";
            Text = "Product Form";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox productName;
        private Label productNameLabel;
        private Label productTypeLabel;
        private Label productQuantityLabel;
        private TextBox productQuantity;
        private Button addProductButton;
        private ComboBox productTypeList;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
    }
}
