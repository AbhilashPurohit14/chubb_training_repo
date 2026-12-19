import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Ticket } from '../ticket';

@Component({
  selector: 'app-tickets',
  imports: [RouterLink],
  templateUrl: './tickets.html',
  styleUrl: './tickets.css',
})
export class Tickets {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private ticketService = inject(Ticket);
  params = toSignal(this.route.queryParamMap);
  priority = computed(() => this.params()?.get('priority') ?? 'All');
  filtered = computed(() =>
    this.ticketService
      .tickets()
      .filter((t) => this.priority() === 'All' || t.priority === this.priority()),
  );
  changePriority(event: Event) {
    const value = (event.target as HTMLSelectElement).value;
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { priority: value === 'All' ? null : value },
    });
  }
}