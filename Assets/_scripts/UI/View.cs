using _scripts.Systems;
using _scritps.Systems;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace _scripts.UI
{
	public class View : Base<IDamageable>
	{
		[SerializeField]
		private Slider healthSlider;

		private void OnEnable()
		{
			SystemMediator.OnHealed += SetHealth;
			SystemMediator.OnDamaged += SetDamage;
		}

		private void SetHealth(int health)
		{
			healthSlider.value+= health * 0.01f;
		}

		private void SetDamage(int damage)
		{
			healthSlider.value-= damage * 0.01f;  
		}

		private void OnDisable()
		{
			SystemMediator.OnHealed -= SetHealth;
			SystemMediator.OnDamaged -= SetDamage;
		}

	}
}
