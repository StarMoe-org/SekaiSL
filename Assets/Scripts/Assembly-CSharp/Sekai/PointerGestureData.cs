using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public class PointerGestureData
	{
		private const float FLICK_THRESHOLD = 32f;

		public global::UnityEngine.Vector2[] DragDelta { get; set; }

		public float NormalizeDeltaScale { get; set; }

		public float DeltaScale { get; set; }

		public float Distance { get; set; }

		public float PrevDistance { get; set; }

		public global::UnityEngine.Vector2[] ScreenPosition { get; set; }

		public int PointerCount { get; set; }

		public int PrevPointerCount { get; set; }

		public global::UnityEngine.Vector2 FlickVector { get; set; }

		private bool IsFlickHorizontal => global::System.Math.Abs(FlickVector.x) > 32f;

		public bool IsFlickRight
		{
			get
			{
				if (IsFlickHorizontal)
				{
					return FlickVector.x > 0f;
				}
				return false;
			}
		}

		public bool IsFlickLeft
		{
			get
			{
				if (IsFlickHorizontal)
				{
					return FlickVector.x < 0f;
				}
				return false;
			}
		}

		private bool IsFlickVertical => global::System.Math.Abs(FlickVector.y) > 32f;

		public bool IsFlickTop
		{
			get
			{
				if (IsFlickVertical)
				{
					return FlickVector.y > 0f;
				}
				return false;
			}
		}

		public bool IsFlickBottom
		{
			get
			{
				if (IsFlickVertical)
				{
					return FlickVector.y < 0f;
				}
				return false;
			}
		}

		public global::UnityEngine.EventSystems.PointerEventData PointerEventData { get; set; }

		public PointerGestureData()
		{
			ScreenPosition = new global::UnityEngine.Vector2[2];
			ScreenPosition[0] = global::UnityEngine.Vector2.zero;
			ScreenPosition[1] = global::UnityEngine.Vector2.zero;
			DragDelta = new global::UnityEngine.Vector2[2];
			DragDelta[0] = global::UnityEngine.Vector2.zero;
			DragDelta[1] = global::UnityEngine.Vector2.zero;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			PointerEventData = null;
			Distance = 0f;
			PrevDistance = 0f;
			PointerCount = 0;
			PrevPointerCount = 0;
			FlickVector = zero;
		}
	}
}
