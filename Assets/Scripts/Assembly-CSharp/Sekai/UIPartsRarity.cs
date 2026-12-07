using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsRarity : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class RaritySetting
		{
			[global::UnityEngine.SerializeField]
			public CardRarityType Type;

			[global::UnityEngine.SerializeField]
			public global::UnityEngine.Sprite sprite;
		}

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UIPartsRarity.RaritySetting> raritySettings;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> rarities;

		public void SetUp(int cardId)
		{
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
			RaritySetting raritySetting = raritySettings.Find((RaritySetting x) =>
			{
				MasterCard masterCard3 = masterCard;
				return x.Type == masterCard3.RarityType;
			});
			MasterCard masterCard2 = masterCard;
			global::UnityEngine.Sprite sprite = raritySetting.sprite;
			int activeRarityIconCount = CardUtility.GetActiveRarityIconCount(masterCard2.RarityType);
			global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> list = rarities;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].gameObject.SetActive(num < activeRarityIconCount);
				if (rarities[num].gameObject.activeSelf)
				{
					rarities[num].sprite = sprite;
				}
				list = rarities;
			}
		}
	}
}
