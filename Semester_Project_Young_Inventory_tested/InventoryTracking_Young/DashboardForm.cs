using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryTracking
{
    public partial class DashboardForm : Form
    {
        private string employeeName;

        public DashboardForm(string username)
        {
            InitializeComponent();
            employeeName = username;
            lblEmployee.Text = "Employee: " + employeeName;
            RefreshAll();
        }

        private void ShowDatabaseError(SqlException ex)
        {
            MessageBox.Show("Database error: " + ex.Message);
        }

        private void ClearProductColors()
        {
            txtSKU.BackColor = Color.White;
            txtProductName.BackColor = Color.White;
            txtDescription.BackColor = Color.White;
            txtCategory.BackColor = Color.White;
            txtPrice.BackColor = Color.White;
        }

        private bool ReadProduct(out Product product)
        {
            product = null;
            ClearProductColors();
            bool valid = true;
            if (txtSKU.Text.Trim() == "") { txtSKU.BackColor = Color.MistyRose; valid = false; }
            if (txtProductName.Text.Trim() == "") { txtProductName.BackColor = Color.MistyRose; valid = false; }
            if (txtDescription.Text.Trim() == "") { txtDescription.BackColor = Color.MistyRose; valid = false; }
            if (txtCategory.Text.Trim() == "") { txtCategory.BackColor = Color.MistyRose; valid = false; }
            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0 || price > 99999999)
            {
                txtPrice.BackColor = Color.MistyRose;
                valid = false;
            }
            if (!valid)
            {
                MessageBox.Show("Enter all product fields and a price greater than zero. Check the pink boxes.");
                return false;
            }
            if (txtSKU.Text.Trim().Length > 30 || txtProductName.Text.Trim().Length > 100 ||
                txtDescription.Text.Trim().Length > 250 || txtCategory.Text.Trim().Length > 80)
            {
                MessageBox.Show("One of the product fields is too long.");
                return false;
            }
            product = new Product(txtSKU.Text.Trim(), txtProductName.Text.Trim(),
                txtDescription.Text.Trim(), txtCategory.Text.Trim(), price);
            return true;
        }

        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            Product product;
            if (!ReadProduct(out product)) return;
            try
            {
                using (SqlConnection connection = Database.OpenConnection())
                {
                    string sql = @"IF EXISTS (SELECT 1 FROM Products WHERE SKU = @SKU)
UPDATE Products SET Name=@Name, Description=@Description, Category=@Category, UnitPrice=@Price WHERE SKU=@SKU
ELSE
INSERT INTO Products(SKU, Name, Description, Category, UnitPrice)
VALUES(@SKU, @Name, @Description, @Category, @Price)";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@SKU", product.SKU);
                        command.Parameters.AddWithValue("@Name", product.Name);
                        command.Parameters.AddWithValue("@Description", product.Description);
                        command.Parameters.AddWithValue("@Category", product.Category);
                        command.Parameters.AddWithValue("@Price", product.UnitPrice);
                        command.ExecuteNonQuery();
                    }
                }
                IInventoryRecord item = product;
                MessageBox.Show("Product saved: " + item.GetDetails());
                RefreshAll();
            }
            catch (SqlException ex) { ShowDatabaseError(ex); }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            string sku = txtSKU.Text.Trim();
            if (sku == "") { txtSKU.BackColor = Color.MistyRose; MessageBox.Show("Select a product or enter its SKU."); return; }
            if (MessageBox.Show("Delete product " + sku + "?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection connection = Database.OpenConnection())
                {
                    using (SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM Orders WHERE ProductID = @SKU", connection))
                    {
                        check.Parameters.AddWithValue("@SKU", sku);
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Cannot delete this product because it is referenced in an order.");
                            return;
                        }
                    }
                    using (SqlCommand command = new SqlCommand("DELETE FROM Products WHERE SKU = @SKU", connection))
                    {
                        command.Parameters.AddWithValue("@SKU", sku);
                        if (command.ExecuteNonQuery() == 0) { MessageBox.Show("Product not found."); return; }
                    }
                }
                MessageBox.Show("Product deleted.");
                ClearProductFields();
                RefreshAll();
            }
            catch (SqlException ex) { ShowDatabaseError(ex); }
        }

        private void btnClearProduct_Click(object sender, EventArgs e)
        {
            ClearProductFields();
        }

        private void ClearProductFields()
        {
            txtSKU.Clear(); txtProductName.Clear(); txtDescription.Clear();
            txtCategory.Clear(); txtPrice.Clear(); ClearProductColors();
        }

        private void gridProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= gridProducts.Rows.Count) return;
            DataGridViewRow row = gridProducts.Rows[e.RowIndex];
            if (row.IsNewRow) return;
            txtSKU.Text = Convert.ToString(row.Cells["SKU"].Value);
            txtProductName.Text = Convert.ToString(row.Cells["Name"].Value);
            txtDescription.Text = Convert.ToString(row.Cells["Description"].Value);
            txtCategory.Text = Convert.ToString(row.Cells["Category"].Value);
            txtPrice.Text = Convert.ToString(row.Cells["UnitPrice"].Value);
            ClearProductColors();
        }

        private void btnAddLocation_Click(object sender, EventArgs e)
        {
            txtLocationName.BackColor = Color.White;
            txtAddress.BackColor = Color.White;
            txtLocationType.BackColor = Color.White;
            bool valid = true;
            if (txtLocationName.Text.Trim() == "") { txtLocationName.BackColor = Color.MistyRose; valid = false; }
            if (txtAddress.Text.Trim() == "") { txtAddress.BackColor = Color.MistyRose; valid = false; }
            if (txtLocationType.Text.Trim() == "") { txtLocationType.BackColor = Color.MistyRose; valid = false; }
            if (!valid) { MessageBox.Show("Enter all location fields. Check the pink boxes."); return; }
            if (txtLocationName.Text.Trim().Length > 100 || txtAddress.Text.Trim().Length > 200 ||
                txtLocationType.Text.Trim().Length > 50) { MessageBox.Show("Location field is too long."); return; }
            StoreLocation location = new StoreLocation(0, txtLocationName.Text.Trim(),
                txtAddress.Text.Trim(), txtLocationType.Text.Trim());
            try
            {
                using (SqlConnection connection = Database.OpenConnection())
                {
                    string sql = "INSERT INTO Locations(Name, Address, Type) VALUES (@Name, @Address, @Type)";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", location.Name);
                        command.Parameters.AddWithValue("@Address", location.Address);
                        command.Parameters.AddWithValue("@Type", location.Type);
                        command.ExecuteNonQuery();
                    }
                }
                IInventoryRecord item = location;
                MessageBox.Show("Location saved: " + item.GetDetails());
                txtLocationName.Clear(); txtAddress.Clear(); txtLocationType.Clear();
                RefreshAll();
            }
            catch (SqlException ex) { ShowDatabaseError(ex); }
        }

        private void btnSaveStock_Click(object sender, EventArgs e)
        {
            int quantity;
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
            {
                txtQuantity.BackColor = Color.MistyRose;
                MessageBox.Show("Enter a quantity of zero or more.");
                return;
            }
            txtQuantity.BackColor = Color.White;
            UpdateStock(quantity, false);
        }

        private void btnAddStock_Click(object sender, EventArgs e)
        {
            AdjustStock(1);
        }

        private void btnSubtractStock_Click(object sender, EventArgs e)
        {
            AdjustStock(-1);
        }

        private void AdjustStock(int difference)
        {
            if (cboProducts.SelectedValue == null || cboLocations.SelectedValue == null)
            {
                MessageBox.Show("Add a product and a location first.");
                return;
            }
            try
            {
                using (SqlConnection connection = Database.OpenConnection())
                {
                    string sql = "SELECT Quantity FROM StockOnHand WHERE ProductID=@SKU AND LocationID=@Location";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@SKU", Convert.ToString(cboProducts.SelectedValue));
                        command.Parameters.AddWithValue("@Location", Convert.ToInt32(cboLocations.SelectedValue));
                        object result = command.ExecuteScalar();
                        int oldQuantity = result == null ? 0 : Convert.ToInt32(result);
                        if (oldQuantity + difference < 0)
                        {
                            MessageBox.Show("Stock cannot go below zero.");
                            return;
                        }
                        UpdateStock(oldQuantity + difference, true);
                    }
                }
            }
            catch (SqlException ex) { ShowDatabaseError(ex); }
            catch (FormatException) { MessageBox.Show("Choose a valid product and location."); }
            catch (InvalidCastException) { MessageBox.Show("Choose a valid product and location."); }
        }

        private void UpdateStock(int quantity, bool fromAdjustment)
        {
            if (cboProducts.SelectedValue == null || cboLocations.SelectedValue == null)
            {
                MessageBox.Show("Select a product and location first.");
                return;
            }
            string sku;
            int locationId;
            try
            {
                sku = Convert.ToString(cboProducts.SelectedValue);
                locationId = Convert.ToInt32(cboLocations.SelectedValue);
            }
            catch (FormatException) { MessageBox.Show("Select a valid location."); return; }
            catch (InvalidCastException) { MessageBox.Show("Select a valid location."); return; }
            if (sku == "" || locationId <= 0) { MessageBox.Show("Select a product and location first."); return; }
            try
            {
                using (SqlConnection connection = Database.OpenConnection())
                {
                    string sql = @"IF EXISTS (SELECT 1 FROM StockOnHand WHERE ProductID=@SKU AND LocationID=@Location)
UPDATE StockOnHand SET Quantity=@Qty WHERE ProductID=@SKU AND LocationID=@Location
ELSE
INSERT INTO StockOnHand(ProductID, LocationID, Quantity) VALUES(@SKU, @Location, @Qty)";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@SKU", sku);
                        command.Parameters.AddWithValue("@Location", locationId);
                        command.Parameters.AddWithValue("@Qty", quantity);
                        command.ExecuteNonQuery();
                    }
                }
                txtQuantity.Text = quantity.ToString();
                lblStockStatus.Text = "Stock saved. Quantity: " + quantity;
                RefreshAll();
            }
            catch (SqlException ex) { ShowDatabaseError(ex); }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void RefreshAll()
        {
            try
            {
                string selectedSku = cboProducts.SelectedValue == null ? "" : Convert.ToString(cboProducts.SelectedValue);
                int selectedLocation = 0;
                if (cboLocations.SelectedValue != null)
                {
                    int.TryParse(Convert.ToString(cboLocations.SelectedValue), out selectedLocation);
                }
                using (SqlConnection connection = Database.OpenConnection())
                {
                    DataTable products = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT SKU, Name, Description, Category, UnitPrice FROM Products ORDER BY Name", connection))
                    {
                        adapter.Fill(products);
                    }
                    gridProducts.DataSource = products;

                    DataTable locations = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT LocationID, Name, Address, Type FROM Locations ORDER BY Name", connection))
                    {
                        adapter.Fill(locations);
                    }
                    gridLocations.DataSource = locations;

                    DataTable productChoices = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT SKU, Name FROM Products ORDER BY Name", connection))
                    {
                        adapter.Fill(productChoices);
                    }
                    cboProducts.DataSource = null;
                    cboProducts.DisplayMember = "Name";
                    cboProducts.ValueMember = "SKU";
                    cboProducts.DataSource = productChoices;
                    if (selectedSku != "") cboProducts.SelectedValue = selectedSku;

                    DataTable locationChoices = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT LocationID, Name FROM Locations ORDER BY Name", connection))
                    {
                        adapter.Fill(locationChoices);
                    }
                    cboLocations.DataSource = null;
                    cboLocations.DisplayMember = "Name";
                    cboLocations.ValueMember = "LocationID";
                    cboLocations.DataSource = locationChoices;
                    if (selectedLocation > 0) cboLocations.SelectedValue = selectedLocation;

                    DataTable stock = new DataTable();
                    string sql = @"SELECT p.SKU, p.Name AS Product, l.LocationID, l.Name AS Location,
ISNULL(s.Quantity, 0) AS Quantity
FROM Products p CROSS JOIN Locations l
LEFT JOIN StockOnHand s ON s.ProductID=p.SKU AND s.LocationID=l.LocationID
ORDER BY p.Name, l.Name";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sql, connection))
                    {
                        adapter.Fill(stock);
                    }
                    gridStock.DataSource = stock;
                }
            }
            catch (SqlException ex) { ShowDatabaseError(ex); }
        }

        private void gridStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= gridStock.Rows.Count) return;
            DataGridViewRow row = gridStock.Rows[e.RowIndex];
            if (row.IsNewRow) return;
            cboProducts.SelectedValue = Convert.ToString(row.Cells["SKU"].Value);
            cboLocations.SelectedValue = Convert.ToInt32(row.Cells["LocationID"].Value);
            txtQuantity.Text = Convert.ToString(row.Cells["Quantity"].Value);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
