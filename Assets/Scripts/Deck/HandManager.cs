using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    public static HandManager Instance;

    public List<int> myHand = new();
    public int opponentHandCount = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddCardToMyHand(int cardId)
    {
        myHand.Add(cardId);
        UIManager.Instance.SpawnMyCard(cardId);
    }

    public void AddCardToOpponent()
    {
        opponentHandCount++;
        UIManager.Instance.UpdateOpponentHand(opponentHandCount);
    }
}
