using System;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

namespace Sekai
{
	public class TweenColor : TweenBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color from = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color to = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public global::UnityEngine.Color From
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

		public global::UnityEngine.Color To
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

		public override void SetupTarget()
		{
			switch (componentType)
			{
			case PlayComponentType.UnityUI:
				tweenTarget = new TweenTargetColorUnityUI();
				break;
			case PlayComponentType.Normal:
				tweenTarget = new TweenTargetColorNormal();
				break;
			}
			tweenTarget.Initialize(gameObject);
		}

		public override void PlayCore(PlayDirection playDirection)
		{
			float r;
			float g;
			float b;
			float a;
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Color> getter;
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Color> setter;
			float num;
			if (playDirection != PlayDirection.Forward)
			{
				ITweenTargetComponent tweenTargetComponent = tweenTarget;
				global::UnityEngine.Color color = to;
				r = from.r;
				g = from.g;
				b = from.b;
				a = from.a;
				tweenTargetComponent.Color = color;
				getter = () => tweenTarget.Color;
				setter = (global::UnityEngine.Color color3) =>
				{
					tweenTarget.Color = color3;
				};
				num = duration;
			}
			else
			{
				ITweenTargetComponent tweenTargetComponent2 = tweenTarget;
				global::UnityEngine.Color color2 = from;
				r = to.r;
				g = to.g;
				b = to.b;
				a = to.a;
				tweenTargetComponent2.Color = color2;
				getter = () => tweenTarget.Color;
				setter = (global::UnityEngine.Color color3) =>
				{
					tweenTarget.Color = color3;
				};
				num = duration;
			}
			tweener = global::DG.Tweening.DOTween.To(getter, setter, new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			}, num);
			SetTweenOptionCommon();
		}

		protected override void ToTween(float normalizeTime)
		{
			KillTween();
			float num = curve.Evaluate((direction != PlayDirection.Forward) ? (1f - normalizeTime) : normalizeTime);
			global::UnityEngine.Color color = tweenTarget.Color;
			ITweenTargetComponent tweenTargetComponent = tweenTarget;
			global::UnityEngine.Color color2 = from;
			global::UnityEngine.Color color3 = to;
			global::UnityEngine.Color color4 = default;
			float r = color2.r;
			float num2 = color3.r - color2.r;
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
			color4.r = r + num2 * num7;
			float g = color2.g;
			float num8 = color3.g - color2.g;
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
			color4.g = g + num8 * num13;
			float b = color2.b;
			float num14 = color3.b - color2.b;
			float num19;
			if (!(num < 0f))
			{
				float num15 = 1f;
				float num16 = num;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
			}
			else
			{
				num19 = 0f;
			}
			color4.b = b + num14 * num19;
			float a = color2.a;
			float num20 = color3.a - color2.a;
			float num25;
			if (!(num < 0f))
			{
				float num21 = 1f;
				float num22 = num;
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
			}
			else
			{
				num25 = 0f;
			}
			color4.a = a + num20 * num25;
			tweenTargetComponent.Color = color4;
		}

		protected override void OnReference()
		{
			ITweenTargetComponent tweenTargetComponent = reference.TweenTarget;
			tweenTarget.Color = tweenTargetComponent.Color;
		}
	}
}
