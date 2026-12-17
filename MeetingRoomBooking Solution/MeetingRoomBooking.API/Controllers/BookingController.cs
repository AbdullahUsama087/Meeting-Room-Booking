using MeetingRoomBooking.Application.DTOs;
using MeetingRoomBooking.Application.Errors;
using MeetingRoomBooking.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }


        [HttpGet("rooms")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<ActionResult<IReadOnlyList<RoomDto>>> GetAllRooms()
        {
            var rooms = await _bookingService.GetRoomsAsync();

            return Ok(rooms);
        }


        [HttpGet("rooms/{id:int}/bookings")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetAllBookings(int id, [FromQuery] DateOnly date)
        {
            if (date == default)
                return BadRequest(new ApiResponse(400, "A valid date query parameter is required."));

            var bookings = await _bookingService.GetBookingsAsync(id, date);

            return Ok(bookings);
        }



        [HttpPost("bookings")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        public async Task<ActionResult<ApiResponse>> CreateBooking([FromBody] CreateBookingDto request)
        {
            var booking = await _bookingService.CreateAsync(request);


            return Ok(new ApiResponse(200, "Booking Created Successfully", booking));
        }


        [HttpDelete("bookings/{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<ActionResult<ApiResponse>> Delete(int id)
        {
            return await _bookingService.DeleteAsync(id)
                   ? Ok(new ApiResponse(200, "Booking cancelled successfully."))
                   : NotFound(new ApiResponse(404, "Booking was not found."));
        }


    }
}
