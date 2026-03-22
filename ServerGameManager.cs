using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ServerGameManager : NetworkBehaviour
{
    public static ServerGameManager Instance;
    [SerializeField] private float gameEndTime = 300f;
    [SerializeField] private List<NPC> allNPCS;


    private void Awake()
    {
        Instance = this;
    }

    private void FixedUpdate()
    {
        if (!IsServer)
            return;

        if(GameClock.Instance.GetTotalGameTimeInSeconds() > gameEndTime)
        {
            EndGame();
        }
    }

    void EndGame()
    {
        NetworkManager.Singleton.SceneManager.LoadScene("EndScene", UnityEngine.SceneManagement.LoadSceneMode.Single);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
