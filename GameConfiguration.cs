using System;
using System.IO;
using System.Text.Json;

namespace BlackjackGame
{
    // Manages game settings and rule configuration
    public class GameConfiguration
    {
        private const string ConfigFileName = "blackjack_config.json";
        
        // Financial settings
        public decimal InitialBankroll { get; set; } = 1000m;
        public decimal MinimumBet { get; set; } = 10m;
        public decimal MaximumBet { get; set; } = 500m;
        
        // Game rules
        public bool AllowDoubleDown { get; set; } = true;
        public bool AllowSplit { get; set; } = true;
        public bool AllowInsurance { get; set; } = true;
        public bool DealerHitsOnSoft17 { get; set; } = false;
        public decimal BlackjackPayout { get; set; } = 1.5m;  // 3:2 payout
        public int NumberOfDecks { get; set; } = 1;
        
        // Display and UI settings
        public bool UseAsciiCards { get; set; } = true;
        public bool EnableSounds { get; set; } = true;
        public int CardAnimationDelay { get; set; } = 500;    // milliseconds
        
        // Advanced features
        public bool ShowCardCountingHints { get; set; } = false;
        public bool AutoSave { get; set; } = true;
        public void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                File.WriteAllText(ConfigFileName, json);
                ConsoleUI.WriteLine("Configuration saved.", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                ConsoleUI.WriteLine($"Could not save configuration: {ex.Message}", ConsoleColor.Red);
            }
        }
        public static GameConfiguration Load()
        {
            try
            {
                if (File.Exists(ConfigFileName))
                {
                    var json = File.ReadAllText(ConfigFileName);
                    var config = JsonSerializer.Deserialize<GameConfiguration>(json) ?? new GameConfiguration();
                    ConsoleUI.WriteLine("Configuration loaded.", ConsoleColor.Green);
                    return config;
                }
            }
            catch (Exception ex)
            {
                ConsoleUI.WriteLine($"Could not load configuration: {ex.Message}", ConsoleColor.Red);
            }
            // Create default configuration file
            var defaultConfig = new GameConfiguration();
            defaultConfig.Save();
            return defaultConfig;
        }
        public void ConfigureSettings()
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.DisplayTitle("Game Configuration");
                Console.WriteLine("1. Betting Settings");
                Console.WriteLine("2. Game Rules");
                Console.WriteLine("3. Display Options");
                Console.WriteLine("4. Reset to Defaults");
                Console.WriteLine("5. Back to Main Menu");
                var choice = ConsoleUI.GetInput("\nSelect option: ", ConsoleColor.Cyan);
                switch (choice)
                {
                    case "1":
                        ConfigureBettingSettings();
                        break;
                    case "2":
                        ConfigureGameRules();
                        break;
                    case "3":
                        ConfigureDisplayOptions();
                        break;
                    case "4":
                        ResetToDefaults();
                        break;
                    case "5":
                        Save();
                        return;
                    default:
                        ConsoleUI.WriteLine("Invalid option.", ConsoleColor.Red);
                        break;
                }
            }
        }
        private void ConfigureBettingSettings()
        {
            Console.Clear();
            ConsoleUI.DisplaySection("Betting Settings");
            Console.WriteLine($"1. Initial Bankroll: ${InitialBankroll}");
            Console.WriteLine($"2. Minimum Bet: ${MinimumBet}");
            Console.WriteLine($"3. Maximum Bet: ${MaximumBet}");
            Console.WriteLine($"4. Blackjack Payout: {BlackjackPayout}:1");
            Console.WriteLine("5. Back");
            var choice = ConsoleUI.GetInput("\nSelect setting to modify: ", ConsoleColor.Cyan);
            switch (choice)
            {
                case "1":
                    if (decimal.TryParse(ConsoleUI.GetInput("Enter initial bankroll: $", ConsoleColor.Cyan), out var bankroll))
                        InitialBankroll = Math.Max(100, bankroll);
                    break;
                case "2":
                    if (decimal.TryParse(ConsoleUI.GetInput("Enter minimum bet: $", ConsoleColor.Cyan), out var minBet))
                        MinimumBet = Math.Max(1, minBet);
                    break;
                case "3":
                    if (decimal.TryParse(ConsoleUI.GetInput("Enter maximum bet: $", ConsoleColor.Cyan), out var maxBet))
                        MaximumBet = Math.Max(MinimumBet, maxBet);
                    break;
                case "4":
                    if (decimal.TryParse(ConsoleUI.GetInput("Enter blackjack payout ratio (e.g., 1.5 for 3:2): ", ConsoleColor.Cyan), out var payout))
                        BlackjackPayout = Math.Max(1, payout);
                    break;
            }
        }
        private void ConfigureGameRules()
        {
            Console.Clear();
            ConsoleUI.DisplaySection("Game Rules");
            Console.WriteLine($"1. Allow Double Down: {(AllowDoubleDown ? "Yes" : "No")}");
            Console.WriteLine($"2. Allow Split: {(AllowSplit ? "Yes" : "No")}");
            Console.WriteLine($"3. Allow Insurance: {(AllowInsurance ? "Yes" : "No")}");
            Console.WriteLine($"4. Dealer Hits on Soft 17: {(DealerHitsOnSoft17 ? "Yes" : "No")}");
            Console.WriteLine($"5. Number of Decks: {NumberOfDecks}");
            Console.WriteLine("6. Back");
            var choice = ConsoleUI.GetInput("\nSelect rule to modify: ", ConsoleColor.Cyan);
            switch (choice)
            {
                case "1":
                    AllowDoubleDown = !AllowDoubleDown;
                    break;
                case "2":
                    AllowSplit = !AllowSplit;
                    break;
                case "3":
                    AllowInsurance = !AllowInsurance;
                    break;
                case "4":
                    DealerHitsOnSoft17 = !DealerHitsOnSoft17;
                    break;
                case "5":
                    if (int.TryParse(ConsoleUI.GetInput("Enter number of decks (1-8): ", ConsoleColor.Cyan), out var decks))
                        NumberOfDecks = Math.Clamp(decks, 1, 8);
                    break;
            }
        }
        private void ConfigureDisplayOptions()
        {
            Console.Clear();
            ConsoleUI.DisplaySection("Display Options");
            Console.WriteLine($"1. Use ASCII Card Art: {(UseAsciiCards ? "Yes" : "No")}");
            Console.WriteLine($"2. Enable Sound Effects: {(EnableSounds ? "Yes" : "No")}");
            Console.WriteLine($"3. Card Animation Delay: {CardAnimationDelay}ms");
            Console.WriteLine($"4. Show Card Counting Hints: {(ShowCardCountingHints ? "Yes" : "No")}");
            Console.WriteLine($"5. Auto-Save Progress: {(AutoSave ? "Yes" : "No")}");
            Console.WriteLine("6. Back");
            var choice = ConsoleUI.GetInput("\nSelect option to modify: ", ConsoleColor.Cyan);
            switch (choice)
            {
                case "1":
                    UseAsciiCards = !UseAsciiCards;
                    break;
                case "2":
                    EnableSounds = !EnableSounds;
                    break;
                case "3":
                    if (int.TryParse(ConsoleUI.GetInput("Enter animation delay (0-2000ms): ", ConsoleColor.Cyan), out var delay))
                        CardAnimationDelay = Math.Clamp(delay, 0, 2000);
                    break;
                case "4":
                    ShowCardCountingHints = !ShowCardCountingHints;
                    break;
                case "5":
                    AutoSave = !AutoSave;
                    break;
            }
        }
        private void ResetToDefaults()
        {
            var confirm = ConsoleUI.GetInput("Reset all settings to defaults? (y/n): ", ConsoleColor.Yellow).ToLower();
            if (confirm == "y" || confirm == "yes")
            {
                InitialBankroll = 1000m;
                MinimumBet = 10m;
                MaximumBet = 500m;
                AllowDoubleDown = true;
                AllowSplit = true;
                AllowInsurance = true;
                UseAsciiCards = false;
                EnableSounds = true;
                NumberOfDecks = 1;
                BlackjackPayout = 1.5m;
                DealerHitsOnSoft17 = false;
                CardAnimationDelay = 500;
                ShowCardCountingHints = false;
                AutoSave = true;
                ConsoleUI.WriteLine("Settings reset to defaults.", ConsoleColor.Green);
                Save();
            }
        }
    }
}
