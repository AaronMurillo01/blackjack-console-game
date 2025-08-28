using System;

namespace BlackjackGame
{
    // Core Blackjack game engine with standard casino rules implementation
    public class BlackjackGame
    {
        // Core game components - protected for inheritance by enhanced version
        protected Deck _deck;
        protected Player _player;
        protected Dealer _dealer;
        protected BettingSystem _betting;
        protected GameStatistics _stats;
        
        // Rule configuration flags - customizable game behavior
        protected bool _allowDoubleDown = true;
        protected bool _allowSplit = true;
        protected bool _allowInsurance = true;
        public BlackjackGame()
        {
            _deck = new Deck();
            _player = new Player("Player");
            _dealer = new Dealer();
            _betting = new BettingSystem(1000m, 10m, 500m);
            _stats = GameStatistics.Load();
        }
        public void StartGame()
        {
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
                    if (OfferBuyIn())
                    {
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
                PlayRound();
                if (!AskToPlayAgain())
                    break;
                PrepareNewRound();
            }
            // Save statistics
            _stats.Save();
            ConsoleUI.DisplaySection("Thanks for Playing!");
            _stats.DisplayDetailed();
            ConsoleUI.PressAnyKey();
        }
        protected virtual void PlayRound()
        {
            ConsoleUI.DisplaySection("New Round");
            // Get bet from player
            _betting.GetBetFromPlayer();
            DealInitialCards();
            // Check for insurance if dealer shows Ace
            if (_allowInsurance && _dealer.Hand.Cards[0].Rank == Rank.Ace)
            {
                OfferInsurance();
            }
            if (CheckForInitialBlackjacks())
                return;
            PlayerTurn();
            if (!_player.Hand.IsBust)
            {
                DealerTurn();
            }
            DetermineWinner();
            // Update highest bankroll
            _stats.UpdateHighestBankroll(_betting.Bankroll);
        }
        protected virtual void DealInitialCards()
        {
            // Deal cards in proper Blackjack order with animation
            ConsoleUI.WriteLine("Dealing cards...", ConsoleColor.DarkGray);
            System.Threading.Thread.Sleep(500);
            _player.ReceiveCard(_deck.DealCard());
            _dealer.ReceiveCard(_deck.DealCard());
            _player.ReceiveCard(_deck.DealCard());
            _dealer.ReceiveCard(_deck.DealCard());
            Console.WriteLine();
            ConsoleUI.DisplayDealerFirstCard(_dealer);
            ConsoleUI.DisplayHand(_player.Name, _player.Hand);
        }
        protected virtual bool CheckForInitialBlackjacks()
        {
            bool playerBlackjack = _player.Hand.IsBlackjack;
            bool dealerBlackjack = _dealer.Hand.IsBlackjack;
            if (playerBlackjack || dealerBlackjack)
            {
                _dealer.RevealHand();
                if (playerBlackjack && dealerBlackjack)
                {
                    ConsoleUI.DisplayPush("Both have Blackjack! It's a push!");
                    _betting.ReturnBet();
                    _stats.RecordPush();
                }
                else if (playerBlackjack)
                {
                    ConsoleUI.DisplayWin("BLACKJACK! You win!");
                    var winnings = _betting.PayoutWin(1.5m); // Blackjack pays 3:2
                    ConsoleUI.WriteLine($"You won ${winnings:N2}!", ConsoleColor.Green);
                    _stats.RecordWin(true);
                }
                else
                {
                    ConsoleUI.DisplayLoss("Dealer has Blackjack! Dealer wins!");
                    _betting.LoseBet();
                    _stats.RecordLoss();
                }
                return true;
            }
            return false;
        }
        protected virtual void PlayerTurn()
        {
            ConsoleUI.DisplaySection("Player's Turn");
            bool firstAction = true;
            while (!_player.Hand.IsBust)
            {
                var canDoubleDown = firstAction && _allowDoubleDown && _betting.Bankroll >= _betting.CurrentBet;
                var canSplit = firstAction && _allowSplit && _player.CanSplit && _betting.Bankroll >= _betting.CurrentBet;
                PlayerAction action;
                if (firstAction && (canDoubleDown || canSplit))
                {
                    action = _player.GetAction(canDoubleDown, canSplit);
                }
                else
                {
                    if (_player.WantsToHit())
                        action = PlayerAction.Hit;
                    else
                        action = PlayerAction.Stand;
                }
                firstAction = false;
                switch (action)
                {
                    case PlayerAction.Hit:
                        Card card = _deck.DealCard();
                        _player.ReceiveCard(card);
                        ConsoleUI.Write("You drew: ", ConsoleColor.White);
                        ConsoleUI.DisplayCard(card);
                        Console.WriteLine();
                        break;
                    case PlayerAction.Stand:
                        ConsoleUI.WriteLine("You stand.", ConsoleColor.Yellow);
                        return;
                    case PlayerAction.DoubleDown:
                        HandleDoubleDown();
                        return;
                    case PlayerAction.Split:
                        HandleSplit();
                        return;
                }
            }
            if (_player.Hand.IsBust)
            {
                ConsoleUI.WriteLine("\nBUST! You went over 21!", ConsoleColor.Red);
                System.Threading.Thread.Sleep(1000);
            }
        }
        protected virtual void DealerTurn()
        {
            ConsoleUI.DisplaySection("Dealer's Turn");
            ConsoleUI.DisplayHand("Dealer", _dealer.Hand);
            System.Threading.Thread.Sleep(1000);
            while (_dealer.ShouldHit())
            {
                Card card = _deck.DealCard();
                _dealer.ReceiveCard(card);
                ConsoleUI.Write("Dealer draws: ", ConsoleColor.White);
                ConsoleUI.DisplayCard(card);
                Console.WriteLine();
                System.Threading.Thread.Sleep(1000);
                ConsoleUI.DisplayHand("Dealer", _dealer.Hand);
                if (_dealer.Hand.IsBust)
                {
                    ConsoleUI.WriteLine("\nDEALER BUSTS!", ConsoleColor.Green);
                    _stats.RecordDealerBust();
                    break;
                }
            }
            if (!_dealer.Hand.IsBust && _dealer.Hand.GetValue() >= 17)
            {
                ConsoleUI.WriteLine("Dealer stands.", ConsoleColor.Yellow);
            }
        }
        protected virtual void DetermineWinner()
        {
            ConsoleUI.DisplaySection("Final Results");
            ConsoleUI.DisplayHand(_player.Name, _player.Hand);
            ConsoleUI.DisplayHand("Dealer", _dealer.Hand);
            Console.WriteLine();
            decimal winnings = 0;
            if (_player.Hand.IsBust)
            {
                ConsoleUI.DisplayLoss("You busted! Dealer wins!");
                _betting.LoseBet();
                _stats.RecordLoss(true);
            }
            else if (_dealer.Hand.IsBust)
            {
                ConsoleUI.DisplayWin("Dealer busted! You win!");
                winnings = _betting.PayoutWin(_player.HasDoubledDown ? 1m : 1m);
                _stats.RecordWin();
            }
            else
            {
                int playerValue = _player.Hand.GetValue();
                int dealerValue = _dealer.Hand.GetValue();
                if (playerValue > dealerValue)
                {
                    ConsoleUI.DisplayWin("You win!");
                    winnings = _betting.PayoutWin(_player.HasDoubledDown ? 1m : 1m);
                    _stats.RecordWin();
                }
                else if (dealerValue > playerValue)
                {
                    ConsoleUI.DisplayLoss("Dealer wins!");
                    _betting.LoseBet();
                    _stats.RecordLoss();
                }
                else
                {
                    ConsoleUI.DisplayPush("It's a push! (Tie)");
                    _betting.ReturnBet();
                    _stats.RecordPush();
                }
            }
            if (winnings > 0)
            {
                ConsoleUI.WriteLine($"\nYou won ${winnings:N2}!", ConsoleColor.Green);
            }
            Console.WriteLine();
            _betting.DisplayBankroll();
        }
        protected virtual bool AskToPlayAgain()
        {
            Console.WriteLine();
            ConsoleUI.DisplayStats(_stats.Wins, _stats.Losses, _stats.Pushes, _stats.Blackjacks);
            var input = ConsoleUI.GetInput("\nWould you like to play another round? (y/n): ", ConsoleColor.Cyan).ToLower();
            return input == "y" || input == "yes";
        }
        protected virtual void PrepareNewRound()
        {
            _player.ClearHand();
            _dealer.ClearHand();
            // Reshuffle when running low on cards
            if (_deck.RemainingCards < 10)
            {
                Console.WriteLine("Shuffling new deck...");
                _deck = new Deck();
            }
        }
        private void HandleDoubleDown()
        {
            ConsoleUI.WriteLine("\nDoubling down...", ConsoleColor.Yellow);
            _betting.PlaceBet(_betting.CurrentBet); // Double the bet
            Card card = _deck.DealCard();
            _player.ReceiveCard(card);
            ConsoleUI.Write("You drew: ", ConsoleColor.White);
            ConsoleUI.DisplayCard(card);
            Console.WriteLine();
            ConsoleUI.DisplayHand(_player.Name, _player.Hand);
        }
        private void HandleSplit()
        {
            ConsoleUI.WriteLine("\nSplit feature coming soon!", ConsoleColor.DarkYellow);
            // For now, just play normally
            // Full implementation would create two separate hands
        }
        protected virtual void OfferInsurance()
        {
            ConsoleUI.WriteLine("\nDealer shows an Ace. Insurance?", ConsoleColor.Yellow);
            var input = ConsoleUI.GetInput("Take insurance? (y/n): ", ConsoleColor.Cyan).ToLower();
            if (input == "y" || input == "yes")
            {
                ConsoleUI.WriteLine("Insurance feature coming soon!", ConsoleColor.DarkYellow);
            }
        }
        private bool OfferBuyIn()
        {
            ConsoleUI.WriteLine("\nWould you like to buy more chips?", ConsoleColor.Yellow);
            var input = ConsoleUI.GetInput("Buy in for $500? (y/n): ", ConsoleColor.Cyan).ToLower();
            if (input == "y" || input == "yes")
            {
                _betting.AddFunds(500m);
                return true;
            }
            return false;
        }
    }
}
