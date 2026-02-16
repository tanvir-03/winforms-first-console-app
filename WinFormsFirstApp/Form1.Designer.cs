namespace WinFormsFirstApp
{
    partial class CustomerForm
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
            customerNameLabel = new Label();
            customerName = new TextBox();
            customerEmailLabel = new Label();
            customerEmail = new TextBox();
            customerAddressLabel = new Label();
            customerAddress = new TextBox();
            customerPhoneNumberLabel = new Label();
            dialCodeList = new ComboBox();
            phoneNumber = new TextBox();
            addCustomerButton = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // customerNameLabel
            // 
            customerNameLabel.AutoSize = true;
            customerNameLabel.Location = new Point(33, 15);
            customerNameLabel.Name = "customerNameLabel";
            customerNameLabel.Size = new Size(49, 20);
            customerNameLabel.TabIndex = 1;
            customerNameLabel.Text = "Name";
            customerNameLabel.Click += label1_Click;
            // 
            // customerName
            // 
            customerName.Location = new Point(155, 12);
            customerName.Name = "customerName";
            customerName.PlaceholderText = "Customer Name";
            customerName.Size = new Size(634, 27);
            customerName.TabIndex = 0;
            // 
            // customerEmailLabel
            // 
            customerEmailLabel.AutoSize = true;
            customerEmailLabel.Location = new Point(33, 52);
            customerEmailLabel.Name = "customerEmailLabel";
            customerEmailLabel.Size = new Size(46, 20);
            customerEmailLabel.TabIndex = 3;
            customerEmailLabel.Text = "Email";
            customerEmailLabel.Click += label2_Click;
            // 
            // customerEmail
            // 
            customerEmail.Location = new Point(155, 49);
            customerEmail.Name = "customerEmail";
            customerEmail.PlaceholderText = "Customer Email";
            customerEmail.Size = new Size(634, 27);
            customerEmail.TabIndex = 2;
            // 
            // customerAddressLabel
            // 
            customerAddressLabel.AutoSize = true;
            customerAddressLabel.Location = new Point(33, 91);
            customerAddressLabel.Name = "customerAddressLabel";
            customerAddressLabel.Size = new Size(62, 20);
            customerAddressLabel.TabIndex = 6;
            customerAddressLabel.Text = "Address";
            // 
            // customerAddress
            // 
            customerAddress.Location = new Point(155, 88);
            customerAddress.Name = "customerAddress";
            customerAddress.PlaceholderText = "Customer Address";
            customerAddress.Size = new Size(634, 27);
            customerAddress.TabIndex = 5;
            // 
            // customerPhoneNumberLabel
            // 
            customerPhoneNumberLabel.AutoSize = true;
            customerPhoneNumberLabel.Location = new Point(33, 134);
            customerPhoneNumberLabel.Name = "customerPhoneNumberLabel";
            customerPhoneNumberLabel.Size = new Size(108, 20);
            customerPhoneNumberLabel.TabIndex = 8;
            customerPhoneNumberLabel.Text = "Phone Number";
            // 
            // dialCodeList
            // 
            dialCodeList.FormattingEnabled = true;
            dialCodeList.Items.AddRange(new object[] { "+93", "+880", "+1" });
            dialCodeList.Location = new Point(155, 131);
            dialCodeList.Name = "dialCodeList";
            dialCodeList.Size = new Size(125, 28);
            dialCodeList.TabIndex = 11;
            dialCodeList.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // phoneNumber
            // 
            phoneNumber.Location = new Point(301, 131);
            phoneNumber.Name = "phoneNumber";
            phoneNumber.PlaceholderText = "Customer Phone Number";
            phoneNumber.Size = new Size(488, 27);
            phoneNumber.TabIndex = 7;
            phoneNumber.TextChanged += textBox4_TextChanged;
            // 
            // addCustomerButton
            // 
            addCustomerButton.Location = new Point(33, 178);
            addCustomerButton.Name = "addCustomerButton";
            addCustomerButton.Size = new Size(118, 29);
            addCustomerButton.TabIndex = 10;
            addCustomerButton.Text = "Add Customer";
            addCustomerButton.UseVisualStyleBackColor = true;
            addCustomerButton.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column3, Column4, Column2 });
            dataGridView1.Location = new Point(33, 224);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(756, 176);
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
            Column3.HeaderText = "Address";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Phone Number";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Email";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 450);
            Controls.Add(dataGridView1);
            Controls.Add(dialCodeList);
            Controls.Add(addCustomerButton);
            Controls.Add(customerPhoneNumberLabel);
            Controls.Add(phoneNumber);
            Controls.Add(customerAddressLabel);
            Controls.Add(customerAddress);
            Controls.Add(customerEmailLabel);
            Controls.Add(customerEmail);
            Controls.Add(customerNameLabel);
            Controls.Add(customerName);
            Name = "CustomerForm";
            Text = "Customer Form";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox customerName;
        private Label customerNameLabel;
        private Label customerEmailLabel;
        private TextBox customerEmail;
        private Label customerAddressLabel;
        private TextBox customerAddress;
        private Label customerPhoneNumberLabel;
        private TextBox phoneNumber;
        private Button addCustomerButton;
        private ComboBox dialCodeList;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column2;
    }
}
