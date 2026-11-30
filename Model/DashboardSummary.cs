namespace Model
{
    public class DashboardSummary
    {
        public int TotalRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OtherStatusRooms { get; set; }
        public int ReservedBookings { get; set; }
        public int ReservedRooms { get; set; }
        public decimal RevenueToday { get; set; }
        public int ActiveGuests { get; set; }
        public int TodaysCheckIns { get; set; }
        public int TodaysCheckOuts { get; set; }

        public int OccupancyPercentage => TotalRooms > 0 ? (int)Math.Round(OccupiedRooms * 100.0 / TotalRooms) : 0;
    }
}
