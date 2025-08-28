using System;
namespace BlackjackGame
{
    // Player actions available during their turn
    public enum PlayerAction
    {
        Hit,        // Request another card
        Stand,      // Keep current hand
        DoubleDown, // Double bet and take exactly one card
        Split       // Split a pair into two hands
    }
    // Represents a player in the Blackjack game
    public class Player
    {
        public string Name { get; }
        public Hand Hand { get; }
        public bool HasDoubledDown { get; private set; }
        
        // Can split if hand has exactly 2 cards of same rank
        public bool CanSplit => Hand.Cards.Count == 2 && 
                               Hand.Cards[0].Rank == Hand.Cards[1].Rank;
        public Player(string name)
        {
            Name = name;
            Hand = new Hand();
        }
        
        // Add card to player's hand - simple delegation to Hand class
        public void ReceiveCard(Card card)
        {
            Hand.AddCard(card);
        }
        
        // Reset for new round - must clear both hand and special actions
        public void ClearHand()
        {
            Hand.Clear();
            // Reset double down flag for new round
            HasDoubledDown = false;
        }
        // Simple hit/stand decision interface for basic gameplay
        public bool WantsToHit()
        {
            ConsoleUI.DisplayHand(Name, Hand);
            // Prevent further action if already busted
            if (Hand.IsBust)
                return false;
            var input = ConsoleUI.GetInput("Do you want to hit (h) or stand (s)? ", ConsoleColor.Cyan).ToLower();
            return input == "h" || input == "hit";
        }
        
        // Advanced action selection with contextual options
        public PlayerAction GetAction(bool canDoubleDown = false, bool canSplit = false)
        {
            ConsoleUI.DisplayHand(Name, Hand);
            // Auto-stand if busted to prevent infinite loops
            if (Hand.IsBust)
                return PlayerAction.Stand;
                
            // Dynamic menu based on game state and available actions
            Console.WriteLine("\nAvailable actions:");
            ConsoleUI.WriteLine("  (H)it", ConsoleColor.White);
            ConsoleUI.WriteLine("  (S)tand", ConsoleColor.White);
            
            // Double down only available on initial 2-card hand
            if (canDoubleDown && Hand.Cards.Count == 2)
            {
                ConsoleUI.WriteLine("  (D)ouble down", ConsoleColor.Yellow);
            }
            
            // Split only when holding identical rank pair
            if (canSplit && CanSplit)
            {
                ConsoleUI.WriteLine("  S(p)lit", ConsoleColor.Cyan);
            }
            while (true)
            {
                var input = ConsoleUI.GetInput("\nYour choice: ", ConsoleColor.Cyan).ToLower();
                switch (input)
                {
                    case "h" or "hit":
                        return PlayerAction.Hit;
                    case "s" or "stand":
                        return PlayerAction.Stand;
                    case "d" or "double" when canDoubleDown && Hand.Cards.Count == 2:
                        HasDoubledDown = true;
                        return PlayerAction.DoubleDown;
                    case "p" or "split" when canSplit && CanSplit:
                        return PlayerAction.Split;
                    default:
                        ConsoleUI.WriteLine("Invalid choice. Please try again.", ConsoleColor.Red);
                        break;
                }
            }
        }
        public override string ToString()
        {
            return $"{Name}: {Hand} (Value: {Hand.GetValue()})";
        }
    }
}
