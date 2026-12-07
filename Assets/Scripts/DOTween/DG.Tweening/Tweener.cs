using System;
using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public abstract class Tweener : Tween
	{
		internal bool hasManuallySetStartValue;

		internal bool isFromAllowed = true;

		internal Tweener()
		{
		}

		public abstract Tweener ChangeStartValue(object newStartValue, float newDuration = -1f);

		public abstract Tweener ChangeEndValue(object newEndValue, float newDuration = -1f, bool snapStartValue = false);

		public abstract Tweener ChangeEndValue(object newEndValue, bool snapStartValue);

		public abstract Tweener ChangeValues(object newStartValue, object newEndValue, float newDuration = -1f);

		internal abstract Tweener SetFrom(bool relative);

		internal static bool Setup<T1, T2, TPlugOptions>(global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, global::DG.Tweening.Core.DOGetter<T1> getter, global::DG.Tweening.Core.DOSetter<T1> setter, T2 endValue, float duration, global::DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> plugin = null) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			if (plugin != null)
			{
				t.tweenPlugin = plugin;
			}
			else if (t.tweenPlugin == null)
			{
				t.tweenPlugin = global::DG.Tweening.Plugins.Core.PluginsManager.GetDefaultPlugin<T1, T2, TPlugOptions>();
				if (t.tweenPlugin == null)
				{
					global::DG.Tweening.Core.Debugger.LogError("No suitable plugin found for this type");
					return false;
				}
			}
			t.getter = getter;
			t.setter = setter;
			t.endValue = endValue;
			t.duration = duration;
			t.autoKill = DOTween.defaultAutoKill;
			t.isRecyclable = DOTween.defaultRecyclable;
			t.easeType = DOTween.defaultEaseType;
			float defaultEaseOvershootOrAmplitude = DOTween.defaultEaseOvershootOrAmplitude;
			float defaultEasePeriod = DOTween.defaultEasePeriod;
			t.easeOvershootOrAmplitude = defaultEaseOvershootOrAmplitude;
			t.easePeriod = defaultEasePeriod;
			t.loopType = DOTween.defaultLoopType;
			t.isPlaying = DOTween.defaultAutoPlay == AutoPlay.All || DOTween.defaultAutoPlay == AutoPlay.AutoPlayTweeners;
			return true;
		}

		internal static float DoUpdateDelay<T1, T2, TPlugOptions>(global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, float elapsed) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			float num = t.delay;
			if (num < elapsed)
			{
				t.elapsedDelay = num;
				t.delayComplete = true;
				return elapsed - num;
			}
			t.elapsedDelay = elapsed;
			return 0f;
		}

		internal static bool DoStartup<T1, T2, TPlugOptions>(global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			global::DG.Tweening.Core.Enums.SpecialStartupMode specialStartupMode = t.specialStartupMode;
			t.startupDone = true;
			if (specialStartupMode != global::DG.Tweening.Core.Enums.SpecialStartupMode.None && !DOStartupSpecials(t))
			{
				return false;
			}
			if (!t.hasManuallySetStartValue)
			{
				global::DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> tweenPlugin = t.tweenPlugin;
				bool useSafeMode = DOTween.useSafeMode;
				global::DG.Tweening.Core.DOGetter<T1> getter = t.getter;
				T2 startValue;
				if (useSafeMode)
				{
					try
					{
						startValue = tweenPlugin.ConvertToStartValue(t, getter());
					}
					catch (global::System.Exception ex)
					{
						if (ex is object)
						{
							return false;
						}
						throw ex;
					}
				}
				else
				{
					startValue = tweenPlugin.ConvertToStartValue(t, getter());
				}
				t.startValue = startValue;
			}
			if (t.isRelative)
			{
				t.tweenPlugin.SetRelativeEndValue(t);
			}
			t.tweenPlugin.SetChangeValue(t);
			DOStartupDurationBased(t);
			if (t.duration <= 0f)
			{
				t.easeType = Ease.INTERNAL_Zero;
			}
			return true;
		}

		internal static Tweener DoChangeStartValue<T1, T2, TPlugOptions>(global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 newStartValue, float newDuration) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			bool flag = t.startupDone;
			t.hasManuallySetStartValue = true;
			t.startValue = newStartValue;
			if (flag)
			{
				if (t.specialStartupMode != global::DG.Tweening.Core.Enums.SpecialStartupMode.None)
				{
					if (!DOStartupSpecials(t))
					{
						return null;
					}
					t.tweenPlugin.SetChangeValue(t);
				}
				else
				{
					t.tweenPlugin.SetChangeValue(t);
				}
			}
			bool flag3;
			if (newDuration > 0f)
			{
				bool flag2 = t.startupDone;
				t.duration = newDuration;
				if (!flag2)
				{
					flag3 = Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate);
					return t;
				}
				DOStartupDurationBased(t);
				flag3 = Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate);
				return t;
			}
			flag3 = Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate);
			return t;
		}

		internal static Tweener DoChangeEndValue<T1, T2, TPlugOptions>(global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 newEndValue, float newDuration, bool snapStartValue) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			bool flag = t.startupDone;
			t.endValue = newEndValue;
			t.isRelative = false;
			if (flag)
			{
				if (t.specialStartupMode != global::DG.Tweening.Core.Enums.SpecialStartupMode.None && !DOStartupSpecials((global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions>)(object)t))
				{
					return null;
				}
				if (snapStartValue)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DOTween).TypeHandle);
					global::DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> tweenPlugin = t.tweenPlugin;
					bool useSafeMode = DOTween.useSafeMode;
					global::DG.Tweening.Core.DOGetter<T1> getter = t.getter;
					T2 startValue;
					if (useSafeMode)
					{
						try
						{
							startValue = tweenPlugin.ConvertToStartValue(t, getter());
						}
						catch (global::System.Exception ex)
						{
							if (ex is object)
							{
								global::DG.Tweening.Core.TweenManager.Despawn(t);
								return null;
							}
							throw ex;
						}
					}
					else
					{
						startValue = tweenPlugin.ConvertToStartValue(t, getter());
					}
					t.startValue = startValue;
				}
				t.tweenPlugin.SetChangeValue(t);
			}
			bool flag3;
			if (newDuration > 0f)
			{
				bool flag2 = t.startupDone;
				t.duration = newDuration;
				if (!flag2)
				{
					flag3 = Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate);
					return t;
				}
				DOStartupDurationBased((global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions>)(object)t);
				flag3 = Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate);
				return t;
			}
			flag3 = Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate);
			return t;
		}

		internal static Tweener DoChangeValues<T1, T2, TPlugOptions>(global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 newStartValue, T2 newEndValue, float newDuration) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			bool flag = t.startupDone;
			t.isFrom = false;
			t.isRelative = false;
			t.startValue = newStartValue;
			t.hasManuallySetStartValue = true;
			t.endValue = newEndValue;
			if (flag)
			{
				if (t.specialStartupMode != global::DG.Tweening.Core.Enums.SpecialStartupMode.None)
				{
					if (!DOStartupSpecials(t))
					{
						return null;
					}
					t.tweenPlugin.SetChangeValue(t);
				}
				else
				{
					t.tweenPlugin.SetChangeValue(t);
				}
			}
			bool flag3;
			if (newDuration > 0f)
			{
				bool flag2 = t.startupDone;
				t.duration = newDuration;
				if (!flag2)
				{
					flag3 = Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate);
					return t;
				}
				DOStartupDurationBased(t);
				flag3 = Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate);
				return t;
			}
			flag3 = Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate);
			return t;
		}

		private static bool DOStartupSpecials<T1, T2, TPlugOptions>(global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			bool flag;
			try
			{
				global::DG.Tweening.Core.Enums.SpecialStartupMode specialStartupMode = t.specialStartupMode;
				if ((uint)(specialStartupMode + -1) <= 3u)
				{
					flag = (specialStartupMode + -1) switch
					{
						global::DG.Tweening.Core.Enums.SpecialStartupMode.SetPunch => global::DG.Tweening.Plugins.Core.SpecialPluginsUtils.SetCameraShakePosition(t as global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions>), 
						global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake => global::DG.Tweening.Plugins.Core.SpecialPluginsUtils.SetPunch(t as global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions>), 
						global::DG.Tweening.Core.Enums.SpecialStartupMode.SetLookAt => global::DG.Tweening.Plugins.Core.SpecialPluginsUtils.SetShake(t as global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions>), 
						_ => global::DG.Tweening.Plugins.Core.SpecialPluginsUtils.SetLookAt(t as global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions>), 
					};
					goto IL_027b;
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is object)
				{
					return false;
				}
				throw ex;
			}
			return true;
			IL_027b:
			if (flag)
			{
				return true;
			}
			return false;
		}

		private static void DOStartupDurationBased<T1, T2, TPlugOptions>(global::DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t) where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			if (t.isSpeedBased)
			{
				t.duration = t.tweenPlugin.GetSpeedBasedDuration(options: t.plugOptions, unitsXSecond: t.duration, changeValue: t.changeValue);
			}
			int num = t.loops;
			t.fullDuration = (((uint)num >> 31 << 31 != 0) ? float.PositiveInfinity : (t.duration * (float)num));
		}
	}
}
