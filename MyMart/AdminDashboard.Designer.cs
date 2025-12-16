namespace MyMart
{
    partial class AdminDashboard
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
            this.label1 = new System.Windows.Forms.Label();
            this.AddProductBtn = new System.Windows.Forms.Button();
            this.ProductsGridview = new System.Windows.Forms.DataGridView();
            this.ProductNameLbl = new System.Windows.Forms.Label();
            this.ProductNameTxt = new System.Windows.Forms.TextBox();
            this.ProductPriceTxt = new System.Windows.Forms.TextBox();
            this.ProductPriceLbl = new System.Windows.Forms.Label();
            this.StockTxt = new System.Windows.Forms.TextBox();
            this.StockLbl = new System.Windows.Forms.Label();
            this.SearchingTxt = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.ProductsGridview)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(194, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(399, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "ADMIN DASHBOARD";
            // 
            // AddProductBtn
            // 
            this.AddProductBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.AddProductBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddProductBtn.ForeColor = System.Drawing.Color.White;
            this.AddProductBtn.Location = new System.Drawing.Point(330, 204);
            this.AddProductBtn.Name = "AddProductBtn";
            this.AddProductBtn.Size = new System.Drawing.Size(129, 36);
            this.AddProductBtn.TabIndex = 1;
            this.AddProductBtn.Text = "Add Product";
            this.AddProductBtn.UseVisualStyleBackColor = false;
            this.AddProductBtn.Click += new System.EventHandler(this.AddProductBtn_Click);
            // 
            // ProductsGridview
            // 
            this.ProductsGridview.AllowUserToAddRows = false;
            this.ProductsGridview.AllowUserToDeleteRows = false;
            this.ProductsGridview.AllowUserToResizeRows = false;
            this.ProductsGridview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ProductsGridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ProductsGridview.Location = new System.Drawing.Point(12, 248);
            this.ProductsGridview.MultiSelect = false;
            this.ProductsGridview.Name = "ProductsGridview";
            this.ProductsGridview.ReadOnly = true;
            this.ProductsGridview.RowHeadersVisible = false;
            this.ProductsGridview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ProductsGridview.Size = new System.Drawing.Size(776, 190);
            this.ProductsGridview.TabIndex = 2;
            // 
            // ProductNameLbl
            // 
            this.ProductNameLbl.AutoSize = true;
            this.ProductNameLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductNameLbl.ForeColor = System.Drawing.Color.White;
            this.ProductNameLbl.Location = new System.Drawing.Point(239, 90);
            this.ProductNameLbl.Name = "ProductNameLbl";
            this.ProductNameLbl.Size = new System.Drawing.Size(122, 20);
            this.ProductNameLbl.TabIndex = 3;
            this.ProductNameLbl.Text = "Product Name";
            // 
            // ProductNameTxt
            // 
            this.ProductNameTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductNameTxt.Location = new System.Drawing.Point(384, 90);
            this.ProductNameTxt.Name = "ProductNameTxt";
            this.ProductNameTxt.Size = new System.Drawing.Size(141, 26);
            this.ProductNameTxt.TabIndex = 0;
            // 
            // ProductPriceTxt
            // 
            this.ProductPriceTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductPriceTxt.Location = new System.Drawing.Point(384, 165);
            this.ProductPriceTxt.Name = "ProductPriceTxt";
            this.ProductPriceTxt.Size = new System.Drawing.Size(141, 26);
            this.ProductPriceTxt.TabIndex = 2;
            // 
            // ProductPriceLbl
            // 
            this.ProductPriceLbl.AutoSize = true;
            this.ProductPriceLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductPriceLbl.ForeColor = System.Drawing.Color.White;
            this.ProductPriceLbl.Location = new System.Drawing.Point(239, 169);
            this.ProductPriceLbl.Name = "ProductPriceLbl";
            this.ProductPriceLbl.Size = new System.Drawing.Size(116, 20);
            this.ProductPriceLbl.TabIndex = 5;
            this.ProductPriceLbl.Text = "Product Price";
            // 
            // StockTxt
            // 
            this.StockTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StockTxt.Location = new System.Drawing.Point(384, 128);
            this.StockTxt.Name = "StockTxt";
            this.StockTxt.Size = new System.Drawing.Size(141, 26);
            this.StockTxt.TabIndex = 1;
            // 
            // StockLbl
            // 
            this.StockLbl.AutoSize = true;
            this.StockLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StockLbl.ForeColor = System.Drawing.Color.White;
            this.StockLbl.Location = new System.Drawing.Point(239, 128);
            this.StockLbl.Name = "StockLbl";
            this.StockLbl.Size = new System.Drawing.Size(55, 20);
            this.StockLbl.TabIndex = 7;
            this.StockLbl.Text = "Stock";
            // 
            // SearchingTxt
            // 
            this.SearchingTxt.Location = new System.Drawing.Point(589, 214);
            this.SearchingTxt.Name = "SearchingTxt";
            this.SearchingTxt.Size = new System.Drawing.Size(187, 20);
            this.SearchingTxt.TabIndex = 8;
            this.SearchingTxt.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.SearchingTxt);
            this.Controls.Add(this.StockTxt);
            this.Controls.Add(this.StockLbl);
            this.Controls.Add(this.ProductPriceTxt);
            this.Controls.Add(this.ProductPriceLbl);
            this.Controls.Add(this.ProductNameTxt);
            this.Controls.Add(this.ProductNameLbl);
            this.Controls.Add(this.ProductsGridview);
            this.Controls.Add(this.AddProductBtn);
            this.Controls.Add(this.label1);
            this.Name = "AdminDashboard";
            this.Text = "AdminDashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ProductsGridview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AddProductBtn;
        private System.Windows.Forms.DataGridView ProductsGridview;
        private System.Windows.Forms.Label ProductNameLbl;
        private System.Windows.Forms.TextBox ProductNameTxt;
        private System.Windows.Forms.TextBox ProductPriceTxt;
        private System.Windows.Forms.Label ProductPriceLbl;
        private System.Windows.Forms.TextBox StockTxt;
        private System.Windows.Forms.Label StockLbl;
        private System.Windows.Forms.TextBox SearchingTxt;
    }
}