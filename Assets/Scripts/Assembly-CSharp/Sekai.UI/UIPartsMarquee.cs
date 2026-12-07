using System;
using Coffee.UISoftMask;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class UIPartsMarquee : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.HeaderAttribute("回転を考慮しなくてもよい場合はRectMask2D")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RectMask2D mask2D;

		[global::UnityEngine.HeaderAttribute("回転を考慮する場合はSoftMask")]
		[global::UnityEngine.SerializeField]
		private global::Coffee.UISoftMask.SoftMask softMask;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform marqueeTarget;

		[global::UnityEngine.SerializeField]
		private float spd = 200f;

		[global::UnityEngine.SerializeField]
		private float wait_sec = 0.5f;

		private float wait_sec_cnt;

		private bool isWait;

		private bool isWaitSec;

		[global::UnityEngine.SerializeField]
		private bool enableMarquee;

		[global::UnityEngine.SerializeField]
		private bool unconditionalMarquee;

		[global::UnityEngine.SerializeField]
		private bool waitBasePosition;

		[global::UnityEngine.SerializeField]
		private bool defaultFadeIn;

		[global::UnityEngine.SerializeField]
		private float waitBeforeSpd = 400f;

		private bool isPlay = true;

		private bool isMove;

		private bool isMarqueeGroup;

		private float initPositionX;

		private float restartPositionX;

		private float endPositionX;

		private int loopNum;

		public global::System.Action OnCompleted { get; set; }

		public global::System.Func<global::UnityEngine.RectTransform, float> GetMarqueeTargetWidthHandler { get; set; }

		public bool EnableMarquee
		{
			get
			{
				return enableMarquee;
			}
			set
			{
				bool flag = enableMarquee;
				int num;
				if (!value || flag)
				{
					num = (flag ? 1 : 0);
				}
				else
				{
					Init();
					num = (enableMarquee ? 1 : 0);
				}
				if (num != (value ? 1 : 0))
				{
					global::UnityEngine.Vector2 anchoredPosition = marqueeTarget.anchoredPosition;
					float x = GetInitPositionX();
					marqueeTarget.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = x,
						y = anchoredPosition.y
					};
				}
				enableMarquee = value;
				SetEnabledMask(value);
			}
		}

		public bool IsMove => isMove;

		public bool IsMarqueeGroup
		{
			get
			{
				return isMarqueeGroup;
			}
			set
			{
				isMarqueeGroup = value;
			}
		}

		public bool IsPlay
		{
			get
			{
				return isPlay;
			}
			set
			{
				isPlay = value;
			}
		}

		public void Enable()
		{
			enabled = true;
		}

		public void Disable()
		{
			enabled = false;
		}

		public void SetEnabledMask(bool enable)
		{
			if (mask2D != null)
			{
				mask2D.enabled = enable;
			}
			if (softMask != null)
			{
				softMask.enabled = enable;
			}
		}

		private void Awake()
		{
			if (GetMarqueeTargetWidthHandler == null)
			{
				GetMarqueeTargetWidthHandler = GetMarqueeTargetWidthDefault;
			}
			if (enableMarquee)
			{
				Init();
			}
		}

		private void OnEnable()
		{
			if (enableMarquee)
			{
				Init();
			}
		}

		public void SetUnconditionalMarquee(bool flag)
		{
			unconditionalMarquee = flag;
		}

		public void Init()
		{
			global::UnityEngine.RectTransform rectTransform;
			if (!NeedsMarqueeMoveWidth() && !unconditionalMarquee)
			{
				isMove = false;
				float num = GetInitPositionX();
				rectTransform = marqueeTarget;
				initPositionX = num;
			}
			else
			{
				isMove = true;
				initPositionX = GetInitPositionX();
				restartPositionX = GetInitPositionX() + GetMaskRect().width;
				float num2 = GetEndPositionX();
				bool flag = waitBasePosition;
				endPositionX = num2;
				if (flag)
				{
					wait_sec_cnt = 0f;
					isWait = true;
				}
				if (defaultFadeIn)
				{
					isWait = false;
					Restart();
					return;
				}
				rectTransform = marqueeTarget;
			}
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			global::UnityEngine.RectTransform rectTransform2 = marqueeTarget;
			float x = initPositionX;
			rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = anchoredPosition.y
			};
		}

		public void Restart()
		{
			if (NeedsMarqueeMoveWidth() || unconditionalMarquee)
			{
				global::UnityEngine.RectTransform rectTransform = marqueeTarget;
				isMove = true;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				global::UnityEngine.RectTransform rectTransform2 = marqueeTarget;
				float x = restartPositionX;
				rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x,
					y = anchoredPosition.y
				};
				if (waitBasePosition)
				{
					wait_sec_cnt = 0f;
				}
			}
		}

		public bool NeedsMarqueeMoveWidth()
		{
			global::UnityEngine.Rect maskRect = GetMaskRect();
			global::System.Func<global::UnityEngine.RectTransform, float> func = GetMarqueeTargetWidthHandler;
			bool flag;
			float num2;
			if (func != null)
			{
				float value = func(marqueeTarget);
				float? num = null;
				num = value;
				float valueOrDefault = num.GetValueOrDefault();
				flag = num.HasValue;
				num2 = valueOrDefault;
			}
			else
			{
				num2 = 0f;
				flag = false;
			}
			return maskRect.width < num2 && flag;
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		private void End()
		{
			if (isMarqueeGroup)
			{
				isMove = false;
			}
			else
			{
				Restart();
			}
			OnCompleted?.Invoke();
		}

		private void Update()
		{
			if (enableMarquee)
			{
				UpdateMarquee();
			}
		}

		private void UpdateMarquee()
		{
			if ((!NeedsMarqueeMoveWidth() && !unconditionalMarquee) || !isMove || !isPlay)
			{
				return;
			}
			if (isWait)
			{
				float num = wait_sec_cnt;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num2 = wait_sec;
				wait_sec_cnt = num + deltaTime;
				if (!(num + deltaTime >= num2))
				{
					if (isWait)
					{
						return;
					}
				}
				else
				{
					isWait = false;
				}
			}
			global::UnityEngine.Vector2 anchoredPosition = marqueeTarget.anchoredPosition;
			bool flag = waitBasePosition;
			float num3 = spd;
			float num4 = waitBeforeSpd;
			float deltaTime2 = global::UnityEngine.Time.deltaTime;
			float num5 = endPositionX;
			if (anchoredPosition.x - ((!(anchoredPosition.x <= 0f) && flag) ? num4 : num3) * deltaTime2 < num5)
			{
				marqueeTarget.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = num5,
					y = anchoredPosition.y
				};
				End();
				return;
			}
			float num6 = wait_sec;
			float x;
			if (!(wait_sec_cnt < num6))
			{
				x = anchoredPosition.x - ((!(anchoredPosition.x <= 0f) && flag) ? num4 : num3) * deltaTime2;
			}
			else if (!(anchoredPosition.x <= 0f))
			{
				x = anchoredPosition.x - ((!(anchoredPosition.x <= 0f) && flag) ? num4 : num3) * deltaTime2;
			}
			else
			{
				isWait = true;
				x = 0f;
			}
			marqueeTarget.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = anchoredPosition.y
			};
		}

		private global::UnityEngine.Rect GetMaskRect()
		{
			if (!(mask2D != null))
			{
				if (!(softMask != null))
				{
					return default;
				}
				return softMask.rectTransform.rect;
			}
			return mask2D.rectTransform.rect;
		}

		private float GetInitPositionX()
		{
			global::UnityEngine.Vector2 pivot = marqueeTarget.pivot;
			global::System.Func<global::UnityEngine.RectTransform, float> func = GetMarqueeTargetWidthHandler;
			if (func == null)
			{
				return 0f;
			}
			float value = func(marqueeTarget);
			float? num = null;
			num = value;
			if (!num.HasValue)
			{
				return 0f;
			}
			float? num2 = null;
			return new float?(pivot.x * num.GetValueOrDefault()).GetValueOrDefault();
		}

		private float GetRestartPositionX()
		{
			return GetInitPositionX() + GetMaskRect().width;
		}

		private float GetEndPositionX()
		{
			float num = GetInitPositionX();
			global::System.Func<global::UnityEngine.RectTransform, float> func = GetMarqueeTargetWidthHandler;
			if (func == null)
			{
				return 0f;
			}
			float value = func(marqueeTarget);
			float? num2 = null;
			num2 = value;
			if (!num2.HasValue)
			{
				return 0f;
			}
			float? num3 = null;
			return new float?(num - num2.GetValueOrDefault()).GetValueOrDefault();
		}

		private float GetMarqueeTargetWidthDefault(global::UnityEngine.RectTransform target)
		{
			return target.rect.width;
		}
	}
}
