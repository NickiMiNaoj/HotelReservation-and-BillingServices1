using System;

namespace Model
{
    public class ReservationAddOn
    {
        public int AddOnID { get; set; }
        public int ReservationID { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = "Preset"; // Preset, Overstay, Damage
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount => Quantity * UnitPrice;
        public DateTime CreatedAt { get; set; }
    }
}
