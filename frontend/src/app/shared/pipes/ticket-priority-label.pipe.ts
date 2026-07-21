import { Pipe, PipeTransform } from '@angular/core';
import { TicketPriority } from '../../features/tickets/ticket.models';

@Pipe({ name: 'ticketPriorityLabel' })
export class TicketPriorityLabelPipe implements PipeTransform {
  transform(value: TicketPriority): string {
    switch (value) {
      case TicketPriority.Low: return 'Low';
      case TicketPriority.Medium: return 'Medium';
      case TicketPriority.High: return 'High';
      case TicketPriority.Critical: return 'Critical';
      default: return 'Unknown';
    }
  }
}
