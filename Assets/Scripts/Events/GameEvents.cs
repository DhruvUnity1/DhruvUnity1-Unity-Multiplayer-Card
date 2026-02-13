using System;
using System.Collections.Generic;
using System.Diagnostics;

public static class GameEvents
{
    public static Action<int> TurnStarted;
    public static Action<int> TurnEnded;
    public static Action RevealFinished;
    public static Action GameEnded;
    public static Action AllPlayersReady;
    public static Action<int> CostUpdated;

    public static Action<string, List<CardData>, int> LocalCardsPlaced;
    public static Action<string, List<CardData>, int> OpponentCardsRevealed;

    public static void InvokeTurnStarted(int t)
    {
        TurnStarted?.Invoke(t);
        CostUpdated?.Invoke(t);
    }

    public static void InvokeTurnEnded(int t)
    {
        TurnEnded?.Invoke(t);
    }

    public static void InvokeRevealFinished()
    {
        RevealFinished?.Invoke();
    }

    public static void InvokeGameEnded()
    {
        GameEnded?.Invoke();
    }

    public static void InvokeAllPlayersReady()
    {
        AllPlayersReady?.Invoke();
    }

    public static void InvokeLocalCardsPlaced(string playerId, List<CardData> cards, int slotIndex)
    {
        LocalCardsPlaced?.Invoke(playerId, cards, slotIndex);
    }

    public static void InvokeOpponentCardsRevealed(string playerId, List<CardData> cards, int slotIndex)
    {
        OpponentCardsRevealed?.Invoke(playerId, cards, slotIndex);
    }
}