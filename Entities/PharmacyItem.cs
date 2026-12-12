using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.Entities
{
    internal class PharmacyItem
    {
        public string MedicineId { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public int StockQuantity { get; set; } = 0;
            public decimal UnitPrice { get; set; } = 0;
            public int LowStockLimit { get; set; } = 10;
            public bool IsAvailable { get; set; } = true;
            public string AddedDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

            public bool IsLowStock => StockQuantity <= LowStockLimit;

            public PharmacyItem() { }

            public PharmacyItem(string id, string name, string category, string description,
                                int stock, decimal price, int lowLimit = 10)
            {
                MedicineId = id;
                Name = name;
                Category = category;
                Description = description;
                StockQuantity = stock;
                UnitPrice = price;
                LowStockLimit = lowLimit;
                IsAvailable = stock > 0;
                AddedDate = DateTime.Now.ToString("yyyy-MM-dd");
            }

            public void Display(int index = 0)
            {
                string prefix = index > 0 ? $"[{index}]" : "   ";
                string lowFlag = IsLowStock ? " *** LOW STOCK ***" : "";
                Console.WriteLine($"  {prefix} [{MedicineId}] {Name}{lowFlag}");
                Console.WriteLine($"       Category  : {Category}");
                Console.WriteLine($"       Stock     : {StockQuantity} units   Price: PKR {UnitPrice}");
                Console.WriteLine($"       Available : {(IsAvailable ? "Yes" : "No")}");
                Console.WriteLine();
            }
        }
    }

