using System;
using System.Text;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai
{
	public class UIPartsCardThumbnail : UIPartsThumbnail
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		protected global::CP.ClickDetector clickDetector;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform gettingResourceRarityRoot;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("cardView")]
		[global::UnityEngine.SerializeField]
		private UIPartsCardInfoView cardInfoView;

		[global::UnityEngine.SerializeField]
		protected TweenBase newDisplay;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject checkDisplay;

		protected CardThumbnailViewDataBase viewData;

		protected global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClickEvent;

		protected global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPressEvent;

		protected bool isEnableLongPress = true;

		public UIPartsCardInfoView CardInfoView => cardInfoView;

		public bool IsCheck
		{
			get
			{
				CardThumbnailViewDataBase cardThumbnailViewDataBase = viewData;
				if (cardThumbnailViewDataBase != null)
				{
					return cardThumbnailViewDataBase.IsCheck;
				}
				return false;
			}
			set
			{
				CardThumbnailViewDataBase cardThumbnailViewDataBase = viewData;
				if (cardThumbnailViewDataBase != null)
				{
					cardThumbnailViewDataBase.IsCheck = value;
				}
				if (!(checkDisplay == null))
				{
					checkDisplay.SetActive(value);
				}
			}
		}

		public bool VisibleNew
		{
			get
			{
				return newDisplay.gameObject.activeSelf;
			}
			set
			{
				newDisplay.gameObject.SetActive(value);
			}
		}

		public global::UnityEngine.GameObject NewDisplay => newDisplay.gameObject;

		public bool Interactable
		{
			get
			{
				return button.interactable;
			}
			set
			{
				button.interactable = value;
				clickDetector.enabled = value;
			}
		}

		protected virtual void Awake()
		{
			button.OnLongPressEvent = OnLongPress;
			IsCheck = false;
		}

		public void SetReferenceTween(UIPartsMasterLevel master)
		{
			cardInfoView.MasterLvView.SetReferenceTween(master);
		}

		public void SetupTween()
		{
			cardInfoView.MasterLvView.SetupTween();
		}

		public virtual void Setup(CardThumbnailViewDataBase data, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress = null)
		{
			Setup(data, data.FileSuffixName, onClick, onLongPress);
		}

		public virtual void Setup(CardThumbnailViewDataBase data, string imageSuffix, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccessLoadThumbnail = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onErrorLoadThumbnail = null)
		{
			viewData = data;
			onClickEvent = onClick;
			onLongPressEvent = onLongPress;
			if (viewData.MasterCard != null)
			{
				Load(AssetBundleNames.GetCharacterThumbnailName(), viewData.MasterCard.assetbundleName + imageSuffix, onSuccessLoadThumbnail, onErrorLoadThumbnail);
				SetupParamaters();
				RefreshRarity(data.IsTraining);
				return;
			}
			object[] array = new object[1];
			object obj = viewData.CardId;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("Not found Master Card. cardId{0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("Not found Master Card. cardId{0}", array);
			}
		}

		public virtual void Setup(CardThumbnailViewDataBase data, bool afterSpecialTraining, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccessLoadThumbnail = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onErrorLoadThumbnail = null)
		{
			viewData = data;
			onClickEvent = onClick;
			onLongPressEvent = onLongPress;
			if (viewData.MasterCard != null)
			{
				Setup(data, (!afterSpecialTraining) ? "_normal" : "_after_training", onClick, onLongPress, onSuccessLoadThumbnail, onErrorLoadThumbnail);
				return;
			}
			object[] array = new object[1];
			object obj = viewData.CardId;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("Not found Master Card. cardId{0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("Not found Master Card. cardId{0}", array);
			}
		}

		public virtual void Setup(UserResource resource)
		{
			Setup(new CardThumbnailViewDataBase(resource), null);
		}

		public void DisableButton()
		{
			button.enabled = false;
		}

		protected void SetupParamaters()
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			CardThumbnailViewDataBase cardThumbnailViewDataBase = viewData;
			CardThumbnailViewDataBase.DispParamType paramType = cardThumbnailViewDataBase.ParamType;
			if (paramType <= CardThumbnailViewDataBase.DispParamType.EventSupportBonus)
			{
				switch (paramType)
				{
				case CardThumbnailViewDataBase.DispParamType.EventSupportBonus:
				{
					global::System.Text.StringBuilder stringBuilder8 = stringBuilder.Append("+");
					
					global::System.Text.StringBuilder stringBuilder7 = stringBuilder.Append("%");
					break;
				}
				case CardThumbnailViewDataBase.DispParamType.EventBonus:
				{
					global::System.Text.StringBuilder stringBuilder5 = stringBuilder.Append("+");
					global::System.Text.StringBuilder stringBuilder6 = stringBuilder.Append(viewData.EventBonus.RoundedToDecimalPlaces(2));
					global::System.Text.StringBuilder stringBuilder7 = stringBuilder.Append("%");
					break;
				}
				case CardThumbnailViewDataBase.DispParamType.SkillLevel:
				{
					global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append(WordingManager.Get("WORD_SKILL_LV"));
					global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(viewData.SkillLv);
					break;
				}
				case CardThumbnailViewDataBase.DispParamType.TotalPower:
				{
					global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(cardThumbnailViewDataBase.TotalPower);
					break;
				}
				default:
				{
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(WordingManager.Get("WORD_LV"));
					global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(viewData.Lv);
					break;
				}
				}
				cardThumbnailViewDataBase = viewData;
			}
			MasterCard masterCard = cardThumbnailViewDataBase.MasterCard;
			bool isTraining = cardThumbnailViewDataBase.IsTraining;
			int masterLv = cardThumbnailViewDataBase.MasterLv;
			cardInfoView.Refresh(masterCard, isTraining, UIPartsMasterLevel.Size.S, masterLv, stringBuilder.ToString());
		}

		public void SetupNewDisplay(TweenBase newReferenceTween = null, bool newFlag = false)
		{
			newDisplay.ReferenceTween = newReferenceTween;
			VisibleNew = newFlag;
		}

		public void SetWaitingRoomResourceDisplay(CardThumbnailViewDataBase data, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress = null)
		{
			data.AllowGrowthOnDetail = false;
			Setup(data, (!data.IsOnlyAfterTraining) ? "_normal" : "_after_training", onClick, onLongPress);
			cardInfoView.SetActiveParamText(active: false);
			cardInfoView.SetActiveMasterLv(active: false);
			cardInfoView.SetActiveCostume(active: false);
			cardInfoView.RarityParent.SetParent(gettingResourceRarityRoot);
			global::UnityEngine.RectTransform rarityParent = cardInfoView.RarityParent;
			float x = global::UnityEngine.Vector2.zero.x;
			float y = global::UnityEngine.Vector2.zero.y;
			rarityParent.localPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			};
			IsCheck = data.IsCheck;
		}

		public void RefreshRarity(bool isSpecialTrainig)
		{
			MasterCard masterCard = viewData.MasterCard;
			cardInfoView.RefreshRarity(masterCard.RarityType, isSpecialTrainig);
		}

		public void SetActiveLvParam(bool active)
		{
			cardInfoView.SetActiveParamText(active);
		}

		public void SetActiveMasterLv(bool active)
		{
			cardInfoView.SetActiveMasterLv(active);
		}

		public void SetActiveAttribute(bool active)
		{
			cardInfoView.SetActiveAttribute(active);
		}

		public void SetActiveRarity(bool active)
		{
			cardInfoView.SetActiveRarity(active);
		}

		public void SetActiveCostume(bool active)
		{
			cardInfoView.SetActiveCostume(active);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClick()
		{
			global::CP.SystemUtility.SafeCallback(onClickEvent, viewData);
		}

		protected void OnLongPress()
		{
			if (isEnableLongPress)
			{
				global::CP.SystemUtility.SafeCallback(onLongPressEvent, viewData);
				CardThumbnailViewDataBase cardThumbnailViewDataBase = viewData;
				if (cardThumbnailViewDataBase != null)
				{
					
					
				}
				else
				{
					global::CP.LogUtility.LogError("viewDataがない");
				}
			}
		}

		public void SetEnableLongPress(bool isEnable)
		{
			button.EnableLongPress = isEnable;
			isEnableLongPress = isEnable;
		}

		public new virtual void Unload()
		{
		}

		public void RefreshParamText(string value)
		{
			cardInfoView.RefreshParamText(value);
		}

		public void SetActiveParamText(bool active)
		{
			cardInfoView.SetActiveParamText(active);
		}

		public void SetTraining(bool training)
		{
			Load(AssetBundleNames.GetCharacterThumbnailName(), viewData.MasterCard.assetbundleName + ((!training) ? "_normal" : "_after_training"), (AssetManager.BundleElement el) =>
			{
				global::Sekai.UI.CustomRawImage customRawImage = thumbnailImage;
				if (customRawImage is null)
				{
					throw new global::System.NullReferenceException();
				}
				UnityEngine.Object loadedResource = el.LoadedResource;
				if (loadedResource is not null)
				{
					bool flag = loadedResource is global::UnityEngine.Texture;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.Texture texture = loadedResource as global::UnityEngine.Texture;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				customRawImage.texture = loadedResource as global::UnityEngine.Texture;
				RefreshRarity(isSpecialTrainig: true);
			});
		}
	}
}
