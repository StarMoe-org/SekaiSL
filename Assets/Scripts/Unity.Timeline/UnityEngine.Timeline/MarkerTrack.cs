using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	[TrackBindingType(typeof(global::UnityEngine.GameObject))]
	[HideInMenu]
	public class MarkerTrack : TrackAsset
	{
		public override global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding> outputs
		{
			get
			{
				if (this == timelineAsset?.markerTrack)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableBinding> list = new global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableBinding>();
					list.Add(global::UnityEngine.Playables.ScriptPlayableBinding.Create(name, (UnityEngine.Object)null, typeof(global::UnityEngine.GameObject)));
					return list;
				}
				return base.outputs;
			}
		}
	}
}
