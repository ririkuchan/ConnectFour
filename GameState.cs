using System.Drawing;

namespace ConnectFour;

public class GameState
{
    static GameState()
    {
        CalculateWinningPlaces();
    }

    /// <summary>
    /// State of the board - 0 = empty, 1 = Player 1, 2 = Player 2
    /// </summary>
    public int[] Board { get; private set; } = new int[42];

    /// <summary>
    /// 1 = Player 1, 2 = Player 2
    /// </summary>
    public int PlayerTurn { get; private set; } = 1;

    public int CurrentTurn { get; private set; } = 0;

    public static readonly List<int[]> WinningPlaces = new();

    public static void CalculateWinningPlaces()
    {
        // Horizontal rows
        for (int row = 0; row < 6; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int index = row * 7 + col;
                WinningPlaces.Add(new int[] { index, index + 1, index + 2, index + 3 });
            }
        }

        // Vertical columns
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                int index = row * 7 + col;
                WinningPlaces.Add(new int[] { index, index + 7, index + 14, index + 21 });
            }
        }

        // Diagonal top-left to bottom-right
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int index = row * 7 + col;
                WinningPlaces.Add(new int[] { index, index + 8, index + 16, index + 24 });
            }
        }

        // Diagonal bottom-left to top-right
        for (int row = 3; row < 6; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int index = row * 7 + col;
                WinningPlaces.Add(new int[] { index, index - 6, index - 12, index - 18 });
            }
        }
    }

    /// <summary>
    /// Check whether the game is a tie (board is full)
    /// </summary>
    public bool CheckForTie()
    {
        return Board.All(x => x != 0);
    }

    /// <summary>
    /// Check for a win
    /// </summary>
    public int CheckForWin()
    {
        foreach (var place in WinningPlaces)
        {
            if (Board[place[0]] != 0 &&
                Board[place[0]] == Board[place[1]] &&
                Board[place[0]] == Board[place[2]] &&
                Board[place[0]] == Board[place[3]])
            {
                return Board[place[0]];
            }
        }

        return 0;
    }

    /// <summary>
    /// Play a piece in a column
    /// </summary>
    /// <returns>The index of the board where the piece landed, or -1 if the column is full</returns>
    public int PlayPiece(int column)
    {
        // Check if the column is valid
        if (column < 0 || column > 6)
        {
            return -1;
        }

        // Find the lowest empty row in this column
        for (int row = 5; row >= 0; row--)
        {
            int index = row * 7 + column;
            if (Board[index] == 0)
            {
                Board[index] = PlayerTurn;
                CurrentTurn++;
                
                // Switch players
                PlayerTurn = PlayerTurn == 1 ? 2 : 1;
                return index;
            }
        }

        // Column is full
        return -1;
    }

    /// <summary>
    /// Reset the game board to blank
    /// </summary>
    public void ResetBoard()
    {
        Board = new int[42];
        PlayerTurn = 1;
        CurrentTurn = 0;
    }
}