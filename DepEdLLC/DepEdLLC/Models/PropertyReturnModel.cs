namespace DepEdLLC.Models
{
    public class PropertyReturnModel
    {
        public int Id { get; set; }

        public string? EmployeeName { get; set; }
        public string? Office { get; set; }
        public string? Contact { get; set; }
        public string? Purpose { get; set; }
        public string? Status { get; set; }

        // 🔥 ADD THIS (SIGNATURE / APPROVAL)
        public string? ReceivedBy { get; set; }
        public DateTime? ReceivedDate { get; set; }

        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public List<PropertyReturnItem> Items { get; set; } = new();
    }

    public class PropertyReturnItem
    {
        public string? EquipmentType { get; set; }
        public string? Description { get; set; }
        public int Qty { get; set; }
        public string? Unit { get; set; }
        public decimal UnitCost { get; set; }
        public string? ICSNumber { get; set; }
    }
}