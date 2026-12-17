using MeetingRoomBooking.Application.Errors;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;
using System.Text.Json;

namespace MeetingRoomBooking.API.Middlewares
{
    public sealed class ApiResponseMiddleware(RequestDelegate next, ILogger<ApiResponseMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
                if (context.Response.StatusCode == StatusCodes.Status404NotFound && !context.Response.HasStarted)
                {
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(JsonSerializer.Serialize(new ApiResponse(404)), context.RequestAborted);
                }
            }
            catch (Exception exception) when (!context.Response.HasStarted)
            {
                var (status, message) = exception switch
                {
                    BookingConflictException => (StatusCodes.Status409Conflict, exception.Message),
                    BookingValidationException => (StatusCodes.Status400BadRequest, exception.Message),
                    _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
                };

                if (status == StatusCodes.Status500InternalServerError)
                    logger.LogError(exception, "Unhandled API error for {Path}", context.Request.Path);

                context.Response.Clear();
                context.Response.StatusCode = status;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new ApiResponse(status, message)), context.RequestAborted);
            }
        }
    }

}
