using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.DAL
{
    internal class PharmacyDL
    {
       
            private const string FilePath = "Data/pharmacy.txt";
            private List<PharmacyItem> _items = new();

            public PharmacyDL()
            {
                Directory.CreateDirectory("Data");
                Load();
                SeedPharmacy();
            }

            private void SeedPharmacy()
            {
                if (_items.Any()) return;
                _items.Add(new PharmacyItem("PHM-001", "Levetiracetam", "Anticonvulsant", "First-line epilepsy med", 200, 850, 20));
                _items.Add(new PharmacyItem("PHM-002", "Sodium Valproate", "Anticonvulsant", "Broad-spectrum AED", 150, 600, 15));
                _items.Add(new PharmacyItem("PHM-003", "Carbamazepine", "Anticonvulsant", "Focal seizure treatment", 180, 450, 15));
                _items.Add(new PharmacyItem("PHM-004", "Lamotrigine", "Anticonvulsant", "Adjunctive therapy", 120, 1100, 10));
                _items.Add(new PharmacyItem("PHM-005", "Diazepam", "Benzodiazepine", "Emergency seizure control", 8, 350, 10));
                _items.Add(new PharmacyItem("PHM-006", "Clonazepam", "Benzodiazepine", "Myoclonic seizure control", 90, 400, 10));
                Save();
            }

            private void Save()
            {
                var lines = _items.Select(i =>
                    string.Join("|", i.MedicineId, i.Name, i.Category, i.Description,
                        i.StockQuantity, i.UnitPrice, i.LowStockLimit, i.IsAvailable, i.AddedDate));
                File.WriteAllLines(FilePath, lines);
            }

            private void Load()
            {
                if (!File.Exists(FilePath)) return;
                foreach (var line in File.ReadAllLines(FilePath).Where(l => !string.IsNullOrWhiteSpace(l)))
                {
                    var p = line.Split('|');
                    if (p.Length < 9) continue;
                    _items.Add(new PharmacyItem
                    {
                        MedicineId = p[0],
                        Name = p[1],
                        Category = p[2],
                        Description = p[3],
                        StockQuantity = int.Parse(p[4]),
                        UnitPrice = decimal.Parse(p[5]),
                        LowStockLimit = int.Parse(p[6]),
                        IsAvailable = bool.Parse(p[7]),
                        AddedDate = p[8]
                    });
                }
            }

            public void Add(PharmacyItem item) { _items.Add(item); Save(); }
            public List<PharmacyItem> GetAll() => _items;
            public PharmacyItem? GetById(string id) => _items.FirstOrDefault(i => i.MedicineId == id);
            public List<PharmacyItem> GetLowStock() => _items.Where(i => i.IsLowStock).ToList();
            public List<PharmacyItem> Search(string kw)
                => _items.Where(i => i.Name.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                                     i.Category.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            public void Update(PharmacyItem item)
            {
                int i = _items.FindIndex(x => x.MedicineId == item.MedicineId);
                if (i >= 0) { _items[i] = item; Save(); }
            }

            public void Delete(string id)
            {
                _items.RemoveAll(i => i.MedicineId == id);
                Save();
            }
        }
    }


