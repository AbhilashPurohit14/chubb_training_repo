import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { Ticket } from './ticket';

export const ticketResolver: ResolveFn<any> = (route) => {
  const id = Number(route.paramMap.get('id'));
  return inject(Ticket).getTicket(id);
};