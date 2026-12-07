using System.Collections.Generic;
using System.Linq;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common.ShaderProperty
{
	public abstract class ShaderPropertyMetaControlGroupMixerBehaviourBase<TValue> : global::Sekai.Timeline.Common.MetaControlGroupMixerBehaviourBase<TValue>
	{
		private double[] timeFromClipStarts;

		private float[] clipInputWeights;

		private global::System.Collections.Generic.List<int> currentClipIndexes = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.List<TValue> clipResult = new global::System.Collections.Generic.List<TValue>();

		private global::System.Collections.Generic.List<int> clipBlendApplyResultIndexes = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.List<TValue> mergedResults = new global::System.Collections.Generic.List<TValue>();

		private global::System.Collections.Generic.List<int> processorApplyIndexes = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.List<TValue> clipBlendResults = new global::System.Collections.Generic.List<TValue>();

		protected IShaderPropertyMetaControlGroup Target { get; private set; }

		protected ShaderPropertyControlGroupClipBase<TValue>[] Clips { get; private set; }

		protected global::Sekai.Timeline.Common.ControlGroupLayerType LayerType { get; private set; }

		protected override void OnSetup()
		{
			Target = ControlGroup as IShaderPropertyMetaControlGroup;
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
			int subGroupMinCount = GetSubGroupMinCount();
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
			if (subGroupMinCount >= 1)
			{
				int num4 = subGroupMinCount;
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
			int num5 = TimelineClips.Length;
			long num6 = 0L;
			int num7 = 0;
			global::Sekai.Timeline.Common.ControlGroupLayerType layerType = global::Sekai.Timeline.Common.ControlGroupLayerType.Override;
			while (num6 < num5)
			{
				if (currentClipIndexes.Contains(num7))
				{
					global::UnityEngine.Timeline.TimelineClip timelineClip = TimelineClips[(nint)num6];
					double time = Director.time;
					double start = timelineClip.start;
					if (timelineClip.asset is global::Sekai.Timeline.Common.IControlGroupClip<TValue> controlGroupClip)
					{
						controlGroupClip.GetSequenceAndLoopedTimeFromSequenceStart(controlGroupClip.GetLoopedTime(time - start), out var processor, out var loopedTimeFromSequenceStart);
						global::System.Collections.Generic.List<int> list2 = processorApplyIndexes;
						list2.Clear();
						global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetRangeIndexes(processor, loopedTimeFromSequenceStart, subGroupMinCount, list2);
						if (processorApplyIndexes.Count != 0)
						{
							clipResult.Clear();
							global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetProcessResult(processor: processor, loopedTime: loopedTimeFromSequenceStart, groupCount: subGroupMinCount, rangeIndexes: processorApplyIndexes, clipResult: clipResult);
							if (num6 == (uint)currentClipIndexes[0])
							{
								layerType = processor.LayerType;
							}
							if (subGroupMinCount >= 1)
							{
								int num8 = 0;
								while (true)
								{
									if (processorApplyIndexes.Contains(num8))
									{
										int index = processorApplyIndexes.IndexOf(num8);
										val2 = MultiplyValue(clipResult[index], clipInputWeights[(nint)num6]);
										if (clipBlendApplyResultIndexes.Contains(num8))
										{
											global::System.Collections.Generic.List<TValue> list3 = clipBlendResults;
											list3[num8] = AddValue(list3[num8], val2);
										}
										else
										{
											global::System.Collections.Generic.List<int> list4 = clipBlendApplyResultIndexes;
											int num9 = 0;
											while (num9 < list4.Count)
											{
												if (list4[num9] <= num8)
												{
													list4 = clipBlendApplyResultIndexes;
													num9++;
													continue;
												}
												list4 = clipBlendApplyResultIndexes;
												break;
											}
											list4.Insert(num9, num8);
											clipBlendResults[num8] = val2;
										}
									}
									if (num8 + 1 == subGroupMinCount)
									{
										break;
									}
									num8++;
								}
							}
						}
					}
				}
				num5 = TimelineClips.Length;
				num6++;
				num7++;
			}
			mergedResults.Clear();
			global::System.Collections.Generic.List<int> list5 = clipBlendApplyResultIndexes;
			if (subGroupMinCount >= 1)
			{
				int num10 = 0;
				while (true)
				{
					if (list5.Contains(num10))
					{
						global::System.Collections.Generic.List<TValue> list6 = clipBlendResults;
						mergedResults.Add(list6[num10]);
					}
					list5 = clipBlendApplyResultIndexes;
					if (subGroupMinCount == num10 + 1)
					{
						break;
					}
					num10++;
				}
				ApplyRange(list5, mergedResults, layerType);
			}
			else
			{
				ApplyRange(list5, mergedResults, layerType);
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

		public override int GetSubGroupMinCount()
		{
			int num2;
			if (Target != null)
			{
				int controlGroupCount = Target.GetControlGroupCount();
				if (controlGroupCount >= 1)
				{
					int num = 0;
					num2 = int.MaxValue;
					while (true)
					{
						IShaderPropertyControlGroup controlGroup = Target.GetControlGroup(num);
						if (controlGroup != null)
						{
							int propertyCount = controlGroup.GetPropertyCount();
							num2 = ((num2 >= propertyCount) ? propertyCount : num2);
						}
						if (num + 1 == controlGroupCount)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					num2 = int.MaxValue;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2;
		}

		protected abstract TValue MultiplyValue(TValue value, float multiply);

		protected abstract TValue AddValue(TValue value1, TValue value2);
	}
}
