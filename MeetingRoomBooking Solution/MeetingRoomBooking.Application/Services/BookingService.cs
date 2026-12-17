using MeetingRoomBooking.Application.DTOs;
using MeetingRoomBooking.Application.Errors;
using MeetingRoomBooking.Application.Interfaces;
using MeetingRoomBooking.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<IReadOnlyList<RoomDto>> GetRoomsAsync()
        {
            var roomsRepository = _unitOfWork.Repository<Room>();

            var allRooms = await roomsRepository.GetAllAsync();

            return allRooms.OrderBy(r => r.Id).Select(r => new RoomDto
            {
                Id = r.Id,
                Name = r.Name,
                Capacity = r.Capacity,
                Floor = r.Floor
            }).ToList();
        }


        public async Task<IReadOnlyList<BookingDto>> GetBookingsAsync(int roomId, DateOnly date)
        {
            var start = date.ToDateTime(TimeOnly.MinValue);

            var bookingsRepository = _unitOfWork.Repository<Booking>();

            var allBookings = await bookingsRepository.FindAsync(b => b.RoomId == roomId && b.StartTime >= start && b.StartTime < start.AddDays(1));

            return allBookings.OrderBy(b => b.StartTime).Select(b => new BookingDto
            {
                Id = b.Id,
                RoomId = b.RoomId,
                Title = b.Title,
                BookedBy = b.BookedBy,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                CreatedAt = b.CreatedAt
            }).ToList();
        }


        public async Task<BookingDto> CreateAsync(CreateBookingDto bookingDto)
        {
            if (string.IsNullOrWhiteSpace(bookingDto.Title) || string.IsNullOrWhiteSpace(bookingDto.BookedBy))
                throw new BookingValidationException("Title and BookedBy are required.");


            var start = bookingDto.StartTime;

            var end = bookingDto.EndTime;

            if (start == default || end <= start) throw new BookingValidationException("End time must be after start time.");

            if (start < DateTime.Now) throw new BookingValidationException("A booking cannot be made in the past.");

            if (start.Date != end.Date) throw new BookingValidationException("A booking must start and end on the same day.");

            if (start.TimeOfDay < TimeSpan.FromHours(8) || end.TimeOfDay > TimeSpan.FromHours(20))
                throw new BookingValidationException("Bookings must be between 08:00 and 20:00.");

            if (end - start > TimeSpan.FromHours(4)) throw new BookingValidationException("A booking cannot be longer than 4 hours.");

            var selectedRooms = _unitOfWork.Repository<Room>();

            if (await selectedRooms.GetByIdAsync(bookingDto.RoomId) is null) throw new BookingValidationException("Room was not found.");

            var selectedBookings = _unitOfWork.Repository<Booking>();

            if ((await selectedBookings.FindAsync(b => b.RoomId == bookingDto.RoomId && b.StartTime < end && b.EndTime > start)).Count > 0)
                throw new BookingConflictException("This room is already booked during the selected time.");

            var booking = new Booking
            {
                RoomId = bookingDto.RoomId,
                Title = bookingDto.Title.Trim(),
                BookedBy = bookingDto.BookedBy.Trim(),
                StartTime = start,
                EndTime = end,
                CreatedAt = DateTime.Now
            };
            await selectedBookings.Add(booking);
            await _unitOfWork.Complete();

            return new BookingDto
            {
                Id = booking.Id,
                RoomId = booking.RoomId,
                Title = booking.Title,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                BookedBy = booking.BookedBy,
                CreatedAt = booking.CreatedAt
            };
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var bookingsRepository = _unitOfWork.Repository<Booking>();

            var booking = await bookingsRepository.GetByIdAsync(id);

            if (booking is null)
                return false;

            bookingsRepository.Delete(booking);

            await _unitOfWork.Complete();

            return true;
        }
    }
}
