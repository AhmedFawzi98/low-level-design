## Problem Statement

Design a two-player Connect Four game. Players take turns dropping
discs into a 7-column, 6-row board. The first player to connect four
of their own discs vertically, horizontally, or diagonally wins.

## Functional Requirements

1. The game supports two players, each assigned a disc color (Red or Yellow).
2. Players take turns placing discs on a 7-column, 6-row board.
3. The current player selects a column, and the disc falls into the lowest available row in that column.
4. A player wins by connecting four consecutive discs of their own color horizontally, vertically, or diagonally.
5. The game ends when:
   - A player wins.
   - The board is full and neither player has won (draw).
6. Invalid moves must be rejected by returning `false`, without
   changing the board, current player, or game state:
   - Selecting an out-of-bounds column.
   - Placing a disc in a full column.
   - Making a move out of turn.
   - Making a move after the game has ended.

## Out of Scope

- UI.
- Configurable board dimensions (NxN).
- Computer opponents.
- Undo/Redo functionality.