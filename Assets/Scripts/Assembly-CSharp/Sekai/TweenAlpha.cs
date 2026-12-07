using System;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class TweenAlpha : TweenBase
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float from = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float to = 1f;

		private float current;

		public float From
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

		public float To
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
			case PlayComponentType.CanvasGroup:
				tweenTarget = new TweenTargetCanvasAlpha();
				break;
			case PlayComponentType.Normal:
				tweenTarget = new TweenTargetColorNormal();
				break;
			}
			tweenTarget.Initialize(gameObject);
		}

		public override void PlayCore(PlayDirection playDirection)
		{
			ITweenTargetComponent tweenTargetComponent = tweenTarget;
			float num = from;
			float num2 = to;
			float num3 = to;
			float num4 = from;
			direction = playDirection;
			current = ((playDirection != PlayDirection.Forward) ? num2 : num);
			float alpha;
			if (tweenTargetComponent != null)
			{
				alpha = ((playDirection != PlayDirection.Forward) ? num2 : num);
			}
			else
			{
				SetupTarget();
				tweenTargetComponent = tweenTarget;
				alpha = current;
			}
			tweenTargetComponent.Alpha = alpha;
			tweener = global::DG.Tweening.DOTween.To(() => current, (float a) =>
			{
				ITweenTargetComponent tweenTargetComponent2 = tweenTarget;
				current = a;
				float alpha2 = tweenTargetComponent2.Alpha;
				tweenTarget.Alpha = current;
			}, (playDirection != PlayDirection.Forward) ? num4 : num3, duration);
			SetTweenOptionCommon();
		}

		protected override void ToTween(float normalizeTime)
		{
			KillTween();
			float num = curve.Evaluate((direction != PlayDirection.Forward) ? (1f - normalizeTime) : normalizeTime);
			global::UnityEngine.Color color = tweenTarget.Color;
			ITweenTargetComponent tweenTargetComponent = tweenTarget;
			float num2 = from;
			float num3 = to;
			global::UnityEngine.Color color2 = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b
			};
			float num8;
			if (!(num < 0f))
			{
				float num4 = 1f;
				float num5 = num;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = 0f;
			}
			color2.a = num2 + num8 * (num3 - num2);
			tweenTargetComponent.Color = color2;
		}

		protected override void OnReference()
		{
			global::UnityEngine.Color color = tweenTarget.Color;
			global::UnityEngine.Color color2 = reference.TweenTarget.Color;
			tweenTarget.Color = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b,
				a = color2.a
			};
		}
	}
}
