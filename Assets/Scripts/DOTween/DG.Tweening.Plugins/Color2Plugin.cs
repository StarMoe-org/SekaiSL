using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	internal class Color2Plugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::DG.Tweening.Color2, global::DG.Tweening.Color2, global::DG.Tweening.Plugins.Options.ColorOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::DG.Tweening.Color2, global::DG.Tweening.Color2, global::DG.Tweening.Plugins.Options.ColorOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::DG.Tweening.Color2, global::DG.Tweening.Color2, global::DG.Tweening.Plugins.Options.ColorOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<global::DG.Tweening.Color2> getter = t.getter;
			global::UnityEngine.Color ca = t.endValue.ca;
			global::UnityEngine.Color cb = t.endValue.cb;
			t.endValue = getter();
			float a;
			float a2;
			if (isRelative)
			{
				global::UnityEngine.Color ca2 = t.endValue.ca;
				global::UnityEngine.Color cb2 = t.endValue.cb;
				global::UnityEngine.Color color = new global::UnityEngine.Color
				{
					r = ca.r + ca2.r,
					g = ca.g + ca2.g,
					b = ca.b + ca2.b,
					a = ca.a + ca2.a
				};
				global::UnityEngine.Color color2 = new global::UnityEngine.Color
				{
					r = cb.r + cb2.r,
					g = cb.g + cb2.g,
					b = cb.b + cb2.b,
					a = cb.a + cb2.a
				};
				float num = ca.a + ca2.a;
				a = cb.a + cb2.a;
				a2 = num;
				cb = color2;
				ca = color;
			}
			else
			{
				float a3 = ca.a;
				a = cb.a;
				a2 = a3;
			}
			t.startValue = new global::DG.Tweening.Color2
			{
				ca = ca,
				cb = cb
			};
			float b = t.endValue.ca.b;
			float r = t.endValue.ca.r;
			float g = t.endValue.ca.g;
			float b2 = t.endValue.cb.b;
			float r2 = t.endValue.cb.r;
			float g2 = t.endValue.cb.g;
			global::DG.Tweening.Plugins.Options.ColorOptions plugOptions = t.plugOptions;
			if (!plugOptions.alphaOnly)
			{
				b = t.startValue.ca.b;
				r = t.startValue.ca.r;
				g = t.startValue.ca.g;
				b2 = t.startValue.cb.b;
				r2 = t.startValue.cb.r;
				g2 = t.startValue.cb.g;
			}
			t.setter(new global::DG.Tweening.Color2
			{
				ca = 
				{
					r = r,
					g = g,
					b = b,
					a = a2
				},
				cb = 
				{
					r = r2,
					g = g2,
					b = b2,
					a = a
				}
			});
		}

		public override global::DG.Tweening.Color2 ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::DG.Tweening.Color2, global::DG.Tweening.Color2, global::DG.Tweening.Plugins.Options.ColorOptions> t, global::DG.Tweening.Color2 value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::DG.Tweening.Color2, global::DG.Tweening.Color2, global::DG.Tweening.Plugins.Options.ColorOptions> t)
		{
			global::UnityEngine.Color ca = t.endValue.ca;
			global::UnityEngine.Color cb = t.endValue.cb;
			global::UnityEngine.Color ca2 = t.startValue.ca;
			global::UnityEngine.Color cb2 = t.startValue.cb;
			t.endValue = new global::DG.Tweening.Color2
			{
				ca = 
				{
					r = ca.r + ca2.r,
					g = ca.g + ca2.g,
					b = ca.b + ca2.b,
					a = ca.a + ca2.a
				},
				cb = 
				{
					r = cb.r + cb2.r,
					g = cb.g + cb2.g,
					b = cb.b + cb2.b,
					a = cb.a + cb2.a
				}
			};
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::DG.Tweening.Color2, global::DG.Tweening.Color2, global::DG.Tweening.Plugins.Options.ColorOptions> t)
		{
			global::UnityEngine.Color ca = t.endValue.ca;
			global::UnityEngine.Color cb = t.endValue.cb;
			global::UnityEngine.Color ca2 = t.startValue.ca;
			global::UnityEngine.Color cb2 = t.startValue.cb;
			t.changeValue = new global::DG.Tweening.Color2
			{
				ca = 
				{
					r = ca.r - ca2.r,
					g = ca.g - ca2.g,
					b = ca.b - ca2.b,
					a = ca.a - ca2.a
				},
				cb = 
				{
					r = cb.r - cb2.r,
					g = cb.g - cb2.g,
					b = cb.b - cb2.b,
					a = cb.a - cb2.a
				}
			};
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.ColorOptions options, float unitsXSecond, global::DG.Tweening.Color2 changeValue)
		{
			return 1f / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.ColorOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::DG.Tweening.Color2> getter, global::DG.Tweening.Core.DOSetter<global::DG.Tweening.Color2> setter, float elapsed, global::DG.Tweening.Color2 startValue, global::DG.Tweening.Color2 changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			float num;
			float num2;
			float num3;
			float num4;
			float num5;
			float num6;
			float num7;
			float num8;
			if (t.loopType != global::DG.Tweening.LoopType.Incremental)
			{
				float r = startValue.ca.r;
				float g = startValue.ca.g;
				float b = startValue.ca.b;
				float a = startValue.ca.a;
				float r2 = startValue.cb.r;
				float g2 = startValue.cb.g;
				float b2 = startValue.cb.b;
				num = startValue.cb.a;
				num2 = b2;
				num3 = g2;
				num4 = r2;
				num5 = a;
				num6 = b;
				num7 = g;
				num8 = r;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num9 = startValue.ca.r + changeValue.ca.r * (float)(completedLoops - (isComplete ? 1 : 0));
				float num10 = startValue.ca.g + changeValue.ca.g * (float)(completedLoops - (isComplete ? 1 : 0));
				float num11 = startValue.ca.b + changeValue.ca.b * (float)(completedLoops - (isComplete ? 1 : 0));
				float num12 = startValue.ca.a + changeValue.ca.a * (float)(completedLoops - (isComplete ? 1 : 0));
				float num13 = startValue.cb.r + changeValue.cb.r * (float)(completedLoops - (isComplete ? 1 : 0));
				float num14 = startValue.cb.g + changeValue.cb.g * (float)(completedLoops - (isComplete ? 1 : 0));
				float num15 = startValue.cb.b + changeValue.cb.b * (float)(completedLoops - (isComplete ? 1 : 0));
				num = startValue.cb.a + changeValue.cb.a * (float)(completedLoops - (isComplete ? 1 : 0));
				num2 = num15;
				num3 = num14;
				num4 = num13;
				num5 = num12;
				num6 = num11;
				num7 = num10;
				num8 = num9;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					float num16 = ((t.loopType == global::DG.Tweening.LoopType.Incremental) ? ((float)t.loops) : 1f);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num17 = num8 + changeValue.ca.r * num16 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num18 = num7 + changeValue.ca.g * num16 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num19 = num6 + changeValue.ca.b * num16 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num20 = num5 + changeValue.ca.a * num16 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num21 = num4 + changeValue.cb.r * num16 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num22 = num3 + changeValue.cb.g * num16 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num23 = num2 + changeValue.cb.b * num16 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num += changeValue.cb.a * num16 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num2 = num23;
					num3 = num22;
					num4 = num21;
					num5 = num20;
					num6 = num19;
					num7 = num18;
					num8 = num17;
				}
			}
			float num24 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			if (!options.alphaOnly)
			{
				if (setter == null)
				{
					throw new global::System.NullReferenceException();
				}
				setter(new global::DG.Tweening.Color2
				{
					ca = 
					{
						r = num8 + num24 * changeValue.ca.r,
						g = num7 + num24 * changeValue.ca.g,
						b = num6 + num24 * changeValue.ca.b,
						a = num5 + num24 * changeValue.ca.a
					},
					cb = 
					{
						r = num4 + num24 * changeValue.cb.r,
						g = num3 + num24 * changeValue.cb.g,
						b = num2 + num24 * changeValue.cb.b,
						a = num + num24 * changeValue.cb.a
					}
				});
			}
			else
			{
				global::DG.Tweening.Color2 color = getter();
				setter(new global::DG.Tweening.Color2
				{
					ca = 
					{
						r = color.ca.r,
						g = color.ca.g,
						b = color.ca.b,
						a = num5 + num24 * changeValue.ca.a
					},
					cb = 
					{
						r = color.cb.r,
						g = color.cb.g,
						b = color.cb.b,
						a = num + num24 * changeValue.cb.a
					}
				});
			}
		}
	}
}
