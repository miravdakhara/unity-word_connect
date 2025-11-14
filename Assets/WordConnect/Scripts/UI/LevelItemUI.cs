using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WordConnect
{
	public class LevelItemUI : ClickableListItem
	{
		#region Classes

		[System.Serializable]
		private class LevelPreviewSetting
		{
			public int		letterCount	= 0;
			public float	radius		= 0;
			public int		fontSize	= 0;
			public float	yPos		= 0;
		}

		#endregion

		#region Member Variables

		private bool	initialized;

		#endregion

		#region Inspector Variables

		[SerializeField] private Text						displayNameText			= null;
		[SerializeField] private Image						lockedIndicator			= null;
		[SerializeField] private string						currentLevelAnimationId	= "";
		[SerializeField] private List<LevelPreviewSetting>	letterPreviewSettings	= null;
		[SerializeField] private List<Graphic>				coloredGraphics			= null;

		[SerializeField] Sprite loack;
		[SerializeField] Sprite win;
		[SerializeField] Sprite play;

		#endregion

		#region Public Methods

		public void Setup(LevelData levelData, Color packColor)
		{
			if (!initialized)
			{
				Initialize();
			}

			bool isLocked		= GameController.Instance.IsLevelLocked(levelData);
			bool isCompleted	= GameController.Instance.IsLevelCompleted(levelData);

			// If the level is locked then show the locked indicator and hide the letters preview
			if (isLocked)
			{
                lockedIndicator.sprite = loack;
            }else if (isCompleted)
			{
                lockedIndicator.sprite = win;
			}
			else
			{
                lockedIndicator.sprite = play;
            }

			// Set the button interactable to false if the level is locked
			UIButton.interactable = !isLocked;

			displayNameText.text	= string.Format("LEVEL {0}", levelData.GameLevelNumber);

			// If the level is not locked and not completed then it is the current level
			if (!isCompleted && !isLocked && !GameController.Instance.DebugDisableLocking)
			{
				UIAnimation.PlayAllById(gameObject, currentLevelAnimationId);
			}
			else
			{
				UIAnimation.StopAllById(gameObject, currentLevelAnimationId);
				transform.localScale = Vector3.one;
			}
		}

		#endregion

		#region Private Methods

		private void Initialize()
		{
			initialized		= true;
		}

		private LevelPreviewSetting GetLevelPreviewSetting(int letterCount)
		{
			for (int i = 0; i < letterPreviewSettings.Count; i++)
			{
				LevelPreviewSetting levelPreviewSetting = letterPreviewSettings[i];

				if (letterCount == levelPreviewSetting.letterCount)
				{
					return levelPreviewSetting;
				}
			}

			return null;
		}

		#endregion
	}
}
