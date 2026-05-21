using System;
using System.Threading;

/// <summary>
/// State Machine Pattern
/// </summary>
class Game
{
    static void Main(string[] args)
    {
        var context = new Context(new BlackJack()); // Begin with the first state
        
        while(true)
            context.Request(); // Call the current state's Handle method
    }
}

/// <summary>
/// Manages the current state of the application
/// </summary>
class Context
{
    private State _state = null;

    public Context(State state)
    {
        this.TransitionTo(state); // Set the initial state
    }

    public void TransitionTo(State state)
    {
        Console.Clear(); // Clear the console for a fresh start
        Console.CursorVisible = false;

        if (state.GetType().Name != "Exit")
        {
            Console.WriteLine($"Loading {state.GetType().Name}...");
            Thread.Sleep(1000);
        }

        Console.Clear(); // Clear the console again
        Console.CursorVisible = true; 
        this._state = state;
        this._state.SetContext(this);
    }

    public void Request()
    {
        this._state.Handle();
    }
}

/// <summary>
/// Defines the behavior of each state
/// </summary>
abstract class State
{
    protected Context _context;

    public void SetContext(Context context)
    {
        this._context = context;
    }

    public abstract void Handle(); // Placeholder for game logic
}

class Exit : State
{
    public override void Handle()
    {
        Console.WriteLine("Exiting the game...");
        Environment.Exit(0); // Exit the application
    }
}