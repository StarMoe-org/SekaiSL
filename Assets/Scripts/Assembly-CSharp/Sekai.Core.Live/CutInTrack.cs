using System.Linq;
using Sekai.Core.Live.Component;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CutInClip))]
	public class CutInTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CutInMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CutInMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::Sekai.Core.Live.Component.CutInController component2 = go.GetComponent<global::Sekai.Core.Live.Component.CutInController>();
			scriptPlayable.GetBehaviour().Clips = array;
			scriptPlayable.GetBehaviour().Director = component;
			scriptPlayable.GetBehaviour().Setup(component2);
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				global::UnityEngine.Object asset = clip.asset;
				CutInClip cutInClip = ((asset is null || !(asset is CutInClip)) ? null : (asset as CutInClip));
				if (!(cutInClip == null))
				{
					cutInClip.Setup(clip);
				}
			}
			return scriptPlayable;
		}
	}
}
