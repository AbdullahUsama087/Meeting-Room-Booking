using MeetingRoomBooking.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Application.Interfaces
{
    public interface IBookingService
    {
        Task<IReadOnlyList<RoomDto>> GetRoomsAsync();
        Task<IReadOnlyList<BookingDto>> GetBookingsAsync(int roomId, DateOnly date);
        Task<BookingDto> CreateAsync(CreateBookingDto request);
        Task<bool> DeleteAsync(int id);
    }
}
