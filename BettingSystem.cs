using System;

namespace BlackjackGame
{
    // Manages player bankroll, betting, and payouts
    public class BettingSystem
    {
        private decimal _bankroll;
        private decimal _currentBet;
        private readonly decimal _minimumBet;
        private readonly decimal _maximumBet;
        
        public decimal Bankroll => _bankroll;
        public decimal CurrentBet => _currentBet;
        public decimal MinimumBet => _minimumBet;
        public decimal MaximumBet => _maximumBet;
        public BettingSystem(decimal initialBankroll = 1000m, decimal minimumBet = 10m, decimal maximumBet = 500m)
        {
            _bankroll = initialBankroll;
            _minimumBet = minimumBet;
            _maximumBet = maximumBet;
            _currentBet = 0;
        }
        public bool PlaceBet(decimal amount)
        {
            if (amount < _minimumBet)
            {
                ConsoleUI.WriteLine($"Bet must be at least ${_minimumBet:N2}", ConsoleColor.Red);
                return false;
            }
            if (amount > _maximumBet)
            {
                ConsoleUI.WriteLine($"Bet cannot exceed ${_maximumBet:N2}", ConsoleColor.Red);
                return false;
            }
            if (amount > _bankroll)
            {
                ConsoleUI.WriteLine($"Insufficient funds. Your bankroll is ${_bankroll:N2}", ConsoleColor.Red);
                return false;
            }
            _currentBet = amount;
            _bankroll -= amount;
            return true;
        }
        // Calculate winnings with multiplier (1.0 = even money, 1.5 = blackjack 3:2)
        public decimal PayoutWin(decimal multiplier = 1m)
        {
            // Total winnings = original bet + (bet * multiplier)
            var winnings = _currentBet * (1 + multiplier);
            _bankroll += winnings;
            // Return only the profit portion for display purposes
            var profit = winnings - _currentBet;
            _currentBet = 0;
            return profit;
        }
        
        // Return bet to bankroll (push/tie scenario)
        public void ReturnBet()
        {
            _bankroll += _currentBet;
            _currentBet = 0;
        }
        
        // Forfeit current bet (loss scenario)
        public void LoseBet()
        {
            // Bet amount already deducted, just clear the tracking
            _currentBet = 0;
        }
        
        // Check if player can afford minimum bet for another round
        public bool CanContinue()
        {
            return _bankroll >= _minimumBet;
        }
        public void AddFunds(decimal amount)
        {
            if (amount > 0)
            {
                _bankroll += amount;
                ConsoleUI.WriteLine($"${amount:N2} added to bankroll. New balance: ${_bankroll:N2}", ConsoleColor.Green);
            }
        }
        public void DisplayBankroll()
        {
            var color = _bankroll >= 100 ? ConsoleColor.Green : 
                       _bankroll >= 50 ? ConsoleColor.Yellow : 
                       ConsoleColor.Red;
            ConsoleUI.WriteLine($"Bankroll: ${_bankroll:N2}", color);
            ConsoleUI.WriteLine($"Betting limits: ${_minimumBet:N2} - ${_maximumBet:N2}", ConsoleColor.DarkGray);
        }
        public decimal GetBetFromPlayer()
        {
            while (true)
            {
                DisplayBankroll();
                var input = ConsoleUI.GetInput($"Enter your bet (${_minimumBet}-${_maximumBet}): $", ConsoleColor.Cyan);
                if (decimal.TryParse(input, out decimal bet))
                {
                    if (PlaceBet(bet))
                    {
                        ConsoleUI.WriteLine($"Bet placed: ${bet:N2}", ConsoleColor.Green);
                        return bet;
                    }
                }
                else
                {
                    ConsoleUI.WriteLine("Invalid amount. Please enter a number.", ConsoleColor.Red);
                }
            }
        }
    }
}
