using System;

namespace BlackjackGame
{
    // Main menu system for game navigation and options
    public class MainMenu
    {
        private readonly GameConfiguration _config;
        private readonly GameStatistics _stats;
        
        public MainMenu()
        {
            // Load saved configuration and statistics
            _config = GameConfiguration.Load();
            _stats = GameStatistics.Load();
            SoundEffects.Enabled = _config.EnableSounds;
        }
        public void Show()
        {
            while (true)
            {
                Console.Clear();
                if (_config.UseAsciiCards)
                {
                    CardDisplay.DisplayLogo();
                }
                else
                {
                    ConsoleUI.DisplayTitle("BLACKJACK");
                }
                Console.WriteLine("\n1. New Game");
                Console.WriteLine("2. Continue Last Game");
                Console.WriteLine("3. View Statistics");
                Console.WriteLine("4. Game Settings");
                Console.WriteLine("5. How to Play");
                Console.WriteLine("6. Exit");
                var choice = ConsoleUI.GetInput("\nSelect option: ", ConsoleColor.Cyan);
                SoundEffects.PlayMenuSelect();
                switch (choice)
                {
                    case "1":
                        StartNewGame();
                        break;
                    case "2":
                        ContinueGame();
                        break;
                    case "3":
                        ViewStatistics();
                        break;
                    case "4":
                        ShowSettings();
                        break;
                    case "5":
                        ShowHowToPlay();
                        break;
                    case "6":
                        Exit();
                        return;
                    default:
                        ConsoleUI.WriteLine("Invalid option. Please try again.", ConsoleColor.Red);
                        SoundEffects.PlayError();
                        Console.ReadKey(true);
                        break;
                }
            }
        }
        private void StartNewGame()
        {
            var game = new EnhancedBlackjackGame(_config);
            game.StartGame();
        }
        private void ContinueGame()
        {
            // Check if there's a saved game
            var savedGame = GameSaveState.Load();
            if (savedGame != null)
            {
                var game = new EnhancedBlackjackGame(_config);
                game.LoadState(savedGame);
                game.StartGame();
            }
            else
            {
                ConsoleUI.WriteLine("No saved game found.", ConsoleColor.Yellow);
                ConsoleUI.PressAnyKey();
            }
        }
        private void ViewStatistics()
        {
            Console.Clear();
            ConsoleUI.DisplayTitle("Career Statistics");
            // Reload latest statistics
            var currentStats = GameStatistics.Load();
            currentStats.DisplayDetailed();
            ConsoleUI.PressAnyKey();
        }
        private void ShowSettings()
        {
            _config.ConfigureSettings();
            SoundEffects.Enabled = _config.EnableSounds;
        }
        private void ShowHowToPlay()
        {
            Console.Clear();
            ConsoleUI.DisplayTitle("How to Play Blackjack");
            ConsoleUI.DisplaySection("Objective");
            Console.WriteLine("Get your hand value as close to 21 as possible without going over.");
            Console.WriteLine("Beat the dealer's hand without busting.");
            ConsoleUI.DisplaySection("Card Values");
            Console.WriteLine("• Number cards (2-10): Face value");
            Console.WriteLine("• Face cards (J, Q, K): 10 points");
            Console.WriteLine("• Ace: 11 points (automatically becomes 1 if hand would bust)");
            ConsoleUI.DisplaySection("Game Flow");
            Console.WriteLine("1. Place your bet");
            Console.WriteLine("2. Receive two cards (dealer gets one face-up, one face-down)");
            Console.WriteLine("3. Choose your action:");
            Console.WriteLine("   • Hit: Take another card");
            Console.WriteLine("   • Stand: Keep your current hand");
            Console.WriteLine("   • Double Down: Double bet and receive exactly one more card");
            Console.WriteLine("   • Split: If you have a pair, split into two hands (coming soon)");
            Console.WriteLine("4. Dealer reveals hidden card and draws until 17 or higher");
            Console.WriteLine("5. Compare hands to determine winner");
            ConsoleUI.DisplaySection("Winning Conditions");
            Console.WriteLine("• Blackjack (Ace + 10-value card): Pays 3:2");
            Console.WriteLine("• Beat dealer without busting: Pays 1:1");
            Console.WriteLine("• Dealer busts: You win");
            Console.WriteLine("• Same value as dealer: Push (tie) - bet returned");
            ConsoleUI.DisplaySection("Special Rules");
            Console.WriteLine("• Insurance: When dealer shows Ace (coming soon)");
            Console.WriteLine("• Dealer must hit on 16 or less, stand on 17 or more");
            if (_config.DealerHitsOnSoft17)
            {
                Console.WriteLine("• Dealer hits on soft 17 (Ace + 6)");
            }
            ConsoleUI.PressAnyKey();
        }
        private void Exit()
        {
            ConsoleUI.DisplaySection("Thanks for Playing!");
            Console.WriteLine("Your progress has been saved.");
            ConsoleUI.WriteLine($"Final bankroll: ${_stats.HighestBankroll:N2}", ConsoleColor.Green);
            ConsoleUI.WriteLine($"Games played: {_stats.TotalGames}", ConsoleColor.Cyan);
            if (_stats.TotalGames > 0)
            {
                ConsoleUI.WriteLine($"Win rate: {_stats.WinRate:F1}%", 
                    _stats.WinRate >= 50 ? ConsoleColor.Green : ConsoleColor.Red);
            }
            SoundEffects.PlayWin();
            ConsoleUI.PressAnyKey();
        }
    }
}
