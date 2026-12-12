## Problem Statement

Design an elevator control system for a building. The system should
handle multiple elevators and floor requests, and move elevators
efficiently to service those requests.

## Requirements

1. system is fixed size, 10 floors (0-9) and 3 elevators.

2. Users interact with the system in two ways:
    a. a hall call from a floor (requesting an elevator going Up or Down) and system decides which elevator responds to hall calls and user has no control over which elevator responds.
       that request is satsified by an elevator reaching requesting user floor.
    b. a cabin request once inside elevator (selecting a destination floor, no direction) and multiple floors can be selected at same time, that request is satsified by elevator reaching the requested floor.        
3. system should handle multiple pending hall calls and multiple cabin requests simultaneously within a single time step 
   as every elevator moves one floor per step, and any pending requests are processed within that step.
   it's a controlled simulation not an event driven control system.

4. system should handle failures by rejecting them (return false), such as:
       a. wrong hall request direction rather than UP or DOWN.
       b. invalid hall request with Up direction at last floor 
       c. invalid hall request with Down direction at first floor 
       d. invalid floors for cabin requests (out of range) 
   and some failures are no-op: like requesting the floor user already at.

5. goal is efficient dispatching and usage of elevators, not strictly minimizing any single user's wait time


## Out of Scope

- Elevator capacity (weight limits/passenger count).
- Maintenance mode and elevator failures.
- Door mechanics and door state management.
- Event-driven control systems.
- UI.