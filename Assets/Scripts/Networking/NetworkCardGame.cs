using Mirror;
using UnityEngine;
using System.Collections.Generic;

public class NetworkCardGame : NetworkBehaviour
{
    public static NetworkCardGame Instance;

    private List<NetworkPlayer> players = new List<NetworkPlayer>();

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterPlayer(NetworkPlayer player)
    {
        if (!isServer) return;

        players.Add(player);

        if (players.Count == 2)
            StartGame();
    }

    [Server]
    void StartGame()
    {
        Debug.Log("Both players connected — starting game");

        RpcStartGame();
    }

    [ClientRpc]
    void RpcStartGame()
    {
        FindObjectOfType<GameManager>().StartMultiplayerGame(true);
    }
}