using System;
using System.Collections.Generic;
using System.Text;
using MidtermLab.Models;
using MidtermLab.Services;

namespace MidtermLab.UI
{
    public class Consoleui
    {
        private readonly InventoryService _inventory;
        private readonly AuthService _auth;

        public Consoleui(InventoryService inventory, AuthService auth)
        {
            _inventory = inventory;
            _auth = auth;
        }

        // ══════════════════════════════════════════════════════════════════════
        // ENTRY POINT
        // ══════════════════════════════════════════════════════════════════════

        public void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            ShowWelcomeBanner();

            while (true)
            {
                if (!_auth.IsLoggedIn)
                    ShowLoginScreen();
                else
                    ShowMainMenu();
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // LOGIN
        // ══════════════════════════════════════════════════════════════════════

        private void ShowWelcomeBanner()
        {
            Console.Clear();
            SetColor(ConsoleColor.Cyan);
            
            Console.WriteLine("        INVENTORY MANAGEMENT SYSTEM                   ");
            ResetColor();
            Console.WriteLine();
        }

        private void ShowLoginScreen()
        {
            Console.Clear();
            ShowWelcomeBanner();

            SetColor(ConsoleColor.Yellow);
            Console.WriteLine("  -- LOGIN --");
            ResetColor();
            Console.WriteLine("  Default: admin / admin123   |   staff1 / staff123");
            Console.WriteLine();

            string username = Prompt("  Username");
            string password = ReadPassword("  Password");

            if (_auth.Login(username, password))
            {
                SetColor(ConsoleColor.Green);
                Console.WriteLine(string.Format("\n  Welcome, {0}! ({1})",
                    _auth.CurrentUser.FullName, _auth.CurrentUser.Role));
                ResetColor();
                Pause();
            }
            else
            {
                PrintError("Invalid username or password.");
                Pause();
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // MAIN MENU
        // ══════════════════════════════════════════════════════════════════════

        private void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                ShowWelcomeBanner();

                SetColor(ConsoleColor.DarkCyan);
                Console.WriteLine(string.Format("  Logged in as: {0} [{1}]   |   {2}",
                    _auth.CurrentUser.FullName, _auth.CurrentUser.Role,
                    DateTime.Now.ToString("ddd, MMM dd yyyy  HH:mm")));
                Console.WriteLine();
                ResetColor();

                SetColor(ConsoleColor.Yellow);
               
                Console.WriteLine("           MAIN MENU              ");
                Console.WriteLine("           PRODUCTS               ");
                Console.WriteLine("     [1]  View All Products       ");
                Console.WriteLine("     [2]  Search Products         ");
                Console.WriteLine("     [3]  Add Product             ");
                Console.WriteLine("     [4]  Update Product          ");
                Console.WriteLine("     [5]  Delete Product          ");
                Console.WriteLine("     [6]  Restock Product         ");
                Console.WriteLine("     [7]  Deduct Stock            ");
                Console.WriteLine("    CATEGORIES & SUPPLIERS       ");
                Console.WriteLine("     [8]  Add Category            ");
                Console.WriteLine("     [9]  View Categories         ");
                Console.WriteLine("    [10]  Add Supplier            ");
                Console.WriteLine("    [11]  View Suppliers          ");
                Console.WriteLine("            REPORTS               ");
                Console.WriteLine("    [12]  Low-Stock Alert         ");
                Console.WriteLine("    [13]  Total Inventory Value   ");
                Console.WriteLine("    [14]  Transaction History     ");
                Console.WriteLine("    [0]  Logout                   ");
                ResetColor();
                Console.WriteLine();

                string choice = Prompt("  Enter choice");

                switch (choice)
                {
                    case "1": ViewAllProducts(); break;
                    case "2": SearchProducts(); break;
                    case "3": AddProduct(); break;
                    case "4": UpdateProduct(); break;
                    case "5": DeleteProduct(); break;
                    case "6": RestockProduct(); break;
                    case "7": DeductStock(); break;
                    case "8": AddCategory(); break;
                    case "9": ViewCategories(false); break;
                    case "10": AddSupplier(); break;
                    case "11": ViewSuppliers(false); break;
                    case "12": ShowLowStockItems(); break;
                    case "13": ShowTotalInventoryValue(); break;
                    case "14": ViewTransactionHistory(); break;
                    case "0":
                        _auth.Logout();
                        Console.WriteLine("\n  Logged out. Goodbye!");
                        Pause();
                        return;
                    default:
                        PrintError("Invalid choice. Please try again.");
                        Pause();
                        break;
                }
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // PRODUCTS
        // ══════════════════════════════════════════════════════════════════════

        private void ViewAllProducts()
        {
            Console.Clear();
            PrintHeader("ALL PRODUCTS");

            if (_inventory.Products.Count == 0)
            {
                PrintWarning("No products found.");
                Pause();
                return;
            }

            PrintProductTableHeader();
            foreach (Product p in _inventory.Products)
                PrintProductRow(p);
            PrintProductTableFooter();

            Console.WriteLine(string.Format("\n  Total Products: {0}", _inventory.Products.Count));
            Pause();
        }

        private void SearchProducts()
        {
            Console.Clear();
            PrintHeader("SEARCH PRODUCTS");

            string keyword = Prompt("  Enter keyword (name, SKU, or description)");
            if (string.IsNullOrWhiteSpace(keyword)) { PrintError("Keyword cannot be empty."); Pause(); return; }

            List<Product> results = _inventory.SearchProducts(keyword);

            if (results.Count == 0)
            {
                PrintWarning(string.Format("No products found matching '{0}'.", keyword));
            }
            else
            {
                Console.WriteLine(string.Format("\n  Found {0} result(s) for '{1}':", results.Count, keyword));
                PrintProductTableHeader();
                foreach (Product p in results) PrintProductRow(p);
                PrintProductTableFooter();
            }
            Pause();
        }

        private void AddProduct()
        {
            Console.Clear();
            PrintHeader("ADD NEW PRODUCT");

            if (_inventory.Categories.Count == 0) { PrintError("No categories yet. Add a category first."); Pause(); return; }
            if (_inventory.Suppliers.Count == 0) { PrintError("No suppliers yet. Add a supplier first."); Pause(); return; }

            try
            {
                string name = PromptRequired("  Product Name");
                string desc = Prompt("  Description (optional)");
                string sku = PromptRequired("  SKU");

                ViewCategories(true);
                int catId = PromptInt("  Category ID");

                ViewSuppliers(true);
                int supId = PromptInt("  Supplier ID");

                decimal price = PromptDecimal("  Unit Price (PHP)");
                int qty = PromptInt("  Initial Quantity");
                int threshold = PromptInt("  Low-Stock Threshold");

                Product product = _inventory.AddProduct(name, desc, sku, price, qty,
                    catId, supId, threshold, _auth.CurrentUser.Username);

                SetColor(ConsoleColor.Green);
                Console.WriteLine(string.Format("\n  Product '{0}' added! (ID: {1})", product.Name, product.Id));
                ResetColor();
            }
            catch (Exception ex) { PrintError(ex.Message); }

            Pause();
        }

        private void UpdateProduct()
        {
            Console.Clear();
            PrintHeader("UPDATE PRODUCT");

            int id = PromptInt("  Enter Product ID to update");
            Product product = _inventory.GetProductById(id);
            if (product == null) { PrintError(string.Format("Product ID {0} not found.", id)); Pause(); return; }

            Console.WriteLine(string.Format("\n  Updating: {0}", product));
            Console.WriteLine("  (Press Enter to keep current value)\n");

            try
            {
                string name = PromptOrDefault("  Name", product.Name);
                string desc = PromptOrDefault("  Description", product.Description);
                decimal price = PromptDecimalOrDefault("  Price", product.Price);

                ViewCategories(true);
                int catId = PromptIntOrDefault("  Category ID", product.CategoryId);

                ViewSuppliers(true);
                int supId = PromptIntOrDefault("  Supplier ID", product.SupplierId);

                int threshold = PromptIntOrDefault("  Low-Stock Threshold", product.LowStockThreshold);

                _inventory.UpdateProduct(id, name, desc, price, catId, supId, threshold,
                    _auth.CurrentUser.Username);

                SetColor(ConsoleColor.Green);
                Console.WriteLine("\n  Product updated successfully!");
                ResetColor();
            }
            catch (Exception ex) { PrintError(ex.Message); }

            Pause();
        }

        private void DeleteProduct()
        {
            Console.Clear();
            PrintHeader("DELETE PRODUCT");

            int id = PromptInt("  Enter Product ID to delete");
            Product product = _inventory.GetProductById(id);
            if (product == null) { PrintError(string.Format("Product ID {0} not found.", id)); Pause(); return; }

            Console.WriteLine(string.Format("\n  Product to delete: {0}", product));
            string confirm = Prompt("  Type 'YES' to confirm deletion");

            if (confirm.Trim() == "YES")
            {
                try
                {
                    _inventory.DeleteProduct(id, _auth.CurrentUser.Username);
                    SetColor(ConsoleColor.Green);
                    Console.WriteLine("\n  Product deleted successfully.");
                    ResetColor();
                }
                catch (Exception ex) { PrintError(ex.Message); }
            }
            else
            {
                PrintWarning("Deletion cancelled.");
            }
            Pause();
        }

        private void RestockProduct()
        {
            Console.Clear();
            PrintHeader("RESTOCK PRODUCT");

            int id = PromptInt("  Enter Product ID to restock");
            Product product = _inventory.GetProductById(id);
            if (product == null) { PrintError(string.Format("Product ID {0} not found.", id)); Pause(); return; }

            Console.WriteLine(string.Format("\n  Product: {0} | Current Stock: {1}",
                product.Name, product.Quantity));

            try
            {
                int amount = PromptInt("  Amount to add");
                string notes = Prompt("  Notes (optional)");
                _inventory.RestockProduct(id, amount, notes, _auth.CurrentUser.Username);

                Product updated = _inventory.GetProductById(id);
                SetColor(ConsoleColor.Green);
                Console.WriteLine(string.Format("\n  Added {0} units. New stock: {1}",
                    amount, updated.Quantity));
                ResetColor();
            }
            catch (Exception ex) { PrintError(ex.Message); }

            Pause();
        }

        private void DeductStock()
        {
            Console.Clear();
            PrintHeader("DEDUCT STOCK");

            int id = PromptInt("  Enter Product ID");
            Product product = _inventory.GetProductById(id);
            if (product == null) { PrintError(string.Format("Product ID {0} not found.", id)); Pause(); return; }

            Console.WriteLine(string.Format("\n  Product: {0} | Current Stock: {1}",
                product.Name, product.Quantity));

            try
            {
                int amount = PromptInt("  Amount to deduct");
                string notes = Prompt("  Notes (optional)");
                _inventory.DeductStock(id, amount, notes, _auth.CurrentUser.Username);

                Product updated = _inventory.GetProductById(id);
                SetColor(ConsoleColor.Green);
                Console.WriteLine(string.Format("\n  Deducted {0} units. New stock: {1}",
                    amount, updated.Quantity));
                ResetColor();
            }
            catch (Exception ex) { PrintError(ex.Message); }

            Pause();
        }

        // ══════════════════════════════════════════════════════════════════════
        // CATEGORIES
        // ══════════════════════════════════════════════════════════════════════

        private void AddCategory()
        {
            Console.Clear();
            PrintHeader("ADD CATEGORY");

            try
            {
                string name = PromptRequired("  Category Name");
                string desc = Prompt("  Description (optional)");
                Category cat = _inventory.AddCategory(name, desc, _auth.CurrentUser.Username);
                SetColor(ConsoleColor.Green);
                Console.WriteLine(string.Format("\n  Category '{0}' added! (ID: {1})", cat.Name, cat.Id));
                ResetColor();
            }
            catch (Exception ex) { PrintError(ex.Message); }

            Pause();
        }

        private void ViewCategories(bool inline)
        {
            if (!inline)
            {
                Console.Clear();
                PrintHeader("CATEGORIES");
            }
            else
            {
                Console.WriteLine();
            }

            if (_inventory.Categories.Count == 0)
            {
                PrintWarning("  No categories found.");
            }
            else
            {
                SetColor(ConsoleColor.DarkGray);
                Console.WriteLine(string.Format("  {0,-5} {1,-25} {2}", "ID", "Name", "Description"));
                Console.WriteLine("  " + new string('-', 70));
                ResetColor();

                foreach (Category c in _inventory.Categories)
                {
                    int count = 0;
                    foreach (Product p in _inventory.Products)
                        if (p.CategoryId == c.Id) count++;

                    Console.WriteLine(string.Format("  {0,-5} {1,-25} {2} ({3} product(s))",
                        c.Id, c.Name, c.Description, count));
                }
            }

            if (!inline) Pause();
        }

        // ══════════════════════════════════════════════════════════════════════
        // SUPPLIERS
        // ══════════════════════════════════════════════════════════════════════

        private void AddSupplier()
        {
            Console.Clear();
            PrintHeader("ADD SUPPLIER");

            try
            {
                string name = PromptRequired("  Supplier Name");
                string contact = Prompt("  Contact Person");
                string email = PromptRequired("  Email");
                string phone = Prompt("  Phone");
                string address = Prompt("  Address");

                Supplier sup = _inventory.AddSupplier(name, contact, email, phone, address,
                    _auth.CurrentUser.Username);
                SetColor(ConsoleColor.Green);
                Console.WriteLine(string.Format("\n  Supplier '{0}' added! (ID: {1})", sup.Name, sup.Id));
                ResetColor();
            }
            catch (Exception ex) { PrintError(ex.Message); }

            Pause();
        }

        private void ViewSuppliers(bool inline)
        {
            if (!inline)
            {
                Console.Clear();
                PrintHeader("SUPPLIERS");
            }
            else
            {
                Console.WriteLine();
            }

            if (_inventory.Suppliers.Count == 0)
            {
                PrintWarning("  No suppliers found.");
            }
            else
            {
                SetColor(ConsoleColor.DarkGray);
                Console.WriteLine(string.Format("  {0,-5} {1,-22} {2,-18} {3,-25} {4}",
                    "ID", "Name", "Contact", "Email", "Phone"));
                Console.WriteLine("  " + new string('-', 85));
                ResetColor();

                foreach (Supplier s in _inventory.Suppliers)
                    Console.WriteLine(string.Format("  {0,-5} {1,-22} {2,-18} {3,-25} {4}",
                        s.Id, s.Name, s.ContactPerson, s.Email, s.Phone));
            }

            if (!inline) Pause();
        }

        // ══════════════════════════════════════════════════════════════════════
        // REPORTS
        // ══════════════════════════════════════════════════════════════════════

        private void ShowLowStockItems()
        {
            Console.Clear();
            PrintHeader("LOW-STOCK ALERT");

            List<Product> lowStock = _inventory.GetLowStockProducts();

            if (lowStock.Count == 0)
            {
                SetColor(ConsoleColor.Green);
                Console.WriteLine("\n  All products are sufficiently stocked!");
                ResetColor();
            }
            else
            {
                SetColor(ConsoleColor.Red);
                Console.WriteLine(string.Format("\n  {0} product(s) at or below low-stock threshold!\n",
                    lowStock.Count));
                ResetColor();

                SetColor(ConsoleColor.DarkGray);
                Console.WriteLine(string.Format("  {0,-5} {1,-28} {2,-12} {3,-8} {4,-12} {5}",
                    "ID", "Name", "SKU", "Qty", "Threshold", "Category"));
                Console.WriteLine("  " + new string('-', 83));
                ResetColor();

                foreach (Product p in lowStock)
                {
                    SetColor(p.Quantity == 0 ? ConsoleColor.Red : ConsoleColor.Yellow);
                    Console.WriteLine(string.Format("  {0,-5} {1,-28} {2,-12} {3,-8} {4,-12} {5}",
                        p.Id, p.Name, p.SKU, p.Quantity, p.LowStockThreshold,
                        _inventory.GetCategoryName(p.CategoryId)));
                    ResetColor();
                }
            }
            Pause();
        }

        private void ShowTotalInventoryValue()
        {
            Console.Clear();
            PrintHeader("TOTAL INVENTORY VALUE");

            Console.WriteLine();
            SetColor(ConsoleColor.DarkGray);
            Console.WriteLine(string.Format("  {0,-30} {1,-8} {2,-15} {3}",
                "Product", "Qty", "Unit Price", "Total Value"));
            Console.WriteLine("  " + new string('-', 68));
            ResetColor();

            foreach (Product p in _inventory.Products)
                Console.WriteLine(string.Format("  {0,-30} {1,-8} {2,-15:C} {3:C}",
                    p.Name, p.Quantity, p.Price, p.TotalValue));

            decimal total = _inventory.GetTotalInventoryValue();
            Console.WriteLine("  " + new string('-', 68));
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine(string.Format("  {0,-54} {1:C}", "TOTAL INVENTORY VALUE", total));
            ResetColor();

            Pause();
        }

        private void ViewTransactionHistory()
        {
            Console.Clear();
            PrintHeader("TRANSACTION HISTORY");

            if (_inventory.Transactions.Count == 0)
            {
                PrintWarning("No transactions recorded yet.");
                Pause();
                return;
            }

            // Show newest 50 first
            List<TransactionRecord> all = new List<TransactionRecord>(_inventory.Transactions);
            all.Reverse();
            int count = all.Count > 50 ? 50 : all.Count;

            Console.WriteLine(string.Format("\n  Showing latest {0} of {1} transaction(s):\n",
                count, _inventory.Transactions.Count));

            SetColor(ConsoleColor.DarkGray);
            Console.WriteLine(string.Format("  {0,-6} {1,-21} {2,-18} {3,-22} {4,-10} {5}",
                "#", "Timestamp", "Type", "Product", "Qty Chg", "By"));
            Console.WriteLine("  " + new string('-', 95));
            ResetColor();

            for (int i = 0; i < count; i++)
            {
                TransactionRecord t = all[i];

                ConsoleColor color = ConsoleColor.White;
                if (t.Type == TransactionType.StockAdded) color = ConsoleColor.Green;
                if (t.Type == TransactionType.StockDeducted) color = ConsoleColor.Yellow;
                if (t.Type == TransactionType.ProductDeleted) color = ConsoleColor.Red;

                SetColor(color);

                string change = t.HasQuantityData ? string.Format("{0:+#;-#;0}", t.QuantityChanged) : "-";
                string pName = t.ProductName.Length > 20 ? t.ProductName.Substring(0, 20) + ".." : t.ProductName;

                Console.WriteLine(string.Format("  {0,-6} {1,-21} {2,-18} {3,-22} {4,-10} {5}",
                    t.Id,
                    t.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                    t.GetTypeLabel(),
                    pName,
                    change,
                    t.PerformedBy));
                ResetColor();
            }

            Pause();
        }

        // ══════════════════════════════════════════════════════════════════════
        // PRODUCT TABLE HELPERS
        // ══════════════════════════════════════════════════════════════════════

        private void PrintProductTableHeader()
        {
            Console.WriteLine();
            SetColor(ConsoleColor.DarkGray);
            Console.WriteLine(string.Format("  {0,-5} {1,-28} {2,-12} {3,-16} {4,-16} {5,-7} {6,-12} {7,-12} {8}",
                "ID", "Name", "SKU", "Category", "Supplier", "Qty", "Price", "Value", "Status"));
            Console.WriteLine("  " + new string('-', 112));
            ResetColor();
        }

        private void PrintProductRow(Product p)
        {
            if (p.IsLowStock)
                SetColor(p.Quantity == 0 ? ConsoleColor.Red : ConsoleColor.Yellow);

            string catName = _inventory.GetCategoryName(p.CategoryId);
            string supName = _inventory.GetSupplierName(p.SupplierId);
            string status = p.Quantity == 0 ? "OUT OF STOCK" : p.IsLowStock ? "LOW STOCK" : "OK";

            if (catName.Length > 14) catName = catName.Substring(0, 14) + "..";
            if (supName.Length > 14) supName = supName.Substring(0, 14) + "..";

            Console.WriteLine(string.Format("  {0,-5} {1,-28} {2,-12} {3,-16} {4,-16} {5,-7} {6,-12:C} {7,-12:C} {8}",
                p.Id, p.Name, p.SKU, catName, supName, p.Quantity, p.Price, p.TotalValue, status));

            if (p.IsLowStock) ResetColor();
        }

        private void PrintProductTableFooter()
        {
            SetColor(ConsoleColor.DarkGray);
            Console.WriteLine("  " + new string('-', 112));
            ResetColor();
        }

        // ══════════════════════════════════════════════════════════════════════
        // INPUT HELPERS
        // ══════════════════════════════════════════════════════════════════════

        private string Prompt(string label)
        {
            Console.Write(label + ": ");
            string val = Console.ReadLine();
            return val != null ? val : string.Empty;
        }

        private string PromptRequired(string label)
        {
            while (true)
            {
                string val = Prompt(label);
                if (!string.IsNullOrWhiteSpace(val)) return val;
                PrintError("This field is required.");
            }
        }

        private string PromptOrDefault(string label, string current)
        {
            Console.Write(string.Format("{0} [{1}]: ", label, current));
            string val = Console.ReadLine();
            return (val == null || string.IsNullOrWhiteSpace(val)) ? current : val.Trim();
        }

        private int PromptInt(string label)
        {
            while (true)
            {
                string raw = Prompt(label);
                int result;
                if (int.TryParse(raw, out result) && result >= 0) return result;
                PrintError("Please enter a valid non-negative integer.");
            }
        }

        private int PromptIntOrDefault(string label, int current)
        {
            while (true)
            {
                Console.Write(string.Format("{0} [{1}]: ", label, current));
                string raw = Console.ReadLine();
                if (raw == null || string.IsNullOrWhiteSpace(raw)) return current;
                int result;
                if (int.TryParse(raw, out result) && result >= 0) return result;
                PrintError("Please enter a valid non-negative integer.");
            }
        }

        private decimal PromptDecimal(string label)
        {
            while (true)
            {
                string raw = Prompt(label);
                decimal result;
                if (decimal.TryParse(raw, out result) && result >= 0) return result;
                PrintError("Please enter a valid non-negative number.");
            }
        }

        private decimal PromptDecimalOrDefault(string label, decimal current)
        {
            while (true)
            {
                Console.Write(string.Format("{0} [{1:C}]: ", label, current));
                string raw = Console.ReadLine();
                if (raw == null || string.IsNullOrWhiteSpace(raw)) return current;
                decimal result;
                if (decimal.TryParse(raw, out result) && result >= 0) return result;
                PrintError("Please enter a valid non-negative number.");
            }
        }

        private string ReadPassword(string label)
        {
            Console.Write(label + ": ");
            StringBuilder sb = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); break; }
                if (key.Key == ConsoleKey.Backspace && sb.Length > 0)
                {
                    sb.Remove(sb.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (key.Key != ConsoleKey.Backspace)
                {
                    sb.Append(key.KeyChar);
                    Console.Write('*');
                }
            }
            return sb.ToString();
        }

        // ══════════════════════════════════════════════════════════════════════
        // DISPLAY HELPERS
        // ══════════════════════════════════════════════════════════════════════

        private void PrintHeader(string title)
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine(string.Format("  == {0} " + new string('=', Math.Max(0, 74 - title.Length)), title));
            ResetColor();
        }

        private void PrintError(string msg)
        {
            SetColor(ConsoleColor.Red);
            Console.WriteLine("\n  ERROR: " + msg);
            ResetColor();
        }

        private void PrintWarning(string msg)
        {
            SetColor(ConsoleColor.Yellow);
            Console.WriteLine("\n  WARNING: " + msg);
            ResetColor();
        }

        private void Pause()
        {
            SetColor(ConsoleColor.DarkGray);
            Console.Write("\n  Press any key to continue...");
            ResetColor();
            Console.ReadKey(true);
        }

        private void SetColor(ConsoleColor color) { Console.ForegroundColor = color; }
        private void ResetColor() { Console.ResetColor(); }
    }
}