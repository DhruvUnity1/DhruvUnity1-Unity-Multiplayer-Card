using TMPro;
using UnityEngine;

public class TurnTimerView : MonoBehaviour
{
    public TurnManager TurnManager;
    public TextMeshProUGUI Text;

    private void Update()
    {
        float time;

        // Read from server timer if multiplayer
        if (NetworkGameManager.Instance != null && NetworkGameManager.Instance.gameStarted)
        {
            time = NetworkGameManager.Instance.serverTimer;
        }
        else
        {
            time = TurnManager.GetRemainingTime();
        }

        if (time < 0) time = 0;

        Text.text = "Time: " + Mathf.CeilToInt(time).ToString();
    }
}