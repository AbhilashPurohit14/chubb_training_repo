import { Component, inject } from '@angular/core';
import { Ticket } from '../ticket';

@Component({
  selector: 'app-summary',
  templateUrl: './summary.html',
  styleUrl: './summary.css',
})
export class Summary {
  ticketService = inject(Ticket);
}