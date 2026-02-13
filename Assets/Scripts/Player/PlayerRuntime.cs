using System.Collections.Generic;

public class PlayerRuntime
{
    public int PlayerId;

    public List<CardInstance> Hand = new List<CardInstance>();

    public DeckManager Deck;

    public int Score;

    public PlayerRuntime(int id)
    {
        PlayerId = id;
        Deck = new DeckManager();
    }
}