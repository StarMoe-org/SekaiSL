using System;
using System.Collections.Generic;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Button")]
	public class CustomButton : global::UnityEngine.UI.Button
	{
		public enum ShapeType
		{
			Manual,
			Rect_64_White,
			Rect_104_Green,
			Rect_104_White,
			Square_112_Green,
			Square_112_White,
			Circle_72_White,
			Circle_128_White
		}

		public enum DisableActionType
		{
			None,
			Grayout
		}

		public const float PRESS_SCALE_RATIO = 0.95f;

		private static readonly global::System.Lazy<global::UnityEngine.Color> DisableColor = new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.COLOR_DISABLE_ALPHA_50);

		[global::UnityEngine.SerializeField]
		protected SeType se = SeType.Decide;

		[global::UnityEngine.SerializeField]
		protected string otherSeName;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.InputManager.IntervalUseType interval = global::Sekai.InputManager.IntervalUseType.Use;

		[global::UnityEngine.SerializeField]
		private bool absolutelyPress;

		[global::UnityEngine.SerializeField]
		private bool enableLongPress;

		[global::UnityEngine.SerializeField]
		private ButtonViewInteractionBase buttonViewInteraction;

		[global::UnityEngine.SerializeField]
		private ShapeType shape;

		[global::UnityEngine.SerializeField]
		private CustomImage shapeButtonImage;

		[global::UnityEngine.SerializeField]
		private CustomImage shapeRectDotImage;

		[global::UnityEngine.SerializeField]
		private CustomText shapeRectText;

		[global::UnityEngine.SerializeField]
		protected DisableActionType disableActionType = DisableActionType.Grayout;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic coverImage;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> optionalCoverImages;

		[global::UnityEngine.SerializeField]
		protected float pressScale = 0.95f;

		protected global::DG.Tweening.Tweener pressTween;

		public global::System.Action OnLongPressEvent;

		private bool executedLongPress;

		public global::System.Action OnHoldPressEvent;

		public global::System.Action OnPressInteractionOverride;

		public global::System.Action OnReleaseInteractionOverride;

		private global::Sekai.InputManager.ControlState controlState;

		private global::System.Threading.CancellationTokenSource holdRepeatCts;

		[global::UnityEngine.SerializeField]
		private bool enableHoldRepeat;

		[global::UnityEngine.SerializeField]
		private float holdRepeatInterval = 0.2f;

		private global::System.Action OnHoldRepeatEvent;

		private bool isHolding;

		private float holdTimer;

		protected ButtonViewInteractionBase ButtonViewInteraction => buttonViewInteraction;

		public SeType SE
		{
			get
			{
				return se;
			}
			set
			{
				se = value;
			}
		}

		public ShapeType Shape
		{
			get
			{
				return shape;
			}
			set
			{
				shape = value;
			}
		}

		public CustomImage ShapeButtonImage
		{
			get
			{
				return shapeButtonImage;
			}
			set
			{
				shapeButtonImage = value;
			}
		}

		public CustomImage ShapeRectDotImage
		{
			get
			{
				return shapeRectDotImage;
			}
			set
			{
				shapeRectDotImage = value;
			}
		}

		public CustomText ShapeRectText
		{
			get
			{
				return shapeRectText;
			}
			set
			{
				shapeRectText = value;
			}
		}

		public global::UnityEngine.UI.Graphic CoverImage
		{
			get
			{
				return coverImage;
			}
			set
			{
				coverImage = value;
			}
		}

		public global::UnityEngine.Vector3 BaseScale { get; set; }

		public bool EnableLongPress
		{
			get
			{
				return enableLongPress;
			}
			set
			{
				enableLongPress = value;
			}
		}

		public bool EnableHoldRepeat
		{
			get
			{
				return enableHoldRepeat;
			}
			set
			{
				enableHoldRepeat = value;
			}
		}

		public float HoldRepeatInterval
		{
			get
			{
				return holdRepeatInterval;
			}
			set
			{
				holdRepeatInterval = value;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			BaseScale = transform.localScale;
			CustomSelectableDefine.SetDefalutValue(this);
		}

		public void SetHoldRepeatEvent(global::System.Action action)
		{
			OnHoldRepeatEvent = action;
		}

		public void StopHoldRepeat()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = holdRepeatCts;
			isHolding = false;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				global::System.Threading.CancellationTokenSource cancellationTokenSource2 = holdRepeatCts;
				if (cancellationTokenSource2 == null)
				{
					holdRepeatCts = null;
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			holdRepeatCts = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if ((controlState != global::Sekai.InputManager.ControlState.ClickCheck || !global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData)) && !absolutelyPress)
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ReleaseTouchControl(this);
			if (enableLongPress)
			{
				if (!executedLongPress)
				{
					if (!CustomSelectableDefine.CheckPointerClickAction(this, interval, se, otherSeName))
					{
						executedLongPress = false;
						global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CancelLongPressCheck();
						return;
					}
					base.OnPointerClick(eventData);
				}
				executedLongPress = false;
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CancelLongPressCheck();
			}
			else if (CustomSelectableDefine.CheckPointerClickAction(this, interval, se, otherSeName))
			{
				base.OnPointerClick(eventData);
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			HideCover();
			if (buttonViewInteraction != null)
			{
				buttonViewInteraction.OnButtonViewEnabled();
			}
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			if (disableActionType == DisableActionType.Grayout)
			{
				ShowCover();
			}
			if (buttonViewInteraction != null)
			{
				buttonViewInteraction.OnButtonViewDisabled();
			}
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.FinishControlSelectable();
			}
		}

		protected void ForceReleasePress()
		{
			if (controlState != global::Sekai.InputManager.ControlState.Press)
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ReleaseTouchControl(this);
			if (enableLongPress)
			{
				executedLongPress = false;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.IsControllingSelectable(this))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.FinishControlSelectable();
				if (enableLongPress)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CancelLongPressCheck();
				}
			}
			StopHoldRepeat();
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				PlayReleaseEffect();
				controlState = global::Sekai.InputManager.ControlState.NoControl;
			}
		}

		public void ShowCover()
		{
			if (disableActionType != DisableActionType.Grayout || coverImage == null)
			{
				return;
			}
			coverImage.color = DisableColor.Value;
			if (!coverImage.gameObject.activeSelf)
			{
				coverImage.gameObject.SetActive(value: true);
			}
			global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> list = optionalCoverImages;
			if (list == null)
			{
				return;
			}
			foreach (global::UnityEngine.UI.Graphic item in list)
			{
				item.gameObject.SetActive(value: true);
				item.color = DisableColor.Value;
			}
		}

		public void HideCover()
		{
			if (coverImage != null && coverImage.gameObject.activeSelf)
			{
				coverImage.gameObject.SetActive(value: false);
			}
			global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> list = optionalCoverImages;
			if (list == null)
			{
				return;
			}
			foreach (global::UnityEngine.UI.Graphic item in list)
			{
				item.gameObject.SetActive(value: false);
			}
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				return;
			}
			if ((global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount() && !global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ControledSelectable) || absolutelyPress)
			{
				base.OnPointerDown(eventData);
				if (IsInteractable())
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.RegisterTouchControl(this, eventData);
					global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.StartControlSelectable(this, OnFinishedControlSelectable);
					controlState = global::Sekai.InputManager.ControlState.Press;
					PlayPressEffect();
					if (enableLongPress)
					{
						executedLongPress = false;
						global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CancelLongPressCheck();
						global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.StartLongPressCheck(OnLongPress, OnHoldPress, OnHoldPressEvent != null);
					}
					if (enableHoldRepeat)
					{
						global::System.Threading.CancellationTokenSource cancellationTokenSource = holdRepeatCts;
						isHolding = true;
						holdTimer = 0f;
						cancellationTokenSource?.Cancel();
						holdRepeatCts = new global::System.Threading.CancellationTokenSource();
						HoldRepeatUniTask(holdRepeatCts.Token).Forget();
					}
				}
			}
			else
			{
				controlState = global::Sekai.InputManager.ControlState.NoControl;
			}
		}

		private void PlayPressEffect()
		{
			global::System.Action onPressInteractionOverride = OnPressInteractionOverride;
			if (onPressInteractionOverride != null)
			{
				onPressInteractionOverride();
			}
			else if (!(buttonViewInteraction == null))
			{
				buttonViewInteraction.OnPressed();
			}
		}

		private void PlayReleaseEffect()
		{
			global::System.Action onReleaseInteractionOverride = OnReleaseInteractionOverride;
			if (onReleaseInteractionOverride != null)
			{
				onReleaseInteractionOverride();
			}
			else if (!(buttonViewInteraction == null))
			{
				buttonViewInteraction.OnReleased();
			}
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (controlState == global::Sekai.InputManager.ControlState.Press && (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData) || absolutelyPress))
			{
				base.OnPointerUp(eventData);
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.FinishControlSelectable();
				controlState = global::Sekai.InputManager.ControlState.ClickCheck;
			}
			executedLongPress = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CancelLongPressCheck();
			global::System.Threading.CancellationTokenSource cancellationTokenSource = holdRepeatCts;
			isHolding = false;
			cancellationTokenSource?.Cancel();
			holdRepeatCts = null;
		}

		public override void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			if (controlState == global::Sekai.InputManager.ControlState.Press && (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData) || absolutelyPress))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ReleaseTouchControl(this);
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.FinishControlSelectable();
				if (enableLongPress)
				{
					executedLongPress = false;
					global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CancelLongPressCheck();
				}
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = holdRepeatCts;
			isHolding = false;
			cancellationTokenSource?.Cancel();
			holdRepeatCts = null;
		}

		private void OnFinishedControlSelectable()
		{
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				PlayReleaseEffect();
			}
			controlState = global::Sekai.InputManager.ControlState.NoControl;
		}

		private void OnLongPress()
		{
			bool flag = enableLongPress;
			executedLongPress = true;
			if (flag)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				global::CP.SystemUtility.SafeCallback(OnLongPressEvent);
			}
		}

		private void OnHoldPress()
		{
			bool flag = enableLongPress;
			executedLongPress = true;
			if (flag)
			{
				CustomSelectableDefine.PlaySE(se, otherSeName);
				global::CP.SystemUtility.SafeCallback(OnHoldPressEvent);
			}
		}

		public void ResetScale()
		{
			KillPressTween();
			transform.localScale = BaseScale;
		}

		public void ScalePointerDown()
		{
			KillPressTween();
			if (buttonViewInteraction != null)
			{
				buttonViewInteraction.OnPressed();
			}
		}

		public void SetPressScaleRatio(float ratio)
		{
			pressScale = ratio;
		}

		protected virtual void CustomPointerDown()
		{
		}

		protected virtual void CustomPointerUp()
		{
		}

		protected virtual void KillPressTween()
		{
			global::DG.Tweening.Tweener tweener = pressTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
		}

		public void SetInterval(global::Sekai.InputManager.IntervalUseType intervalType)
		{
			interval = intervalType;
		}

		public void ChangeOtherSE(string seName)
		{
			se = SeType.Other;
			otherSeName = seName;
		}

		public void SetInteraction(ButtonViewInteractionBase buttonViewInteraction)
		{
			this.buttonViewInteraction = buttonViewInteraction;
		}

		public void SetActive(bool isActive)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(isActive);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask HoldRepeatUniTask(global::System.Threading.CancellationToken token)
		{
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(holdRepeatInterval), global::Cysharp.Threading.Tasks.DelayType.Realtime, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				while (isHolding && enableHoldRepeat && !token.IsCancellationRequested)
				{
					OnHoldRepeatEvent?.Invoke();
					await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(holdRepeatInterval), global::Cysharp.Threading.Tasks.DelayType.Realtime, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			finally
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = holdRepeatCts;
				if (cancellationTokenSource == null)
				{
					holdRepeatCts = null;
				}
				else
				{
					cancellationTokenSource.Dispose();
					holdRepeatCts = null;
				}
			}
		}
	}
}
