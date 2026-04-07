using System;
using System.Collections.Generic;
using System.Linq;
using MidtermLab.Models;

namespace MidtermLab.Services
{
    public class InventoryService
    {
        private readonly List<Product> _products;
        private readonly List<Category> _categories;
        private readonly List<Supplier> _suppliers;
        private readonly List<TransactionRecord> _transactions;

        public IReadOnlyList<Product> Products { get { return _products.AsReadOnly(); } }
        public IReadOnlyList<Category> Categories { get { return _categories.AsReadOnly(); } }
        public IReadOnlyList<Supplier> Suppliers { get { return _suppliers.AsReadOnly(); } }
        public IReadOnlyList<TransactionRecord> Transactions { get { return _transactions.AsReadOnly(); } }

        public InventoryService()
        {
            _products = new List<Product>();
            _categories = new List<Category>();
            _suppliers = new List<Supplier>();
            _transactions = new List<TransactionRecord>();
            SeedData();
        }

        // ── Category ──────────────────────────────────────────────────────────

        public Category AddCategory(string name, string description, string performedBy)
        {
            foreach (Category c in _categories)
            {
                if (c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        string.Format("Category '{0}' already exists.", name));
            }

            var category = new Category(name, description);
            _categories.Add(category);
            _transactions.Add(new TransactionRecord(
                TransactionType.CategoryAdded, performedBy,
                string.Format("Category '{0}' added.", category.Name)));
            return category;
        }

        public Category GetCategoryById(int id)
        {
            foreach (Category c in _categories)
                if (c.Id == id) return c;
            return null;
        }

        // ── Supplier ──────────────────────────────────────────────────────────

        public Supplier AddSupplier(string name, string contactPerson, string email,
            string phone, string address, string performedBy)
        {
            foreach (Supplier s in _suppliers)
            {
                if (s.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        string.Format("A supplier with email '{0}' already exists.", email));
            }

            var supplier = new Supplier(name, contactPerson, email, phone, address);
            _suppliers.Add(supplier);
            _transactions.Add(new TransactionRecord(
                TransactionType.SupplierAdded, performedBy,
                string.Format("Supplier '{0}' added.", supplier.Name)));
            return supplier;
        }

        public Supplier GetSupplierById(int id)
        {
            foreach (Supplier s in _suppliers)
                if (s.Id == id) return s;
            return null;
        }

        // ── Product ───────────────────────────────────────────────────────────

        public Product AddProduct(string name, string description, string sku, decimal price,
            int quantity, int categoryId, int supplierId, int lowStockThreshold, string performedBy)
        {
            foreach (Product p in _products)
            {
                if (p.SKU.Equals(sku.Trim(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(
                        string.Format("A product with SKU '{0}' already exists.", sku));
            }

            if (GetCategoryById(categoryId) == null)
                throw new InvalidOperationException(
                    string.Format("Category with ID {0} not found.", categoryId));
            if (GetSupplierById(supplierId) == null)
                throw new InvalidOperationException(
                    string.Format("Supplier with ID {0} not found.", supplierId));

            var product = new Product(name, description, sku, price, quantity,
                categoryId, supplierId, lowStockThreshold);
            _products.Add(product);
            _transactions.Add(new TransactionRecord(
                TransactionType.ProductAdded, performedBy,
                string.Format("Product '{0}' added with initial stock {1}.", product.Name, quantity),
                product.Id, product.Name, quantity, 0, quantity, true));
            return product;
        }

        public Product GetProductById(int id)
        {
            foreach (Product p in _products)
                if (p.Id == id) return p;
            return null;
        }

        public List<Product> SearchProducts(string keyword)
        {
            string kw = keyword.Trim().ToLower();
            var results = new List<Product>();
            foreach (Product p in _products)
            {
                if (p.Name.ToLower().Contains(kw) ||
                    p.SKU.ToLower().Contains(kw) ||
                    p.Description.ToLower().Contains(kw))
                    results.Add(p);
            }
            return results;
        }

        public void UpdateProduct(int productId, string name, string description, decimal price,
            int categoryId, int supplierId, int lowStockThreshold, string performedBy)
        {
            Product product = GetProductById(productId);
            if (product == null)
                throw new InvalidOperationException(
                    string.Format("Product with ID {0} not found.", productId));
            if (GetCategoryById(categoryId) == null)
                throw new InvalidOperationException(
                    string.Format("Category with ID {0} not found.", categoryId));
            if (GetSupplierById(supplierId) == null)
                throw new InvalidOperationException(
                    string.Format("Supplier with ID {0} not found.", supplierId));

            product.UpdateDetails(name, description, price, categoryId, supplierId, lowStockThreshold);
            _transactions.Add(new TransactionRecord(
                TransactionType.ProductUpdated, performedBy,
                string.Format("Product '{0}' updated.", product.Name),
                product.Id, product.Name));
        }

        public void DeleteProduct(int productId, string performedBy)
        {
            Product product = GetProductById(productId);
            if (product == null)
                throw new InvalidOperationException(
                    string.Format("Product with ID {0} not found.", productId));

            _products.Remove(product);
            _transactions.Add(new TransactionRecord(
                TransactionType.ProductDeleted, performedBy,
                string.Format("Product '{0}' (SKU: {1}) deleted.", product.Name, product.SKU),
                product.Id, product.Name));
        }

        public void RestockProduct(int productId, int amount, string notes, string performedBy)
        {
            Product product = GetProductById(productId);
            if (product == null)
                throw new InvalidOperationException(
                    string.Format("Product with ID {0} not found.", productId));

            int before = product.Quantity;
            product.AddStock(amount);
            _transactions.Add(new TransactionRecord(
                TransactionType.StockAdded, performedBy,
                string.IsNullOrWhiteSpace(notes)
                    ? string.Format("Restocked {0} units.", amount)
                    : notes,
                product.Id, product.Name, amount, before, product.Quantity, true));
        }

        public void DeductStock(int productId, int amount, string notes, string performedBy)
        {
            Product product = GetProductById(productId);
            if (product == null)
                throw new InvalidOperationException(
                    string.Format("Product with ID {0} not found.", productId));

            int before = product.Quantity;
            product.DeductStock(amount);
            _transactions.Add(new TransactionRecord(
                TransactionType.StockDeducted, performedBy,
                string.IsNullOrWhiteSpace(notes)
                    ? string.Format("Deducted {0} units.", amount)
                    : notes,
                product.Id, product.Name, -amount, before, product.Quantity, true));
        }

        // ── Reports ───────────────────────────────────────────────────────────

        public List<Product> GetLowStockProducts()
        {
            var list = new List<Product>();
            foreach (Product p in _products)
                if (p.IsLowStock) list.Add(p);
            list.Sort((a, b) => a.Quantity.CompareTo(b.Quantity));
            return list;
        }

        public decimal GetTotalInventoryValue()
        {
            decimal total = 0;
            foreach (Product p in _products)
                total += p.TotalValue;
            return total;
        }

        public string GetCategoryName(int id)
        {
            Category c = GetCategoryById(id);
            return c != null ? c.Name : "Unknown";
        }

        public string GetSupplierName(int id)
        {
            Supplier s = GetSupplierById(id);
            return s != null ? s.Name : "Unknown";
        }

        // ── Seed Data ─────────────────────────────────────────────────────────

        private void SeedData()
        {
            var electronics = AddCategory("Electronics", "Electronic devices and accessories", "System");
            var beverages = AddCategory("Beverages", "Drinks and liquid refreshments", "System");
            var stationery = AddCategory("Stationery", "Office and school supplies", "System");

            var techCorp = AddSupplier("TechCorp Inc.", "Juan dela Cruz", "juan@techcorp.ph", "0917-111-2222", "Makati City", "System");
            var drinksDist = AddSupplier("Drinks Distributor PH", "Maria Santos", "maria@drinksdist.ph", "0918-333-4444", "Quezon City", "System");

            AddProduct("Wireless Mouse", "Ergonomic wireless mouse", "WM-001", 599.00m, 45, electronics.Id, techCorp.Id, 10, "System");
            AddProduct("USB-C Hub 7-in-1", "Multi-port USB-C hub with HDMI", "UCH-002", 1299.00m, 20, electronics.Id, techCorp.Id, 5, "System");
            AddProduct("Mineral Water 500ml", "Purified drinking water, 500ml", "MW-001", 25.00m, 200, beverages.Id, drinksDist.Id, 50, "System");
            AddProduct("Energy Drink 250ml", "Caffeinated energy drink, 250ml", "ED-001", 55.00m, 3, beverages.Id, drinksDist.Id, 10, "System");
            AddProduct("Ballpen Blue (12pcs)", "Blue ink ballpen, box of 12", "BP-001", 75.00m, 8, stationery.Id, techCorp.Id, 10, "System");

            _transactions.Clear();
        }
    }
}