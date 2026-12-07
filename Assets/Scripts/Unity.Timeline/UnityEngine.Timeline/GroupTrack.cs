using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	[SupportsChildTracks(null, int.MaxValue)]
	[TrackClipType(typeof(TrackAsset))]
	public class GroupTrack : TrackAsset
	{
		public override global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding> outputs => global::UnityEngine.Playables.PlayableBinding.None;

		internal override bool CanCompileClips()
		{
			return false;
		}
	}
}
