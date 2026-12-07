using System.Collections.Generic;
using CP;
using DG.Tweening;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class TimeEventButton : global::UnityEngine.UI.Button
	{
		private const float BUTTON_OPEN_TIME = 0.4f;

		private const float BUTTON_OPEN_SCALE_RATIO = 1.2f;

		private const float BUTTON_CLOSE_DELAY_TIME = 0.3f;

		private const float BUTTON_CLOSE_TIME = 0.4f;

		private const float BUTTON_SCALE_DOWN_RATIO = 0.8f;

		private const float BUTTON_SCALE_UP_RATIO = 1.1f;

		private const float BUTTON_SCALE_BOUND_DOWN_RATIO = 0.9f;

		private const float BUTTON_SCALE_TIME = 0.3f;

		private const float TAP_TEXT_PUNCH_RATIO = 0.2f;

		private const float TAP_TEXT_PUNCH_TIME = 1f;

		private const float BUTTON_SWITCH_TIME = 0.3f;

		private const float STAMP_BUTTON_ICOM_SCALE = 0.5f;

		private const string CLAP_BUTTON_ICON_NAME = "text_clap";

		[global::UnityEngine.SerializeField]
		private CustomImage tapTargetImage;

		[global::UnityEngine.SerializeField]
		private CustomImage buttonImage;

		[global::UnityEngine.SerializeField]
		private CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private CustomImage textImage;

		[global::UnityEngine.SerializeField]
		private CustomRawImage textRawImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite tapTextSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite changeTextSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem circleParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform closeRect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform openRect;

		[global::UnityEngine.SerializeField]
		private CustomImage whiteLayerImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem clickParticle;

		private global::UnityEngine.RectTransform rectTransform;

		private global::UnityEngine.Vector3 buttonBaseScale;

		private global::UnityEngine.Vector3 frameBaseScale;

		private global::UnityEngine.Vector3 baseScale;

		private global::DG.Tweening.Sequence pressButtonSeq;

		private global::DG.Tweening.Sequence tapButtonSeq;

		private global::DG.Tweening.Sequence openButtonSeq;

		private global::DG.Tweening.Sequence closeButtonSeq;

		private global::DG.Tweening.Sequence switchButtonSeq;

		private global::DG.Tweening.Sequence currentButtonSeq;

		private global::System.Collections.Generic.List<global::DG.Tweening.Tween> linkedTweens = new global::System.Collections.Generic.List<global::DG.Tweening.Tween>();

		private bool isTimeEvent;

		private bool isPressing;

		private float pressedDownTime;

		private float PressTimeMin = 0.03f;

		private float PressTimeMax = 0.1f;

		private bool isWaitClose;

		private global::UnityEngine.Sprite switchSprite;

		private global::UnityEngine.Texture2D switchTexture;

		private float switchTextureScale;

		private global::DG.Tweening.TweenCallback switchButtonImage;

		private bool withoutParticles;

		private bool isPressExecute;

		public OnClickTimeEventButton OnClickButton { get; } = new OnClickTimeEventButton();

		public void Setup()
		{
			PressTimeMin = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("jump_button_press_time_min");
			PressTimeMax = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("jump_button_press_time_max");
			this.rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.RectTransform rectTransform = closeRect;
			this.rectTransform.anchoredPosition = rectTransform.anchoredPosition;
			global::UnityEngine.Vector3 localScale = this.rectTransform.localScale;
			CustomImage customImage = buttonImage;
			baseScale = localScale;
			global::UnityEngine.Vector3 localScale2 = customImage.transform.localScale;
			CustomImage customImage2 = frameImage;
			buttonBaseScale = localScale2;
			global::UnityEngine.Vector3 localScale3 = customImage2.transform.localScale;
			CustomImage customImage3 = frameImage;
			frameBaseScale = localScale3;
			customImage3.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
			buttonImage.transform.localScale = global::UnityEngine.Vector3.zero;
			textImage.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
			textRawImage.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
			interactable = true;
			tapTargetImage.raycastTarget = false;
			switchButtonImage = () =>
			{
				textImage.sprite = switchSprite;
				textImage.SetNativeSize();
				textRawImage.texture = switchTexture;
				textRawImage.SetNativeSize();
				global::UnityEngine.RectTransform rectTransform2 = textRawImage.rectTransform;
				global::UnityEngine.Vector2 sizeDelta = rectTransform2.sizeDelta;
				float num = switchTextureScale;
				rectTransform2.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta.x * num,
					y = sizeDelta.y * num
				};
			};
			SetupTweens();
		}

		private void SetupTweens()
		{
			openButtonSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
			global::DG.Tweening.Sequence s = global::DG.Tweening.TweenSettingsExtensions.Append(openButtonSeq, global::DG.Tweening.ShortcutExtensions46.DOJumpAnchorPos(rectTransform, openRect.anchoredPosition, 100f, 1, 0.4f)).Join(frameImage.DOFade(1f, 0.1f)).Join(buttonImage.DOFade(1f, 0.1f))
				.Join(rectTransform.DOScale(baseScale, 0.4f));
			global::UnityEngine.Transform target = buttonImage.transform;
			float x = buttonBaseScale.x;
			float y = buttonBaseScale.y;
			float z = buttonBaseScale.z;
			global::DG.Tweening.Sequence s2 = s.Append(target.DOScale(new global::UnityEngine.Vector3
			{
				x = x * 1.2f,
				y = y * 1.2f,
				z = z * 1.2f
			}, 0.2f));
			global::UnityEngine.Transform target2 = frameImage.transform;
			float x2 = frameBaseScale.x;
			float y2 = frameBaseScale.y;
			float z2 = frameBaseScale.z;
			global::DG.Tweening.Sequence sequence = s2.Join(target2.DOScale(new global::UnityEngine.Vector3
			{
				x = x2 * 1.2f,
				y = y2 * 1.2f,
				z = z2 * 1.2f
			}, 0.2f)).AppendCallback(() =>
			{
				if (!withoutParticles)
				{
					circleParticle.Play();
				}
			}).Append(buttonImage.transform.DOScale(buttonBaseScale, 0.2f))
				.Join(frameImage.transform.DOScale(frameBaseScale, 0.2f))
				.Join(textImage.DOFade(1f, 0.2f))
				.Join(textRawImage.DOFade(1f, 0.2f));
			closeButtonSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
			global::DG.Tweening.Sequence sequence2 = closeButtonSeq.AppendCallback(() =>
			{
				isWaitClose = false;
			});
			global::DG.Tweening.Sequence sequence3 = global::DG.Tweening.TweenSettingsExtensions.Append(closeButtonSeq, buttonImage.DOFade(0f, 0.4f));
			global::DG.Tweening.Sequence sequence4 = global::DG.Tweening.TweenSettingsExtensions.Join(closeButtonSeq, frameImage.DOFade(0f, 0.4f));
			global::DG.Tweening.Sequence sequence5 = global::DG.Tweening.TweenSettingsExtensions.Join(closeButtonSeq, textImage.DOFade(0f, 0.4f));
			global::DG.Tweening.Sequence sequence6 = global::DG.Tweening.TweenSettingsExtensions.Join(closeButtonSeq, textRawImage.DOFade(0f, 0.4f));
			switchButtonSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
			global::DG.Tweening.Sequence sequence7 = global::DG.Tweening.TweenSettingsExtensions.Append(switchButtonSeq, whiteLayerImage.DOFade(0f, 0.3f).SetEase(global::DG.Tweening.Ease.InCubic)).Join(whiteLayerImage.transform.DOScale(1f, 0.3f).SetEase(global::DG.Tweening.Ease.OutCubic)).InsertCallback(0.15f, switchButtonImage);
			pressButtonSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
			CustomImage customImage = buttonImage;
			global::DG.Tweening.Sequence s3 = pressButtonSeq;
			global::UnityEngine.Transform target3 = customImage.transform;
			float x3 = buttonBaseScale.x;
			float y3 = buttonBaseScale.y;
			float z3 = buttonBaseScale.z;
			global::DG.Tweening.Sequence s4 = s3.Append(global::DG.Tweening.ShortcutExtensions.DOScale(target3, new global::UnityEngine.Vector3
			{
				x = x3 * 0.8f,
				y = y3 * 0.8f,
				z = z3 * 0.8f
			}, PressTimeMin));
			global::UnityEngine.Transform target4 = frameImage.transform;
			float x4 = frameBaseScale.x;
			float y4 = frameBaseScale.y;
			float z4 = frameBaseScale.z;
			global::DG.Tweening.Sequence sequence8 = s4.Join(global::DG.Tweening.ShortcutExtensions.DOScale(target4, new global::UnityEngine.Vector3
			{
				x = x4 * 0.8f,
				y = y4 * 0.8f,
				z = z4 * 0.8f
			}, PressTimeMin));
			tapButtonSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
			global::DG.Tweening.Sequence s5 = tapButtonSeq.AppendCallback(() =>
			{
				clickParticle.Play();
			}).Append(buttonImage.transform.DOScale(buttonBaseScale, 0.1f));
			global::UnityEngine.Transform target5 = frameImage.transform;
			float x5 = frameBaseScale.x;
			float y5 = frameBaseScale.y;
			float z5 = frameBaseScale.z;
			global::DG.Tweening.Sequence s6 = s5.Join(target5.DOScale(new global::UnityEngine.Vector3
			{
				x = x5 * 1.1f,
				y = y5 * 1.1f,
				z = z5 * 1.1f
			}, 0.1f));
			global::UnityEngine.Transform target6 = frameImage.transform;
			float x6 = frameBaseScale.x;
			float y6 = frameBaseScale.y;
			float z6 = frameBaseScale.z;
			global::DG.Tweening.Sequence sequence9 = s6.Append(target6.DOScale(new global::UnityEngine.Vector3
			{
				x = x6 * 0.9f,
				y = y6 * 0.9f,
				z = z6 * 0.9f
			}, 0.1f)).Append(frameImage.transform.DOScale(frameBaseScale, 0.1f));
			global::UnityEngine.Transform target7 = textImage.transform;
			float x7 = global::UnityEngine.Vector3.one.x;
			float y7 = global::UnityEngine.Vector3.one.y;
			float z7 = global::UnityEngine.Vector3.one.z;
			global::DG.Tweening.Tweener item = target7.DOPunchScale(new global::UnityEngine.Vector3
			{
				x = x7 * 0.2f,
				y = y7 * 0.2f,
				z = z7 * 0.2f
			}, 1f, 5, 0f).SetLoops(-1, global::DG.Tweening.LoopType.Restart);
			global::UnityEngine.Transform target8 = textRawImage.transform;
			float x8 = global::UnityEngine.Vector3.one.x;
			float y8 = global::UnityEngine.Vector3.one.y;
			float z8 = global::UnityEngine.Vector3.one.z;
			global::DG.Tweening.Tweener item2 = target8.DOPunchScale(new global::UnityEngine.Vector3
			{
				x = x8 * 0.2f,
				y = y8 * 0.2f,
				z = z8 * 0.2f
			}, 1f, 5, 0f).SetLoops(-1, global::DG.Tweening.LoopType.Restart);
			linkedTweens.Add(openButtonSeq);
			linkedTweens.Add(closeButtonSeq);
			linkedTweens.Add(pressButtonSeq);
			linkedTweens.Add(tapButtonSeq);
			linkedTweens.Add(item);
			linkedTweens.Add(item2);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			linkedTweens.ForEach((DG.Tweening.Tween x) =>
			{
				x.Kill();
			});
			switchButtonSeq.Kill();
		}

		

		public void CloseButton()
		{
			if (isTimeEvent)
			{
				global::DG.Tweening.Sequence sequence = currentButtonSeq;
				if (sequence != null)
				{
					global::DG.Tweening.Sequence sequence2 = sequence.Pause();
				}
				CustomImage customImage = tapTargetImage;
				isTimeEvent = false;
				isPressing = false;
				customImage.raycastTarget = false;
				if (!closeButtonSeq.IsInitialized())
				{
					buttonImage.color = new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					};
					frameImage.color = new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					};
					textImage.color = new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					};
					textRawImage.color = new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					};
				}
				global::DG.Tweening.Sequence sequence3 = closeButtonSeq;
				isWaitClose = true;
				currentButtonSeq = sequence3;
				closeButtonSeq.SetDelay(0.3f).Restart();
			}
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerDown(eventData);
			if (isTimeEvent)
			{
				if (isPressExecute)
				{
					OnClickButton.Invoke(0f);
					global::UnityEngine.Transform transform = buttonImage.transform;
					float z = buttonBaseScale.z;
					float y = buttonBaseScale.y;
					float x = buttonBaseScale.x;
					transform.localScale = new global::UnityEngine.Vector3
					{
						x = x * 0.8f,
						y = y * 0.8f,
						z = z * 0.8f
					};
					global::UnityEngine.Transform transform2 = frameImage.transform;
					float z2 = frameBaseScale.z;
					float y2 = frameBaseScale.y;
					float x2 = frameBaseScale.x;
					transform2.localScale = new global::UnityEngine.Vector3
					{
						x = x2 * 0.8f,
						y = y2 * 0.8f,
						z = z2 * 0.8f
					};
					tapButtonSeq.Restart();
				}
				else
				{
					pressButtonSeq.Restart();
					isPressing = true;
					pressedDownTime = global::UnityEngine.Time.realtimeSinceStartup;
				}
			}
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerUp(eventData);
			ReleaseButton();
		}

		public override void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			ReleaseButton();
		}

		private void ReleaseButton()
		{
			if (isPressing)
			{
				float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
				OnClickTimeEventButton onClickTimeEventButton = OnClickButton;
				float num = pressedDownTime;
				float pressTimeMax = PressTimeMax;
				float pressTimeMin = PressTimeMin;
				onClickTimeEventButton.Invoke((((realtimeSinceStartup - num < pressTimeMin) ? pressTimeMin : ((!(realtimeSinceStartup - num > pressTimeMax)) ? (realtimeSinceStartup - num) : pressTimeMax)) - pressTimeMin) / (pressTimeMax - pressTimeMin));
				isPressing = false;
				global::DG.Tweening.Sequence sequence = pressButtonSeq.Pause();
				tapButtonSeq.Restart();
			}
		}

		private void Update()
		{
			if (isPressing && global::UnityEngine.Time.realtimeSinceStartup - pressedDownTime >= PressTimeMax)
			{
				ReleaseButton();
			}
		}
	}
}
