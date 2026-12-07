using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public static class TrackAssetExtensions
	{
		public static GroupTrack GetGroup(this TrackAsset asset)
		{
			if (asset == null)
			{
				return null;
			}
			global::UnityEngine.Playables.PlayableAsset parent = asset.parent;
			if (parent is not null)
			{
				if (!(parent is GroupTrack))
				{
					return null;
				}
				return parent as GroupTrack;
			}
			return null;
		}

		public static void SetGroup(this TrackAsset asset, GroupTrack group)
		{
			if (asset == null || asset == group || asset.parent == group)
			{
				return;
			}
			if (group != null && asset.timelineAsset != group.timelineAsset)
			{
				throw new global::System.InvalidOperationException("Cannot assign to a group in a different timeline");
			}
			TimelineAsset timelineAsset = asset.timelineAsset;
			global::UnityEngine.Playables.PlayableAsset parent = asset.parent;
			TrackAsset trackAsset;
			TimelineAsset timelineAsset2;
			TrackAsset trackAsset2;
			if (parent is not null)
			{
				trackAsset = parent as TrackAsset;
				timelineAsset2 = parent as TimelineAsset;
				trackAsset2 = trackAsset;
			}
			else
			{
				trackAsset = null;
				timelineAsset2 = null;
				trackAsset2 = null;
			}
			if (trackAsset != null || timelineAsset2 != null)
			{
				if (timelineAsset2 != null)
				{
					timelineAsset2.RemoveTrack(asset);
				}
				else
				{
					if (trackAsset is null)
					{
						throw new global::System.NullReferenceException();
					}
					bool flag = trackAsset2.RemoveSubTrack(asset);
				}
			}
			if (group == null)
			{
				asset.parent = asset.timelineAsset;
				timelineAsset.AddTrackInternal(asset);
			}
			else
			{
				group.AddChild(asset);
			}
		}
	}
}
