using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="SO_Dialogue", menuName = "Scriptable Objects/SO_Dialogue")]
public class SO_Dialogue : ScriptableObject
{
	[TextArea (4,4)][SerializeField] private string [] dialoguesPlayer;
	[TextArea(4, 4)][SerializeField] private string[] dialoguesNonPlayer;

	public string[] DialoguesPlayer { get => dialoguesPlayer; set => dialoguesPlayer = value; }
	public string[] DialoguesNonPlayer { get => dialoguesNonPlayer; set => dialoguesNonPlayer = value; }
}
