using System.Collections.Generic;
using _scripts.Interactables;
using UnityEngine;

[CreateAssetMenu(fileName ="SO_Dialogue", menuName = "Scriptable Objects/SO_Dialogue")]
public class SO_Dialogue : ScriptableObject
{
	[SerializeField] private DialogueLine [] _dialoguesPlayer;
	[SerializeField] private DialogueLine[] _dialoguesNonPlayer;

	public DialogueLine[] DialoguesPlayer { get => _dialoguesPlayer; set => _dialoguesPlayer = value; }
	public DialogueLine[] DialoguesNonPlayer { get => _dialoguesNonPlayer; set => _dialoguesNonPlayer = value; }
}
