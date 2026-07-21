import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize, forkJoin, of } from 'rxjs';
import { AutofocusDirective } from '../../../shared/directives/autofocus.directive';
import { TicketPriorityLabelPipe } from '../../../shared/pipes/ticket-priority-label.pipe';
import { TicketApiService } from '../ticket-api.service';
import { ReferenceItem, TicketPriority } from '../ticket.models';

@Component({
  selector: 'app-ticket-form',
  imports: [AutofocusDirective, ReactiveFormsModule, RouterLink, TicketPriorityLabelPipe],
  templateUrl: './ticket-form.html',
  styleUrl: './ticket-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TicketForm implements OnInit {
  private readonly api = inject(TicketApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly categories = signal<ReferenceItem[]>([]);
  protected readonly editId = signal<string | null>(null);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly priorities = [
    TicketPriority.Low,
    TicketPriority.Medium,
    TicketPriority.High,
    TicketPriority.Critical
  ];
  protected readonly ticketForm = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.required, Validators.maxLength(4000)]],
    priority: [TicketPriority.Medium, Validators.required],
    categoryId: ['', Validators.required]
  });

  private rowVersion = '';

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    this.editId.set(id);

    const loadRequest = forkJoin({
      categories: this.api.getCategories(),
      ticket: id === null ? of(null) : this.api.getById(id)
    });

    loadRequest.pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.loading.set(false))
    ).subscribe({
      next: result => {
        this.categories.set(result.categories);

        if (result.ticket !== null) {
          this.rowVersion = result.ticket.rowVersion;
          this.ticketForm.patchValue({
            title: result.ticket.title,
            description: result.ticket.description,
            priority: result.ticket.priority,
            categoryId: result.ticket.categoryId
          });
        }
      },
      error: () => this.errorMessage.set('Ticket form data could not be loaded.')
    });
  }

  protected submit(): void {
    this.ticketForm.markAllAsTouched();

    if (this.ticketForm.invalid || this.saving()) {
      return;
    }

    this.saving.set(true);
    this.errorMessage.set(null);
    const id = this.editId();
    const value = this.ticketForm.getRawValue();
    const request = id === null
      ? this.api.create(value)
      : this.api.update(id, { ...value, rowVersion: this.rowVersion });

    request.pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.saving.set(false))
    ).subscribe({
      next: ticket => void this.router.navigate(['/tickets', ticket.id]),
      error: (error: unknown) => this.errorMessage.set(this.getErrorMessage(error))
    });
  }

  private getErrorMessage(error: unknown): string {
    return error instanceof HttpErrorResponse && error.status === 409
      ? 'This ticket changed elsewhere. Return to the ticket and reload it.'
      : 'The ticket could not be saved.';
  }
}
