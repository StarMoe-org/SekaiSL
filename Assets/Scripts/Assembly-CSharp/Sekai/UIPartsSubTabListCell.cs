using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsSubTabListCell : UIPartsTabListImageCell
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage emphasizeBg;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform emphasizeBgRectTr;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform bannerRectTr;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement layoutElement;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 emphasizeBgSizeDelta;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 emphasizedBannerSizeDelta;

		[global::UnityEngine.SerializeField]
		private float normalizeSizeRatio;

		private const float AnimationSpeed = 0.1f;

		private global::UnityEngine.Vector2 normalizedBgSizeDelta;

		private global::DG.Tweening.Sequence emphasizedSequence;

		private global::DG.Tweening.Sequence normalizeSequence;

		public override void ChangeSelectDisplay()
		{
			emphasizeBg.enabled = true;
		}

		public override void ChangeNotSelectedDisplay()
		{
			emphasizeBg.enabled = false;
		}
	}
}
