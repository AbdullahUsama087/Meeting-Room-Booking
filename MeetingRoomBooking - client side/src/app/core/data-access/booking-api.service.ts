import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse, Booking, CreateBooking, Room } from '../models/booking.models';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BookingApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiBaseUrl;

  getRooms(): Observable<Room[]> {
    return this.http.get<Room[]>(`${this.apiUrl}/rooms`);
  }

  getBookings(roomId: number, date: string): Observable<Booking[]> {
    return this.http.get<Booking[]>(`${this.apiUrl}/rooms/${roomId}/bookings`, { params: { date } });
  }

  createBooking(request: CreateBooking): Observable<ApiResponse<Booking>> {
    return this.http.post<ApiResponse<Booking>>(`${this.apiUrl}/bookings`, request);
  }

  cancelBooking(id: number): Observable<ApiResponse> {
    return this.http.delete<ApiResponse>(`${this.apiUrl}/bookings/${id}`);
  }
}
