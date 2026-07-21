import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize, Observable } from 'rxjs';
import { UserRole } from '../../../core/auth/auth.models';
import { AuthService } from '../../../core/auth/auth.service';
import { TicketPriorityLabelPipe } from '../../../shared/pipes/ticket-priority-label.pipe';
import { TicketStatusLabelPipe } from '../../../shared/pipes/ticket-status-label.pipe';
import { TicketApiService } from '../ticket-api.service';
import { TicketDetails, TicketStatus } from '../ticket.models';

@Component({
  selector: 'app-ticket-detail',
  imports: [DatePipe, RouterLink, TicketPriorityLabelPipe, TicketStatusLabelPipe],
  templateUrl: './ticket-detail.html',
  styleUrl: './ticket-detail.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TicketDetail implements OnInit {
  private readonly api = inject(TicketApiService);
  private readonly authService = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly actionRunning = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly loading = signal(true);
  protected readonly successMessage = signal<string | null>(null);
  protected readonly ticket = signal<TicketDetails | null>(null);

  private readonly id = this.route.snapshot.paramMap.get('id') ?? '';

  ngOnInit(): void {
    this.loadTicket();
  }

  protected canManage(): boolean {
    const role = this.authService.currentSession?.role;
    return role === UserRole.SupportAgent || role === UserRole.Administrator;
  }

  protected canDelete(): boolean {
    return this.authService.currentSession?.role === UserRole.Administrator;
  }

  protected nextStatuses(status: TicketStatus): TicketStatus[] {
    switch (status) {
      case TicketStatus.New:
        return [TicketStatus.InProgress];
      case TicketStatus.InProgress:
        return [TicketStatus.Resolved];
      case TicketStatus.Resolved:
        return [TicketStatus.InProgress, TicketStatus.Closed];
      default:
        return [];
    }
  }

  protected reload(): void {
    this.loadTicket();
  }

  protected changeStatus(status: TicketStatus): void {
    const current = this.ticket();

    if (current === null || this.actionRunning()) {
      return;
    }

    this.runAction(
      this.api.changeStatus(current.id, status, current.rowVersion),
      updated => {
        this.ticket.set(updated);
        this.successMessage.set('Ticket status updated.');
      }
    );
  }

  protected upload(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (file === undefined || this.actionRunning()) {
      return;
    }

    this.runAction(
      this.api.upload(this.id, file),
      result => this.successMessage.set(`${result.originalName} uploaded successfully.`)
    );
    input.value = '';
  }

  protected deleteTicket(): void {
    const current = this.ticket();

    if (current === null || !window.confirm(`Delete ${current.number}?`)) {
      return;
    }

    this.runAction(
      this.api.delete(current.id, current.rowVersion),
      () => void this.router.navigate(['/tickets'])
    );
  }

  private loadTicket(): void {
    this.loading.set(true);
    this.errorMessage.set(null);
    this.api.getById(this.id).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.loading.set(false))
    ).subscribe({
      next: ticket => this.ticket.set(ticket),
      error: () => this.errorMessage.set('Ticket could not be loaded.')
    });
  }

  private runAction<T>(request: Observable<T>, onSuccess: (value: T) => void): void {
    this.actionRunning.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);
    request.pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.actionRunning.set(false))
    ).subscribe({
      next: onSuccess,
      error: (error: unknown) => this.errorMessage.set(this.getErrorMessage(error))
    });
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse && error.status === 409) {
      return 'This ticket changed elsewhere. Reload before retrying.';
    }

    if (error instanceof HttpErrorResponse && error.status === 400) {
      return error.error?.detail ?? 'The request is invalid.';
    }

    return 'The operation failed.';
  }
}
