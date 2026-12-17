using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Application.Errors
{
    public class BookingValidationException(string message) : Exception(message);
    public class BookingConflictException(string message) : Exception(message);

}
