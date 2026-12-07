using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace CP
{
	public class PlayableAnimator : global::UnityEngine.MonoBehaviour
	{
		public enum InputPlayableUseType
		{
			BuildUp,
			Recycle
		}

		public class AnimationElement
		{
			public global::UnityEngine.Animations.AnimationClipPlayable Playable;

			public int LayerIndex;

			public int InputIndex;
		}

		public class UpdateInfo
		{
			public PlayableUpdateMode UpdateMode;

			public PlayableManualUpdateLevel UpdateLevel;

			public global::System.Collections.Generic.Dictionary<int, float> AnimationSkipTimeTable = new global::System.Collections.Generic.Dictionary<int, float> { { 0, 0f } };

			public float ManualUpdateJitter;
		}

		public class PlayableBlender
		{
			public enum BlendStatus
			{
				Idle,
				Blending,
				OffBlending,
				None
			}

			private int currentIndex;

			private string currentAnimationName = string.Empty;

			private int prevIndex;

			private string prevAnimationName;

			private float blendTargetTime;

			private float blendTime;

			private float blendFadeOutTargetTime;

			private float blendFadeOutTime;

			private int blendForwardIndex;

			private float blendForwardStartWeight;

			private int[] blendBackIndexs;

			private float[] blendBackStartWeight;

			private int blendBackIndexCount;

			private float blendWeight;

			private BlendStatus currentStatus;

			private int nextUseInputIndex;

			private global::System.Collections.Generic.Dictionary<global::CP.PlayableAnimator.PlayableBlender.BlendStatus, global::System.Action> updateActions;

			private global::System.Action currentUpdateAction;

			private global::System.Action[] timeUpdateActions;

			private global::System.Action currentTimeUpdateAction;

			private global::UnityEngine.MonoBehaviour executor;

			private int timeUpdateIndex;

			private float blendTimeScale;

			private int animationLoopCount;

			private UpdateInfo updateInfo;

			private float skippedTime;

			private global::UnityEngine.Animations.AnimationClipPlayable currentAnimationClipPlayable;

			private global::UnityEngine.AnimationClip currentAnimationClip;

			private float skipThresholdTime;

			public global::System.Action<string, int> OnAnimationFinished;

			public int CurrentIndex
			{
				set
				{
					currentIndex = value;
					if ((uint)value >> 31 << 31 == 0)
					{
						currentAnimationClipPlayable = (global::UnityEngine.Animations.AnimationClipPlayable)Mixer.GetInput(value);
						currentAnimationClip = currentAnimationClipPlayable.GetAnimationClip();
					}
					else
					{
						currentAnimationClip = null;
						currentAnimationClipPlayable = default;
					}
				}
			}

			public global::UnityEngine.AnimationClip CurrentAnimationClip => currentAnimationClip;

			private BlendStatus CurrentStatus
			{
				set
				{
					global::System.Collections.Generic.Dictionary<global::CP.PlayableAnimator.PlayableBlender.BlendStatus, global::System.Action> dictionary = updateActions;
					currentStatus = value;
					currentUpdateAction = dictionary[value];
				}
			}

			private int TimeUpdateIndex
			{
				set
				{
					global::System.Action[] array = timeUpdateActions;
					timeUpdateIndex = value;
					currentTimeUpdateAction = array[value];
				}
			}

			public float Speed { get; private set; }

			public double CurrentTime
			{
				get
				{
					if ((uint)currentIndex >> 31 << 31 == 0)
					{
						return currentAnimationClipPlayable.GetTime();
					}
					return 0.0;
				}
				set
				{
					if ((uint)currentIndex >> 31 << 31 == 0)
					{
						currentAnimationClipPlayable.SetTime(value);
					}
				}
			}

			public float CurrentNormalizeTime
			{
				get
				{
					if ((uint)currentIndex >> 31 << 31 == 0)
					{
						return (float)currentAnimationClipPlayable.GetTime() / currentAnimationClip.length;
					}
					return 0f;
				}
				set
				{
					if ((uint)currentIndex >> 31 << 31 == 0)
					{
						global::UnityEngine.Playables.PlayableExtensions.SetTime(playable: currentAnimationClipPlayable, value: currentAnimationClip.length * value);
					}
				}
			}

			public global::UnityEngine.Animations.AnimationMixerPlayable Mixer { get; set; }

			public PlayableAnimatorLoopType LoopType { get; set; }

			public string CurentAnimationName => currentAnimationName;

			public string PrevAnimationName => prevAnimationName;

			public PlayableBlender(global::UnityEngine.Animations.AnimationMixerPlayable mixer, global::UnityEngine.MonoBehaviour executor, UpdateInfo updateInfo, int multiBlendingMax = 8)
			{
				Mixer = mixer;
				blendBackIndexs = new int[multiBlendingMax];
				blendBackStartWeight = new float[multiBlendingMax];
				blendBackIndexCount = 0;
				updateActions = new global::System.Collections.Generic.Dictionary<global::CP.PlayableAnimator.PlayableBlender.BlendStatus, global::System.Action>();
				updateActions.Add(BlendStatus.Idle, UpdateIdle);
				updateActions.Add(BlendStatus.Blending, UpdateBlending);
				updateActions.Add(BlendStatus.OffBlending, UpdateOffBlending);
				updateActions.Add(BlendStatus.None, UpdateNone);
				currentUpdateAction = updateActions[currentStatus];
				timeUpdateActions = new global::System.Action[3];
				timeUpdateActions[0] = TimeUpdateDeltaTime;
				timeUpdateActions[1] = TimeUpdateUnscaledDeltaTime;
				timeUpdateActions[2] = TimeUpdateUnscaledDeltaTime;
				TimeUpdateIndex = 0;
				blendTimeScale = 1f;
				Speed = 1f;
				prevIndex = -1;
				CurrentIndex = -1;
				SetUpdateInfo(updateInfo);
			}

			public void SetTimeUpdateMode(global::UnityEngine.Playables.DirectorUpdateMode updateMode)
			{
				if ((uint)updateMode <= 3u)
				{
					int num;
					switch (updateMode)
					{
					case global::UnityEngine.Playables.DirectorUpdateMode.Manual:
						LogUtility.LogError("PlayableBlender not support DirectorUpdateMode.Manual");
						return;
					case global::UnityEngine.Playables.DirectorUpdateMode.UnscaledGameTime:
						num = 1;
						break;
					case global::UnityEngine.Playables.DirectorUpdateMode.GameTime:
						num = 0;
						break;
					default:
						num = 2;
						break;
					}
					TimeUpdateIndex = num;
				}
			}

			public void Update()
			{
				currentUpdateAction();
			}

			private void TimeUpdateDeltaTime()
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num = blendTimeScale;
				float num2 = blendTime;
				float num3 = blendFadeOutTime;
				blendTime = num2 + deltaTime * num;
				blendFadeOutTime = deltaTime * num + num3;
			}

			private void TimeUpdateUnscaledDeltaTime()
			{
				float unscaledDeltaTime = global::UnityEngine.Time.unscaledDeltaTime;
				float num = blendTimeScale;
				float num2 = blendTime;
				float num3 = blendFadeOutTime;
				blendTime = num2 + unscaledDeltaTime * num;
				blendFadeOutTime = unscaledDeltaTime * num + num3;
			}

			public void SetBlendTimeScale(float timeScale)
			{
				blendTimeScale = timeScale;
			}

			public void SetUpdateInfo(UpdateInfo updateInfo)
			{
				this.updateInfo = updateInfo;
				if (!updateInfo.AnimationSkipTimeTable.TryGetValue((int)updateInfo.UpdateLevel, out skipThresholdTime))
				{
					LogUtility.LogError("Invalid UpdateLevel:" + updateInfo.UpdateLevel);
				}
				float manualUpdateJitter = updateInfo.ManualUpdateJitter;
				skippedTime += UnityEngine.Random.Range(0f, manualUpdateJitter);
			}

			private void UpdateCommonProcess()
			{
				if ((uint)currentIndex >> 31 << 31 != 0)
				{
					return;
				}
				float num2;
				float deltaTime;
				double speed;
				try
				{
					UpdateInfo updateInfo = this.updateInfo;
					PlayableUpdateMode updateMode = updateInfo.UpdateMode;
					global::UnityEngine.Animations.AnimationClipPlayable playable = currentAnimationClipPlayable;
					if (updateMode == PlayableUpdateMode.Manual)
					{
						if (skippedTime < global::UnityEngine.Mathf.Epsilon && playable.GetPlayState() != global::UnityEngine.Playables.PlayState.Paused)
						{
							playable.Pause();
						}
						float num = skipThresholdTime;
						num2 = skippedTime;
						if (!(num > num2))
						{
							updateInfo = this.updateInfo;
							goto IL_0150;
						}
						deltaTime = global::UnityEngine.Time.deltaTime;
						speed = playable.GetSpeed();
						goto end_IL_0049;
					}
					IL_0150:
					PlayableUpdateMode updateMode2 = updateInfo.UpdateMode;
					global::UnityEngine.AnimationClip animationClip = currentAnimationClip;
					double num3;
					switch (updateMode2)
					{
					default:
						num3 = 0.0;
						break;
					case PlayableUpdateMode.Manual:
					{
						double time = playable.GetTime();
						float num4 = skippedTime;
						float deltaTime2 = global::UnityEngine.Time.deltaTime;
						double speed2 = playable.GetSpeed();
						skippedTime = 0f;
						num3 = time + (double)num4 + (double)(deltaTime2 * (float)speed2);
						break;
					}
					case PlayableUpdateMode.Auto:
						num3 = playable.GetTime();
						if (playable.GetPlayState() != global::UnityEngine.Playables.PlayState.Playing)
						{
							playable.Play();
						}
						break;
					}
					if (num3 > (double)animationClip.length)
					{
						switch (LoopType)
						{
						case PlayableAnimatorLoopType.FollowAnimationClip:
						{
							bool isLooping = animationClip.isLooping;
							int num5 = animationLoopCount;
							animationLoopCount = num5 + 1;
							if (isLooping)
							{
								playable.SetTime(num3 - (double)animationClip.length);
								SystemUtility.SafeCallback(OnAnimationFinished, currentAnimationName, animationLoopCount);
							}
							else if (num5 == 0)
							{
								if (this.updateInfo.UpdateMode == PlayableUpdateMode.Manual)
								{
									playable.SetTime(num3);
								}
								SystemUtility.SafeCallback(OnAnimationFinished, currentAnimationName, 1);
								playable.SetSpeed(0.0);
							}
							break;
						}
						case PlayableAnimatorLoopType.Loop:
							animationLoopCount++;
							playable.SetTime(num3 - (double)animationClip.length);
							SystemUtility.SafeCallback(OnAnimationFinished, currentAnimationName, animationLoopCount);
							break;
						case PlayableAnimatorLoopType.Clamp:
							animationLoopCount++;
							playable.SetTime(animationClip.length);
							if (animationLoopCount == 1)
							{
								SystemUtility.SafeCallback(OnAnimationFinished, currentAnimationName, 1);
								playable.SetSpeed(0.0);
							}
							break;
						}
					}
					else if (this.updateInfo.UpdateMode == PlayableUpdateMode.Manual)
					{
						playable.SetTime(num3);
					}
					return;
					end_IL_0049:;
				}
				catch (global::System.Exception exception)
				{
					LogUtility.LogException(exception);
					return;
				}
				skippedTime = num2 + deltaTime * (float)speed;
			}

			private void UpdateNone()
			{
			}

			private void UpdateIdle()
			{
				UpdateCommonProcess();
			}

			private void UpdateBlending()
			{
				currentTimeUpdateAction();
				float num = blendTargetTime;
				float num2 = blendTime;
				int num16;
				if (!(num2 >= num))
				{
					float num3 = blendForwardStartWeight;
					float num9;
					if (!(num2 / num < 0f))
					{
						float num4 = num2 / num;
						float num5 = 1f;
						float num6 = num4;
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
						uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
					}
					else
					{
						num9 = 0f;
					}
					blendWeight = num3 + num9 * (1f - num3);
					global::UnityEngine.Animations.AnimationMixerPlayable playable = Mixer;
					int inputIndex = blendForwardIndex;
					float num15;
					if (!(num2 / num < 0f))
					{
						float num10 = num2 / num;
						float num11 = 1f;
						float num12 = num10;
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
						uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
						num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
					}
					else
					{
						num15 = 0f;
					}
					playable.SetInputWeight(inputIndex, num3 + num15 * (1f - num3));
					num16 = 0;
				}
				else
				{
					FitForwardTarget();
					num16 = 1;
				}
				float num17 = blendFadeOutTargetTime;
				float num18 = blendFadeOutTime;
				if (!(num18 >= num17))
				{
					if (blendBackIndexCount >= 1)
					{
						long num19 = 8L;
						while (true)
						{
							float[] array = blendBackStartWeight;
							if ((uint)(num19 + -8L) >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int[] array2 = blendBackIndexs;
							if ((uint)(num19 + -8L) >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float num20 = array[(nint)(num19 + -8L)];
							global::UnityEngine.Animations.AnimationMixerPlayable playable2 = Mixer;
							int inputIndex2 = array2[(nint)(num19 + -8L)];
							float num26;
							if (!(num18 / num17 < 0f))
							{
								float num21 = num18 / num17;
								float num22 = 1f;
								float num23 = num21;
								uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
								uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
								num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
							}
							else
							{
								num26 = 0f;
							}
							playable2.SetInputWeight(inputIndex2, num20 + num26 * (0f - num20));
							if (num19 + -7L >= blendBackIndexCount)
							{
								break;
							}
							num19++;
						}
					}
				}
				else
				{
					FitBackTarget();
					num16 = (num16 & 1) | 2;
				}
				if (num16 == 3)
				{
					CurrentStatus = BlendStatus.Idle;
				}
				UpdateCommonProcess();
			}

			private void UpdateOffBlending()
			{
				currentTimeUpdateAction();
				float num = blendTargetTime;
				float num2 = blendTime;
				if (!(num2 >= num))
				{
					if (blendBackIndexCount < 1)
					{
						return;
					}
					long num3 = 8L;
					while (true)
					{
						float[] array = blendBackStartWeight;
						if ((uint)(num3 + -8L) >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int[] array2 = blendBackIndexs;
						if ((uint)(num3 + -8L) >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float num4 = array[(nint)(num3 + -8L)];
						global::UnityEngine.Animations.AnimationMixerPlayable playable = Mixer;
						int inputIndex = array2[(nint)(num3 + -8L)];
						float num10;
						if (!(num2 / num < 0f))
						{
							float num5 = num2 / num;
							float num6 = 1f;
							float num7 = num5;
							uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
							uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
							num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
						}
						else
						{
							num10 = 0f;
						}
						playable.SetInputWeight(inputIndex, num4 + num10 * (0f - num4));
						if (num3 + -7L >= blendBackIndexCount)
						{
							break;
						}
						num3++;
					}
					return;
				}
				int num11 = blendBackIndexCount;
				blendTime = num;
				if (num11 >= 1)
				{
					long num12 = 0L;
					while (true)
					{
						int[] array3 = blendBackIndexs;
						if ((uint)num12 >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						Mixer.SetInputWeight(array3[(nint)num12], 0f);
						if (num12 + 1L >= blendBackIndexCount)
						{
							break;
						}
						num12++;
					}
					blendBackIndexCount = 0;
					CurrentStatus = BlendStatus.None;
				}
				else
				{
					blendBackIndexCount = 0;
					CurrentStatus = BlendStatus.None;
				}
			}

			private void FitTarget()
			{
				FitForwardTarget();
				FitBackTarget();
				CurrentStatus = BlendStatus.Idle;
			}

			private void FitForwardTarget()
			{
				blendWeight = 1f;
				Mixer.SetInputWeight(blendForwardIndex, 1f);
			}

			private void FitBackTarget()
			{
				if (blendBackIndexCount >= 1)
				{
					long num = 0L;
					while (true)
					{
						int[] array = blendBackIndexs;
						if ((uint)num >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						Mixer.SetInputWeight(array[(nint)num], 0f);
						if (num + 1L >= blendBackIndexCount)
						{
							break;
						}
						num++;
					}
					blendBackIndexCount = 0;
				}
				else
				{
					blendBackIndexCount = 0;
				}
			}

			public void StartOffBlend(float blendTime)
			{
				int num = currentIndex;
				if ((uint)num >> 31 << 31 != 0)
				{
					return;
				}
				int[] array = blendBackIndexs;
				this.blendTime = 0f;
				blendTargetTime = blendTime;
				int num2 = array.Length;
				int num3 = blendBackIndexCount;
				long num4;
				if (num3 < num2 + -1)
				{
					blendBackIndexCount = num3 + 1;
					if ((uint)num3 >= (uint)num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num4 = num3;
				}
				else
				{
					if (num2 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num4 = 0L;
				}
				array[(nint)num4] = num;
				if (blendBackIndexCount >= 1)
				{
					long num5 = 8L;
					while (true)
					{
						if ((uint)(num5 + -8L) >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Animations.AnimationMixerPlayable playable = Mixer;
						int inputIndex = array[(nint)(num5 + -8L)];
						blendBackStartWeight[(nint)(num5 + -8L)] = playable.GetInputWeight(inputIndex);
						if (num5 + -7L >= blendBackIndexCount)
						{
							break;
						}
						array = blendBackIndexs;
						num5++;
					}
				}
				prevIndex = currentIndex;
				prevAnimationName = currentAnimationName;
				CurrentIndex = -1;
				currentAnimationName = string.Empty;
				CurrentStatus = BlendStatus.OffBlending;
			}

			public void SetSpeed(float speed)
			{
				int num = currentIndex;
				Speed = speed;
				if ((uint)num >> 31 << 31 == 0)
				{
					currentAnimationClipPlayable.SetSpeed(speed);
				}
			}

			public void StartBlend(int targetIndex, float blendTime, float blendFadeOutTime, string animationName, PlayableAnimatorLoopType loopType, float startTime)
			{
				if (currentIndex == targetIndex)
				{
					animationLoopCount = 0;
					if ((uint)targetIndex >> 31 << 31 == 0)
					{
						currentAnimationClipPlayable.SetSpeed(Speed);
						currentAnimationClipPlayable.SetTime(startTime);
						currentAnimationClipPlayable.SetTime(startTime);
					}
					return;
				}
				this.blendTime = 0f;
				blendTargetTime = blendTime;
				blendFadeOutTargetTime = blendFadeOutTime;
				LoopType = loopType;
				animationLoopCount = 0;
				this.blendFadeOutTime = 0f;
				blendForwardIndex = targetIndex;
				float inputWeight = Mixer.GetInputWeight(targetIndex);
				int num = blendBackIndexCount;
				blendForwardStartWeight = inputWeight;
				if (num >= 1)
				{
					int[] array = blendBackIndexs;
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						if (array[(nint)num2] != blendForwardIndex)
						{
							if (num3 + 1 >= num)
							{
								break;
							}
							num2++;
							num3++;
							continue;
						}
						if (num3 < num)
						{
							while (true)
							{
								array[(nint)num2] = array[(nint)(num2 + 1L)];
								num = blendBackIndexCount;
								if (num2 + 1L >= num)
								{
									break;
								}
								num2++;
							}
							blendBackIndexCount = num + -1;
							num += -1;
						}
						else
						{
							blendBackIndexCount = num + -1;
							num += -1;
						}
						break;
					}
				}
				int num4 = currentIndex;
				if ((uint)num4 >> 31 << 31 == 0)
				{
					int[] array2 = blendBackIndexs;
					int num5 = array2.Length;
					long num6;
					if (num < num5 + -1)
					{
						blendBackIndexCount = num + 1;
						if ((uint)num >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num6 = num;
					}
					else
					{
						if (num5 == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num6 = 0L;
					}
					array2[(nint)num6] = num4;
				}
				if (blendBackIndexCount >= 1)
				{
					long num7 = 8L;
					while (true)
					{
						int[] array3 = blendBackIndexs;
						if ((uint)(num7 + -8L) >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Animations.AnimationMixerPlayable playable = Mixer;
						int inputIndex = array3[(nint)(num7 + -8L)];
						blendBackStartWeight[(nint)(num7 + -8L)] = playable.GetInputWeight(inputIndex);
						if (num7 + -7L >= blendBackIndexCount)
						{
							break;
						}
						num7++;
					}
				}
				prevIndex = currentIndex;
				prevAnimationName = currentAnimationName;
				CurrentIndex = targetIndex;
				currentAnimationName = animationName;
				float length = currentAnimationClip.length;
				currentAnimationClipPlayable.SetTime(length * startTime);
				currentAnimationClipPlayable.SetTime(length * startTime);
				currentAnimationClipPlayable.SetSpeed(Speed);
				CurrentStatus = BlendStatus.Blending;
			}

			public void StartBlendRecycle(global::UnityEngine.Animations.AnimationClipPlayable animation, float blendTime, float blendFadeOutTime, string animationName, PlayableAnimatorLoopType loopType, float startTime)
			{
				int inputCount = Mixer.GetInputCount();
				int num;
				if (inputCount >= 1)
				{
					num = 0;
					while (!((global::UnityEngine.Animations.AnimationClipPlayable)Mixer.GetInput(num)).Equals(animation))
					{
						if (inputCount == num + 1)
						{
							if (inputCount < 1)
							{
								num = 0;
							}
							else
							{
								int inputIndex = nextUseInputIndex;
								int num6 = inputCount;
								while (true)
								{
									float inputWeight = Mixer.GetInputWeight(inputIndex);
									num = nextUseInputIndex;
									int num7 = num + 1;
									int num8 = num + 1;
									int num9 = inputCount;
									int num10 = num8;
									nextUseInputIndex = num7 - num9 switch
									{
										0 => 0, 
										-1 => -num10, 
										_ => num10 / num9, 
									} * inputCount;
									if (!(inputWeight > 0f))
									{
										break;
									}
									if (num6 != 1)
									{
										int num11 = num + 1;
										int num12 = num + 1;
										int num13 = inputCount;
										int num14 = num12;
										int num15 = num11 - num13 switch
										{
											0 => 0, 
											-1 => -num14, 
											_ => num14 / num13, 
										} * inputCount;
										num6 += -1;
										inputIndex = num15;
										continue;
									}
									num = 0;
									break;
								}
							}
							goto IL_0283;
						}
						num++;
					}
					goto IL_039a;
				}
				num = 0;
				IL_0283:
				if (Mixer.GetInputWeight(num) > 0f)
				{
					num = nextUseInputIndex;
					global::UnityEngine.Animations.AnimationMixerPlayable playable = Mixer;
					int num2 = num + 1;
					int num3 = num + 1;
					int num4 = inputCount;
					int num5 = num3;
					nextUseInputIndex = num2 - num4 switch
					{
						0 => 0, 
						-1 => -num5, 
						_ => num5 / num4, 
					} * inputCount;
					playable.SetInputWeight(num, 0f);
				}
				Mixer.DisconnectInput(num);
				Mixer.ConnectInput(num, animation, 0);
				IL_039a:
				StartBlend(num, blendTime, blendFadeOutTime, animationName, loopType, startTime);
				return;
			}

			public void Destroy()
			{
				if (Mixer.IsValid())
				{
					Mixer.Destroy();
				}
			}

			private void DumpBlendBackIndex(string prefix)
			{
				string text = prefix + " next:" + blendForwardIndex + ":  ";
				if (blendBackIndexCount >= 1)
				{
					long num = 0L;
					while (true)
					{
						int[] array = blendBackIndexs;
						if ((uint)num >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						text = text + array[(nint)num] + " ";
						if (num + 1L >= blendBackIndexCount)
						{
							break;
						}
						num++;
					}
					global::UnityEngine.Debug.Log(text);
				}
				else
				{
					global::UnityEngine.Debug.Log(text);
				}
			}
		}

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Playables.DirectorUpdateMode timeUpdateMode = global::UnityEngine.Playables.DirectorUpdateMode.GameTime;

		protected global::UnityEngine.Animator animator;

		protected global::UnityEngine.Playables.PlayableGraph graph;

		protected global::System.Collections.Generic.List<global::CP.PlayableAnimator.PlayableBlender> blenders;

		protected global::UnityEngine.Animations.AnimationPlayableOutput output;

		protected global::UnityEngine.Animations.AnimationLayerMixerPlayable layer;

		protected global::System.Collections.Generic.Dictionary<string, global::CP.PlayableAnimator.AnimationElement> animationDictonary;

		protected InputPlayableUseType inputPlayableUseType;

		protected bool isPause;

		private UpdateInfo currentUpdateInfo = new UpdateInfo();

		public PlayableUpdateMode UpdateMode => currentUpdateInfo.UpdateMode;

		public PlayableManualUpdateLevel UpdateLevel => currentUpdateInfo.UpdateLevel;

		public bool IsPause => isPause;

		public void Initialize(string graphName, int useLayerSize, InputPlayableUseType inputPlayableUseType = InputPlayableUseType.BuildUp, int recycleSlot = 4, UpdateInfo updateInfo = null)
		{
			graph = global::UnityEngine.Playables.PlayableGraph.Create(graphName);
			animationDictonary = new global::System.Collections.Generic.Dictionary<string, global::CP.PlayableAnimator.AnimationElement>();
			blenders = new global::System.Collections.Generic.List<global::CP.PlayableAnimator.PlayableBlender>();
			this.inputPlayableUseType = inputPlayableUseType;
			if (updateInfo != null)
			{
				currentUpdateInfo = updateInfo;
			}
			switch (inputPlayableUseType)
			{
			case InputPlayableUseType.Recycle:
			{
				if (useLayerSize < 1)
				{
					SetTimeUpdateMode(timeUpdateMode);
					return;
				}
				int num2 = useLayerSize;
				while (true)
				{
					PlayableBlender item2 = new PlayableBlender(global::UnityEngine.Animations.AnimationMixerPlayable.Create(graph, recycleSlot, normalizeWeights: false), null, currentUpdateInfo);
					blenders.Add(item2);
					if (num2 == 1)
					{
						break;
					}
					num2 += -1;
				}
				break;
			}
			case InputPlayableUseType.BuildUp:
			{
				if (useLayerSize < 1)
				{
					SetTimeUpdateMode(timeUpdateMode);
					return;
				}
				int num = useLayerSize;
				while (true)
				{
					PlayableBlender item = new PlayableBlender(global::UnityEngine.Animations.AnimationMixerPlayable.Create(graph, 0, normalizeWeights: false), null, currentUpdateInfo);
					blenders.Add(item);
					if (num == 1)
					{
						break;
					}
					num += -1;
				}
				SetTimeUpdateMode(timeUpdateMode);
				return;
			}
			}
			SetTimeUpdateMode(timeUpdateMode);
		}

		public void SetTimeUpdateMode(global::UnityEngine.Playables.DirectorUpdateMode updateMode)
		{
			if (updateMode == global::UnityEngine.Playables.DirectorUpdateMode.Manual)
			{
				LogUtility.LogError("PlayableAnimator not support DirectorUpdateMode.Manual");
				return;
			}
			timeUpdateMode = updateMode;
			graph.SetTimeUpdateMode(updateMode);
		}

		public void RegisterAnimationClip(int layerIndex, global::UnityEngine.AnimationClip animationClip, string animationName = "", bool isAddMixer = false)
		{
			PlayableBlender playableBlender = blenders[layerIndex];
			AnimationElement animationElement = new AnimationElement();
			animationElement.Playable = global::UnityEngine.Animations.AnimationClipPlayable.Create(graph, animationClip);
			animationElement.LayerIndex = layerIndex;
			animationElement.InputIndex = playableBlender.Mixer.GetInputCount();
			if (inputPlayableUseType == InputPlayableUseType.BuildUp || isAddMixer)
			{
				int num = playableBlender.Mixer.AddInput(animationElement.Playable, 0);
			}
			string key = (string.IsNullOrEmpty(animationName) ? animationClip.name : animationName);
			bool flag = animationDictonary.ContainsKey(key);
			global::System.Collections.Generic.Dictionary<string, global::CP.PlayableAnimator.AnimationElement> dictionary = animationDictonary;
			if (flag)
			{
				dictionary[key] = animationElement;
			}
			else
			{
				dictionary.Add(key, animationElement);
			}
		}

		public void RegisterAnimationFinishCallBack(int layerIndex, global::System.Action<string, int> callback)
		{
			blenders[layerIndex].OnAnimationFinished = callback;
		}

		public double GetAnimationTime(int layerIndex)
		{
			return blenders[layerIndex].CurrentTime;
		}

		public void SetAnimationTime(int layerIndex, double time)
		{
			blenders[layerIndex].CurrentTime = time;
		}

		public float GetAnimationNormalizeTime(int layerIndex)
		{
			return blenders[layerIndex].CurrentNormalizeTime;
		}

		public void SetAnimationNormalizeTime(int layerIndex, float time)
		{
			blenders[layerIndex].CurrentNormalizeTime = time;
		}

		public string GetCurrentAnimationName(int layerIndex)
		{
			return blenders[layerIndex].CurentAnimationName;
		}

		public global::UnityEngine.AnimationClip GetCurrentAnimationClip(int layerIndex)
		{
			PlayableBlender playableBlender = blenders[layerIndex];
			if (animationDictonary.ContainsKey(playableBlender.CurentAnimationName))
			{
				AnimationElement animationElement = animationDictonary[playableBlender.CurentAnimationName];
				if (animationElement == null)
				{
					throw new global::System.NullReferenceException();
				}
				return animationElement.Playable.GetAnimationClip();
			}
			return null;
		}

		public void FinalizeSetup(global::UnityEngine.Animator bindAnimator, bool reSetup = false)
		{
			global::UnityEngine.Playables.DirectorUpdateMode directorUpdateMode = graph.GetTimeUpdateMode();
			layer = global::UnityEngine.Animations.AnimationLayerMixerPlayable.Create(graph);
			if (!reSetup)
			{
				foreach (PlayableBlender blender in blenders)
				{
					int num = layer.AddInput(blender.Mixer, 0, 1f);
					blender.SetTimeUpdateMode(directorUpdateMode);
				}
			}
			animator = bindAnimator;
			(output = global::UnityEngine.Animations.AnimationPlayableOutput.Create(graph, "AnimationPlayableOutput", animator)).SetSourcePlayable(layer);
			graph.Play();
		}

		public void SetLayerMask(int layerIndex, global::UnityEngine.AvatarMask avatarMask)
		{
			if (layer.GetInputCount() > layerIndex)
			{
				layer.SetLayerMaskFromAvatarMask((uint)layerIndex, avatarMask);
			}
			else
			{
				LogUtility.LogError("layerIndex is overflow.");
			}
		}

		public void SetLayerAdditive(int layerIndex, bool isAdditive)
		{
			if (layer.GetInputCount() > layerIndex)
			{
				layer.SetLayerAdditive((uint)layerIndex, isAdditive);
			}
			else
			{
				LogUtility.LogError("layerIndex is overflow.");
			}
		}

		public void SetLayerWeight(int layerIndex, float weight)
		{
			if (layer.GetInputCount() > layerIndex)
			{
				layer.SetInputWeight(layerIndex, weight);
			}
			else
			{
				LogUtility.LogError("layerIndex is overflow.");
			}
		}

		public float GetLayerWeight(int layerIndex)
		{
			if (layer.GetInputCount() > layerIndex)
			{
				return layer.GetInputWeight(layerIndex);
			}
			LogUtility.LogError("layerIndex is overflow.");
			return 0f;
		}

		public void SetUpdateMode(PlayableUpdateMode updateMode)
		{
			UpdateInfo updateInfo = currentUpdateInfo;
			if (updateInfo.UpdateMode == updateMode)
			{
				return;
			}
			updateInfo.UpdateMode = updateMode;
			foreach (PlayableBlender blender in blenders)
			{
				blender.SetUpdateInfo(currentUpdateInfo);
			}
		}

		public void SetManualUpdateLevel(PlayableManualUpdateLevel updateLevel)
		{
			UpdateInfo updateInfo = currentUpdateInfo;
			if (updateInfo.UpdateLevel == updateLevel)
			{
				return;
			}
			updateInfo.UpdateLevel = updateLevel;
			foreach (PlayableBlender blender in blenders)
			{
				blender.SetUpdateInfo(currentUpdateInfo);
			}
		}

		public void SetManualUpdateTable(global::System.Collections.Generic.Dictionary<int, float> updateTable)
		{
			currentUpdateInfo.AnimationSkipTimeTable = updateTable;
			foreach (PlayableBlender blender in blenders)
			{
				blender.SetUpdateInfo(currentUpdateInfo);
			}
		}

		public PlayableBlender ChangeAnimation(int layerIndex, string animationName, float blendTime, PlayableAnimatorLoopType loopType = PlayableAnimatorLoopType.FollowAnimationClip, float startTime = 0f, bool isSameAnimationRewind = true)
		{
			PlayableBlender playableBlender;
			if (animationDictonary.ContainsKey(animationName))
			{
				if (blenders.Count > layerIndex)
				{
					AnimationElement animationElement = animationDictonary[animationName];
					playableBlender = blenders[layerIndex];
					if (isSameAnimationRewind || !(animationName == playableBlender.CurentAnimationName))
					{
						switch (inputPlayableUseType)
						{
						default:
							return playableBlender;
						case InputPlayableUseType.BuildUp:
							playableBlender.StartBlend(animationElement.InputIndex, blendTime, blendTime, animationName, loopType, startTime);
							break;
						case InputPlayableUseType.Recycle:
							playableBlender.StartBlendRecycle(animationElement.Playable, blendTime, blendTime, animationName, loopType, startTime);
							break;
						}
					}
				}
				else
				{
					LogUtility.LogError("layerIndex is overflow.");
					playableBlender = null;
				}
			}
			else
			{
				playableBlender = null;
			}
			return playableBlender;
		}

		public float GetAnimationTime(string animationName)
		{
			if (animationDictonary.ContainsKey(animationName))
			{
				return animationDictonary[animationName].Playable.GetAnimationClip().length;
			}
			return 0f;
		}

		public PlayableBlender ChangeAnimation(int layerIndex, string animationName, float blendInTime, float blendOutTime, PlayableAnimatorLoopType loopType = PlayableAnimatorLoopType.FollowAnimationClip, float startTime = 0f, bool isSameAnimationRewind = true)
		{
			PlayableBlender playableBlender;
			if (animationDictonary.ContainsKey(animationName))
			{
				if (blenders.Count > layerIndex)
				{
					AnimationElement animationElement = animationDictonary[animationName];
					playableBlender = blenders[layerIndex];
					if (isSameAnimationRewind || !(animationName == playableBlender.CurentAnimationName))
					{
						switch (inputPlayableUseType)
						{
						default:
							return playableBlender;
						case InputPlayableUseType.BuildUp:
							playableBlender.StartBlend(animationElement.InputIndex, blendInTime, blendOutTime, animationName, loopType, startTime);
							break;
						case InputPlayableUseType.Recycle:
							playableBlender.StartBlendRecycle(animationElement.Playable, blendInTime, blendOutTime, animationName, loopType, startTime);
							break;
						}
					}
				}
				else
				{
					LogUtility.LogError("layerIndex is overflow.");
					playableBlender = null;
				}
			}
			else
			{
				object[] array = new object[1];
				if (animationName != null)
				{
					array[0] = animationName;
					LogUtility.LogError("{0} is not Found.", array);
					playableBlender = null;
				}
				else
				{
					array[0] = animationName;
					LogUtility.LogError("{0} is not Found.", array);
					playableBlender = null;
				}
			}
			return playableBlender;
		}

		public bool ExistsAnimation(string animationName)
		{
			return animationDictonary.ContainsKey(animationName);
		}

		public bool IsFinishedAnimation(int layerIndex)
		{
			global::System.Collections.Generic.List<global::CP.PlayableAnimator.PlayableBlender> list = blenders;
			if (list.Count <= layerIndex)
			{
				LogUtility.LogError("layerIndex is overflow.");
				list = blenders;
			}
			PlayableBlender playableBlender = list[layerIndex];
			if (playableBlender.CurrentAnimationClip == null)
			{
				return true;
			}
			return playableBlender.CurrentNormalizeTime >= 1f;
		}

		public PlayableAnimatorLoopType GetLoopType(int layerIndex)
		{
			global::System.Collections.Generic.List<global::CP.PlayableAnimator.PlayableBlender> list = blenders;
			if (list.Count <= layerIndex)
			{
				LogUtility.LogError("layerIndex is overflow.");
				list = blenders;
			}
			PlayableBlender playableBlender = list[layerIndex];
			PlayableAnimatorLoopType playableAnimatorLoopType = playableBlender.LoopType;
			if (playableAnimatorLoopType == PlayableAnimatorLoopType.FollowAnimationClip)
			{
				playableAnimatorLoopType = ((!(playableBlender.CurrentAnimationClip == null)) ? (playableBlender.CurrentAnimationClip.isLooping ? PlayableAnimatorLoopType.Loop : PlayableAnimatorLoopType.Clamp) : PlayableAnimatorLoopType.Clamp);
			}
			return playableAnimatorLoopType;
		}

		public PlayableBlender ChangeAnimationOff(int layerIndex, float blendTime)
		{
			global::System.Collections.Generic.List<global::CP.PlayableAnimator.PlayableBlender> list = blenders;
			PlayableBlender playableBlender;
			if (list.Count > layerIndex)
			{
				playableBlender = list[layerIndex];
				playableBlender.StartOffBlend(blendTime);
			}
			else
			{
				LogUtility.LogError("layerIndex is overflow.");
				playableBlender = null;
			}
			return playableBlender;
		}

		public void SetSpeed(int layerIndex, float speed)
		{
			global::System.Collections.Generic.List<global::CP.PlayableAnimator.PlayableBlender> list = blenders;
			if (list.Count > layerIndex)
			{
				list[layerIndex].SetSpeed(speed);
			}
			else
			{
				LogUtility.LogError("layerIndex is overflow.");
			}
		}

		public float GetSpeed(int layerIndex)
		{
			global::System.Collections.Generic.List<global::CP.PlayableAnimator.PlayableBlender> list = blenders;
			if (list.Count > layerIndex)
			{
				return list[layerIndex].Speed;
			}
			LogUtility.LogError("layerIndex is overflow.");
			return 1f;
		}

		public void Pause()
		{
			if (isPause)
			{
				return;
			}
			isPause = true;
			graph.Stop();
			foreach (PlayableBlender blender in blenders)
			{
				blender.SetBlendTimeScale(0f);
			}
		}

		public void Resume()
		{
			if (!isPause)
			{
				return;
			}
			isPause = false;
			graph.Play();
			foreach (PlayableBlender blender in blenders)
			{
				blender.SetBlendTimeScale(1f);
			}
		}

		protected virtual void Update()
		{
			foreach (PlayableBlender blender in blenders)
			{
				blender.Update();
			}
		}

		public void ForceUpdate()
		{
			Update();
		}

		public virtual void Destroy()
		{
			if (output.IsOutputValid())
			{
				output.SetTarget(null);
			}
			animator = null;
			if (layer.IsValid())
			{
				layer.Destroy();
			}
			global::System.Collections.Generic.List<global::CP.PlayableAnimator.PlayableBlender> list = blenders;
			if (list != null)
			{
				if (list.Count >= 1)
				{
					foreach (PlayableBlender item in list)
					{
						item.Destroy();
					}
				}
				global::System.Collections.Generic.List<global::CP.PlayableAnimator.PlayableBlender> list2 = blenders;
				int count = list2.Count;
				list2.Clear();
			}
			blenders = null;
			global::System.Collections.Generic.Dictionary<string, global::CP.PlayableAnimator.AnimationElement> dictionary = animationDictonary;
			if (dictionary != null)
			{
				dictionary.Clear();
				animationDictonary = null;
			}
			if (graph.IsValid())
			{
				graph.Destroy();
			}
		}

		public virtual void OnDestroy()
		{
			Destroy();
		}
	}
}
