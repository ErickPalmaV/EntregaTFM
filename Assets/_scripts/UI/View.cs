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
			SystemMediator.OnHealed += SetSliderValue;
			SystemMediator.OnDamaged += SetSliderValue;
		}

        private void SetSliderValue(int damage)
        {
            healthSlider.value = (float)SystemMediator.CurrentHealth / (float)SystemMediator.MaxHealth;  
        }

        private void OnDisable()
		{
			SystemMediator.OnHealed -= SetSliderValue;
			SystemMediator.OnDamaged -= SetSliderValue;
		}

	}
}
