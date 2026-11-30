using System;

namespace Model
{
    public class Room
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int Floor { get; set; }
        public string RoomType { get; set; } = string.Empty;
        public decimal NightlyRate { get; set; }
        public int MaxCapacity { get; set; }
        public string BedType { get; set; } = "1 Bed"; // 1 Bed, 2 Beds, 3 Beds (max 3 beds)
        public string Status { get; set; } = "Available"; // Available, Occupied, Needs Housekeeping, Under Maintenance
        public string Description { get; set; } = string.Empty;
        public string Amenities { get; set; } = string.Empty; // comma-separated, e.g. "Wi-Fi, Safe"
        public string LiveStatus { get; set; } = "Available";

        public int BedCount => BedType.StartsWith("3") ? 3 : BedType.StartsWith("2") ? 2 : 1;
        public string QueenBedLabel => BedCount == 1 ? "1 Queen Bed" : $"{BedCount} Queen Beds";
    }

    public class RoomBookingInfo
    {
        public int ReservationID { get; set; }
        public int GuestID { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumAdults { get; set; }
        public int NumChildren { get; set; }
        public string OccupancyState { get; set; } = string.Empty; // "Occupied" or "Booked / Reserved"
        public string ReservationStatus { get; set; } = string.Empty; // "Pending", "Confirmed", "CheckedIn", etc.
        public string SpecialRequests { get; set; } = string.Empty;
    }
}