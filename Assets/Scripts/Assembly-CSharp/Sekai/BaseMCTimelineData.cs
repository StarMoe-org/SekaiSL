using System;
using System.Collections.Generic;
using System.Linq;
using CP.Extensions;


using UnityEngine.Timeline;

namespace Sekai
{
	public class BaseMCTimelineData : BaseVirtualLiveData
	{
		public global::UnityEngine.Timeline.TimelineAsset Timeline { get; private set; }

		public BaseMCTimelineData(MasterVirtualLiveSetlist setlist)
		{
			Setlist = setlist;
		}

		public override void Setup()
		{
			
			Timeline = AssetBundleUtility.LoadAsset<global::UnityEngine.Timeline.TimelineAsset>(AssetBundleNames.GetVirtualLivePerformerTimelineBundleName(Setlist.assetbundleName), Setlist.assetbundleName, disposeAssetBundle: true);
			if (Timeline == null)
			{
				LogError("MCDataが存在しない(name=" + Setlist.assetbundleName + ")");
				return;
			}
			Character3dIds = GetSpawnCharacterIdList().ToArray();
			MusicVocals = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
		}

		private global::System.Collections.Generic.List<int> GetSpawnCharacterIdList()
		{
			
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			
			return list;
		}

		public global::System.Collections.Generic.List<string> GetBGMList()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			
			
			return list;
		}

		private global::System.Collections.Generic.List<string> GetMoveMotionKey(global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> tracks)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (tracks.Count() != 0)
			{
				foreach (global::UnityEngine.Timeline.TrackAsset track in tracks)
				{
					foreach (global::UnityEngine.Timeline.TimelineClip clip in track.GetClips())
					{
						
						{
							
						}
						{
							
						}
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<string>();
			}
			return list;
		}

		

		

		private global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> GetClips(global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> tracks)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>();
			foreach (global::UnityEngine.Timeline.TrackAsset track in tracks)
			{
				list.AddRange(track.GetClips());
			}
			return list;
		}

		public global::System.Collections.Generic.List<string> GetStageObjectKeyList()
		{
			
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			
			return list;
		}

		public global::System.Collections.Generic.List<string> GetEffectKeyList()
		{
			
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			
			return list;
		}

		public override global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (!(Timeline == null))
			{
				bool flag = hashSet.Add(AssetBundleNames.GetVirtualLiveSEBundleName("se_vl"));
				string name = Timeline.name;
				bool flag2 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerVoiceBundleName((name != null) ? name : ""));
				foreach (string bGM in GetBGMList())
				{
					bool flag3 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerBGMBundleName(bGM));
				}
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
				
				
				
				
				
				
				
				
				
				global::System.Collections.Generic.List<string> list3 = new global::System.Collections.Generic.List<string>();
				list3.Add("w_lookleft_02");
				list3.Add("w_lookleft_01");
				list3.Add("w_lookright_02");
				list3.Add("w_lookright_01");
				list.AddRange(list3);
				foreach (string item in list)
				{
					if (!item.IsNullOrEmpty())
					{
						bool flag4 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerMotionBundleName(item));
					}
				}
				foreach (string item2 in list2)
				{
					if (!item2.IsNullOrEmpty())
					{
						bool flag5 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerFacialBundleName(item2));
					}
				}
				foreach (string stageObjectKey in GetStageObjectKeyList())
				{
					bool flag6 = hashSet.Add(AssetBundleNames.GetStageObjectBundleName(stageObjectKey));
				}
				foreach (string effectKey in GetEffectKeyList())
				{
					bool flag7 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerEffectBundleName(effectKey));
				}
				
			}
			return hashSet.ToList();
		}
	}
}
