import { inject, Injectable } from '@angular/core';
import { BehaviorSubject, catchError, combineLatest, map, of, shareReplay, startWith, Subject, switchMap } from 'rxjs';
import { TicketApiService } from './ticket-api.service';
import { PagedResult, TicketListItem, TicketStatus } from './ticket.models';

interface TicketQuery {
  pageNumber: number;
  pageSize: number;
  status: TicketStatus | null;
}

export interface TicketListState {
  loading: boolean;
  page: PagedResult<TicketListItem> | null;
  error: string | null;
}

@Injectable()
export class TicketListStore {
  private readonly api = inject(TicketApiService);
  private readonly querySubject = new BehaviorSubject<TicketQuery>({ pageNumber: 1, pageSize: 10, status: null });
  private readonly refreshSubject = new Subject<void>();

  readonly state$ = combineLatest([
    this.querySubject,
    this.refreshSubject.pipe(startWith(undefined))
  ]).pipe(
    switchMap(([query]) => this.api.getPage(query.pageNumber, query.pageSize, query.status).pipe(
      map(page => ({ loading: false, page, error: null } satisfies TicketListState)),
      catchError(() => of({
        loading: false,
        page: null,
        error: 'Tickets could not be loaded.'
      } satisfies TicketListState)),
      startWith({ loading: true, page: null, error: null } satisfies TicketListState)
    )),
    shareReplay({ bufferSize: 1, refCount: true })
  );

  setStatus(status: TicketStatus | null): void {
    this.querySubject.next({ ...this.querySubject.value, pageNumber: 1, status });
  }

  setPage(pageNumber: number): void {
    this.querySubject.next({ ...this.querySubject.value, pageNumber });
  }

  refresh(): void {
    this.refreshSubject.next();
  }
}
