using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BusinessLogic.Repository;
using Microsoft.Data.SqlClient;
using Model;

namespace BusinessLogic.Controller
{
    public class HotelOperationsController
    {
        private readonly HotelOperationsRepository _repo = new HotelOperationsRepository();
        private static readonly Regex Ref16Regex = new Regex(@"^\d{16}$", RegexOptions.Compiled);

        public DashboardSummary GetDashboardSummary()
        {
            UserSession.RequireRole("Admin");
            return _repo.GetDashboardSummary();
        }

        public List<Room> GetRoomsForAvailability(DateTime checkIn, DateTime checkOut, string? roomType = null, string? statusFilter = null)
        {
            UserSession.RequireAuthenticated();
            var rooms = _repo.GetRoomsForAvailability(checkIn, checkOut, roomType);
            if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All Statuses")
            {
                rooms = rooms.FindAll(r => r.LiveStatus.Equals(statusFilter, StringComparison.OrdinalIgnoreCase));
            }
            return rooms;
        }

        public RoomBookingInfo? GetRoomBookingDetails(int roomId, DateTime checkIn, DateTime checkOut)
        {
            UserSession.RequireAuthenticated();
            return _repo.GetRoomBookingDetails(roomId, checkIn, checkOut);
        }

        public string GetNextRoomNumberForFloor(int floor)
        {
            UserSession.RequireRole("Admin");
            return _repo.GetNextRoomNumberForFloor(floor);
        }

        public bool SaveRoom(Room room, bool isEdit, out string message)
        {
            UserSession.RequireRole("Admin");
            if (string.IsNullOrWhiteSpace(room.RoomNumber))
            {
                message = "Room Number is required.";
                return false;
            }
            if (room.NightlyRate < 100m)
            {
                message = "Nightly Rate must be at least ₱100.00.";
                return false;
            }
            try
            {
                _repo.SaveRoom(room, isEdit);
                message = isEdit
                    ? $"Room {room.RoomNumber} updated ({room.QueenBedLabel}, Max {room.MaxCapacity})."
                    : $"Room {room.RoomNumber} added ({room.QueenBedLabel}, Max {room.MaxCapacity})!";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public bool UpdateRoomStatus(int roomId, string newStatus, DateTime checkIn, DateTime checkOut, out string message)
        {
            UserSession.RequireRole("Admin", "Front Desk");

            if (UserSession.IsFrontDesk && newStatus != "Available" && newStatus != "Under Maintenance")
            {
                message = "Front Desk can only toggle rooms between Available and Under Maintenance.";
                return false;
            }

            if (_repo.GetRoomBookingDetails(roomId, checkIn, checkOut) != null)
            {
                message = "Status cannot be changed while the room has an active booking or stay.";
                return false;
            }

            try
            {
                _repo.UpdateRoomStatus(roomId, newStatus);
                message = $"Room status updated to {newStatus}.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public List<Reservation> GetReservations(string? statusFilter = null, string? searchQuery = null)
        {
            UserSession.RequireAuthenticated();
            return _repo.GetReservations(statusFilter, searchQuery);
        }

        public bool CreateReservationWithDeposit(
            int guestId,
            List<int> roomIds,
            DateTime checkInDate,
            DateTime checkOutDate,
            int maxPaxCount,
            int discountRate,
            string discountLabel,
            string paymentMethod,
            string? referenceNumber,
            decimal amountApplied,
            decimal amountTendered,
            decimal minDeposit50,
            decimal netTotal,
            out int newReservationId,
            out string message)
        {
            newReservationId = 0;
            UserSession.RequireRole("Front Desk");

            if (guestId <= 0)
            {
                message = "Please select an active guest first.";
                return false;
            }
            if (roomIds == null || roomIds.Count == 0)
            {
                message = "At least one room must be selected.";
                return false;
            }
            if (checkInDate.Date < DateTime.Today)
            {
                message = "Check-In date cannot be earlier than today.";
                return false;
            }
            if (checkOutDate.Date <= checkInDate.Date)
            {
                message = "Check-Out date must be at least 1 day after Check-In.";
                return false;
            }
            if (amountApplied < minDeposit50 || amountApplied > netTotal)
            {
                message = $"Amount applied must be between 50% deposit (₱{minDeposit50:N2}) and Net Total (₱{netTotal:N2}).";
                return false;
            }

            if (paymentMethod == "Cash")
            {
                if (amountTendered < amountApplied)
                {
                    message = $"Cash tendered must be at least ₱{amountApplied:N2}.";
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(referenceNumber) || !Ref16Regex.IsMatch(referenceNumber.Trim()))
                {
                    message = "Please enter a valid 16-digit Reference Number.";
                    return false;
                }
                amountTendered = amountApplied;
            }

            try
            {
                newReservationId = _repo.CreateReservationWithDeposit(
                    guestId, roomIds, checkInDate, checkOutDate, maxPaxCount,
                    discountRate, discountLabel, paymentMethod, referenceNumber,
                    amountApplied, amountTendered, UserSession.CurrentEmployeeId);
                message = $"Reservation #{newReservationId} confirmed.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public bool CancelReservation(int reservationId, out string message)
        {
            UserSession.RequireRole("Front Desk");
            try
            {
                _repo.CancelReservation(reservationId);
                message = $"Reservation #{reservationId} has been marked as Cancelled. 50% deposit forfeited and rooms released.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public bool CompleteCheckIn(
            Reservation res,
            string keyCardNo,
            bool idVerified,
            bool keyIssued,
            string? paymentMethod,
            string? referenceNumber,
            decimal amountApplied,
            decimal amountTendered,
            out string message)
        {
            UserSession.RequireRole("Front Desk");

            if (!idVerified || !keyIssued)
            {
                message = "Please verify Guest ID and Key Card issuance first.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(keyCardNo))
            {
                message = "Key Card Number is required.";
                return false;
            }
            if (res.CheckInDate.Date > DateTime.Today)
            {
                message = $"Cannot check in before the scheduled check-in date ({res.CheckInDate:MMM dd, yyyy}).";
                return false;
            }

            if (amountApplied > 0)
            {
                if (paymentMethod == "Cash")
                {
                    if (amountTendered < amountApplied)
                    {
                        message = $"Cash tendered must be at least ₱{amountApplied:N2}.";
                        return false;
                    }
                }
                else if (string.IsNullOrWhiteSpace(referenceNumber) || !Ref16Regex.IsMatch(referenceNumber.Trim()))
                {
                    message = "Please enter a valid 16-digit Reference Number.";
                    return false;
                }
                else
                {
                    amountTendered = amountApplied;
                }
            }

            try
            {
                _repo.CompleteCheckIn(res.ReservationID, keyCardNo, paymentMethod, referenceNumber, amountApplied, amountTendered, UserSession.CurrentEmployeeId);
                message = "Guest checked in! Room status is now Occupied.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public List<ReservationAddOn> GetAddOns(int reservationId)
        {
            UserSession.RequireAuthenticated();
            return _repo.GetAddOns(reservationId);
        }

        public bool AddStayAddOn(int reservationId, string itemName, string category, int quantity, decimal unitPrice, out string message)
        {
            UserSession.RequireRole("Front Desk");
            if (quantity < 1)
            {
                message = "Quantity must be at least 1.";
                return false;
            }
            if (unitPrice < 0)
            {
                message = "Unit price cannot be negative.";
                return false;
            }
            try
            {
                _repo.AddStayAddOn(reservationId, itemName, category, quantity, unitPrice);
                message = $"Added {itemName} (₱{quantity * unitPrice:N2}) to bill.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public void RemoveStayAddOn(int addOnId, int reservationId)
        {
            UserSession.RequireRole("Front Desk");
            _repo.RemoveStayAddOn(addOnId, reservationId);
        }

        public void ConfirmAddOnsReviewed(int reservationId)
        {
            UserSession.RequireRole("Front Desk");
            _repo.ConfirmAddOnsReviewed(reservationId);
        }

        public bool SettleAndCheckOut(
            int reservationId,
            decimal balanceDue,
            string? paymentMethod,
            string? referenceNumber,
            decimal amountTendered,
            bool completeStay,
            out string message)
        {
            UserSession.RequireRole("Front Desk");

            decimal amountApplied = balanceDue > 0 ? balanceDue : 0m;
            if (amountApplied > 0)
            {
                if (paymentMethod == "Cash")
                {
                    if (amountTendered < amountApplied)
                    {
                        message = $"Cash tendered must be at least ₱{amountApplied:N2}.";
                        return false;
                    }
                }
                else if (string.IsNullOrWhiteSpace(referenceNumber) || !Ref16Regex.IsMatch(referenceNumber.Trim()))
                {
                    message = "Please enter a valid 16-digit Reference Number.";
                    return false;
                }
                else
                {
                    amountTendered = amountApplied;
                }
            }

            try
            {
                _repo.SettleAndCheckOut(
                    reservationId, paymentMethod, referenceNumber,
                    amountApplied, amountTendered, UserSession.CurrentEmployeeId, completeStay);
                message = completeStay
                    ? "Check-Out completed! Room(s) automatically set to Needs Housekeeping."
                    : "Billing verified and settled.";
                return true;
            }
            catch (SqlException ex)
            {
                message = ex.Message;
                return false;
            }
        }
    }
}
