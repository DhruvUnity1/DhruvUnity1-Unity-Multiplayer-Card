using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameStartMessage
{
    public List<string> playerIds;
}

[Serializable]
public class TurnStartMessage
{
    public int turnNumber;
    public int availableCost;
}

[Serializable]
public class PlaceCardMessage
{
    public string playerId;
    public int cardId;
    public int slotIndex;
}

[Serializable]
public class EndTurnMessage
{
    public string playerId;
}

[Serializable]
public class StartRevealMessage
{
    public string initiativePlayerId;
}

[Serializable]
public class RevealSingleCardMessage
{
    public string playerId;
    public int cardId;
    public int orderIndex;
    public int power;
}

[Serializable]
public class RoundResultMessage
{
    public string playerId;
    public int roundNumber;
    public int slotIndex;
    public List<CardData> cardsPlayed;
    public int totalPower;
}

[Serializable]
public class ScoreUpdateMessage
{
    public string playerId;
    public int newScore;
}

[Serializable]
public class GameEndMessage
{
    public string winnerId;
    public int player1Score;
    public int player2Score;
}

public static class NetworkMessageHelper
{
    public static string ToJson<T>(T obj)
    {
        return JsonUtility.ToJson(obj);
    }

    public static T FromJson<T>(string json)
    {
        return JsonUtility.FromJson<T>(json);
    }
}