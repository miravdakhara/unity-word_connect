using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using BBG;
using UnityEngine.UI;

namespace WordConnect
{
	public class ShowAdsPopup : Popup
	{
        private int coinsRewarded;
        private int animateFromCoins;
        private int animateToCoins;

        public GameObject AdsLoadingPanel;

        public bool isTest = false;

        public void OnClaimButtonClicked()
        {
            Hide(false);
            OnClick();
        }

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
            int coinsToReward = 100;

            // Get the current amount of coins
            int animateFromCoins = GameController.Instance.Coins;

            // Give the amount of coins
            GameController.Instance.GiveCoins(coinsToReward, false);

            // Get the amount of coins now after giving them
            int animateToCoins = GameController.Instance.Coins;

            // Show the popup to the user so they know they got the coins
            PopupManager.Instance.Show("reward_ad_granted", new object[] { coinsToReward, animateFromCoins, animateToCoins });
        }

    }
}
