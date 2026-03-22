using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;
using TMPro;

public class MainMenuButtons : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private TMP_InputField joinCodeInput;

    private void Awake()
    {
        hostButton.onClick.AddListener(() =>
        {
            TestRelay.Instance.CreateRelay();
        });
        clientButton.onClick.AddListener(() =>
        {
            TestRelay.Instance.JoinRelay(joinCodeInput.text);
        });
    }
}
