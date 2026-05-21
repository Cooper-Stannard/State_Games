using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

class BlackJack : State
{
    public override void Handle()
    {
        int _playerScore = 0, _dealerScore = 0; // Initialize scores

        Console.CursorVisible = false; // Hide the cursor
        Console.WriteLine("-- BlackJack --");
        Console.WriteLine("Rules:\n" + // Display game rules
            "1. The hand closest to 21 wins.\n" +
            "2. You may choose to 'hit' (draw a card) or 'stand' (end your turn).\n" +
            "3. If you or the dealer exceeds 21, it's considered a 'bust,' and their opponent automatically wins.\n" +
            "4. The dealer will stop drawing cards once their score reaches or exceeds 17.\n");

        Console.WriteLine("Press any key to start...");
        Console.ReadKey(true);
        BlackJackGame game = new BlackJackGame();
        game.StartGame();

        while (true) // Main game loop
        {
            if (game.Winner == "Player")
            {
                _playerScore++;
            }
            else if (game.Winner == "Dealer")
            {
                _dealerScore++;
            }

            Console.WriteLine($"\nScore: Player {_playerScore} - Dealer {_dealerScore}");

            if (game.Winner == "Player")
            {
                Thread.Sleep(3000);
                break; // Exit the game
            }
            else
            {
                Console.WriteLine("\nPress any key to play again.");
                Console.ReadKey(true);
                game.StartGame(); // Start a new game
            }
        }
        this._context.TransitionTo(new GuessGame()); // Transition to the next game
    }
}

/// <summary>
/// Game class that manages the game state, including the player, dealer, and deck.
/// </summary>
public class BlackJackGame
{
    #region Properties
    public Player Player { get; set; }
    public Dealer Dealer { get; set; }
    public Deck Deck { get; set; }
    public string Winner { get; set; }
    public bool IsGameOver { get; set; }
    #endregion

    public BlackJackGame()
    {
        Deck = new Deck();
    }

    public void StartGame()
    {
        Console.Clear();
        Player = new Player();
        Dealer = new Dealer();
        IsGameOver = false;
        Deck.Shuffle();

        for (int i = 0; i < 2; i++) // Deal two cards to each player
        {
            Player.Hit(Deck.Draw());
            Dealer.Hit(Deck.Draw());
        }

        if (Player.Score >= 21 || Dealer.Score >= 21) // Check for immediate win conditions
        {
            ShowHands();

            if (Player.Score == 21) // Player starts with a natural BlackJack
            {
                DeclareWinner("Player", "Natural BlackJack! You win!");
            }
            else if (Dealer.Score == 21) // Dealer starts with a natural BlackJack
            {
                DeclareWinner("Dealer", "Natural BlackJack! The House wins.");
            }
            else // Either player busted
            {
                EndGame();
            }
        }
        else // Continue the game
        {
            GameLogic();
        }
    }

    public void GameLogic()
    {
        ShowHands();
        while (!IsGameOver) // Game loop
        {
            Console.WriteLine("Press 'H' to Hit or 'S' to Stand.");
            int errorCount = 0;

            while (true)
            {
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.H) // Player chooses to hit
                {
                    Player.Hit(Deck.Draw());
                    ShowHands();

                    if (Player.Score >= 21) // Check for bust or BlackJack
                    {
                        IsGameOver = true;
                        break;
                    }
                }
                else if (key == ConsoleKey.S) // Player chooses to stand
                {
                    DealerHit();
                    IsGameOver = true; // End the game after dealer's turn
                    break;
                }
                else if (key == ConsoleKey.Escape) // Exit the game
                {
                    Environment.Exit(0);
                }
                else
                {
                    if (++errorCount < 2)
                        Console.WriteLine("Invalid input. Please press 'H' or 'S'.");
                }
            }
        }
        EndGame();
    }

    void DealerHit()
    {
        while (Dealer.Score < 17)
        {
            Dealer.Hit(Deck.Draw());
            Thread.Sleep(1000);
            ShowHands();
        }
    }

    private void ShowHands()
    {
        Console.Clear();
        Console.WriteLine("Your Hand:");
        foreach (var card in Player.Hand)
        {
            Console.WriteLine($"{card.Rank} of {card.Suit}");
        }
        Console.WriteLine($"Total: {Player.Score} points");
        Console.WriteLine("\nDealer's Hand:");
        foreach (var card in Dealer.Hand)
        {
            Console.WriteLine($"{card.Rank} of {card.Suit}");
        }
        Console.WriteLine($"Total: {Dealer.Score} points");
    }

    private void EndGame()
    {
        if (Player.Score == Dealer.Score) // Same score
        {
            DeclareWinner("Tie", "It's a tie!");
        }
        else if (Player.Score == 21 || Dealer.Score == 21) // Check for blackjack
        {
            DeclareWinner(Player.Score == 21 ? "Player" : "Dealer", Player.Score == 21 ? "Blackjack! You win!" : "Blackjack! The House wins.");
        }
        else if (Player.Score > 21 && Dealer.Score > 21) // Both players busted
        {
            DeclareWinner("Tie", "Both players busted! It's a tie!");
        }
        else if (Player.Score > 21) // Player busted
        {
            DeclareWinner("Dealer", "You busted! The House wins.");
        }
        else if (Player.Score > Dealer.Score || Dealer.Score > 21) // Player wins
        {
            DeclareWinner("Player", Dealer.Score > 21 ? "Dealer busted! You win!" : "You win!");
        }
        else // Dealer wins
        {
            DeclareWinner("Dealer", "The House wins.");
        }
    }

    private void DeclareWinner(string winner, string message)
    {
        if (winner == "Player")
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        else if (winner == "Dealer")
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        else if (winner == "Tie")
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }

        Console.WriteLine($"\n{message}");
        Winner = winner;
        Console.ResetColor();
    }
}

/// <summary>
/// Base class for Player and Dealer.
/// </summary>
public abstract class Participant
{
    public Participant()
    {
        Hand = new List<Card>();
        Score = 0;
    }

    #region Properties
    public int Score { get; set; }
    public List<Card> Hand { get; set; }
    #endregion

    public void Hit(Card card) // Add a card to the hand and update the score
    {
        if (card.Rank == "A" && Score + card.Value > 21)
        {
            card = new Card(card.Suit, "1"); // Treat Ace as 1 if it would cause a bust
        }
        Hand.Add(card);
        Score += card.Value;
    }
}

public class Player : Participant
{
    public Player()
    {
        Hand = new List<Card>();
    }
}

public class Dealer : Participant
{
    public Dealer()
    {
        Hand = new List<Card>();
    }
}

/// <summary>
/// Deck class that represents a standard deck of cards.
/// </summary>
public class Deck
{
    public Deck()
    {
        Cards = new List<Card>();
        string[] suits = { "Hearts", "Diamonds", "Clubs", "Spades" };
        string[] ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King", "Ace" };
        foreach (var suit in suits) // Create a new suit
        {
            foreach (var rank in ranks) // Create a new rank for each suit
            {
                Cards.Add(new Card(suit, rank));
            }
        }
    }

    #region Properties
    public List<Card> Cards { get; set; }
    public int Count => Cards.Count;
    #endregion

    public void Shuffle()
    {
        Random rand = new Random();
        Cards = Cards.OrderBy(c => rand.Next()).ToList(); // Shuffle the deck
    }

    public Card Draw()
    {
        Card card = Cards.FirstOrDefault(); // Draw the top card
        Cards.Remove(card);
        return card;
    }
}

/// <summary>
/// Card class that represents a single playing card.
/// </summary>
/// <returns>
/// The value of the card depending on its rank.
/// </returns>
public class Card
{
    public Card(string suit, string rank)
    {
        Suit = suit;
        Rank = rank;
    }

    #region Properties
    public string Suit { get; set; }
    public string Rank { get; set; }
    #endregion

    public int Value // The value of the card based on its rank
    {
        get
        {
            if (Rank == "Ace")
                return 11;
            else if (Rank == "King" || Rank == "Queen" || Rank == "Jack")
                return 10;
            else
                return int.Parse(Rank); // Convert rank to integer
        }
    }
}