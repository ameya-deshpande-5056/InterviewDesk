# Milestone 5 - Angular Shell, Authentication, Routing, and RxJS State

## Objective

Create the Angular 22 standalone client shell and connect it to the Milestone 4 JWT login endpoint. This milestone covers standalone components, dependency injection, lazy routing, functional guards and interceptors, `HttpClient`, reactive forms, Bootstrap, RxJS Observables, `BehaviorSubject`, basic state management, and error handling.

## Interview answer first

"The Angular client uses standalone components and provider functions, so it needs no `NgModule`. Routes lazy-load the login and dashboard chunks. A functional route guard blocks protected navigation, while a functional HTTP interceptor attaches the JWT to API requests. `AuthService` owns the session and publishes it through a `BehaviorSubject`, so components receive the current value and future changes."

## Client flow

```text
Login reactive form
       |
       v
AuthService --HttpClient--> POST /api/auth/login
       |                           |
       |<-------- JWT session -----+
       |
       +--> localStorage
       +--> BehaviorSubject<AuthSession | null>
                    |
              shell/dashboard

Protected navigation -> authGuard -> allow or UrlTree(/login)
API request -> authInterceptor -> cloned request + Bearer token
```

## Why each feature exists

| Feature | Reason | Interview topics |
|---|---|---|
| Standalone components | Remove module ceremony and declare dependencies locally | components, imports, modern Angular architecture |
| Lazy routes | Load feature code only when visited | routing, dynamic imports, bundle performance |
| Reactive form | Keep login state and validation explicit | `FormGroup`, controls, validators, form binding |
| `AuthService` | Centralize login/session behavior | services, DI, single responsibility |
| `BehaviorSubject` | Give new subscribers the latest session immediately | Observable versus Subject, state management |
| Functional guard | Prevent navigation to protected routes | guards, DI with `inject`, `UrlTree` |
| Functional interceptor | Add JWT in one HTTP pipeline location | immutability, cloning, cross-cutting concerns |
| Injection token | Configure the API URL without hardcoding it in services | DI tokens, configuration boundaries |
| `OnPush` | Reduce unnecessary component checking | change detection, immutable/reactive data |
| Bootstrap | Provide responsive layout with little custom CSS | grid, flex utilities, responsive design |

## Folder structure

```text
src/app
|-- core
|   |-- auth             models, service, guard
|   |-- config           API injection token
|   `-- http             JWT interceptor
|-- features
|   |-- auth/login       lazy reactive login component
|   `-- dashboard        lazy protected component
|-- app.config.ts        root providers
|-- app.routes.ts        route table
`-- app.ts               application shell
```

`core` contains singleton, application-wide concerns. `features` contains route-level UI. This keeps feature code lazy-loadable and prevents a generic shared folder from becoming a dumping ground.

## Important code explained

### Standalone bootstrapping and providers

`app.config.ts` registers the router and `HttpClient` with `provideRouter` and `provideHttpClient`. `withInterceptors([authInterceptor])` installs the functional interceptor. `API_BASE_URL` is an `InjectionToken<string>` because interfaces and primitive configuration values have no runtime class token.

`App`, `Login`, and `Dashboard` declare template dependencies in their `imports` arrays. Standalone means the component can be imported directly; it does not mean the component has no dependencies.

### Lazy routing

```typescript
loadComponent: () => import('./features/auth/login/login')
  .then(component => component.Login)
```

`import()` returns a Promise and creates a separate JavaScript chunk. The arrow functions close over no changing local state. Angular invokes them only when navigation requires that route.

The production build proves lazy loading:

```text
login chunk:     42.28 kB raw
dashboard chunk:  1.47 kB raw
```

The wildcard route redirects unknown URLs. Route order matters because Angular uses first-match wins.

### Reactive login form

`FormBuilder.nonNullable.group` creates controls whose values remain strings instead of `string | null`. Synchronous validators cover required values, email shape, and the same length limits as the API. Client validation improves feedback; server validation remains authoritative because callers can bypass the browser.

`markAllAsTouched()` makes validation messages visible after an invalid submit. `getRawValue()` returns the typed request shape. The button is disabled while the HTTP operation is active, preventing accidental duplicate submissions.

Signals hold view-local loading and error state. Updating a signal schedules the `OnPush` component for rendering.

### `HttpClient` and Observables

`HttpClient.post<AuthSession>` returns a cold `Observable`: no request occurs until `subscribe`. Each subscription creates a request. HTTP Observables normally emit once and complete.

Operators used:

- `tap`: performs the session-storage side effect without changing the emitted value.
- `finalize`: clears loading state on success or error.
- `catchError`: handles 401 globally in the interceptor, then rethrows with `throwError`.

`subscribe({ next, error })` separates success from failure. The login component owns the subscription because this one-shot HTTP stream completes automatically.

### Subject versus BehaviorSubject

A `Subject` publishes only future emissions. A `BehaviorSubject` requires an initial value and immediately supplies its latest value to a new subscriber. Authentication state needs the latest value, so `BehaviorSubject<AuthSession | null>` is appropriate.

The subject stays private. Components receive `sessionSubject.asObservable()`, preventing them from calling `next` and corrupting state. This is encapsulation and basic service-based state management; NgRx would be unnecessary for this small state surface.

### Guard

The functional guard returns:

- `true` when a valid stored session exists.
- a `UrlTree` to `/login` when authentication is absent.

Returning a `UrlTree` is preferable to calling `navigate` inside the guard because the router performs one declarative navigation. The original target is stored as `returnUrl` and used after login.

A route guard improves UX but is not security. Users can modify browser code; the API's `[Authorize]` attributes remain the real boundary.

### Interceptor

Angular HTTP requests are immutable. `request.clone` creates a modified request with the `Authorization` header. The interceptor adds tokens only when the URL starts with the configured API base URL, preventing accidental credential disclosure to unrelated hosts.

On an authenticated 401, the interceptor clears the expired/rejected session and routes to login. It rethrows the error so the caller may still react.

### Session storage

The session is serialized with `JSON.stringify` and restored with `JSON.parse`. Startup rejects expired or malformed state. `localStorage` survives refreshes but is readable by JavaScript, so an XSS vulnerability can steal its token. A production design may prefer an in-memory access token plus a secure, HttpOnly, SameSite refresh cookie.

### Bootstrap, Flexbox, and responsive layout

Bootstrap's grid drives the dashboard:

- `row` and `col-12 col-md-4` stack cards on small screens and create three columns from the medium breakpoint.
- `d-flex`, `align-items-center`, `justify-content-between`, and `gap-3` use Flexbox for the navigation bar.
- `d-none d-sm-inline` hides the display name on narrow screens.

Custom component SCSS handles only application-specific layout. The CSS box model is normalized with `box-sizing: border-box`, so declared widths include padding and borders.

## JavaScript and TypeScript interview links

- Scope: `private readonly` fields belong to each class instance; block-scoped `const` values cannot be reassigned.
- `this`: regular class methods receive the component instance. Arrow callbacks inside `subscribe`, `tap`, and `finalize` capture lexical `this` from the method.
- Closures: interceptor and RxJS arrow callbacks retain references such as `token` and `authService` after the outer function returns.
- Promises: dynamic `import()` and router navigation use Promises. `void router.navigate(...)` explicitly ignores the returned Promise where no awaiting work is required.
- Event loop: HTTP completion and Promise callbacks run asynchronously after the current JavaScript call stack; they do not block the UI thread.
- Prototype: TypeScript classes compile to JavaScript constructor/prototype behavior, though modern syntax hides the manual prototype operations.
- Hoisting: function declarations are hoisted; `const` arrow functions such as `authGuard` exist in the temporal dead zone until initialized. Imports are resolved before module evaluation.
- Generics: `post<AuthSession>`, `Observable<AuthSession>`, and `BehaviorSubject<AuthSession | null>` provide compile-time types; they do not validate runtime JSON.

Destructuring, spread/rest, and array `map`/`filter`/`reduce` are introduced with ticket transformations in Milestone 6, where they solve real UI problems.

## Likely interview questions

1. Standalone component versus `NgModule`? Standalone components import dependencies directly and can be bootstrapped/lazy-loaded without declarations in a module.
2. Observable versus Promise? An Observable can emit multiple values, is lazy, composable, and cancellable by unsubscribe; a Promise settles once and starts immediately when created.
3. Subject versus BehaviorSubject? BehaviorSubject stores and emits the current value to new subscribers.
4. Why an interceptor? Centralize cross-cutting request/response behavior such as tokens and 401 handling.
5. Are guards security? No. They control client navigation; the server must authorize every protected operation.
6. Why clone an HTTP request? Angular request objects are immutable.
7. What is lazy loading? Deferring a route's code download/evaluation until navigation needs it.
8. Why reactive forms? Explicit, testable form model, synchronous/async validation, and observable control state.
9. Why `OnPush`? Reduce checking and favor explicit reactive/immutable updates.
10. What does DI solve? Construction and configuration are supplied externally, reducing coupling and improving replaceability.

## Follow-up questions

- Functional versus class-based interceptors and guards?
- `switchMap` versus `mergeMap` for dependent requests?
- When does an Observable need manual unsubscribe?
- `Subject`, `BehaviorSubject`, and `ReplaySubject` differences?
- How would a refresh-token flow avoid multiple simultaneous refresh calls?
- Why can `localStorage` increase XSS impact?
- How does Angular's hierarchical injector work?
- `setValue` versus `patchValue`?
- Eager versus lazy routes?
- Default versus `OnPush` change detection?

## Common mistakes

- Treating a route guard as server security.
- Adding the bearer token to every external URL.
- Mutating an immutable `HttpRequest` instead of cloning it.
- Exposing a public `BehaviorSubject` that any component can update.
- Nesting subscriptions instead of composing streams.
- Forgetting that `HttpClient<T>` generic typing does not validate runtime JSON.
- Trusting only client-side validators.
- Keeping expired tokens indefinitely.
- Subscribing repeatedly to long-lived streams without cleanup.
- Eagerly importing every feature into the initial bundle.

## Coding round

1. Easy: Reverse a string without using `reverse()`.
2. Easy: Count login attempts per email using `Map<string, number>`.
3. Easy-medium: Remove duplicate roles from an array using `Set`.
4. Medium: Use `map` to convert API users into display labels.
5. Medium: Use `filter` and `reduce` to count active tickets by priority.
6. Medium: Implement a stack-backed browser navigation history.
7. Medium: Implement a queue that processes one upload Promise at a time.
8. Infosys level: Given overlapping permission sets, return their union and intersection efficiently.

## Build verification

```powershell
cd frontend
npm run build
```

Result: production build succeeded. Initial bundle is 474.07 kB raw / 89.74 kB estimated transfer. Login and dashboard are separate lazy chunks.

The package audit reports one low-severity transitive vulnerability. No automatic audit fix was run because that can rewrite dependency versions beyond the milestone.

## Git checkpoint

```powershell
git status
git add .
git commit -m "feat: add Angular authentication shell"
```

## What to Remember for the Interview

- Standalone components declare imports locally and need no `NgModule` declaration.
- Lazy routes use dynamic `import()` and produce separate chunks.
- Guards control navigation; API authorization provides security.
- Interceptors centralize immutable request cloning and JWT attachment.
- `HttpClient` returns cold Observables; HTTP streams normally emit once and complete.
- `BehaviorSubject` holds current state; expose it as an Observable.
- Reactive forms keep validation and state explicit.
- `OnPush` works well with Observables, signals, and immutable values.
- Limit token attachment to the intended API origin.
- Bootstrap grid and Flexbox provide responsive layout with minimal CSS.
