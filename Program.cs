using System;
namespace BlackjackGame
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Set console window title
                Console.Title = "Blackjack - Enhanced Edition";
                // Initialize and show main menu
                var mainMenu = new MainMenu();
                mainMenu.Show();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}
