using System;
using CP;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CharacterSelectCellTapEffect))]
	public class CharacterSelectCellBase : global::UnityEngine.MonoBehaviour
	{
		public enum ImageSize
		{
			S,
			M
		}

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UITextureLoader characterImageLoader;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject newObject;

		[global::UnityEngine.SerializeField]
		protected UnitLogoPlateLoader unitLogoPlateLoader;

		protected MasterGameCharacter master;

		protected int index;

		public bool IsAnimPlaying { get; private set; }

		public virtual bool IsNew
		{
			get
			{
				return newObject.activeSelf;
			}
			set
			{
				newObject.SetActive(value);
			}
		}

		public virtual bool Enabled
		{
			get
			{
				return button.enabled;
			}
			set
			{
				button.enabled = value;
			}
		}

		public global::System.Action<global::Sekai.CharacterSelectCellBase> OnClick { get; set; }

		public MasterGameCharacter MasterCharacter => master;

		protected void Awake()
		{
			button.onClick.AddListener(OnClickButton);
		}

		public virtual void Setup(MasterGameCharacter master, int index)
		{
		}

		protected void SetupCharacterInfo(MasterGameCharacter masterCharacter, ImageSize imageSize = ImageSize.M, bool showsLogo = false)
		{
			master = masterCharacter;
			if (master != null)
			{
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle((imageSize != ImageSize.M) ? "character/character_select_small" : "character/character_select");
				string text = "chr_tl_" + global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterResourceName(master.id);
				characterImageLoader.RawImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(text);
				if (showsLogo && unitLogoPlateLoader != null)
				{
					MasterGameCharacter masterGameCharacter = master;
					unitLogoPlateLoader.Load(masterGameCharacter.UnitType);
				}
			}
		}

		protected void SetupCharacterInfo(MasterGameCharacter masterCharacter, UnitType unit, ImageSize imageSize = ImageSize.M, bool showsLogo = false)
		{
			master = masterCharacter;
			if (master != null)
			{
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("character/character_select");
				string text = $"chr_tl_{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterResourceName(master.id))}_{unit}";
				characterImageLoader.RawImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(text);
				if (showsLogo && unitLogoPlateLoader != null)
				{
					MasterGameCharacter masterGameCharacter = master;
					unitLogoPlateLoader.Load(masterGameCharacter.UnitType);
				}
			}
		}

		protected virtual void OnClickButton()
		{
			global::CP.SystemUtility.SafeCallback(OnClick, this);
		}

		public void StartAnimation(bool isImmediate = false)
		{
			if (isImmediate)
			{
				canvasGroup.alpha = 1f;
				return;
			}
			IsAnimPlaying = true;
			global::UnityEngine.RectTransform rt = GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.Vector2 anchoredPosition = rt.anchoredPosition;
			canvasGroup.alpha = 0f;
			rt.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = 300f
			};
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)global::DG.Tweening.DOTween.To(() => canvasGroup.alpha, (float x) =>
			{
				canvasGroup.alpha = x;
			}, 1f, 0.225f).SetEase(global::DG.Tweening.Ease.InCirc)).SetDelay((float)index * 0.035f);
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t = global::DG.Tweening.DOTween.To(() => rt.anchoredPosition, (global::UnityEngine.Vector2 x) =>
			{
				rt.anchoredPosition = x;
			}, anchoredPosition, 0.225f).SetEase(global::DG.Tweening.Ease.OutCirc);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetDelay((float)index * 0.038f);
			((global::DG.Tweening.Tweener)t).OnComplete((global::DG.Tweening.TweenCallback)(() =>
			{
				IsAnimPlaying = false;
			}));
		}

		public void EndAnimation()
		{
			IsAnimPlaying = true;
			global::UnityEngine.RectTransform rt = GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.Vector2 anchoredPosition = rt.anchoredPosition;
			canvasGroup.alpha = 1f;
			rt.anchoredPosition = anchoredPosition;
			global::DG.Tweening.DOTween.To(() => rt.anchoredPosition, (global::UnityEngine.Vector2 x) =>
			{
				rt.anchoredPosition = x;
			}, new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = 256f
			}, 0.15f).SetEase(global::DG.Tweening.Ease.OutCirc).OnComplete(() =>
			{
				IsAnimPlaying = false;
			});
		}

		public void EndAnimationForSelect()
		{
			global::Sekai.UI.CustomButton customButton = button;
			IsAnimPlaying = true;
			customButton.GetComponent<global::UnityEngine.RectTransform>().DOScale(1.1f, 0.2f).OnComplete(() =>
			{
				IsAnimPlaying = false;
			});
		}
	}
}
