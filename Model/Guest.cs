using System;

namespace Model
{
    public class Guest
    {
        public int GuestID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string ContactNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string Nationality { get; set; } = "Filipino";
        public string IDType { get; set; } = "National ID";
        public string IDNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string GuestPreferences { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string DeletedBy { get; set; } = string.Empty;
        public string ReservationsSummary { get; set; } = "No stays yet";

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
