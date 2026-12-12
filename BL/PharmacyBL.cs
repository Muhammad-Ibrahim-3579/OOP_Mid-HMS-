using System;
using System.Collections.Generic;
using System.Text;
using OOP_Mid.Entities;
using OOP_Mid.DAL;

namespace OOP_Mid.BL
{
    internal class PharmacyBL
    {
      
            private PharmacyDL pharmRepo;

            public PharmacyBL(PharmacyDL pharmacy) { pharmRepo = pharmacy; }

            public List<PharmacyItem> GetAll() => pharmRepo.GetAll();
            public List<PharmacyItem> GetLowStock() => pharmRepo.GetLowStock();
            public List<PharmacyItem> Search(string keyword) => pharmRepo.Search(keyword);
            public PharmacyItem? GetById(string medicineId) => pharmRepo.GetById(medicineId);

            public bool Add(string name, string category, string description,
                            int stock, decimal price, int lowLimit,
                            out string message)
            {
                int nextNumber = pharmRepo.GetAll().Count + 1;
                string newId = $"PHM-{DateTime.Now:yyyyMMdd}-{nextNumber:D4}";

                pharmRepo.Add(new PharmacyItem(newId, name, category, description, stock, price, lowLimit));

                message = $"'{name}' added to catalogue.";
                return true;
            }

            public bool UpdateStock(string medicineId, int newQuantity, out string message)
            {
                var medicine = pharmRepo.GetById(medicineId);
                if (medicine == null)
                {
                    message = "Medicine not found.";
                    return false;
                }

                medicine.StockQuantity = newQuantity;
                medicine.IsAvailable = newQuantity > 0;
                pharmRepo.Update(medicine);

                message = $"Stock updated to {newQuantity}.";
                return true;
            }

            public bool Remove(string medicineId, out string message)
            {
                var medicine = pharmRepo.GetById(medicineId);
                if (medicine == null)
                {
                    message = "Medicine not found.";
                    return false;
                }

                pharmRepo.Delete(medicineId);
                message = $"'{medicine.Name}' removed.";
                return true;
            }
        }
    }


