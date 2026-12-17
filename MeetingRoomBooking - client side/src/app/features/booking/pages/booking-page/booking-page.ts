import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Booking, CreateBooking, Room } from '../../../../core/models/booking.models';
import { BookingApiService } from '../../../../core/data-access/booking-api.service';
import { RoomSelectorComponent } from '../../components/room-selector/room-selector.component';

@Component({
  selector: 'app-booking-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RoomSelectorComponent],
  templateUrl: './booking-page.html',
  styleUrl: './booking-page.css',
})
export class BookingPageComponent implements OnInit {
  private readonly api = inject(BookingApiService);
  readonly rooms = signal<Room[]>([]);
  readonly bookings = signal<Booking[]>([]);
  readonly selectedRoomId = signal<number | null>(null);
  readonly selectedDate = signal(this.today());
  readonly loadingRooms = signal(true);
  readonly loadingBookings = signal(false);
  readonly saving = signal(false);
  readonly cancelingId = signal<number | null>(null);
  readonly pageError = signal('');
  readonly formError = signal('');
  readonly successMessage = signal('');
  readonly selectedRoom = computed(() => this.rooms().find(r => r.id === this.selectedRoomId()) ?? null);

  readonly form = new FormGroup({
    title: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    bookedBy: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    startTime: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    endTime: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  });

  ngOnInit(): void {
    this.api.getRooms().subscribe({
      next: rooms => {
        this.rooms.set(rooms);
        this.loadingRooms.set(false);
        if (rooms.length) this.selectRoom(rooms[0].id);
      },
      error: error => {
        this.loadingRooms.set(false);
        this.pageError.set(this.readError(error));
      },
    });
  }

  selectRoom(roomId: number): void {
    this.selectedRoomId.set(roomId);
    this.loadBookings();
  }

  changeDate(date: string): void {
    if (!date) return;
    this.selectedDate.set(date);
    this.loadBookings();
  }

  loadBookings(): void {
    const roomId = this.selectedRoomId();
    if (roomId === null) return;
    this.loadingBookings.set(true);
    this.pageError.set('');
    this.api.getBookings(roomId, this.selectedDate()).subscribe({
      next: bookings => {
        this.bookings.set(bookings);
        this.loadingBookings.set(false);
      },
      error: error => {
        this.loadingBookings.set(false);
        this.pageError.set(this.readError(error));
      },
    });
  }

  submitBooking(): void {
    this.formError.set('');
    this.successMessage.set('');
    const roomId = this.selectedRoomId();
    if (roomId === null) return;
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.formError.set('Complete all required fields.');
      return;
    }

    const { title, bookedBy, startTime, endTime } = this.form.getRawValue();
    const start = new Date(`${this.selectedDate()}T${startTime}:00`);
    const end = new Date(`${this.selectedDate()}T${endTime}:00`);
    const today = new Date();
    today.setSeconds(0, 0);
    if (end <= start) return this.formError.set('End time must be later than start time.');
    if (start < today) return this.formError.set('A booking cannot be made in the past.');
    if (start.getHours() < 8 || end.getHours() > 20 || (end.getHours() === 20 && end.getMinutes() > 0))
      return this.formError.set('Bookings must be between 08:00 and 20:00.');
    if (end.getTime() - start.getTime() > 4 * 60 * 60 * 1000)
      return this.formError.set('A booking cannot be longer than 4 hours.');

    const request: CreateBooking = {
      roomId,
      title: title.trim(),
      bookedBy: bookedBy.trim(),
      startTime: `${this.selectedDate()}T${startTime}:00`,
      endTime: `${this.selectedDate()}T${endTime}:00`,
    };
    this.saving.set(true);
    this.api.createBooking(request).subscribe({
      next: response => {
        this.saving.set(false);
        this.successMessage.set(response.message || 'Booking created.');
        this.form.reset();
        this.loadBookings();
      },
      error: error => {
        this.saving.set(false);
        this.formError.set(this.readError(error));
        if (error.status === 409) this.loadBookings();
      },
    });
  }

  cancelBooking(booking: Booking): void {
    if (!window.confirm(`Cancel “${booking.title}”?`)) return;
    this.cancelingId.set(booking.id);
    this.pageError.set('');
    this.api.cancelBooking(booking.id).subscribe({
      next: response => {
        this.cancelingId.set(null);
        this.successMessage.set(response.message || 'Booking cancelled.');
        this.loadBookings();
      },
      error: error => {
        this.cancelingId.set(null);
        this.pageError.set(this.readError(error));
      },
    });
  }

  private readError(error: unknown): string {
    const httpError = error as HttpErrorResponse;
    const body = httpError.error;
    if (typeof body === 'string') return body;
    return body?.message ?? body?.Message ?? body?.title ?? `Request failed (${httpError.status || 'network error'}).`;
  }

  private today(): string {
    const now = new Date();
    return `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`;
  }
}
