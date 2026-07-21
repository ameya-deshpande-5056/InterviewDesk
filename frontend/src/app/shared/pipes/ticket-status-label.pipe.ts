import { Pipe, PipeTransform } from '@angular/core';
import { TicketStatus } from '../../features/tickets/ticket.models';

@Pipe({ name: 'ticketStatusLabel' })
export class TicketStatusLabelPipe implements PipeTransform {
  transform(value: TicketStatus): string {
    switch (value) {
      case TicketStatus.New: return 'New';
      case TicketStatus.InProgress: return 'In progress';
      case TicketStatus.Resolved: return 'Resolved';
      case TicketStatus.Closed: return 'Closed';
      default: return 'Unknown';
    }
  }
}
