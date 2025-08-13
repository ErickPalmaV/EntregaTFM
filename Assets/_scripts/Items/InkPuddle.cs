using _scripts.Player;
using UnityEngine;

public class InkPuddle : MonoBehaviour
{
	[SerializeField]
	private int damage = 50;

	private void OnTriggerEnter(Collider other)
	{
		if(other.transform.root.TryGetComponent(out Main player))
		{
			if (player.DashCooldownTimer <= 0 || player.PlayerData.dashCooldown == player.DashCooldownTimer){
				player.TakeDamage(damage);
			}
		}
	}
}
