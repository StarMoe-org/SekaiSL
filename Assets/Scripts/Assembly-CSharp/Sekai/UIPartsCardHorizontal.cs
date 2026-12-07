using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai
{
	public class UIPartsCardHorizontal : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class FrameSetting
		{
			[global::UnityEngine.SerializeField]
			public CardRarityType Type;

			[global::UnityEngine.SerializeField]
			public global::UnityEngine.Sprite sprite;
		}

		[global::System.SerializableAttribute]
		public class RaritySetting
		{
			[global::UnityEngine.SerializeField]
			public CardRarityType Type;

			[global::UnityEngine.SerializeField]
			public global::UnityEngine.Sprite sprite;
		}

		[global::System.SerializableAttribute]
		public class AttributeSetting
		{
			[global::UnityEngine.SerializeField]
			public CardAttributeType Type;

			[global::UnityEngine.SerializeField]
			public global::UnityEngine.Sprite sprite;
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage card;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("cardView")]
		private UIPartsCardInfoView cardInfoView;

		private CardTrainingType currentTrainingType;

		private AssetBundleLoader assetLoader;

		private bool isRarity;

		private global::System.Collections.Generic.Dictionary<global::Sekai.CardTrainingType, global::UnityEngine.Texture2D> cardTypes;

		private MasterCard masterCard;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int cardId, bool isRarity = false, CardTrainingType trainingType = CardTrainingType.Normal)
		{
			await Setup(cardId, trainingType, isRarity);
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(UserCard userCard)
		{
			await Setup(userCard.cardId, (userCard.specialTrainingStatus == "done") ? CardTrainingType.AfterTraining : CardTrainingType.Normal, true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask Setup(int cardId, CardTrainingType trainingType, bool isRarity)
		{
			cardTypes = new global::System.Collections.Generic.Dictionary<global::Sekai.CardTrainingType, global::UnityEngine.Texture2D>();
			currentTrainingType = trainingType;
			this.isRarity = isRarity;
			masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
			await Initialize();
		}

		public void UpdateCard()
		{
			CardTrainingType cardTrainingType = currentTrainingType;
			global::System.Collections.Generic.Dictionary<global::Sekai.CardTrainingType, global::UnityEngine.Texture2D> dictionary = cardTypes;
			currentTrainingType = (CardTrainingType)(((cardTrainingType == CardTrainingType.Normal) ? 1 : 0) & 1);
			card.texture = dictionary[(CardTrainingType)(((cardTrainingType == CardTrainingType.Normal) ? 1 : 0) & 1)];
			cardInfoView.SetActiveRarity(isRarity);
			MasterCard masterCard = this.masterCard;
			cardInfoView.RefreshRarity(masterCard.RarityType, cardTrainingType == CardTrainingType.Normal);
		}

		private async global::Cysharp.Threading.Tasks.UniTask Initialize()
		{
			cardInfoView.Refresh(masterCard, currentTrainingType == CardTrainingType.AfterTraining);
			cardInfoView.SetActiveRarity(isRarity);
			await CardAsyncLoad();
			if (!(card == null))
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.CardTrainingType, global::UnityEngine.Texture2D> dictionary = cardTypes;
				card.texture = dictionary[currentTrainingType];
			}
		}

		public void Unload()
		{
			if (masterCard != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(AssetBundleNames.GetMemberSmallName(masterCard.assetbundleName));
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask CardAsyncLoad()
		{
			bool isFinished = false;
			string cardName = AssetBundleNames.GetMemberSmallName(masterCard.assetbundleName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(cardName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(cardName, showDLIndicator: false, (AssetManager.BundleElement bundleElement) =>
				{
					assetLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(cardName);
					isFinished = true;
				});
			}
			else
			{
				assetLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(cardName);
				isFinished = true;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished);
			Load(CardTrainingType.AfterTraining, assetLoader, "card_after_training").Forget();
			await Load(CardTrainingType.Normal, assetLoader, "card_normal");
		}

		private async global::Cysharp.Threading.Tasks.UniTask Load(CardTrainingType type, AssetLoader loader, string cardName)
		{
			AssetLoader assetLoader = loader;
			cardTypes.Add(type, assetLoader.LoadResource<global::UnityEngine.Texture2D>(cardName));
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => loader.ResourceLoadState == AssetLoader.LoadState.Done);
		}
	}
}
