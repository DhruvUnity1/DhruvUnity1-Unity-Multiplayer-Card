using System.Collections.Generic;
using UnityEngine;

public class CardDatabase : MonoBehaviour
{
    public static CardDatabase Instance;

    public List<CardData> Cards = new List<CardData>();

    private void Awake()
    {
        Instance = this;

        if (Cards.Count == 0)
            Seed();
    }

    private void Seed()
    {
        Cards.Add(new CardData { id = 1, name = "Warrior", cost = 1, power = 2 });
        Cards.Add(new CardData { id = 2, name = "Archer", cost = 2, power = 3 });
        Cards.Add(new CardData { id = 3, name = "Knight", cost = 3, power = 4 });
        Cards.Add(new CardData { id = 4, name = "Assassin", cost = 4, power = 5 });
        Cards.Add(new CardData { id = 5, name = "Dragon", cost = 6, power = 8 });
    }
}