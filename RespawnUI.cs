using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class RespawnUI : MonoBehaviour
{
    public static RespawnUI Instance;

    [SerializeField] private TMP_Text countdownText;

    private void Awake()
    {
        Instance = this;
        countdownText.text = "";
    }

    public void StartCountdown(float time)
    {
        StopAllCoroutines();
        StartCoroutine(CountdownCoroutine(time));
    }

    private IEnumerator CountdownCoroutine(float time)
    {
        float t = time;

        while (t > 0f)
        {
            countdownText.text = "Respawning in " + Mathf.CeilToInt(t).ToString();
            t -= Time.deltaTime;
            yield return null;
        }

        countdownText.text = "";
    }
}