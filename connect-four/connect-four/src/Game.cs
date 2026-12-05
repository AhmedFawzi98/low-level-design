namespace connect_four.src;

public class Game
{
    private Board _board;
    private Player _player1;
    private Player _player2;
    private Player _currentPlayer;
    private Player? _winner;
    private GameStatus _gameStatus;

    public Game(Player player1, Player player2)
    {
        _player1 = player1;
        _player2 = player2;
        _currentPlayer = _player1;
        _board = new Board();
        _gameStatus = GameStatus.Running;
    }

    public bool TryMakeMove(Player player, int col)
    {
        if (player != _currentPlayer)
            return false;

        if (_gameStatus != GameStatus.Running)
            return false;

        if (!_board.TryPlaceDisc(player.GetColor(), col, out int row))
            return false;

         if(_board.IsWinningMove(row, col))
         {
            _gameStatus = GameStatus.Won;
            _winner = _currentPlayer;
         }
         else if(_board.IsFull())
         {
            _gameStatus = GameStatus.Draw;
         }
         else
         {
            _currentPlayer = _currentPlayer == _player1 
                ? _player2 
                : _player1;
         }

        return true;
    }

    public void Restart()
    {
        _board = new Board();
        _currentPlayer = _player1;
        _winner = null;
        _gameStatus = GameStatus.Running;
    }

    public Player GetCurrentPlayer() => _currentPlayer;

    public GameStatus GetGameStatus() => _gameStatus;

    public Player? GetWinner() => _winner;
}
