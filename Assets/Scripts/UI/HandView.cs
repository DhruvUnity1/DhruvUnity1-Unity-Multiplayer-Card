using UnityEngine;
using System.Collections.Generic;

public class HandView : MonoBehaviour
{
    public GameObject CardPrefab;
    public Transform Container;

    private PlayerRuntime owner;

    public void Populate(PlayerRuntime player)
    {
        owner = player;

        // Clear ALL children
        List<GameObject> toDestroy = new List<GameObject>();
        foreach (Transform child in Container)
        {
            toDestroy.Add(child.gameObject);
        }

        foreach (var obj in toDestroy)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        Debug.Log($"[HandView] Populating hand for Player {player.PlayerId} with {player.Hand.Count} cards");

        // Create cards for current hand
        foreach (var card in player.Hand)
        {
            // Skip if card is already placed
            if (SelectionManager.Instance != null && SelectionManager.Instance.IsCardPlaced(card))
            {
                Debug.Log($"[HandView] Skipping {card.Data.name} - already placed");
                continue;
            }

            var go = Instantiate(CardPrefab, Container);

            var view = go.GetComponent<CardView>();
            if (view != null)
            {
                view.Setup(card, player.PlayerId);
            }
        }
    }
}