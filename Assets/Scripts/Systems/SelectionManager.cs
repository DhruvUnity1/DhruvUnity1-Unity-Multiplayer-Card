using System.Collections.Generic;
using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance { get; private set; }

    public TurnManager TurnManager;
    public GameObject CardPrefab;

    public List<FoldSlot> Slots = new List<FoldSlot>();

    public List<FoldSlot> PlayerASlots = new List<FoldSlot>();
    public List<FoldSlot> PlayerBSlots = new List<FoldSlot>();

    private List<CardInstance> selectedCards = new List<CardInstance>();
    private Dictionary<CardInstance, CardView> cardViewMap = new Dictionary<CardInstance, CardView>();
    private HashSet<CardInstance> placedCards = new HashSet<CardInstance>();

    public bool Locked;
    private int totalCost;

    private int localPlayerId = 0;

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

    /// <summary>
    /// Set which player is local (0 = Player A, 1 = Player B)
    /// </summary>
    public void SetLocalPlayerId(int playerId)
    {
        localPlayerId = playerId;
        Debug.Log($"[SelectionManager] Local player set to: {(playerId == 0 ? "A" : "B")}");
    }

    /// <summary>
    /// Initialize player-specific slots from the RevealManager
    /// </summary>
    public void InitializeSlots(List<FoldSlot> playerASlots, List<FoldSlot> playerBSlots)
    {
        PlayerASlots = playerASlots;
        PlayerBSlots = playerBSlots;

        // Rebuild the combined Slots list for backward compatibility
        Slots.Clear();
        Slots.AddRange(PlayerASlots);
        Slots.AddRange(PlayerBSlots);

        Debug.Log($"[SelectionManager] Initialized slots - Player A: {PlayerASlots.Count}, Player B: {PlayerBSlots.Count}");
    }

    /// <summary>
    /// Get the slots for the local player
    /// </summary>
    private List<FoldSlot> GetLocalPlayerSlots()
    {
        return localPlayerId == 0 ? PlayerASlots : PlayerBSlots;
    }

    public void Toggle(CardInstance card, CardView view)
    {
        if (Locked) return;
        if (IsCardPlaced(card)) return;

        // If already selected, deselect it
        if (selectedCards.Contains(card))
        {
            selectedCards.Remove(card);
            cardViewMap.Remove(card);
            totalCost -= card.Data.cost;
            view.SetSelected(false);
            return;
        }

        // Check cost
        int availableCost = TurnManager.GetAvailableCost();
        int newTotalCost = totalCost + card.Data.cost;

        if (newTotalCost > availableCost)
        {
            Debug.Log($"Not enough cost! Need {newTotalCost}, have {availableCost}");
            return;
        }

        // Select the card
        selectedCards.Add(card);
        cardViewMap[card] = view;
        totalCost = newTotalCost;
        view.SetSelected(true);
    }

    public void PlaceCard(CardInstance card, CardView view)
    {
        if (Locked) return;
        if (!selectedCards.Contains(card)) return;
        if (IsCardPlaced(card)) return;

        // Find next available slot in local player's slots
        int nextSlotIndex = GetNextAvailableSlot();
        if (nextSlotIndex == -1)
        {
            Debug.Log("No available slots!");
            return;
        }

        Debug.Log($"Placing {card.Data.name} in slot {nextSlotIndex} (Local Player {(localPlayerId == 0 ? "A" : "B")})");

        // Get the actual slot from local player's slots
        List<FoldSlot> localSlots = GetLocalPlayerSlots();
        FoldSlot targetSlot = localSlots[nextSlotIndex];

        // Preview in the slot
        targetSlot.Preview(card);

        // Mark as placed
        placedCards.Add(card);

        // Remove from hand
        card.Owner.Hand.Remove(card);

        // NETWORK: Send card placement to server
        // The slot index is relative to local player (0-4)
        var localPlayer = NetworkGameManager.Instance?.GetLocalPlayer();
        if (localPlayer != null)
        {
            localPlayer.CmdPlaceCard(card.Data.id, nextSlotIndex);
        }

        // Clean up selection
        selectedCards.Remove(card);
        cardViewMap.Remove(card);
        totalCost -= card.Data.cost;

        // Destroy the view in hand
        view.SetSelected(false);
        Destroy(view.gameObject);
    }

    private int GetNextAvailableSlot()
    {
        List<FoldSlot> localSlots = GetLocalPlayerSlots();

        for (int i = 0; i < localSlots.Count; i++)
        {
            if (!localSlots[i].IsOccupied())
                return i;
        }
        return -1;
    }

    public bool IsCardPlaced(CardInstance card)
    {
        return placedCards.Contains(card);
    }

    public List<CardInstance> GetSelected()
    {
        return selectedCards;
    }

    public void CommitToSlots()
    {
        List<FoldSlot> localSlots = GetLocalPlayerSlots();

        foreach (var slot in localSlots)
        {
            if (slot.GetCard() != null && !slot.IsCommitted())
            {
                slot.Commit(CardPrefab);
            }
        }

        // Clear selections (but keep placedCards)
        selectedCards.Clear();
        cardViewMap.Clear();
        totalCost = 0;
    }

    public void ClearAfterReveal()
    {
        // Only clear the visual slots for the local player
        List<FoldSlot> localSlots = GetLocalPlayerSlots();
        foreach (var slot in localSlots)
        {
            slot.ClearAfterReveal();
        }

        // Clear placed cards tracking for new turn
        placedCards.Clear();

        selectedCards.Clear();
        cardViewMap.Clear();
        totalCost = 0;
    }

    public int GetPlacedCardCount()
    {
        int count = 0;
        List<FoldSlot> localSlots = GetLocalPlayerSlots();

        foreach (var slot in localSlots)
        {
            if (slot.IsOccupied())
                count++;
        }
        return count;
    }
}