using System;
using ReSekai.Decompiler;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public class DirectorControlPlayable : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Playables.PlayableDirector director;

		private bool m_SyncTime;

		private double m_AssetDuration = double.MaxValue;

		public static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.DirectorControlPlayable> Create(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.Playables.PlayableDirector director)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.DirectorControlPlayable> result;
			if (!(director == null))
			{
				result = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.DirectorControlPlayable>.Create(graph);
				result.GetBehaviour().director = director;
			}
			else
			{
				result = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.DirectorControlPlayable>.Null;
			}
			return result;
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			if (director != null && director.playableAsset != null)
			{
				director.Stop();
			}
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (!(director == null) && director.isActiveAndEnabled && !(director.playableAsset == null))
			{
				bool syncTime = m_SyncTime;
				global::UnityEngine.Playables.FrameData info2 = info;
				m_SyncTime = (info2.evaluationType == global::UnityEngine.Playables.FrameData.EvaluationType.Evaluate || DetectDiscontinuity(playable, info2)) | syncTime;
				SyncSpeed(info2.effectiveSpeed);
				SyncStart(playable.GetGraph(), playable.GetTime());
			}
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			m_SyncTime = true;
			if (director != null && director.playableAsset != null)
			{
				m_AssetDuration = director.playableAsset.duration;
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (director != null && director.playableAsset != null)
			{
				global::UnityEngine.Playables.PlayState effectivePlayState = ((global::UnityEngine.Playables.FrameData)info).effectivePlayState;
				global::UnityEngine.Playables.PlayableDirector playableDirector = director;
				if (effectivePlayState == global::UnityEngine.Playables.PlayState.Playing)
				{
					playableDirector.Pause();
				}
				else
				{
					playableDirector.Stop();
				}
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (director == null || !director.isActiveAndEnabled || director.playableAsset == null)
			{
				return;
			}
			if (m_SyncTime || DetectOutOfSync(playable))
			{
				UpdateTime(playable);
				bool flag = director.playableGraph.IsValid();
				global::UnityEngine.Playables.PlayableDirector playableDirector = director;
				if (flag)
				{
					playableDirector.playableGraph.Evaluate();
					director.playableGraph.SynchronizeEvaluation(playable.GetGraph());
				}
				else
				{
					playableDirector.Evaluate();
				}
			}
			m_SyncTime = false;
			SyncStop(playable.GetGraph(), playable.GetTime());
		}

		private void SyncSpeed(double speed)
		{
			if (!director.playableGraph.IsValid())
			{
				return;
			}
			int rootPlayableCount = director.playableGraph.GetRootPlayableCount();
			if (rootPlayableCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::UnityEngine.Playables.Playable rootPlayable = director.playableGraph.GetRootPlayable(num);
				if (rootPlayable.IsValid())
				{
					rootPlayable.SetSpeed(speed);
				}
				if (rootPlayableCount == num + 1)
				{
					break;
				}
				num++;
			}
		}

		private void SyncStart(global::UnityEngine.Playables.PlayableGraph graph, double time)
		{
			if (director.state == global::UnityEngine.Playables.PlayState.Playing)
			{
				return;
			}
			global::UnityEngine.Playables.PlayableGraph playableGraph = graph;
			if (playableGraph.IsPlaying() && (director.extrapolationMode != global::UnityEngine.Playables.DirectorWrapMode.None || !(m_AssetDuration < time)))
			{
				bool flag = playableGraph.IsMatchFrameRateEnabled();
				global::UnityEngine.Playables.PlayableDirector playableDirector = director;
				if (flag)
				{
					playableDirector.Play(playableGraph.GetFrameRate());
				}
				else
				{
					playableDirector.Play();
				}
			}
		}

		private void SyncStop(global::UnityEngine.Playables.PlayableGraph graph, double time)
		{
			if (director.state == global::UnityEngine.Playables.PlayState.Paused)
			{
				return;
			}
			global::UnityEngine.Playables.PlayableGraph playableGraph = graph;
			if ((playableGraph.IsPlaying() && (director.extrapolationMode != global::UnityEngine.Playables.DirectorWrapMode.None || m_AssetDuration > time)) || director.state == global::UnityEngine.Playables.PlayState.Paused)
			{
				return;
			}
			if (director.extrapolationMode != global::UnityEngine.Playables.DirectorWrapMode.None || !(m_AssetDuration < time))
			{
				if (!playableGraph.IsPlaying())
				{
					director.Pause();
				}
			}
			else
			{
				director.Pause();
			}
		}

		private bool DetectDiscontinuity(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			return global::System.Math.Abs(playable.GetTime() - playable.GetPreviousTime() - info.m_DeltaTime * (double)info.m_EffectiveSpeed) > 1E-12;
		}

		private bool DetectOutOfSync(global::UnityEngine.Playables.Playable playable)
		{
			double num = playable.GetTime();
			double time;
			float epsilon;
			if (playable.GetTime() >= m_AssetDuration)
			{
				switch (director.extrapolationMode)
				{
				default:
					time = director.time;
					epsilon = global::UnityEngine.Mathf.Epsilon;
					return !(global::System.Math.Abs((float)time - (float)num) < ((!(((!(global::System.Math.Abs((float)num) > global::System.Math.Abs((float)time))) ? global::System.Math.Abs((float)time) : global::System.Math.Abs((float)num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs((float)num) > global::System.Math.Abs((float)time))) ? global::System.Math.Abs((float)time) : global::System.Math.Abs((float)num)) * 1E-06f)));
				case global::UnityEngine.Playables.DirectorWrapMode.Loop:
					num = global::ReSekai.Decompiler.NativeImports.fmod(num, m_AssetDuration);
					break;
				case global::UnityEngine.Playables.DirectorWrapMode.Hold:
				case global::UnityEngine.Playables.DirectorWrapMode.None:
					num = m_AssetDuration;
					break;
				}
			}
			time = director.time;
			epsilon = global::UnityEngine.Mathf.Epsilon;
			return !(global::System.Math.Abs((float)time - (float)num) < ((!(((!(global::System.Math.Abs((float)num) > global::System.Math.Abs((float)time))) ? global::System.Math.Abs((float)time) : global::System.Math.Abs((float)num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs((float)num) > global::System.Math.Abs((float)time))) ? global::System.Math.Abs((float)time) : global::System.Math.Abs((float)num)) * 1E-06f)));
		}

		private void UpdateTime(global::UnityEngine.Playables.Playable playable)
		{
			double num = global::System.Math.Max(0.1, director.playableAsset.duration);
			global::UnityEngine.Playables.PlayableDirector playableDirector;
			double time;
			switch (director.extrapolationMode)
			{
			default:
				return;
			case global::UnityEngine.Playables.DirectorWrapMode.Loop:
				playableDirector = director;
				time = global::System.Math.Max(0.0, global::ReSekai.Decompiler.NativeImports.fmod(playable.GetTime(), num));
				break;
			case global::UnityEngine.Playables.DirectorWrapMode.Hold:
			case global::UnityEngine.Playables.DirectorWrapMode.None:
				playableDirector = director;
				time = global::System.Math.Min(num, global::System.Math.Max(0.0, playable.GetTime()));
				break;
			}
			playableDirector.time = time;
		}
	}
}
