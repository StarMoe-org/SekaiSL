using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.CustomPlugins
{
	public class PureQuaternionPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions>
	{
		private static PureQuaternionPlugin _plug;

		public static PureQuaternionPlugin Plug()
		{
			PureQuaternionPlugin plug = _plug;
			if (plug == null)
			{
				_plug = new PureQuaternionPlugin();
				plug = _plug;
			}
			return plug;
		}

		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Quaternion> getter = t.getter;
			float num = t.endValue.x;
			float num2 = t.endValue.y;
			float num3 = t.endValue.z;
			float num4 = t.endValue.w;
			global::UnityEngine.Quaternion quaternion = (t.endValue = getter());
			if (isRelative)
			{
				float num5 = num3 * quaternion.y + (num * quaternion.w + num4 * quaternion.x) - num2 * quaternion.z;
				float num6 = num * quaternion.z + (num2 * quaternion.w + num4 * quaternion.y) - num3 * quaternion.x;
				float num7 = num2 * quaternion.x + (num3 * quaternion.w + num4 * quaternion.z) - num * quaternion.y;
				num4 = num4 * quaternion.w - num * quaternion.x - num2 * quaternion.y - num3 * quaternion.z;
				num3 = num7;
				num2 = num6;
				num = num5;
			}
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Quaternion> setter = t.setter;
			t.startValue = new global::UnityEngine.Quaternion
			{
				x = num,
				y = num2,
				z = num3,
				w = num4
			};
			setter(new global::UnityEngine.Quaternion
			{
				x = num,
				y = num2,
				z = num3,
				w = num4
			});
		}

		public override global::UnityEngine.Quaternion ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions> t, global::UnityEngine.Quaternion value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			float x = t.endValue.x;
			float y = t.endValue.y;
			float z = t.endValue.z;
			float w = t.endValue.w;
			float x2 = t.startValue.x;
			float w2 = t.startValue.w;
			float z2 = t.startValue.z;
			float y2 = t.startValue.y;
			t.endValue = new global::UnityEngine.Quaternion
			{
				x = y * z2 + (w * x2 + x * w2) - z * y2,
				y = z * x2 + (w * y2 + y * w2) - x * z2,
				z = x * y2 + (w * z2 + z * w2) - y * x2,
				w = w * w2 - x * x2 - y * y2 - z * z2
			};
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Quaternion, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			global::UnityEngine.Quaternion startValue = t.startValue;
			global::UnityEngine.Quaternion endValue = t.endValue;
			t.changeValue = new global::UnityEngine.Quaternion
			{
				x = endValue.x - startValue.x,
				y = endValue.y - startValue.y,
				z = endValue.z - startValue.z,
				w = endValue.w - startValue.w
			};
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, global::UnityEngine.Quaternion changeValue)
		{
			global::UnityEngine.Vector3 vector = changeValue.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			return (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.NoOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.Quaternion> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Quaternion> setter, float elapsed, global::UnityEngine.Quaternion startValue, global::UnityEngine.Quaternion changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			float num = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			setter(new global::UnityEngine.Quaternion
			{
				x = startValue.x + changeValue.x * num,
				y = startValue.y + changeValue.y * num,
				z = startValue.z + changeValue.z * num,
				w = startValue.w + changeValue.w * num
			});
		}
	}
}
