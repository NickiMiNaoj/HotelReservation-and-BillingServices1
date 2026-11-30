using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BusinessLogic.Repository;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Controller
{
    public class GuestController
    {
        private readonly GuestRepository _repository = new GuestRepository();

        private static readonly Regex LettersOnlyRegex = new Regex(@"^[A-Za-z\s\-']+$", RegexOptions.Compiled);
        private static readonly Regex Digits7To11Regex = new Regex(@"^\d{7,11}$", RegexOptions.Compiled);
        private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public List<Guest> GetAllGuests(bool includeDeleted = false, string? searchQuery = null)
        {
            UserSession.RequireAuthenticated();
            bool allowDeleted = includeDeleted && UserSession.IsAdmin;
            return _repository.GetAll(allowDeleted, searchQuery);
        }

        public bool AddGuest(Guest guest, out string message)
        {
            UserSession.RequireRole("Admin", "Front Desk");
            string? error = ValidateGuest(guest);
            if (error != null)
            {
                message = error;
                return false;
            }

            try
            {
                guest.GuestID = _repository.Insert(guest);
                message = $"Guest {guest.FullName} registered successfully.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public bool UpdateGuest(Guest guest, out string message)
        {
            UserSession.RequireRole("Admin", "Front Desk");
            if (guest.GuestID <= 0)
            {
                message = "Select an active guest to update.";
                return false;
            }

            string? error = ValidateGuest(guest);
            if (error != null)
            {
                message = error;
                return false;
            }

            try
            {
                _repository.Update(guest);
                message = $"Guest #{guest.GuestID} ({guest.FullName}) updated.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public bool SoftDeleteGuest(int guestId, out string message)
        {
            UserSession.RequireRole("Admin", "Front Desk");
            if (guestId <= 0)
            {
                message = "Select an active guest to soft-delete.";
                return false;
            }

            try
            {
                _repository.SoftDelete(guestId, UserSession.CurrentRole);
                message = $"Guest #{guestId} permanently soft-deleted. Hidden from Front Desk.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public static int CalculateAge(DateTime dob, DateTime referenceDate)
        {
            int age = referenceDate.Year - dob.Year;
            if (dob.Date > referenceDate.Date.AddYears(-age))
                age--;
            return age;
        }

        private static string? ValidateGuest(Guest guest)
        {
            if (string.IsNullOrWhiteSpace(guest.FirstName) || !LettersOnlyRegex.IsMatch(guest.FirstName.Trim()))
                return "First Name is required and must contain letters only.";

            if (string.IsNullOrWhiteSpace(guest.LastName) || !LettersOnlyRegex.IsMatch(guest.LastName.Trim()))
                return "Last Name is required and must contain letters only.";

            if (!guest.DateOfBirth.HasValue)
                return "Date of Birth is required (guest must be 18 years old or above).";

            if (CalculateAge(guest.DateOfBirth.Value, DateTime.Today) < 18)
                return "Only guests aged 18 years old and above can book or register.";

            if (string.IsNullOrWhiteSpace(guest.ContactNumber) || !Digits7To11Regex.IsMatch(guest.ContactNumber.Trim()))
                return "Contact Number must be numeric and 7 to 11 digits long.";

            if (string.IsNullOrWhiteSpace(guest.EmailAddress) || !EmailRegex.IsMatch(guest.EmailAddress.Trim()))
                return "A valid Email Address is required.";

            if (string.IsNullOrWhiteSpace(guest.IDType))
                return "ID Type is required.";

            string idNum = guest.IDNumber?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(idNum) || idNum.Equals("WALK-IN", StringComparison.OrdinalIgnoreCase))
                return "A valid government ID Number is required (placeholder 'WALK-IN' is not allowed).";

            if (string.IsNullOrWhiteSpace(guest.Address))
                return "Address is required.";

            return null;
        }
    }
}
