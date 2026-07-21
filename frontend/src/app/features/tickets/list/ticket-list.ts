import { AsyncPipe, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TicketPriorityLabelPipe } from '../../../shared/pipes/ticket-priority-label.pipe';
import { TicketStatusLabelPipe } from '../../../shared/pipes/ticket-status-label.pipe';
import { TicketStatus } from '../ticket.models';
import { TicketListStore } from '../ticket-list.store';

@Component({
  selector: 'app-ticket-list',
  imports: [
    AsyncPipe,
    DatePipe,
    ReactiveFormsModule,
    RouterLink,
    TicketPriorityLabelPipe,
    TicketStatusLabelPipe
  ],
  providers: [TicketListStore],
  templateUrl: './ticket-list.html',
  styleUrl: './ticket-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TicketList implements OnInit {
  private readonly destroyRef = inject(DestroyRef);
  protected readonly store = inject(TicketListStore);

  protected readonly statusControl = new FormControl<TicketStatus | null>(null);
  protected readonly statuses = [
    TicketStatus.New,
    TicketStatus.InProgress,
    TicketStatus.Resolved,
    TicketStatus.Closed
  ];

  ngOnInit(): void {
    this.statusControl.valueChanges.pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(status => this.store.setStatus(status));
  }
}
