## Problem Statement

Design a locker system like Amazon Locker where delivery drivers can deposit packages and customers 

## Functional Requirements

1. A delivery employee arrives at a locker station, selects a package size,
   and deposits the package into an available compartment.

2. The locker station has a fixed, pre-configured number of compartments
   across three sizes: Small, Medium, and Large.
   The number of compartments per size is configurable.
   - If no compartment of the matching size is available at deposit time,
     the deposit is rejected.
   - Packages must match compartment size exactly, no fallback to a
     larger size.

3. The system assigns a unique access code tied to that package.
   - Each package gets exactly one access code.
   - Access codes expire after 7 days.
   - Expired codes are rejected, but the package stays in the compartment
     until staff manually removes it.
   - An expired access code does not mean the compartment is available.

4. Staff can clean up compartments containing packages that have not been
   retrieved by customers within 7 days.
   - Staff can only clear expired compartments, not compartments with
     valid access codes.
   - After staff clears an expired compartment, the compartment becomes
     available again, and its access code is invalidated.

5. A customer arrives, enters their access code, and if valid, the
   corresponding compartment opens and they retrieve their package.
   - After successful customer retrieval, the compartment becomes
     available again, and its access code is invalidated.

6. Error handling:
   - When a deposit is attempted with no available compartment of the
     matching size, it is rejected.
   - When a customer enters an invalid or expired access code,
     it is rejected.
   - Each case has specific user feedback.

## Out of Scope

- Customer notifications.
- Delivery employee assignment and routing.
- Lockout after failed access code attempts.
- UI.
