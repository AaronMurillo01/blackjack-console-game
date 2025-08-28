using System;

namespace BlackjackGame
{
    // Utility class for enhanced console output with colors and formatting
    public static class ConsoleUI
    {
        // Write colored text with automatic color reset
        public static void WriteLine(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        
        public static void Write(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(message);
            Console.ResetColor();
        }
        
        // Display a formatted title with border
        public static void DisplayTitle(string title)
        {
            Console.Clear();
            var border = new string('═', title.Length + 4);
            WriteLine($"╔{border}╗", ConsoleColor.Cyan);
            WriteLine($"║  {title}  ║", ConsoleColor.Cyan);
            WriteLine($"╚{border}╝", ConsoleColor.Cyan);
            Console.WriteLine();
        }
        public static void DisplaySection(string section)
        {
            Console.WriteLine();
            WriteLine($"─── {section} ───", ConsoleColor.Yellow);
            Console.WriteLine();
        }
        public static void DisplayCard(Card card)
        {
            var color = (card.Suit == Suit.Hearts || card.Suit == Suit.Diamonds) 
                ? ConsoleColor.Red 
                : ConsoleColor.White;
            Write($"{card}", color);
        }
        public static void DisplayHand(string playerName, Hand hand, bool showValue = true)
        {
            Write($"{playerName}: ", ConsoleColor.White);
            var cards = hand.Cards;
            for (int i = 0; i < cards.Count; i++)
            {
                DisplayCard(cards[i]);
                if (i < cards.Count - 1)
                    Write(", ", ConsoleColor.White);
            }
            if (showValue)
            {
                Write($" (Value: ", ConsoleColor.White);
                var value = hand.GetValue();
                var valueColor = value > 21 ? ConsoleColor.Red : 
                                value == 21 ? ConsoleColor.Green : 
                                ConsoleColor.Yellow;
                Write($"{value}", valueColor);
                Write(")", ConsoleColor.White);
                if (hand.IsBlackjack)
                {
                    Write(" - ", ConsoleColor.White);
                    Write("BLACKJACK!", ConsoleColor.Green);
                }
                else if (hand.IsBust)
                {
                    Write(" - ", ConsoleColor.White);
                    Write("BUST!", ConsoleColor.Red);
                }
            }
            Console.WriteLine();
        }
        public static void DisplayDealerFirstCard(Dealer dealer)
        {
            Write("Dealer showing: ", ConsoleColor.White);
            if (dealer.Hand.Cards.Count > 0)
            {
                DisplayCard(dealer.Hand.Cards[0]);
                Write(" and ", ConsoleColor.White);
                Write("[Hidden]", ConsoleColor.DarkGray);
            }
            Console.WriteLine();
        }
        public static string GetInput(string prompt, ConsoleColor promptColor = ConsoleColor.Cyan)
        {
            Write(prompt, promptColor);
            return Console.ReadLine() ?? "";
        }
        public static void DisplayWin(string message)
        {
            WriteLine($"🎉 {message}", ConsoleColor.Green);
        }
        public static void DisplayLoss(string message)
        {
            WriteLine($"❌ {message}", ConsoleColor.Red);
        }
        public static void DisplayPush(string message)
        {
            WriteLine($"🤝 {message}", ConsoleColor.Yellow);
        }
        public static void DisplayStats(int wins, int losses, int pushes, int blackjacks)
        {
            DisplaySection("Game Statistics");
            WriteLine($"Wins:       {wins}", ConsoleColor.Green);
            WriteLine($"Losses:     {losses}", ConsoleColor.Red);
            WriteLine($"Pushes:     {pushes}", ConsoleColor.Yellow);
            WriteLine($"Blackjacks: {blackjacks}", ConsoleColor.Magenta);
            WriteLine($"Total Games: {wins + losses + pushes}", ConsoleColor.White);
            if (wins + losses > 0)
            {
                var winRate = (double)wins / (wins + losses) * 100;
                Write("Win Rate: ", ConsoleColor.White);
                var rateColor = winRate >= 50 ? ConsoleColor.Green : ConsoleColor.Red;
                WriteLine($"{winRate:F1}%", rateColor);
            }
        }
        public static void PressAnyKey()
        {
            WriteLine("\nPress any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }
    }
}
