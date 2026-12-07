using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Sekai.UI
{
	public class PenlightTalkImageView : global::UnityEngine.MonoBehaviour
	{
		private const float AUTO_CLOSE_TIME = 3f;

		[global::UnityEngine.SerializeField]
		private CustomImage image;

		private global::DG.Tweening.Sequence openSeq;

		private global::DG.Tweening.Sequence closeSeq;

		private global::System.Collections.Generic.List<global::DG.Tweening.Tween> linkedTweens = new global::System.Collections.Generic.List<global::DG.Tweening.Tween>();

		private global::UnityEngine.Vector3 baseScale;

		private void Start()
		{
			global::UnityEngine.Vector3 localScale = image.rectTransform.localScale;
			CustomImage customImage = image;
			baseScale = localScale;
			customImage.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
			openSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(openSeq, image.DOFade(1f, 0.4f).SetEase(global::DG.Tweening.Ease.OutExpo)).Join(image.rectTransform.DOScale(baseScale, 0.4f).SetEase(global::DG.Tweening.Ease.OutBounce)).AppendInterval(3f)
				.AppendCallback(Close);
			closeSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Append(closeSeq, image.DOFade(0f, 0.4f));
			linkedTweens.Add(openSeq);
			linkedTweens.Add(closeSeq);
		}

		public void Play()
		{
			image.enabled = true;
			global::UnityEngine.RectTransform rectTransform = image.rectTransform;
			float y = baseScale.y;
			float z = baseScale.z;
			float x = baseScale.x;
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = x * 0.4f,
				y = y * 0.4f,
				z = z * 0.4f
			};
			openSeq.Restart();
		}

		private void Close()
		{
			closeSeq.Restart();
		}

		private void OnDestroy()
		{
			linkedTweens.ForEach((global::DG.Tweening.Tween x) =>
			{
				x.Kill();
			});
		}
	}
}
