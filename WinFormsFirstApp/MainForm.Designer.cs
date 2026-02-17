namespace WinFormsFirstApp
{
    partial class MainForm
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
            menuStrip = new MenuStrip();
            customersMenuItem = new ToolStripMenuItem();
            productsMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { customersMenuItem, productsMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(671, 28);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // customersMenuItem
            // 
            customersMenuItem.Name = "customersMenuItem";
            customersMenuItem.Size = new Size(92, 24);
            customersMenuItem.Text = "Customers";
            customersMenuItem.Click += customersMenuItem_Click;
            // 
            // productsMenuItem
            // 
            productsMenuItem.Name = "productsMenuItem";
            productsMenuItem.Size = new Size(80, 24);
            productsMenuItem.Text = "Products";
            productsMenuItem.Click += productsMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 400);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer & Product Management";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem customersMenuItem;
        private ToolStripMenuItem productsMenuItem;
    }
}

