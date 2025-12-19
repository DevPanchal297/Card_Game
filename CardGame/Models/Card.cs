using System;

namespace CardGame.Models
{
    public enum CardSuit
    {
        Clubs = 0,
        Diamonds = 1,
        Hearts = 2,
        Spades = 3
    }

    public enum CardFace
    {
        Ace = 0,
        Two = 1,
        Three = 2,
        Four = 3,
        Five = 4,
        Six = 5,
        Seven = 6,
        Eight = 7,
        Nine = 8,
        Ten = 9,
        Jack = 10,
        Queen = 11,
        King = 12
    }

    public class Card
    {
        public CardSuit m_suit { get; set; }
        public CardFace m_face { get; set; }

        public Card(CardSuit suit, CardFace face)
        {
            m_suit = suit;
            m_face = face;
        }

        public override string ToString()
        {
            string faceStr = m_face.ToString();
            return $"The {faceStr} of {m_suit}";
        }
    }
}