namespace InventoryManagementWinFormsApp
{
    partial class HomeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.HomeFormCloseButton = new System.Windows.Forms.Label();
            this.UsersButton = new InventoryManagementWinFormsApp.CustomerButton();
            this.OrdersButton = new InventoryManagementWinFormsApp.CustomerButton();
            this.CategoriesButton = new InventoryManagementWinFormsApp.CustomerButton();
            this.CustomerButton = new InventoryManagementWinFormsApp.CustomerButton();
            this.ProductsButton = new InventoryManagementWinFormsApp.CustomerButton();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsersButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OrdersButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoriesButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CustomerButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductsButton)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkViolet;
            this.panel1.Controls.Add(this.HomeFormCloseButton);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.UsersButton);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.OrdersButton);
            this.panel1.Controls.Add(this.CategoriesButton);
            this.panel1.Controls.Add(this.CustomerButton);
            this.panel1.Controls.Add(this.ProductsButton);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1276, 151);
            this.panel1.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.Control;
            this.label6.Location = new System.Drawing.Point(1033, 108);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 19);
            this.label6.TabIndex = 19;
            this.label6.Text = "Users";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.Control;
            this.label5.Location = new System.Drawing.Point(1163, 108);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 19);
            this.label5.TabIndex = 17;
            this.label5.Text = "Orders";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(869, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 19);
            this.label4.TabIndex = 16;
            this.label4.Text = "Categories";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(736, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 19);
            this.label2.TabIndex = 15;
            this.label2.Text = "Customer";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(590, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 19);
            this.label1.TabIndex = 14;
            this.label1.Text = "Products";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::InventoryManagementWinFormsApp.Properties.Resources.Warehouse;
            this.pictureBox1.Location = new System.Drawing.Point(24, 45);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(70, 60);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Black", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(100, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(577, 38);
            this.label3.TabIndex = 8;
            this.label3.Text = "NPWH Inventory Management System";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkViolet;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 682);
            this.panel2.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1276, 50);
            this.panel2.TabIndex = 1;
            // 
            // MainPanel
            // 
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(0, 151);
            this.MainPanel.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(1276, 531);
            this.MainPanel.TabIndex = 2;
            this.MainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // HomeFormCloseButton
            // 
            this.HomeFormCloseButton.AutoSize = true;
            this.HomeFormCloseButton.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HomeFormCloseButton.ForeColor = System.Drawing.Color.Red;
            this.HomeFormCloseButton.Location = new System.Drawing.Point(1247, 0);
            this.HomeFormCloseButton.Name = "HomeFormCloseButton";
            this.HomeFormCloseButton.Size = new System.Drawing.Size(29, 32);
            this.HomeFormCloseButton.TabIndex = 20;
            this.HomeFormCloseButton.Text = "x";
            this.HomeFormCloseButton.Click += new System.EventHandler(this.HomeFormCloseButton_Click);
            // 
            // UsersButton
            // 
            this.UsersButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.UsersButton.ImageHover = global::InventoryManagementWinFormsApp.Properties.Resources.openBox;
            this.UsersButton.ImageNormal = null;
            this.UsersButton.Location = new System.Drawing.Point(1000, 31);
            this.UsersButton.Name = "UsersButton";
            this.UsersButton.Size = new System.Drawing.Size(100, 74);
            this.UsersButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.UsersButton.TabIndex = 18;
            this.UsersButton.TabStop = false;
            this.UsersButton.Click += new System.EventHandler(this.UsersButton_Click);
            // 
            // OrdersButton
            // 
            this.OrdersButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.OrdersButton.ImageHover = global::InventoryManagementWinFormsApp.Properties.Resources.openBox;
            this.OrdersButton.ImageNormal = null;
            this.OrdersButton.Location = new System.Drawing.Point(1135, 31);
            this.OrdersButton.Name = "OrdersButton";
            this.OrdersButton.Size = new System.Drawing.Size(100, 74);
            this.OrdersButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.OrdersButton.TabIndex = 13;
            this.OrdersButton.TabStop = false;
            // 
            // CategoriesButton
            // 
            this.CategoriesButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CategoriesButton.ImageHover = global::InventoryManagementWinFormsApp.Properties.Resources.openBox;
            this.CategoriesButton.ImageNormal = null;
            this.CategoriesButton.Location = new System.Drawing.Point(859, 31);
            this.CategoriesButton.Name = "CategoriesButton";
            this.CategoriesButton.Size = new System.Drawing.Size(100, 74);
            this.CategoriesButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.CategoriesButton.TabIndex = 12;
            this.CategoriesButton.TabStop = false;
            // 
            // CustomerButton
            // 
            this.CustomerButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CustomerButton.ImageHover = global::InventoryManagementWinFormsApp.Properties.Resources.openBox;
            this.CustomerButton.ImageNormal = null;
            this.CustomerButton.Location = new System.Drawing.Point(717, 31);
            this.CustomerButton.Name = "CustomerButton";
            this.CustomerButton.Size = new System.Drawing.Size(100, 74);
            this.CustomerButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.CustomerButton.TabIndex = 11;
            this.CustomerButton.TabStop = false;
            // 
            // ProductsButton
            // 
            this.ProductsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ProductsButton.ImageHover = global::InventoryManagementWinFormsApp.Properties.Resources.openBox;
            this.ProductsButton.ImageNormal = null;
            this.ProductsButton.Location = new System.Drawing.Point(573, 31);
            this.ProductsButton.Name = "ProductsButton";
            this.ProductsButton.Size = new System.Drawing.Size(100, 74);
            this.ProductsButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.ProductsButton.TabIndex = 10;
            this.ProductsButton.TabStop = false;
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1276, 732);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HomeForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsersButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OrdersButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoriesButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CustomerButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductsButton)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Label label3;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private CustomerButton ProductsButton;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private CustomerButton OrdersButton;
        private CustomerButton CategoriesButton;
        private CustomerButton CustomerButton;
        private System.Windows.Forms.Label label6;
        private CustomerButton UsersButton;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label HomeFormCloseButton;
    }
}