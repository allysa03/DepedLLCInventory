using DepEdLLC.Models;

namespace DepEdLLC.Services
{
    public class PropertyReturnService
    {
        // Temporary Local Database
        private static List<PropertyReturnModel> propertyReturns = new();


        // GET ALL
        public Task<List<PropertyReturnModel>> GetAllPropertyReturnsAsync()
        {
            return Task.FromResult(propertyReturns);
        }


        // ADD
        public Task AddPropertyReturnAsync(PropertyReturnModel model)
        {
            model.Id = propertyReturns.Count + 1;

            if (model.Items == null)
            {
                model.Items = new List<PropertyReturnItem>();
            }

            propertyReturns.Add(model);

            return Task.CompletedTask;
        }


        // UPDATE
        public Task UpdatePropertyReturnAsync(PropertyReturnModel model)
        {
            var existing = propertyReturns
                .FirstOrDefault(x => x.Id == model.Id);

            if (existing != null)
            {
                existing.EmployeeName = model.EmployeeName;
                existing.Office = model.Office;
                existing.Contact = model.Contact;
                existing.Purpose = model.Purpose;
                existing.Status = model.Status;

                // Update item list
                existing.Items = model.Items;
            }

            return Task.CompletedTask;
        }


        // DELETE
        public Task DeletePropertyReturnAsync(int id)
        {
            var item = propertyReturns
                .FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                propertyReturns.Remove(item);
            }

            return Task.CompletedTask;
        }
        public async Task<List<PropertyReturnItem>> GetPropertyByPersonnelAsync(int personnelId)
        {
            var properties = new List<PropertyReturnItem>
    {
        new PropertyReturnItem
        {
            EquipmentType = "Laptop",
            Description = "Dell Inspiron 15",
            Qty = 1,
            Unit = "Unit",
            UnitCost = 35000,
            ICSNumber = "ICS-1001"
        },
        new PropertyReturnItem
        {
            EquipmentType = "Monitor",
            Description = "Samsung 24 inch",
            Qty = 1,
            Unit = "Unit",
            UnitCost = 8000,
            ICSNumber = "ICS-1002"
        }
    };

            return properties;
        }
    }

}