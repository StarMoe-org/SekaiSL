using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using ReSekai.Decompiler;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class QuaternionPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Quaternion> getter = t.getter;
			if (getter == null)
			{
				throw new global::System.NullReferenceException();
			}
			float num = t.endValue.x;
			float num2 = t.endValue.y;
			global::UnityEngine.Vector3 endValue = t.endValue;
			float num3 = t.endValue.z;
			global::UnityEngine.Vector3 vector = getter().eulerAngles;
			global::UnityEngine.Vector3 endValue2 = vector;
			global::DG.Tweening.RotateMode rotateMode = t.plugOptions.rotateMode;
			t.endValue = endValue2;
			if (rotateMode != global::DG.Tweening.RotateMode.FastBeyond360)
			{
				if (rotateMode == global::DG.Tweening.RotateMode.Fast && !t.isRelative)
				{
					t.startValue = endValue;
				}
				else
				{
					global::UnityEngine.Quaternion rotation = t.getter();
					float num11;
					float num12;
					float num13;
					float num14;
					float num15;
					float num16;
					float y;
					float x;
					if (t.plugOptions.rotateMode == global::DG.Tweening.RotateMode.WorldAxisAdd)
					{
						global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Inverse(rotation);
						global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Euler(num, num2, num3);
						float num4 = rotation.z * (quaternion2.x * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) + (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) - quaternion2.z * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) + (rotation.x * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - quaternion2.x * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) - quaternion2.y * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) - quaternion2.z * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) + rotation.w * (quaternion2.z * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) + (quaternion2.x * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) - quaternion2.y * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x))) - rotation.y * (quaternion2.y * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) + (quaternion2.z * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - quaternion2.x * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z));
						float num5 = rotation.x * (quaternion2.y * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) + (quaternion2.z * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - quaternion2.x * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) + (rotation.y * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - quaternion2.x * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) - quaternion2.y * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) - quaternion2.z * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) + rotation.w * (quaternion2.x * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) + (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) - quaternion2.z * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y))) - rotation.z * (quaternion2.z * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) + (quaternion2.x * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) - quaternion2.y * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x));
						float num6 = rotation.y * (quaternion2.z * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) + (quaternion2.x * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) - quaternion2.y * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) + (rotation.z * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - quaternion2.x * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) - quaternion2.y * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) - quaternion2.z * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) + rotation.w * (quaternion2.y * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) + (quaternion2.z * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - quaternion2.x * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)));
						float num7 = rotation.x * (quaternion2.x * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) + (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) - quaternion2.z * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y));
						float num8 = quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - quaternion2.x * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) - quaternion2.y * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) - quaternion2.z * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x);
						float num9 = quaternion2.z * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) + (quaternion2.x * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) - quaternion2.y * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x);
						float num10 = quaternion2.x * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) + (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) - quaternion2.z * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y);
						num11 = quaternion2.y * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) + (quaternion2.z * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - quaternion2.x * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z);
						num12 = num10;
						num13 = num9;
						num14 = num8;
						num15 = num7;
						num16 = num6;
						y = num5;
						x = num4;
					}
					else
					{
						global::UnityEngine.Quaternion quaternion3 = global::UnityEngine.Quaternion.Euler(num, num2, num3);
						float num17 = rotation.y * quaternion3.z + (rotation.w * quaternion3.x + rotation.x * quaternion3.w) - rotation.z * quaternion3.y;
						float num18 = rotation.z * quaternion3.x + (rotation.w * quaternion3.y + rotation.y * quaternion3.w) - rotation.x * quaternion3.z;
						float num19 = rotation.x * quaternion3.y + (rotation.w * quaternion3.z + rotation.z * quaternion3.w);
						float num20 = rotation.y * quaternion3.x;
						float w = quaternion3.w;
						float x2 = quaternion3.x;
						float y2 = quaternion3.y;
						num11 = quaternion3.z;
						num12 = y2;
						num13 = x2;
						num14 = w;
						num15 = num20;
						num16 = num19;
						y = num18;
						x = num17;
					}
					global::UnityEngine.Vector3 vector2 = new global::UnityEngine.Quaternion
					{
						x = x,
						y = y,
						z = num16 - num15,
						w = rotation.w * num14 - rotation.x * num13 - rotation.y * num12 - rotation.z * num11
					}.eulerAngles;
					global::UnityEngine.Vector3 vector3 = (t.startValue = vector2);
					t.endValue = new global::UnityEngine.Vector3
					{
						x = -num,
						y = -num2,
						z = -num3
					};
					float x3 = vector3.x;
					float y3 = vector3.y;
					num3 = vector3.z;
					num2 = y3;
					num = x3;
				}
			}
			else
			{
				t.startValue = new global::UnityEngine.Vector3
				{
					x = num + endValue2.x,
					y = num2 + endValue2.y,
					z = num3 + endValue2.z
				};
				float num21 = num + endValue2.x;
				float num22 = num2 + endValue2.y;
				num3 += endValue2.z;
				num2 = num22;
				num = num21;
			}
			t.setter(global::UnityEngine.Quaternion.Euler(num, num2, num3));
		}

		public override global::UnityEngine.Vector3 ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> t, global::UnityEngine.Quaternion value)
		{
			global::UnityEngine.Vector3 vector = value.eulerAngles;
			return vector;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> t)
		{
			float x = t.endValue.x;
			float y = t.endValue.y;
			float z = t.endValue.z;
			float x2 = t.startValue.x;
			float y2 = t.startValue.y;
			float z2 = t.startValue.z;
			t.endValue = new global::UnityEngine.Vector3
			{
				x = x + x2,
				y = y + y2,
				z = z + z2
			};
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> t)
		{
			switch (t.plugOptions.rotateMode)
			{
			case global::DG.Tweening.RotateMode.Fast:
			{
				if (t.isRelative)
				{
					break;
				}
				float x2 = t.endValue.x;
				float y2 = t.endValue.y;
				float z2 = t.endValue.z;
				float num = global::ReSekai.Decompiler.NativeImports.fmodf(x2, 360f);
				float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(y2, 360f);
				float num3 = global::ReSekai.Decompiler.NativeImports.fmodf(z2, 360f);
				float x3 = t.startValue.x;
				float y3 = t.startValue.y;
				float z3 = t.startValue.z;
				float x4 = ((((!(((!(x2 > 360f)) ? x2 : num) - x3 > 0f)) ? (-(((!(x2 > 360f)) ? x2 : num) - x3)) : (((!(x2 > 360f)) ? x2 : num) - x3)) > 180f) ? ((!(((!(x2 > 360f)) ? x2 : num) - x3 > 0f)) ? (360f - ((!(((!(x2 > 360f)) ? x2 : num) - x3 > 0f)) ? (-(((!(x2 > 360f)) ? x2 : num) - x3)) : (((!(x2 > 360f)) ? x2 : num) - x3))) : (-(360f - ((!(((!(x2 > 360f)) ? x2 : num) - x3 > 0f)) ? (-(((!(x2 > 360f)) ? x2 : num) - x3)) : (((!(x2 > 360f)) ? x2 : num) - x3))))) : (((!(x2 > 360f)) ? x2 : num) - x3));
				float y4 = ((((!(((!(y2 > 360f)) ? y2 : num2) - y3 > 0f)) ? (-(((!(y2 > 360f)) ? y2 : num2) - y3)) : (((!(y2 > 360f)) ? y2 : num2) - y3)) > 180f) ? ((!(((!(y2 > 360f)) ? y2 : num2) - y3 > 0f)) ? (360f - ((!(((!(y2 > 360f)) ? y2 : num2) - y3 > 0f)) ? (-(((!(y2 > 360f)) ? y2 : num2) - y3)) : (((!(y2 > 360f)) ? y2 : num2) - y3))) : (-(360f - ((!(((!(y2 > 360f)) ? y2 : num2) - y3 > 0f)) ? (-(((!(y2 > 360f)) ? y2 : num2) - y3)) : (((!(y2 > 360f)) ? y2 : num2) - y3))))) : (((!(y2 > 360f)) ? y2 : num2) - y3));
				t.changeValue = new global::UnityEngine.Vector3
				{
					x = x4,
					y = y4,
					z = ((!(((!(((!(z2 > 360f)) ? z2 : num3) - z3 > 0f)) ? (-(((!(z2 > 360f)) ? z2 : num3) - z3)) : (((!(z2 > 360f)) ? z2 : num3) - z3)) > 180f)) ? (((!(z2 > 360f)) ? z2 : num3) - z3) : ((!(((!(z2 > 360f)) ? z2 : num3) - z3 > 0f)) ? (360f - ((!(((!(z2 > 360f)) ? z2 : num3) - z3 > 0f)) ? (-(((!(z2 > 360f)) ? z2 : num3) - z3)) : (((!(z2 > 360f)) ? z2 : num3) - z3))) : (-(360f - ((!(((!(z2 > 360f)) ? z2 : num3) - z3 > 0f)) ? (-(((!(z2 > 360f)) ? z2 : num3) - z3)) : (((!(z2 > 360f)) ? z2 : num3) - z3))))))
				};
				return;
			}
			default:
			{
				if (t.isRelative)
				{
					break;
				}
				float x = t.endValue.x;
				float y = t.endValue.y;
				t.changeValue.x = x;
				t.changeValue.y = y;
				float z = t.endValue.z;
				t.changeValue.z = z;
				return;
			}
			case global::DG.Tweening.RotateMode.FastBeyond360:
				break;
			}
			float x5 = t.endValue.x;
			float y5 = t.endValue.y;
			float z4 = t.endValue.z;
			float z5 = t.startValue.z;
			float x6 = t.startValue.x;
			float y6 = t.startValue.y;
			t.changeValue = new global::UnityEngine.Vector3
			{
				x = x5 - x6,
				y = y5 - y6,
				z = z4 - z5
			};
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.QuaternionOptions options, float unitsXSecond, global::UnityEngine.Vector3 changeValue)
		{
			return (float)global::System.Math.Sqrt(changeValue.z * changeValue.z + (changeValue.x * changeValue.x + changeValue.y * changeValue.y)) / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.QuaternionOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.Quaternion> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Quaternion> setter, float elapsed, global::UnityEngine.Vector3 startValue, global::UnityEngine.Vector3 changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			float num3;
			float num4;
			float num5;
			if (loopType == global::DG.Tweening.LoopType.Incremental)
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num = startValue.x + changeValue.x * (float)(completedLoops - (isComplete ? 1 : 0));
				float num2 = startValue.y + changeValue.y * (float)(completedLoops - (isComplete ? 1 : 0));
				num3 = startValue.z + changeValue.z * (float)(completedLoops - (isComplete ? 1 : 0));
				num4 = num2;
				num5 = num;
			}
			else
			{
				float x = startValue.x;
				float y = startValue.y;
				num3 = startValue.z;
				num4 = y;
				num5 = x;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					float num6 = ((loopType == global::DG.Tweening.LoopType.Incremental) ? ((float)t.loops) : 1f);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num7 = num5 + changeValue.x * num6 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num8 = num4 + changeValue.y * num6 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num3 += changeValue.z * num6 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num4 = num8;
					num5 = num7;
				}
			}
			float num9 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			if ((uint)options.rotateMode >> 1 << 1 == 2)
			{
				global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.Euler(startValue.x, startValue.y, startValue.z);
				if (options.rotateMode == global::DG.Tweening.RotateMode.WorldAxisAdd)
				{
					global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Inverse(rotation);
					global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Euler(changeValue.x * num9, changeValue.y * num9, changeValue.z * num9);
					setter(new global::UnityEngine.Quaternion
					{
						x = rotation.z * (quaternion2.x * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) + (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) - quaternion2.z * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) + (rotation.x * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - quaternion2.x * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) - quaternion2.y * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) - quaternion2.z * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) + rotation.w * (quaternion2.z * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) + (quaternion2.x * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) - quaternion2.y * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x))) - rotation.y * (quaternion2.y * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) + (quaternion2.z * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - quaternion2.x * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)),
						y = rotation.x * (quaternion2.y * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) + (quaternion2.z * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - quaternion2.x * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) + (rotation.y * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - quaternion2.x * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) - quaternion2.y * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) - quaternion2.z * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) + rotation.w * (quaternion2.x * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) + (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) - quaternion2.z * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y))) - rotation.z * (quaternion2.z * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) + (quaternion2.x * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) - quaternion2.y * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)),
						z = rotation.y * (quaternion2.z * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) + (quaternion2.x * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) - quaternion2.y * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) + (rotation.z * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - quaternion2.x * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) - quaternion2.y * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) - quaternion2.z * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) + rotation.w * (quaternion2.y * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) + (quaternion2.z * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - quaternion2.x * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z))) - rotation.x * (quaternion2.x * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) + (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) - quaternion2.z * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)),
						w = rotation.w * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - quaternion2.x * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) - quaternion2.y * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) - quaternion2.z * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - rotation.x * (quaternion2.z * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) + (quaternion2.x * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) - quaternion2.y * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - rotation.y * (quaternion2.x * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) + (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z)) - quaternion2.z * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y)) - rotation.z * (quaternion2.y * (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) + (quaternion2.z * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + quaternion2.w * (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x)) - quaternion2.x * (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z))
					});
				}
				else
				{
					global::UnityEngine.Quaternion quaternion3 = global::UnityEngine.Quaternion.Euler(changeValue.x * num9, changeValue.y * num9, changeValue.z * num9);
					setter(new global::UnityEngine.Quaternion
					{
						x = rotation.y * quaternion3.z + (rotation.w * quaternion3.x + rotation.x * quaternion3.w) - rotation.z * quaternion3.y,
						y = rotation.z * quaternion3.x + (rotation.w * quaternion3.y + rotation.y * quaternion3.w) - rotation.x * quaternion3.z,
						z = rotation.x * quaternion3.y + (rotation.w * quaternion3.z + rotation.z * quaternion3.w) - rotation.y * quaternion3.x,
						w = rotation.w * quaternion3.w - rotation.x * quaternion3.x - rotation.y * quaternion3.y - rotation.z * quaternion3.z
					});
				}
			}
			else
			{
				setter(global::UnityEngine.Quaternion.Euler(num5 + changeValue.x * num9, num4 + changeValue.y * num9, num3 + changeValue.z * num9));
			}
		}
	}
}
