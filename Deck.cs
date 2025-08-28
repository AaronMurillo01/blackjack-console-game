using System;
using System.Collections.Generic;

namespace BlackjackGame
{
    // Standard 52-card deck with shuffling capability
    public class Deck
    {
        private List<Card> _cards;
        private Random _random;
        
        public Deck()
        {
            _cards = new List<Card>();
            _random = new Random();
            InitializeDeck();
            Shuffle();
        }
        
        // Create all 52 cards (4 suits × 13 ranks)
        private void InitializeDeck()
        {
            foreach (Suit suit in Enum.GetValues<Suit>())
            {
                foreach (Rank rank in Enum.GetValues<Rank>())
                {
                    _cards.Add(new Card(suit, rank));
                }
            }
        }
        
        // Fisher-Yates shuffle algorithm for true randomization
        public void Shuffle()
        {
            // Start from last card and swap with random earlier position
            for (int i = _cards.Count - 1; i > 0; i--)
            {
                int randomIndex = _random.Next(0, i + 1);
                Card temp = _cards[i];
                _cards[i] = _cards[randomIndex];
                _cards[randomIndex] = temp;
            }
        }
        // Deal top card from deck
        public Card DealCard()
        {
            if (_cards.Count == 0)
            {
                throw new InvalidOperationException("Cannot deal from an empty deck");
            }
            Card card = _cards[0];
            _cards.RemoveAt(0);
            return card;
        }
        
        public int RemainingCards => _cards.Count;
    }
}
