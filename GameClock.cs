using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class GameClock : NetworkBehaviour
{
    public static GameClock Instance;
    [SerializeField] private TMP_Text timeText;
    private NetworkVariable<float> totalGameTimeInSeconds = new NetworkVariable<float>(0f);

    private void Awake()
    {
        Instance = this;
    }

    private void FixedUpdate()
    {
        if (IsServer)
        {
            totalGameTimeInSeconds.Value += Time.deltaTime;
        }

        DisplayTimeInSeconds(totalGameTimeInSeconds.Value);
    }

    public void DisplayTimeInSeconds(float seconds)
    {
        int roundedSeconds = Mathf.RoundToInt(seconds); 
        int totalMinutes = roundedSeconds / 60;
        int remainingSeconds = roundedSeconds % 60;

        timeText.text = string.Format("{0:00}:{1:00}", totalMinutes, remainingSeconds);
    }

    public float GetTotalGameTimeInSeconds()
    {
        return totalGameTimeInSeconds.Value;
    }
}
