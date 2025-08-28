using System;
using System.Threading;

namespace BlackjackGame
{
    // Enhanced game engine with configuration system, save/load, and advanced features
    public class EnhancedBlackjackGame : BlackjackGame
    {
        private readonly GameConfiguration _config;
        private GameSaveState _saveState;
        private int _sessionRounds;
        
        // Constructor that applies configuration-driven game setup
        public EnhancedBlackjackGame(GameConfiguration config) : base()
        {
            _config = config;
            
            // Override base betting system with configured values
            _betting = new BettingSystem(_config.InitialBankroll, _config.MinimumBet, _config.MaximumBet);
            
            // Apply rule configuration from loaded settings
            _allowDoubleDown = _config.AllowDoubleDown;
            _allowSplit = _config.AllowSplit;
            _allowInsurance = _config.AllowInsurance;
            
            // Initialize fresh save state for new game
            _saveState = new GameSaveState
            {
                Bankroll = _config.InitialBankroll,
                SessionHighBankroll = _config.InitialBankroll
            };
        }
        public void LoadState(GameSaveState saveState)
        {
            _saveState = saveState;
            _betting = new BettingSystem(saveState.Bankroll, _config.MinimumBet, _config.MaximumBet);
            _sessionRounds = saveState.RoundsPlayed;
            ConsoleUI.WriteLine($"Game loaded! Continuing from round {_sessionRounds + 1}", ConsoleColor.Green);
            ConsoleUI.WriteLine($"Current bankroll: ${saveState.Bankroll:N2}", ConsoleColor.Cyan);
            ConsoleUI.PressAnyKey();
        }
        public new void StartGame()
        {
            if (_config.UseAsciiCards)
            {
                Console.Clear();
                CardDisplay.DisplayLogo();
                Thread.Sleep(2000);
            }
            ConsoleUI.DisplayTitle("BLACKJACK");
            ConsoleUI.WriteLine("Welcome to the enhanced Blackjack experience!", ConsoleColor.Green);
            Console.WriteLine();
            // Display quick stats if player has played before
            if (_stats.TotalGames > 0)
            {
                ConsoleUI.WriteLine($"Welcome back! Career wins: {_stats.Wins}, Win rate: {_stats.WinRate:F1}%", ConsoleColor.Cyan);
                Console.WriteLine();
            }
            while (true)
            {
                if (!_betting.CanContinue())
                {
                    ConsoleUI.DisplaySection("Game Over");
                    ConsoleUI.WriteLine("You're out of money!", ConsoleColor.Red);
                    break;
                }
                PlayRound();
                Console.WriteLine();
                ConsoleUI.DisplayStats(_stats.Wins, _stats.Losses, _stats.Pushes, _stats.Blackjacks);
                var input = ConsoleUI.GetInput("\nWould you like to play another round? (y/n): ", ConsoleColor.Cyan).ToLower();
                if (!(input == "y" || input == "yes"))
                    break;
                PrepareNewRound();
            }
            // Save statistics
            _stats.Save();
            ConsoleUI.DisplaySection("Thanks for Playing!");
            _stats.DisplayDetailed();
            ConsoleUI.PressAnyKey();
        }
        protected override void PlayRound()
        {
            _sessionRounds++;
            if (_config.UseAsciiCards)
            {
                Console.Clear();
                ConsoleUI.DisplaySection($"Round {_sessionRounds}");
            }
            else
            {
                ConsoleUI.DisplaySection("New Round");
            }
            // Get bet from player
            _betting.GetBetFromPlayer();
            SoundEffects.PlayChipSound();
            DealInitialCards();
            // Check for insurance if dealer shows Ace
            if (_allowInsurance && _dealer.Hand.Cards[0].Rank == Rank.Ace)
            {
                OfferInsurance();
            }
            if (CheckForInitialBlackjacks())
            {
                AutoSaveIfEnabled();
                return;
            }
            PlayerTurn();
            if (!_player.Hand.IsBust)
            {
                DealerTurn();
            }
            DetermineWinner();
            AutoSaveIfEnabled();
        }
        protected override void DealInitialCards()
        {
            if (_config.UseAsciiCards)
            {
                ConsoleUI.WriteLine("Dealing cards...", ConsoleColor.DarkGray);
                Thread.Sleep(_config.CardAnimationDelay);
                // Deal cards with animation
                _player.ReceiveCard(_deck.DealCard());
                SoundEffects.PlayCardDeal();
                Thread.Sleep(_config.CardAnimationDelay / 2);
                _dealer.ReceiveCard(_deck.DealCard());
                SoundEffects.PlayCardDeal();
                Thread.Sleep(_config.CardAnimationDelay / 2);
                _player.ReceiveCard(_deck.DealCard());
                SoundEffects.PlayCardDeal();
                Thread.Sleep(_config.CardAnimationDelay / 2);
                _dealer.ReceiveCard(_deck.DealCard());
                SoundEffects.PlayCardDeal();
                Console.WriteLine("\nDealer's cards:");
                CardDisplay.DisplayHand(_dealer.Hand.Cards, true);
                Console.WriteLine("\nYour cards:");
                CardDisplay.DisplayHand(_player.Hand.Cards);
                ConsoleUI.DisplayHand(_player.Name, _player.Hand);
            }
            else
            {
                base.DealInitialCards();
                SoundEffects.PlayCardDeal();
            }
        }
        protected override bool CheckForInitialBlackjacks()
        {
            bool playerBlackjack = _player.Hand.IsBlackjack;
            bool dealerBlackjack = _dealer.Hand.IsBlackjack;
            if (playerBlackjack || dealerBlackjack)
            {
                if (_config.UseAsciiCards)
                {
                    Console.WriteLine("\nDealer reveals:");
                    CardDisplay.DisplayHand(_dealer.Hand.Cards);
                }
                else
                {
                    _dealer.RevealHand();
                }
                if (playerBlackjack && dealerBlackjack)
                {
                    ConsoleUI.DisplayPush("Both have Blackjack! It's a push!");
                    SoundEffects.PlayPush();
                    _betting.ReturnBet();
                    _stats.RecordPush();
                    _saveState.SessionPushes++;
                }
                else if (playerBlackjack)
                {
                    ConsoleUI.DisplayWin("BLACKJACK! You win!");
                    SoundEffects.PlayBlackjack();
                    var winnings = _betting.PayoutWin(_config.BlackjackPayout);
                    ConsoleUI.WriteLine($"You won ${winnings:N2}!", ConsoleColor.Green);
                    _stats.RecordWin(true);
                    _saveState.SessionWins++;
                }
                else
                {
                    ConsoleUI.DisplayLoss("Dealer has Blackjack! Dealer wins!");
                    SoundEffects.PlayLose();
                    _betting.LoseBet();
                    _stats.RecordLoss();
                    _saveState.SessionLosses++;
                }
                UpdateSessionStats();
                return true;
            }
            return false;
        }
        protected override void DetermineWinner()
        {
            ConsoleUI.DisplaySection("Final Results");
            if (_config.UseAsciiCards)
            {
                Console.WriteLine("Your cards:");
                CardDisplay.DisplayHand(_player.Hand.Cards);
                ConsoleUI.DisplayHand(_player.Name, _player.Hand);
                Console.WriteLine("\nDealer's cards:");
                CardDisplay.DisplayHand(_dealer.Hand.Cards);
                ConsoleUI.DisplayHand("Dealer", _dealer.Hand);
            }
            else
            {
                ConsoleUI.DisplayHand(_player.Name, _player.Hand);
                ConsoleUI.DisplayHand("Dealer", _dealer.Hand);
            }
            Console.WriteLine();
            decimal winnings = 0;
            if (_player.Hand.IsBust)
            {
                ConsoleUI.DisplayLoss("You busted! Dealer wins!");
                SoundEffects.PlayBust();
                _betting.LoseBet();
                _stats.RecordLoss(true);
                _saveState.SessionLosses++;
            }
            else if (_dealer.Hand.IsBust)
            {
                ConsoleUI.DisplayWin("Dealer busted! You win!");
                SoundEffects.PlayWin();
                winnings = _betting.PayoutWin(_player.HasDoubledDown ? 1m : 1m);
                _stats.RecordWin();
                _stats.RecordDealerBust(); // Fix: Record dealer bust
                _saveState.SessionWins++;
            }
            else
            {
                int playerValue = _player.Hand.GetValue();
                int dealerValue = _dealer.Hand.GetValue();
                if (playerValue > dealerValue)
                {
                    ConsoleUI.DisplayWin("You win!");
                    SoundEffects.PlayWin();
                    winnings = _betting.PayoutWin(_player.HasDoubledDown ? 1m : 1m);
                    _stats.RecordWin();
                    _saveState.SessionWins++;
                }
                else if (dealerValue > playerValue)
                {
                    ConsoleUI.DisplayLoss("Dealer wins!");
                    SoundEffects.PlayLose();
                    _betting.LoseBet();
                    _stats.RecordLoss();
                    _saveState.SessionLosses++;
                }
                else
                {
                    ConsoleUI.DisplayPush("It's a push! (Tie)");
                    SoundEffects.PlayPush();
                    _betting.ReturnBet();
                    _stats.RecordPush();
                    _saveState.SessionPushes++;
                }
            }
            if (winnings > 0)
            {
                ConsoleUI.WriteLine($"\nYou won ${winnings:N2}!", ConsoleColor.Green);
            }
            UpdateSessionStats();
            Console.WriteLine();
            _betting.DisplayBankroll();
            // Show card counting hints if enabled
            if (_config.ShowCardCountingHints)
            {
                ShowCardCountingHint();
            }
        }
        private void UpdateSessionStats()
        {
            _saveState.Bankroll = _betting.Bankroll;
            _saveState.RoundsPlayed = _sessionRounds;
            if (_betting.Bankroll > _saveState.SessionHighBankroll)
            {
                _saveState.SessionHighBankroll = _betting.Bankroll;
            }
            _stats.UpdateHighestBankroll(_betting.Bankroll);
        }
        private void AutoSaveIfEnabled()
        {
            if (_config.AutoSave)
            {
                _saveState.Save();
            }
        }
        private void ShowCardCountingHint()
        {
            ConsoleUI.DisplaySection("Card Counting Hint");
            var runningCount = CalculateRunningCount();
            var trueCount = runningCount / Math.Max(1, _deck.RemainingCards / 52);
            ConsoleUI.WriteLine($"Running Count: {runningCount:+#;-#;0}", ConsoleColor.DarkCyan);
            ConsoleUI.WriteLine($"True Count: {trueCount:+#.#;-#.#;0}", ConsoleColor.DarkCyan);
            if (trueCount > 2)
            {
                ConsoleUI.WriteLine("Deck is favorable for the player!", ConsoleColor.Green);
            }
            else if (trueCount < -2)
            {
                ConsoleUI.WriteLine("Deck is favorable for the dealer.", ConsoleColor.Red);
            }
        }
        private int CalculateRunningCount()
        {
            // This is a simplified Hi-Lo count for educational purposes
            // In a real implementation, you'd track all cards played
            return new Random().Next(-5, 6); // Placeholder
        }
        protected override void PrepareNewRound()
        {
            _player.ClearHand();
            _dealer.ClearHand();
            // Reshuffle when running low on cards
            int minimumCards = _config.NumberOfDecks * 10;
            if (_deck.RemainingCards < minimumCards)
            {
                ConsoleUI.WriteLine("Shuffling deck...", ConsoleColor.DarkGray);
                SoundEffects.PlayShuffle();
                // Create multi-deck shoe if configured
                if (_config.NumberOfDecks > 1)
                {
                    _deck = CreateMultiDeckShoe(_config.NumberOfDecks);
                }
                else
                {
                    _deck = new Deck();
                }
            }
        }
        private Deck CreateMultiDeckShoe(int numberOfDecks)
        {
            // For simplicity, we'll just use a single deck
            // In a full implementation, you'd modify the Deck class to support multiple decks
            return new Deck();
        }
    }
}
