namespace InventoryTracking
{
    public interface IInventoryRecord
    {
        string GetDetails();
    }

    public abstract class InventoryRecord : IInventoryRecord
    {
        public string Name { get; set; }
        public abstract string GetDetails();
    }

    public class Product : InventoryRecord
    {
        public string SKU { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }

        public Product(string sku, string name, string description, string category, decimal price)
        {
            SKU = sku;
            Name = name;
            Description = description;
            Category = category;
            UnitPrice = price;
        }

        public override string GetDetails()
        {
            return SKU + " - " + Name + " ($" + UnitPrice.ToString("0.00") + ")";
        }
    }

    public class StoreLocation : InventoryRecord
    {
        public int LocationID { get; set; }
        public string Address { get; set; }
        public string Type { get; set; }

        public StoreLocation(int id, string name, string address, string type)
        {
            LocationID = id;
            Name = name;
            Address = address;
            Type = type;
        }

        public override string GetDetails()
        {
            return Name + " - " + Type + " (" + Address + ")";
        }
    }
}
