using UnityEngine;

public class FoldSlotBinder : MonoBehaviour
{
    public FoldSlot[] Slots;

    private void Start()
    {
        SelectionManager.Instance.Slots.AddRange(Slots);

        int slotCount = Slots.Length;
        int halfCount = slotCount / 2;

        var playerASlots = new System.Collections.Generic.List<FoldSlot>();
        var playerBSlots = new System.Collections.Generic.List<FoldSlot>();

        for (int i = 0; i < slotCount; i++)
        {
            if (i < halfCount)
                playerASlots.Add(Slots[i]);
            else
                playerBSlots.Add(Slots[i]);
        }

        // // Initialize the SelectionManager with player-specific slots
        // SelectionManager.Instance.InitializeSlots(playerASlots, playerBSlots);

        Debug.Log($"[FoldSlotBinder] Slots initialized - Total: {slotCount}, Player A: {playerASlots.Count}, Player B: {playerBSlots.Count}");
    }
}