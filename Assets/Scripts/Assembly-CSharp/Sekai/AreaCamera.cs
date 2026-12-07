using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class AreaCamera : ScrollCameraBase
	{
		public enum ScrollMode
		{
			Free,
			FocusTarget
		}

		public class FocusElement
		{
			public global::UnityEngine.Vector3 TargetPosition { get; set; }

			public float TargetPinch { get; set; }

			public float Delay { get; set; }

			public float Duration { get; set; }

			public global::System.Action OnFinish { get; set; }

			public FocusElement(global::UnityEngine.Vector3 targetPosition, float targetPinch, float delay, float duration, global::System.Action onFinish)
			{
				OnFinish = onFinish;
				TargetPosition = targetPosition;
				TargetPinch = targetPinch;
				Delay = delay;
				Duration = duration;
			}
		}

		public class BehaviourContainer
		{
			public global::System.Action<global::Sekai.PointerGestureData> PinchScale { get; set; }

			public global::System.Action<global::Sekai.PointerGestureData> Drag { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform targetTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform backupTransform;

		private float beforePinch;

		private float backupPinch;

		private global::UnityEngine.Vector3 beforeCalcPosition = global::UnityEngine.Vector3.zero;

		private global::UnityEngine.Vector3 backupCalcPosition = global::UnityEngine.Vector3.zero;

		private ScrollMode scrollMode;

		private global::System.Collections.Generic.Queue<global::Sekai.AreaCamera.FocusElement> forcusElementQueue;

		private FocusElement currentFocus;

		private global::DG.Tweening.Tweener focusTweener;

		private AreaViewType areaViewType;

		private global::System.Collections.Generic.Dictionary<global::Sekai.AreaViewType, global::Sekai.AreaCamera.BehaviourContainer> behaviourMap;

		public int FocusQueueCount => forcusElementQueue.Count;

		public ScrollMode CurrentScrollMode => scrollMode;

		protected override void Awake()
		{
			base.Awake();
			behaviourMap = new global::System.Collections.Generic.Dictionary<global::Sekai.AreaViewType, global::Sekai.AreaCamera.BehaviourContainer>();
			global::System.Collections.Generic.Dictionary<global::Sekai.AreaViewType, global::Sekai.AreaCamera.BehaviourContainer> dictionary = behaviourMap;
			BehaviourContainer behaviourContainer = new BehaviourContainer();
			behaviourContainer.Drag = DragQuarterView;
			behaviourContainer.PinchScale = PinchScaleQuarterView;
			dictionary.Add(AreaViewType.quarter_view, behaviourContainer);
			global::System.Collections.Generic.Dictionary<global::Sekai.AreaViewType, global::Sekai.AreaCamera.BehaviourContainer> dictionary2 = behaviourMap;
			BehaviourContainer behaviourContainer2 = new BehaviourContainer();
			behaviourContainer2.Drag = DragSideView;
			behaviourContainer2.PinchScale = PinchScaleSideView;
			dictionary2.Add(AreaViewType.side_view, behaviourContainer2);
			areaViewType = AreaViewType.quarter_view;
			forcusElementQueue = new global::System.Collections.Generic.Queue<global::Sekai.AreaCamera.FocusElement>();
		}

		public override void Initialize()
		{
			base.Initialize();
		}

		public void Setup(AreaViewType viewType, global::UnityEngine.Vector3 defaultPosition, global::UnityEngine.Vector2 scrollLimitMin, global::UnityEngine.Vector2 scrollLimitMax)
		{
			float num = baseOrthoSize;
			areaViewType = viewType;
			scrollMode = ScrollMode.Free;
			calcOrthoSize = num;
			calcVector = global::UnityEngine.Vector2.zero;
			switch (viewType)
			{
			case AreaViewType.side_view:
			{
				float num2 = 1.15f;
				orthoSizeMin = 0.85f;
				orthoSizeMax = num2;
				break;
			}
			case AreaViewType.quarter_view:
			{
				float num2 = 1.5f;
				orthoSizeMin = 0.85f;
				orthoSizeMax = num2;
				break;
			}
			}
			SetupScrollAreaSize(scrollLimitMin, scrollLimitMax);
			gestureListener.ClearGestureHandler();
			global::UnityEngine.BoxCollider2D boxCollider2D = screenCollider;
			gestureListener.AddGestureHandler(boxCollider2D.GetComponent<EventSystemGestureHandler>());
			SetPosition(defaultPosition);
			AdjustPinchScale();
		}

		public void BackupPosition()
		{
			global::UnityEngine.Vector3 vector = calcPosition;
			float num = calcOrthoSize;
			global::UnityEngine.Transform transform = backupTransform;
			backupCalcPosition = vector;
			backupPinch = num;
			float y = backupCalcPosition.y;
			float z = backupCalcPosition.z;
			float x = backupCalcPosition.x;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = -y,
				z = z
			};
		}

		public void RestorePosition()
		{
			global::UnityEngine.Vector3 vector = backupCalcPosition;
			float num = backupPinch;
			calcPosition = vector;
			calcOrthoSize = num;
			ClampPosition();
			UpdateViewPosition();
			LateUpdate();
		}

		public void FreeScroll()
		{
			currentFocus = null;
			forcusElementQueue.Clear();
			scrollMode = ScrollMode.Free;
			EnabledScroll = true;
		}

		public void FocusTarget(global::UnityEngine.Vector3 worldPosition, float pinch, float delay, float duration, global::System.Action onFinish)
		{
			global::UnityEngine.Camera camera = viewCamera;
			calcVector = global::UnityEngine.Vector2.zero;
			float x = scaleOrthoSizeRev.x;
			float x2 = maxScrollSize.x;
			float y = maxScrollSize.y;
			float x3 = minScrollSize.x;
			float y2 = minScrollSize.y;
			float aspect = camera.aspect;
			global::UnityEngine.Camera camera2 = viewCamera;
			float num = baseOrthoSize;
			float y3 = scaleOrthoSizeRev.y;
			float aspect2 = camera2.aspect;
			float num2 = baseOrthoSize;
			scrollMode = ScrollMode.FocusTarget;
			FocusElement item = new FocusElement(worldPosition, (pinch < ((!(num + (x2 - x3) / x / aspect < (y - y2) / y3 / aspect2 + num2)) ? ((y - y2) / y3 / aspect2 + num2) : (num + (x2 - x3) / x / aspect))) ? pinch : ((!(num + (x2 - x3) / x / aspect < (y - y2) / y3 / aspect2 + num2)) ? ((y - y2) / y3 / aspect2 + num2) : (num + (x2 - x3) / x / aspect)), delay, duration, onFinish);
			forcusElementQueue.Enqueue(item);
			StartNextFocus();
		}

		public void FocusBackup(float delay, float duration, global::System.Action onFinish)
		{
			global::UnityEngine.Transform transform = backupTransform;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			scrollMode = ScrollMode.FocusTarget;
			calcVector = zero;
			FocusElement item = new FocusElement(transform.position, backupPinch, delay, duration, onFinish);
			forcusElementQueue.Enqueue(item);
			StartNextFocus();
		}

		public void ForceStopFocus()
		{
			if (currentFocus != null)
			{
				focusTweener?.Kill();
				OnFinishFocusTween();
			}
		}

		private void StartNextFocus()
		{
			if (currentFocus != null)
			{
				return;
			}
			currentFocus = forcusElementQueue.Dequeue();
			FocusElement focusElement = currentFocus;
			targetTransform.position = focusElement.TargetPosition;
			global::UnityEngine.Vector3 localPosition = targetTransform.localPosition;
			global::UnityEngine.Vector3 targetPosision = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = -localPosition.y
			};
			if (areaViewType == AreaViewType.side_view)
			{
				float y = calcPosition.y;
				targetPosision.y = y;
			}
			global::UnityEngine.Vector3 vector = calcPosition;
			float num = calcOrthoSize;
			FocusElement focusElement2 = currentFocus;
			beforeCalcPosition = vector;
			beforePinch = num;
			float targetPinch = focusElement2.TargetPinch;
			global::UnityEngine.Vector3 pos = targetPosision;
			float targetPinch2 = targetPinch;
			targetPosision = ClampPosition(pos, targetPinch);
			focusTweener?.Kill();
			float timeK = 0f;
			focusTweener = global::DG.Tweening.DOTween.To(() => timeK, (float k) =>
			{
				AreaCamera areaCamera = this;
				timeK = k;
				float x = areaCamera.beforeCalcPosition.x;
				float y2 = areaCamera.beforeCalcPosition.y;
				float x2 = targetPosision.x;
				float y3 = targetPosision.y;
				ref global::UnityEngine.Vector3 reference = ref areaCamera.calcPosition;
				float num2 = x2 - x;
				float num6;
				if (!(k < 0f))
				{
					float num3 = 1f;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(k);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num6 = ((k == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(k < num3)) ? num3 : k))))));
				}
				else
				{
					num6 = 0f;
				}
				reference.x = x + num2 * num6;
				ref global::UnityEngine.Vector3 reference2 = ref areaCamera.calcPosition;
				float num7 = y3 - y2;
				float num11;
				if (!(k < 0f))
				{
					float num8 = 1f;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(k);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num11 = ((k == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(k < num8)) ? num8 : k))))));
				}
				else
				{
					num11 = 0f;
				}
				reference2.y = y2 + num7 * num11;
				float num12 = areaCamera.beforePinch;
				float num13 = targetPinch2;
				float num17;
				if (!(k < 0f))
				{
					float num14 = 1f;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(k);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					num17 = ((k == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(k < num14)) ? num14 : k))))));
				}
				else
				{
					num17 = 0f;
				}
				areaCamera.calcOrthoSize = num12 + num17 * (num13 - num12);
			}, 1f, currentFocus.Duration);
			global::DG.Tweening.Tweener tweener = global::DG.Tweening.TweenSettingsExtensions.SetDelay(delay: currentFocus.Delay, t: focusTweener);
			global::DG.Tweening.Tweener tweener2 = focusTweener.SetEase(global::DG.Tweening.Ease.InOutCubic);
			focusTweener.OnComplete(OnFinishFocusTween);
		}

		private void OnFinishFocusTween()
		{
			FinishFocus();
			if (FocusQueueCount >= 1)
			{
				StartNextFocus();
			}
		}

		private void FinishFocus()
		{
			global::CP.SystemUtility.SafeCallback(currentFocus.OnFinish);
			currentFocus = null;
		}

		private void DragSideView(PointerGestureData gestureData)
		{
			float x = gestureData.DragDelta[0].x;
			float num = calcOrthoSize;
			calcVector.x = num * -x;
		}

		private void PinchScaleSideView(PointerGestureData gestureData)
		{
			float normalizeDeltaScale = gestureData.NormalizeDeltaScale;
			float num = calcOrthoSize;
			float num2 = orthoSizeMin;
			float num3 = orthoSizeMax;
			calcOrthoSize = ((num - (normalizeDeltaScale + normalizeDeltaScale) < num2) ? num2 : ((!(num - (normalizeDeltaScale + normalizeDeltaScale) > num3)) ? (num - (normalizeDeltaScale + normalizeDeltaScale)) : num3));
		}

		private void DragQuarterView(PointerGestureData gestureData)
		{
			global::UnityEngine.Vector2[] dragDelta = gestureData.DragDelta;
			float x = dragDelta[0].x;
			float num = calcOrthoSize;
			calcVector.x = num * -x;
			float y = dragDelta[0].y;
			calcVector.y = num * y;
		}

		private void PinchScaleQuarterView(PointerGestureData gestureData)
		{
			float normalizeDeltaScale = gestureData.NormalizeDeltaScale;
			float num = calcOrthoSize;
			float num2 = orthoSizeMin;
			float num3 = orthoSizeMax;
			calcOrthoSize = ((num - (normalizeDeltaScale + normalizeDeltaScale) < num2) ? num2 : ((!(num - (normalizeDeltaScale + normalizeDeltaScale) > num3)) ? (num - (normalizeDeltaScale + normalizeDeltaScale)) : num3));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnPinchScale(PointerGestureData gestureData)
		{
			behaviourMap[areaViewType].PinchScale(gestureData);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnDrag(PointerGestureData gestureData)
		{
			if (gestureData.PointerCount == 1)
			{
				behaviourMap[areaViewType].Drag(gestureData);
			}
		}

		protected override void Update()
		{
			if (scrollMode == ScrollMode.Free)
			{
				float x = calcPosition.x;
				float y = calcPosition.y;
				float z = calcPosition.z;
				global::UnityEngine.Vector2 vector = calcVector;
				calcPosition = new global::UnityEngine.Vector3
				{
					x = x + vector.x,
					y = y + vector.y,
					z = z + 0f
				};
				calcVector = new global::UnityEngine.Vector2
				{
					x = vector.x * 0.8f,
					y = vector.y * 0.8f
				};
			}
			ClampPosition();
			UpdateViewPosition();
		}
	}
}
