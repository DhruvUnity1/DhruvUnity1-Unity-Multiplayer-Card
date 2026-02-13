using UnityEngine;
using TMPro;

public class FoldSlot : MonoBehaviour
{
    public TextMeshProUGUI PreviewText;
    public Transform CardAnchor;
    public GameObject CardPrefab;

    private CardInstance currentCard;
    private GameObject spawnedCardObject;
    private bool isCommitted;
    private bool hasBeenUsed; // Track if this slot was ever used

    private void Start()
    {
        // Initialize with empty state
        if (PreviewText != null)
        {
            PreviewText.text = "";
        }
    }

    public void Preview(CardInstance card)
    {
        currentCard = card;

        Debug.Log($"[FoldSlot {gameObject.name}] Previewing: {card.Data.name}");

        if (PreviewText != null)
        {
            PreviewText.text = card.Data.name;
            PreviewText.gameObject.SetActive(true);
        }
    }

    public void Commit(GameObject cardPrefab)
    {
        if (currentCard == null)
        {
            Debug.LogWarning($"[FoldSlot {gameObject.name}] Cannot commit - no card!");
            return;
        }

        if (isCommitted)
        {
            Debug.LogWarning($"[FoldSlot {gameObject.name}] Already committed!");
            return;
        }

        GameObject prefabToUse = cardPrefab != null ? cardPrefab : CardPrefab;

        if (prefabToUse == null)
        {
            Debug.LogError($"[FoldSlot {gameObject.name}] No card prefab available!");
            return;
        }

        Debug.Log($"[FoldSlot {gameObject.name}] Committing: {currentCard.Data.name}");

        // Destroy old visual if exists
        if (spawnedCardObject != null)
        {
            Destroy(spawnedCardObject);
        }

        // Spawn card visual
        spawnedCardObject = Instantiate(prefabToUse, CardAnchor);

        var view = spawnedCardObject.GetComponent<CardView>();
        if (view != null)
        {
            view.Setup(currentCard, currentCard.Owner.PlayerId);
            view.MarkAsPlaced();
        }

        isCommitted = true;
        hasBeenUsed = true;

        // KEEP the preview text visible showing the card name
        if (PreviewText != null)
        {
            PreviewText.text = currentCard.Data.name;
            PreviewText.gameObject.SetActive(true);
        }
    }

    public void Clear()
    {
        // Only clear if not committed
        if (isCommitted) return;

        Debug.Log($"[FoldSlot {gameObject.name}] Clearing preview");

        currentCard = null;

        if (PreviewText != null)
        {
            PreviewText.text = "";
        }
    }

    public CardInstance GetCard()
    {
        return currentCard;
    }

    public bool IsOccupied()
    {
        // Slot is occupied if it has a card OR has been used
        return currentCard != null || hasBeenUsed;
    }

    public bool IsCommitted()
    {
        return isCommitted;
    }

    // Call this after reveal to prepare for next turn
    // But KEEP the card name visible
    public void ClearAfterReveal()
    {
        Debug.Log($"[FoldSlot {gameObject.name}] ClearAfterReveal - Keeping card name: {currentCard?.Data.name}");

        // Destroy the visual card object (the 3D/2D card representation)
        if (spawnedCardObject != null)
        {
            Destroy(spawnedCardObject);
            spawnedCardObject = null;
        }

        // DO NOT clear currentCard - keep the reference
        // DO NOT clear isCommitted - keep it committed
        // DO NOT clear hasBeenUsed - this slot is now "taken"
        // DO NOT clear PreviewText - keep the name visible!

        // The slot will now return true for IsOccupied()
        // So new cards will skip this slot and go to the next one
    }

    // Only call this to completely reset the slot (e.g., new game)
    public void HardReset()
    {
        if (spawnedCardObject != null)
        {
            Destroy(spawnedCardObject);
            spawnedCardObject = null;
        }

        currentCard = null;
        isCommitted = false;
        hasBeenUsed = false;

        if (PreviewText != null)
        {
            PreviewText.text = "";
        }
    }

    public string GetDebugInfo()
    {
        return $"Slot: {gameObject.name}, Card: {currentCard?.Data.name ?? "None"}, Committed: {isCommitted}, Used: {hasBeenUsed}, Text: '{PreviewText?.text ?? "No Text"}'";
    }
}