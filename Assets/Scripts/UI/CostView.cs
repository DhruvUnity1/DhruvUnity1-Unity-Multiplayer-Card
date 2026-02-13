using TMPro;
using UnityEngine;

public class CostView : MonoBehaviour
{
    public TextMeshProUGUI Text;

    private void OnEnable()
    {
        GameEvents.CostUpdated += UpdateCost;
    }

    private void OnDisable()
    {
        GameEvents.CostUpdated -= UpdateCost;
    }

    private void UpdateCost(int cost)
    {
        Text.text = $"Round: {NetworkGameManager.Instance.currentTurn}/6\nCost can select: {cost}";
        Debug.Log($"[GameEvents] TurnStarted invoked for turn {NetworkGameManager.Instance.currentTurn}");
    }
}