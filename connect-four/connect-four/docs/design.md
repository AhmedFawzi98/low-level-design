## Entities & Relationships

### Entities & Types

1. Game (orchestrator)
2. Board
3. Player
4. DiscColor (Red, Yellow)
5. GameStatus (Running, Draw, Won)

### Relationships

```text
Game   -> Board
Game   -> 2x Player
Game   -> GameStatus
Board  -> DiscColor?[,]
Player -> DiscColor
```

## Class Design

### Game

```text
class Game:
    - board: Board
    - player1: Player
    - player2: Player
    - currentPlayer: Player
    - winner: Player?
    - gameStatus: GameStatus

    + Game(player1, player2) -> void
    + TryMakeMove(player, col) -> bool
    + Restart() -> void
    + GetCurrentPlayer() -> Player
    + GetGameStatus() -> GameStatus
    + GetWinner() -> Player?
```

### Board

```text
class Board:
    - cells: DiscColor?[,]
    - rows: int = 6
    - cols: int = 7

    + Board() -> void
    + TryPlaceDisc(disc, col, out int row) -> bool
    + IsWinningMove(row, col) -> bool
    + IsFull() -> bool
    + GetRows() -> int
    + GetCols() -> int
```

### Player

```text
class Player:
    - color: DiscColor
    - name: string

    + Player(name, discColor) -> void
    + GetName() -> string
    + GetColor() -> DiscColor
```

### DiscColor

```text
enum DiscColor:
    Red,
    Yellow
```

### GameStatus

```text
enum GameStatus:
    Running,
    Draw,
    Won
```


## Thoughts & Trade-offs

1. **Current Player & Winner:** I kept `currentPlayer` non-nullable and
   added an explicit nullable `winner` to avoid unnecessary null checks
   and make the game result explicit with minimal extra state.

2. **TryMakeMove:** I preferred accepting `Player` and column rather than
   `DiscColor`. Game knows about players, while Board only knows about
   discs. Passing the player as a parameter allows explicit validation
   of whose turn it is.

3. **Column Helper Array:** I thought of adding extra state to the Board
   class (`columnLastOccupiedRow`). However, scanning at most 6 rows is
   negligible compared to maintaining additional state. For a
   variable-sized board, it could be worth it.

4. **TryPlaceDisc:** I preferred `TryPlaceDisc(discColor, col, out row)`
   over separate `CanPlaceDisc()` and `PlaceDisc()` methods. It
   encapsulates validation and placement and avoids calling-order
   dependencies (temporal coupling).

5. **Game Status:** I kept the responsibility of managing game status
   in Game. Board detects winning connections and whether it is full,
   while Game interprets these results and updates the game status.
   Board doesn't know about the game lifecycle; it only knows about
   the state of the board.