using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai
{
	public sealed class MusicVocalAssetCacheInfoUpdater
	{
		private readonly MusicCacheSettingDataModel _cacheSettingModel;

		private readonly global::System.Collections.Generic.List<int> _cacheTargetMusicVocalIds;

		public MusicVocalAssetCacheInfoUpdater()
		{
			_cacheSettingModel = new MusicCacheSettingDataModel();
			_cacheTargetMusicVocalIds = ((!_cacheSettingModel.Exists) ? new global::System.Collections.Generic.List<int>() : _cacheSettingModel.CachedMusicIds.ToList());
		}

		public void AddCacheTargetMusicVocalId(int musicVocalId)
		{
			if (!_cacheTargetMusicVocalIds.Contains(musicVocalId))
			{
				_cacheTargetMusicVocalIds.Insert(0, musicVocalId);
			}
		}

		public void AddCacheTargetMusicVocalId(BootDataBase bootData)
		{
			if (bootData != null)
			{
				if (bootData is LiveBootDataBase)
				{
					AddCacheTargetMusicVocalId((bootData as LiveBootDataBase).MusicData.Vocal.id);
				}
				else
				{
					
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "楽曲ボーカルIDのダウンロード履歴追加対象外のライブです > bootData : " + bootData.GetType().Name);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("BootDataがnullです");
			}
		}

		public void Save()
		{
			MusicCacheSettingData.SaveToStorage(_cacheSettingModel.CacheNumType, _cacheTargetMusicVocalIds.ToArray());
		}
	}
}
