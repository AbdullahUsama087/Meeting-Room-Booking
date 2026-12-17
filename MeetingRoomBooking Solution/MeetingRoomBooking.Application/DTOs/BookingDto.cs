using MeetingRoomBooking.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Application.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public string Title { get; set; } = "";
        public string BookedBy { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime CreatedAt { get; set; }
    }


    public class CreateBookingDto
        {
        public int RoomId { get; set; }
        public string Title { get; set; } = "";
        public string BookedBy { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

    }

}
