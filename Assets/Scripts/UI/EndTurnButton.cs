using UnityEngine;
using UnityEngine.UI;

public class EndTurnButton : MonoBehaviour
{
    public TurnManager TurnManager;

    private Button btn;

    private void Awake()
    {
        btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(OnClickEndTurn);
        }
    }

    private void OnClickEndTurn()
    {
        Debug.Log("[EndTurnButton] End Turn clicked");

        // Commit any cards in slots
        if (SelectionManager.Instance != null)
        {
            SelectionManager.Instance.CommitToSlots();
        }

        // Check if multiplayer
        if (NetworkGameManager.Instance != null && NetworkGameManager.Instance.gameStarted)
        {
            // MULTIPLAYER: Send end turn command to server
            var localPlayer = NetworkGameManager.Instance.GetLocalPlayer();
            if (localPlayer != null)
            {
                Debug.Log("[EndTurnButton] Sending network end turn");
                localPlayer.CmdEndTurn();
            }
            else
            {
                Debug.LogError("[EndTurnButton] No local player found!");
            }
        }
        else
        {
            // SINGLE PLAYER: Use local turn manager
            Debug.Log("[EndTurnButton] Using local mode");
            if (TurnManager != null)
            {
                // TurnManager.ForceEndTurn();
            }
        }
    }

    private void OnDestroy()
    {
        if (btn != null)
        {
            btn.onClick.RemoveListener(OnClickEndTurn);
        }
    }
}