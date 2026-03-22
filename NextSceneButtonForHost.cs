using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class NextSceneButtonForHost : NetworkBehaviour
{
    [SerializeField] private GameObject button;
    [SerializeField] private TMP_Text countDownText;
    [SerializeField] private int countDownTimeInSeconds = 3;
    [SerializeField] private string nextSceneName;
    [SerializeField] private CursorLockMode lockModeAfterLoad = CursorLockMode.None;
    [SerializeField] private bool cursorVisibilityAfterLoad = true;


    private void Start()
    {
        button.GetComponent<Button>().onClick.AddListener(() => {
            StartCoroutine(CountdownToSwitch());
            button.SetActive(false);
        });

        if (IsHost)
            button.SetActive(true);
        else
            button.SetActive(false);
    }

    IEnumerator CountdownToSwitch()
    {
        for(int i = countDownTimeInSeconds; i > 0; i--)
        {
            DisplayCountdownClientRPC(i);
            yield return new WaitForSeconds(1f);
        }
        NetworkManager.Singleton.SceneManager.LoadScene(nextSceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
        SetCursorLockModeToNewClientRPC();
    }

    [ClientRpc]
    public void DisplayCountdownClientRPC(int toDisplay)
    {
        countDownText.text = toDisplay.ToString();
    }

    [ClientRpc]
    public void SetCursorLockModeToNewClientRPC()
    {
        Cursor.lockState = lockModeAfterLoad;
        Cursor.visible = cursorVisibilityAfterLoad;
    }
}
