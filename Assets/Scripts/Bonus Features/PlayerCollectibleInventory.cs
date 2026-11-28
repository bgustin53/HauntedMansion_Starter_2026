/*****************************************************************
 * The script is attached to the Player
 * It is a bonus feature that allows the player to collect keys.
 * 
 * Bruce Gustin
 * Septemebr 27, 2025
 * Version 1.0
 * ***************************************************************/

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerCollectibleInventory : MonoBehaviour
{
    
    private List<string> m_OwnedKeys = new();

    public void AddKey(string keyName)
    {
        m_OwnedKeys.Add(keyName);
    }

    public bool OwnKey(string keyName)
    {
        return m_OwnedKeys.Contains(keyName);
    }
}
