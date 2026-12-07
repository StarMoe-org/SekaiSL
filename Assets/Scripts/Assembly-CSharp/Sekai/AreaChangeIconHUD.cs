using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai
{
	public class AreaChangeIconHUD : global::UnityEngine.MonoBehaviour
	{
		public enum Status
		{
			Opening,
			Open,
			Closing,
			Closed
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup masterCanvasGroup;

		[global::UnityEngine.SerializeField]
		private TweenAlpha infoTweenAlpha;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage verticalBar;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform sideBar;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage areaNameImage;

		private Status status;

		private const float MIN_LINE_WIDTH = 50f;

		public Status CurrentStatus => status;

		public global::System.Action OnClickItem { get; set; }

		public bool IsShown => (uint)status < 3u;

		public void Setup(int areaId)
		{
			status = Status.Closed;
			sideBar.sizeDelta = global::UnityEngine.Vector2.zero;
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(AssetBundleNames.GetAreaName("area_common"));
			if (assetBundleLoader != null)
			{
				global::UnityEngine.U2D.SpriteAtlas atlas = assetBundleLoader.LoadResource<global::UnityEngine.U2D.SpriteAtlas>("AreaCommonAtlas.spriteatlas");
				areaNameImage.Atlas = atlas;
				areaNameImage.SpriteName = $"areaName{areaId}";
				areaNameImage.SetNativeSize();
			}
			infoTweenAlpha.SetupTarget();
			infoTweenAlpha.TweenTarget.Alpha = 0f;
		}

		public void FadeOut(float duration)
		{
			global::DG.Tweening.DOTween.To(() => masterCanvasGroup.alpha, (float x) =>
			{
				masterCanvasGroup.alpha = x;
			}, 0f, duration);
		}

		public void FadeIn(float duration)
		{
			global::DG.Tweening.DOTween.To(() => masterCanvasGroup.alpha, (float x) =>
			{
				masterCanvasGroup.alpha = x;
			}, 1f, duration);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Open()
		{
			infoTweenAlpha.Stop();
			infoTweenAlpha.TweenTarget.Alpha = 1f;
			status = Status.Opening;
			global::System.Collections.IEnumerator enumerator = global::CP.SystemUtility.DelayCall(ScreenManager.Instance, () =>
			{
				status = Status.Open;
			}, 0.25f);
			global::UnityEngine.Vector2 sideBarSize = new global::UnityEngine.Vector2
			{
				y = 8f
			};
			verticalBar.fillAmount = 0f;
			sideBar.sizeDelta = sideBarSize;
			float endValue = ((!(areaNameImage.sprite.rect.width < 50f)) ? areaNameImage.sprite.rect.width : 50f);
			TweenAlpha nameAlpha = areaNameImage.GetComponent<TweenAlpha>();
			areaNameImage.color = ColorUtility.WHITE_ALPHA_0;
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.OnStart(() =>
			{
			});
			global::DG.Tweening.Sequence sequence3 = sequence.Append(global::DG.Tweening.DOTween.To(() => verticalBar.fillAmount, (float x) =>
			{
				verticalBar.fillAmount = x;
			}, 1f, 0.125f));
			global::DG.Tweening.Sequence sequence4 = sequence.SetDelay(0.125f);
			global::DG.Tweening.Sequence sequence5 = sequence.Append(global::DG.Tweening.DOTween.To(() => sideBarSize.x, (float x) =>
			{
				AreaChangeIconHUD areaChangeIconHUD = this;
				sideBarSize.x = x;
				global::UnityEngine.RectTransform rectTransform = areaChangeIconHUD.sideBar;
				float y = sideBarSize.y;
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}, endValue, 0.125f));
			sequence.AppendCallback(() =>
			{
				nameAlpha.Play(TweenBase.PlayDirection.Forward);
			});
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Close()
		{
			if (status == Status.Open)
			{
				infoTweenAlpha.Stop();
				infoTweenAlpha.Play(TweenBase.PlayDirection.Back);
				status = Status.Closing;
				global::CP.SystemUtility.DelayCall(this, () =>
				{
					status = Status.Closed;
				}, 0.25f);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClick()
		{
			OnClickItem?.Invoke();
		}
	}
}
