using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Application.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; init; }
        public string Message { get; init; }
        public object? Data { get; init; }

        public ApiResponse(int statusCode, string? message = null, object? data = null)
        {
            StatusCode = statusCode;
            Message = message ?? DefaultMessage(statusCode);
            Data = data;
        }

        private static string DefaultMessage(int statusCode) => statusCode switch
        {
            200 => "Request completed successfully.",
            201 => "Resource created successfully.",
            204 => "Request completed successfully.",
            400 => "The request is invalid.",
            404 => "Resource was not found.",
            409 => "The request conflicts with the current resource state.",
            500 => "An unexpected error occurred.",
            _ => "Request completed."
        };
    }
}
