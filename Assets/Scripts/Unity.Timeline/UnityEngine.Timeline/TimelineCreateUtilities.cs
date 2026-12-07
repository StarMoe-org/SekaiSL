using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal static class TimelineCreateUtilities
	{
		public static string GenerateUniqueActorName(global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> tracks, string name)
		{
			if (tracks.Exists((global::UnityEngine.ScriptableObject x) => x is not null && x.name == name))
			{
				string text = name;
				int num;
				if (string.IsNullOrEmpty(text))
				{
					num = 0;
				}
				else
				{
					string text2 = name;
					if (text2[text2.Length + -1] != ')')
					{
						num = 0;
					}
					else
					{
						int num2 = name.LastIndexOf('(');
						if (num2 < 1)
						{
							num = 0;
						}
						else
						{
							string text3 = name;
							if (!int.TryParse(text3.Substring(num2 + 1, text3.Length - num2 + -2), out var result))
							{
								num = result;
							}
							else
							{
								text = name.Substring(0, num2);
								num = result + 1;
							}
						}
					}
				}
				string arg = text.TrimEnd();
				if (num <= 2147478647)
				{
					int num3 = num;
					while (true)
					{
						if (num3 >= 1)
						{
							string result2 = $"{arg} ({num3})";
							if (!tracks.Exists((global::UnityEngine.ScriptableObject x) => x is not null && x.name == result2))
							{
								return result2;
							}
						}
						if (num3 + 1 >= num + 5000)
						{
							break;
						}
						num3++;
					}
					return name;
				}
				return name;
			}
			return name;
		}

		public static void SaveAssetIntoObject(global::UnityEngine.Object childAsset, global::UnityEngine.Object masterAsset)
		{
			if (!(childAsset == null) && !(masterAsset == null))
			{
				global::UnityEngine.HideFlags hideFlags = masterAsset.hideFlags;
				global::UnityEngine.HideFlags hideFlags2 = childAsset.hideFlags;
				childAsset.hideFlags = (((((((uint)hideFlags >> 2) & 1) << 2) | ((((uint)hideFlags >> 4) & 3) << 4)) == 0) ? (hideFlags2 | global::UnityEngine.HideFlags.HideInHierarchy) : (hideFlags2 | global::UnityEngine.HideFlags.DontSave));
			}
		}

		public static void RemoveAssetFromObject(global::UnityEngine.Object childAsset, global::UnityEngine.Object masterAsset)
		{
			if (!(childAsset == null))
			{
				_ = masterAsset == null;
			}
		}

		public static global::UnityEngine.AnimationClip CreateAnimationClipForTrack(string name, TrackAsset track, bool isLegacy)
		{
			TimelineAsset timelineAsset = ((track != null) ? track.timelineAsset : null);
			global::UnityEngine.HideFlags hideFlags = ((track != null) ? ((global::UnityEngine.HideFlags)((uint)track.hideFlags >> 1 << 1)) : global::UnityEngine.HideFlags.None);
			global::UnityEngine.AnimationClip animationClip = new global::UnityEngine.AnimationClip();
			animationClip.legacy = isLegacy;
			animationClip.name = name;
			if (timelineAsset == null)
			{
				animationClip.frameRate = (float)TimelineAsset.EditorSettings.kDefaultFrameRate;
				SaveAssetIntoObject(animationClip, timelineAsset);
				animationClip.hideFlags = hideFlags;
				return animationClip;
			}
			animationClip.frameRate = (float)timelineAsset.editorSettings.frameRate;
			SaveAssetIntoObject(animationClip, timelineAsset);
			animationClip.hideFlags = hideFlags;
			return animationClip;
		}

		public static bool ValidateParentTrack(TrackAsset parent, global::System.Type childType)
		{
			if (!(childType == null))
			{
				if (!typeof(TrackAsset).IsAssignableFrom(childType))
				{
					return false;
				}
				if (!(parent == null))
				{
					if (parent is ILayerable && !parent.isSubTrack && parent.GetType() == childType)
					{
						return true;
					}
					global::System.Attribute customAttribute = global::System.Attribute.GetCustomAttribute(parent.GetType(), typeof(SupportsChildTracksAttribute));
					if (customAttribute == null)
					{
						return false;
					}
					if (!(customAttribute is SupportsChildTracksAttribute))
					{
						return false;
					}
					SupportsChildTracksAttribute supportsChildTracksAttribute = customAttribute as SupportsChildTracksAttribute;
					if (supportsChildTracksAttribute.childType == null)
					{
						return true;
					}
					if (!(childType == supportsChildTracksAttribute.childType))
					{
						return false;
					}
					TrackAsset trackAsset = parent;
					int num = 0;
					while (trackAsset != null)
					{
						if (!trackAsset.isSubTrack)
						{
							return num < supportsChildTracksAttribute.levels;
						}
						global::UnityEngine.Playables.PlayableAsset parent2 = trackAsset.parent;
						trackAsset = ((parent2 is null || !(parent2 is TrackAsset)) ? null : (parent2 as TrackAsset));
						num++;
					}
					return num < supportsChildTracksAttribute.levels;
				}
				return true;
			}
			return false;
		}
	}
}
