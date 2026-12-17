# Meeting Room Booking

Full-stack room booking application using ASP.NET Core Web API, EF Core with SQLite, and Angular 20.

## Repository structure

- `Backend/MeetingRoomBooking.API`: ASP.NET Core API, Swagger, CORS, and error handling
- `Backend/MeetingRoomBooking.Application`: booking workflows, DTOs, validation, and interfaces
- `Backend/MeetingRoomBooking.Domain`: room and booking entities
- `Backend/MeetingRoomBooking.Infrastructure`: EF Core, SQLite, repositories, Unit of Work, and migrations
- `Frontend`: Angular application

## Run the backend

Open `Backend/MeetingRoomBooking.slnx` in Visual Studio, set `MeetingRoomBooking.API` as the startup project, and run the `https` profile. It listens at `https://localhost:7150`; Swagger opens at `/swagger`.

The API applies EF Core migrations on startup and creates the local SQLite database. CORS allows `http://localhost:4200`.

## Run the frontend

From a terminal:

```bash
cd Frontend
npm ci
npm start
```

Open `http://localhost:4200`. The API URL is configured in `Frontend/src/environments/environment.ts`.

## Features

- Browse rooms by name, capacity, and floor
- View a room's bookings for a selected day
- Create bookings with client and server validation
- Cancel bookings after confirmation
- Loading, success, conflict, and error feedback
- Consistent API responses for errors and booking actions

## Assumptions

- Booking times use the API server's local time.
- Seeded rooms are sufficient; room management is out of scope.
- Employees enter a name or email; authentication is out of scope.
