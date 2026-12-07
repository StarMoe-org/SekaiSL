using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Menu
{
	public sealed class InventoryAreaItemCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public global::Sekai.MasterAreaItemLevel BaseLevel { get; set; }

			public global::Sekai.MasterAreaItemLevel MultiUnitLevel { get; set; }

			public bool HasMultiUnitEffect => MultiUnitLevel != null;
		}

		private const int NAME_SIZE_LARGE = 32;

		private const int NAME_SIZE_SMALL = 22;

		private const int NAME_LENGTH_BORDER = 20;

		private const float PARAM_TEXT_ICON_POS = -10f;

		private const float PARAM_TEXT_LOGO_POS = 30f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsIcon itemIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh level;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UnitLogoLoader logoLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCharacterIcon characterIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage effectSpriteImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh paramText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform paramTextTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.AreaItemEffectSwitchGroup effectSwitchGroup;

		public global::System.Action<int> OnClickEvent;

		private int areaItemId;

		public void Initialize()
		{
		}

		public void Setup(ViewData viewData, global::System.Action<int> onClickAction)
		{
			if (viewData != null)
			{
				global::Sekai.MasterAreaItemLevel baseLevel = viewData.BaseLevel;
				if (baseLevel == null)
				{
					global::CP.LogUtility.LogError("エリアアイテムの効果行が空のためセルを表示できません");
					return;
				}
				OnClickEvent = onClickAction;
				int num = baseLevel.areaItemId;
				global::Sekai.UI.CustomButton self = button;
				areaItemId = num;
				self.RemoveAllAndAddListener(OnClickButton);
				global::Sekai.MasterAreaItem masterAreaItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItem(baseLevel.areaItemId);
				global::Sekai.UserResource userResource = new global::Sekai.UserResource(masterAreaItem.id, "area_item", baseLevel.level, 1);
				string text = masterAreaItem.name;
				itemName.FontSize = ((text.Length <= 20) ? 32f : 22f);
				itemName.SetText(masterAreaItem.name);
				itemIcon.Setup(userResource, global::Sekai.UIPartsIcon.IconSetting.InventoryAreaItemSetting);
				level.SetWordingText("FORMAT_LEVEL", baseLevel.level);
				if (viewData.MultiUnitLevel != null)
				{
					paramText.gameObject.SetActive(value: false);
					logoLoader.gameObject.SetActive(value: false);
					characterIcon.gameObject.SetActive(value: false);
					effectSpriteImage.gameObject.SetActive(value: false);
					effectSwitchGroup.SetActive(active: true);
					effectSwitchGroup.Setup(global::Sekai.CardUtility.GetAreaItemRate(baseLevel), global::Sekai.CardUtility.GetAreaItemRate(viewData.MultiUnitLevel));
					return;
				}
				effectSwitchGroup.SetActive(active: false);
				paramText.gameObject.SetActive(value: true);
				double areaItemRate = global::Sekai.CardUtility.GetAreaItemRate(baseLevel);
				paramText.SetWordingText("FORMAT_ADD_PARAM", areaItemRate);
				int targetGameCharacterId = baseLevel.targetGameCharacterId;
				bool flag = baseLevel.targetCardAttr != "any";
				int num2;
				if (targetGameCharacterId != 0 || flag)
				{
					num2 = 1;
				}
				else
				{
					bool flag2 = baseLevel.targetUnit == "multi_unit";
					bool flag3 = baseLevel.targetUnit == "any";
					num2 = ((!flag2) ? (((!flag3) ? 1 : 0) & 1) : 0);
				}
				global::UnityEngine.GameObject gameObject = logoLoader.gameObject;
				if (gameObject is null)
				{
					throw new global::System.NullReferenceException();
				}
				gameObject.SetActive(num2 != 0 && !(targetGameCharacterId != 0 || flag));
				characterIcon.gameObject.SetActive(targetGameCharacterId != 0);
				effectSpriteImage.gameObject.SetActive(flag);
				if (targetGameCharacterId != 0)
				{
					characterIcon.CharacterId = baseLevel.targetGameCharacterId;
				}
				else if (flag)
				{
					global::Sekai.UI.CustomImage customImage = effectSpriteImage;
					string spriteName;
					string text2;
					switch (baseLevel.targetCardAttr)
					{
					case "cute":
						spriteName = "icon_attribute_cute";
						break;
					case "cool":
						spriteName = "icon_attribute_cool";
						break;
					case "pure":
						spriteName = "icon_attribute_pure";
						break;
					case "happy":
						spriteName = "icon_attribute_happy";
						break;
					case "mysterious":
						text2 = "icon_attribute_mysterious";
						goto IL_0788;
					default:
						{
							text2 = "";
							goto IL_0788;
						}
						IL_0788:
						spriteName = text2;
						break;
					}
					customImage.SpriteName = spriteName;
				}
				else if (num2 != 0 && !(targetGameCharacterId != 0 || flag))
				{
					logoLoader.Load(global::CP.TextUtility.StringToEnum(baseLevel.targetUnit, global::Sekai.UnitType.none));
				}
				global::UnityEngine.RectTransform rectTransform = paramTextTransform;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = ((targetGameCharacterId == 0 && !flag) ? 30f : (-10f)),
					y = anchoredPosition.y
				};
			}
			else
			{
				global::CP.LogUtility.LogError("エリアアイテムの効果行が空のためセルを表示できません");
			}
		}

		public void OnClickButton()
		{
			OnClickEvent?.Invoke(areaItemId);
		}
	}
}
