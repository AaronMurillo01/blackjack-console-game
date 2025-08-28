using System;
using System.Collections.Generic;
using System.Text;

namespace BlackjackGame
{
    // Advanced ASCII art card rendering with color support and proper alignment
    public static class CardDisplay
    {
        // Unicode suit symbols for authentic card appearance
        private static readonly Dictionary<Suit, string> SuitSymbols = new()
        {
            { Suit.Hearts, "♥" },
            { Suit.Diamonds, "♦" },
            { Suit.Clubs, "♣" },
            { Suit.Spades, "♠" }
        };
        
        // Compact rank representations for card display
        private static readonly Dictionary<Rank, string> RankSymbols = new()
        {
            { Rank.Ace, "A" },
            { Rank.Two, "2" },
            { Rank.Three, "3" },
            { Rank.Four, "4" },
            { Rank.Five, "5" },
            { Rank.Six, "6" },
            { Rank.Seven, "7" },
            { Rank.Eight, "8" },
            { Rank.Nine, "9" },
            { Rank.Ten, "10" },  // Only rank that needs 2 characters
            { Rank.Jack, "J" },
            { Rank.Queen, "Q" },
            { Rank.King, "K" }
        };
        // Render single card with proper color coding and optional face-down display
        public static void DisplayCard(Card card, bool faceDown = false)
        {
            if (faceDown)
            {
                DisplayFaceDownCard();
                return;
            }
            
            var suit = SuitSymbols[card.Suit];
            var rank = RankSymbols[card.Rank];
            // Red suits vs black suits for authentic card coloring
            var color = (card.Suit == Suit.Hearts || card.Suit == Suit.Diamonds) 
                ? ConsoleColor.Red 
                : ConsoleColor.White;
            Console.ForegroundColor = color;
            // Adjust spacing for "10"
            if (rank == "10")
            {
                Console.WriteLine("┌─────────┐");
                Console.WriteLine($"│{rank}       │");
                Console.WriteLine("│         │");
                Console.WriteLine($"│    {suit}    │");
                Console.WriteLine("│         │");
                Console.WriteLine($"│       {rank}│");
                Console.WriteLine("└─────────┘");
            }
            else
            {
                Console.WriteLine("┌─────────┐");
                Console.WriteLine($"│{rank}        │");
                Console.WriteLine("│         │");
                Console.WriteLine($"│    {suit}    │");
                Console.WriteLine("│         │");
                Console.WriteLine($"│        {rank}│");
                Console.WriteLine("└─────────┘");
            }
            Console.ResetColor();
        }
        private static void DisplayFaceDownCard()
        {
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("┌─────────┐");
            Console.WriteLine("│░░░░░░░░░│");
            Console.WriteLine("│░░░░░░░░░│");
            Console.WriteLine("│░░░░░░░░░│");
            Console.WriteLine("│░░░░░░░░░│");
            Console.WriteLine("│░░░░░░░░░│");
            Console.WriteLine("└─────────┘");
            Console.ResetColor();
        }
        public static void DisplayHand(IReadOnlyList<Card> cards, bool hideSecondCard = false)
        {
            if (cards.Count == 0) return;
            // Build each line for all cards
            var allCardLines = new string[cards.Count][];
            for (int i = 0; i < cards.Count; i++)
            {
                allCardLines[i] = GetCardLines(cards[i], hideSecondCard && i == 1);
            }
            // Display each line across all cards
            for (int lineIndex = 0; lineIndex < 7; lineIndex++)
            {
                // Render each card horizontally aligned for this line
                for (int cardIndex = 0; cardIndex < cards.Count; cardIndex++)
                {
                    // Dynamic color assignment based on card properties
                    if (hideSecondCard && cardIndex == 1)
                    {
                        // Face-down cards use muted color to indicate hidden state
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                    }
                    else
                    {
                        // Standard color coding: red suits vs black suits
                        var color = (cards[cardIndex].Suit == Suit.Hearts || cards[cardIndex].Suit == Suit.Diamonds) 
                            ? ConsoleColor.Red 
                            : ConsoleColor.White;
                        Console.ForegroundColor = color;
                    }
                    
                    // Output the current line segment for this card
                    Console.Write(allCardLines[cardIndex][lineIndex]);
                    
                    // Add consistent spacing between cards for proper alignment
                    if (cardIndex < cards.Count - 1)
                    {
                        Console.ResetColor();
                        Console.Write("  "); // Two spaces between cards for readability
                    }
                }
                Console.ResetColor();
                Console.WriteLine();
            }
        }
        private static string[] GetCardLines(Card card, bool faceDown = false)
        {
            if (faceDown)
            {
                return new[]
                {
                    "┌─────────┐",
                    "│░░░░░░░░░│",
                    "│░░░░░░░░░│",
                    "│░░░░░░░░░│",
                    "│░░░░░░░░░│",
                    "│░░░░░░░░░│",
                    "└─────────┘"
                };
            }
            var suit = SuitSymbols[card.Suit];
            var rank = RankSymbols[card.Rank];
            if (rank == "10")
            {
                return new[]
                {
                    "┌─────────┐",
                    $"│{rank}       │",
                    "│         │",
                    $"│    {suit}    │",
                    "│         │",
                    $"│       {rank}│",
                    "└─────────┘"
                };
            }
            else
            {
                return new[]
                {
                    "┌─────────┐",
                    $"│{rank}        │",
                    "│         │",
                    $"│    {suit}    │",
                    "│         │",
                    $"│        {rank}│",
                    "└─────────┘"
                };
            }
        }
        // Removed DisplayColoredLine method - replaced with simpler approach in DisplayHand
        public static void DisplayLogo()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"
 ____  _            _    _            _    
|  _ \| |          | |  (_)          | |   
| |_) | | __ _  ___| | ___  __ _  ___| | __
|  _ <| |/ _` |/ __| |/ / |/ _` |/ __| |/ /
| |_) | | (_| | (__|   <| | (_| | (__|   < 
|____/|_|\__,_|\___|_|\_\ |\__,_|\___|_|\_\
                       _/ |                 
                      |__/                  ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("            ♠ ♥ ♦ ♣");
            Console.ResetColor();
        }
    }
}
