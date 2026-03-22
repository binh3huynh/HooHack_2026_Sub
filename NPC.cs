using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NPC", menuName = "ScriptableObjects/NPCs", order = 1)]
public class NPC : ScriptableObject
{
    public Sprite bountyPicture;
    public GameObject npcPrefab;
}
