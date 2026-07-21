# Milestone 6 - Ticket Workspace and Angular Interview Patterns

## Objective

Build the complete interview-facing ticket workflow: list, status filter, pagination, details, create, edit, workflow transitions, delete, comments display, and file upload. Add the category lookup required by the form. Demonstrate RxJS state composition, lifecycle cleanup, custom pipes/directives, `OnPush`, tracked rendering, responsive Bootstrap layout, CSS Grid, and user-facing error handling.

## Interview answer first

"The ticket feature is a lazy route group. A component-scoped store combines query and refresh streams, cancels obsolete HTTP requests with `switchMap`, and exposes a replayed view state. Components use `OnPush`, signals for local state, tracked `@for` blocks, typed reactive forms, pure pipes, and server-authoritative validation. Role guards improve navigation UX, while the API remains the security boundary."

## Feature flow

```text
/tickets
   |
   +-- TicketListStore -- GET paged tickets
   |       |                    |
   |       +-- status/page -----+
   |
   +-- /new ---------- POST ticket
   +-- /:id ---------- GET details
   |      |-- PATCH status
   |      |-- POST attachment
   |      `-- DELETE ticket
   `-- /:id/edit ----- PUT ticket + rowversion
```

## Why each feature exists

| Feature | Reason | Interview topics |
|---|---|---|
| Category endpoint | Populate a real dropdown instead of embedding database IDs | DTO projection, service/repository layers |
| Lazy ticket route group | Keep feature code outside the initial route table | routing, code splitting, feature boundaries |
| Component-scoped store | Keep list state local and replaceable | RxJS, DI scope, basic state management |
| `switchMap` | Cancel obsolete list requests after rapid filter/page changes | higher-order Observables, cancellation |
| Reactive create/edit form | Reuse one form model for two operations | validators, `patchValue`, typed forms |
| Rowversion submission | Prevent silent lost updates | optimistic concurrency, HTTP 409 |
| Role guard and controls | Hide unsupported operations from users | routing data, role UX, defense in depth |
| Pure label pipes | Centralize enum presentation | pipes, pure transformation |
| Autofocus directive | Add reusable DOM behavior without component duplication | attribute directives, `ElementRef`, lifecycle |
| Tracked `@for` | Preserve DOM nodes when collections update | rendering performance, identity |
| File upload | Exercise `FormData` and multipart requests | browser file APIs, upload validation |

## Backend addition

`GET /api/reference-data/categories` returns ordered `{ id, name }` projections. The path remains:

```text
ReferenceDataController
    -> IReferenceDataService
        -> IReferenceDataRepository
            -> EF Core AsNoTracking projection
```

The endpoint is authenticated. It returns only dropdown data, not tracked entities. The existing repository is extended because it already owns category reference queries; no second category repository is introduced.

The integration smoke test exposed a .NET 9 runtime rule: validation metadata on positional records must target constructor parameters. Removing explicit `property:` targets lets MVC validate `LoginRequest` and ticket request parameters correctly. Compilation alone did not detect this runtime metadata error, showing why smoke tests matter.

## Routing and lazy loading

The root router lazy-loads `TICKET_ROUTES`. The feature then lazy-loads list, form, and detail components. Static route order places `new` before `:id`; otherwise the router could treat `new` as an ID.

The edit route uses `data.roles` and `roleGuard`. The guard reads the allowed role array with indexed access and returns a `UrlTree` when denied. This prevents confusing navigation, but API role authorization still makes the security decision.

Production chunks confirm the feature split:

```text
ticket-detail: 7.50 kB raw
ticket-form:   5.83 kB raw
ticket-list:   5.43 kB raw
ticket-routes: 581 bytes raw
```

## RxJS list state

`TicketListStore` is provided by `TicketList`, so leaving the route disposes that store instance. It owns:

- `BehaviorSubject<TicketQuery>` for current page, page size, and status.
- `Subject<void>` for explicit retry/refresh events.
- `state$` for loading, success, or error view state.

```text
querySubject ----+
                 +-- combineLatest -- switchMap -- state$
refreshSubject --+                         |
                                           +-- latest HTTP request only
```

`startWith` supplies an initial refresh and emits loading state before the response. `catchError` is inside `switchMap`, so one failed request becomes an error state without permanently terminating the outer store stream. `shareReplay({ bufferSize: 1, refCount: true })` shares one API request and replays the latest state while subscribers exist.

Object spread updates only the changed query field:

```typescript
{ ...this.querySubject.value, pageNumber: 1, status }
```

Spread performs a shallow copy. It supports immutable state updates; it does not deeply clone nested objects.

## Reactive form

One `TicketForm` handles create and edit. Route ID absence means create; presence means edit. `forkJoin` waits for categories and, during editing, the ticket details. `of(null)` gives both branches the same typed shape.

`patchValue` populates editable controls without requiring every field from `TicketDetails`. `getRawValue` creates the save request. The edit path adds `rowVersion` with object spread. API validation remains mandatory even though Angular duplicates length and required checks for immediate feedback.

Important form concepts:

- `FormGroup`: named collection of controls.
- `FormControl`: value, validity, dirty/touched, and disabled state.
- Validators: synchronous rules returning validation errors.
- `formControlName`: directive binding an HTML control to the form model.
- `ngSubmit`: submits through Angular while retaining native form semantics.

## Lifecycle hooks and cleanup

`TicketList.ngOnInit` subscribes to filter changes. `TicketForm.ngOnInit` and `TicketDetail.ngOnInit` load route data. `AutofocusDirective.ngAfterViewInit` waits until its host input exists before focusing it.

`takeUntilDestroyed(DestroyRef)` completes component-owned streams when Angular destroys the view. One-shot HTTP Observables complete naturally, but using the same lifecycle pattern keeps route teardown explicit and protects future changes.

Use hooks for lifecycle work, not as general methods. Detail reload calls a dedicated `reload` method instead of invoking `ngOnInit` manually.

## Pipes and directives

`TicketStatusLabelPipe` and `TicketPriorityLabelPipe` convert numeric API enums to display text. Pipes are pure by default, so Angular can skip repeated evaluation when the input identity/value has not changed.

`AutofocusDirective` is an attribute directive. It composes behavior onto an existing input through `ElementRef`; it does not create its own view. Direct DOM access is isolated to this small browser-only directive.

Structural control-flow blocks (`@if`, `@for`) add/remove views. Attribute directives such as `formControlName`, `routerLink`, and `appAutofocus` modify existing elements.

## Change detection and rendering performance

Every feature component uses `ChangeDetectionStrategy.OnPush`. Angular checks it when an input changes, a handled event occurs, an Observable used by `AsyncPipe` emits, or a signal read by the template updates.

All repeated collections specify identity:

```html
@for (ticket of page.items; track ticket.id)
```

This is modern Angular's equivalent of a `trackBy` function. Angular reuses the correct DOM row when another page/filter result arrives instead of recreating every row by array position.

Other optimizations:

- Server pagination limits query, memory, and DOM size.
- Lazy routes defer feature JavaScript.
- `AsyncPipe` manages subscription teardown.
- Pure pipes avoid duplicating label logic in templates.
- `switchMap` abandons stale filter requests.
- API DTOs avoid unnecessary entity fields.

Do not add memoization or NgRx without measured need.

## Error handling

Error handling exists at three layers:

1. Interceptor: an authenticated 401 clears the session.
2. Store/component: expected failures become visible retry/save messages.
3. API middleware: exceptions become consistent Problem Details responses.

The edit and status flows recognize 409 Conflict and instruct the user to reload. File upload displays the API's 400 detail when available. Errors are not swallowed; the UI converts them to actionable state.

## HTML and CSS

- Semantic `header`, `nav`, `main`, `section`, `article`, `aside`, `table`, `form`, `label`, `dl`, and heading elements communicate structure.
- Labels use `for`/`id`; status/error text uses `role="status"` or `role="alert"`.
- Bootstrap's responsive columns and flex utilities handle common layout.
- CSS Grid defines the detail/main-action layout with `minmax` columns.
- A media query changes the detail grid to one column below 768px.
- `table-responsive` provides horizontal scrolling rather than breaking narrow layouts.
- `border-box` makes width calculations include border and padding.

Data binding examples:

- Interpolation: `{{ current.title }}`.
- Property binding: `[disabled]="actionRunning()"`.
- Event binding: `(click)="changeStatus(status)"`.
- Form binding: `[formGroup]` and `formControlName`.

## JavaScript and TypeScript concepts

- Destructuring: `switchMap(([query]) => ...)` extracts the first combined stream value.
- Spread: `{ ...value, rowVersion }` creates a new request object with one additional property.
- Rest: a function could accept `(...statuses: TicketStatus[])`; it collects arguments into an array. It is not forced into production code because the workflow already supplies arrays.
- `map`: RxJS `map` transforms an emitted page into a view-state object. Array `map` transforms every array element and returns a new array.
- `filter`: array `filter` returns elements matching a predicate, such as high-priority tickets.
- `reduce`: array `reduce` folds values into one result, such as counts by status.
- Arrow functions capture lexical `this`, used throughout subscriptions and operators.
- Closures keep `query`, `token`, and callbacks available to later asynchronous work.
- The event loop schedules HTTP and router Promise continuations after the current stack.

Array `map`, `filter`, and `reduce` are intentionally practiced in the coding round instead of adding unused transformations to production code.

## Likely interview questions

1. Why `switchMap` for filters? It unsubscribes the previous inner request when a newer query arrives.
2. Why catch inside `switchMap`? The outer query stream remains alive after one HTTP failure.
3. `Subject` versus `BehaviorSubject`? BehaviorSubject stores a current value; Subject only emits future values.
4. Why `shareReplay`? Share one execution and replay the latest state to additional subscribers.
5. Why `OnPush`? Reduce broad change detection and work with reactive immutable state.
6. What is `trackBy`? Stable identity mapping used to reuse DOM nodes across collection updates.
7. Pipe versus method call? A pure pipe can avoid reevaluation for unchanged input and centralizes formatting.
8. Attribute versus structural directive? Attribute modifies an element; structural changes view structure.
9. `setValue` versus `patchValue`? `setValue` requires the full form shape; `patchValue` updates supplied controls.
10. Why send rowversion? Detect a stale client update instead of overwriting newer data.

## Follow-up questions

- `switchMap`, `concatMap`, `mergeMap`, and `exhaustMap` use cases?
- When can `shareReplay` retain memory unexpectedly?
- Signals versus BehaviorSubject for state?
- Pure versus impure pipes?
- Why not call a lifecycle hook manually?
- How does `AsyncPipe` trigger `OnPush`?
- Template-driven versus reactive forms?
- How would async validation check a unique ticket title?
- Offset versus keyset pagination?
- How would an upload progress bar use `HttpEvent`?

## Common mistakes

- Placing `catchError` outside the long-lived store pipeline and killing future refreshes.
- Nested subscriptions for category and ticket loading instead of `forkJoin`.
- Omitting stable tracking in rendered lists.
- Mutating BehaviorSubject state in place.
- Trusting a client-side role guard as security.
- Omitting rowversion on updates.
- Calling `ngOnInit` manually to reload.
- Returning raw API errors or stack traces to users.
- Uploading files without size/type validation.
- Loading all tickets and paginating in the browser.

## Coding round

1. Easy: Use `map` to return ticket titles in uppercase.
2. Easy: Use `filter` to return unresolved tickets.
3. Easy-medium: Use `reduce` to count tickets by status.
4. Medium: Sort tickets by priority, then creation time, without mutating the input.
5. Medium: Binary-search a sorted ticket-number array.
6. Medium: Implement undo for status changes with a stack.
7. Medium: Process upload jobs using a queue with a maximum of two concurrent jobs.
8. Medium-hard: Merge overlapping SLA time ranges.
9. Infosys level: Detect a cycle in a linked list using slow/fast pointers.
10. SQL: Return the newest ticket per category with `ROW_NUMBER()`.

## Verification

Backend:

```text
Build succeeded: 0 warnings, 0 errors
```

Frontend:

```text
Production build succeeded
Initial bundle: 495.81 kB raw / 95.36 kB estimated transfer
Ticket list/form/detail emitted as separate lazy chunks
```

Authenticated LocalDB smoke flow:

```text
login -> categories -> create -> filtered list -> New to InProgress -> delete
Result: passed; temporary ticket deleted
```

## Git checkpoint

```powershell
git status
git add .
git commit -m "feat: add Angular ticket workspace"
```

## What to Remember for the Interview

- Use `switchMap` when newer filter requests should cancel older ones.
- Keep `catchError` inside the inner stream so state remains refreshable.
- Use `OnPush`, signals/Observables, stable tracking, lazy loading, and server pagination together.
- Reactive forms are explicit and typed; server validation is still authoritative.
- Pure pipes transform display values; directives compose reusable element behavior.
- `takeUntilDestroyed` binds long-lived subscriptions to component lifetime.
- Route guards improve UX; API authorization enforces security.
- Rowversion plus HTTP 409 prevents silent lost updates.
- Bootstrap handles common responsive patterns; CSS Grid handles feature-specific layout.
- Smoke tests catch runtime metadata and integration errors that compilation misses.
