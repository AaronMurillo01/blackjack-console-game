using System;
using System.Collections.Generic;

namespace BlackjackGame
{
    // Represents a hand of cards with Blackjack-specific value calculation
    public class Hand
    {
        private List<Card> _cards;
        
        public Hand()
        {
            _cards = new List<Card>();
        }
        
        public void AddCard(Card card)
        {
            _cards.Add(card);
        }
        
        public void Clear()
        {
            _cards.Clear();
        }
        
        // Calculate hand value with optimal Ace handling
        public int GetValue()
        {
            int value = 0;
            int aces = 0;
            
            // First pass: count all Aces as 11, track how many we have
            foreach (Card card in _cards)
            {
                if (card.Rank == Rank.Ace)
                {
                    aces++;
                    value += 11;
                }
                else
                {
                    value += card.GetBlackjackValue();
                }
            }
            // Convert Aces from 11 to 1 as needed to avoid busting
            // This greedy algorithm optimizes hand value by reducing Aces one at a time
            while (value > 21 && aces > 0)
            {
                value -= 10;  // Convert Ace from 11 to 1 (net change of -10)
                aces--;       // Track remaining convertible Aces
            }
            return value;
        }
        
        // Computed properties for common Blackjack conditions
        public bool IsBust => GetValue() > 21;
        // True blackjack requires exactly 2 cards totaling 21 (Ace + 10-value card)
        public bool IsBlackjack => _cards.Count == 2 && GetValue() == 21;
        // Expose read-only card collection for external iteration
        public IReadOnlyList<Card> Cards => _cards.AsReadOnly();
        public override string ToString()
        {
            if (_cards.Count == 0)
                return "Empty hand";
            return string.Join(", ", _cards);
        }
    }
}
