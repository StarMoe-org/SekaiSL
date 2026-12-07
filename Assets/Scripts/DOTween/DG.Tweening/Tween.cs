using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;

namespace DG.Tweening
{
	public abstract class Tween : global::DG.Tweening.Core.ABSSequentiable
	{
		public float timeScale;

		public bool isBackwards;

		public object id;

		public object target;

		internal UpdateType updateType;

		internal bool isIndependentUpdate;

		internal TweenCallback onPlay;

		internal TweenCallback onPause;

		internal TweenCallback onRewind;

		internal TweenCallback onUpdate;

		internal TweenCallback onStepComplete;

		internal TweenCallback onComplete;

		internal TweenCallback onKill;

		internal TweenCallback<int> onWaypointChange;

		internal bool isFrom;

		internal bool isBlendable;

		internal bool isRecyclable;

		internal bool isSpeedBased;

		internal bool autoKill;

		internal float duration;

		internal int loops;

		internal LoopType loopType;

		internal float delay;

		internal bool isRelative;

		internal Ease easeType;

		internal EaseFunction customEase;

		public float easeOvershootOrAmplitude;

		public float easePeriod;

		internal global::System.Type typeofT1;

		internal global::System.Type typeofT2;

		internal global::System.Type typeofTPlugOptions;

		internal bool active;

		internal bool isSequenced;

		internal Sequence sequenceParent;

		internal int activeId = -1;

		internal global::DG.Tweening.Core.Enums.SpecialStartupMode specialStartupMode;

		internal bool creationLocked;

		internal bool startupDone;

		internal bool playedOnce;

		internal float position;

		internal float fullDuration;

		internal int completedLoops;

		internal bool isPlaying;

		internal bool isComplete;

		internal float elapsedDelay;

		internal bool delayComplete = true;

		internal int miscInt = -1;

		public float fullPosition
		{
			get
			{
				return this.Elapsed();
			}
			set
			{
				this.Goto(value, isPlaying);
			}
		}

		internal virtual void Reset()
		{
			isBackwards = false;
			timeScale = 1f;
			id = null;
			isIndependentUpdate = false;
			onKill = null;
			onStepComplete = null;
			onComplete = null;
			onUpdate = null;
			onRewind = null;
			onPlay = null;
			onStart = null;
			onWaypointChange = null;
			target = null;
			isFrom = false;
			isBlendable = false;
			isSpeedBased = false;
			delay = 0f;
			isRelative = false;
			duration = 0f;
			loops = 1;
			customEase = null;
			sequenceParent = null;
			isSequenced = false;
			elapsedDelay = 0f;
			specialStartupMode = global::DG.Tweening.Core.Enums.SpecialStartupMode.None;
			creationLocked = false;
			startupDone = false;
			playedOnce = false;
			position = 0f;
			fullDuration = 0f;
			completedLoops = 0;
			isPlaying = false;
			isComplete = false;
			delayComplete = true;
			miscInt = -1;
		}

		internal abstract bool Validate();

		internal virtual float UpdateDelay(float elapsed)
		{
			return 0f;
		}

		internal abstract bool Startup();

		internal abstract bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, global::DG.Tweening.Core.Enums.UpdateMode updateMode, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice);

		internal static bool DoGoto(Tween t, float toPosition, int toCompletedLoops, global::DG.Tweening.Core.Enums.UpdateMode updateMode)
		{
			float num;
			int num2;
			bool flag3;
			int num6;
			bool flag5;
			sbyte useInversePosition;
			global::DG.Tweening.Core.Enums.UpdateNotice updateNotice;
			if (t.startupDone || t.Startup())
			{
				if (updateMode == global::DG.Tweening.Core.Enums.UpdateMode.Update && !t.playedOnce)
				{
					TweenCallback tweenCallback = t.onStart;
					t.playedOnce = true;
					if (tweenCallback != null)
					{
						bool flag = OnTweenCallback(tweenCallback);
						if (!t.active)
						{
							return true;
						}
					}
					TweenCallback tweenCallback2 = t.onPlay;
					if (tweenCallback2 != null)
					{
						bool flag2 = OnTweenCallback(tweenCallback2);
						if (!t.active)
						{
							return true;
						}
					}
				}
				num = t.position;
				num2 = t.completedLoops;
				flag3 = t.isComplete;
				int num3 = t.loops;
				t.completedLoops = toCompletedLoops;
				int num4;
				bool flag4;
				if (num3 == -1)
				{
					num4 = (flag3 ? 1 : 0);
					flag4 = flag3;
				}
				else
				{
					t.isComplete = num3 == toCompletedLoops;
					uint num5 = ((num3 == toCompletedLoops) ? 1u : 0u) & 1u;
					flag4 = num3 == toCompletedLoops;
					num4 = (int)num5;
				}
				num6 = ((updateMode != global::DG.Tweening.Core.Enums.UpdateMode.Update) ? ((t.tweenType == TweenType.Sequence) ? ((num2 - toCompletedLoops < 0) ? (-(num2 - toCompletedLoops)) : (num2 - toCompletedLoops)) : 0) : ((!t.isBackwards) ? ((toCompletedLoops > num2) ? (toCompletedLoops - num2) : 0) : (((num2 <= toCompletedLoops) ? ((toPosition <= 0f) ? ((((!(num <= 0f)) ? 1 : 0) & 1) | (((num2 > 0) ? 1 : 0) & 1)) : 0) : (num2 - toCompletedLoops)) - ((flag3 ? 1 : 0) & 1))));
				float num7 = t.duration;
				t.position = toPosition;
				float num8 = ((!(num7 < toPosition)) ? ((toPosition <= 0f) ? (t.position = ((num4 != 0 || toCompletedLoops >= 1) ? num7 : 0f)) : toPosition) : (t.position = num7));
				flag5 = t.isPlaying;
				if (flag5)
				{
					t.isPlaying = (byte)((!t.isBackwards) ? ((sbyte)((flag4 ? 1u : 0u) ^ 1u)) : ((sbyte)((byte)(((toCompletedLoops != 0) ? 1 : 0) & 1) | (byte)(((!(num8 <= 0f)) ? 1 : 0) & 1)))) != 0;
				}
				LoopType loopType = t.loopType;
				if (loopType == LoopType.Yoyo)
				{
					useInversePosition = ((!(num8 < num7)) ? ((sbyte)((byte)(toCompletedLoops & 1) ^ (byte)1)) : ((sbyte)(byte)(toCompletedLoops & 1)));
					if (!(!(num <= 0f) | (num2 > 0)))
					{
						updateNotice = global::DG.Tweening.Core.Enums.UpdateNotice.None;
						goto IL_06f3;
					}
				}
				else
				{
					if (!(!(num <= 0f) | (num2 > 0)))
					{
						useInversePosition = 0;
						updateNotice = global::DG.Tweening.Core.Enums.UpdateNotice.None;
						goto IL_06f3;
					}
					useInversePosition = 0;
				}
				if (num2 != toCompletedLoops && loopType == LoopType.Restart)
				{
					updateNotice = global::DG.Tweening.Core.Enums.UpdateNotice.RewindStep;
					goto IL_06f3;
				}
				if (toCompletedLoops > 0)
				{
					updateNotice = global::DG.Tweening.Core.Enums.UpdateNotice.None;
				}
				else
				{
					if (num8 <= 0f)
					{
						updateNotice = global::DG.Tweening.Core.Enums.UpdateNotice.RewindStep;
						goto IL_06f3;
					}
					updateNotice = global::DG.Tweening.Core.Enums.UpdateNotice.None;
				}
			}
			else
			{
				return true;
			}
			IL_06f3:
			if (t.ApplyTween(num, num2, num6, (byte)useInversePosition != 0, updateMode, updateNotice))
			{
				return true;
			}
			if (updateMode != global::DG.Tweening.Core.Enums.UpdateMode.IgnoreOnUpdate)
			{
				TweenCallback tweenCallback3 = t.onUpdate;
				if (tweenCallback3 != null)
				{
					bool flag6 = OnTweenCallback(tweenCallback3);
				}
			}
			if (t.position <= 0f && t.completedLoops <= 0 && (!(num <= 0f) | (num2 > 0)))
			{
				TweenCallback tweenCallback4 = t.onRewind;
				if (tweenCallback4 != null)
				{
					bool flag7 = OnTweenCallback(tweenCallback4);
				}
			}
			if (num6 >= 1 && updateMode == global::DG.Tweening.Core.Enums.UpdateMode.Update)
			{
				TweenCallback tweenCallback5 = t.onStepComplete;
				if (tweenCallback5 != null)
				{
					bool flag8 = OnTweenCallback(tweenCallback5);
					if (num6 != 1)
					{
						int num9 = num6 + -1;
						while (true)
						{
							bool flag9 = OnTweenCallback(t.onStepComplete);
							if (num9 == 1)
							{
								break;
							}
							num9 += -1;
						}
					}
				}
			}
			if (t.isComplete && !flag3)
			{
				TweenCallback tweenCallback6 = t.onComplete;
				if (tweenCallback6 != null)
				{
					bool flag10 = OnTweenCallback(tweenCallback6);
				}
			}
			if (((flag5 ? 1 : 0) & ((t.isPlaying ? 1 : 0) ^ 0xFF)) != 0 && (!t.isComplete || !t.autoKill))
			{
				TweenCallback tweenCallback7 = t.onPause;
				if (tweenCallback7 != null)
				{
					bool flag11 = OnTweenCallback(tweenCallback7);
				}
			}
			if (t.autoKill)
			{
				return t.isComplete;
			}
			return false;
		}

		internal static bool OnTweenCallback(TweenCallback callback)
		{
			if (DOTween.useSafeMode)
			{
				try
				{
					callback();
				}
				catch (global::System.Exception ex)
				{
					global::DG.Tweening.Core.Debugger.LogWarning("An error inside a tween callback was silently taken care of > " + ex.Message + "\n\n" + ex.StackTrace + "\n\n");
					return false;
				}
			}
			else
			{
				callback();
			}
			return true;
		}

		internal static bool OnTweenCallback<T>(TweenCallback<T> callback, T param)
		{
			bool useSafeMode = DOTween.useSafeMode;
			if (useSafeMode)
			{
				try
				{
					if (callback == null)
					{
						throw new global::System.NullReferenceException();
					}
					callback(param);
				}
				catch (global::System.Exception ex)
				{
					global::DG.Tweening.Core.Debugger.LogWarning("An error inside a tween callback was silently taken care of > " + ex.Message);
					return false;
				}
			}
			else
			{
				if (callback == null)
				{
					throw new global::System.NullReferenceException();
				}
				callback(param);
			}
			return true;
		}
	}
}
