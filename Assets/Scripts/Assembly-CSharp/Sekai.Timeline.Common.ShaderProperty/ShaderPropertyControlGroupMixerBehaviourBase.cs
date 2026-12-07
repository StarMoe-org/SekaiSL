using System.Collections.Generic;
using System.Linq;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common.ShaderProperty
{
	public abstract class ShaderPropertyControlGroupMixerBehaviourBase<TValue> : global::Sekai.Timeline.Common.ControlGroupMixerBehaviourBase<TValue>
	{
		private double[] timeFromClipStarts;

		private float[] clipInputWeights;

		private global::System.Collections.Generic.List<int> currentClipIndexes = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.List<TValue> clipResult = new global::System.Collections.Generic.List<TValue>();

		private global::System.Collections.Generic.List<int> processorApplyIndexes = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.List<TValue> mergedResults = new global::System.Collections.Generic.List<TValue>();

		private global::System.Collections.Generic.List<int> clipBlendApplyResultIndexes = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.List<TValue> clipBlendResults = new global::System.Collections.Generic.List<TValue>();

		protected IShaderPropertyControlGroup Target { get; private set; }

		protected ShaderPropertyControlGroupClipBase<TValue>[] Clips { get; private set; }

		protected global::Sekai.Timeline.Common.ControlGroupLayerType LayerType { get; private set; }

		protected override void OnSetup()
		{
			Target = ControlGroup as IShaderPropertyControlGroup;
			if (TimelineClips != null)
			{
				Clips = TimelineClips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<ShaderPropertyControlGroupClipBase<TValue>>().ToArray();
			}
			timeFromClipStarts = new double[Clips.Length];
			clipInputWeights = new float[Clips.Length];
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			TValue val = default;
			TValue val2 = default;
			if (Director == null || TimelineClips == null || Clips == null)
			{
				return;
			}
			UpdateCurrentClipIndexes(TimelineClips, Director.time, currentClipIndexes);
			global::System.Collections.Generic.List<int> list = currentClipIndexes;
			if (list == null || list.Count < 1)
			{
				return;
			}
			int groupCount = GetGroupCount();
			int num = Clips.Length;
			int num2 = 0;
			long num3 = 0L;
			while (num2 < num)
			{
				clipInputWeights[(nint)num3] = playable.GetInputWeight(num2);
				timeFromClipStarts[(nint)num3] = Director.time - TimelineClips[(nint)num3].start;
				num = Clips.Length;
				num3 = (uint)(num2 + 1);
				num2++;
			}
			clipBlendResults.Clear();
			if (groupCount >= 1)
			{
				int num4 = groupCount;
				while (true)
				{
					clipBlendResults.Add(default);
					if (num4 == 1)
					{
						break;
					}
					num4 += -1;
				}
			}
			clipBlendApplyResultIndexes.Clear();
			int num5 = Clips.Length;
			long num6 = 0L;
			int num7 = 0;
			global::Sekai.Timeline.Common.ControlGroupLayerType layerType = global::Sekai.Timeline.Common.ControlGroupLayerType.Override;
			while (num6 < num5)
			{
				if (currentClipIndexes.Contains(num7))
				{
					ShaderPropertyControlGroupClipBase<TValue> shaderPropertyControlGroupClipBase = Clips[(nint)num6];
					if (!(shaderPropertyControlGroupClipBase == null))
					{
						global::UnityEngine.Timeline.TimelineClip timelineClip = TimelineClips[(nint)num6];
						if (timelineClip != null)
						{
							if (shaderPropertyControlGroupClipBase.IsApplyDefault)
							{
								ApplyAll(shaderPropertyControlGroupClipBase.Default);
							}
							double time = Director.time;
							double start = timelineClip.start;
							if (shaderPropertyControlGroupClipBase is global::Sekai.Timeline.Common.IControlGroupClip<TValue> controlGroupClip)
							{
								controlGroupClip.GetSequenceAndLoopedTimeFromSequenceStart(controlGroupClip.GetLoopedTime(time - start), out var processor, out var loopedTimeFromSequenceStart);
								global::System.Collections.Generic.List<int> list2 = processorApplyIndexes;
								list2.Clear();
								global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetRangeIndexes(processor, loopedTimeFromSequenceStart, groupCount, list2);
								if (processorApplyIndexes.Count != 0)
								{
									clipResult.Clear();
									global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetProcessResult(processor: processor, loopedTime: loopedTimeFromSequenceStart, groupCount: groupCount, rangeIndexes: processorApplyIndexes, clipResult: clipResult);
									if (num6 == (uint)currentClipIndexes[0])
									{
										layerType = processor.LayerType;
									}
									if (groupCount >= 1)
									{
										int num8 = 0;
										long num9 = num6;
										int num10 = num7;
										while (true)
										{
											if (processorApplyIndexes.Contains(num8))
											{
												int num11 = processorApplyIndexes.IndexOf(num8);
												global::System.Collections.Generic.List<int> list3 = processorApplyIndexes;
												val2 = MultiplyValue(clipResult[list3.IndexOf(num8)], clipInputWeights[(nint)num6]);
												if (clipBlendApplyResultIndexes.Contains(num8))
												{
													global::System.Collections.Generic.List<TValue> list4 = clipBlendResults;
													list4[num8] = AddValue(list4[num8], val2);
												}
												else
												{
													global::System.Collections.Generic.List<int> list5 = clipBlendApplyResultIndexes;
													int num12 = 0;
													while (num12 < list5.Count)
													{
														if (list5[num12] <= num8)
														{
															list5 = clipBlendApplyResultIndexes;
															num12++;
															continue;
														}
														list5 = clipBlendApplyResultIndexes;
														break;
													}
													list5.Insert(num12, num8);
													clipBlendResults[num8] = val2;
												}
												num9 = num6;
												num10 = num7;
											}
											if (num8 + 1 == groupCount)
											{
												break;
											}
											num8++;
										}
										num6 = num9;
										num7 = num10;
									}
								}
							}
						}
					}
				}
				num5 = Clips.Length;
				num6++;
				num7++;
			}
			mergedResults.Clear();
			global::System.Collections.Generic.List<int> list6 = clipBlendApplyResultIndexes;
			if (groupCount >= 1)
			{
				int num13 = 0;
				while (true)
				{
					if (list6.Contains(num13))
					{
						global::System.Collections.Generic.List<TValue> list7 = clipBlendResults;
						mergedResults.Add(list7[num13]);
					}
					list6 = clipBlendApplyResultIndexes;
					if (groupCount == num13 + 1)
					{
						break;
					}
					num13++;
				}
				ApplyRange(list6, mergedResults, layerType);
			}
			else
			{
				ApplyRange(list6, mergedResults, layerType);
			}
		}

		private void UpdateCurrentClipIndexes(global::UnityEngine.Timeline.TimelineClip[] clips, double time, global::System.Collections.Generic.List<int> clipIndexes)
		{
			if (clips == null || clips.Length < 1)
			{
				return;
			}
			clipIndexes.Clear();
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = clips[(nint)num];
				if (timelineClip.start <= time && timelineClip.end > time)
				{
					clipIndexes.Add(num2);
				}
				if (num2 + 1 >= clips.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		protected abstract TValue MultiplyValue(TValue value, float multiplicationFactor);

		protected abstract TValue AddValue(TValue value1, TValue value2);
	}
}
