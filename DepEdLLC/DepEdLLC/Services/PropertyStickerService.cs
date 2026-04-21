using DepEdLLC.Models;

namespace DepEdLLC.Services
{
    public class PropertyStickerService
    {
        // temporary in-memory storage (replace with DB later)
        private static List<PropertyStickerModel> stickers = new();

        // ✅ CREATE or UPDATE
        public async Task UpdateStickerAsync(PropertyStickerModel model)
        {
            var existing = stickers.FirstOrDefault(s => s.Uid == model.Uid);

            if (existing != null)
            {
                // update
                existing.Description = model.Description;
                existing.PropertyNumber = model.PropertyNumber;
                existing.SerialNumber = model.SerialNumber;
                existing.DateAcquired = model.DateAcquired;
                existing.Amount = model.Amount;
                existing.MrTo = model.MrTo;
                existing.Location = model.Location;
                existing.InventoryDate = model.InventoryDate;
                existing.PreparedBy = model.PreparedBy;
                existing.HasSticker = model.HasSticker;
            }
            else
            {
                // insert
                stickers.Add(model);
            }

            await Task.CompletedTask;
        }

        // optional: get all
        public async Task<List<PropertyStickerModel>> GetAllAsync()
        {
            return await Task.FromResult(stickers);
        }
    }
}