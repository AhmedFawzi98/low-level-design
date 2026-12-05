namespace connect_four.src;

public class Board
{
    private DiscColor?[,] _cells;
    private const int Rows = 6;
    private const int Cols = 7;

    public Board()
    {
        _cells = new DiscColor?[Rows, Cols];
    }

    public bool TryPlaceDisc(DiscColor disc, int col, out int row)
    {
        row = Rows - 1;

        if (col < 0 || col >= Cols)
            return false;

        if (_cells[0, col] != null)
            return false;

        while (row >= 0)
        {
            if (_cells[row, col] == null)
            {
                _cells[row, col] = disc;
                return true;
            }
            row--;
        }

        return false;
    }


    public bool IsWinningMove(int row, int col)
    {
        if (row < 0 || row >= Rows || col < 0 || col >= Cols)
            return false;

        var disc = _cells[row, col];
        if (disc == null)
            return false;

        //down, left, down left, down right
        int[] dr = { 1, 0, 1, 1 };
        int[] dc = { 0, -1, -1, 1 };

        int connectedCount = 1;

        //loop on directions
        for (int d = 0; d < 4; d++)
        {
            //count direction
            connectedCount += CountInDirection(row, col, dr[d], dc[d], disc.Value);
            //count oppsoite direction
            connectedCount += CountInDirection(row, col, -dr[d], -dc[d], disc.Value);

            if (connectedCount >= 4)
                return true;

            connectedCount = 1;
        }

        return false;
    }

    public bool IsFull()
    {
        for(int col = 0; col < Cols; col++)
        {
            if (_cells[0, col] == null)
                return false;
        }

        return true;
    }

    public int GetRows() => Rows;

    public int GetCols() => Cols;

    private int CountInDirection(int row, int col, int dr, int dc, DiscColor disc)
    {
        int i = row + dr, j = col + dc, connectedCount = 0;

        //break on first empty or mismatch 
        while (IsInBoundary(i, j))
        {
            if (disc == _cells[i, j])
                connectedCount++;
            else
                break;

            i += dr;
            j += dc;
        }

        return connectedCount;
    }

    private bool IsInBoundary(int row, int col)
    {
        return row >= 0 && row < Rows && col >= 0 && col < Cols;
    }
}
