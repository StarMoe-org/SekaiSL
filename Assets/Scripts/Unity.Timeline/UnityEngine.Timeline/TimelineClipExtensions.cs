using System;

namespace UnityEngine.Timeline
{
	public static class TimelineClipExtensions
	{
		private static readonly string k_UndoSetParentTrackText = "Move Clip";

		public static void MoveToTrack(this TimelineClip clip, TrackAsset destinationTrack)
		{
			global::System.SystemException ex;
			if (clip != null)
			{
				if (!(destinationTrack == null))
				{
					TrackAsset parentTrack = clip.parentTrack;
					global::UnityEngine.Object asset = clip.asset;
					if (!(asset == null))
					{
						string message;
						if (!(parentTrack == destinationTrack))
						{
							if (destinationTrack.ValidateClipType(asset.GetType()))
							{
								MoveToTrack_Impl(clip, destinationTrack, asset, parentTrack);
								return;
							}
							message = "Track " + destinationTrack.name + " cannot contain clips of type " + clip.GetType().Name + ".";
						}
						else
						{
							message = "TimelineClip is already on " + destinationTrack.name + ".";
						}
						throw new global::System.InvalidOperationException(message);
					}
					ex = new global::System.InvalidOperationException("Cannot move a TimelineClip to a different track if the TimelineClip's PlayableAsset is null.");
				}
				else
				{
					ex = new global::System.ArgumentNullException("Cannot move TimelineClip to a null track.");
				}
			}
			else
			{
				ex = new global::System.ArgumentNullException("'this' argument for MoveToTrack cannot be null.");
			}
			throw ex;
		}

		public static bool TryMoveToTrack(this TimelineClip clip, TrackAsset destinationTrack)
		{
			string paramName;
			if (clip != null)
			{
				if (!(destinationTrack == null))
				{
					TrackAsset parentTrack = clip.parentTrack;
					global::UnityEngine.Object asset = clip.asset;
					if (!(asset == null))
					{
						if (!(parentTrack != destinationTrack))
						{
							return false;
						}
						if (!destinationTrack.ValidateClipType(asset.GetType()))
						{
							return false;
						}
						MoveToTrack_Impl(clip, destinationTrack, asset, parentTrack);
						return true;
					}
					return false;
				}
				paramName = "Cannot move TimelineClip to a null parent.";
			}
			else
			{
				paramName = "'this' argument for TryMoveToTrack cannot be null.";
			}
			throw new global::System.ArgumentNullException(paramName);
		}

		private static void MoveToTrack_Impl(TimelineClip clip, TrackAsset destinationTrack, global::UnityEngine.Object asset, TrackAsset parentTrack)
		{
			bool flag = parentTrack != null;
			clip.SetParentTrack_Internal(destinationTrack);
			if (!(parentTrack == null))
			{
				if (!(parentTrack.timelineAsset != destinationTrack.timelineAsset))
				{
					return;
				}
				TimelineCreateUtilities.RemoveAssetFromObject(asset, parentTrack);
			}
			TimelineCreateUtilities.SaveAssetIntoObject(asset, destinationTrack);
		}
	}
}
