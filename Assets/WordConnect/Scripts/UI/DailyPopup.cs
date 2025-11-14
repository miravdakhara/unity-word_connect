using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using BBG;
using UnityEngine.UI;

namespace WordConnect
{
	public class DailyPopup : Popup
	{
        private int coinsRewarded;
        private int animateFromCoins;
        private int animateToCoins;

        [SerializeField] private RectTransform coinMarker = null;

        public override void OnShowing(object[] inData)
        {
            base.OnShowing(inData);

            int m_CoinCount = 50;

            animateFromCoins = GameController.Instance.Coins;

            // Give the amount of coins
            GameController.Instance.GiveCoins(m_CoinCount, false);

            // Get the amount of coins now after giving them
            animateToCoins = GameController.Instance.Coins;

            Debug.Log(animateFromCoins + " : " + animateToCoins);

            inData = new object[] { m_CoinCount, animateFromCoins, animateToCoins };

            coinsRewarded = (int)inData[0];
            Debug.Log(coinsRewarded);

            coinMarker.gameObject.SetActive(true);
        }

        public void OnClaimButtonClicked()
        {
            Hide(false);
        }

        public override void OnHiding()
        {
            base.OnHiding();

            CoinController.Instance.AnimateCoins(animateFromCoins, animateToCoins, new List<RectTransform>() { coinMarker, coinMarker, coinMarker, coinMarker, coinMarker });

            coinMarker.gameObject.SetActive(false);

            PopupManager.Instance.Show("show_ads");

        }

    }
}
