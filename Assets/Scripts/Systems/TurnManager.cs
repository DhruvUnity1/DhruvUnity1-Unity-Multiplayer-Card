using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public int CurrentTurn { get; set; } = 1;
    public float TurnTime = 7f;

    private float timer;
    private bool turnActive = false;

    public PlayerRuntime PlayerA;
    public PlayerRuntime PlayerB;
    public RevealManager RevealManager;

    public float GetRemainingTime()
    {
        return timer;
    }

    public void StartTurn()
    {
        timer = TurnTime;
        turnActive = true;

        GameEvents.InvokeTurnStarted(CurrentTurn);
    }

    private void Update()
    {
        if (!turnActive) return;

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            ForceEndTurn();
        }
    }

    public void ForceEndTurn()
    {
        if (!turnActive) return;

        turnActive = false;
        if (NetworkGameManager.Instance != null && NetworkGameManager.Instance.gameStarted)
        {
            
            Debug.Log("[TurnManager] Multiplayer - Sending end turn to network");
            if (SelectionManager.Instance != null)
            {
                SelectionManager.Instance.CommitToSlots();
            }

            var localPlayer = NetworkGameManager.Instance.GetLocalPlayer();
            if (localPlayer != null)
            {
                localPlayer.CmdEndTurn();
            }
        }
        else
        {
            Debug.Log("[TurnManager] Single player - Using local reveal");

            if (SelectionManager.Instance != null)
            {
                SelectionManager.Instance.CommitToSlots();
                SelectionManager.Instance.Locked = true;
            }

            if (RevealManager != null)
            {
                RevealManager.StartReveal();
            }
        }
    }

    public void EndTurn()
    {
        GameEvents.InvokeTurnEnded(CurrentTurn);

        CurrentTurn++;

        if (CurrentTurn <= 6)
        {
            
            if (NetworkGameManager.Instance == null || !NetworkGameManager.Instance.gameStarted)
            {
                StartTurn();
            }
        }
        else
        {
            DecideWinner();
            GameEvents.InvokeGameEnded();
        }
    }

    private void DecideWinner()
    {
        if (PlayerA != null && PlayerB != null)
        {
            if (PlayerA.Score > PlayerB.Score)
            {
                Debug.Log("Winner Player A Score: " + PlayerA.Score);
            }
            else if (PlayerB.Score > PlayerA.Score)
            {
                Debug.Log("Winner Player B Score: " + PlayerB.Score);
            }
            else
            {
                Debug.Log("Draw Match A: " + PlayerA.Score + " B: " + PlayerB.Score);
            }
        }
    }

    public int GetAvailableCost()
    {
        return CurrentTurn;
    }
}