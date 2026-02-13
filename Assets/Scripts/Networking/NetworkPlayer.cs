using Mirror;
using UnityEngine;

public class NetworkPlayer : NetworkBehaviour
{
    [SyncVar] public string playerId;
    [SyncVar] public int playerIndex;
    [SyncVar] public int score;
    [SyncVar] public bool isReady;
    [SyncVar] public int foldedCardCount;

    public override void OnStartClient()
    {
        base.OnStartClient();

        Debug.Log($"[NetworkPlayer.OnStartClient] isLocalPlayer: {isLocalPlayer}, GameManager: {NetworkGameManager.Instance != null}");

        if (isLocalPlayer)
        {
            CmdRegisterWithServer();
            string uniqueId = (isServer ? "Host_" : "Client_") + System.Guid.NewGuid().ToString().Substring(0, 8);
            CmdSetPlayerId(uniqueId);
        }
    }

    [Command]
    public void CmdRegisterWithServer()
    {
        if (NetworkGameManager.Instance != null)
        {
            NetworkGameManager.Instance.RegisterPlayer(this);
            Debug.Log("[NetworkPlayer] Registered on server!");
        }
        else
        {
            Debug.LogError("[NetworkPlayer] NetworkGameManager.Instance NULL on server!");
        }
    }

    private System.Collections.IEnumerator RetryRegister()
    {
        for (int attempt = 1; attempt <= 5; attempt++)
        {
            yield return new WaitForSeconds(0.2f);

            if (NetworkGameManager.Instance != null && !IsRegistered())
            {
                NetworkGameManager.Instance.RegisterPlayer(this);
                yield break;
            }
        }
    }

    private bool IsRegistered()
    {
        if (NetworkGameManager.Instance == null) return false;
        return NetworkGameManager.Instance.players.Contains(this);
    }

    [Command]
    public void CmdSetPlayerId(string id)
    {
        playerId = id;
    }

    [Command]
    public void CmdPlaceCard(int cardId, int slotIndex)
    {
        var msg = new PlaceCardMessage { playerId = playerId, cardId = cardId, slotIndex = slotIndex };
        string json = NetworkMessageHelper.ToJson(msg);


        foldedCardCount++;

        if (NetworkGameManager.Instance != null)
        {
            Debug.Log($"<color=magenta>[→ CMD] Calling server OnCardPlaced</color>");
            NetworkGameManager.Instance.OnCardPlaced(msg);
        }
        else
        {
            Debug.Log($"<color=red>[✗ CMD] NetworkGameManager.Instance NULL!</color>");
        }

        RpcReceivePlaceCard(json, playerIndex);
    }

    [ClientRpc]
    void RpcReceivePlaceCard(string json, int placingPlayerIndex)
    {
        var msg = NetworkMessageHelper.FromJson<PlaceCardMessage>(json);

        if (placingPlayerIndex == playerIndex && isLocalPlayer)
            Debug.Log($"[Client] YOU placed card {msg.cardId} in slot {msg.slotIndex}");
        else
            Debug.Log($"[Client] OPPONENT placed card in slot {msg.slotIndex}");
    }

    [Command]
    public void CmdEndTurn()
    {
        isReady = true;
        var msg = new EndTurnMessage { playerId = playerId };
        string json = NetworkMessageHelper.ToJson(msg);

        RpcReceiveEndTurn(json, playerIndex);

        if (NetworkGameManager.Instance != null)
            NetworkGameManager.Instance.PlayerEndedTurnManually(playerId);
    }

    [ClientRpc]
    void RpcReceiveEndTurn(string json, int endingPlayerIndex)
    {
        if (endingPlayerIndex == playerIndex && isLocalPlayer)
            Debug.Log("[Client] YOU ended turn");
        else
            Debug.Log("[Client] OPPONENT ended turn");
    }

    [Command]
    public void CmdUpdateScore(int newScore)
    {
        score = newScore;
        var msg = new ScoreUpdateMessage { playerId = playerId, newScore = newScore };
        RpcReceiveScoreUpdate(NetworkMessageHelper.ToJson(msg), playerIndex);
    }

    [ClientRpc]
    void RpcReceiveScoreUpdate(string json, int scoringPlayerIndex)
    {
        var msg = NetworkMessageHelper.FromJson<ScoreUpdateMessage>(json);

        if (scoringPlayerIndex == playerIndex && isLocalPlayer)
            Debug.Log($"[Client] YOUR score: {msg.newScore}");
        else
            Debug.Log($"[Client] OPPONENT score: {msg.newScore}");
    }

    public void ResetForNewTurn()
    {
        if (isServer)
        {
            isReady = false;
            foldedCardCount = 0;
        }
    }

    public bool IsLocalPlayer() { return isLocalPlayer; }
}