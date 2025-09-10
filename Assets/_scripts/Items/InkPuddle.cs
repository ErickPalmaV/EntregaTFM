using _scripts.Player;
using _scripts.Systems;
using UnityEngine;

public class InkPuddle : MonoBehaviour
{
	[SerializeField]
	private int damage = 50;

	private void OnTriggerEnter(Collider other)
	{
		if(other.CompareTag("Player") && other.TryGetComponent<IDamageable>(out var damageable))
		{
            damageable.TakeDamage(damage);
		}
	}
}
