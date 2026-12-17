using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Domain.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public Room? Room { get; set; }
        public string Title { get; set; } = "";
        public string BookedBy { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
