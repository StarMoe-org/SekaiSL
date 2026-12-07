using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 0f, 0f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(LutClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(ILutEffect))]
	public class LutTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.LutMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.LutMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Clips = GetClips().ToArray();
			scriptPlayable.GetBehaviour().Director = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return scriptPlayable;
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			LutBehaviour behaviour = (clip.asset as LutClip).Behaviour;
			if (behaviour != null)
			{
				if ((bool)behaviour.texture3D)
				{
					clip.displayName = "LUT: " + behaviour.texture3D.name;
				}
				else
				{
					clip.displayName = "Non LUT";
				}
			}
		}
	}
}
