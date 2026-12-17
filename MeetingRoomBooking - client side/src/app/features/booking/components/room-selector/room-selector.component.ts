import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Room } from '../../../../core/models/booking.models';

@Component({
  selector: 'app-room-selector',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './room-selector.component.html',
  styleUrl: './room-selector.component.css',
})
export class RoomSelectorComponent {
  @Input({ required: true }) rooms: Room[] = [];
  @Input() selectedRoomId: number | null = null;
  @Input() loading = false;
  @Output() roomSelected = new EventEmitter<number>();
}
