using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerNameInput : MonoBehaviour
{
    public static PlayerNameInput instance;
    public TMP_InputField inputField;
    public static string desiredName = "";

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        if(desiredName != inputField.text)
            desiredName = inputField.text;
    }

    public static void SubmitName()
    {
        if (NetworkManager.Singleton == null)
            return;


        var localPlayer = NetworkManager.Singleton.LocalClient.PlayerObject;

        if (localPlayer == null)
            return;

        PlayerName playerName = localPlayer.GetComponent<PlayerName>();

        if (playerName != null)
        {
            string _name = desiredName;
            if(_name.Equals(""))
            {
                playerName.SetName("Player " + NetworkManager.Singleton.LocalClientId);
            }
            else
            {
                playerName.SetName(_name);
            }
        }
    }
}