import { Routes } from '@angular/router';
import { UserRole } from '../../core/auth/auth.models';
import { roleGuard } from '../../core/auth/role.guard';

export const TICKET_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./list/ticket-list').then(component => component.TicketList)
  },
  {
    path: 'new',
    loadComponent: () => import('./form/ticket-form').then(component => component.TicketForm)
  },
  {
    path: ':id/edit',
    canActivate: [roleGuard],
    data: { roles: [UserRole.SupportAgent, UserRole.Administrator] },
    loadComponent: () => import('./form/ticket-form').then(component => component.TicketForm)
  },
  {
    path: ':id',
    loadComponent: () => import('./detail/ticket-detail').then(component => component.TicketDetail)
  }
];
