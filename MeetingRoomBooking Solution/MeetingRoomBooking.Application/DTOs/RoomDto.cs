using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Application.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public int Floor { get; set; }
    }
}
