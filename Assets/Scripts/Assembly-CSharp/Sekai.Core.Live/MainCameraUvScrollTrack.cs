using System;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(IPostEffect))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(MainCameraUvScrollClip))]
	public class MainCameraUvScrollTrack : PostEffectTrackBase<MainCameraUvScrollMixerBehaviour, MainCameraUvScrollClip, MainCameraUvScrollParamType>
	{
	}
}
