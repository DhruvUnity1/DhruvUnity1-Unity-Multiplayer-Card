using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RevealManager : MonoBehaviour
{
    public PlayerRuntime PlayerA;
    public PlayerRuntime PlayerB;

    public List<FoldSlot> PlayerASlots;
    public List<FoldSlot> PlayerBSlots;

    public void StartReveal()
    {
        StartCoroutine(RevealRoutine());
    }

    private IEnumerator RevealRoutine()
    {
        var a = GetCards(PlayerASlots);
        var b = GetCards(PlayerBSlots);

        int max = Mathf.Max(a.Count, b.Count);

        for (int i = 0; i < max; i++)
        {
            if (i < a.Count)
            {
                PlayerA.Score += a[i].Data.power;
                yield return new WaitForSeconds(0.5f);
            }

            if (i < b.Count)
            {
                PlayerB.Score += b[i].Data.power;
                yield return new WaitForSeconds(0.5f);
            }
        }

        GameEvents.InvokeRevealFinished();
    }

    private List<CardInstance> GetCards(List<FoldSlot> slots)
    {
        List<CardInstance> list = new List<CardInstance>();

        foreach (var s in slots)
        {
            var c = s.GetCard();
            if (c != null)
                list.Add(c);
        }

        return list;
    }
}