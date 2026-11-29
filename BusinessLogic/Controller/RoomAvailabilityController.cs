using System;
using System.Data;
using BusinessLogic.Repository;

namespace BusinessLogic.Controller
{
    public class RoomAvailabilityController
    {
        private readonly RoomAvailabilityRepository repository;

        public RoomAvailabilityController()
        {
            repository = new RoomAvailabilityRepository();
        }

        public DataTable GetRoomTypes()
        {
            return repository.GetRoomTypes();
        }

        public DataTable SearchRooms(
            DateTime checkIn,
            DateTime checkOut,
            string roomType,
            string statusFilter = "Available")
        {
            try
            {
                if (checkOut < checkIn)
                    throw new Exception("Check-Out date/time cannot be earlier than Check-In.");

                return repository.SearchRoomsByStatus(checkIn, checkOut, roomType, statusFilter);
            }
            catch (Exception ex)
            {
                throw new Exception("Room availability controller failed: " + ex.Message);
            }
        }
    }
}