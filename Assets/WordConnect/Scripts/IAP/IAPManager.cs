using BBG;
using System;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using UnityEngine.UI;
using WordConnect;

namespace Samples.Purchasing.Core.BuyingConsumables
{
    public class IAPManager : MonoBehaviour, IDetailedStoreListener
    {
        IStoreController m_StoreController; // The Unity Purchasing system.

        //Your products IDs. They should match the ids of your products in your store.
        private string coin_1 = "coin_1";
        private string coin_3 = "coin_3";
        private string coin_4 = "coin_4";
        private string coin_5 = "coin_5";
        private string coin_6 = "coin_6";

        int m_CoinCount;

        void Start()
        {
            InitializePurchasing();
        }

        void InitializePurchasing()
        {
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

            //Add products that will be purchasable and indicate its type.
            builder.AddProduct(coin_1, ProductType.Consumable);
            builder.AddProduct(coin_3, ProductType.Consumable);
            builder.AddProduct(coin_4, ProductType.Consumable);
            builder.AddProduct(coin_5, ProductType.Consumable);
            builder.AddProduct(coin_6, ProductType.Consumable);

            UnityPurchasing.Initialize(this, builder);
        }

        public void SetCoins(int coin)
        {
            m_CoinCount = coin;
        }
        
        public void BuyCoinsId(string id)
        {
            if (m_StoreController != null)
            {
                m_StoreController.InitiatePurchase(id);
            }
        }

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            Debug.Log("In-App Purchasing successfully initialized");
            m_StoreController = controller;
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            OnInitializeFailed(error, null);
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            var errorMessage = $"Purchasing failed to initialize. Reason: {error}.";

            if (message != null)
            {
                errorMessage += $" More details: {message}";
            }

            Debug.Log(errorMessage);
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            //Retrieve the purchased product
            var product = args.purchasedProduct;

            //Add the purchased product to the players inventory
            AddGold();
            
            Debug.Log($"Purchase Complete - Product: {product.definition.id}");

            //We return Complete, informing IAP that the processing on our side is done and the transaction can be closed.
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            Debug.Log($"Purchase failed - Product: '{product.definition.id}', PurchaseFailureReason: {failureReason}");
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
        {
            Debug.Log($"Purchase failed - Product: '{product.definition.id}'," +
                $" Purchase failure reason: {failureDescription.reason}," +
                $" Purchase failure details: {failureDescription.message}");
        }

        void AddGold()
        {
            // Get the current amount of coins
            int animateFromCoins = GameController.Instance.Coins;

            // Give the amount of coins
            GameController.Instance.GiveCoins(m_CoinCount, false);

            // Get the amount of coins now after giving them
            int animateToCoins = GameController.Instance.Coins;

            // Show the popup to the user so they know they got the coins
            PopupManager.Instance.Show("reward_ad_granted", new object[] { m_CoinCount, animateFromCoins, animateToCoins });
        }

    }
}
