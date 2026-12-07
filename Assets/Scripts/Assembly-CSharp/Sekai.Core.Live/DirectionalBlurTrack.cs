using System;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(DirectionalBlurClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(IPostEffect))]
	public class DirectionalBlurTrack : PostEffectTrackBase<DirectionalBlurMixerBehaviour, DirectionalBlurClip, DirectionalBlurParamType>
	{
	}
}
