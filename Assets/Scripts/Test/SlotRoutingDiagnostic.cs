using UnityEngine;
using Mirror;

/// <summary>
/// Diagnostic script to verify multiplayer slot routing is working correctly
/// Attach this to your NetworkGameManager GameObject temporarily for testing
/// </summary>
public class SlotRoutingDiagnostic : MonoBehaviour
{
    private void Update()
    {
        // Press D key to run diagnostics
        if (Input.GetKeyDown(KeyCode.D))
        {
            RunDiagnostics();
        }
    }

    private void RunDiagnostics()
    {
        Debug.Log("========== SLOT ROUTING DIAGNOSTICS ==========");

        // 1. Check NetworkGameManager
        if (NetworkGameManager.Instance == null)
        {
            Debug.LogError("❌ NetworkGameManager.Instance is NULL!");
            return;
        }

        Debug.Log("✓ NetworkGameManager.Instance exists");
        Debug.Log($"  - Players in server list: {NetworkGameManager.Instance.players.Count}");
        Debug.Log($"  - Current turn: {NetworkGameManager.Instance.currentTurn}");

        // 2. Find NetworkPlayers in scene
        NetworkPlayer[] allPlayers = FindObjectsOfType<NetworkPlayer>();
        Debug.Log($"✓ NetworkPlayer objects in scene: {allPlayers.Length}");

        foreach (var player in allPlayers)
        {
            Debug.Log($"  - Player: {player.gameObject.name}");
            Debug.Log($"    PlayerID: {player.playerId}");
            Debug.Log($"    PlayerIndex: {player.playerIndex}");
            Debug.Log($"    IsLocalPlayer: {player.isLocalPlayer}");
            Debug.Log($"    Score: {player.score}");
        }

        // 3. Test GetLocalPlayer
        var localPlayer = NetworkGameManager.Instance.GetLocalPlayer();
        if (localPlayer == null)
        {
            Debug.LogError("❌ GetLocalPlayer() returned NULL!");
        }
        else
        {
            Debug.Log($"✓ GetLocalPlayer() SUCCESS:");
            Debug.Log($"  - PlayerID: {localPlayer.playerId}");
            Debug.Log($"  - PlayerIndex: {localPlayer.playerIndex}");
        }

        // 4. Check SelectionManager slots
        if (SelectionManager.Instance == null)
        {
            Debug.LogError("❌ SelectionManager.Instance is NULL!");
        }
        else
        {
            Debug.Log("✓ SelectionManager.Instance exists");
            Debug.Log($"  - PlayerA slots: {SelectionManager.Instance.PlayerASlots?.Count ?? 0}");
            Debug.Log($"  - PlayerB slots: {SelectionManager.Instance.PlayerBSlots?.Count ?? 0}");

            // Show slot contents
            if (SelectionManager.Instance.PlayerASlots != null)
            {
                for (int i = 0; i < SelectionManager.Instance.PlayerASlots.Count; i++)
                {
                    var slot = SelectionManager.Instance.PlayerASlots[i];
                    if (slot != null && slot.PreviewText != null && !string.IsNullOrEmpty(slot.PreviewText.text))
                    {
                        Debug.Log($"  - PlayerA[{i}]: {slot.PreviewText.text}");
                    }
                }
            }

            if (SelectionManager.Instance.PlayerBSlots != null)
            {
                for (int i = 0; i < SelectionManager.Instance.PlayerBSlots.Count; i++)
                {
                    var slot = SelectionManager.Instance.PlayerBSlots[i];
                    if (slot != null && slot.PreviewText != null && !string.IsNullOrEmpty(slot.PreviewText.text))
                    {
                        Debug.Log($"  - PlayerB[{i}]: {slot.PreviewText.text}");
                    }
                }
            }
        }

        // 5. Check UIManager
        if (UIManager.Instance == null)
        {
            Debug.LogError("❌ UIManager.Instance is NULL!");
        }
        else
        {
            Debug.Log("✓ UIManager.Instance exists");
        }

        Debug.Log("========== DIAGNOSTICS COMPLETE ==========");
    }
}