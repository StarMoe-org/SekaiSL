using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;

namespace DG.Tweening
{
	public sealed class Sequence : Tween
	{
		internal readonly global::System.Collections.Generic.List<global::DG.Tweening.Tween> sequencedTweens = new global::System.Collections.Generic.List<global::DG.Tweening.Tween>();

		private readonly global::System.Collections.Generic.List<global::DG.Tweening.Core.ABSSequentiable> _sequencedObjs = new global::System.Collections.Generic.List<global::DG.Tweening.Core.ABSSequentiable>();

		internal float lastTweenInsertTime;

		internal Sequence()
		{
			tweenType = TweenType.Sequence;
			Reset();
		}

		internal static Sequence DoPrepend(Sequence inSequence, Tween t)
		{
			int num = t.loops;
			if (num == -1)
			{
				t.loops = 1;
				num = 1;
			}
			float num2 = t.duration;
			float num3 = t.delay;
			float num4 = inSequence.duration;
			global::System.Collections.Generic.List<global::DG.Tweening.Core.ABSSequentiable> sequencedObjs = inSequence._sequencedObjs;
			inSequence.duration = num3 + num2 * (float)num + num4;
			int count = sequencedObjs.Count;
			if (count >= 1)
			{
				int num5 = 0;
				while (true)
				{
					global::DG.Tweening.Core.ABSSequentiable aBSSequentiable = sequencedObjs[num5];
					float num6 = aBSSequentiable.sequencedPosition;
					float num7 = aBSSequentiable.sequencedEndPosition;
					aBSSequentiable.sequencedPosition = num3 + num2 * (float)num + num6;
					aBSSequentiable.sequencedEndPosition = num3 + num2 * (float)num + num7;
					if (count == num5 + 1)
					{
						break;
					}
					sequencedObjs = inSequence._sequencedObjs;
					num5++;
				}
				return DoInsert(inSequence, t, 0f);
			}
			return DoInsert(inSequence, t, 0f);
		}

		internal static Sequence DoInsert(Sequence inSequence, Tween t, float atPosition)
		{
			global::DG.Tweening.Core.TweenManager.AddActiveTweenToSequence(t);
			float num = t.delay;
			inSequence.lastTweenInsertTime = num + atPosition;
			t.sequenceParent = inSequence;
			t.creationLocked = true;
			t.isSequenced = true;
			int num2 = t.loops;
			if (num2 == -1)
			{
				t.loops = 1;
				num2 = 1;
			}
			float num3 = t.duration;
			t.elapsedDelay = 0f;
			t.delay = 0f;
			t.delayComplete = true;
			t.isSpeedBased = false;
			t.autoKill = false;
			t.sequencedPosition = num + atPosition;
			t.sequencedEndPosition = num + atPosition + num3 * (float)num2;
			if (num + atPosition + num3 * (float)num2 > inSequence.duration)
			{
				inSequence.duration = num + atPosition + num3 * (float)num2;
			}
			inSequence._sequencedObjs.Add(t);
			inSequence.sequencedTweens.Add(t);
			return inSequence;
		}

		internal static Sequence DoAppendInterval(Sequence inSequence, float interval)
		{
			inSequence.duration = (inSequence.lastTweenInsertTime = inSequence.duration) + interval;
			return inSequence;
		}

		internal static Sequence DoPrependInterval(Sequence inSequence, float interval)
		{
			float num = inSequence.duration;
			global::System.Collections.Generic.List<global::DG.Tweening.Core.ABSSequentiable> sequencedObjs = inSequence._sequencedObjs;
			inSequence.lastTweenInsertTime = 0f;
			inSequence.duration = num + interval;
			int count = sequencedObjs.Count;
			if (count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					global::DG.Tweening.Core.ABSSequentiable aBSSequentiable = sequencedObjs[num2];
					float num3 = aBSSequentiable.sequencedPosition;
					float num4 = aBSSequentiable.sequencedEndPosition;
					aBSSequentiable.sequencedPosition = num3 + interval;
					aBSSequentiable.sequencedEndPosition = num4 + interval;
					if (count == num2 + 1)
					{
						break;
					}
					sequencedObjs = inSequence._sequencedObjs;
					num2++;
				}
				return inSequence;
			}
			return inSequence;
		}

		internal static Sequence DoInsertCallback(Sequence inSequence, TweenCallback callback, float atPosition)
		{
			inSequence.lastTweenInsertTime = atPosition;
			global::DG.Tweening.Core.SequenceCallback sequenceCallback = new global::DG.Tweening.Core.SequenceCallback(atPosition, callback);
			sequenceCallback.sequencedPosition = atPosition;
			sequenceCallback.sequencedEndPosition = atPosition;
			inSequence._sequencedObjs.Add(sequenceCallback);
			if (inSequence.duration < atPosition)
			{
				inSequence.duration = atPosition;
			}
			return inSequence;
		}

		internal override void Reset()
		{
			base.Reset();
			global::System.Collections.Generic.List<global::DG.Tweening.Tween> list = sequencedTweens;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<global::DG.Tweening.Core.ABSSequentiable> sequencedObjs = _sequencedObjs;
			int count2 = sequencedObjs.Count;
			sequencedObjs.Clear();
			lastTweenInsertTime = 0f;
		}

		internal override bool Validate()
		{
			global::System.Collections.Generic.List<global::DG.Tweening.Tween> list = sequencedTweens;
			int count = list.Count;
			bool flag;
			if (count >= 1)
			{
				int num = 1;
				flag = true;
				while (list[num + -1].Validate())
				{
					if (count == num)
					{
						return num >= count;
					}
					list = sequencedTweens;
					int num2 = num + 1;
					flag = num < count;
					num = num2;
				}
			}
			else
			{
				flag = false;
			}
			return !flag;
		}

		internal override bool Startup()
		{
			return DoStartup(this);
		}

		internal override bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, global::DG.Tweening.Core.Enums.UpdateMode updateMode, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			return DoApplyTween(this, prevPosition, prevCompletedLoops, newCompletedSteps, useInversePosition, updateMode);
		}

		internal static void Setup(Sequence s)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DOTween).TypeHandle);
			if (s == null)
			{
				throw new global::System.NullReferenceException();
			}
			s.autoKill = DOTween.defaultAutoKill;
			s.isRecyclable = DOTween.defaultRecyclable;
			s.isPlaying = DOTween.defaultAutoPlay == AutoPlay.All || DOTween.defaultAutoPlay == AutoPlay.AutoPlaySequences;
			LoopType defaultLoopType = DOTween.defaultLoopType;
			s.easeType = Ease.Linear;
			s.loopType = defaultLoopType;
			float defaultEaseOvershootOrAmplitude = DOTween.defaultEaseOvershootOrAmplitude;
			float defaultEasePeriod = DOTween.defaultEasePeriod;
			s.easeOvershootOrAmplitude = defaultEaseOvershootOrAmplitude;
			s.easePeriod = defaultEasePeriod;
		}

		internal static bool DoStartup(Sequence s)
		{
			if (s.sequencedTweens.Count == 0 && s._sequencedObjs.Count == 0 && s.onComplete == null && s.onKill == null && s.onPause == null && s.onPlay == null && s.onRewind == null && s.onStart == null && s.onStepComplete == null && s.onUpdate == null)
			{
				return false;
			}
			int num = s.loops;
			s.startupDone = true;
			s.fullDuration = (((uint)num >> 31 << 31 != 0) ? float.PositiveInfinity : (s.duration * (float)num));
			s._sequencedObjs.Sort(SortSequencedObjs);
			if (s.isRelative)
			{
				global::System.Collections.Generic.List<global::DG.Tweening.Tween> list = s.sequencedTweens;
				int count = list.Count;
				if (count < 1)
				{
					return true;
				}
				int num2 = 0;
				while (true)
				{
					Tween tween = list[num2];
					if (!s.isBlendable)
					{
						s.sequencedTweens[num2].isRelative = true;
					}
					if (count + -1 == num2)
					{
						break;
					}
					list = s.sequencedTweens;
					num2++;
				}
				return true;
			}
			return true;
		}

		internal static bool DoApplyTween(Sequence s, float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, global::DG.Tweening.Core.Enums.UpdateMode updateMode)
		{
			Ease ease = s.easeType;
			float num = s.position;
			float num2;
			if (ease == Ease.Linear)
			{
				num2 = prevPosition;
			}
			else
			{
				float num3 = s.duration;
				float num4 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(ease, s.customEase, prevPosition, num3, s.easeOvershootOrAmplitude, s.easePeriod);
				float num5 = s.duration;
				float num6 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(s.easeType, s.customEase, num, num5, s.easeOvershootOrAmplitude, s.easePeriod);
				num2 = num3 * num4;
				num = num5 * num6;
			}
			LoopType loopType = s.loopType;
			int num7 = ((loopType == LoopType.Yoyo) ? ((!(num2 < s.duration)) ? ((prevCompletedLoops & 1) ^ 1) : (prevCompletedLoops & 1)) : 0);
			bool flag = s.isBackwards;
			bool prevPosIsInverse;
			if (newCompletedSteps < 1)
			{
				prevPosIsInverse = (flag ? (num7 == 0) : (num7 != 0));
			}
			else
			{
				if (updateMode == global::DG.Tweening.Core.Enums.UpdateMode.Update)
				{
					int num8 = s.completedLoops;
					float num9 = s.position;
					bool flag2 = (flag ? (num7 == 0) : (num7 != 0));
					float num10 = num2;
					float num11 = 0f;
					bool flag3 = flag2;
					int num12 = 0;
					LoopType loopType2;
					while (true)
					{
						if (num12 != 0)
						{
							num10 = ((num12 == 0) ? num10 : num11);
						}
						else if (!flag3)
						{
							num10 = ((num12 == 0) ? num10 : num11);
						}
						else if (!s.isBackwards)
						{
							num10 = s.duration - num10;
						}
						num11 = ((!flag3) ? s.duration : 0f);
						if (ApplyInternalCycle(s, num10, num11, global::DG.Tweening.Core.Enums.UpdateMode.Update, useInversePosition, flag3, multiCycleStep: true))
						{
							return true;
						}
						loopType2 = s.loopType;
						if (newCompletedSteps == num12 + 1)
						{
							break;
						}
						int num13 = num12 + 1;
						flag3 = ((loopType2 != LoopType.Yoyo) ? flag3 : (!flag3));
						num12 = num13;
					}
					if (num8 == s.completedLoops)
					{
						if (global::System.Math.Abs(num9 - s.position) > float.Epsilon)
						{
							return !s.active;
						}
						bool flag4 = s.isComplete;
						if (newCompletedSteps == 1)
						{
							if (flag4)
							{
								return false;
							}
						}
						else if (flag4)
						{
							prevPosIsInverse = ((loopType2 != LoopType.Yoyo) ? flag3 : (!flag3));
							goto IL_0815;
						}
						num2 = (useInversePosition ? s.duration : 0f);
						if (num11 > 0f && s.loopType == LoopType.Restart)
						{
							bool flag5 = ApplyInternalCycle(s, s.duration, 0f, global::DG.Tweening.Core.Enums.UpdateMode.Goto, useInverse: false, prevPosIsInverse: false);
						}
						if (!useInversePosition)
						{
							prevPosIsInverse = ((loopType2 != LoopType.Yoyo) ? flag3 : (!flag3));
						}
						else
						{
							float num14 = s.duration;
							prevPosIsInverse = ((loopType2 != LoopType.Yoyo) ? flag3 : (!flag3));
							num = num14 - num;
						}
						return ApplyInternalCycle(s, num2, num, updateMode, useInversePosition, prevPosIsInverse);
					}
					return !s.active;
				}
				if ((newCompletedSteps & 1) == 0)
				{
					prevPosIsInverse = (flag ? (num7 == 0) : (num7 != 0));
				}
				else if (loopType != LoopType.Yoyo)
				{
					prevPosIsInverse = (flag ? (num7 == 0) : (num7 != 0));
				}
				else
				{
					float num15 = s.duration - num2;
					prevPosIsInverse = !(flag ? (num7 == 0) : (num7 != 0));
					num2 = num15;
				}
			}
			IL_0815:
			if (useInversePosition)
			{
				float num14 = s.duration;
				num2 = num14 - num2;
				num = num14 - num;
			}
			return ApplyInternalCycle(s, num2, num, updateMode, useInversePosition, prevPosIsInverse);
		}

		private static bool ApplyInternalCycle(Sequence s, float fromPos, float toPos, global::DG.Tweening.Core.Enums.UpdateMode updateMode, bool useInverse, bool prevPosIsInverse, bool multiCycleStep = false)
		{
			float num38 = default;
			float num13 = default;
			int count = s._sequencedObjs.Count;
			if (toPos < fromPos)
			{
				if (count + -1 >= 0)
				{
					int num = count + -1;
					while (s.active)
					{
						global::DG.Tweening.Core.ABSSequentiable aBSSequentiable = s._sequencedObjs[num];
						Tween tween;
						int num10;
						int num12;
						if (!(aBSSequentiable.sequencedEndPosition < toPos))
						{
							float num2 = aBSSequentiable.sequencedPosition;
							if (!(num2 > fromPos))
							{
								if (aBSSequentiable.tweenType == TweenType.Callback)
								{
									if (updateMode == global::DG.Tweening.Core.Enums.UpdateMode.Update && prevPosIsInverse)
									{
										bool flag = Tween.OnTweenCallback(aBSSequentiable.onStart);
									}
								}
								else
								{
									if (!(aBSSequentiable is Tween))
									{
										throw new global::System.InvalidCastException();
									}
									tween = aBSSequentiable as Tween;
									if (tween.startupDone)
									{
										tween.isBackwards = true;
										float num3 = toPos - num2;
										float num4 = 0f;
										float num5 = num3;
										uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
										uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
										if (global::DG.Tweening.Core.TweenManager.Goto(tween, (num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 > num4)) ? num4 : num5))))), andPlay: false, updateMode))
										{
											return true;
										}
										if (multiCycleStep && tween.tweenType == TweenType.Sequence)
										{
											float num8 = s.position;
											int num9 = s.completedLoops;
											if (!(num8 <= 0f))
											{
												if (num9 == 0)
												{
													num10 = (s.isBackwards ? 1 : 0);
													num12 = 1;
													goto IL_04fd;
												}
											}
											else if (num9 == 0)
											{
												tween.position = 0f;
												goto IL_063c;
											}
											bool flag2 = s.isBackwards;
											if (flag2)
											{
												int num11 = s.loops;
												if (num9 < num11)
												{
													num10 = 1;
													num12 = 1;
													goto IL_04fd;
												}
												num12 = ((num11 == -1) ? 1 : 0) & 1;
												num10 = 1;
											}
											else
											{
												num10 = 0;
												num12 = (flag2 ? 1 : 0);
											}
											goto IL_04fd;
										}
									}
								}
							}
						}
						IL_063c:
						if (num + -1 >= 0)
						{
							num += -1;
							continue;
						}
						return false;
						IL_0615:
						tween.position = num13;
						goto IL_063c;
						IL_04fd:
						bool flag3 = tween.isBackwards;
						if (num10 != 0 && !useInverse)
						{
							if ((flag3 ? (num12 == 0) : (num12 != 0)) != useInverse != prevPosIsInverse)
							{
								num13 = tween.duration;
								goto IL_0615;
							}
							num13 = 0f;
						}
						else
						{
							if ((flag3 ? (num12 == 0) : (num12 != 0)) == useInverse)
							{
								num13 = tween.duration;
								goto IL_0615;
							}
							num13 = 0f;
						}
						goto IL_0615;
					}
					return true;
				}
				return false;
			}
			if (count < 1)
			{
				return false;
			}
			int num14 = 0;
			while (true)
			{
				if (!s.active)
				{
					return true;
				}
				global::DG.Tweening.Core.ABSSequentiable aBSSequentiable2 = s._sequencedObjs[num14];
				float num15 = aBSSequentiable2.sequencedPosition;
				Tween tween2;
				int num35;
				int num36;
				if (!(num15 > toPos))
				{
					float num16 = aBSSequentiable2.sequencedEndPosition;
					if (!(num16 < fromPos))
					{
						if (aBSSequentiable2.tweenType == TweenType.Callback)
						{
							if (updateMode == global::DG.Tweening.Core.Enums.UpdateMode.Update)
							{
								bool flag4 = s.isBackwards;
								if ((!flag4 && !useInverse && !prevPosIsInverse) || (flag4 && useInverse && !prevPosIsInverse))
								{
									bool flag5 = Tween.OnTweenCallback(aBSSequentiable2.onStart);
								}
							}
						}
						else
						{
							if (!(aBSSequentiable2 is Tween))
							{
								throw new global::System.InvalidCastException();
							}
							tween2 = aBSSequentiable2 as Tween;
							float num22;
							if (!(num16 <= toPos))
							{
								float num17 = toPos - num15;
								float num18 = 0f;
								float num19 = num17;
								uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
								uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
								num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 > num18)) ? num18 : num19))))));
							}
							else
							{
								if (!tween2.startupDone)
								{
									global::DG.Tweening.Core.TweenManager.ForceInit(tween2, isSequenced: true);
								}
								num22 = tween2.fullDuration;
								float num23 = toPos - num15;
								float num24 = 0f;
								float num25 = num23;
								uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
								uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
								if (!(((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 & num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 > num24)) ? num24 : num25)))))) < num22))
								{
									float num28 = toPos - num15;
									float num29 = 0f;
									float num30 = num28;
									uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
									uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
									num22 = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 > num29)) ? num29 : num30))))));
								}
							}
							tween2.isBackwards = false;
							if (global::DG.Tweening.Core.TweenManager.Goto(tween2, num22, andPlay: false, updateMode))
							{
								return true;
							}
							if (multiCycleStep && tween2.tweenType == TweenType.Sequence)
							{
								float num33 = s.position;
								int num34 = s.completedLoops;
								if (!(num33 <= 0f))
								{
									if (num34 == 0)
									{
										num35 = (s.isBackwards ? 1 : 0);
										num36 = 1;
										goto IL_0ec5;
									}
								}
								else if (num34 == 0)
								{
									tween2.position = 0f;
									goto IL_1004;
								}
								if (s.isBackwards)
								{
									num35 = 1;
									num36 = 0;
								}
								else
								{
									int num37 = s.loops;
									if (num34 < num37)
									{
										num35 = 0;
										num36 = 1;
										goto IL_0ec5;
									}
									num36 = ((num37 == -1) ? 1 : 0) & 1;
									num35 = 0;
								}
								goto IL_0ec5;
							}
						}
					}
				}
				IL_1004:
				if (count == num14 + 1)
				{
					break;
				}
				num14++;
				continue;
				IL_0fdd:
				tween2.position = num38;
				goto IL_1004;
				IL_0ec5:
				bool flag6 = tween2.isBackwards;
				if (num35 != 0 && !useInverse)
				{
					if ((flag6 ? (num36 == 0) : (num36 != 0)) != useInverse != prevPosIsInverse)
					{
						num38 = tween2.duration;
						goto IL_0fdd;
					}
					num38 = 0f;
				}
				else
				{
					if ((flag6 ? (num36 == 0) : (num36 != 0)) == useInverse)
					{
						num38 = tween2.duration;
						goto IL_0fdd;
					}
					num38 = 0f;
				}
				goto IL_0fdd;
			}
			return false;
		}

		private static int SortSequencedObjs(global::DG.Tweening.Core.ABSSequentiable a, global::DG.Tweening.Core.ABSSequentiable b)
		{
			float num = a.sequencedPosition;
			float num2 = b.sequencedPosition;
			if (num > num2)
			{
				return 1;
			}
			if (num < num2)
			{
				return -1;
			}
			return 0;
		}
	}
}
