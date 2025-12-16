namespace MyMart
{
    partial class UserDashboard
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
            this.dashboardlbl = new System.Windows.Forms.Label();
            this.ProductsComboBox = new System.Windows.Forms.ComboBox();
            this.productslbl = new System.Windows.Forms.Label();
            this.ProductPriceTxt = new System.Windows.Forms.TextBox();
            this.ProductPriceLbl = new System.Windows.Forms.Label();
            this.StockTxt = new System.Windows.Forms.TextBox();
            this.QuantityTxt = new System.Windows.Forms.TextBox();
            this.StockLbl = new System.Windows.Forms.Label();
            this.QuantityLbl = new System.Windows.Forms.Label();
            this.SellItemBtn = new System.Windows.Forms.Button();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.TotalPriceLbl = new System.Windows.Forms.Label();
            this.TotalPriceTxt = new System.Windows.Forms.TextBox();
            this.AdminDashboardBtn = new System.Windows.Forms.Button();
            this.ProductDetailTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // dashboardlbl
            // 
            this.dashboardlbl.AutoSize = true;
            this.dashboardlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboardlbl.ForeColor = System.Drawing.Color.White;
            this.dashboardlbl.Location = new System.Drawing.Point(351, 22);
            this.dashboardlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.dashboardlbl.Name = "dashboardlbl";
            this.dashboardlbl.Size = new System.Drawing.Size(329, 37);
            this.dashboardlbl.TabIndex = 0;
            this.dashboardlbl.Text = "USER DASHBOARD";
            // 
            // ProductsComboBox
            // 
            this.ProductsComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductsComboBox.FormattingEnabled = true;
            this.ProductsComboBox.Location = new System.Drawing.Point(241, 85);
            this.ProductsComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.ProductsComboBox.Name = "ProductsComboBox";
            this.ProductsComboBox.Size = new System.Drawing.Size(180, 28);
            this.ProductsComboBox.TabIndex = 1;
            this.ProductsComboBox.SelectionChangeCommitted += new System.EventHandler(this.ProductsComboBox_SelectionChangeCommitted_1);
            // 
            // productslbl
            // 
            this.productslbl.AutoSize = true;
            this.productslbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productslbl.ForeColor = System.Drawing.Color.White;
            this.productslbl.Location = new System.Drawing.Point(38, 89);
            this.productslbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.productslbl.Name = "productslbl";
            this.productslbl.Size = new System.Drawing.Size(80, 20);
            this.productslbl.TabIndex = 2;
            this.productslbl.Text = "Products";
            // 
            // ProductPriceTxt
            // 
            this.ProductPriceTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductPriceTxt.Location = new System.Drawing.Point(241, 130);
            this.ProductPriceTxt.Margin = new System.Windows.Forms.Padding(4);
            this.ProductPriceTxt.Name = "ProductPriceTxt";
            this.ProductPriceTxt.Size = new System.Drawing.Size(180, 26);
            this.ProductPriceTxt.TabIndex = 3;
            // 
            // ProductPriceLbl
            // 
            this.ProductPriceLbl.AutoSize = true;
            this.ProductPriceLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductPriceLbl.ForeColor = System.Drawing.Color.White;
            this.ProductPriceLbl.Location = new System.Drawing.Point(38, 138);
            this.ProductPriceLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ProductPriceLbl.Name = "ProductPriceLbl";
            this.ProductPriceLbl.Size = new System.Drawing.Size(116, 20);
            this.ProductPriceLbl.TabIndex = 4;
            this.ProductPriceLbl.Text = "Product Price";
            // 
            // StockTxt
            // 
            this.StockTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StockTxt.Location = new System.Drawing.Point(241, 175);
            this.StockTxt.Margin = new System.Windows.Forms.Padding(4);
            this.StockTxt.Name = "StockTxt";
            this.StockTxt.Size = new System.Drawing.Size(180, 26);
            this.StockTxt.TabIndex = 5;
            // 
            // QuantityTxt
            // 
            this.QuantityTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuantityTxt.Location = new System.Drawing.Point(241, 220);
            this.QuantityTxt.Margin = new System.Windows.Forms.Padding(4);
            this.QuantityTxt.Name = "QuantityTxt";
            this.QuantityTxt.Size = new System.Drawing.Size(180, 26);
            this.QuantityTxt.TabIndex = 6;
            this.QuantityTxt.TextChanged += new System.EventHandler(this.QuantityTxt_TextChanged);
            // 
            // StockLbl
            // 
            this.StockLbl.AutoSize = true;
            this.StockLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StockLbl.ForeColor = System.Drawing.Color.White;
            this.StockLbl.Location = new System.Drawing.Point(38, 184);
            this.StockLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.StockLbl.Name = "StockLbl";
            this.StockLbl.Size = new System.Drawing.Size(55, 20);
            this.StockLbl.TabIndex = 7;
            this.StockLbl.Text = "Stock";
            // 
            // QuantityLbl
            // 
            this.QuantityLbl.AutoSize = true;
            this.QuantityLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuantityLbl.ForeColor = System.Drawing.Color.White;
            this.QuantityLbl.Location = new System.Drawing.Point(38, 228);
            this.QuantityLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.QuantityLbl.Name = "QuantityLbl";
            this.QuantityLbl.Size = new System.Drawing.Size(76, 20);
            this.QuantityLbl.TabIndex = 8;
            this.QuantityLbl.Text = "Quantity";
            // 
            // SellItemBtn
            // 
            this.SellItemBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.SellItemBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SellItemBtn.ForeColor = System.Drawing.Color.White;
            this.SellItemBtn.Location = new System.Drawing.Point(474, 150);
            this.SellItemBtn.Name = "SellItemBtn";
            this.SellItemBtn.Size = new System.Drawing.Size(104, 73);
            this.SellItemBtn.TabIndex = 9;
            this.SellItemBtn.Text = "Sell Item";
            this.SellItemBtn.UseVisualStyleBackColor = false;
            this.SellItemBtn.Click += new System.EventHandler(this.SellItemBtn_Click);
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Location = new System.Drawing.Point(12, 298);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(989, 177);
            this.dataGridView.TabIndex = 10;
            // 
            // TotalPriceLbl
            // 
            this.TotalPriceLbl.AutoSize = true;
            this.TotalPriceLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalPriceLbl.ForeColor = System.Drawing.Color.White;
            this.TotalPriceLbl.Location = new System.Drawing.Point(38, 271);
            this.TotalPriceLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.TotalPriceLbl.Name = "TotalPriceLbl";
            this.TotalPriceLbl.Size = new System.Drawing.Size(89, 20);
            this.TotalPriceLbl.TabIndex = 12;
            this.TotalPriceLbl.Text = "TotalPrice";
            // 
            // TotalPriceTxt
            // 
            this.TotalPriceTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalPriceTxt.Location = new System.Drawing.Point(241, 263);
            this.TotalPriceTxt.Margin = new System.Windows.Forms.Padding(4);
            this.TotalPriceTxt.Name = "TotalPriceTxt";
            this.TotalPriceTxt.Size = new System.Drawing.Size(180, 26);
            this.TotalPriceTxt.TabIndex = 11;
            // 
            // AdminDashboardBtn
            // 
            this.AdminDashboardBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.AdminDashboardBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminDashboardBtn.ForeColor = System.Drawing.Color.White;
            this.AdminDashboardBtn.Location = new System.Drawing.Point(754, 85);
            this.AdminDashboardBtn.Name = "AdminDashboardBtn";
            this.AdminDashboardBtn.Size = new System.Drawing.Size(144, 71);
            this.AdminDashboardBtn.TabIndex = 13;
            this.AdminDashboardBtn.Text = "Admin Dashboard";
            this.AdminDashboardBtn.UseVisualStyleBackColor = false;
            this.AdminDashboardBtn.Click += new System.EventHandler(this.AdminDashboardBtn_Click);
            // 
            // ProductDetailTxt
            // 
            this.ProductDetailTxt.Location = new System.Drawing.Point(819, 263);
            this.ProductDetailTxt.Name = "ProductDetailTxt";
            this.ProductDetailTxt.Size = new System.Drawing.Size(182, 22);
            this.ProductDetailTxt.TabIndex = 14;
            this.ProductDetailTxt.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(833, 242);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 18);
            this.label1.TabIndex = 15;
            this.label1.Text = "Search Product Deatil";
            // 
            // UserDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1017, 485);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ProductDetailTxt);
            this.Controls.Add(this.AdminDashboardBtn);
            this.Controls.Add(this.TotalPriceLbl);
            this.Controls.Add(this.TotalPriceTxt);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.SellItemBtn);
            this.Controls.Add(this.QuantityLbl);
            this.Controls.Add(this.StockLbl);
            this.Controls.Add(this.QuantityTxt);
            this.Controls.Add(this.StockTxt);
            this.Controls.Add(this.ProductPriceLbl);
            this.Controls.Add(this.ProductPriceTxt);
            this.Controls.Add(this.productslbl);
            this.Controls.Add(this.ProductsComboBox);
            this.Controls.Add(this.dashboardlbl);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UserDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserDashboard";
            this.Load += new System.EventHandler(this.UserDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label dashboardlbl;
        private System.Windows.Forms.ComboBox ProductsComboBox;
        private System.Windows.Forms.Label productslbl;
        private System.Windows.Forms.TextBox ProductPriceTxt;
        private System.Windows.Forms.Label ProductPriceLbl;
        private System.Windows.Forms.TextBox StockTxt;
        private System.Windows.Forms.TextBox QuantityTxt;
        private System.Windows.Forms.Label StockLbl;
        private System.Windows.Forms.Label QuantityLbl;
        private System.Windows.Forms.Button SellItemBtn;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Label TotalPriceLbl;
        private System.Windows.Forms.TextBox TotalPriceTxt;
        private System.Windows.Forms.Button AdminDashboardBtn;
        private System.Windows.Forms.TextBox ProductDetailTxt;
        private System.Windows.Forms.Label label1;
    }
}