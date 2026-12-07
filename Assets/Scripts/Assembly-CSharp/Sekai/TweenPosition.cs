using System;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class TweenPosition : TweenBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 from;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 to;

		public global::UnityEngine.Vector3 From
		{
			get
			{
				return from;
			}
			set
			{
				from = value;
			}
		}

		public global::UnityEngine.Vector3 To
		{
			get
			{
				return to;
			}
			set
			{
				to = value;
			}
		}

		public override void PlayCore(PlayDirection playDirection)
		{
			float x;
			float y;
			float z;
			float x2;
			float y2;
			float z2;
			if (playDirection != PlayDirection.Forward)
			{
				x = to.x;
				y = to.y;
				z = to.z;
				x2 = from.x;
				y2 = from.y;
				z2 = from.z;
			}
			else
			{
				x = from.x;
				y = from.y;
				z = from.z;
				x2 = to.x;
				y2 = to.y;
				z2 = to.z;
			}
			ITweenTargetComponent tweenTargetComponent = tweenTarget;
			direction = playDirection;
			if (tweenTargetComponent == null)
			{
				SetupTarget();
				tweenTargetComponent = tweenTarget;
			}
			tweenTargetComponent.LocalPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			tweener = global::DG.Tweening.DOTween.To(() => tweenTarget.LocalPosition, (global::UnityEngine.Vector3 localPos) =>
			{
				tweenTarget.LocalPosition = localPos;
			}, new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			}, duration);
			SetTweenOptionCommon();
		}

		protected override void ToTween(float normalizeTime)
		{
			KillTween();
			float num = curve.Evaluate((direction != PlayDirection.Forward) ? (1f - normalizeTime) : normalizeTime);
			global::UnityEngine.Vector3 localPosition = tweenTarget.LocalPosition;
			ITweenTargetComponent tweenTargetComponent = tweenTarget;
			if (tweenTargetComponent == null)
			{
				throw new global::System.NullReferenceException();
			}
			float x = from.x;
			float y = from.y;
			float z = from.z;
			float z2 = to.z;
			float x2 = to.x;
			float y2 = to.y;
			global::UnityEngine.Vector3 localPosition2 = default;
			float num2 = x2 - x;
			float num7;
			if (!(num < 0f))
			{
				float num3 = 1f;
				float num4 = num;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				num7 = 0f;
			}
			localPosition2.x = x + num2 * num7;
			float num8 = y2 - y;
			float num13;
			if (!(num < 0f))
			{
				float num9 = 1f;
				float num10 = num;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
			}
			else
			{
				num13 = 0f;
			}
			localPosition2.y = y + num8 * num13;
			float num18;
			if (!(num < 0f))
			{
				float num14 = 1f;
				float num15 = num;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
			}
			else
			{
				num18 = 0f;
			}
			localPosition2.z = z + num18 * (z2 - z);
			tweenTargetComponent.LocalPosition = localPosition2;
		}

		protected override void OnReference()
		{
			ITweenTargetComponent tweenTargetComponent = reference.TweenTarget;
			tweenTarget.LocalPosition = tweenTargetComponent.LocalPosition;
		}
	}
}
