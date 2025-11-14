using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace BBG
{
	public class ToggleSlider : UIMonoBehaviour
	{
		#region Inspector Variables

		[SerializeField] private bool			defaultIsOn			= true;
		[Space]

		[SerializeField] private Image			image	= null;
		[SerializeField] private Sprite			handleOnSprite		= null;
		[SerializeField] private Sprite			handleOffSprite		= null;

		#endregion

		#region Properties

		public bool IsOn { get; set; }

		public System.Action<bool> OnValueChanged { get; set; }

		#endregion

		#region Unity Methods

		private void Start()
		{
			SetToggle(defaultIsOn);

			SetUI(IsOn ? 1f : 0f);
		}

		#endregion

		#region Public Methods

		public void Toggle()
		{
			SetToggle(!IsOn);
		}

		public void SetToggle(bool on)
		{
			IsOn = on;

			if (OnValueChanged != null)
			{
				OnValueChanged(on);
			}

            SetUI(on ? 1f : 0f);
        }

		#endregion

		#region Private Methods

		private void SetUI(float t)
		{
			if (t == 1f) 
			{
                image.sprite = handleOnSprite;
			}
			else
			{
                image.sprite = handleOffSprite;
            }
		}

		#endregion
	}
}
