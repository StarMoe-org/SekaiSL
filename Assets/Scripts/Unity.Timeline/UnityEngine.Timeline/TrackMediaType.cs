using System;

namespace UnityEngine.Timeline
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class)]
	[global::System.ObsoleteAttribute("TrackMediaType has been deprecated. It is no longer required, and will be removed in a future release.", false)]
	public class TrackMediaType : global::System.Attribute
	{
		public readonly TimelineAsset.MediaType m_MediaType;

		public TrackMediaType(TimelineAsset.MediaType mt)
		{
			m_MediaType = mt;
		}
	}
}
