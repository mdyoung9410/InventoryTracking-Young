namespace InventoryTracking
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabProducts;
        private System.Windows.Forms.TabPage tabLocations;
        private System.Windows.Forms.TabPage tabStock;
        private System.Windows.Forms.TextBox txtSKU, txtProductName, txtDescription, txtCategory, txtPrice;
        private System.Windows.Forms.TextBox txtLocationName, txtAddress, txtLocationType, txtQuantity;
        private System.Windows.Forms.Button btnSaveProduct, btnDeleteProduct, btnClearProduct, btnAddLocation;
        private System.Windows.Forms.Button btnSaveStock, btnAddStock, btnSubtractStock, btnRefresh, btnLogout;
        private System.Windows.Forms.DataGridView gridProducts, gridLocations, gridStock;
        private System.Windows.Forms.ComboBox cboProducts, cboLocations;
        private System.Windows.Forms.Label lblStockStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label AddLabel(System.Windows.Forms.Control parent, string caption, int x, int y)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            label.Text = caption; label.Location = new System.Drawing.Point(x, y);
            label.AutoSize = true; parent.Controls.Add(label);
            return label;
        }

        private System.Windows.Forms.TextBox AddTextBox(System.Windows.Forms.Control parent, int x, int y, int width)
        {
            System.Windows.Forms.TextBox box = new System.Windows.Forms.TextBox();
            box.Location = new System.Drawing.Point(x, y);
            box.Width = width; parent.Controls.Add(box); return box;
        }

        private System.Windows.Forms.Button AddButton(System.Windows.Forms.Control parent, string title, int x, int y, int width)
        {
            System.Windows.Forms.Button button = new System.Windows.Forms.Button();
            button.Text = title; button.Location = new System.Drawing.Point(x, y);
            button.Size = new System.Drawing.Size(width, 28);
            parent.Controls.Add(button); return button;
        }

        private System.Windows.Forms.DataGridView AddGrid(System.Windows.Forms.Control parent, int x, int y, int w, int h)
        {
            System.Windows.Forms.DataGridView grid = new System.Windows.Forms.DataGridView();
            grid.Location = new System.Drawing.Point(x, y);
            grid.Size = new System.Drawing.Size(w, h);
            grid.ReadOnly = true; grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            parent.Controls.Add(grid); return grid;
        }

        private void InitializeComponent()
        {
            this.lblEmployee = new System.Windows.Forms.Label();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabProducts = new System.Windows.Forms.TabPage();
            this.tabLocations = new System.Windows.Forms.TabPage();
            this.tabStock = new System.Windows.Forms.TabPage();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblEmployee.Location = new System.Drawing.Point(25, 15);
            this.lblEmployee.Size = new System.Drawing.Size(450, 24);
            this.tabs.Location = new System.Drawing.Point(18, 50);
            this.tabs.Size = new System.Drawing.Size(950, 560);
            this.tabs.Controls.Add(this.tabProducts);
            this.tabs.Controls.Add(this.tabLocations);
            this.tabs.Controls.Add(this.tabStock);
            this.tabProducts.Text = "Products";
            this.tabLocations.Text = "Locations";
            this.tabStock.Text = "Stock";
            this.tabProducts.UseVisualStyleBackColor = true;
            this.tabLocations.UseVisualStyleBackColor = true;
            this.tabStock.UseVisualStyleBackColor = true;

            AddLabel(this.tabProducts, "SKU:", 20, 25);
            this.txtSKU = AddTextBox(this.tabProducts, 140, 22, 205);
            AddLabel(this.tabProducts, "Product name:", 20, 60);
            this.txtProductName = AddTextBox(this.tabProducts, 140, 57, 205);
            AddLabel(this.tabProducts, "Description:", 20, 95);
            this.txtDescription = AddTextBox(this.tabProducts, 140, 92, 205);
            AddLabel(this.tabProducts, "Category:", 20, 130);
            this.txtCategory = AddTextBox(this.tabProducts, 140, 127, 205);
            AddLabel(this.tabProducts, "Unit price:", 20, 165);
            this.txtPrice = AddTextBox(this.tabProducts, 140, 162, 205);
            this.btnSaveProduct = AddButton(this.tabProducts, "Add / Update Product", 365, 20, 170);
            this.btnSaveProduct.Click += new System.EventHandler(this.btnSaveProduct_Click);
            this.btnDeleteProduct = AddButton(this.tabProducts, "Delete Product", 365, 60, 170);
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click);
            this.btnClearProduct = AddButton(this.tabProducts, "Clear Fields", 365, 100, 170);
            this.btnClearProduct.Click += new System.EventHandler(this.btnClearProduct_Click);
            AddLabel(this.tabProducts, "Click a product row to edit it. Enter the same SKU to update.", 20, 216);
            this.gridProducts = AddGrid(this.tabProducts, 20, 250, 895, 250);
            this.gridProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridProducts_CellClick);

            AddLabel(this.tabLocations, "Location name:", 20, 25);
            this.txtLocationName = AddTextBox(this.tabLocations, 155, 22, 270);
            AddLabel(this.tabLocations, "Address:", 20, 60);
            this.txtAddress = AddTextBox(this.tabLocations, 155, 57, 270);
            AddLabel(this.tabLocations, "Type:", 20, 95);
            this.txtLocationType = AddTextBox(this.tabLocations, 155, 92, 270);
            this.btnAddLocation = AddButton(this.tabLocations, "Add Location", 455, 22, 160);
            this.btnAddLocation.Click += new System.EventHandler(this.btnAddLocation_Click);
            AddLabel(this.tabLocations, "Example types: Storefront, Warehouse", 20, 155);
            this.gridLocations = AddGrid(this.tabLocations, 20, 195, 895, 305);

            AddLabel(this.tabStock, "Product:", 20, 28);
            this.cboProducts = new System.Windows.Forms.ComboBox();
            this.cboProducts.Location = new System.Drawing.Point(125, 25);
            this.cboProducts.Width = 270;
            this.cboProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tabStock.Controls.Add(this.cboProducts);
            AddLabel(this.tabStock, "Location:", 20, 68);
            this.cboLocations = new System.Windows.Forms.ComboBox();
            this.cboLocations.Location = new System.Drawing.Point(125, 65);
            this.cboLocations.Width = 270;
            this.cboLocations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tabStock.Controls.Add(this.cboLocations);
            AddLabel(this.tabStock, "Quantity:", 20, 108);
            this.txtQuantity = AddTextBox(this.tabStock, 125, 105, 100);
            this.btnSaveStock = AddButton(this.tabStock, "Set Quantity", 420, 25, 160);
            this.btnSaveStock.Click += new System.EventHandler(this.btnSaveStock_Click);
            this.btnAddStock = AddButton(this.tabStock, "+1 Stock", 420, 65, 75);
            this.btnAddStock.Click += new System.EventHandler(this.btnAddStock_Click);
            this.btnSubtractStock = AddButton(this.tabStock, "-1 Stock", 505, 65, 75);
            this.btnSubtractStock.Click += new System.EventHandler(this.btnSubtractStock_Click);
            this.lblStockStatus = AddLabel(this.tabStock, "Choose a product and a location to set or adjust stock.", 20, 155);
            AddLabel(this.tabStock, "Stock by product and location (click a row to select it):", 20, 195);
            this.gridStock = AddGrid(this.tabStock, 20, 225, 895, 275);
            this.gridStock.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridStock_CellClick);

            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Location = new System.Drawing.Point(730, 12);
            this.btnRefresh.Size = new System.Drawing.Size(100, 28);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnLogout.Text = "Logout";
            this.btnLogout.Location = new System.Drawing.Point(840, 12);
            this.btnLogout.Size = new System.Drawing.Size(100, 28);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.ClientSize = new System.Drawing.Size(987, 630);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnLogout);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory Tracking System - Young";
            this.ResumeLayout(false);
        }
    }
}
