using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Mirror;

public class NetworkGameManager : NetworkBehaviour
{
    public static NetworkGameManager Instance;

    [Header("References")]
    public GameManager gameManager;
    public TurnManager turnManager;
    public RevealManager revealManager;

    [Header("Network State")]
    [SyncVar] public int currentTurn = 1;
    [SyncVar] public bool isRevealing = false;
    [SyncVar] public bool gameStarted = false;
    [SyncVar] public float serverTimer = 30f;

    public List<NetworkPlayer> players = new List<NetworkPlayer>();
    private Dictionary<string, List<PlaceCardMessage>> placedCardsByPlayer = new Dictionary<string, List<PlaceCardMessage>>();


    private Dictionary<string, int> playerSlotCounters = new Dictionary<string, int>();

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

    private void Update()
    {
        if (!isServer || !gameStarted || isRevealing) return;

        if (serverTimer > 0)
        {
            serverTimer -= Time.deltaTime;
            if (serverTimer <= 0)
            {
                ServerForceEndTurn();
            }
        }
    }

    [Server]
    public void RegisterPlayer(NetworkPlayer player)
    {
        if (players.Contains(player))
        {
            return;
        }
        players.Add(player);
        player.playerIndex = players.Count - 1;

        if (!playerSlotCounters.ContainsKey(player.playerId))
        {
            playerSlotCounters[player.playerId] = 0;
        }

        if (players.Count == 2)
        {
            StartGame();
        }
    }

    [Server]
    void StartGame()
    {
        gameStarted = true;
        var msg = new GameStartMessage { playerIds = players.Select(p => p.playerId).ToList() };
        RpcGameStart(NetworkMessageHelper.ToJson(msg));
        StartCoroutine(StartFirstTurnDelayed());
    }

    IEnumerator StartFirstTurnDelayed()
    {
        yield return new WaitForSeconds(0.5f);
        StartNewTurn(1);
    }

    [ClientRpc]
    void RpcGameStart(string json)
    {

        if (gameManager != null)
            gameManager.StartMultiplayerGame(true);
    }

    [Server]
    void StartNewTurn(int turnNumber)
    {
        currentTurn = turnNumber;
        serverTimer = 30f;  // 7 seconds per round for now test

        foreach (var player in players)
            player.ResetForNewTurn();

        placedCardsByPlayer.Clear();

        var msg = new TurnStartMessage { turnNumber = turnNumber, availableCost = turnNumber };
        RpcTurnStart(NetworkMessageHelper.ToJson(msg));
    }

    [ClientRpc]
    void RpcTurnStart(string json)
    {
        var msg = NetworkMessageHelper.FromJson<TurnStartMessage>(json);
        Debug.Log($"[Client] Turn {msg.turnNumber} started, cost: {msg.availableCost}");

        if (SelectionManager.Instance != null)
            SelectionManager.Instance.Locked = false;

        if (turnManager != null)
        {
            turnManager.CurrentTurn = msg.turnNumber;
            GameEvents.InvokeTurnStarted(msg.turnNumber);
        }
    }

    [Server]
    void ServerForceEndTurn()
    {
        Debug.Log("[Server] Force ending turn");
        RpcCommitAllCards();
        StartCoroutine(DelayedStartReveal());
    }

    IEnumerator DelayedStartReveal()
    {
        yield return new WaitForSeconds(0.3f);
        StartRevealPhase();
    }

    [ClientRpc]
    void RpcCommitAllCards()
    {
        Debug.Log("[Client] Server forcing commit");
        if (SelectionManager.Instance != null)
        {
            SelectionManager.Instance.CommitToSlots();
            SelectionManager.Instance.Locked = true;
        }
    }

    public void OnCardPlaced(PlaceCardMessage msg)
    {
        if (!isServer) return;
        if (!placedCardsByPlayer.ContainsKey(msg.playerId))
            placedCardsByPlayer[msg.playerId] = new List<PlaceCardMessage>();
        placedCardsByPlayer[msg.playerId].Add(msg);
    }

    [Server]
    public void PlayerEndedTurnManually(string playerId)
    {
        Debug.Log($"[Server] Player {playerId} manually ended turn");
        var player = players.FirstOrDefault(p => p.playerId == playerId);
        if (player != null) player.isReady = true;
        CheckBothPlayersReady();
    }

    [Server]
    public void CheckBothPlayersReady()
    {
        if (players.Count < 2) return;
        bool allReady = players.All(p => p.isReady);

        if (allReady)
        {
            Debug.Log("[Server] Both ready - Starting reveal");
            StartRevealPhase();
        }
    }

    [Server]
    void StartRevealPhase()
    {
        isRevealing = true;
        serverTimer = 0;

        string initiativePlayerId = DetermineInitiative();
        var msg = new StartRevealMessage { initiativePlayerId = initiativePlayerId };
        RpcStartReveal(NetworkMessageHelper.ToJson(msg));

        StartCoroutine(RevealSequence(initiativePlayerId));
    }

    [ClientRpc]
    void RpcStartReveal(string json)
    {
        Debug.Log("[Client] Reveal started");
        if (SelectionManager.Instance != null)
            SelectionManager.Instance.Locked = true;
    }

    string DetermineInitiative()
    {
        if (players.Count < 2) return players[0].playerId;
        return players[0].score > players[1].score ? players[0].playerId :
               players[1].score > players[0].score ? players[1].playerId :
               Random.value > 0.5f ? players[0].playerId : players[1].playerId;
    }

    [Server]
    IEnumerator RevealSequence(string initiativePlayerId)
    {
        var initiativePlayer = players.FirstOrDefault(p => p.playerId == initiativePlayerId);
        var otherPlayer = players.FirstOrDefault(p => p.playerId != initiativePlayerId);

        if (initiativePlayer == null || otherPlayer == null) yield break;

        var initiativeCards = placedCardsByPlayer.ContainsKey(initiativePlayerId) ? placedCardsByPlayer[initiativePlayerId] : new List<PlaceCardMessage>();
        var otherCards = placedCardsByPlayer.ContainsKey(otherPlayer.playerId) ? placedCardsByPlayer[otherPlayer.playerId] : new List<PlaceCardMessage>();

        int max = Mathf.Max(initiativeCards.Count, otherCards.Count);
        Debug.Log($"[Server] Revealing {max} cards");

        for (int i = 0; i < max; i++)
        {
            if (i < initiativeCards.Count)
            {
                yield return StartCoroutine(RevealSingleCard(initiativePlayer, initiativeCards[i]));
                yield return new WaitForSeconds(0.5f);
            }
            if (i < otherCards.Count)
            {
                yield return StartCoroutine(RevealSingleCard(otherPlayer, otherCards[i]));
                yield return new WaitForSeconds(0.5f);
            }
        }

        yield return new WaitForSeconds(0.5f);
        EndReveal();
    }

    [Server]
    IEnumerator RevealSingleCard(NetworkPlayer player, PlaceCardMessage cardMsg)
    {
        int power = GetCardPower(cardMsg.cardId);
        string cardName = GetCardName(cardMsg.cardId);

        var msg = new RevealSingleCardMessage
        {
            playerId = player.playerId,
            cardId = cardMsg.cardId,
            orderIndex = cardMsg.slotIndex,
            power = power
        };

        // Show card name in UI
        RpcShowCardInSlot(player.playerIndex, cardMsg.slotIndex, cardName, power);

        RpcRevealCard(NetworkMessageHelper.ToJson(msg));
        player.score += power;
        player.CmdUpdateScore(player.score);
        yield return new WaitForSeconds(0.3f);
    }

    [ClientRpc]
    void RpcShowCardInSlot(int playerIndex, int slotIndex, string cardName, int power)
    {
        Debug.Log($"[Client] Revealing Player {playerIndex} card '{cardName}' in slot {slotIndex} with power {power}");

        // NOTE: Dont update slot text here
    }

    [ClientRpc]
    void RpcRevealCard(string json)
    {
        var msg = NetworkMessageHelper.FromJson<RevealSingleCardMessage>(json);
    }

    string GetCardName(int cardId)
    {
        if (CardDatabase.Instance != null)
        {
            var card = CardDatabase.Instance.Cards.Find(c => c.id == cardId);
            if (card != null) return card.name;
        }
        return "Unknown";
    }

    int GetCardPower(int cardId)
    {
        if (CardDatabase.Instance != null)
        {
            var card = CardDatabase.Instance.Cards.Find(c => c.id == cardId);
            if (card != null) return card.power;
        }
        return 1;
    }

    int GetCardCost(int cardId)
    {
        if (CardDatabase.Instance != null)
        {
            var card = CardDatabase.Instance.Cards.Find(c => c.id == cardId);
            if (card != null) return card.cost;
        }
        return 0;
    }

    [Server]
    void EndReveal()
    {
        isRevealing = false;
        SendRoundResults();

        if (currentTurn >= 6)
        {
            EndGame();
        }
        else
        {
            RpcInvokeRevealFinished();

            StartCoroutine(StartNextTurnDelayed());
        }
    }

    [Server]
    void SendRoundResults()
    {

        foreach (var player in players)
        {

            int currentSlotIndex = playerSlotCounters.ContainsKey(player.playerId) ? playerSlotCounters[player.playerId] : 0;

            var roundResult = new RoundResultMessage
            {
                playerId = player.playerId,
                roundNumber = currentTurn,
                slotIndex = currentSlotIndex,
                cardsPlayed = new List<CardData>()
            };


            if (placedCardsByPlayer.ContainsKey(player.playerId))
            {
                int totalPower = 0;
                foreach (var cardMsg in placedCardsByPlayer[player.playerId])
                {
                    var cardData = new CardData
                    {
                        id = cardMsg.cardId,
                        name = GetCardName(cardMsg.cardId),
                        cost = GetCardCost(cardMsg.cardId),
                        power = GetCardPower(cardMsg.cardId)
                    };
                    roundResult.cardsPlayed.Add(cardData);
                    totalPower += cardData.power;
                }
                roundResult.totalPower = totalPower;


                playerSlotCounters[player.playerId] = currentSlotIndex + 1;

            }
            else
            {
                Debug.Log($"<color=red>[NO CARDS] Player {player.playerId} has no stored cards! Slot remains {currentSlotIndex}</color>");
            }

            // Send to all clients
            RpcReceiveRoundResult(NetworkMessageHelper.ToJson(roundResult));
        }
    }

    [ClientRpc]
    void RpcReceiveRoundResult(string json)
    {
        var roundResult = NetworkMessageHelper.FromJson<RoundResultMessage>(json);
        OnRoundResultReceived(roundResult);
    }

    private void OnRoundResultReceived(RoundResultMessage roundResult)
    {
        var localPlayer = GetLocalPlayer();
        if (localPlayer == null)
        {
            Debug.LogWarning($"<color=red>[✗ ROUTE] LOCAL PLAYER NULL! Cannot route cards</color>");
            return;
        }

        bool isLocalPlayerCards = (roundResult.playerId == localPlayer.playerId);

        if (isLocalPlayerCards)
        {
            GameEvents.InvokeLocalCardsPlaced(roundResult.playerId, roundResult.cardsPlayed, roundResult.slotIndex);
        }
        else
        {
            GameEvents.InvokeOpponentCardsRevealed(roundResult.playerId, roundResult.cardsPlayed, roundResult.slotIndex);
        }
    }

    IEnumerator StartNextTurnDelayed()
    {
        yield return new WaitForSeconds(1f);
        StartNewTurn(currentTurn + 1);
    }

    [ClientRpc]
    void RpcInvokeRevealFinished()
    {
        GameEvents.InvokeRevealFinished();
    }

    [Server]
    void EndGame()
    {
        if (players.Count < 2) return;
        string winnerId = players[0].score > players[1].score ? players[0].playerId :
                         players[1].score > players[0].score ? players[1].playerId : "";
        var msg = new GameEndMessage { winnerId = winnerId, player1Score = players[0].score, player2Score = players[1].score };
        RpcGameEnd(NetworkMessageHelper.ToJson(msg));
    }

    [ClientRpc]
    void RpcGameEnd(string json)
    {
        var msg = NetworkMessageHelper.FromJson<GameEndMessage>(json);

        GameEvents.InvokeGameEnded();
    }

    public void OnScoreUpdated(ScoreUpdateMessage msg) { }

    public NetworkPlayer GetLocalPlayer()
    {
        NetworkPlayer[] allPlayers = FindObjectsOfType<NetworkPlayer>();

        foreach (var player in allPlayers)
        {
            if (player != null && player.isLocalPlayer)
            {
                Debug.Log($"[GetLocalPlayer] Found local player: {player.playerId} (playerIndex: {player.playerIndex})");
                return player;
            }
        }

        return null;
    }

    public float GetRemainingTime() { return serverTimer; }
}