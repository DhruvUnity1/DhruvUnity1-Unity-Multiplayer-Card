using Mirror;
using UnityEngine;

public class NetworkSelectionSender : NetworkBehaviour
{
    public static NetworkSelectionSender Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void SendSelection(int cardId)
    {
        CmdSendSelection(cardId);
    }

    [Command]
    void CmdSendSelection(int cardId)
    {
        RpcReceiveSelection(cardId);
    }

    [ClientRpc]
    void RpcReceiveSelection(int cardId)
    {
        Debug.Log("Card selected: " + cardId);

        // TO-DO: Apply remote selection visually
    }
}