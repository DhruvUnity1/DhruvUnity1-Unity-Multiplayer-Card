using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public CardDatabase CardDatabase;

    public TurnManager TurnManager;
    public RevealManager RevealManager;

    public HandView PlayerAHand;
    public HandView PlayerBHand;

    private PlayerRuntime playerA;
    private PlayerRuntime playerB;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // public void StartMultiplayerGame()
    // {
    //     StartMultiplayerGame(true);
    // }

    public void StartMultiplayerGame(bool isMultiplayer)
    {
        Debug.Log("GameManager → Multiplayer Start");

        playerA = new PlayerRuntime(0);
        playerB = new PlayerRuntime(1);

        playerA.Deck.Initialize(CardDatabase.Cards, playerA);
        playerB.Deck.Initialize(CardDatabase.Cards, playerB);

        DrawStartingHands();


        RevealManager.PlayerA = playerA;
        RevealManager.PlayerB = playerB;

        TurnManager.PlayerA = playerA;
        TurnManager.PlayerB = playerB;


        if (SelectionManager.Instance != null)
        {
            var localPlayer = NetworkGameManager.Instance?.GetLocalPlayer();
            if (localPlayer != null)
            {
                SelectionManager.Instance.SetLocalPlayerId(localPlayer.playerIndex);

            }
            else
            {
                Debug.LogWarning("[GameManager] defaulting to 0");
                SelectionManager.Instance.SetLocalPlayerId(0);
            }
        }

        PlayerAHand.Populate(playerA);
        PlayerBHand.Populate(playerB);
    }

    // public void StartGame()
    // {
    //     playerA = new PlayerRuntime(0);
    //     playerB = new PlayerRuntime(1);

    //     playerA.Deck.Initialize(CardDatabase.Cards, playerA);
    //     playerB.Deck.Initialize(CardDatabase.Cards, playerB);

    //     DrawStartingHands();

    //     RevealManager.PlayerA = playerA;
    //     RevealManager.PlayerB = playerB;

    //     TurnManager.PlayerA = playerA;
    //     TurnManager.PlayerB = playerB;

    //     if (SelectionManager.Instance != null)
    //     {
    //         SelectionManager.Instance.SetLocalPlayerId(0);
    //     }

    //     PlayerAHand.Populate(playerA);
    //     PlayerBHand.Populate(playerB);

    //     TurnManager.StartTurn();
    // }

    private void DrawStartingHands()
    {
        for (int i = 0; i < 3; i++)
        {
            playerA.Hand.Add(playerA.Deck.Draw());
            playerB.Hand.Add(playerB.Deck.Draw());
        }
    }
}