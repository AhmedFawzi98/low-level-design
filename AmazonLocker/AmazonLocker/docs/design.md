# Design

## Entities

- Locker (Orchestrator)
- Compartment
- AccessToken

## Relationships

- Locker -> Compartment (n)
- Locker -> AccessToken (n)
- AccessToken -> Compartment (1)

## Class Design

### Locker

```text
class Locker:
    - compartments: Compartment[]
    - accessTokenByCode: Dictionary<string, AccessToken>

    + Locker(compartments)
    + TryDepositPackage(size) -> Result
    + TryPickup(accessTokenCode) -> Result
    + ClearCompartmentsWithExpiredTokens() -> void
```

### Compartment

```text
class Compartment:
    - id: int
    - status: CompartmentStatus
    - size: CompartmentSize

    + Compartment(id, size)
    + GetStatus() -> CompartmentStatus
    + GetSize() -> CompartmentSize
    + IsAvailable() -> bool
    + MarkAsAvailable() -> void
    + MarkAsOccupied() -> void
    + Open() -> void // Unlock the door (physical trigger).
```

### AccessToken

```text
class AccessToken:
    - code: string
    - expiresAt: DateTime
    - compartment: Compartment

    + AccessToken(code, compartment) // Calculates expiresAt internally.
    + GetCode() -> string
    + IsExpired() -> bool
    + GetCompartment() -> Compartment
```

### CompartmentSize

```text
enum CompartmentSize:
    Small,
    Medium,
    Large
```

### CompartmentStatus

```text
enum CompartmentStatus:
    Available,
    Occupied
```

### Result

```text
enum Result:
    Success,
    NoAvailableCompartment,
    TokenExpired,
    InvalidToken
```

### RandomCodeGenerator

```text
class RandomCodeGenerator:
    - randomNumberExclusiveMax: int

    + RandomCodeGenerator(randomNumberExclusiveMax)
    + GenerateCode() -> string
```

## Thoughts & Trade-offs

### 1. Having a Package entity

I considered having a separate Package entity, but within our current
scope, we do not need to store any package-specific information other
than its size, which is only needed when selecting a compartment.


### 2. Compartment Status vs. Derived Status

I initially considered deriving the compartment's status from the
existence and expiration of its access token to avoid redundant
state and potential inconsistencies.

However, I decided to keep a unidirectional relationship from
AccessToken to Compartment, as there is no need for the compartment
to hold a reference to its access token.

so I preferred having a CompartmentStatus enum with two statuses: Available and Occupied.

### 3. Compartment Creation and Locker Initialization

I initially considered passing the number of compartments of each
size to the Locker constructor and letting the Locker construct
its own compartments.

However, adding new compartment sizes would require changing
the constructor signature and its implementation.
also its not the responsibility of the Locker to know how to construct compartments.

I preferred passing a collection of already constructed compartments
to the Locker and making compartment construction the responsibility
of the Locker's caller(entry point of the program.)

### 4. Encapsulating Compartment Availability

I considered using GetStatus() and comparing the returned status
with CompartmentStatus.Available inside the Locker.

However, this would make the Locker aware of the rules that
determine compartment availability.

I preferred having an IsAvailable() method to encapsulate the
availability rule inside the Compartment.

If availability later depends on maintenance status, hardware
failure, or another condition, the Locker does not need to change.


### 5. GetAvailableCompartment() approach:

I thought of 2 approaches to get an available compartment of a specific size:
    1- Search through the list of compartments and return the first available compartment of the requested size.
       pros: simple, easy to implement, no extra state to maintain
       cons: O(n) search, could be slow if there are many compartments 
    2- have a dictionary by compartment size, and keep a list of available compartments for each size.
       pros: O(1) search (for lookup by size) and for enqueue/dequeue, faster to get available compartment by size, FIFO helps deistrubuting usage across compartments of the same size (fairness for wear and tear)
       cons: extra state to maintain (that dictionary can get out of sync), more complex to implement

I Decided to go with the first approach for simplicity, and because the number of compartments is expected to be small, as its a phsycial locker! (e.g., 10-100), so O(n) search is acceptable.


### 6. Why TryDepositPackage(size) returns void

I considered returning the access token from TryDepositPackage(size) to the caller.
but access token is sent to customer via a notification, so there is no need for the caller to have it. 
there is no use of exposing it to the caller.


### 7. AccessCodeGenerator:
It could have been a private method inside the Locker class, but I preferred to have it as a separate class to follow the Single Responsibility Principle and to make it easier to test in isolation.
also it could be more general (have parameterization for the code length, character set, etc.) and potentially reused in other contexts, and then rules of access code would eblong to Locker class,
but for now, it is a simple number generator that generates a 6-digit code.

we could also introduce a new interface for code generation, and have multiple implementations of it, for example, a numeric code generator, an alphanumeric code generator, etc. and then we could use dependency injection to inject the desired implementation into the Locker class
which will also promote testability.


### 8.Access Token Expiration Policy

I considered defining the seven-day validity duration in the Locker
and passing it to the AccessToken constructor.

However, since AccessToken is a domain-specific entity and there is
no requirement for configurable expiration durations and general usage of AccessToken in multiple context with different policies,
I preferred encapsulating the expiration policy and behavior within AccessToken.


### 9. Revalidating Expired Tokens During Cleanup

I preferred recalculating expired access tokens during cleanup
rather than accepting the previously retrieved compartments from
the UI.

The list displayed is only a snapshot for presentation
purposes and might no longer reflect the current system state.

This avoids trusting client-provided state and reduces potential
stale-data and TOCTOU issues.


### 10. Physical Operations and State Changes

I assumed that physical operations such as depositing, retrieving,
and clearing packages are completed successfully within a single
operation.

In a real system, these operations could be split into two phases:

- Deposit: Open the compartment and wait for confirmation that the
  package has been deposited. Only then generate the access token,
  mark the compartment as occupied, and notify the customer.

- Pick up or cleanup: Open the compartment and wait for
  confirmation that the package has been removed. Only then
  invalidate the access token and mark the compartment as available.

Confirmation could be obtained through weight sensors, door sensors,
or explicit input from the user or staff.

I decided to keep these physical interactions outside the current
scope to avoid introducing unnecessary complexity into the design.