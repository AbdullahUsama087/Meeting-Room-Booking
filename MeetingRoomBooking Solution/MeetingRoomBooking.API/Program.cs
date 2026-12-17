
using MeetingRoomBooking.API.Middlewares;
using MeetingRoomBooking.Application.Errors;
using MeetingRoomBooking.Application.Interfaces;
using MeetingRoomBooking.Application.Services;
using MeetingRoomBooking.Infrastructure;
using MeetingRoomBooking.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace MeetingRoomBooking.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(new ApiResponse(
                    StatusCodes.Status400BadRequest,
                    "The request is invalid.",
                    context.ModelState.Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray())));
            });

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
                {
                    Title = "Meeting Room Booking API",
                    Version = "v1",
                    Description = "Browse meeting rooms, check daily availability, and create or cancel bookings. Times use the server's local time."
                });
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath)) options.IncludeXmlComments(xmlPath);
            });

            builder.Services.AddCors(options => options.AddPolicy("Angular", policy => policy
                .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"])
                .AllowAnyHeader().AllowAnyMethod()));

            builder.Services.AddDbContext<BookingDbContext>(options => options.UseSqlite(
                builder.Configuration.GetConnectionString("Default") ?? "Data Source=bookings.db"));

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddScoped<IBookingService, BookingService>();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
                db.Database.Migrate();
            }
            app.UseSwagger();
            app.UseMiddleware<ApiResponseMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Meeting Room Booking API v1");
                    options.RoutePrefix = "swagger";
                    options.DocumentTitle = "Meeting Room Booking API";
                });
            }

            app.UseCors("Angular");

            app.MapControllers();

            app.Run();

        }
    }
}
