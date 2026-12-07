using System;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(LightOverlayClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(IPostEffect))]
	public class LightOverlayTrack : PostEffectTrackBase<LightOverlayMixerBehaviour, LightOverlayClip, LightOverlayParamType>
	{
	}
}
