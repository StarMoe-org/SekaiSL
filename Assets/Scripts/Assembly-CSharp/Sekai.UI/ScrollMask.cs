using System;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class ScrollMask : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RectMask2D mask;

		[global::UnityEngine.SerializeField]
		private float maskThreshold;

		public global::UnityEngine.Vector2 MaskSoftness
		{
			get
			{
				global::UnityEngine.UI.RectMask2D rectMask2D = mask;
				int x = rectMask2D.softness.x;
				int y = rectMask2D.softness.y;
				return new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
		}

		public void SetMaskVertical(global::UnityEngine.Vector2 leftBottomViewportPos, global::UnityEngine.Vector2 rightTopViewportPos, global::UnityEngine.Vector2 leftBottomContentPos, global::UnityEngine.Vector2 rightTopContentPos)
		{
			int y = mask.softness.y;
			float num = global::System.Math.Min(global::System.Math.Abs(rightTopViewportPos.y - rightTopContentPos.y), maskThreshold);
			float num2 = maskThreshold;
			float num3 = global::System.Math.Min(global::System.Math.Abs(leftBottomContentPos.y - leftBottomViewportPos.y), num2);
			global::UnityEngine.UI.RectMask2D rectMask2D = mask;
			float num4 = maskThreshold;
			rectMask2D.padding = new global::UnityEngine.Vector4
			{
				y = (float)y * 0.5f * (num3 / num4) - (float)y * 0.5f,
				w = (float)y * 0.5f * (num / num2) - (float)y * 0.5f
			};
		}

		public void SetMaskHorizontal(global::UnityEngine.Vector2 leftBottomViewportPos, global::UnityEngine.Vector2 rightTopViewportPos, global::UnityEngine.Vector2 leftBottomContentPos, global::UnityEngine.Vector2 rightTopContentPos)
		{
			int x = mask.softness.x;
			float num = global::System.Math.Min(global::System.Math.Abs(leftBottomContentPos.x - leftBottomViewportPos.x), maskThreshold);
			float num2 = maskThreshold;
			float num3 = global::System.Math.Min(global::System.Math.Abs(rightTopViewportPos.x - rightTopContentPos.x), num2);
			global::UnityEngine.UI.RectMask2D rectMask2D = mask;
			float num4 = maskThreshold;
			rectMask2D.padding = new global::UnityEngine.Vector4
			{
				x = (float)x * 0.5f * (num / num2) - (float)x * 0.5f,
				z = (float)x * 0.5f * (num3 / num4) - (float)x * 0.5f
			};
		}

		public void SetMaskEnabled(bool maskEnabled)
		{
			mask.enabled = maskEnabled;
		}

		public void ResetMaskPadding(bool isVertical)
		{
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			if (isVertical)
			{
				SetMaskVertical(zero, zero, zero, zero);
			}
			else
			{
				SetMaskHorizontal(zero, zero, zero, zero);
			}
		}
	}
}
