using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Core;



namespace Sekai
{
	public class LiveData : BaseVirtualLiveData
	{
		private static readonly string[] timelineBundleNames = new string[2] { "live_pv/timeline/{0}/character", "live_pv/timeline/{0}/camera" };

		public bool IsExistsLivePerformanceTimeline { get; private set; }

		public global::Sekai.Core.MusicVideoData MusicVideoData { get; private set; }

		

		public MasterMusicVocal Vocal { get; private set; }

		public string[] TimelineBundleNames { get; private set; }

		public float MusicVideoStartTime { get; private set; }

		public LiveData(MasterVirtualLiveSetlist setlist)
		{
			Setlist = setlist;
		}

		public override void Setup()
		{
			
			Character3dIds = Setlist.Character3dIds;
			Vocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(Setlist.musicVocalId.Value);
			if (Vocal == null)
			{
				LogError($"MusicVocalが存在しない(id={Setlist.musicVocalId.Value})");
			}
			global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal> list = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
			list.Add(Vocal);
			MusicVocals = list;
			
			
			
			if (MusicVideoData == null)
			{
				
			}
			int musicId = ((MusicVideoData != null) ? MusicVideoData.Id : 0);
			
			string[] array;
			{
				
				
			}
			
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(Vocal?.musicId ?? 0);
			float num;
			if (masterMusicAll == null)
			{
				num = 0f;
			}
			else
			{
				MasterMusic music = masterMusicAll.music;
				if (music == null)
				{
					num = 0f;
				}
				else
				{
					float fillerSec = music.fillerSec;
					float? num2 = null;
					num = new float?(fillerSec).GetValueOrDefault();
				}
			}
			MasterVirtualLiveSetlist setlist = Setlist;
			MusicVideoStartTime = num;
			string virtualLiveAddonSettingsBundleName = AssetBundleNames.GetVirtualLiveAddonSettingsBundleName(musicId, setlist.assetbundleName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(virtualLiveAddonSettingsBundleName))
			{
				
			}
			else
			{
				
			}
		}

		public override global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			bool flag = hashSet.Add(AssetBundleNames.GetLiveMusicName(Vocal.assetbundleName));
			hashSet.UnionWith(TimelineBundleNames);
			if (MusicVideoData != null)
			{
				hashSet.UnionWith(MusicVideoData.CharacterInfos.Where((global::Sekai.Core.CharacterInfo x) => !x.IsInsertCharacter).SelectMany((global::Sekai.Core.CharacterInfo x) => global::System.Linq.Enumerable.Select(x.MusicItemInfos, (global::Sekai.Core.MusicItemInfo y) => AssetBundleNames.GetLiveMusicItemModelName(y.Id.ToString("0000")))));
			}
			
			
			return hashSet.ToList();
		}
	}
}
