using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using BBG;

namespace WordConnect
{
	public class LevelCompletePopup : BBG.Popup
	{
		#region Inspector Variables

		[SerializeField] private Image			backgroundImage			= null;
		[SerializeField] private TextMeshProUGUI			packNameText			= null;
		[SerializeField] private TextMeshProUGUI			categoryText			= null;
		[SerializeField] private TextMeshProUGUI			extraWordsText			= null;
		[SerializeField] private RectTransform	extraWordsCoinMarker	= null;
		[SerializeField] private TextMeshProUGUI			nextLevelButtonText		= null;
		[SerializeField] private Image			categoryProgressSlider	= null;
		[SerializeField] private RectTransform	categoryCoinPrizeIcon	= null;
		[SerializeField] private ParticleSystem	gameOverEffect	= null;
		[SerializeField] private List<GameObject> gameOverStars = null;

		#endregion

		#region Member Variables

		public const string PlayNextAction	= "play_next";
		public const string BackAction		= "back";

		private IEnumerator animationEnumerator;

		#endregion

		#region Public Methods

		public override void OnShowing(object[] inData)
		{
			base.OnShowing(inData);

			StartStarAnimation();
			ActiveLevel	level						= (ActiveLevel)inData[0];
			bool		isLevelAlreadyComplete		= (bool)inData[1];
			int			currentGamePoints			= (int)inData[2];
			int			awardedGamePoints			= (int)inData[3];
			int			categoryCoinsAwarded		= (int)inData[4];
			int			categoryCoinsAmountFrom		= (int)inData[5];
			int			categoryCoinsAmountTo		= (int)inData[6];
			int			extraWordsCoinsAwarded		= (int)inData[7];
			int			extraWordsCoinsAmountFrom	= (int)inData[8];
			int			extraWordsCoinsAmountTo		= (int)inData[9];
			bool		isLastLevel					= (bool)inData[10];

			backgroundImage.sprite		= level.packInfo.background;
			packNameText.text			= level.packInfo.packName;
			nextLevelButtonText.text	= isLastLevel ? "HOME" : string.Format("PLAY LEVEL {0}", level.levelData.GameLevelNumber + 1);

			categoryCoinPrizeIcon.gameObject.SetActive(true);
			extraWordsCoinMarker.gameObject.SetActive(true);

			// If the level is already complete then don't show the category progress or extra words
			if (isLevelAlreadyComplete)
			{
				categoryText.gameObject.SetActive(false);
				extraWordsText.gameObject.SetActive(false);
				categoryProgressSlider.gameObject.SetActive(false);
			}
			else
			{
				categoryText.gameObject.SetActive(true);
				extraWordsText.gameObject.SetActive(extraWordsCoinsAwarded > 0);
				categoryProgressSlider.gameObject.SetActive(true);

				int categoryNumberComplete	= level.levelData.CategoryLevelNumber;
				int totalLevelsInCategory	= level.categoryInfo.LevelDatas.Count;

				categoryText.text				= string.Format("{0} {1} / {2}", level.categoryInfo.displayName, categoryNumberComplete, totalLevelsInCategory);
				extraWordsText.text				= string.Format("+ {0} Extra Words", extraWordsCoinsAwarded);

				float categoryProgressFromValue	= Mathf.Lerp(0.095f, 1f, (float)(categoryNumberComplete - 1) / (float)totalLevelsInCategory);
				float categoryProgressToValue	= Mathf.Lerp(0.095f, 1f, (float)(categoryNumberComplete) / (float)totalLevelsInCategory);

				categoryProgressSlider.fillAmount	= categoryProgressFromValue;

				animationEnumerator = 
					Animate(
						level,
						currentGamePoints,
						awardedGamePoints,
						categoryProgressFromValue,
						categoryProgressToValue,
						categoryCoinsAwarded,
						categoryCoinsAmountFrom,
						categoryCoinsAmountTo,
						extraWordsCoinsAwarded,
						extraWordsCoinsAmountFrom,
						extraWordsCoinsAmountTo);

				StartCoroutine(animationEnumerator);
			}
		}

        private void OnEnable()
        {
            if (gameOverEffect != null)
			{
				gameOverEffect.Play();
			}
        }

        private void OnDisable()
        {
            if (gameOverEffect != null)
            {
                gameOverEffect.Stop();
            }
        }

		public void StartStarAnimation()
		{
            StartCoroutine(AnimatePopups());
        }

        private IEnumerator AnimatePopups()
        {
            foreach (GameObject go in gameOverStars)
            {
                go.transform.localScale = Vector3.zero;
            }
            foreach (GameObject go in gameOverStars)
            {
                go.transform.DOScale(1f, 0.5f).SetEase(Ease.OutFlash);
				SoundManager.Instance.Play("star");
                yield return new WaitForSeconds(0.25f);
            }
            SoundManager.Instance.Play("level_complete");
        }

        public void OnPlayNextClicked(GameObject AdsLoadingPanel)
		{
            if (animationEnumerator != null)
            {
                StopCoroutine(animationEnumerator);

                animationEnumerator = null;
            }

            CoinController.Instance.SetCoinsText(GameController.Instance.Coins);

            Hide(false, new object[] { PlayNextAction });
        }

		public void OnBackClicked()
		{
			if (animationEnumerator != null)
			{
				StopCoroutine(animationEnumerator);

				animationEnumerator = null;
			}

			CoinController.Instance.SetCoinsText(GameController.Instance.Coins);

			Hide(false, new object[] { BackAction });
		}

		#endregion

		#region Private Methods

		private IEnumerator Animate(
			ActiveLevel	level,
			int			currentGamePoints,
			int			awardedGamePoints,
			float		categoryProgressFromValue,
			float		categoryProgressToValue,
			int			categoryCoinsAwarded,
			int			categoryCoinsAmountFrom,
			int			categoryCoinsAmountTo,
			int			extraWordsCoinsAwarded,
			int			extraWordsCoinsAmountFrom,
			int			extraWordsCoinsAmountTo)
		{
			float duration = 500;
			float betweenDelay = 0.25f;

			double timeEnd;

			// Wait for the popup to fade fully in
			yield return new WaitForSeconds(animDuration + betweenDelay);

			// Animate the ticking up of the game points
			timeEnd = Utilities.SystemTimeInMilliseconds + duration;

			while (true)
			{
				float	t	= 1f - (float)(timeEnd - Utilities.SystemTimeInMilliseconds) / duration;
				int		gp	= (int)Mathf.Lerp(1, awardedGamePoints, t);

				if (Utilities.SystemTimeInMilliseconds >= timeEnd)
				{
					break;
				}

				yield return null;
			}

			// Animate the category progress bar
			timeEnd = Utilities.SystemTimeInMilliseconds + duration;

			while (true)
			{
				float t		= 1f - (float)(timeEnd - Utilities.SystemTimeInMilliseconds) / duration;
				float value	= Mathf.Lerp(categoryProgressFromValue, categoryProgressToValue, t);

				categoryProgressSlider.fillAmount = value;

				if (Utilities.SystemTimeInMilliseconds >= timeEnd)
				{
					break;
				}

				yield return null;
			}

			// Animate the coins they get for completing a category
			if (categoryCoinsAwarded > 0)
			{
				List<RectTransform> fromPositions = new List<RectTransform>();

				for (int i = 0; i < categoryCoinsAwarded; i++)
				{
					fromPositions.Add(categoryCoinPrizeIcon);
				}

				CoinController.Instance.AnimateCoins(categoryCoinsAmountFrom, categoryCoinsAmountTo, fromPositions);

				categoryCoinPrizeIcon.gameObject.SetActive(false);
			}

			yield return new WaitForSeconds(betweenDelay * 2f);

			// Animate the coins they get for finding extra words
			if (extraWordsCoinsAwarded > 0)
			{
				List<RectTransform> fromPositions = new List<RectTransform>();

				for (int i = 0; i < extraWordsCoinsAwarded; i++)
				{
					fromPositions.Add(extraWordsCoinMarker);
				}

				CoinController.Instance.AnimateCoins(extraWordsCoinsAmountFrom, extraWordsCoinsAmountTo, fromPositions);

				extraWordsCoinMarker.gameObject.SetActive(false);
			}

			animationEnumerator = null;
		}

		#endregion
	}
}
