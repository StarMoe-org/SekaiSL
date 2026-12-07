using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class CutInClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		[global::UnityEngine.SerializeField]
		private int cutinIndex;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color entryTransitionColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private float entryTransitionInDuration = 2f;

		[global::UnityEngine.SerializeField]
		private float entryTransitionOutDuration = 1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color exitTransitionColor;

		[global::UnityEngine.SerializeField]
		private float exitTransitionInDuration;

		[global::UnityEngine.SerializeField]
		private float exitTransitionOutDuration;

		public const double OFF_SCREEN_SIMULATE_DURATION = 2.0;

		public int CutinIndex => cutinIndex;

		public global::UnityEngine.Color EntryTransitionColor => entryTransitionColor;

		public float EntryTransitionInDuration => entryTransitionInDuration;

		public float EntryTransitionOutDuration => entryTransitionOutDuration;

		public global::UnityEngine.Color ExitTransitionColor => exitTransitionColor;

		public float ExitTransitionInDuration => exitTransitionInDuration;

		public float ExitTransitionOutDuration => exitTransitionOutDuration;

		public double Start { get; private set; }

		public double Duration { get; set; }

		public double End { get; set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		public void Setup(global::UnityEngine.Timeline.TimelineClip clip)
		{
			Start = clip.start;
			Duration = clip.duration;
			End = clip.end;
		}

		public bool ContainsWithTransition(double time)
		{
			float num = entryTransitionInDuration;
			double num2 = Start;
			if (num2 - (double)num <= time)
			{
				if (!(num2 + Duration + (double)exitTransitionOutDuration >= time))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public bool Contains(double time)
		{
			double num = Start;
			if (num <= time)
			{
				if (!(num + Duration >= time))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public bool ContainsCutInOffScreenSimulate(double time)
		{
			double num = Start;
			return num >= time && num + -2.0 <= time;
		}

		public bool ContainsMainOffScreenSimulate(double time)
		{
			double num = End;
			return num >= time && num + -2.0 <= time;
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph);
		}

		public CutInClip()
		{
			exitTransitionColor.r = 1f;
			exitTransitionColor.g = 1f;
			exitTransitionColor.b = 1f;
			exitTransitionColor.a = 1f;
			exitTransitionInDuration = 1f;
			exitTransitionOutDuration = 2f;
		}
	}
}
