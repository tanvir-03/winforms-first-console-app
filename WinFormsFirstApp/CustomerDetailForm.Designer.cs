namespace WinFormsFirstApp
{
    partial class CustomerDetailForm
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
            emailLabel = new Label();
            emailTextBox = new TextBox();
            addressLabel = new Label();
            addressTextBox = new TextBox();
            dialCodeLabel = new Label();
            dialCodeComboBox = new ComboBox();
            phoneLabel = new Label();
            phoneTextBox = new TextBox();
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
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(20, 58);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(46, 20);
            emailLabel.TabIndex = 2;
            emailLabel.Text = "Email";
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(140, 55);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(300, 27);
            emailTextBox.TabIndex = 3;
            // 
            // addressLabel
            // 
            addressLabel.AutoSize = true;
            addressLabel.Location = new Point(20, 98);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new Size(62, 20);
            addressLabel.TabIndex = 4;
            addressLabel.Text = "Address";
            // 
            // addressTextBox
            // 
            addressTextBox.Location = new Point(140, 95);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.Size = new Size(300, 27);
            addressTextBox.TabIndex = 5;
            // 
            // dialCodeLabel
            // 
            dialCodeLabel.AutoSize = true;
            dialCodeLabel.Location = new Point(20, 138);
            dialCodeLabel.Name = "dialCodeLabel";
            dialCodeLabel.Size = new Size(75, 20);
            dialCodeLabel.TabIndex = 6;
            dialCodeLabel.Text = "Dial Code";
            // 
            // dialCodeComboBox
            // 
            dialCodeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            dialCodeComboBox.FormattingEnabled = true;
            dialCodeComboBox.Items.AddRange(new object[] { "+93", "+880", "+1", "+44" });
            dialCodeComboBox.Location = new Point(140, 135);
            dialCodeComboBox.Name = "dialCodeComboBox";
            dialCodeComboBox.Size = new Size(120, 28);
            dialCodeComboBox.TabIndex = 7;
            // 
            // phoneLabel
            // 
            phoneLabel.AutoSize = true;
            phoneLabel.Location = new Point(20, 178);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new Size(108, 20);
            phoneLabel.TabIndex = 8;
            phoneLabel.Text = "Phone Number";
            // 
            // phoneTextBox
            // 
            phoneTextBox.Location = new Point(140, 175);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.Size = new Size(300, 27);
            phoneTextBox.TabIndex = 9;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(140, 225);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(120, 30);
            saveButton.TabIndex = 10;
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(320, 225);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(120, 30);
            cancelButton.TabIndex = 11;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // CustomerDetailForm
            // 
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelButton;
            ClientSize = new Size(470, 280);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            Controls.Add(phoneTextBox);
            Controls.Add(phoneLabel);
            Controls.Add(dialCodeComboBox);
            Controls.Add(dialCodeLabel);
            Controls.Add(addressTextBox);
            Controls.Add(addressLabel);
            Controls.Add(emailTextBox);
            Controls.Add(emailLabel);
            Controls.Add(nameTextBox);
            Controls.Add(nameLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CustomerDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Customer Details";
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        private TextBox nameTextBox;
        private Label emailLabel;
        private TextBox emailTextBox;
        private Label addressLabel;
        private TextBox addressTextBox;
        private Label dialCodeLabel;
        private ComboBox dialCodeComboBox;
        private Label phoneLabel;
        private TextBox phoneTextBox;
        private Button saveButton;
        private Button cancelButton;
        private ErrorProvider errorProvider;
    }
}

