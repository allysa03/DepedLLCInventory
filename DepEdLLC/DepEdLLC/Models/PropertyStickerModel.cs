namespace DepEdLLC.Models
{
    public class PropertyStickerModel
    {
        public int Uid { get; set; }
        public string RequisitionId { get; set; } = "";
        public string RequisitionName { get; set; } = "";
        public DateTime Date { get; set; }
        public string Description { get; set; } = "";
        public string PropertyNumber { get; set; } = "";
        public string SerialNumber { get; set; } = "";
        public string DateAcquired { get; set; } = "";
        public string Amount { get; set; } = "";
        public string MrTo { get; set; } = "";
        public string Location { get; set; } = "";
        public string InventoryDate { get; set; } = "";
        public string PreparedBy { get; set; } = "";
        public bool HasSticker { get; set; }
    }
}