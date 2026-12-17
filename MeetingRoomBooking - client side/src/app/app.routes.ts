import { Routes } from '@angular/router';
import { BookingPageComponent } from './features/booking/pages/booking-page/booking-page';

export const routes: Routes = [
  { path: '', component: BookingPageComponent },
  { path: '**', redirectTo: '' },
];
