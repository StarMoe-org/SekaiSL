using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public class DOTween
	{
		public static readonly string Version;

		public static bool useSafeMode;

		public static bool showUnityEditorReport;

		public static float timeScale;

		public static bool useSmoothDeltaTime;

		public static float maxSmoothUnscaledTime;

		private static LogBehaviour _logBehaviour;

		public static bool drawGizmos;

		public static UpdateType defaultUpdateType;

		public static bool defaultTimeScaleIndependent;

		public static AutoPlay defaultAutoPlay;

		public static bool defaultAutoKill;

		public static LoopType defaultLoopType;

		public static bool defaultRecyclable;

		public static Ease defaultEaseType;

		public static float defaultEaseOvershootOrAmplitude;

		public static float defaultEasePeriod;

		internal static global::DG.Tweening.Core.DOTweenComponent instance;

		internal static bool isUnityEditor;

		internal static bool isDebugBuild;

		internal static int maxActiveTweenersReached;

		internal static int maxActiveSequencesReached;

		internal static readonly global::System.Collections.Generic.List<global::DG.Tweening.TweenCallback> GizmosDelegates;

		internal static bool initialized;

		internal static bool isQuitting;

		public static LogBehaviour logBehaviour
		{
			get
			{
				return _logBehaviour;
			}
			set
			{
				_logBehaviour = value;
				global::DG.Tweening.Core.Debugger.SetLogPriority(value);
			}
		}

		static DOTween()
		{
			Version = "1.1.575";
			timeScale = 1f;
			maxSmoothUnscaledTime = 0.15f;
			_logBehaviour = LogBehaviour.ErrorsOnly;
			defaultAutoPlay = AutoPlay.All;
			useSafeMode = true;
			showUnityEditorReport = false;
			drawGizmos = true;
			defaultUpdateType = UpdateType.Normal;
			defaultTimeScaleIndependent = false;
			defaultAutoKill = true;
			defaultLoopType = LoopType.Restart;
			defaultEaseType = Ease.OutQuad;
			defaultEaseOvershootOrAmplitude = 1.70158f;
			defaultEasePeriod = 0f;
			GizmosDelegates = new global::System.Collections.Generic.List<global::DG.Tweening.TweenCallback>();
			isUnityEditor = global::UnityEngine.Application.isEditor;
		}

		public static IDOTweenInit Init(bool? recycleAllByDefault = null, bool? useSafeMode = null, LogBehaviour? logBehaviour = null)
		{
			if (initialized)
			{
				return instance;
			}
			if (!global::UnityEngine.Application.isPlaying)
			{
				return null;
			}
			if (isQuitting)
			{
				return null;
			}
			UnityEngine.Object obj = global::UnityEngine.Resources.Load("DOTweenSettings");
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DOTween).TypeHandle);
			return Init((obj is null) ? null : (obj as global::DG.Tweening.Core.DOTweenSettings), recycleAllByDefault, useSafeMode, logBehaviour);
		}

		private static void AutoInit()
		{
			UnityEngine.Object obj = global::UnityEngine.Resources.Load("DOTweenSettings");
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DOTween).TypeHandle);
			Init((obj is null) ? null : (obj as global::DG.Tweening.Core.DOTweenSettings), null, null, null);
		}

		private static IDOTweenInit Init(global::DG.Tweening.Core.DOTweenSettings settings, bool? recycleAllByDefault, bool? useSafeMode, LogBehaviour? logBehaviour)
		{
			initialized = true;
			bool? flag;
			if (!recycleAllByDefault.HasValue)
			{
				flag = recycleAllByDefault;
			}
			else
			{
				flag = recycleAllByDefault;
				defaultRecyclable = flag.Value;
			}
			bool? flag2;
			if (!useSafeMode.HasValue)
			{
				flag2 = useSafeMode;
			}
			else
			{
				flag2 = useSafeMode;
				DOTween.useSafeMode = flag2.Value;
			}
			LogBehaviour? logBehaviour2;
			if (!logBehaviour.HasValue)
			{
				logBehaviour2 = logBehaviour;
			}
			else
			{
				logBehaviour2 = logBehaviour;
				DOTween.logBehaviour = logBehaviour2.Value;
			}
			global::DG.Tweening.Core.DOTweenComponent.Create();
			if (settings != null)
			{
				if (!flag2.HasValue)
				{
					DOTween.useSafeMode = settings.useSafeMode;
				}
				if (!logBehaviour2.HasValue)
				{
					DOTween.logBehaviour = settings.logBehaviour;
				}
				if (!flag.HasValue)
				{
					defaultRecyclable = settings.defaultRecyclable;
				}
				timeScale = settings.timeScale;
				useSmoothDeltaTime = settings.useSmoothDeltaTime;
				maxSmoothUnscaledTime = settings.maxSmoothUnscaledTime;
				defaultRecyclable = ((!flag.HasValue) ? settings.defaultRecyclable : flag.Value);
				showUnityEditorReport = settings.showUnityEditorReport;
				drawGizmos = settings.drawGizmos;
				defaultAutoPlay = settings.defaultAutoPlay;
				defaultUpdateType = settings.defaultUpdateType;
				defaultTimeScaleIndependent = settings.defaultTimeScaleIndependent;
				defaultEaseType = settings.defaultEaseType;
				float num = settings.defaultEaseOvershootOrAmplitude;
				float num2 = settings.defaultEasePeriod;
				defaultEaseOvershootOrAmplitude = num;
				defaultEasePeriod = num2;
				defaultAutoKill = settings.defaultAutoKill;
				defaultLoopType = settings.defaultLoopType;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				object[] array = new object[7];
				string text;
				if ("DOTween initialization (useSafeMode: " != null)
				{
					if (!("DOTween initialization (useSafeMode: " is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text = "DOTween initialization (useSafeMode: ";
				}
				else
				{
					text = null;
				}
				array[0] = text;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DOTween).TypeHandle);
				array[1] = DOTween.useSafeMode.ToString();
				string text2;
				if (", recycling: " != null)
				{
					if (!(", recycling: " is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text2 = ", recycling: ";
				}
				else
				{
					text2 = null;
				}
				array[2] = text2;
				array[3] = (defaultRecyclable ? "ON" : "OFF");
				string text3;
				if (", logBehaviour: " != null)
				{
					if (!(", logBehaviour: " is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text3 = ", logBehaviour: ";
				}
				else
				{
					text3 = null;
				}
				array[4] = text3;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DOTween).TypeHandle);
				array[5] = _logBehaviour;
				string text4;
				if (")" != null)
				{
					if (!(")" is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text4 = ")";
				}
				else
				{
					text4 = null;
				}
				array[6] = text4;
				global::DG.Tweening.Core.Debugger.Log(string.Concat(array));
			}
			return instance;
		}

		public static void SetTweensCapacity(int tweenersCapacity, int sequencesCapacity)
		{
			global::DG.Tweening.Core.TweenManager.SetCapacities(tweenersCapacity, sequencesCapacity);
		}

		public static void Clear(bool destroy = false)
		{
			global::DG.Tweening.Core.TweenManager.PurgeAll();
			global::DG.Tweening.Plugins.Core.PluginsManager.PurgeAll();
			if (destroy)
			{
				initialized = false;
				useSafeMode = false;
				showUnityEditorReport = false;
				drawGizmos = true;
				timeScale = 1f;
				useSmoothDeltaTime = false;
				logBehaviour = LogBehaviour.ErrorsOnly;
				defaultAutoKill = true;
				defaultEaseType = Ease.OutQuad;
				defaultEaseOvershootOrAmplitude = 1.70158f;
				defaultEasePeriod = 0f;
				defaultUpdateType = UpdateType.Normal;
				defaultTimeScaleIndependent = false;
				defaultAutoPlay = AutoPlay.All;
				defaultLoopType = LoopType.Restart;
				defaultRecyclable = false;
				maxActiveTweenersReached = 0;
				maxActiveSequencesReached = 0;
				global::DG.Tweening.Core.DOTweenComponent.DestroyInstance();
			}
		}

		public static void ClearCachedTweens()
		{
			global::DG.Tweening.Core.TweenManager.PurgePools();
		}

		public static int Validate()
		{
			return global::DG.Tweening.Core.TweenManager.Validate();
		}

		public static global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> To(global::DG.Tweening.Core.DOGetter<float> getter, global::DG.Tweening.Core.DOSetter<float> setter, float endValue, float duration)
		{
			return ApplyTo<float, float, global::DG.Tweening.Plugins.Options.FloatOptions>(getter, setter, endValue, duration);
		}

		public static global::DG.Tweening.Core.TweenerCore<double, double, global::DG.Tweening.Plugins.Options.NoOptions> To(global::DG.Tweening.Core.DOGetter<double> getter, global::DG.Tweening.Core.DOSetter<double> setter, double endValue, float duration)
		{
			return ApplyTo<double, double, global::DG.Tweening.Plugins.Options.NoOptions>(getter, setter, endValue, duration);
		}

		public static Tweener To(global::DG.Tweening.Core.DOGetter<int> getter, global::DG.Tweening.Core.DOSetter<int> setter, int endValue, float duration)
		{
			return ApplyTo<int, int, global::DG.Tweening.Plugins.Options.NoOptions>(getter, setter, endValue, duration);
		}

		public static Tweener To(global::DG.Tweening.Core.DOGetter<uint> getter, global::DG.Tweening.Core.DOSetter<uint> setter, uint endValue, float duration)
		{
			return ApplyTo<uint, uint, global::DG.Tweening.Plugins.Options.UintOptions>(getter, setter, endValue, duration);
		}

		public static Tweener To(global::DG.Tweening.Core.DOGetter<long> getter, global::DG.Tweening.Core.DOSetter<long> setter, long endValue, float duration)
		{
			return ApplyTo<long, long, global::DG.Tweening.Plugins.Options.NoOptions>(getter, setter, endValue, duration);
		}

		public static Tweener To(global::DG.Tweening.Core.DOGetter<ulong> getter, global::DG.Tweening.Core.DOSetter<ulong> setter, ulong endValue, float duration)
		{
			return ApplyTo<ulong, ulong, global::DG.Tweening.Plugins.Options.NoOptions>(getter, setter, endValue, duration);
		}

		public static global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> To(global::DG.Tweening.Core.DOGetter<string> getter, global::DG.Tweening.Core.DOSetter<string> setter, string endValue, float duration)
		{
			return ApplyTo<string, string, global::DG.Tweening.Plugins.Options.StringOptions>(getter, setter, endValue, duration);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> To(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector2> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector2> setter, global::UnityEngine.Vector2 endValue, float duration)
		{
			return ApplyTo<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions>(getter, setter, endValue, duration);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> To(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, global::UnityEngine.Vector3 endValue, float duration)
		{
			return ApplyTo<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions>(getter, setter, endValue, duration);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions> To(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector4> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector4> setter, global::UnityEngine.Vector4 endValue, float duration)
		{
			return ApplyTo<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions>(getter, setter, endValue, duration);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> To(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Quaternion> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Quaternion> setter, global::UnityEngine.Vector3 endValue, float duration)
		{
			return ApplyTo<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions>(getter, setter, endValue, duration);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions> To(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Color> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Color> setter, global::UnityEngine.Color endValue, float duration)
		{
			return ApplyTo<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions>(getter, setter, endValue, duration);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Rect, global::UnityEngine.Rect, global::DG.Tweening.Plugins.Options.RectOptions> To(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Rect> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Rect> setter, global::UnityEngine.Rect endValue, float duration)
		{
			return ApplyTo<global::UnityEngine.Rect, global::UnityEngine.Rect, global::DG.Tweening.Plugins.Options.RectOptions>(getter, setter, endValue, duration);
		}

		public static Tweener To(global::DG.Tweening.Core.DOGetter<global::UnityEngine.RectOffset> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.RectOffset> setter, global::UnityEngine.RectOffset endValue, float duration)
		{
			return ApplyTo<global::UnityEngine.RectOffset, global::UnityEngine.RectOffset, global::DG.Tweening.Plugins.Options.NoOptions>(getter, setter, endValue, duration);
		}

		public static global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> To<T1, T2, TPlugOptions>(global::DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> plugin, global::DG.Tweening.Core.DOGetter<T1> getter, global::DG.Tweening.Core.DOSetter<T1> setter, T2 endValue, float duration) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			return ApplyTo(getter, setter, endValue, duration, plugin);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> ToAxis(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, float endValue, float duration, AxisConstraint axisConstraint = AxisConstraint.X)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> tweenerCore = ApplyTo<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions>(getter, setter, new global::UnityEngine.Vector3
			{
				x = endValue,
				y = endValue,
				z = endValue
			}, duration);
			tweenerCore.plugOptions.axisConstraint = axisConstraint;
			return tweenerCore;
		}

		public static Tweener ToAlpha(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Color> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Color> setter, float endValue, float duration)
		{
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions> tweenerCore = ApplyTo<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions>(getter, setter, new global::UnityEngine.Color
			{
				a = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return tweenerCore;
				}
				tweenerCore.plugOptions = new global::DG.Tweening.Plugins.Options.ColorOptions
				{
					alphaOnly = true
				};
			}
			return tweenerCore;
		}

		public static Tweener To(global::DG.Tweening.Core.DOSetter<float> setter, float startValue, float endValue, float duration)
		{
			return To(() => startValue, (float x) =>
			{
				global::DG.Tweening.Core.DOSetter<float> dOSetter = setter;
				startValue = x;
				dOSetter(x);
			}, endValue, duration).NoFrom();
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> Punch(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, global::UnityEngine.Vector3 direction, float duration, int vibrato = 10, float elasticity = 1f)
		{
			float num = ((!(elasticity > 1f)) ? ((elasticity < 0f) ? 0f : elasticity) : 1f);
			int num2;
			if ((float)vibrato * duration == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = (float)vibrato * duration;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4;
			if (num2 > 2)
			{
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)vibrato * duration;
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
			}
			else
			{
				num4 = 2;
			}
			float[] array = new float[num4];
			long num6 = 0L;
			int num7 = 0;
			float num8 = 0f;
			while (true)
			{
				nint num9 = (nint)num6;
				float num10 = num7 + 1;
				int num11;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num11 = int.MinValue;
				}
				else
				{
					float num12 = (float)vibrato * duration;
					num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
				}
				int num13;
				if (num11 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num13 = int.MinValue;
					}
					else
					{
						float num14 = (float)vibrato * duration;
						num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
					}
				}
				else
				{
					num13 = 2;
				}
				array[num9] = num10 / (float)num13 * duration;
				int num15;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num15 = int.MinValue;
				}
				else
				{
					float num16 = (float)vibrato * duration;
					num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
				}
				long num17;
				if (num15 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num17 = 2147483648L;
					}
					else
					{
						float num18 = (float)vibrato * duration;
						num17 = (uint)((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
					}
				}
				else
				{
					num17 = 2L;
				}
				if (num17 == num6 + 1L)
				{
					break;
				}
				long num19 = num6 + 1L;
				int num20 = num7 + 1;
				float num21 = num8;
				float num22 = num7 + 1;
				int num23;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num23 = int.MinValue;
				}
				else
				{
					float num24 = (float)vibrato * duration;
					num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
				}
				int num25;
				if (num23 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num25 = int.MinValue;
					}
					else
					{
						float num26 = (float)vibrato * duration;
						num25 = ((num26 == num26) ? ((num26 < 2.1474836E+09f) ? ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue) : int.MaxValue) : 0);
					}
				}
				else
				{
					num25 = 2;
				}
				num8 = num21 + num22 / (float)num25 * duration;
				num7 = num20;
				num6 = num19;
			}
			long num27 = 0L;
			while (true)
			{
				float num28 = array[(nint)num27];
				nint num29 = (nint)num27;
				float num30 = num8;
				float num31 = num7 + 1;
				int num32;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num32 = int.MinValue;
				}
				else
				{
					float num33 = (float)vibrato * duration;
					num32 = ((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0);
				}
				int num34;
				if (num32 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num34 = int.MinValue;
					}
					else
					{
						float num35 = (float)vibrato * duration;
						num34 = ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
					}
				}
				else
				{
					num34 = 2;
				}
				array[num29] = duration / (num30 + num31 / (float)num34 * duration) * num28;
				int num36;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num36 = int.MinValue;
				}
				else
				{
					float num37 = (float)vibrato * duration;
					num36 = ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0);
				}
				long num38;
				if (num36 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num38 = 2147483648L;
					}
					else
					{
						float num39 = (float)vibrato * duration;
						num38 = (uint)((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0);
					}
				}
				else
				{
					num38 = 2L;
				}
				if (num38 == num27 + 1L)
				{
					break;
				}
				num27++;
			}
			int num40;
			if ((float)vibrato * duration == float.PositiveInfinity)
			{
				num40 = int.MinValue;
			}
			else
			{
				float num41 = (float)vibrato * duration;
				num40 = ((num41 == num41) ? ((!(num41 < 2.1474836E+09f)) ? int.MaxValue : ((num41 > -2.1474836E+09f) ? ((int)num41) : int.MinValue)) : 0);
			}
			int num42;
			if (num40 > 2)
			{
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num42 = int.MinValue;
				}
				else
				{
					float num43 = (float)vibrato * duration;
					num42 = ((num43 == num43) ? ((!(num43 < 2.1474836E+09f)) ? int.MaxValue : ((num43 > -2.1474836E+09f) ? ((int)num43) : int.MinValue)) : 0);
				}
			}
			else
			{
				num42 = 2;
			}
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[num42];
			float num44 = (float)global::System.Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y));
			bool flag = false;
			long num45 = 0L;
			while (true)
			{
				long num46 = num45;
				int num47;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num47 = int.MinValue;
				}
				else
				{
					float num48 = (float)vibrato * duration;
					num47 = ((num48 == num48) ? ((!(num48 < 2.1474836E+09f)) ? int.MaxValue : ((num48 > -2.1474836E+09f) ? ((int)num48) : int.MinValue)) : 0);
				}
				int num49;
				if (num47 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num49 = int.MinValue;
					}
					else
					{
						float num50 = (float)vibrato * duration;
						num49 = ((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0);
					}
				}
				else
				{
					num49 = 2;
				}
				if ((ulong)num46 < (ulong)(uint)(num49 + -1))
				{
					if (num45 != 0L)
					{
						float z;
						float y2;
						float x2;
						if (!flag)
						{
							if (!(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y) > num44 * num44))
							{
								float x = direction.x;
								float y = direction.y;
								z = direction.z;
								y2 = y;
								x2 = x;
							}
							else
							{
								float num51 = direction.x / (float)global::System.Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * num44;
								float num52 = direction.y / (float)global::System.Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * num44;
								z = direction.z / (float)global::System.Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * num44;
								y2 = num52;
								x2 = num51;
							}
						}
						else
						{
							float num53;
							float num54;
							float num55;
							if (!(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y) > num * num44 * (num * num44)))
							{
								float x3 = direction.x;
								float y3 = direction.y;
								num53 = direction.z;
								num54 = y3;
								num55 = x3;
							}
							else
							{
								float num56 = direction.x / (float)global::System.Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * (num * num44);
								float num57 = direction.y / (float)global::System.Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * (num * num44);
								num53 = direction.z / (float)global::System.Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * (num * num44);
								num54 = num57;
								num55 = num56;
							}
							float num58 = -num55;
							float num59 = -num54;
							z = -num53;
							y2 = num59;
							x2 = num58;
						}
						array2[(nint)num45] = new global::UnityEngine.Vector3
						{
							x = x2,
							y = y2,
							z = z
						};
					}
					else
					{
						array2[0] = direction;
					}
					float num60 = num44;
					float num61 = (float)global::System.Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y));
					int num62;
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num62 = int.MinValue;
					}
					else
					{
						float num63 = (float)vibrato * duration;
						num62 = ((num63 == num63) ? ((!(num63 < 2.1474836E+09f)) ? int.MaxValue : ((num63 > -2.1474836E+09f) ? ((int)num63) : int.MinValue)) : 0);
					}
					int num64;
					if (num62 > 2)
					{
						if ((float)vibrato * duration == float.PositiveInfinity)
						{
							num64 = int.MinValue;
						}
						else
						{
							float num65 = (float)vibrato * duration;
							num64 = ((num65 == num65) ? ((!(num65 < 2.1474836E+09f)) ? int.MaxValue : ((num65 > -2.1474836E+09f) ? ((int)num65) : int.MinValue)) : 0);
						}
					}
					else
					{
						num64 = 2;
					}
					num44 = num60 - num61 / (float)num64;
				}
				else
				{
					if ((uint)num45 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num45] = global::UnityEngine.Vector3.zero;
				}
				int num66;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num66 = int.MinValue;
				}
				else
				{
					float num67 = (float)vibrato * duration;
					num66 = ((num67 == num67) ? ((!(num67 < 2.1474836E+09f)) ? int.MaxValue : ((num67 > -2.1474836E+09f) ? ((int)num67) : int.MinValue)) : 0);
				}
				long num68;
				if (num66 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num68 = 2147483648L;
					}
					else
					{
						float num69 = (float)vibrato * duration;
						num68 = (uint)((num69 == num69) ? ((!(num69 < 2.1474836E+09f)) ? int.MaxValue : ((num69 > -2.1474836E+09f) ? ((int)num69) : int.MinValue)) : 0);
					}
				}
				else
				{
					num68 = 2L;
				}
				if (num68 == num45 + 1L)
				{
					break;
				}
				long num70 = num45 + 1L;
				flag = !flag;
				num45 = num70;
			}
			return ToArray(getter, setter, array2, array).NoFrom().SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetPunch);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> Shake(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, float duration, float strength = 3f, int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true, bool fadeOut = true)
		{
			return Shake(getter, setter, duration, new global::UnityEngine.Vector3
			{
				x = strength,
				y = strength,
				z = strength
			}, vibrato, randomness, ignoreZAxis, vectorBased: false, fadeOut);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> Shake(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, float duration, global::UnityEngine.Vector3 strength, int vibrato = 10, float randomness = 90f, bool fadeOut = true)
		{
			return Shake(getter, setter, duration, strength, vibrato, randomness, ignoreZAxis: false, vectorBased: true, fadeOut);
		}

		private static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> Shake(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, float duration, global::UnityEngine.Vector3 strength, int vibrato, float randomness, bool ignoreZAxis, bool vectorBased, bool fadeOut)
		{
			float num = (vectorBased ? ((float)global::System.Math.Sqrt(strength.z * strength.z + (strength.x * strength.x + strength.y * strength.y))) : strength.x);
			int num2;
			if ((float)vibrato * duration == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = (float)vibrato * duration;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4;
			if (num2 > 2)
			{
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)vibrato * duration;
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
			}
			else
			{
				num4 = 2;
			}
			float[] array = new float[num4];
			long num6 = 0L;
			float num7 = 0f;
			int num8 = 0;
			float num13;
			while (true)
			{
				if (!fadeOut)
				{
					int num9;
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num9 = int.MinValue;
					}
					else
					{
						float num10 = (float)vibrato * duration;
						num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
					}
					int num11;
					if (num9 > 2)
					{
						if ((float)vibrato * duration == float.PositiveInfinity)
						{
							num11 = int.MinValue;
						}
						else
						{
							float num12 = (float)vibrato * duration;
							num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
						}
					}
					else
					{
						num11 = 2;
					}
					num13 = duration / (float)num11;
				}
				else
				{
					float num14 = num8 + 1;
					int num15;
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num15 = int.MinValue;
					}
					else
					{
						float num16 = (float)vibrato * duration;
						num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
					}
					int num17;
					if (num15 > 2)
					{
						if ((float)vibrato * duration == float.PositiveInfinity)
						{
							num17 = int.MinValue;
						}
						else
						{
							float num18 = (float)vibrato * duration;
							num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
						}
					}
					else
					{
						num17 = 2;
					}
					num13 = num14 / (float)num17 * duration;
				}
				array[(nint)num6] = num13;
				int num19;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num19 = int.MinValue;
				}
				else
				{
					float num20 = (float)vibrato * duration;
					num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
				}
				long num21;
				if (num19 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num21 = 2147483648L;
					}
					else
					{
						float num22 = (float)vibrato * duration;
						num21 = (uint)((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
					}
				}
				else
				{
					num21 = 2L;
				}
				if (num21 == num6 + 1L)
				{
					break;
				}
				num6++;
				num7 += num13;
				num8++;
			}
			long num23 = 0L;
			while (true)
			{
				float num24 = array[(nint)num23];
				array[(nint)num23] = duration / (num7 + num13) * num24;
				int num25;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num25 = int.MinValue;
				}
				else
				{
					float num26 = (float)vibrato * duration;
					num25 = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
				}
				long num27;
				if (num25 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num27 = 2147483648L;
					}
					else
					{
						float num28 = (float)vibrato * duration;
						num27 = (uint)((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0);
					}
				}
				else
				{
					num27 = 2L;
				}
				if (num27 == num23 + 1L)
				{
					break;
				}
				num23++;
			}
			float num29 = UnityEngine.Random.Range(0f, 360f);
			int num30;
			if ((float)vibrato * duration == float.PositiveInfinity)
			{
				num30 = int.MinValue;
			}
			else
			{
				float num31 = (float)vibrato * duration;
				num30 = ((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0);
			}
			int num32;
			if (num30 > 2)
			{
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num32 = int.MinValue;
				}
				else
				{
					float num33 = (float)vibrato * duration;
					num32 = ((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0);
				}
			}
			else
			{
				num32 = 2;
			}
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[num32];
			float x = strength.x;
			float y = strength.y;
			float num34 = strength.z;
			float num35 = y;
			float num36 = x;
			float num37 = num;
			float maxInclusive = randomness;
			long num38 = 0L;
			while (true)
			{
				long num39 = num38;
				int num40;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num40 = int.MinValue;
				}
				else
				{
					float num41 = (float)vibrato * duration;
					num40 = ((num41 == num41) ? ((!(num41 < 2.1474836E+09f)) ? int.MaxValue : ((num41 > -2.1474836E+09f) ? ((int)num41) : int.MinValue)) : 0);
				}
				int num42;
				if (num40 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num42 = int.MinValue;
					}
					else
					{
						float num43 = (float)vibrato * duration;
						num42 = ((num43 == num43) ? ((!(num43 < 2.1474836E+09f)) ? int.MaxValue : ((num43 > -2.1474836E+09f) ? ((int)num43) : int.MinValue)) : 0);
					}
				}
				else
				{
					num42 = 2;
				}
				if ((ulong)num39 < (ulong)(uint)(num42 + -1))
				{
					if (num38 != 0L)
					{
						num29 = num29 + -180f + UnityEngine.Random.Range(-randomness, maxInclusive);
					}
					if (vectorBased)
					{
						global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.AngleAxis(UnityEngine.Random.Range(-randomness, maxInclusive), global::UnityEngine.Vector3.up) * global::DG.Tweening.Core.Utils.Vector3FromAngle(num29, num37);
						float num44 = ((vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y) > num36 * num36) ? (num36 * (vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)))) : vector.x);
						float num45 = ((vector.z * vector.z + (vector.y * vector.y + num44 * num44) > num35 * num35) ? (num35 * (vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.y * vector.y + num44 * num44)))) : vector.y);
						float z = ((vector.z * vector.z + (num44 * num44 + num45 * num45) > num34 * num34) ? (num34 * (vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (num44 * num44 + num45 * num45)))) : vector.z);
						array2[(nint)num38] = new global::UnityEngine.Vector3
						{
							x = num44,
							y = num45,
							z = z
						};
						float num46 = num34 * num34 + (num35 * num35 + num36 * num36);
						float num52;
						if (fadeOut)
						{
							float num47 = num37;
							int num48;
							if ((float)vibrato * duration == float.PositiveInfinity)
							{
								num48 = int.MinValue;
							}
							else
							{
								float num49 = (float)vibrato * duration;
								num48 = ((num49 == num49) ? ((!(num49 < 2.1474836E+09f)) ? int.MaxValue : ((num49 > -2.1474836E+09f) ? ((int)num49) : int.MinValue)) : 0);
							}
							int num50;
							if (num48 > 2)
							{
								if ((float)vibrato * duration == float.PositiveInfinity)
								{
									num50 = int.MinValue;
								}
								else
								{
									float num51 = (float)vibrato * duration;
									num50 = ((num51 == num51) ? ((!(num51 < 2.1474836E+09f)) ? int.MaxValue : ((num51 > -2.1474836E+09f) ? ((int)num51) : int.MinValue)) : 0);
								}
							}
							else
							{
								num50 = 2;
							}
							num52 = num47 - num / (float)num50;
						}
						else
						{
							num52 = num37;
						}
						float num58;
						if (fadeOut)
						{
							float num53 = num37;
							int num54;
							if ((float)vibrato * duration == float.PositiveInfinity)
							{
								num54 = int.MinValue;
							}
							else
							{
								float num55 = (float)vibrato * duration;
								num54 = ((num55 == num55) ? ((!(num55 < 2.1474836E+09f)) ? int.MaxValue : ((num55 > -2.1474836E+09f) ? ((int)num55) : int.MinValue)) : 0);
							}
							int num56;
							if (num54 > 2)
							{
								if ((float)vibrato * duration == float.PositiveInfinity)
								{
									num56 = int.MinValue;
								}
								else
								{
									float num57 = (float)vibrato * duration;
									num56 = ((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0);
								}
							}
							else
							{
								num56 = 2;
							}
							num58 = num53 - num / (float)num56;
						}
						else
						{
							num58 = num37;
						}
						if (num46 > num52 * num58)
						{
							float num64;
							if (fadeOut)
							{
								float num59 = num37;
								int num60;
								if ((float)vibrato * duration == float.PositiveInfinity)
								{
									num60 = int.MinValue;
								}
								else
								{
									float num61 = (float)vibrato * duration;
									num60 = ((num61 == num61) ? ((!(num61 < 2.1474836E+09f)) ? int.MaxValue : ((num61 > -2.1474836E+09f) ? ((int)num61) : int.MinValue)) : 0);
								}
								int num62;
								if (num60 > 2)
								{
									if ((float)vibrato * duration == float.PositiveInfinity)
									{
										num62 = int.MinValue;
									}
									else
									{
										float num63 = (float)vibrato * duration;
										num62 = ((num63 == num63) ? ((!(num63 < 2.1474836E+09f)) ? int.MaxValue : ((num63 > -2.1474836E+09f) ? ((int)num63) : int.MinValue)) : 0);
									}
								}
								else
								{
									num62 = 2;
								}
								num64 = num59 - num / (float)num62;
							}
							else
							{
								num64 = num37;
							}
							float num65 = num36 / (float)global::System.Math.Sqrt(num34 * num34 + (num35 * num35 + num36 * num36));
							float num71;
							if (fadeOut)
							{
								float num66 = num37;
								int num67;
								if ((float)vibrato * duration == float.PositiveInfinity)
								{
									num67 = int.MinValue;
								}
								else
								{
									float num68 = (float)vibrato * duration;
									num67 = ((num68 == num68) ? ((!(num68 < 2.1474836E+09f)) ? int.MaxValue : ((num68 > -2.1474836E+09f) ? ((int)num68) : int.MinValue)) : 0);
								}
								int num69;
								if (num67 > 2)
								{
									if ((float)vibrato * duration == float.PositiveInfinity)
									{
										num69 = int.MinValue;
									}
									else
									{
										float num70 = (float)vibrato * duration;
										num69 = ((num70 == num70) ? ((!(num70 < 2.1474836E+09f)) ? int.MaxValue : ((num70 > -2.1474836E+09f) ? ((int)num70) : int.MinValue)) : 0);
									}
								}
								else
								{
									num69 = 2;
								}
								num71 = num66 - num / (float)num69;
							}
							else
							{
								num71 = num37;
							}
							float num72 = num65 * num71;
							float num73 = num35 / (float)global::System.Math.Sqrt(num34 * num34 + (num35 * num35 + num36 * num36));
							float num79;
							if (fadeOut)
							{
								float num74 = num37;
								int num75;
								if ((float)vibrato * duration == float.PositiveInfinity)
								{
									num75 = int.MinValue;
								}
								else
								{
									float num76 = (float)vibrato * duration;
									num75 = ((num76 == num76) ? ((!(num76 < 2.1474836E+09f)) ? int.MaxValue : ((num76 > -2.1474836E+09f) ? ((int)num76) : int.MinValue)) : 0);
								}
								int num77;
								if (num75 > 2)
								{
									if ((float)vibrato * duration == float.PositiveInfinity)
									{
										num77 = int.MinValue;
									}
									else
									{
										float num78 = (float)vibrato * duration;
										num77 = ((num78 == num78) ? ((!(num78 < 2.1474836E+09f)) ? int.MaxValue : ((num78 > -2.1474836E+09f) ? ((int)num78) : int.MinValue)) : 0);
									}
								}
								else
								{
									num77 = 2;
								}
								num79 = num74 - num / (float)num77;
							}
							else
							{
								num79 = num37;
							}
							float num80 = num73 * num79;
							float num81 = num34 / (float)global::System.Math.Sqrt(num34 * num34 + (num35 * num35 + num36 * num36));
							float num87;
							if (fadeOut)
							{
								float num82 = num37;
								int num83;
								if ((float)vibrato * duration == float.PositiveInfinity)
								{
									num83 = int.MinValue;
								}
								else
								{
									float num84 = (float)vibrato * duration;
									num83 = ((num84 == num84) ? ((!(num84 < 2.1474836E+09f)) ? int.MaxValue : ((num84 > -2.1474836E+09f) ? ((int)num84) : int.MinValue)) : 0);
								}
								int num85;
								if (num83 > 2)
								{
									if ((float)vibrato * duration == float.PositiveInfinity)
									{
										num85 = int.MinValue;
									}
									else
									{
										float num86 = (float)vibrato * duration;
										num85 = ((num86 == num86) ? ((!(num86 < 2.1474836E+09f)) ? int.MaxValue : ((num86 > -2.1474836E+09f) ? ((int)num86) : int.MinValue)) : 0);
									}
								}
								else
								{
									num85 = 2;
								}
								num87 = num82 - num / (float)num85;
							}
							else
							{
								num87 = num37;
							}
							num34 = num81 * num87;
							num35 = num80;
							num36 = num72;
							num37 = num64;
							maxInclusive = randomness;
						}
						else
						{
							float num93;
							if (fadeOut)
							{
								float num88 = num37;
								int num89;
								if ((float)vibrato * duration == float.PositiveInfinity)
								{
									num89 = int.MinValue;
								}
								else
								{
									float num90 = (float)vibrato * duration;
									num89 = ((num90 == num90) ? ((!(num90 < 2.1474836E+09f)) ? int.MaxValue : ((num90 > -2.1474836E+09f) ? ((int)num90) : int.MinValue)) : 0);
								}
								int num91;
								if (num89 > 2)
								{
									if ((float)vibrato * duration == float.PositiveInfinity)
									{
										num91 = int.MinValue;
									}
									else
									{
										float num92 = (float)vibrato * duration;
										num91 = ((num92 == num92) ? ((!(num92 < 2.1474836E+09f)) ? int.MaxValue : ((num92 > -2.1474836E+09f) ? ((int)num92) : int.MinValue)) : 0);
									}
								}
								else
								{
									num91 = 2;
								}
								num93 = num88 - num / (float)num91;
							}
							else
							{
								num93 = num37;
							}
							num37 = num93;
							maxInclusive = randomness;
						}
					}
					else
					{
						array2[(nint)num38] = ((!ignoreZAxis) ? (global::UnityEngine.Quaternion.AngleAxis(UnityEngine.Random.Range(-randomness, maxInclusive), global::UnityEngine.Vector3.up) * global::DG.Tweening.Core.Utils.Vector3FromAngle(num29, num37)) : global::DG.Tweening.Core.Utils.Vector3FromAngle(num29, num37));
						float num99;
						if (fadeOut)
						{
							float num94 = num37;
							int num95;
							if ((float)vibrato * duration == float.PositiveInfinity)
							{
								num95 = int.MinValue;
							}
							else
							{
								float num96 = (float)vibrato * duration;
								num95 = ((num96 == num96) ? ((!(num96 < 2.1474836E+09f)) ? int.MaxValue : ((num96 > -2.1474836E+09f) ? ((int)num96) : int.MinValue)) : 0);
							}
							int num97;
							if (num95 > 2)
							{
								if ((float)vibrato * duration == float.PositiveInfinity)
								{
									num97 = int.MinValue;
								}
								else
								{
									float num98 = (float)vibrato * duration;
									num97 = ((num98 == num98) ? ((!(num98 < 2.1474836E+09f)) ? int.MaxValue : ((num98 > -2.1474836E+09f) ? ((int)num98) : int.MinValue)) : 0);
								}
							}
							else
							{
								num97 = 2;
							}
							num99 = num94 - num / (float)num97;
						}
						else
						{
							num99 = num37;
						}
						num37 = num99;
					}
				}
				else
				{
					if ((uint)num38 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num38] = global::UnityEngine.Vector3.zero;
				}
				int num100;
				if ((float)vibrato * duration == float.PositiveInfinity)
				{
					num100 = int.MinValue;
				}
				else
				{
					float num101 = (float)vibrato * duration;
					num100 = ((num101 == num101) ? ((!(num101 < 2.1474836E+09f)) ? int.MaxValue : ((num101 > -2.1474836E+09f) ? ((int)num101) : int.MinValue)) : 0);
				}
				long num102;
				if (num100 > 2)
				{
					if ((float)vibrato * duration == float.PositiveInfinity)
					{
						num102 = 2147483648L;
					}
					else
					{
						float num103 = (float)vibrato * duration;
						num102 = (uint)((num103 == num103) ? ((!(num103 < 2.1474836E+09f)) ? int.MaxValue : ((num103 > -2.1474836E+09f) ? ((int)num103) : int.MinValue)) : 0);
					}
				}
				else
				{
					num102 = 2L;
				}
				if (num102 == num38 + 1L)
				{
					break;
				}
				num38++;
			}
			return ToArray(getter, setter, array2, array).NoFrom().SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake);
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> ToArray(global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, global::UnityEngine.Vector3[] endValues, float[] durations)
		{
			int num = durations.Length;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> tweenerCore;
			if (num == endValues.Length)
			{
				global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[num];
				float[] array2 = new float[num];
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						if ((uint)num2 >= (uint)endValues.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num2] = endValues[(nint)num2];
						if ((uint)num2 >= (uint)durations.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num2 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[(nint)num2] = durations[(nint)num2];
						if ((long)(uint)num * 12L == num2 * 12L + 12L)
						{
							break;
						}
						num2++;
					}
					if (num < 1)
					{
						tweenerCore = ApplyTo<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions>(getter, setter, array, 0f).NoFrom();
						tweenerCore.plugOptions.durations = array2;
					}
					else
					{
						long num3 = 0L;
						float num4 = 0f;
						float num5;
						while (true)
						{
							num5 = array2[(nint)num3];
							if ((uint)num == num3 + 1L)
							{
								break;
							}
							num3++;
							num4 += num5;
						}
						tweenerCore = ApplyTo<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions>(getter, setter, array, num4 + num5).NoFrom();
						tweenerCore.plugOptions.durations = array2;
					}
				}
				else
				{
					tweenerCore = ApplyTo<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions>(getter, setter, array, 0f).NoFrom();
					tweenerCore.plugOptions.durations = array2;
				}
			}
			else
			{
				global::DG.Tweening.Core.Debugger.LogError("To Vector3 array tween: endValues and durations arrays must have the same length");
				tweenerCore = null;
			}
			return tweenerCore;
		}

		internal static global::DG.Tweening.Core.TweenerCore<global::DG.Tweening.Color2, global::DG.Tweening.Color2, global::DG.Tweening.Plugins.Options.ColorOptions> To(global::DG.Tweening.Core.DOGetter<global::DG.Tweening.Color2> getter, global::DG.Tweening.Core.DOSetter<global::DG.Tweening.Color2> setter, Color2 endValue, float duration)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DOTween).TypeHandle);
			return ApplyTo<Color2, Color2, global::DG.Tweening.Plugins.Options.ColorOptions>(getter, setter, endValue, duration);
		}

		public static Sequence Sequence()
		{
			InitCheck();
			Sequence sequence = global::DG.Tweening.Core.TweenManager.GetSequence();
			DG.Tweening.Sequence.Setup(sequence);
			return sequence;
		}

		public static int CompleteAll(bool withCallbacks = false)
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Complete, global::DG.Tweening.Core.Enums.FilterType.All, null, optionalBool: false, (!withCallbacks) ? 0f : 1f);
		}

		public static int Complete(object targetOrId, bool withCallbacks = false)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Complete, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: false, (!withCallbacks) ? 0f : 1f);
			}
			return 0;
		}

		internal static int CompleteAndReturnKilledTot()
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Complete, global::DG.Tweening.Core.Enums.FilterType.All, null, optionalBool: true, 0f);
		}

		internal static int CompleteAndReturnKilledTot(object targetOrId)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Complete, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: true, 0f);
			}
			return 0;
		}

		internal static int CompleteAndReturnKilledTotExceptFor(params object[] excludeTargetsOrIds)
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Complete, global::DG.Tweening.Core.Enums.FilterType.AllExceptTargetsOrIds, null, optionalBool: true, 0f, null, excludeTargetsOrIds);
		}

		public static int FlipAll()
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Flip, global::DG.Tweening.Core.Enums.FilterType.All, null, optionalBool: false, 0f);
		}

		public static int Flip(object targetOrId)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Flip, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: false, 0f);
			}
			return 0;
		}

		public static int GotoAll(float to, bool andPlay = false)
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Goto, global::DG.Tweening.Core.Enums.FilterType.All, null, andPlay, to);
		}

		public static int Goto(object targetOrId, float to, bool andPlay = false)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Goto, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, andPlay, to);
			}
			return 0;
		}

		public static int KillAll(bool complete = false)
		{
			int num = (complete ? CompleteAndReturnKilledTot() : 0);
			return global::DG.Tweening.Core.TweenManager.DespawnAll() + num;
		}

		public static int KillAll(bool complete, params object[] idsOrTargetsToExclude)
		{
			if (idsOrTargetsToExclude != null)
			{
				int num = (complete ? CompleteAndReturnKilledTotExceptFor(idsOrTargetsToExclude) : 0);
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Despawn, global::DG.Tweening.Core.Enums.FilterType.AllExceptTargetsOrIds, null, optionalBool: false, 0f, null, idsOrTargetsToExclude) + num;
			}
			int num2 = (complete ? CompleteAndReturnKilledTot() : 0);
			return global::DG.Tweening.Core.TweenManager.DespawnAll() + num2;
		}

		public static int Kill(object targetOrId, bool complete = false)
		{
			if (targetOrId == null)
			{
				return 0;
			}
			int num = (complete ? CompleteAndReturnKilledTot(targetOrId) : 0);
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Despawn, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: false, 0f) + num;
		}

		public static int PauseAll()
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Pause, global::DG.Tweening.Core.Enums.FilterType.All, null, optionalBool: false, 0f);
		}

		public static int Pause(object targetOrId)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Pause, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: false, 0f);
			}
			return 0;
		}

		public static int PlayAll()
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Play, global::DG.Tweening.Core.Enums.FilterType.All, null, optionalBool: false, 0f);
		}

		public static int Play(object targetOrId)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Play, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: false, 0f);
			}
			return 0;
		}

		public static int Play(object target, object id)
		{
			if (target != null && id != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Play, global::DG.Tweening.Core.Enums.FilterType.TargetAndId, id, optionalBool: false, 0f, target);
			}
			return 0;
		}

		public static int PlayBackwardsAll()
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.PlayBackwards, global::DG.Tweening.Core.Enums.FilterType.All, null, optionalBool: false, 0f);
		}

		public static int PlayBackwards(object targetOrId)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.PlayBackwards, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: false, 0f);
			}
			return 0;
		}

		public static int PlayBackwards(object target, object id)
		{
			if (target != null && id != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.PlayBackwards, global::DG.Tweening.Core.Enums.FilterType.TargetAndId, id, optionalBool: false, 0f, target);
			}
			return 0;
		}

		public static int PlayForwardAll()
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.PlayForward, global::DG.Tweening.Core.Enums.FilterType.All, null, optionalBool: false, 0f);
		}

		public static int PlayForward(object targetOrId)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.PlayForward, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: false, 0f);
			}
			return 0;
		}

		public static int PlayForward(object target, object id)
		{
			if (target != null && id != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.PlayForward, global::DG.Tweening.Core.Enums.FilterType.TargetAndId, id, optionalBool: false, 0f, target);
			}
			return 0;
		}

		public static int RestartAll(bool includeDelay = true)
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Restart, global::DG.Tweening.Core.Enums.FilterType.All, null, includeDelay, 0f);
		}

		public static int Restart(object targetOrId, bool includeDelay = true, float changeDelayTo = -1f)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Restart, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, includeDelay, changeDelayTo);
			}
			return 0;
		}

		public static int Restart(object target, object id, bool includeDelay = true, float changeDelayTo = -1f)
		{
			if (target != null && id != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Restart, global::DG.Tweening.Core.Enums.FilterType.TargetAndId, id, includeDelay, changeDelayTo, target);
			}
			return 0;
		}

		public static int RewindAll(bool includeDelay = true)
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Rewind, global::DG.Tweening.Core.Enums.FilterType.All, null, includeDelay, 0f);
		}

		public static int Rewind(object targetOrId, bool includeDelay = true)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.Rewind, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, includeDelay, 0f);
			}
			return 0;
		}

		public static int SmoothRewindAll()
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.SmoothRewind, global::DG.Tweening.Core.Enums.FilterType.All, null, optionalBool: false, 0f);
		}

		public static int SmoothRewind(object targetOrId)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.SmoothRewind, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: false, 0f);
			}
			return 0;
		}

		public static int TogglePauseAll()
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.TogglePause, global::DG.Tweening.Core.Enums.FilterType.All, null, optionalBool: false, 0f);
		}

		public static int TogglePause(object targetOrId)
		{
			if (targetOrId != null)
			{
				return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.TogglePause, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, optionalBool: false, 0f);
			}
			return 0;
		}

		public static bool IsTweening(object targetOrId, bool alsoCheckIfIsPlaying = false)
		{
			return global::DG.Tweening.Core.TweenManager.FilteredOperation(global::DG.Tweening.Core.Enums.OperationType.IsTweening, global::DG.Tweening.Core.Enums.FilterType.TargetOrId, targetOrId, alsoCheckIfIsPlaying, 0f) > 0;
		}

		public static int TotalPlayingTweens()
		{
			return global::DG.Tweening.Core.TweenManager.TotalPlayingTweens();
		}

		public static global::System.Collections.Generic.List<global::DG.Tweening.Tween> PlayingTweens()
		{
			return global::DG.Tweening.Core.TweenManager.GetActiveTweens(playing: true);
		}

		public static global::System.Collections.Generic.List<global::DG.Tweening.Tween> PausedTweens()
		{
			return global::DG.Tweening.Core.TweenManager.GetActiveTweens(playing: false);
		}

		public static global::System.Collections.Generic.List<global::DG.Tweening.Tween> TweensById(object id, bool playingOnly = false)
		{
			if (id != null)
			{
				return global::DG.Tweening.Core.TweenManager.GetTweensById(id, playingOnly);
			}
			return null;
		}

		public static global::System.Collections.Generic.List<global::DG.Tweening.Tween> TweensByTarget(object target, bool playingOnly = false)
		{
			return global::DG.Tweening.Core.TweenManager.GetTweensByTarget(target, playingOnly);
		}

		private static void InitCheck()
		{
			if (!initialized && global::UnityEngine.Application.isPlaying && !isQuitting)
			{
				AutoInit();
			}
		}

		private static global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> ApplyTo<T1, T2, TPlugOptions>(global::DG.Tweening.Core.DOGetter<T1> getter, global::DG.Tweening.Core.DOSetter<T1> setter, T2 endValue, float duration, global::DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> plugin = null) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			InitCheck();
			global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> tweenerCore = global::DG.Tweening.Core.TweenManager.GetTweener<T1, T2, TPlugOptions>();
			if (!Tweener.Setup(tweenerCore, getter, setter, endValue, duration, plugin))
			{
				global::DG.Tweening.Core.TweenManager.Despawn(tweenerCore);
				tweenerCore = null;
			}
			return tweenerCore;
		}
	}
}
