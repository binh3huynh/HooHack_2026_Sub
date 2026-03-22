using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BountyBoardUI : MonoBehaviour
{
    public GameObject boardUI;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            boardUI.SetActive(!boardUI.activeSelf);
        }
    }
}
