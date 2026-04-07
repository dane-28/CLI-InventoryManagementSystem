using System;

namespace MidtermLab.Models
{
    public class Product
    {
        private static int _nextId = 1;

        private int _quantity;
        private decimal _price;
        private int _lowStockThreshold;

        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string SKU { get; private set; }
        public int CategoryId { get; private set; }
        public int SupplierId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public int Quantity
        {
            get { return _quantity; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Quantity cannot be negative.");
                _quantity = value;
            }
        }

        public decimal Price
        {
            get { return _price; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public int LowStockThreshold
        {
            get { return _lowStockThreshold; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Low stock threshold cannot be negative.");
                _lowStockThreshold = value;
            }
        }

        public bool IsLowStock { get { return Quantity <= LowStockThreshold; } }
        public decimal TotalValue { get { return Quantity * Price; } }

        public Product(string name, string description, string sku, decimal price,
            int quantity, int categoryId, int supplierId, int lowStockThreshold = 5)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");
            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("SKU cannot be empty.");

            Id = _nextId++;
            Name = name.Trim();
            Description = description != null ? description.Trim() : string.Empty;
            SKU = sku.Trim().ToUpper();
            Price = price;
            Quantity = quantity;
            CategoryId = categoryId;
            SupplierId = supplierId;
            LowStockThreshold = lowStockThreshold;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateDetails(string name, string description, decimal price,
            int categoryId, int supplierId, int lowStockThreshold)
        {
            if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
            if (description != null) Description = description.Trim();
            Price = price;
            CategoryId = categoryId;
            SupplierId = supplierId;
            LowStockThreshold = lowStockThreshold;
            UpdatedAt = DateTime.Now;
        }

        public void AddStock(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Restock amount must be greater than zero.");
            Quantity += amount;
            UpdatedAt = DateTime.Now;
        }

        public void DeductStock(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deduct amount must be greater than zero.");
            if (amount > Quantity)
                throw new InvalidOperationException(
                    string.Format("Insufficient stock. Available: {0}, Requested: {1}", Quantity, amount));
            Quantity -= amount;
            UpdatedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return string.Format("[{0}] {1} (SKU: {2}) | Qty: {3} | Price: {4:C} | Value: {5:C}",
                Id, Name, SKU, Quantity, Price, TotalValue);
        }
    }
}