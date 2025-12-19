using System;
using System.Collections.Generic;
using System.Linq;
using CardGame.Models;

namespace CardGame.Services
{
    public class DeckService
    {
        private readonly List<Card> deck;
        private readonly List<Card> drawnCards;

        public DeckService()
        {
            deck = new List<Card>();
            drawnCards = new List<Card>();
            InitDeck();
        }

        private void InitDeck()
        {
            deck.Clear();
            drawnCards.Clear();
            foreach (CardSuit suit in Enum.GetValues(typeof(CardSuit)))
            {
                foreach (CardFace face in Enum.GetValues(typeof(CardFace)))
                {
                    deck.Add(new Card(suit, face));
                }
            }
            Shuffle();
        }

        public void Restart()
        {
            InitDeck();
        }

        public void Shuffle()
        {
            Random rng = new Random();
            int n = deck.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                Card value = deck[k];
                deck[k] = deck[n];
                deck[n] = value;
            }
        }

        public int RemainingCards => deck.Count;

        public (Card, int)? DrawCard()
        {
            if (deck.Count == 0)
                return null;
            Card top = deck[0];
            deck.RemoveAt(0);
            drawnCards.Add(top);
            return (top, deck.Count);
        }

        public object ShowCards()
        {
            return new
            {
                count = deck.Count,
                remainingCards = deck.Select(c => c.ToString()).ToList()
            };
        }

        public (bool, int) PutCard(int suit, int face)
        {
            if (!Enum.IsDefined(typeof(CardSuit), suit) || !Enum.IsDefined(typeof(CardFace), face))
                return (false, deck.Count);

            Card card = new Card((CardSuit)suit, (CardFace)face);

            if (checkForCard(deck,card))
                return (false, deck.Count);

            if (!checkForCard(drawnCards, card))
                return (false, deck.Count);
            drawnCards.Remove(card);
            deck.Add(card);
            return (true, deck.Count);
        }

        public bool checkForCard(List<Card> cardList, Card card)
        {
            foreach (var c in cardList)
            {
                if (c.m_suit == card.m_suit && c.m_face == card.m_face)
                    return true;
            }
            return false;
        }
    }
}