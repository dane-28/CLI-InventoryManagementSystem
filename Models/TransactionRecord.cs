using System;

namespace MidtermLab.Models
{
    public enum TransactionType
    {
        ProductAdded,
        ProductUpdated,
        ProductDeleted,
        StockAdded,
        StockDeducted,
        CategoryAdded,
        SupplierAdded
    }

    public class TransactionRecord
    {
        private static int _nextId = 1;

        public int Id { get; private set; }
        public TransactionType Type { get; private set; }
        public int ProductId { get; private set; }
        public string ProductName { get; private set; }
        public int QuantityChanged { get; private set; }
        public int QuantityBefore { get; private set; }
        public int QuantityAfter { get; private set; }
        public bool HasQuantityData { get; private set; }
        public string PerformedBy { get; private set; }
        public string Notes { get; private set; }
        public DateTime Timestamp { get; private set; }

        public TransactionRecord(
            TransactionType type,
            string performedBy,
            string notes = "",
            int productId = 0,
            string productName = "",
            int quantityChanged = 0,
            int quantityBefore = 0,
            int quantityAfter = 0,
            bool hasQuantityData = false)
        {
            Id = _nextId++;
            Type = type;
            PerformedBy = performedBy ?? "System";
            Notes = notes ?? string.Empty;
            ProductId = productId;
            ProductName = productName ?? string.Empty;
            QuantityChanged = quantityChanged;
            QuantityBefore = quantityBefore;
            QuantityAfter = quantityAfter;
            HasQuantityData = hasQuantityData;
            Timestamp = DateTime.Now;
        }

        public string GetTypeLabel()
        {
            switch (Type)
            {
                case TransactionType.ProductAdded: return "PRODUCT ADDED";
                case TransactionType.ProductUpdated: return "PRODUCT UPDATED";
                case TransactionType.ProductDeleted: return "PRODUCT DELETED";
                case TransactionType.StockAdded: return "STOCK RESTOCKED";
                case TransactionType.StockDeducted: return "STOCK DEDUCTED";
                case TransactionType.CategoryAdded: return "CATEGORY ADDED";
                case TransactionType.SupplierAdded: return "SUPPLIER ADDED";
                default: return "UNKNOWN";
            }
        }

        public override string ToString()
        {
            string info = string.Format("[{0:D4}] {1:yyyy-MM-dd HH:mm:ss} | {2,-18} | By: {3,-12}",
                Id, Timestamp, GetTypeLabel(), PerformedBy);

            if (ProductId > 0)
                info += string.Format(" | Product: {0} (ID:{1})", ProductName, ProductId);

            if (HasQuantityData)
                info += string.Format(" | Qty: {0} -> {1} (Change: {2:+#;-#;0})",
                    QuantityBefore, QuantityAfter, QuantityChanged);

            if (!string.IsNullOrEmpty(Notes))
                info += " | Notes: " + Notes;

            return info;
        }
    }
}