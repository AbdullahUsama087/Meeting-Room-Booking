using MeetingRoomBooking.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MeetingRoomBooking.Infrastructure
{
    public class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
    {
        public DbSet<Room> Rooms => Set<Room>(); 
        public DbSet<Booking> Bookings => Set<Booking>();
        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Room>().HasData(
                new Room { Id = 1, Name = "Atlas", Capacity = 4, Floor = 1 },
                new Room { Id = 2, Name = "Nile", Capacity = 6, Floor = 2 },
                new Room { Id = 3, Name = "Cedar", Capacity = 8, Floor = 2 },
                new Room { Id = 4, Name = "Pyramid", Capacity = 12, Floor = 3 },
                new Room { Id = 5, Name = "Oasis", Capacity = 10, Floor = 1 });

            b.Entity<Booking>().HasIndex(x => new { x.RoomId, x.StartTime, x.EndTime });
        }
    }
}
