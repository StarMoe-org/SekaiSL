using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HomeAreaInfo : global::UnityEngine.MonoBehaviour
	{
		private const float AUTO_FADE_OUT_TIME = 4f;

		private const float FADE_DURATION = 0.5f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh areaNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh areaNameTextDummy;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform titleMask;

		[global::UnityEngine.SerializeField]
		private TweenPosition tweenPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup contentCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cover;

		private float delta;

		private float duration;

		private float durationDiff;

		private global::UnityEngine.Vector3 animationStartPos;

		private float textWidth;

		private float maskWidth;

		private bool isMarquee;

		private global::DG.Tweening.Sequence sequence1;

		private global::DG.Tweening.Sequence sequence2;

		private bool isLongText;

		private global::DG.Tweening.Sequence alphaTweenSequence;

		private void Start()
		{
			global::UnityEngine.Vector2 sizeDelta = titleMask.sizeDelta;
			maskWidth = sizeDelta.x;
			animationStartPos = new global::UnityEngine.Vector3
			{
				x = sizeDelta.x
			};
		}

		public void SetAreaName(string text)
		{
			areaNameText.text = text;
			Init();
		}

		public void FadeInAndOut()
		{
			Init();
			alphaTweenSequence?.Kill();
			alphaTweenSequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = alphaTweenSequence.Append(global::DG.Tweening.DOVirtual.Float(0f, 1f, 0.5f, (float value) =>
			{
				contentCanvasGroup.alpha = value;
			}));
			global::DG.Tweening.Sequence sequence2 = alphaTweenSequence.AppendInterval(4f);
			global::DG.Tweening.Sequence sequence3 = alphaTweenSequence.Append(global::DG.Tweening.DOVirtual.Float(1f, 0f, 0.5f, (float value) =>
			{
				contentCanvasGroup.alpha = value;
			}));
			alphaTweenSequence.Play();
		}

		private void Init()
		{
			float preferredWidth = areaNameText.preferredWidth;
			float num = maskWidth;
			global::Sekai.UI.CustomTextMesh customTextMesh = areaNameText;
			textWidth = preferredWidth;
			isLongText = num <= preferredWidth;
			global::UnityEngine.Transform transform = customTextMesh.transform;
			float x;
			float y;
			float z;
			if (isLongText)
			{
				x = animationStartPos.x;
				y = animationStartPos.y;
				z = animationStartPos.z;
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			areaNameTextDummy.transform.localPosition = animationStartPos;
			global::Sekai.UI.CustomTextMesh customTextMesh2 = areaNameText;
			bool flag = isLongText;
			customTextMesh2.gameObject.SetActive(!flag);
			areaNameTextDummy.gameObject.SetActive(value: false);
			SetMarquee();
		}

		public void FadeIn()
		{
			Init();
			tweenPosition.Play(TweenBase.PlayDirection.Back);
			tweenPosition.SetCallback((TweenBase t) =>
			{
				SetMarquee();
			});
			alphaTweenSequence?.Kill();
			alphaTweenSequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(alphaTweenSequence, global::DG.Tweening.DOVirtual.Float(contentCanvasGroup.alpha, 1f, 0.5f, (float value) =>
			{
				contentCanvasGroup.alpha = value;
			}));
			alphaTweenSequence.Play();
		}

		public void FadeOut()
		{
			tweenPosition.Play(TweenBase.PlayDirection.Forward);
			tweenPosition.ClearCallback();
			alphaTweenSequence?.Kill();
			alphaTweenSequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(alphaTweenSequence, global::DG.Tweening.DOVirtual.Float(contentCanvasGroup.alpha, 0f, 0.5f, (float value) =>
			{
				contentCanvasGroup.alpha = value;
			}));
			alphaTweenSequence.Play();
		}

		private void SetMarquee()
		{
			sequence1?.Kill();
			sequence2?.Kill();
			if (isLongText)
			{
				global::UnityEngine.Vector2 sizeDelta = titleMask.sizeDelta;
				global::Sekai.UI.CustomTextMesh customTextMesh = areaNameText;
				maskWidth = sizeDelta.x;
				animationStartPos = new global::UnityEngine.Vector3
				{
					x = sizeDelta.x
				};
				customTextMesh.name = "text1";
				global::Sekai.UI.CustomTextMesh customTextMesh2 = areaNameText;
				areaNameTextDummy.text = customTextMesh2.text;
				areaNameTextDummy.name = "text2";
				global::UnityEngine.Transform transform = areaNameTextDummy.transform;
				global::UnityEngine.Vector3 localPosition = areaNameText.transform.localPosition;
				float num = maskWidth;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x + num,
					y = localPosition.y + 0f,
					z = localPosition.z + 0f
				};
				float num2 = textWidth;
				float num3 = maskWidth;
				global::Sekai.UI.CustomTextMesh customTextMesh3 = areaNameTextDummy;
				delta = num2 - num3;
				duration = (num2 - num3) / 100f + 6f;
				durationDiff = ((num2 - num3) / 100f + 6f) * ((num2 + num3 * 0.5f) / (num2 + num3));
				customTextMesh3.gameObject.SetActive(value: false);
				PlayLoopAnimation1();
				isMarquee = true;
			}
			else
			{
				areaNameTextDummy.transform.localPosition = global::UnityEngine.Vector3.zero;
				areaNameTextDummy.gameObject.SetActive(value: false);
				areaNameText.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
		}

		private void PlayLoopAnimation1()
		{
			sequence1 = global::DG.Tweening.DOTween.Sequence().OnStart(() =>
			{
				areaNameText.gameObject.SetActive(value: true);
			}).SetDelay(0.5f)
				.PrependCallback(() =>
				{
					areaNameText.transform.localPosition = animationStartPos;
				})
				.PrependInterval(0f)
				.Append(areaNameText.transform.DOLocalMoveX(-textWidth, duration).SetEase(global::DG.Tweening.Ease.Linear))
				.InsertCallback(durationDiff, () =>
				{
					PlayLoopAnimation2();
				})
				.OnComplete(() =>
				{
				});
			sequence1.Play();
		}

		private void PlayLoopAnimation2()
		{
			sequence2 = global::DG.Tweening.DOTween.Sequence().OnStart(() =>
			{
				areaNameTextDummy.gameObject.SetActive(value: true);
			}).SetDelay(0.5f)
				.PrependCallback(() =>
				{
					areaNameTextDummy.transform.localPosition = animationStartPos;
				})
				.PrependInterval(0f)
				.Append(areaNameTextDummy.transform.DOLocalMoveX(-textWidth, duration).SetEase(global::DG.Tweening.Ease.Linear))
				.InsertCallback(durationDiff, () =>
				{
					PlayLoopAnimation1();
				})
				.OnComplete(() =>
				{
				});
			sequence2.Play();
		}

		public void VisibleCover(bool visible)
		{
			cover.SetActive(visible);
		}
	}
}
