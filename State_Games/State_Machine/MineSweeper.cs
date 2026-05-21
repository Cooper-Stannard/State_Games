using System;
using System.Threading;

class MineSweeper : State
{
    int row, column;
    bool isGameOver = false;
    string[,] gridSeen;
    int[,] gridValues;

    public override void Handle()
    {
        StartGame(); // Initialize the game state
        Console.WriteLine("This is Minesweeper!");
        Console.WriteLine("Rules:\n" +
            "1. There are 4 mines in this 5x5 grid. You need to clear all the squares that aren't mines to locate the mines.\n" +
            "2. A non-mine square will reveal an integer that indicates how many mines are in its immediate vicinity.\n" +
            "3. If a square is touching three mines, it will show a '3'.\n");
        DisplayBoard();
        Console.Write("Enter a coordinate to interact with each move.\nThere are 5 rows and 5 columns. Denoted as 1-5. Example: 2,4.\n");

        while (!isGameOver)
        {
            Console.Write("\nEnter a coordinate to interact with: ");
            string input = Console.ReadLine();
            playerMove(input);
            DisplayBoard();

            if (!isGameOver && CheckWin())
            {
                isGameOver = true;
                Console.WriteLine("Congratulations! You cleared all safe tiles!");
                Thread.Sleep(3000); // Pause for 3 seconds
            }
        }
        this._context.TransitionTo(new Exit()); // Transition to Exit state
    }

    public void playerMove(string input)
    {
        if (string.IsNullOrWhiteSpace(input) || input.Length < 3 || !input.Contains(",")) // Check for valid input
        {
            Console.WriteLine("Invalid input, try again. Should be row,column (1-5,1-5). Ex: 2,4");
            return;
        }

        var parts = input.Split(',');
        if (parts.Length != 2 ||
            !int.TryParse(parts[0], out row) ||
            !int.TryParse(parts[1], out column) ||
            row < 0 || row > 5 || column < 0 || column > 5)
        {
            Console.WriteLine("Invalid input, try again. Should be row,column (0-4,0-4). Ex: 0,2");
            return;
        }

        row -= 1; // Adjust for 0-based index
        column -= 1; // Adjust for 0-based index

        if (gridValues[row, column] == -1)
        {
            isGameOver = true;
            Console.WriteLine("BOOOOM!\nYOU HIT A MINE!\n");
            gridSeen[row, column] = Convert.ToString(gridValues[row, column]); // Reveal the mine
            DisplayBoard();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            StartGame(); // Restart the game
        }
        else
            Reveal(row, column);
    }

    public void Reveal(int r, int c)
    {
        if (r < 0 || r > 4 || c < 0 || c > 4) // Check bounds
            return;

        if (gridSeen[r, c] != "X") // Already revealed
            return;

        gridSeen[r, c] = Convert.ToString(gridValues[r, c]); // Reveal the square

        if (gridValues[r, c] != 0) // If it's not empty, don't reveal adjacent squares
            return;

        Reveal(r - 1, c);
        Reveal(r + 1, c);
        Reveal(r, c - 1);
        Reveal(r, c + 1);
        Reveal(r - 1, c - 1);
        Reveal(r - 1, c + 1);
        Reveal(r + 1, c - 1);
        Reveal(r + 1, c + 1);
    }

    public void DisplayBoard()
    {
        for (int r = 0; r < 5; r++)
        {
            for (int c = 0; c < 5; c++)
            {
                Console.Write(gridSeen[r, c] + " ");
            }
            Console.WriteLine();
        }
    }

    public bool CheckWin()
    {
        for (int r = 0; r < 5; r++)
        {
            for (int c = 0; c < 5; c++)
            {
                if (gridValues[r, c] != -1 && gridSeen[r, c] == "X")
                    return false;
            }
        }
        return true;
    }

    private void StartGame()
    {
        Console.Clear();
        isGameOver = false;

        gridSeen = new string[5, 5];
        gridValues = new int[5, 5];

        for (int r = 0; r < 5; r++)
        {
            for (int c = 0; c < 5; c++)
            {
                gridSeen[r, c] = "X";
                gridValues[r, c] = 0;
            }
        }

        Random rng = new Random(); // Random number generator
        int minesPlaced = 0;
        while (minesPlaced < 4) // Place 4 mines
        {
            int rRow = rng.Next(0, 5);
            int rCol = rng.Next(0, 5);

            if (gridValues[rRow, rCol] != -1)
            {
                gridValues[rRow, rCol] = -1;
                minesPlaced++;
            }
        }

        for (int r = 0; r < 5; r++) // Loop through each row
        {
            for (int c = 0; c < 5; c++) // Loop through each column
            {
                if (gridValues[r, c] == -1)
                {
                    if (r != 0 && gridValues[r - 1, c] != -1)
                        gridValues[r - 1, c]++;

                    if (r != 0 && c != 0 && gridValues[r - 1, c - 1] != -1)
                        gridValues[r - 1, c - 1]++;

                    if (c != 0 && gridValues[r, c - 1] != -1)
                        gridValues[r, c - 1]++;

                    if (r != 4 && c != 0 && gridValues[r + 1, c - 1] != -1)
                        gridValues[r + 1, c - 1]++;

                    if (r != 4 && gridValues[r + 1, c] != -1)
                        gridValues[r + 1, c]++;

                    if (r != 4 && c != 4 && gridValues[r + 1, c + 1] != -1)
                        gridValues[r + 1, c + 1]++;

                    if (c != 4 && gridValues[r, c + 1] != -1)
                        gridValues[r, c + 1]++;

                    if (r != 0 && c != 4 && gridValues[r - 1, c + 1] != -1)
                        gridValues[r - 1, c + 1]++;
                }
            }
        }
    }
}