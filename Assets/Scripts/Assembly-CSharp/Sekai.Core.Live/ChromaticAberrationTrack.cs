using System;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ChromaticAberrationClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(IPostEffect))]
	public class ChromaticAberrationTrack : PostEffectTrackBase<ChromaticAberrationMixerBehaviour, ChromaticAberrationClip, ChromaticAberrationParamType>
	{
	}
}
