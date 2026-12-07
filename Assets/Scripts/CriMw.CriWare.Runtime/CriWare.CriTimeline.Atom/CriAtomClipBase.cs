#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Atom
{
	public abstract class CriAtomClipBase : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public bool stopWithoutRelease;

		public bool muted;

		public bool ignoreBlend;

		public bool loopWithinClip;

		public bool stopAtClipEnd = true;

		public CriAtomBehaviour templateBehaviour = new CriAtomBehaviour();

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private double clipDuration;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Looping | global::UnityEngine.Timeline.ClipCaps.SpeedMultiplier | global::UnityEngine.Timeline.ClipCaps.Blending;

		public override double duration
		{
			get
			{
				double num = clipDuration;
				return (!(num > 0.0)) ? 2.0 : num;
			}
		}

		public abstract string CueName { get; }

		public abstract string AcbPath { get; }

		public abstract string AwbPath { get; }

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::CriWare.CriTimeline.Atom.CriAtomBehaviour>.Create(graph, templateBehaviour);
		}

		public void SetClipDuration(double clipDuration)
		{
			this.clipDuration = clipDuration;
		}

		public abstract global::CriWare.CriAtomExAcb GetAcb();

		public abstract void SetCueFromAtomSource(global::CriWare.CriAtomSourceBase atomSource);
	}
}

#endif
