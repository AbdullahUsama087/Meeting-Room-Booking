using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Domain.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Capacity { get; set; }
        public int Floor { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
