using System;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(IPostEffect))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FadeOutClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	public class FadeOutTrack : PostEffectTrackBase<FadeOutMixerBehaviour, FadeOutClip, FadeOutParamType>
	{
	}
}
