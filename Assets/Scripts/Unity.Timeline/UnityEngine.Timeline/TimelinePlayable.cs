using System;
using System.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Audio;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public class TimelinePlayable : global::UnityEngine.Playables.PlayableBehaviour
	{
		private IntervalTree<RuntimeElement> m_IntervalTree = new IntervalTree<RuntimeElement>();

		private global::System.Collections.Generic.List<global::UnityEngine.Timeline.RuntimeElement> m_ActiveClips = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.RuntimeElement>();

		private global::System.Collections.Generic.List<global::UnityEngine.Timeline.RuntimeElement> m_CurrentListOfActiveClips;

		private int m_ActiveBit;

		private global::System.Collections.Generic.List<global::UnityEngine.Timeline.ITimelineEvaluateCallback> m_EvaluateCallbacks = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.ITimelineEvaluateCallback>();

		private global::System.Collections.Generic.Dictionary<global::UnityEngine.Timeline.TrackAsset, global::UnityEngine.Playables.Playable> m_PlayableCache = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Timeline.TrackAsset, global::UnityEngine.Playables.Playable>();

		internal static bool muteAudioScrubbing = true;

		public static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimelinePlayable> Create(global::UnityEngine.Playables.PlayableGraph graph, global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> tracks, global::UnityEngine.GameObject go, bool autoRebalance, bool createOutputs)
		{
			string message;
			string paramName;
			if (tracks != null)
			{
				if (!(go == null))
				{
					global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimelinePlayable> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimelinePlayable>.Create(graph);
					scriptPlayable.SetTraversalMode(global::UnityEngine.Playables.PlayableTraversalMode.Passthrough);
					scriptPlayable.GetBehaviour().Compile(graph, scriptPlayable, tracks, go, autoRebalance: false, createOutputs);
					return scriptPlayable;
				}
				message = "go";
				paramName = "GameObject parameter is null";
			}
			else
			{
				message = "tracks";
				paramName = "Tracks list is null";
			}
			throw new global::System.ArgumentNullException(paramName, message);
		}

		public void Compile(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.Playables.Playable timelinePlayable, global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> tracks, global::UnityEngine.GameObject go, bool autoRebalance, bool createOutputs)
		{
			string message;
			string paramName;
			if (tracks != null)
			{
				if (!(go == null))
				{
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(tracks);
					int count = list.Count;
					m_CurrentListOfActiveClips = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.RuntimeElement>(count * 3);
					m_ActiveClips = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.RuntimeElement>(count * 3);
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.ITimelineEvaluateCallback> evaluateCallbacks = m_EvaluateCallbacks;
					int count2 = evaluateCallbacks.Count;
					evaluateCallbacks.Clear();
					m_PlayableCache.Clear();
					CompileTrackList(graph, timelinePlayable, list, go, createOutputs);
					return;
				}
				message = "go";
				paramName = "GameObject parameter is null";
			}
			else
			{
				message = "tracks";
				paramName = "Tracks list is null";
			}
			throw new global::System.ArgumentNullException(paramName, message);
		}

		private void CompileTrackList(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.Playables.Playable timelinePlayable, global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> tracks, global::UnityEngine.GameObject go, bool createOutputs)
		{
			foreach (TrackAsset track in tracks)
			{
				if (track.IsCompilable() && !m_PlayableCache.ContainsKey(track))
				{
					track.SortClips();
					global::UnityEngine.Playables.Playable playable = CreateTrackPlayable(graph, timelinePlayable, track, go, createOutputs);
				}
			}
		}

		private void CreateTrackOutput(global::UnityEngine.Playables.PlayableGraph graph, TrackAsset track, global::UnityEngine.GameObject go, global::UnityEngine.Playables.Playable playable, int port)
		{
			if (track.isSubTrack)
			{
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding output in track.outputs)
			{
				global::UnityEngine.Playables.PlayableOutput playableOutput = output.CreateOutput(graph);
				global::UnityEngine.Playables.PlayableOutputExtensions.SetReferenceObject(value: output.sourceObject, output: playableOutput);
				playableOutput.SetSourcePlayable(playable, port);
				playableOutput.SetWeight(1f);
				if (track as AnimationTrack != null)
				{
					EvaluateWeightsForAnimationPlayableOutput(null, (global::UnityEngine.Animations.AnimationPlayableOutput)playableOutput);
				}
				if (playableOutput.IsPlayableOutputOfType<global::UnityEngine.Audio.AudioPlayableOutput>())
				{
					((global::UnityEngine.Audio.AudioPlayableOutput)playableOutput).SetEvaluateOnSeek(!muteAudioScrubbing);
				}
				if (!(track.timelineAsset.markerTrack == track))
				{
					continue;
				}
				global::UnityEngine.Playables.PlayableOutputExtensions.SetUserData(value: go.GetComponent<global::UnityEngine.Playables.PlayableDirector>(), output: playableOutput);
				global::UnityEngine.Playables.INotificationReceiver[] components = go.GetComponents<global::UnityEngine.Playables.INotificationReceiver>();
				if (components.Length < 1)
				{
					continue;
				}
				long num = 0L;
				while (true)
				{
					global::UnityEngine.Playables.PlayableOutputExtensions.AddNotificationReceiver(receiver: components[(nint)num], output: playableOutput);
					if (num + 1L >= components.Length)
					{
						break;
					}
					num++;
				}
			}
		}

		private void EvaluateWeightsForAnimationPlayableOutput(TrackAsset track, global::UnityEngine.Animations.AnimationPlayableOutput animOutput)
		{
			m_EvaluateCallbacks.Add(new AnimationOutputWeightProcessor(animOutput));
		}

		private void EvaluateAnimationPreviewUpdateCallback(TrackAsset track, global::UnityEngine.Animations.AnimationPlayableOutput animOutput)
		{
			m_EvaluateCallbacks.Add(new AnimationPreviewUpdateCallback(animOutput));
		}

		private global::UnityEngine.Playables.Playable CreateTrackPlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.Playables.Playable timelinePlayable, TrackAsset track, global::UnityEngine.GameObject go, bool createOutputs)
		{
			global::UnityEngine.Playables.Playable playable;
			global::UnityEngine.Playables.Playable value;
			if (!track.IsCompilable())
			{
				playable = timelinePlayable;
			}
			else if (m_PlayableCache.TryGetValue(track, out value))
			{
				playable = value;
			}
			else
			{
				if (track.name == "root")
				{
					return timelinePlayable;
				}
				global::UnityEngine.Playables.PlayableAsset parent = track.parent;
				TrackAsset trackAsset = ((parent is null) ? null : (parent as TrackAsset));
				global::UnityEngine.Playables.Playable playable2 = ((trackAsset != null) ? CreateTrackPlayable(graph, timelinePlayable, trackAsset, go, createOutputs) : timelinePlayable);
				playable = track.CreatePlayableGraph(graph, go, m_IntervalTree, timelinePlayable);
				if (!playable.IsValid())
				{
					throw new global::System.InvalidOperationException(track.name + "(" + track.GetType()?.ToString() + ") did not produce a valid playable.");
				}
				if (playable2.IsValid())
				{
					if (!playable.IsValid())
					{
						CacheTrack(track, playable, 0, default);
					}
					else
					{
						int inputCount = playable2.GetInputCount();
						playable2.SetInputCount(inputCount + 1);
						global::UnityEngine.Playables.PlayableGraph graph2 = graph;
						bool flag = graph2.Connect(playable, 0, playable2, inputCount);
						playable2.SetInputWeight(inputCount, 1f);
						if (!flag || !createOutputs)
						{
							if (flag)
							{
								int inputCount2 = playable2.GetInputCount();
								CacheTrack(track, playable, 0, default);
							}
							else
							{
								CacheTrack(track, playable, 0, default);
							}
						}
						else
						{
							CreateTrackOutput(graph2, track, go, playable2, playable2.GetInputCount() + -1);
							int inputCount2 = playable2.GetInputCount();
							CacheTrack(track, playable, 0, default);
						}
					}
				}
				else
				{
					CacheTrack(track, playable, 0, default);
				}
			}
			return playable;
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			Evaluate(playable, info);
		}

		private void Evaluate(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData frameData)
		{
			if (m_IntervalTree == null)
			{
				return;
			}
			double time = playable.GetTime();
			int activeBit = m_ActiveBit;
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.RuntimeElement> currentListOfActiveClips = m_CurrentListOfActiveClips;
			m_ActiveBit = ((activeBit == 0) ? 1 : 0) & 1;
			int count = currentListOfActiveClips.Count;
			currentListOfActiveClips.Clear();
			m_IntervalTree.IntersectsWith(DiscreteTime.GetNearestTick(time), m_CurrentListOfActiveClips);
			foreach (RuntimeElement currentListOfActiveClip in m_CurrentListOfActiveClips)
			{
				currentListOfActiveClip.intervalBit = m_ActiveBit;
			}
			double duration = playable.GetDuration();
			DiscreteTime discreteTime = default;
			double rootDuration = (double)new DiscreteTime(duration);
			foreach (RuntimeElement activeClip in m_ActiveClips)
			{
				if (activeClip.intervalBit != m_ActiveBit)
				{
					activeClip.DisableAt(time, rootDuration, frameData);
				}
			}
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.RuntimeElement> activeClips = m_ActiveClips;
			int count2 = activeClips.Count;
			activeClips.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.RuntimeElement> currentListOfActiveClips2 = m_CurrentListOfActiveClips;
			for (int num = 0; num < currentListOfActiveClips2.Count; num++)
			{
				currentListOfActiveClips2[num].EvaluateAt(time, frameData);
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.RuntimeElement> currentListOfActiveClips3 = m_CurrentListOfActiveClips;
				m_ActiveClips.Add(currentListOfActiveClips3[num]);
				currentListOfActiveClips2 = m_CurrentListOfActiveClips;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.ITimelineEvaluateCallback> evaluateCallbacks = m_EvaluateCallbacks;
			int count3 = evaluateCallbacks.Count;
			if (count3 < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				evaluateCallbacks[num2].Evaluate();
				if (num2 + 1 == count3)
				{
					break;
				}
				evaluateCallbacks = m_EvaluateCallbacks;
				num2++;
			}
		}

		private void CacheTrack(TrackAsset track, global::UnityEngine.Playables.Playable playable, int port, global::UnityEngine.Playables.Playable parent)
		{
			m_PlayableCache[track] = playable;
		}

		private static void ForAOTCompilationOnly()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTree<global::UnityEngine.Timeline.RuntimeElement>.Entry> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTree<global::UnityEngine.Timeline.RuntimeElement>.Entry>();
		}
	}
}
