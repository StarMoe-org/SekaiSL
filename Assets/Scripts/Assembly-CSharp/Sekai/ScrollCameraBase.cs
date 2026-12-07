using System.Collections.Generic;
using Beebyte.Obfuscator;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public class ScrollCameraBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.BoxCollider2D screenCollider;

		protected global::UnityEngine.Camera viewCamera;

		protected internal float calcOrthoSize;

		protected global::UnityEngine.Vector3 calcPosition;

		protected global::UnityEngine.Vector3 viewPosition;

		protected global::UnityEngine.Vector2 calcVector;

		protected EventSystemGestureListener gestureListener;

		protected global::UnityEngine.Vector2 backgroundSize;

		protected global::UnityEngine.Vector2 maxScrollSize;

		protected global::UnityEngine.Vector2 minScrollSize;

		protected float baseOrthoSize;

		protected float orthoSizeMin;

		protected internal float orthoSizeMax;

		protected global::UnityEngine.Vector2 scaleOrthoSizeRev;

		protected global::UnityEngine.EventSystems.Physics2DRaycaster p2dRaycaster;

		public global::UnityEngine.BoxCollider2D ScreenCollider => screenCollider;

		public global::UnityEngine.Camera ViewCamera => viewCamera;

		public bool EnabledScroll
		{
			get
			{
				return gestureListener.enabled;
			}
			set
			{
				gestureListener.enabled = value;
			}
		}

		public bool EnabledInputEvent
		{
			get
			{
				return p2dRaycaster.enabled;
			}
			set
			{
				p2dRaycaster.enabled = value;
			}
		}

		public global::UnityEngine.Vector3 Position => calcPosition;

		public float OrthoSize => calcOrthoSize;

		protected virtual void Awake()
		{
			viewCamera = GetComponent<global::UnityEngine.Camera>();
			gestureListener = GetComponent<EventSystemGestureListener>();
			p2dRaycaster = GetComponent<global::UnityEngine.EventSystems.Physics2DRaycaster>();
			Initialize();
		}

		public virtual void Initialize()
		{
			global::UnityEngine.Vector2 vector = backgroundSize;
			calcPosition.z = 0f;
			calcOrthoSize = 1f;
			calcPosition.x = vector.x * 0.5f;
			calcPosition.y = vector.y * 0.5f;
			global::UnityEngine.Vector2 scrollLimitMax = backgroundSize;
			calcVector = global::UnityEngine.Vector2.zero;
			SetupScrollAreaSize(global::UnityEngine.Vector2.zero, scrollLimitMax);
		}

		public void AddGestureHandlers(global::System.Collections.Generic.List<global::Sekai.EventSystemGestureHandler> handlers)
		{
			if (handlers == null)
			{
				return;
			}
			foreach (EventSystemGestureHandler handler in handlers)
			{
				gestureListener.AddGestureHandler(handler);
			}
		}

		public void AddGestureHandler(EventSystemGestureHandler handler)
		{
			gestureListener.AddGestureHandler(handler);
		}

		public void SetPosition(global::UnityEngine.Vector3 position)
		{
			calcPosition = position;
			ClampPosition();
			float x = calcPosition.x;
			float y = calcPosition.y;
			global::UnityEngine.Camera camera = viewCamera;
			viewPosition.x = x;
			viewPosition.y = -y;
			camera.transform.localPosition = viewPosition;
		}

		public void SetPosition(global::UnityEngine.Vector3 position, float size)
		{
			calcOrthoSize = size;
			SetPosition(position);
		}

		public void SetSize(float size)
		{
			calcOrthoSize = size;
		}

		public void SetSizeWithAdjust(float size)
		{
			calcOrthoSize = size;
			AdjustPinchScale();
		}

		protected void SetupScrollAreaSize(global::UnityEngine.Vector2 scrollLimitMin, global::UnityEngine.Vector2 scrollLimitMax)
		{
			ScreenManager instance = ScreenManager.Instance;
			float x = instance.ContentSize.x;
			global::UnityEngine.Vector2 contentSize = instance.ContentSize;
			float y = instance.ContentSize.y;
			float num = orthoSizeMin;
			float num2 = orthoSizeMax;
			maxScrollSize = new global::UnityEngine.Vector2
			{
				x = scrollLimitMax.x - x * 0.5f,
				y = scrollLimitMax.y - y * 0.5f
			};
			minScrollSize = new global::UnityEngine.Vector2
			{
				x = scrollLimitMin.x + x * 0.5f,
				y = scrollLimitMin.y + y * 0.5f
			};
			scaleOrthoSizeRev = new global::UnityEngine.Vector2
			{
				x = y * 0.5f,
				y = y * 0.5f * (y / x)
			};
			float num3 = CalcScrollLimitOrthoSize();
			global::UnityEngine.BoxCollider2D boxCollider2D = screenCollider;
			orthoSizeMax = ((num2 < num) ? num : ((!(num2 > num3)) ? num2 : num3));
			boxCollider2D.size = contentSize;
			global::UnityEngine.BoxCollider2D boxCollider2D2 = screenCollider;
			global::UnityEngine.Vector2 size = boxCollider2D2.size;
			float num4 = orthoSizeMax;
			boxCollider2D2.size = new global::UnityEngine.Vector2
			{
				x = size.x * (num4 * 1.1f),
				y = size.y * (num4 * 1.1f)
			};
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnPinchScale(PointerGestureData gestureData)
		{
			float normalizeDeltaScale = gestureData.NormalizeDeltaScale;
			float num = calcOrthoSize;
			float num2 = orthoSizeMin;
			float num3 = orthoSizeMax;
			calcOrthoSize = ((num - (normalizeDeltaScale + normalizeDeltaScale) < num2) ? num2 : ((!(num - (normalizeDeltaScale + normalizeDeltaScale) > num3)) ? (num - (normalizeDeltaScale + normalizeDeltaScale)) : num3));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnDrag(PointerGestureData gestureData)
		{
			if (gestureData.PointerCount == 1)
			{
				global::UnityEngine.Vector2[] dragDelta = gestureData.DragDelta;
				float x = dragDelta[0].x;
				float num = calcOrthoSize;
				calcVector.x = num * -x;
				float y = dragDelta[0].y;
				calcVector.y = num * y;
			}
		}

		protected void UpdateViewPosition()
		{
			float x = calcPosition.x;
			float y = calcPosition.y;
			viewPosition.x = x;
			viewPosition.y = -y;
		}

		protected virtual void Update()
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
			ClampPosition();
			float x2 = calcPosition.x;
			float y2 = calcPosition.y;
			viewPosition.x = x2;
			viewPosition.y = -y2;
		}

		protected virtual void LateUpdate()
		{
			viewCamera.transform.localPosition = viewPosition;
			viewCamera.orthographicSize = calcOrthoSize;
		}

		protected void CalcScrollLimitArea(float orthoSize, ref global::UnityEngine.Vector2 scrollMin, ref global::UnityEngine.Vector2 scrollMax)
		{
			float aspect = viewCamera.aspect;
			float num = baseOrthoSize;
			global::UnityEngine.Vector2 vector = scaleOrthoSizeRev;
			global::UnityEngine.Vector2 vector2 = minScrollSize;
			scrollMin = new global::UnityEngine.Vector2
			{
				x = vector2.x - vector.x * (aspect * (num - orthoSize)),
				y = vector2.y - vector.y * (aspect * (num - orthoSize))
			};
			global::UnityEngine.Vector2 vector3 = maxScrollSize;
			scrollMax = new global::UnityEngine.Vector2
			{
				x = vector.x * (aspect * (num - orthoSize)) + vector3.x,
				y = vector.y * (aspect * (num - orthoSize)) + vector3.y
			};
		}

		protected float CalcScrollLimitOrthoSize()
		{
			float aspect = viewCamera.aspect;
			global::UnityEngine.Vector2 vector = maxScrollSize;
			global::UnityEngine.Vector2 vector2 = minScrollSize;
			global::UnityEngine.Vector2 vector3 = scaleOrthoSizeRev;
			return baseOrthoSize + ((!((vector.x - vector2.x) * 0.5f / vector3.x / aspect < (vector.y - vector2.y) * 0.5f / vector3.y / aspect)) ? ((vector.y - vector2.y) * 0.5f / vector3.y / aspect) : ((vector.x - vector2.x) * 0.5f / vector3.x / aspect));
		}

		protected void ClampPosition()
		{
			global::UnityEngine.Vector2 scrollMin = global::UnityEngine.Vector2.zero;
			float orthoSize = calcOrthoSize;
			global::UnityEngine.Vector2 scrollMax = scrollMin;
			CalcScrollLimitArea(orthoSize, ref scrollMin, ref scrollMax);
			float x = calcPosition.x;
			float y = calcPosition.y;
			calcPosition.x = ((x < scrollMin.x) ? scrollMin.x : ((!(x > scrollMax.x)) ? x : scrollMax.x));
			calcPosition.y = ((y < scrollMin.y) ? scrollMin.y : ((!(y > scrollMax.y)) ? y : scrollMax.y));
		}

		protected global::UnityEngine.Vector3 ClampPosition(global::UnityEngine.Vector3 pos, float pinch)
		{
			global::UnityEngine.Vector2 scrollMin = global::UnityEngine.Vector2.zero;
			global::UnityEngine.Vector2 scrollMax = scrollMin;
			CalcScrollLimitArea(pinch, ref scrollMin, ref scrollMax);
			return new global::UnityEngine.Vector3
			{
				x = ((pos.x < scrollMin.x) ? scrollMin.x : ((!(pos.x > scrollMax.x)) ? pos.x : scrollMax.x)),
				y = ((pos.y < scrollMin.y) ? scrollMin.y : ((!(pos.y > scrollMax.y)) ? pos.y : scrollMax.y)),
				z = pos.z
			};
		}

		protected void AdjustPinchScale()
		{
			global::UnityEngine.Vector2 scrollMin = global::UnityEngine.Vector2.zero;
			float orthoSize = calcOrthoSize;
			global::UnityEngine.Vector2 scrollMax = scrollMin;
			float num;
			while (true)
			{
				CalcScrollLimitArea(orthoSize, ref scrollMin, ref scrollMax);
				if (!(scrollMin.x >= scrollMax.x) && !(scrollMin.y >= scrollMax.y))
				{
					num = calcOrthoSize;
					break;
				}
				float num2 = calcOrthoSize;
				calcOrthoSize = num2 + -0.01f;
				if (!(num2 + -0.01f <= 1f))
				{
					orthoSize = num2 + -0.01f;
					continue;
				}
				num = num2 + -0.01f;
				break;
			}
			float num3 = orthoSizeMin;
			float num4 = orthoSizeMax;
			calcOrthoSize = ((num < num3) ? num3 : ((!(num > num4)) ? num : num4));
		}

		public ScrollCameraBase()
		{
			backgroundSize.x = 3500f;
			backgroundSize.y = 2635f;
			maxScrollSize.x = 3500f;
			maxScrollSize.y = 2635f;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			orthoSizeMax = 1.5f;
			minScrollSize = zero;
			baseOrthoSize = 1f;
			orthoSizeMin = 0.85f;
			scaleOrthoSizeRev = global::UnityEngine.Vector2.zero;
		}
	}
}
