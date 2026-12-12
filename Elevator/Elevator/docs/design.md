# Elevator Control System — Design

## Entities

- ElevatorController (Orchestrator)
- Elevator
- Request

## Relationships

- ElevatorController -> Elevator (n)
- Elevator -> Request (n)

## Class Design

### ElevatorController

```text
class ElevatorController:
    - elevators: Elevator[]

    + ElevatorController(elevators)
    + TryAssignRequest(floor, type) -> bool
    + Step() -> void
```

### Elevator

```text
class Elevator:
    - requests: HashSet<Request>
    - currentFloor: int
    - currentDirection: Direction

    + Elevator() 
    + TryAssignRequest(request) -> bool
    + Step() -> void
    + GetCurrentDirection() -> Direction
    + GetCurrentFloor() -> int
    HasRequestsAtOrPastFloor(int floor) -> bool
```

### Request (immutable value object, identified by type and floor)

```text
record Request:
    + Floor: int
    + Type: RequestType

    + Request(floor, type)
    + IsValid() -> bool
```

### RequestType

```text
enum RequestType:
    HallUp,
    HallDown,
    Cabin
```

### Direction

```text
enum Direction:
    Up,
    Down,
    Idle
```

## Design Decisions and Trade-offs

### 1. Representing Floors and Users

I represented the elevator's current floor using an integer rather
than introducing a separate Floor entity, and did not model user.

this is enough for our problem scope, as floors currently have no independent state or behavior that would
justify a separate entity. neither user.


### 2. Elevator Initialization

I preferred constructing the elevators externally and passing them
to the ElevatorController through its constructor.

Determining the system configuration and constructing the elevators
are responsibilities of the driver/client code rather than the
controller.


### 3. Pending Requests Collection

I preferred using a HashSet<Request> to store each elevator's
pending requests.

Requests do not need to be processed in their insertion order.
Instead, the elevator determines which requests to service based
on its current floor, direction, and scheduling algorithm.

Each request is uniquely identified by its floor and request type.
Two requests with the same floor and request type are considered
equivalent.

Using a HashSet prevents duplicate pending requests within an
individual elevator and provides average O(1) insertion, removal,
and exact-request lookup.

The trade-off is that finding pending requests above or below the
current floor may require scanning the collection.

Given the fixed and relatively small number of floors, I considered
this acceptable without introducing additional indexing structures.

### 4. Request Validation

I decided to validate requests in both ElevatorController and Elevator,
rather than trusting the caller to have already validated them.

Elevator can receive cabin requests directly, bypassing the controller.

Since both classes share most of their validation rules, I encapsulated
the common rules within the Request record itself to avoid duplication
and maintain a single source of truth.

ElevatorController additionally validates that it only accepts hall calls.

For now, I defined the floor boundaries as constants within Request,
since the building configuration is fixed.

If dynamic configuration is needed later, validation could be moved
to a dedicated validator that receives building configuration through
DI, with configuration loaded from a database, cache, or another source.

### 5. Hall Call Dispatching

I decided to use a priority-based greedy approach:

1. The closest elevator moving in the requested direction and
   toward the requested floor or past it. (not just the closest)
2. The closest idle elevator.
3. The closest elevator regardless of its direction.

I initially considered comparing the moving elevator against
the idle elevator instead of strictly prioritizing one over
the other. (comparing to pick the closest of both)

However, this could favor distributing requests across elevators
rather than utilizing an already-moving elevator to consolidate
trips, reduce unnecessary movement.

also, comparing candidates based on their distance
from the requested floor does not represent their
expected arrival time. as a moving elevator might be closer but have multiple pending
stops along its way, while the idle elevator could travel directly
to the requested floor.

and anyway, our objective is efficient elevator utilization rather than minimizing individual passenger waiting times.


I also considered prioritizing elevators moving in the requested direction
and toward the requested floor, even if they have no pending requests
at or beyond that floor.

Extending an existing trip by a few floors could be more efficient
than activating an idle elevator and starting an entirely new trip.

However, extending the trip could delay pending requests that require
the elevator to reverse its direction.

The HasRequestsAtOrPastFloor() condition prioritizes consolidating
requests into existing routes without extending them.

I picked the current approach asa neither approaches gurantee optimal utilization, its a trade off anyway.


### 6. Elevator Movement 

I initially considered using a queue (FIFO) to process requests
in their assignment order but this could result in inefficient and wierd movement.

For example:
an elevator at floor 5 might travel to floors 2, 6, 1, and 7
sequentially, unnecessarily changing direction multiple times and taking much time to satisfy requests.

Since I am using a HashSet, I also considered selecting the
nearest pending request regardless of direction.

However, this could still result in frequent direction changes,
especially as new requests arrive. An elevator travelling upward
could repeatedly reverse direction to satisfy newly assigned
nearby requests, resulting in an inefficient and inconvenient
travelling experience.

Instead, I decided to continue travelling in the current direction,
servicing  requests along the way, before deciding whether to become idle or reverse direction based on pending requests.

