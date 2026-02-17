namespace WinFormsFirstApp
{
    partial class ProductDetailForm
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
            components = new System.ComponentModel.Container();
            nameLabel = new Label();
            nameTextBox = new TextBox();
            typeLabel = new Label();
            typeComboBox = new ComboBox();
            quantityLabel = new Label();
            quantityTextBox = new TextBox();
            saveButton = new Button();
            cancelButton = new Button();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(20, 18);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(49, 20);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Name";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(140, 15);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(300, 27);
            nameTextBox.TabIndex = 1;
            // 
            // typeLabel
            // 
            typeLabel.AutoSize = true;
            typeLabel.Location = new Point(20, 58);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new Size(40, 20);
            typeLabel.TabIndex = 2;
            typeLabel.Text = "Type";
            // 
            // typeComboBox
            // 
            typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Items.AddRange(new object[] { "Grocery", "Fish-and-Meat", "Beverage", "Household" });
            typeComboBox.Location = new Point(140, 55);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(300, 28);
            typeComboBox.TabIndex = 3;
            // 
            // quantityLabel
            // 
            quantityLabel.AutoSize = true;
            quantityLabel.Location = new Point(20, 98);
            quantityLabel.Name = "quantityLabel";
            quantityLabel.Size = new Size(65, 20);
            quantityLabel.TabIndex = 4;
            quantityLabel.Text = "Quantity";
            // 
            // quantityTextBox
            // 
            quantityTextBox.Location = new Point(140, 95);
            quantityTextBox.Name = "quantityTextBox";
            quantityTextBox.Size = new Size(300, 27);
            quantityTextBox.TabIndex = 5;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(140, 145);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(120, 30);
            saveButton.TabIndex = 6;
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(320, 145);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(120, 30);
            cancelButton.TabIndex = 7;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // ProductDetailForm
            // 
            AcceptButton = saveButton;
            CancelButton = cancelButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(470, 210);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            Controls.Add(quantityTextBox);
            Controls.Add(quantityLabel);
            Controls.Add(typeComboBox);
            Controls.Add(typeLabel);
            Controls.Add(nameTextBox);
            Controls.Add(nameLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Product Details";
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        private TextBox nameTextBox;
        private Label typeLabel;
        private ComboBox typeComboBox;
        private Label quantityLabel;
        private TextBox quantityTextBox;
        private Button saveButton;
        private Button cancelButton;
        private ErrorProvider errorProvider;
    }
}

