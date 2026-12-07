using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai
{
	public class FacilityReleaseDialog : Common2ButtonDialog
	{
		public enum FacilityType
		{
			ChallengeLive,
			SkillUp,
			AttributeAreaShop
		}

		private global::System.Action transitionMethod;

		public global::System.Action<global::Sekai.MenuScreenType> OnPreTransitionMethod { get; set; }

		public void Setup(FacilityType type)
		{
			string wordingText;
			switch (type)
			{
			case FacilityType.ChallengeLive:
				wordingText = "MSG_RELEASE_CHALLENGE_LIVE";
				break;
			default:
				wordingText = "";
				break;
			case FacilityType.SkillUp:
				wordingText = "MSG_RELEASE_SKILL_UP";
				break;
			case FacilityType.AttributeAreaShop:
				if (!SpecialSeasonUtility.IsAprilFool())
				{
					wordingText = "MSG_RELEASE_ATTRIBUTE_AREA_SHOP";
					break;
				}
				positiveButton.enabled = false;
				wordingText = "MSG_RELEASE_ATTRIBUTE_AREA_SHOP";
				break;
			}
			messageBodyTextMesh.SetWordingText(wordingText);
			SetTransition(type);
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (transitionMethod != null)
			{
				gameObject = positiveButton.gameObject;
				active = true;
			}
			else
			{
				global::UnityEngine.Vector3 localPosition = negativeButton.transform.localPosition;
				negativeButton.transform.localPosition = new global::UnityEngine.Vector3
				{
					y = localPosition.y,
					z = localPosition.z
				};
				gameObject = positiveButton.gameObject;
				active = false;
			}
			gameObject.SetActive(active);
		}

		public void SetTransition(FacilityType type)
		{
			MasterShop shop = null;
			transitionMethod = null;
			switch (type)
			{
			case FacilityType.ChallengeLive:
				positiveButtonLabelMesh.SetWordingText("WORD_GO_CHALLENGE_LIVE");
				transitionMethod = () =>
				{
					SetTransitionType(MenuScreenType.ChallengeLiveCharacterSelect);
				};
				break;
			case FacilityType.SkillUp:
				positiveButtonLabelMesh.SetWordingText("WORD_GO_SKILL_PRACTICE");
				transitionMethod = () =>
				{
					ScreenManager.Instance.BootArgObject = CardGrowthType.SkillPractice;
					SetTransitionType(MenuScreenType.PracticeCardSelect);
				};
				break;
			case FacilityType.AttributeAreaShop:
			{
				positiveButtonLabelMesh.SetWordingText("WORD_GO_AREA_SHOP");
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> masterShopMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap();
				MasterShop masterShop;
				if (masterShopMap != null)
				{
					masterShop = masterShopMap.Values.Where((MasterShop x) => x.shopType == "area_item" && x.areaId == 13).FirstOrDefault();
					if (masterShopMap == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				else
				{
					masterShop = null;
				}
				shop = masterShop;
				if (shop != null)
				{
					transitionMethod = () =>
					{
						MasterShop masterShop2 = shop;
						SetTransitionTypeAreaShop(MenuScreenType.AreaShop, masterShop2.areaId, masterShop2.id);
					};
				}
				else
				{
					global::CP.LogUtility.LogError("shop is not found.");
				}
				break;
			}
			}
		}

		private void SetTransitionType(MenuScreenType type)
		{
			OnPreTransitionMethod?.Invoke(type);
			ScreenManager.Instance.PushUIScreen(type);
		}

		private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue = null)
		{
			OnPreTransitionMethod?.Invoke(type);
			MenuScreenType currentUIScreenType = ScreenManager.Instance.GetCurrentUIScreenType();
			ScreenManager instance = ScreenManager.Instance;
			if (currentUIScreenType != MenuScreenType.Home)
			{
				instance.ChangeUIScreen(MenuScreenType.Home);
				instance = ScreenManager.Instance;
			}
			
		}

		protected override void OnClickOK()
		{
			transitionMethod?.Invoke();
			Close();
		}
	}
}
