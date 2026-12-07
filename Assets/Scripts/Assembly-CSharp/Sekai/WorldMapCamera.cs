using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai
{
	public class WorldMapCamera : ScrollCameraBase
	{
		public global::System.Action OnUpdateViewCamera { get; set; }

		protected override void Awake()
		{
			base.Awake();
		}

		public override void Initialize()
		{
			base.Initialize();
		}

		public void Setup(global::UnityEngine.Vector3 defaultPosition, global::UnityEngine.Vector2 scrollLimitMin, global::UnityEngine.Vector2 scrollLimitMax)
		{
			calcOrthoSize = baseOrthoSize;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			orthoSizeMin = 0.85f;
			orthoSizeMax = 1.15f;
			calcVector = zero;
			SetupScrollAreaSize(scrollLimitMin, scrollLimitMax);
			gestureListener.ClearGestureHandler();
			global::UnityEngine.BoxCollider2D boxCollider2D = screenCollider;
			gestureListener.AddGestureHandler(boxCollider2D.GetComponent<EventSystemGestureHandler>());
			SetPosition(defaultPosition);
			AdjustPinchScale();
		}

		public void AddWorldMapContentGestures(global::System.Collections.Generic.List<global::Sekai.WorldMapAreaContainer> containers)
		{
			foreach (WorldMapAreaContainer container in containers)
			{
				gestureListener.AddGestureHandler(container.GestureHandler);
			}
		}

		protected override void Update()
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
			UpdateViewPosition();
		}

		protected override void LateUpdate()
		{
			base.LateUpdate();
			global::CP.SystemUtility.SafeCallback(OnUpdateViewCamera);
		}
	}
}
