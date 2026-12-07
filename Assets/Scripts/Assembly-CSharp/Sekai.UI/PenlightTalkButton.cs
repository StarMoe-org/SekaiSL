using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class PenlightTalkButton : global::UnityEngine.UI.Button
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

		private const float TAP_SELECT_VALID_TIME = 0.3f;

		private const int ID_RED = 26;

		private const int ID_BLUE = 27;

		private const int ID_YELLOW = 24;

		private const int ID_GREEN = 22;

		private const string ICON_RED = "icon_penlight_rd";

		private const string ICON_BLUE = "icon_penlight_bl";

		private const string ICON_YELLOW = "icon_penlight_yw";

		private const string ICON_GREEN = "icon_penlight_gn";

		private static readonly global::System.Collections.Generic.Dictionary<int, string> COLOR_ID_TO_SPRITE_MAP = new global::System.Collections.Generic.Dictionary<int, string>
		{
			{ 26, "icon_penlight_rd" },
			{ 27, "icon_penlight_bl" },
			{ 24, "icon_penlight_yw" },
			{ 22, "icon_penlight_gn" }
		};

		private static readonly global::UnityEngine.Color BUTTON_FILL_YELLOW_COLOR = new global::UnityEngine.Color
		{
			r = 238f,
			g = 221f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private CustomImage buttonImage;

		[global::UnityEngine.SerializeField]
		private CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private CustomImage buttonFillImage;

		[global::UnityEngine.SerializeField]
		private CustomImage tapImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem circleParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem clickParticle;

		private global::UnityEngine.RectTransform rectTransform;

		private global::UnityEngine.Vector3 buttonBaseScale;

		private global::UnityEngine.Vector3 frameBaseScale;

		private global::UnityEngine.Vector3 buttonFillBaseScale;

		private global::UnityEngine.Vector3 baseScale;

		private global::DG.Tweening.Sequence pressButtonSeq;

		private global::DG.Tweening.Sequence tapButtonSeq;

		private global::DG.Tweening.Sequence openButtonSeq;

		private global::DG.Tweening.Sequence closeButtonSeq;

		private DG.Tweening.Tween tapImageLoopTween;

		private global::DG.Tweening.Sequence currentButtonSeq;

		private global::System.Collections.Generic.List<global::DG.Tweening.Tween> linkedTweens = new global::System.Collections.Generic.List<global::DG.Tweening.Tween>();

		private bool isPressing;

		private float pressedDownTime;

		private float PressTimeMin = 0.03f;

		private float PressTimeMax = 0.1f;

		private bool isWaitClose;

		private int colorID;

		private bool isFocussing;

		private float focusedTime;

		public global::System.Action<global::Sekai.UI.PenlightTalkButton> OnFocusButton;

		public global::System.Action<int> OnSelectButton;

		public global::UnityEngine.RectTransform OpenRect { get; private set; }

		public void Setup()
		{
			PressTimeMin = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("jump_button_press_time_min");
			PressTimeMax = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("jump_button_press_time_max");
			rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.Vector3 localScale = rectTransform.localScale;
			CustomImage customImage = buttonImage;
			baseScale = localScale;
			global::UnityEngine.Vector3 localScale2 = customImage.transform.localScale;
			CustomImage customImage2 = frameImage;
			buttonBaseScale = localScale2;
			global::UnityEngine.Vector3 localScale3 = customImage2.transform.localScale;
			CustomImage customImage3 = buttonFillImage;
			frameBaseScale = localScale3;
			global::UnityEngine.Vector3 localScale4 = customImage3.transform.localScale;
			CustomImage customImage4 = frameImage;
			buttonFillBaseScale = localScale4;
			customImage4.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
			buttonFillImage.color = default;
			buttonImage.transform.localScale = global::UnityEngine.Vector3.zero;
			tapImage.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
			SetupTweens();
			isFocussing = false;
		}

		private void SetupTweens()
		{
			pressButtonSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
			CustomImage customImage = buttonImage;
			global::DG.Tweening.Sequence s = pressButtonSeq;
			global::UnityEngine.Transform target = customImage.transform;
			float x = buttonBaseScale.x;
			float y = buttonBaseScale.y;
			float z = buttonBaseScale.z;
			global::DG.Tweening.Sequence s2 = s.Append(global::DG.Tweening.ShortcutExtensions.DOScale(target, new global::UnityEngine.Vector3
			{
				x = x * 0.8f,
				y = y * 0.8f,
				z = z * 0.8f
			}, PressTimeMin));
			global::UnityEngine.Transform target2 = frameImage.transform;
			float x2 = frameBaseScale.x;
			float y2 = frameBaseScale.y;
			float z2 = frameBaseScale.z;
			global::DG.Tweening.Sequence s3 = s2.Join(global::DG.Tweening.ShortcutExtensions.DOScale(target2, new global::UnityEngine.Vector3
			{
				x = x2 * 0.8f,
				y = y2 * 0.8f,
				z = z2 * 0.8f
			}, PressTimeMin));
			global::UnityEngine.Transform target3 = buttonFillImage.transform;
			float x3 = buttonFillBaseScale.x;
			float y3 = buttonFillBaseScale.y;
			float z3 = buttonFillBaseScale.z;
			global::DG.Tweening.Sequence sequence = s3.Join(global::DG.Tweening.ShortcutExtensions.DOScale(target3, new global::UnityEngine.Vector3
			{
				x = x3 * 0.8f,
				y = y3 * 0.8f,
				z = z3 * 0.8f
			}, PressTimeMin));
			tapButtonSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
			global::DG.Tweening.Sequence s4 = global::DG.Tweening.TweenSettingsExtensions.Append(tapButtonSeq, buttonImage.transform.DOScale(buttonBaseScale, 0.1f)).Join(buttonFillImage.transform.DOScale(buttonFillBaseScale, 0.1f));
			global::UnityEngine.Transform target4 = frameImage.transform;
			float x4 = frameBaseScale.x;
			float y4 = frameBaseScale.y;
			float z4 = frameBaseScale.z;
			global::DG.Tweening.Sequence s5 = s4.Join(target4.DOScale(new global::UnityEngine.Vector3
			{
				x = x4 * 1.1f,
				y = y4 * 1.1f,
				z = z4 * 1.1f
			}, 0.1f));
			global::UnityEngine.Transform target5 = frameImage.transform;
			float x5 = frameBaseScale.x;
			float y5 = frameBaseScale.y;
			float z5 = frameBaseScale.z;
			global::DG.Tweening.Sequence sequence2 = s5.Append(target5.DOScale(new global::UnityEngine.Vector3
			{
				x = x5 * 0.9f,
				y = y5 * 0.9f,
				z = z5 * 0.9f
			}, 0.1f)).Append(frameImage.transform.DOScale(frameBaseScale, 0.1f));
			global::UnityEngine.Transform target6 = tapImage.transform;
			float x6 = global::UnityEngine.Vector3.one.x;
			float y6 = global::UnityEngine.Vector3.one.y;
			float z6 = global::UnityEngine.Vector3.one.z;
			tapImageLoopTween = target6.DOPunchScale(new global::UnityEngine.Vector3
			{
				x = x6 * 0.2f,
				y = y6 * 0.2f,
				z = z6 * 0.2f
			}, 1f, 5, 0f).SetLoops(-1, global::DG.Tweening.LoopType.Restart);
			DG.Tweening.Tween tween = tapImageLoopTween.Pause();
			linkedTweens.Add(pressButtonSeq);
			linkedTweens.Add(tapButtonSeq);
			linkedTweens.Add(tapImageLoopTween);
		}

		private void SetupOpenButtonSeq()
		{
			openButtonSeq?.Kill();
			openButtonSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false);
			global::DG.Tweening.Sequence s = openButtonSeq.AppendCallback(circleParticle.Play).Append(global::DG.Tweening.ShortcutExtensions46.DOJumpAnchorPos(rectTransform, OpenRect.anchoredPosition, 100f, 1, 0.4f)).Join(frameImage.DOFade(1f, 0.1f))
				.Join(buttonImage.DOFade(1f, 0.1f))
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
			global::DG.Tweening.Sequence s3 = s2.Join(target2.DOScale(new global::UnityEngine.Vector3
			{
				x = x2 * 1.2f,
				y = y2 * 1.2f,
				z = z2 * 1.2f
			}, 0.2f));
			global::UnityEngine.Transform target3 = buttonFillImage.transform;
			float x3 = buttonFillBaseScale.x;
			float y3 = buttonFillBaseScale.y;
			float z3 = buttonFillBaseScale.z;
			s3.Join(target3.DOScale(new global::UnityEngine.Vector3
			{
				x = x3 * 1.2f,
				y = y3 * 1.2f,
				z = z3 * 1.2f
			}, 0.2f)).Append(buttonImage.transform.DOScale(buttonBaseScale, 0.2f)).Join(frameImage.transform.DOScale(frameBaseScale, 0.2f))
				.Join(buttonFillImage.transform.DOScale(buttonFillBaseScale, 0.2f))
				.Join(tapImage.DOFade(1f, 0.2f))
				.Pause();
		}

		private void SetupCloseButtonSeq()
		{
			closeButtonSeq?.Kill();
			closeButtonSeq = global::DG.Tweening.DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false);
			closeButtonSeq.AppendCallback(() =>
			{
				isWaitClose = false;
			}).Append(buttonImage.DOFade(0f, 0.4f)).Join(frameImage.DOFade(0f, 0.4f))
				.Join(buttonFillImage.DOFade(0f, 0.4f))
				.Join(tapImage.DOFade(0f, 0.4f))
				.Pause();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			linkedTweens.ForEach((DG.Tweening.Tween x) =>
			{
				x.Kill();
			});
			openButtonSeq?.Kill();
			closeButtonSeq?.Kill();
		}

		public void HideButton()
		{
			transform.localScale = global::UnityEngine.Vector3.zero;
		}

		public void OpenButton(global::Sekai.MasterPenlightColor penlightColor, global::UnityEngine.RectTransform closeRect, global::UnityEngine.RectTransform openRect)
		{
			if (penlightColor != null)
			{
				if (closeRect == null)
				{
					global::CP.LogUtility.LogError("ペンライトトークボタンの引数が無効です");
					return;
				}
				if (openRect == null)
				{
					global::CP.LogUtility.LogError("ペンライトトークボタンの引数が無効です");
					return;
				}
				int id = penlightColor.id;
				OpenRect = openRect;
				colorID = id;
				global::DG.Tweening.Sequence sequence = currentButtonSeq;
				if (sequence != null)
				{
					global::DG.Tweening.Sequence sequence2 = sequence.Pause();
				}
				this.rectTransform.anchoredPosition = closeRect.anchoredPosition;
				global::UnityEngine.RectTransform rectTransform = this.rectTransform;
				float z = baseScale.z;
				float y = baseScale.y;
				float x = baseScale.x;
				rectTransform.localScale = new global::UnityEngine.Vector3
				{
					x = x * 0.01f,
					y = y * 0.01f,
					z = z * 0.01f
				};
				int num = colorID;
				CustomImage customImage = buttonFillImage;
				float r;
				float g;
				float b;
				float a;
				if (num == 24)
				{
					r = BUTTON_FILL_YELLOW_COLOR.r;
					g = BUTTON_FILL_YELLOW_COLOR.g;
					b = BUTTON_FILL_YELLOW_COLOR.b;
					a = BUTTON_FILL_YELLOW_COLOR.a;
				}
				else
				{
					global::UnityEngine.Color color = penlightColor.Color;
					float r2 = color.r;
					float g2 = color.g;
					float b2 = color.b;
					a = color.a;
					b = b2;
					g = g2;
					r = r2;
				}
				customImage.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
				if (COLOR_ID_TO_SPRITE_MAP != null && COLOR_ID_TO_SPRITE_MAP.TryGetValue(colorID, out var value))
				{
					tapImage.SpriteName = value;
				}
				SetupOpenButtonSeq();
				isFocussing = false;
				DG.Tweening.Tween tween = tapImageLoopTween.Pause();
				clickParticle.Stop();
				currentButtonSeq = openButtonSeq;
				global::DG.Tweening.Sequence sequence3 = openButtonSeq.OnComplete(() =>
				{
					canvasGroup.interactable = true;
					canvasGroup.blocksRaycasts = true;
				}).Play();
			}
			else
			{
				global::CP.LogUtility.LogError("ペンライトトークボタンの引数が無効です");
			}
		}

		public void CloseButton()
		{
			global::DG.Tweening.Sequence sequence = currentButtonSeq;
			if (sequence != null)
			{
				global::DG.Tweening.Sequence sequence2 = sequence.Pause();
			}
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
			CustomImage customImage = buttonImage;
			isPressing = false;
			isWaitClose = true;
			customImage.transform.localScale = buttonBaseScale;
			buttonFillImage.transform.localScale = buttonFillBaseScale;
			frameImage.transform.localScale = frameBaseScale;
			tapImage.transform.localScale = global::UnityEngine.Vector3.one;
			SetupCloseButtonSeq();
			clickParticle.Stop();
			currentButtonSeq = closeButtonSeq;
			closeButtonSeq.SetDelay(0.3f).Play();
		}

		public void OnCancel()
		{
			if (tapImageLoopTween.IsPlaying())
			{
				DG.Tweening.Tween tween = tapImageLoopTween.Pause();
			}
			global::UnityEngine.CanvasGroup canvasGroup = this.canvasGroup;
			isFocussing = false;
			canvasGroup.interactable = true;
			this.canvasGroup.blocksRaycasts = true;
			clickParticle.Stop();
		}

		private void OnFocus()
		{
			OnFocusButton?.Invoke(this);
			DG.Tweening.Tween t = tapImageLoopTween;
			isFocussing = true;
			t.Restart();
			clickParticle.Play();
			focusedTime = global::UnityEngine.Time.realtimeSinceStartup;
		}

		private void OnSelect()
		{
			OnSelectButton?.Invoke(colorID);
			isFocussing = false;
			DG.Tweening.Tween tween = tapImageLoopTween.Pause();
			clickParticle.Stop();
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (canvasGroup.interactable && (!isFocussing || !(global::UnityEngine.Time.realtimeSinceStartup - focusedTime < 0.3f)))
			{
				base.OnPointerDown(eventData);
				pressButtonSeq.Restart();
				isPressing = true;
				pressedDownTime = global::UnityEngine.Time.realtimeSinceStartup;
			}
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!canvasGroup.interactable)
			{
				return;
			}
			base.OnPointerUp(eventData);
			if (isPressing)
			{
				if (isFocussing)
				{
					OnSelect();
				}
				else
				{
					OnFocus();
				}
			}
			ReleaseButton();
		}

		public override void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (canvasGroup.interactable)
			{
				base.OnPointerExit(eventData);
				ReleaseButton();
			}
		}

		private void ReleaseButton()
		{
			if (isPressing)
			{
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
