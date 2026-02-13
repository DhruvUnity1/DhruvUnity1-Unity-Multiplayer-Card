using System.Collections.Generic;
using UnityEngine;

public class DeckManager
{
    private List<CardInstance> cards = new List<CardInstance>();

    public void Initialize(List<CardData> database, PlayerRuntime owner)
    {
        cards.Clear();

        foreach (var c in database)
            cards.Add(new CardInstance(c, owner));

        Shuffle();
    }

    public CardInstance Draw()
    {
        if (cards.Count == 0) return null;

        var c = cards[0];
        cards.RemoveAt(0);
        return c;
    }

    public bool HasCards()
    {
        return cards.Count > 0;
    }

    private void Shuffle()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            int rnd = Random.Range(0, cards.Count);
            var temp = cards[i];
            cards[i] = cards[rnd];
            cards[rnd] = temp;
        }
    }
}