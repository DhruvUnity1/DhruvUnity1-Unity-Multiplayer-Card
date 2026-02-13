using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.LocalCardsPlaced += OnLocalCardsPlaced;
        GameEvents.OpponentCardsRevealed += OnOpponentCardsRevealed;
    }

    private void OnDisable()
    {
        GameEvents.LocalCardsPlaced -= OnLocalCardsPlaced;
        GameEvents.OpponentCardsRevealed -= OnOpponentCardsRevealed;
    }

    public void SpawnMyCard(int cardId)
    {
        Debug.Log("Spawn My Card: " + cardId);
    }

    public void UpdateOpponentHand(int count)
    {
        Debug.Log("Opponent Hand Count: " + count);
    }

    public void ShowOpponentFoldCount(int count)
    {
        Debug.Log("Opponent Folded: " + count);
    }

      private void OnLocalCardsPlaced(string localPlayerId, List<CardData> cardsPlayed, int slotIndex)
    {
        DisplayLocalCardsInSlots(cardsPlayed, slotIndex);
    }

 
    private void OnOpponentCardsRevealed(string opponentPlayerId, List<CardData> cardsPlayed, int slotIndex)
    {
        DisplayOpponentCardsInSlots(cardsPlayed, slotIndex);
    }

   
    public void DisplayLocalCardsInSlots(List<CardData> cards, int slotIndex)
    {
        Debug.Log($"[UIManager.DisplayLocal] Slot {slotIndex}, {cards?.Count ?? 0} cards");

        if (slotIndex < 0 || slotIndex > 5)
        {
            return;
        }

        // Get slots from SelectionManager
        if (SelectionManager.Instance == null)
        {
            return;
        }

        List<FoldSlot> playerASlots = SelectionManager.Instance.PlayerASlots;
        if (playerASlots == null || playerASlots.Count == 0)
        {
            return;
        }

        if (slotIndex >= playerASlots.Count)
        {
            return;
        }

        FoldSlot targetSlot = playerASlots[slotIndex];
        if (targetSlot == null || targetSlot.PreviewText == null)
        {
            return;
        }

        if (cards == null || cards.Count == 0)
        {
            return;
        }

        string cardsDisplay = "";
        int totalPower = 0;
        foreach (var card in cards)
        {
            cardsDisplay += card.name + " (" + card.power + ") ";
            totalPower += card.power;
        }
        cardsDisplay += "| Total: " + totalPower;

        targetSlot.PreviewText.text = cardsDisplay;
      
    }

    public void DisplayOpponentCardsInSlots(List<CardData> cards, int slotIndex)
    {
        Debug.Log($"[UIManager.DisplayOpponent] Slot {slotIndex}, {cards?.Count ?? 0} cards");

        if (slotIndex < 0 || slotIndex > 5)
        {
            Debug.LogWarning($"[UIManager] Invalid slot index: {slotIndex}");
            return;
        }

        // Get slots from SelectionManager (single source of truth)
        if (SelectionManager.Instance == null)
        {
            return;
        }

        List<FoldSlot> playerBSlots = SelectionManager.Instance.PlayerBSlots;
        if (playerBSlots == null || playerBSlots.Count == 0)
        {
            return;
        }

        if (slotIndex >= playerBSlots.Count)
        {
            return;
        }

        FoldSlot targetSlot = playerBSlots[slotIndex];
        if (targetSlot == null || targetSlot.PreviewText == null)
        {
            return;
        }

        if (cards == null || cards.Count == 0)
        {
            return;
        }

        string cardsDisplay = "";
        int totalPower = 0;
        foreach (var card in cards)
        {
            cardsDisplay += card.name + " (" + card.power + ") ";
            totalPower += card.power;
        }
        cardsDisplay += "| Total: " + totalPower;

        targetSlot.PreviewText.text = cardsDisplay;
    }

    public void ClearAllSlots()
    {
        if (SelectionManager.Instance == null)
            return;

        foreach (var slot in SelectionManager.Instance.PlayerASlots)
            if (slot != null && slot.PreviewText != null)
                slot.PreviewText.text = "";

        foreach (var slot in SelectionManager.Instance.PlayerBSlots)
            if (slot != null && slot.PreviewText != null)
                slot.PreviewText.text = "";

    }

   
    public void ClearSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex > 5 || SelectionManager.Instance == null)
            return;

        if (slotIndex < SelectionManager.Instance.PlayerASlots.Count)
        {
            var slot = SelectionManager.Instance.PlayerASlots[slotIndex];
            if (slot != null && slot.PreviewText != null)
                slot.PreviewText.text = "";
        }

        if (slotIndex < SelectionManager.Instance.PlayerBSlots.Count)
        {
            var slot = SelectionManager.Instance.PlayerBSlots[slotIndex];
            if (slot != null && slot.PreviewText != null)
                slot.PreviewText.text = "";
        }

    }
}