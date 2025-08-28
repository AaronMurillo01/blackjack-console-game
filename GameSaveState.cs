using System;
using System.IO;
using System.Text.Json;

namespace BlackjackGame
{
    // Session persistence for mid-game saves and resume functionality
    public class GameSaveState
    {
        private const string SaveFileName = "blackjack_save.json";
        
        // Core state that must be preserved between sessions
        public decimal Bankroll { get; set; }
        public DateTime SaveTime { get; set; }
        
        // Session-specific metrics (reset on new game)
        public int RoundsPlayed { get; set; }
        public int SessionWins { get; set; }
        public int SessionLosses { get; set; }
        public int SessionPushes { get; set; }
        public decimal SessionHighBankroll { get; set; }
        // Serialize current state to JSON file for session recovery
        public void Save()
        {
            try
            {
                // Timestamp for save validation and debugging
                SaveTime = DateTime.Now;
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions 
                { 
                    WriteIndented = true  // Human-readable format for debugging
                });
                File.WriteAllText(SaveFileName, json);
            }
            catch (Exception ex)
            {
                // Non-critical failure - game can continue without save
                ConsoleUI.WriteLine($"Could not save game: {ex.Message}", ConsoleColor.DarkYellow);
            }
        }
        public static GameSaveState? Load()
        {
            try
            {
                if (File.Exists(SaveFileName))
                {
                    var json = File.ReadAllText(SaveFileName);
                    return JsonSerializer.Deserialize<GameSaveState>(json);
                }
            }
            catch (Exception ex)
            {
                ConsoleUI.WriteLine($"Could not load saved game: {ex.Message}", ConsoleColor.DarkYellow);
            }
            return null;
        }
        public static void Delete()
        {
            try
            {
                if (File.Exists(SaveFileName))
                {
                    File.Delete(SaveFileName);
                }
            }
            catch
            {
                // Ignore errors when deleting
            }
        }
        public string GetDescription()
        {
            var timeSince = DateTime.Now - SaveTime;
            var timeString = timeSince.TotalDays >= 1 
                ? $"{(int)timeSince.TotalDays} days ago" 
                : timeSince.TotalHours >= 1 
                    ? $"{(int)timeSince.TotalHours} hours ago" 
                    : $"{(int)timeSince.TotalMinutes} minutes ago";
            return $"Saved {timeString} - Bankroll: ${Bankroll:N2} - Rounds: {RoundsPlayed}";
        }
    }
}
