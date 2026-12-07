using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsLogoCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UnitLogoLoader logoLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText situationName;

		[global::UnityEngine.SerializeField]
		private new global::Sekai.UI.CustomText name;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform textRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject subUnitRoot;

		[global::UnityEngine.SerializeField]
		private UnitLogoLoader subUnitLogoLoader;

		private const int defaultWidth = 748;

		private const int subUnitWidth = 570;

		public void Setup(int cardId)
		{
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
			MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
			UnitType supportUnitType = masterCard.SupportUnitType;
			float x;
			if (supportUnitType != UnitType.none)
			{
				subUnitLogoLoader.Load(supportUnitType);
				x = 570f;
			}
			else
			{
				x = 748f;
			}
			subUnitRoot.gameObject.SetActive(masterCard.SupportUnitType != UnitType.none);
			global::UnityEngine.RectTransform rectTransform = textRoot;
			global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x,
				y = sizeDelta.y
			};
			logoLoader.Load(masterGameCharacter.UnitType);
			situationName.text = masterCard.prefix;
			name.text = masterGameCharacter.FullName;
		}
	}
}
