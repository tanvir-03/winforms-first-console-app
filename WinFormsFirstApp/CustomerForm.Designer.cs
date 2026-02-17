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
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            prevPageButton = new Button();
            nextPageButton = new Button();
            pageLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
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
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dataGridView1.Location = new Point(20, 60);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(760, 340);
            dataGridView1.TabIndex = 7;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "Name";
            Column1.HeaderText = "Name";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "Email";
            Column2.HeaderText = "Email";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 200;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "Address";
            Column3.HeaderText = "Address";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 200;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "FullPhone";
            Column4.HeaderText = "Phone";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 150;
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
            Controls.Add(dataGridView1);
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
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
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
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column2;
        private Button prevPageButton;
        private Button nextPageButton;
        private Label pageLabel;
    }
}
