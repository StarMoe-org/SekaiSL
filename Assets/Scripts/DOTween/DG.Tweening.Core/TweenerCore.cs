using System;
using System.Runtime.CompilerServices;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Core
{
	public class TweenerCore<T1, T2, TPlugOptions> : global::DG.Tweening.Tweener where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
	{
		public T2 startValue;

		public T2 endValue;

		public T2 changeValue;

		public TPlugOptions plugOptions;

		public DOGetter<T1> getter;

		public DOSetter<T1> setter;

		internal global::DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> tweenPlugin;

		private const string _TxtCantChangeSequencedValues = "You cannot change the values of a tween contained inside a Sequence";

		internal TweenerCore()
		{
			typeofT1 = typeof(T1);
			typeofT2 = typeof(T2);
			typeofTPlugOptions = typeof(TPlugOptions);
			tweenType = global::DG.Tweening.TweenType.Tweener;
			Reset();
		}

		public override global::DG.Tweening.Tweener ChangeStartValue(object newStartValue, float newDuration = -1f)
		{
			if (isSequenced)
			{
				if (Debugger.logPriority >= 1)
				{
					Debugger.LogWarning("You cannot change the values of a tween contained inside a Sequence");
				}
			}
			else
			{
				global::System.Type type = newStartValue.GetType();
				if ((object)type == typeofT2)
				{
					return global::DG.Tweening.Tweener.DoChangeStartValue(this, (T2)newStartValue, newDuration);
				}
				if (Debugger.logPriority >= 1)
				{
					object[] array = new object[5];
					string text;
					if ("ChangeStartValue: incorrect newStartValue type (is " != null)
					{
						if (!("ChangeStartValue: incorrect newStartValue type (is " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text = "ChangeStartValue: incorrect newStartValue type (is ";
					}
					else
					{
						text = null;
					}
					array[0] = text;
					array[1] = type;
					string text2;
					if (", should be " != null)
					{
						if (!(", should be " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text2 = ", should be ";
					}
					else
					{
						text2 = null;
					}
					array[2] = text2;
					array[3] = typeofT2;
					string text3;
					if (")" != null)
					{
						if (!(")" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text3 = ")";
					}
					else
					{
						text3 = null;
					}
					array[4] = text3;
					Debugger.LogWarning(string.Concat(array));
				}
			}
			return this;
		}

		public override global::DG.Tweening.Tweener ChangeEndValue(object newEndValue, bool snapStartValue)
		{
			return ChangeEndValue(newEndValue, -1f, snapStartValue);
		}

		public override global::DG.Tweening.Tweener ChangeEndValue(object newEndValue, float newDuration = -1f, bool snapStartValue = false)
		{
			if (isSequenced)
			{
				if (Debugger.logPriority >= 1)
				{
					Debugger.LogWarning("You cannot change the values of a tween contained inside a Sequence");
				}
			}
			else
			{
				global::System.Type type = newEndValue.GetType();
				if ((object)type == typeofT2)
				{
					return global::DG.Tweening.Tweener.DoChangeEndValue(this, (T2)newEndValue, newDuration, snapStartValue);
				}
				if (Debugger.logPriority >= 1)
				{
					object[] array = new object[5];
					string text;
					if ("ChangeEndValue: incorrect newEndValue type (is " != null)
					{
						if (!("ChangeEndValue: incorrect newEndValue type (is " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text = "ChangeEndValue: incorrect newEndValue type (is ";
					}
					else
					{
						text = null;
					}
					array[0] = text;
					array[1] = type;
					string text2;
					if (", should be " != null)
					{
						if (!(", should be " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text2 = ", should be ";
					}
					else
					{
						text2 = null;
					}
					array[2] = text2;
					array[3] = typeofT2;
					string text3;
					if (")" != null)
					{
						if (!(")" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text3 = ")";
					}
					else
					{
						text3 = null;
					}
					array[4] = text3;
					Debugger.LogWarning(string.Concat(array));
				}
			}
			return this;
		}

		public override global::DG.Tweening.Tweener ChangeValues(object newStartValue, object newEndValue, float newDuration = -1f)
		{
			if (isSequenced)
			{
				if (Debugger.logPriority < 1)
				{
					return this;
				}
				Debugger.LogWarning("You cannot change the values of a tween contained inside a Sequence");
				return this;
			}
			global::System.Type type = newStartValue.GetType();
			global::System.Type type2 = newEndValue.GetType();
			global::System.Type type3 = typeofT2;
			object[] array;
			if ((object)type != type3)
			{
				if (Debugger.logPriority < 1)
				{
					return this;
				}
				array = new object[5];
				string text;
				if ("ChangeValues: incorrect value type (is " != null)
				{
					if (!("ChangeValues: incorrect value type (is " is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text = "ChangeValues: incorrect value type (is ";
				}
				else
				{
					text = null;
				}
				array[0] = text;
				if (type is not null)
				{
					if (!(type is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = type;
				}
				else
				{
					array[1] = type;
				}
			}
			else
			{
				if ((object)type2 == type3)
				{
					return global::DG.Tweening.Tweener.DoChangeValues(this, (T2)newStartValue, (T2)newEndValue, newDuration);
				}
				if (Debugger.logPriority < 1)
				{
					return this;
				}
				array = new object[5];
				string text2;
				if ("ChangeValues: incorrect value type (is " != null)
				{
					if (!("ChangeValues: incorrect value type (is " is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text2 = "ChangeValues: incorrect value type (is ";
				}
				else
				{
					text2 = null;
				}
				array[0] = text2;
				if (type2 is not null)
				{
					if (!(type2 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = type2;
				}
				else
				{
					array[1] = type2;
				}
			}
			string text3;
			if (", should be " != null)
			{
				object obj5 = ", should be ";
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text3 = ", should be ";
			}
			else
			{
				text3 = null;
			}
			array[2] = text3;
			global::System.Type type4 = typeofT2;
			if (type4 is not null)
			{
				object obj6 = type4;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj6)) ? null : obj6) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array[3] = type4;
			string text4;
			if (")" != null)
			{
				object obj7 = ")";
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj7)) ? null : obj7) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text4 = ")";
			}
			else
			{
				text4 = null;
			}
			array[4] = text4;
			Debugger.LogWarning(string.Concat(array));
			return this;
		}

		internal override global::DG.Tweening.Tweener SetFrom(bool relative)
		{
			tweenPlugin.SetFrom(this, relative);
			hasManuallySetStartValue = true;
			return this;
		}

		internal sealed override void Reset()
		{
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Reset();
			tweenPlugin?.Reset(this);
			plugOptions.Reset();
			getter = null;
			setter = null;
			hasManuallySetStartValue = false;
			isFromAllowed = true;
		}

		internal override bool Validate()
		{
			try
			{
				global::UnityEngine.Color color = (global::UnityEngine.Color)(object)getter();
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
		}

		internal override float UpdateDelay(float elapsed)
		{
			return global::DG.Tweening.Tweener.DoUpdateDelay(this, elapsed);
		}

		internal override bool Startup()
		{
			return global::DG.Tweening.Tweener.DoStartup(this);
		}

		internal override bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, global::DG.Tweening.Core.Enums.UpdateMode updateMode, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			float elapsed = ((!useInversePosition) ? position : (duration - position));
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
			global::DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> aBSTweenPlugin = tweenPlugin;
			TPlugOptions options = plugOptions;
			if (!global::DG.Tweening.DOTween.useSafeMode)
			{
				aBSTweenPlugin.EvaluateAndApply(options: options, t: this, isRelative: isRelative, getter: getter, setter: setter, elapsed: elapsed, startValue: startValue, changeValue: changeValue, duration: duration, usingInversePosition: useInversePosition, updateNotice: updateNotice);
			}
			else
			{
				try
				{
					aBSTweenPlugin.EvaluateAndApply(options: options, t: this, isRelative: isRelative, getter: getter, setter: setter, elapsed: elapsed, startValue: startValue, changeValue: changeValue, duration: duration, usingInversePosition: useInversePosition, updateNotice: updateNotice);
				}
				catch (global::System.Exception ex)
				{
					if (ex is object)
					{
						return true;
					}
					throw ex;
				}
			}
			return false;
		}
	}
}
