using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using BBG;
using DG.Tweening;


namespace WordConnect
{
	[RequireComponent(typeof(Button))]
	public class RewardAdButton : MonoBehaviour
	{
		#region Inspector Variables

		[SerializeField] private int	coinsToReward;
		public GameObject AdsLoadingPanel;

        private float animationDuration = 0.7f; // Time for the animation

		public bool isTest = false;

        #endregion

        #region Properties

        public Button Button { get { return gameObject.GetComponent<Button>(); } }

		#endregion

		#region Unity Methods

		private void Awake()
		{
			Button.onClick.AddListener(OnClick);
		}

        private void Start()
        {
            ZoomInAndFade();
        }

        public void ZoomInAndFade()
        {
            // Zoom in and fade in
            transform.GetComponent<CanvasGroup>().DOFade(0.3f, animationDuration).OnComplete(() =>
            {
                // Fade back in (alpha from 0 to 1)
                transform.GetComponent<CanvasGroup>().DOFade(1f, animationDuration).OnComplete(() =>
				{
					ZoomInAndFade();

                });
            });
        }

		#endregion

		#region Private Methods

		private void OnClick()
		{
			if (isTest)
			{
                OnRewardAdGranted();
            }
            else
			{
                OnRewardAdGranted();
            }
           
		}

		private void OnRewardAdGranted()
		{
			// Get the current amount of coins
			int animateFromCoins = GameController.Instance.Coins;

			// Give the amount of coins
			GameController.Instance.GiveCoins(coinsToReward, false);

			// Get the amount of coins now after giving them
			int animateToCoins = GameController.Instance.Coins;

			// Show the popup to the user so they know they got the coins
			PopupManager.Instance.Show("reward_ad_granted", new object[] { coinsToReward, animateFromCoins, animateToCoins } );
		}
		#endregion
	}
}
