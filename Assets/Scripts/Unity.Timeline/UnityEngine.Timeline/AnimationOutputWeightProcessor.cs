using System;
using System.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal class AnimationOutputWeightProcessor : ITimelineEvaluateCallback
	{
		private struct WeightInfo
		{
			public global::UnityEngine.Playables.Playable mixer;

			public global::UnityEngine.Playables.Playable parentMixer;

			public int port;
		}

		private global::UnityEngine.Animations.AnimationPlayableOutput m_Output;

		private global::UnityEngine.Animations.AnimationMotionXToDeltaPlayable m_MotionXPlayable;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Timeline.AnimationOutputWeightProcessor.WeightInfo> m_Mixers = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.AnimationOutputWeightProcessor.WeightInfo>();

		public AnimationOutputWeightProcessor(global::UnityEngine.Animations.AnimationPlayableOutput output)
		{
			m_Output = output;
			output.SetWeight(0f);
			FindMixers();
		}

		private void FindMixers()
		{
			global::UnityEngine.Playables.Playable sourcePlayable = m_Output.GetSourcePlayable();
			int sourceOutputPort = m_Output.GetSourceOutputPort();
			m_Mixers.Clear();
			FindMixers(sourcePlayable, sourceOutputPort, sourcePlayable.GetInput(sourceOutputPort));
		}

		private void FindMixers(global::UnityEngine.Playables.Playable parent, int port, global::UnityEngine.Playables.Playable node)
		{
			if (!node.IsValid())
			{
				return;
			}
			global::UnityEngine.Playables.Playable playable = node;
			global::System.Type playableType = playable.GetPlayableType();
			if (!(playableType == typeof(global::UnityEngine.Animations.AnimationMixerPlayable)) && !(playableType == typeof(global::UnityEngine.Animations.AnimationLayerMixerPlayable)))
			{
				int inputCount = playable.GetInputCount();
				if (inputCount < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					FindMixers(parent, port, playable.GetInput(num));
					if (inputCount == num + 1)
					{
						break;
					}
					num++;
				}
				return;
			}
			int inputCount2 = playable.GetInputCount();
			if (inputCount2 >= 1)
			{
				int num2 = 0;
				while (true)
				{
					FindMixers(node: playable.GetInput(num2), parent: playable, port: num2);
					if (inputCount2 == num2 + 1)
					{
						break;
					}
					num2++;
				}
				m_Mixers.Add(new WeightInfo
				{
					mixer = playable,
					parentMixer = parent,
					port = port
				});
			}
			else
			{
				m_Mixers.Add(new WeightInfo
				{
					mixer = playable,
					parentMixer = parent,
					port = port
				});
			}
		}

		public void Evaluate()
		{
			m_Output.SetWeight(1f);
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.AnimationOutputWeightProcessor.WeightInfo> mixers = m_Mixers;
			float num;
			if (mixers.Count < 1)
			{
				num = 1f;
			}
			else
			{
				int num2 = 0;
				while (true)
				{
					WeightInfo weightInfo = mixers[num2];
					num = WeightUtility.NormalizeMixer(weightInfo.mixer);
					weightInfo.parentMixer.SetInputWeight(weightInfo.port, num);
					mixers = m_Mixers;
					if (num2 + 1 >= mixers.Count)
					{
						break;
					}
					num2++;
				}
			}
			if (global::UnityEngine.Application.isPlaying)
			{
				m_Output.SetWeight(num);
			}
		}
	}
}
