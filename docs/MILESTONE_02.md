# Milestone 2 - Domain Model and C# Fundamentals

## Objective

Model helpdesk rules before persistence or HTTP. The result is a framework-independent domain assembly containing users, categories, tickets, comments, status transitions, SLA targets, validation, and a status-change event.

## Interview answer first

"I used a rich domain model instead of public setters. A `Ticket` controls its own valid state through factory and behavior methods. This demonstrates encapsulation, constructors, inheritance, records, structs, generics, collections, exceptions, delegates, events, and polymorphism without coupling business rules to EF Core or controllers."

## Domain model

```text
Entity (abstract)
  |
  +-- User (sealed)
  +-- TicketCategory (sealed)
  +-- TicketComment (sealed)
  +-- Ticket (sealed aggregate root)
        |
        +-- TicketNumber (readonly record struct)
        +-- TicketPriority (enum)
        +-- TicketStatus (enum)
        +-- List<TicketComment>
        +-- EventHandler<TicketStatusChangedEventArgs>
```

Valid workflow:

```text
New -> InProgress -> Resolved -> Closed
          ^             |
          +-------------+  reopen
```

All other transitions throw `InvalidOperationException`.

## Why each feature exists

| Feature | Business reason | Interview concepts |
|---|---|---|
| `Entity` base class | All persisted entities need identity equality | abstract class, inheritance, constructor chaining, overriding, polymorphism |
| `Ticket` aggregate | One object protects ticket and comment rules | class, object, encapsulation, abstraction, sealed, access modifiers |
| `TicketNumber` | Ticket identity must be normalized and immutable | value type, struct, record, constructor, overriding |
| Private setters and factories | Callers cannot create invalid state | encapsulation, static method, nullable references, exceptions |
| `Guard` | One reusable validation implementation | static class, method overloading, generics, constraints |
| Status transition switch | Invalid workflow changes are rejected | enums, tuples, pattern matching, expression syntax |
| Comment backing list | Only `Ticket.AddComment` may mutate comments | `List<T>`, `IReadOnlyCollection<T>`, reference types |
| Status event | In-process observers can react to workflow changes | delegate, event, multicast delegate, null conditional operator |
| Status-change record | Event data is immutable and value-oriented | record, primary constructor, value equality |
| UTC timestamps | Prevent timezone ambiguity and backward history | `DateTimeOffset`, value types, exception handling |

## Important code explained

### `Entity`

```csharp
public abstract class Entity
```

- `abstract` prevents meaningless direct `Entity` objects while allowing shared identity behavior.
- A class is a reference type. Variables hold references to objects allocated on the managed heap.

```csharp
protected Entity() : this(Guid.NewGuid())
```

- `protected` allows only derived classes to call the constructor.
- `: this(...)` is constructor chaining. Identity initialization remains in one constructor.

```csharp
public Guid Id { get; private set; }
```

- Callers may read identity but cannot replace it. EF Core can set the property during materialization.
- `Guid` is a value type. Copying it copies its value.

```csharp
public override bool Equals(object? obj)
public override int GetHashCode()
```

- `object` defines virtual equality methods; `override` supplies entity identity semantics.
- Runtime dispatch selects this implementation when the reference is typed as `object` or `Entity`; that is polymorphism.
- Equal objects must return equal hash codes or hash-based collections become incorrect.

### `Guard`

```csharp
internal static class Guard
```

- `internal` limits use to the Domain assembly.
- A static class cannot be instantiated or inherited. It holds stateless validation shared by domain types.
- No explicit static constructor exists because there is no one-time static state to initialize. A static constructor runs once before first type use and cannot accept parameters; adding one here would be unnecessary.

```csharp
Required(string? value, string parameterName)
Required(string? value, string parameterName, int maxLength)
```

- Same method name with different parameter lists is compile-time polymorphism, or method overloading.
- The shorter overload delegates to the longer overload, keeping one validation implementation.
- `string?` states that null is accepted at the boundary and then rejected by the domain rule.

```csharp
public static T Defined<T>(T value, string parameterName)
    where T : struct, Enum
```

- This is a generic method. The constraints allow only enum value types.
- It validates both `TicketPriority` and `UserRole` without duplicated methods.

Conditional expressions ending in `throw` keep the successful return path explicit. Validation throws `ArgumentException` or its more specific subclasses because the caller supplied invalid input.

### `TicketNumber`

```csharp
public readonly record struct TicketNumber
```

- `struct` makes it a value type.
- `record` supplies value-based equality.
- `readonly` prevents mutation after construction.
- It is better than a raw string because normalization and maximum length travel with the concept.

`ToUpperInvariant` avoids culture-dependent casing. `ToString` overrides the inherited value-type implementation to return the business value.

### `Ticket`

```csharp
public sealed class Ticket : Entity
```

- `sealed` prevents inheritance that could bypass the aggregate's workflow rules.
- It still inherits identity behavior from `Entity`.

```csharp
private readonly List<TicketComment> _comments = [];
public IReadOnlyCollection<TicketComment> Comments => _comments.AsReadOnly();
```

- `List<T>` is mutable, so it stays private.
- The read-only view prevents callers from adding comments without validation.
- `readonly` prevents replacing the list reference; it does not make the referenced list immutable.

The private parameterless constructor is reserved for EF Core materialization. The private parameterized constructor establishes every invariant. `Create` is a named static factory that makes creation intent obvious.

`AssignTo`, `AddComment`, and `ChangeStatus` are behaviors, not public property setters. This is encapsulation: the object owns its state transitions.

```csharp
return (currentStatus, newStatus) switch
```

- The tuple is a value type containing the two enum values.
- The switch expression is exhaustive because `_` rejects every unlisted pair.

```csharp
return Priority switch
```

- The SLA method maps priority to `TimeSpan` without database or controller logic.
- The default arm protects against an invalid enum value loaded from an external source.

### Event model

```csharp
public event EventHandler<TicketStatusChangedEventArgs>? StatusChanged;
StatusChanged?.Invoke(this, new TicketStatusChangedEventArgs(change));
```

- `EventHandler<T>` is a generic delegate type: a type-safe reference to compatible methods.
- `event` permits callers to subscribe or unsubscribe but prevents them from invoking the delegate.
- A delegate can contain multiple subscribers, so it is a multicast delegate.
- `?.Invoke` invokes subscribers only when at least one exists.
- A lambda, anonymous method, or named method may subscribe. Example: `ticket.StatusChanged += (_, args) => logger.LogInformation("{Status}", args.Change.CurrentStatus);`.
- Invocation is synchronous. A production integration event should be persisted and published after a successful transaction, normally with an outbox. This event is currently only an in-process domain demonstration.

`TicketStatusChange` is a sealed record. Records provide concise immutable data carriers and value equality; ordinary entity classes use identity equality instead.

## Core C# distinctions

### Encapsulation, abstraction, inheritance, polymorphism

- Encapsulation: private setters and the private comment list protect state.
- Abstraction: callers say `ChangeStatus`; they do not implement the transition rules.
- Inheritance: domain entities reuse `Entity` identity behavior.
- Polymorphism: overridden `Equals` and `GetHashCode` execute through base references.

### Interface versus abstract class

- An abstract class can contain state, constructors, fields, and implemented or abstract members. `Entity` uses it because entities share identity state and behavior.
- An interface defines a capability contract and supports multiple interface implementations. Repository and service contracts belong in the Application layer and are introduced in Milestone 3.
- Use neither merely to claim a pattern; use one when multiple implementations or shared abstraction is needed.

### Value versus reference types

- Value types here: enums, `Guid`, `DateTimeOffset`, `TimeSpan`, tuples, and `TicketNumber`.
- Reference types here: `Ticket`, `User`, strings, arrays, records declared as classes, and `List<T>`.
- Assigning a value type copies its data. Assigning a reference type copies the reference, so both variables may point to the same object.
- `string` is a reference type but immutable. Repeated concatenation creates strings; use `StringBuilder` for many mutations such as a large report. No builder is needed for the small messages in this model.

### Boxing, unboxing, `ref`, `out`, and `in`

- Boxing wraps a value type as `object` or an implemented interface; unboxing extracts the exact value type. Generics such as `List<Guid>` avoid boxing that an old non-generic collection would cause.
- `ref` passes an initialized variable by reference and permits replacement.
- `out` passes by reference for a method-produced value and must be assigned by that method; `TryParse` is the standard example.
- `in` passes a value by read-only reference and is useful mainly for large structs. `TicketNumber` is small, so using `in` would add noise without meaningful benefit.

### Exceptions and rethrowing

- `ArgumentException`: supplied argument violates a rule.
- `ArgumentOutOfRangeException`: enum or time lies outside the allowed range.
- `InvalidOperationException`: requested status transition is invalid for current state.
- `throw;` inside `catch` preserves the original stack trace.
- `throw ex;` resets the visible throw point and damages diagnostics. Do not use it.
- Domain code does not catch exceptions it cannot resolve. API exception middleware will translate them to HTTP responses in Milestone 4.

## Likely interview questions

1. Why use private setters?
   - They stop arbitrary mutation and force callers through methods that enforce invariants.
2. Record versus class versus struct?
   - Records emphasize value equality; classes are reference types; structs are value types. `TicketNumber` is a small immutable value, while `Ticket` is an identity-based entity.
3. Overloading versus overriding?
   - Overloading selects a signature at compile time. Overriding replaces virtual base behavior and dispatches at runtime.
4. Why is `Ticket` sealed?
   - Unplanned subclasses could weaken workflow invariants; no substitution requirement exists.
5. Why return `IReadOnlyCollection`?
   - Consumers can enumerate comments but only the aggregate can mutate the backing list.
6. What is a multicast delegate?
   - A delegate invocation list containing multiple compatible methods; events commonly use one.
7. Why validate enums?
   - Any underlying integer can be cast to an enum, including undefined values.
8. Why use UTC `DateTimeOffset`?
   - It represents an unambiguous instant and avoids server-local timezone assumptions.
9. Does `readonly List<T>` make the list immutable?
   - No. It prevents reference reassignment; list contents remain mutable.
10. Why not put validation in the controller only?
    - Other callers could bypass it. Domain invariants must live with the domain object.

## Follow-up questions

- Can a record be mutable?
- Why must `Equals` and `GetHashCode` change together?
- What is the difference between `const`, `static readonly`, and `readonly`?
- Can a static constructor throw, and what happens afterward?
- How does event subscription create memory leaks?
- What happens if one multicast delegate subscriber throws?
- When is a struct too large?
- Why is `DateTimeOffset` usually safer than `DateTime` for API timestamps?
- How will EF Core use private constructors and backing fields?
- Where should cross-aggregate rules and email uniqueness live?

## Common mistakes

- Public setters that permit impossible status changes.
- Returning the mutable `List<T>` as the property type.
- Comparing entities by every property instead of stable identity.
- Using a mutable struct or a large struct.
- Assuming enum input is automatically valid.
- Storing plain-text passwords instead of password hashes.
- Using server-local time for persisted events.
- Catching and suppressing domain exceptions.
- Using `throw ex` and losing the original stack trace.
- Publishing external messages directly from an entity before the database transaction commits.

## Coding round

1. Easy: Reverse the words in a sentence without reversing characters inside each word.
2. Easy: Find the first non-repeating character using a `Dictionary<char, int>`.
3. Easy-medium: Group ticket IDs by `TicketStatus` with LINQ.
4. Medium: Merge two sorted integer arrays in linear time.
5. Medium: Implement binary search and return `-1` when absent.
6. Medium: Evaluate a postfix expression using `Stack<int>`.
7. Medium: Process helpdesk requests in arrival order using `Queue<T>`.
8. Infosys level: Given status changes, reject invalid transitions and return the final state or the failing index.

State time and space complexity before coding. Solutions remain separate from production code, and no test files are created without explicit instruction.

## Git checkpoint

```powershell
git status
git add .
git commit -m "feat: model helpdesk domain rules"
```

## What to Remember for the Interview

- An aggregate protects invariants; it is not merely a class containing properties.
- Overloading is compile-time signature selection; overriding is runtime dispatch of virtual behavior.
- Entity equality uses identity. Value objects and records use value equality.
- `readonly` on a list field does not make list contents immutable.
- Generic constraints provide reuse while retaining compile-time safety.
- Events wrap delegates and may have multiple synchronous subscribers.
- Validate enum values, UTC timestamps, and state transitions inside the domain.
- Use `throw;`, not `throw ex;`, when rethrowing.
- Interfaces define capabilities; abstract classes can share identity, state, constructors, and behavior.
