using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class ButtonViewInteractionCellView : ButtonViewInteractionBase
	{
		private const string FRONT_GLOW_COVER_COLOR_CODE = "#BBFFFF";

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.Graphic frontGlowCoverImage;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.Graphic backGlowCoverImage;

		private static readonly global::System.Lazy<global::UnityEngine.Color> FrontGlowCoverColor = new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.Create("#BBFFFF", 0.2f));

		private static readonly global::UnityEngine.Color BackGlowCoverColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private global::DG.Tweening.Tweener frontGlowCoverImageTweener;

		private global::DG.Tweening.Tweener backGlowCoverImageTweener;

		public override void OnPressed()
		{
			if (frontGlowCoverImage != null)
			{
				frontGlowCoverImage.gameObject.SetActive(value: true);
				frontGlowCoverImageTweener?.Kill();
				frontGlowCoverImage.color = FrontGlowCoverColor.Value;
				global::DG.Tweening.Tweener tweener = frontGlowCoverImage.DOFade(0f, 0f);
				global::System.Lazy<global::UnityEngine.Color> frontGlowCoverColor = FrontGlowCoverColor;
				global::UnityEngine.UI.Graphic target = frontGlowCoverImage;
				global::UnityEngine.Color value = frontGlowCoverColor.Value;
				frontGlowCoverImageTweener = global::DG.Tweening.ShortcutExtensions46.DOFade(target, value.a, FadeInTime);
			}
			if (backGlowCoverImage != null)
			{
				backGlowCoverImage.gameObject.SetActive(value: true);
				backGlowCoverImageTweener?.Kill();
				backGlowCoverImage.color = BackGlowCoverColor;
				global::DG.Tweening.Tweener tweener2 = backGlowCoverImage.DOFade(0f, 0f);
				backGlowCoverImageTweener = backGlowCoverImage.DOFade(BackGlowCoverColor.a, FadeInTime);
			}
		}

		public override void OnReleased()
		{
			if (frontGlowCoverImage != null)
			{
				frontGlowCoverImageTweener?.Kill();
				frontGlowCoverImageTweener = frontGlowCoverImage.DOFade(0f, FadeOutTime).OnComplete(() =>
				{
					frontGlowCoverImage.gameObject.SetActive(value: false);
				});
			}
			if (backGlowCoverImage != null)
			{
				backGlowCoverImageTweener?.Kill();
				backGlowCoverImageTweener = backGlowCoverImage.DOFade(0f, FadeOutTime).OnComplete(() =>
				{
					backGlowCoverImage.gameObject.SetActive(value: false);
				});
			}
		}
	}
}
