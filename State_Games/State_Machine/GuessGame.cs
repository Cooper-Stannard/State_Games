using System;
using System.Threading;

class GuessGame : State
{
    public override void Handle()
    {
        Random rand = new Random(); // Random number generator
        int guess = 0; // User's guess
        string welcome = "Guess a number between 1 and 100";
        int num = rand.Next(1, 100); // Random number to guess
        Console.WriteLine(welcome);

        int i = 0; // Number of attempts

        while (guess != num)
        {
            try
            { 
                guess = Convert.ToInt32(Console.ReadLine()); // Read user input

                if (guess > num) // Check if guess is too high
                {
                    Console.WriteLine("Too High");
                }
                else if (guess < num) // Check if guess is too low
                {
                    Console.WriteLine("Too Low");
                }
            }
            catch
            {
                Console.WriteLine("Guess must be a number"); // Handle non-numeric input
                i--;
            }

            i++; // Increment attempt counter
        }
        Console.WriteLine("You won!");
        Console.WriteLine("Congrats, it took you " + i + " tries!");
        Console.CursorVisible = false; // Hide the cursor for visual polish

        Thread.Sleep(3000); // Pause for 3 seconds
        this._context.TransitionTo(new MineSweeper()); // Transition to the next game
    }
}