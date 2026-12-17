export interface Room {
  id: number;
  name: string;
  capacity: number;
  floor: number;
}

export interface Booking {
  id: number;
  roomId: number;
  title: string;
  bookedBy: string;
  startTime: string;
  endTime: string;
  createdAt: string;
}

export interface CreateBooking {
  roomId: number;
  title: string;
  bookedBy: string;
  startTime: string;
  endTime: string;
}

export interface ApiResponse<T = unknown> {
  statusCode: number;
  message: string;
  data: T;
}
