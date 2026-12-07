using System;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SaturationBlurClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(IPostEffect))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	public class SaturationBlurTrack : PostEffectTrackBase<SaturationBlurMixerBehaviour, SaturationBlurClip, SaturationBlurParamType>
	{
	}
}
