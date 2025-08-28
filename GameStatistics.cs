using System;
using System.IO;
using System.Text.Json;

namespace BlackjackGame
{
    // Comprehensive statistics tracking with persistent storage and analytics
    public class GameStatistics
    {
        private const string StatsFileName = "blackjack_stats.json";
        
        // Core game outcome counters
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Pushes { get; set; }
        public int Blackjacks { get; set; }
        
        // Detailed bust analysis for strategy insights
        public int PlayerBusts { get; set; }
        public int DealerBusts { get; set; }
        
        // Financial tracking for bankroll management
        public decimal TotalWinnings { get; set; }
        public decimal HighestBankroll { get; set; }
        
        // Streak tracking for psychological patterns
        public int CurrentStreak { get; set; }
        public int BestStreak { get; set; }
        
        // Calculated properties for performance analysis
        public int TotalGames => Wins + Losses + Pushes;
        // Win rate excludes pushes to show true success ratio
        public double WinRate => TotalGames > 0 ? (double)Wins / (Wins + Losses) * 100 : 0;
        // Record win with streak tracking and blackjack detection
        public void RecordWin(bool isBlackjack = false)
        {
            Wins++;
            CurrentStreak++;
            // Update best streak immediately to capture peak performance
            if (CurrentStreak > BestStreak)
                BestStreak = CurrentStreak;
            if (isBlackjack)
                Blackjacks++;
        }
        
        // Record loss with streak reset and bust analysis
        public void RecordLoss(bool playerBusted = false)
        {
            Losses++;
            // Reset streak on any loss - psychological reset point
            CurrentStreak = 0;
            if (playerBusted)
                PlayerBusts++;
        }
        public void RecordPush()
        {
            Pushes++;
            CurrentStreak = 0;
        }
        public void RecordDealerBust()
        {
            DealerBusts++;
        }
        public void UpdateHighestBankroll(decimal currentBankroll)
        {
            if (currentBankroll > HighestBankroll)
                HighestBankroll = currentBankroll;
        }
        public void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                File.WriteAllText(StatsFileName, json);
            }
            catch (Exception ex)
            {
                ConsoleUI.WriteLine($"Could not save statistics: {ex.Message}", ConsoleColor.DarkYellow);
            }
        }
        public static GameStatistics Load()
        {
            try
            {
                if (File.Exists(StatsFileName))
                {
                    var json = File.ReadAllText(StatsFileName);
                    return JsonSerializer.Deserialize<GameStatistics>(json) ?? new GameStatistics();
                }
            }
            catch (Exception ex)
            {
                ConsoleUI.WriteLine($"Could not load statistics: {ex.Message}", ConsoleColor.DarkYellow);
            }
            return new GameStatistics();
        }
        public void DisplayDetailed()
        {
            ConsoleUI.DisplaySection("Detailed Statistics");
            ConsoleUI.WriteLine($"Total Games:     {TotalGames}", ConsoleColor.White);
            ConsoleUI.WriteLine($"Wins:            {Wins}", ConsoleColor.Green);
            ConsoleUI.WriteLine($"Losses:          {Losses}", ConsoleColor.Red);
            ConsoleUI.WriteLine($"Pushes:          {Pushes}", ConsoleColor.Yellow);
            ConsoleUI.WriteLine($"Win Rate:        {WinRate:F1}%", WinRate >= 50 ? ConsoleColor.Green : ConsoleColor.Red);
            Console.WriteLine();
            ConsoleUI.WriteLine($"Blackjacks:      {Blackjacks}", ConsoleColor.Magenta);
            ConsoleUI.WriteLine($"Player Busts:    {PlayerBusts}", ConsoleColor.Red);
            ConsoleUI.WriteLine($"Dealer Busts:    {DealerBusts}", ConsoleColor.Green);
            Console.WriteLine();
            ConsoleUI.WriteLine($"Current Streak:  {CurrentStreak}", ConsoleColor.Cyan);
            ConsoleUI.WriteLine($"Best Streak:     {BestStreak}", ConsoleColor.DarkYellow);
            if (HighestBankroll > 0)
            {
                Console.WriteLine();
                ConsoleUI.WriteLine($"Highest Bankroll: ${HighestBankroll:N2}", ConsoleColor.Green);
            }
        }
    }
    public static class ConsoleColorExtensions
    {
        public const ConsoleColor Gold = ConsoleColor.DarkYellow;
    }
}
