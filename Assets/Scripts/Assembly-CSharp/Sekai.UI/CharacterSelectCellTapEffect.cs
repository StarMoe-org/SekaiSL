using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class CharacterSelectCellTapEffect : ButtonViewInteractionBase
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.Graphic frontGlowCoverImage;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Color frontGlowCoverColor;

		protected global::DG.Tweening.Tweener frontGlowCoverTweener;

		public override void OnButtonViewEnabled()
		{
			if (frontGlowCoverImage != null)
			{
				frontGlowCoverImage.color = frontGlowCoverColor;
			}
		}

		public override void OnPressed()
		{
			if (!(frontGlowCoverImage == null))
			{
				frontGlowCoverImage.gameObject.SetActive(value: true);
				frontGlowCoverTweener?.Kill();
				frontGlowCoverTweener = frontGlowCoverImage.DOColor(frontGlowCoverColor, FadeInTime);
			}
		}

		public override void OnReleased()
		{
			if (!(frontGlowCoverImage == null))
			{
				frontGlowCoverTweener?.Kill();
				frontGlowCoverTweener = frontGlowCoverImage.DOFade(0f, FadeOutTime).OnComplete(() =>
				{
					frontGlowCoverImage.gameObject.SetActive(value: false);
				});
			}
		}
	}
}
