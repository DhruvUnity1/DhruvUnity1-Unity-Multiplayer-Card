using UnityEngine;

public class TurnFlowController : MonoBehaviour
{
    public TurnManager TurnManager;
    public RevealManager RevealManager;

    public HandView PlayerAHand;
    public HandView PlayerBHand;

    private void OnEnable()
    {
        GameEvents.RevealFinished += OnRevealFinished;
    }

    private void OnDisable()
    {
        GameEvents.RevealFinished -= OnRevealFinished;
    }

    private void OnRevealFinished()
    {
        Debug.Log("=== [TurnFlowController] REVEAL FINISHED ===");

        Debug.Log("--- SLOT STATES BEFORE CLEAR ---");
        foreach (var slot in SelectionManager.Instance.Slots)
        {
            Debug.Log(slot.GetDebugInfo());
        }
        SelectionManager.Instance.Locked = false;

        Debug.Log("--- CLEARING SLOTS NOW ---");
        SelectionManager.Instance.ClearAfterReveal();

        Debug.Log("--- SLOT STATES AFTER CLEAR ---");
        foreach (var slot in SelectionManager.Instance.Slots)
        {
            Debug.Log(slot.GetDebugInfo());
        }

      
        DrawCards();
        RefreshHands();
        TurnManager.EndTurn();
    }

    private void DrawCards()
    {
        Debug.Log("PlayerAHand: " + PlayerAHand);
        Debug.Log("PlayerBHand: " + PlayerBHand);

        if (RevealManager.PlayerA.Deck.HasCards())
        {
            var card = RevealManager.PlayerA.Deck.Draw();
            RevealManager.PlayerA.Hand.Add(card);
            Debug.Log($"[TurnFlow] Player A drew: {card.Data.name}");
        }

        if (RevealManager.PlayerB.Deck.HasCards())
        {
            var card = RevealManager.PlayerB.Deck.Draw();
            RevealManager.PlayerB.Hand.Add(card);
            Debug.Log($"[TurnFlow] Player B drew: {card.Data.name}");
        }
    }

    private void RefreshHands()
    {
        Debug.Log("[TurnFlow] Refreshing hands");
        PlayerAHand.Populate(RevealManager.PlayerA);
        PlayerBHand.Populate(RevealManager.PlayerB);
    }
}