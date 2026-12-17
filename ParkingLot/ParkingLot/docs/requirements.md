# Parking Lot System

## Problem Statement

Design a parking lot system where different types of vehicles can park,
and the system manages spot assignment and calculates fees upon exit.

## Requirements

1. Vehicle arrives → system assigns a compatible spot and issues a
   ticket → vehicle parks → vehicle exits → ticket is validated →
   fee is calculated → spot is freed.

2. Spots:
   - Spots are matched exactly by type/size (Motorcycle, Compact, Large).
     No fallback to larger spots.
   - All spots are either occupied or available.
   - If multiple compatible spots are available, pick any available spot.

3. The number of parking spots and their distribution by type are fixed at construction time.

4. A ticket is issued at entry and contains:
   - A unique ticket ID.
   - The assigned parking spot.
   - The vehicle type.
   - The entry time.

   On exit, the system validates that the ticket exists among active
   tickets. Invalid and previously used tickets are rejected.

5. Fee calculation:
   - Fee = ceil(hours_parked) × hourly_rate.
   - The hourly rate is fixed and the same for all vehicle types.
   - Parking duration is always rounded up to the nearest full hour.

6. Throw exceptions for failure cases:
   - No available compatible parking spot.
   - Invalid or previously used ticket.

## Out of Scope

- Maintenance mode or reserved-but-empty spots.
- Payment processing (only fee calculation is in scope).
- Historical ticket management.
- Physical gate hardware.
- UI.