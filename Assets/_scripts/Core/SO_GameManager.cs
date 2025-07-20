using _scripts.Player;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_GameManager", menuName = "Scriptable Objects/SO_GameManager")]
public class SO_GameManager : ScriptableObject
{
    public Main player;

    public Transform GetPlayerPosition() {
        return player.transform;
    }
}
