# Parking Lot System — Design

## Entities & Types & Relationships

### Entities

- ParkingLot (Orchestrator)
- ParkingSpot
- Ticket

### Types

- VehicleType (Motorcycle, Compact, Large)
- ParkingSpotType (Motorcycle, Compact, Large)

### Relationships

- ParkingLot → ParkingSpot (N)
- ParkingLot → Ticket (n)
- Ticket → ParkingSpot (1)

## Class Design

### ParkingLot

```text
class ParkingLot:
    - availableParkingSpots: Dictionary<ParkingSpotType, ConcurrentQueue<ParkingSpot>>
    - activeTickets: ConcurrentDictionary<string, Ticket>
    - hourlyRate: decimal

    + ParkingLot(parkingSpots, hourlyRate)
    + Enter(vehicleType) -> Ticket
    + Exit(ticketId) -> decimal
```

### ParkingSpot

```text
class ParkingSpot:
    - id: string
    - type: ParkingSpotType

    + ParkingSpot(id, type)
    + GetId() -> string
    + GetSpotType() -> ParkingSpotType
```

### Ticket

```text
class Ticket:
    - id: string
    - parkingSpot: ParkingSpot
    - vehicleType: VehicleType
    - issuedAt: DateTime

    + Ticket(id, parkingSpot, vehicleType) //Ticket sets its issuedAt internally using UTC time.
    + GetId() -> string
    + GetParkingSpot() -> ParkingSpot
    + GetVehicleType() -> VehicleType
    + GetIssuedAt() -> DateTime
```

### VehicleType

```text
enum VehicleType:
    Motorcycle,
    Compact,
    Large
```


### ParkingSpotType

```text
enum ParkingSpotType:
    Motorcycle,
    Compact,
    Large
```


## Thoughts & Trade-offs

### 1. Vehicle as an Entity

I decided that Vehicle does not deserve an entity in our system.
The vehicle is external to the system, and we only care about their type/size to assign compatible parking spots.
so VehicleType enum is enough.

### 2. VehicleType vs ParkingSpotType

I chose to use two separate enums for clarity and separation even if values are same at the moment.

The trade-off is that I need an explicit mapping between the two 


### 3. Parking Spot Availability: Data Structures & Concurrency

I considered four approaches for managing parking spot availability.

#### Approach 1 — Derive Occupancy from Active Tickets

```text
parkingSpots: List<ParkingSpot>
activeTickets: Dictionary<string, Ticket>
```

A parking spot is considered occupied if an active ticket references it.

to find an available spot: iterate over active tickets to construct a set of occupied parking spot IDs.
and Iterate over parking spots to find a compatible spot whose ID is not in the occupied set.

Time of finding a spot -> O(t + n). -> (total number of parking spots. + number of active tickets.)
Releasing a spot: O(1) average, by removing its active ticket.

No redundant occupancy state that needs to be kept in sync. 
but the problems are:
    - occupancy is computed repeatedly for every entry operation. (acceptable for small/med size)
    - active tickets and parking spots are coupled, finding an available spot and registering its ticket must be synchronized as one compound operation.
      as we can't iterate on a collection while being modifed by another thread.
      so we would have to use coarse grain lock. 


#### Approach 2 — List of Spots + Occupied Spots HashSet

```text
parkingSpots: List<ParkingSpot>
occupiedParkingSpotIds: HashSet<string>
activeTickets: Dictionary<string, Ticket>
```

Instead of deriving occupancy from active tickets every time, I can maintain a separate HashSet containing occupied spot IDs.

To find and claim a spot: iterate over parking spots, check whether the spot type is compatible,
check whether its ID exists in the occupied HashSet, add the selected spot ID to the occupied HashSet.

Time of finding a spot: O(n).
Checking the occupancy of a specific spot: O(1) average.
Releasing a spot: O(1) average.

That avoids repeatedly scanning active tickets. so its lookup optimized and we separate tickets from occupied spots so we can lock each on its own for concurrency or even use a concurrent diciotnary for tickets and a lock for finding and adding to occupied set 
This reduces lock contention because another thread can start claiming a spot while the previous thread registers its ticket.
but that coems at the cost of an additioanl HashSet which is redundant state needs to be kept in sync


#### Approach 3 — Grouped Lists + Occupied Spots HashSet

```text
parkingSpotsPerType: Dictionary<ParkingSpotType, List<ParkingSpot>>
occupiedParkingSpotIds: HashSet<string>
activeTickets: Dictionary<string, Ticket>
```

This builds on Approach 2 by grouping parking spots by type.

Instead of scanning all parking spots, I can directly access the collection of compatible spots and search only within it.

so time of finding spot becomes O(k). Where k is the number of parking spots of the requested type.

and for concurrency, dictionary and its lists are fixed at construction time, so concurrent reads do not require synchronization.

However, because all spot types share the same occupied HashSet,
the same occupancy lock is still required while finding and claiming a spot.

the practical performance improvement might be insignificant for a parking lot containing hundreds or even a few thousand spots.

#### Approach 4 — Grouped Available Parking Spot Queues (Selected Approach)

```text
availableParkingSpots: Dictionary<ParkingSpotType, ConcurrentQueue<ParkingSpot>>
activeTickets: ConcurrentDictionary<string, Ticket>
```

Instead of maintaining all parking spots and separately tracking
which ones are occupied, I can maintain only the available parking spots, grouped by type.
and requiremnts doesn't lsit we have to provide all spots for client or anything liek that.

To claim a spot: Access the queue corresponding to the required spot type, dequeue an available parking spot.
To release a spot: Enqueue the parking spot back into its corresponding queue.

Time for finding a spot: O(1)

this way, we optimzied performance, and not only that (this is a small win for parking lots with hundreds or few thousands of spots)
but the main advantage is concurrency handling is simpler, as different vehicle types can concurrently find a spot, they don't compete.
and even the ones of same queue (same size) will not use lock based handling, concurrent queue is mostly based on lock free CAS operations (mostly..)

but now we have only the available spots, if complete inventory access becomes necessary, I will need a separate collection containing all parking spots.
but again thats not part of our current requirements.


### 4. All Tickets vs Active Tickets

I initially considered storing all tickets, including previously used tickets, in a dictionary.

This would allow me to distinguish between Invalid tickets (tickets that do not exist.) and previously used tickets
but storing all tickets introduces unbounded memory growth.
and I would eventually need a background job with some sort of retention policy, or manual operation to clean them up.
too much complexity for minimal benefit (just to distinguish 2 types of errors)
I decided to store only active tickets. Both invalid and previously used tickets are rejected through the same failure case.