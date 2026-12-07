using System;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class CardUnitInfo : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		private class LogoSetting
		{
			[global::UnityEngine.SerializeField]
			private global::Sekai.UnitLogoLoader logoLoader;

			[global::UnityEngine.SerializeField]
			private float originalScale;

			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Vector2 originalAnchoredPos;

			[global::UnityEngine.SerializeField]
			private float subScale;

			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Vector2 subAnchoredPos;

			public void Setup(global::Sekai.UnitType unitType, global::Sekai.CardViewDataBase.CardUnitType cardUnitType)
			{
				global::Sekai.UnitLogoLoader unitLogoLoader = logoLoader;
				float num = subScale;
				float num2 = originalScale;
				global::UnityEngine.Vector2 vector = subAnchoredPos;
				global::UnityEngine.Vector2 vector2 = originalAnchoredPos;
				global::UnityEngine.Transform transform = unitLogoLoader.transform;
				(transform as global::UnityEngine.RectTransform).localScale = new global::UnityEngine.Vector3
				{
					x = (((uint)(cardUnitType + -1) >= 2u) ? num2 : num),
					y = (((uint)(cardUnitType + -1) >= 2u) ? num2 : num),
					z = 1f
				};
				((global::UnityEngine.RectTransform)transform).anchoredPosition = (((uint)(cardUnitType + -1) >= 2u) ? vector2 : vector);
				logoLoader.gameObject.SetActive(value: true);
				logoLoader.Load(unitType);
			}
		}

		[global::UnityEngine.SerializeField]
		private CustomTextMesh situationNameText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh characterNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject subUnitContens;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject originalVirtualSingerContens;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UnitIconsInfo subUnitIconsInfo;

		[global::UnityEngine.SerializeField]
		private CustomImage subUnitIcon;

		[global::UnityEngine.SerializeField]
		private LogoSetting logoSetting;

		[global::UnityEngine.SerializeField]
		private CustomButton infoButton;

		public void Setup(global::Sekai.CardViewDataBase viewData)
		{
			SetLogo(viewData);
			SetUnitContent(viewData);
			global::Sekai.MasterCard masterCard = viewData.MasterCard;
			situationNameText.text = masterCard.prefix;
			global::Sekai.MasterGameCharacter masterCharacter = viewData.MasterCharacter;
			characterNameText.text = masterCharacter.FullName;
			infoButton.RemoveAllAndAddListener(OnClickInfoButton);
		}

		private void SetLogo(global::Sekai.CardViewDataBase viewData)
		{
			global::Sekai.MasterGameCharacter masterCharacter = viewData.MasterCharacter;
			logoSetting.Setup(masterCharacter.UnitType, viewData.GetCardUnitType());
		}

		private void SetUnitContent(global::Sekai.CardViewDataBase viewData)
		{
			subUnitContens.SetActive(value: false);
			originalVirtualSingerContens.SetActive(value: false);
			switch (viewData.GetCardUnitType())
			{
			case global::Sekai.CardViewDataBase.CardUnitType.SekaiVirtualSinger:
			{
				subUnitContens.SetActive(value: true);
				global::Sekai.MasterCard masterCard = viewData.MasterCard;
				subUnitIconsInfo.SetSprite(customImage: subUnitIcon, unitType: masterCard.SupportUnitType);
				break;
			}
			case global::Sekai.CardViewDataBase.CardUnitType.OriginalVirtualSinger:
				originalVirtualSingerContens.SetActive(value: true);
				break;
			}
		}

		private void OnClickInfoButton()
		{
			
		}
	}
}
