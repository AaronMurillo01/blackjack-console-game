namespace BlackjackGame
{
    public enum Suit
    {
        Hearts,
        Diamonds,
        Clubs,
        Spades
    }

    public enum Rank
    {
        Ace = 1,    // Can be 1 or 11 in Blackjack
        Two = 2,
        Three = 3,
        Four = 4,
        Five = 5,
        Six = 6,
        Seven = 7,
        Eight = 8,
        Nine = 9,
        Ten = 10,
        Jack = 11,   // Face cards worth 10 in Blackjack  
        Queen = 12,
        King = 13
    }
    // Represents a single playing card
    public class Card
    {
        public Suit Suit { get; }
        public Rank Rank { get; }
        
        public Card(Suit suit, Rank rank)
        {
            Suit = suit;
            Rank = rank;
        }
        
        // Get card value for Blackjack (Ace=11, Face cards=10, others=face value)
        public int GetBlackjackValue()
        {
            return Rank switch
            {
                Rank.Ace => 11,    // Ace starts as 11, converted to 1 if needed
                Rank.Jack or Rank.Queen or Rank.King => 10,
                _ => (int)Rank
            };
        }
        
        public override string ToString()
        {
            return $"{Rank} of {Suit}";
        }
    }
}
