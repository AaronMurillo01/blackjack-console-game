using System;

namespace BlackjackGame
{
    // Dealer AI following standard casino rules
    public class Dealer
    {
        public Hand Hand { get; }
        
        public Dealer()
        {
            Hand = new Hand();
        }
        
        public void ReceiveCard(Card card)
        {
            Hand.AddCard(card);
        }
        
        public void ClearHand()
        {
            Hand.Clear();
        }
        
        // Dealer must hit on 16 or less, stand on 17 or more
        public bool ShouldHit()
        {
            return Hand.GetValue() < 17;
        }
        public void ShowFirstCard()
        {
            if (Hand.Cards.Count > 0)
            {
                Console.WriteLine($"Dealer showing: {Hand.Cards[0]}");
            }
        }
        public void RevealHand()
        {
            Console.WriteLine($"Dealer's hand: {Hand} (Value: {Hand.GetValue()})");
        }
        public override string ToString()
        {
            return $"Dealer: {Hand} (Value: {Hand.GetValue()})";
        }
    }
}
