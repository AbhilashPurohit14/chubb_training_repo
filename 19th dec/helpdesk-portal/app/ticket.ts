import { Injectable, signal } from '@angular/core';
import { of } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class Ticket {
  tickets = signal([
    { id: 101, title: 'Laptop not working', priority: 'High', status: 'Resolved' },
    { id: 102, title: 'VPN connection failed', priority: 'High', status: 'Resolved' },
    { id: 103, title: 'Password reset', priority: 'Low', status: 'Resolved' },
    { id: 104, title: 'Printer not responding', priority: 'Medium', status: 'Open' },
    { id: 105, title: 'Software installation', priority: 'Low', status: 'Resolved' },
    { id: 106, title: 'Email access issue', priority: 'Medium', status: 'Open' },
  ]);

  getTicket(id: number) {
    return of(this.tickets().find((t) => t.id === id));
  }
  resolve(id: number){
    this.tickets.update((list) =>
      list.map((t) => (t.id === id ? { ...t, status: 'Resolved' } : t)),
    );
  }
  total(){
    return this.tickets().length;
  }
  open(){
    return this.tickets().filter((t) => t.status === 'Open').length;
  }
  resolved(){
    return this.tickets().filter((t) => t.status === 'Resolved').length;
  }
}