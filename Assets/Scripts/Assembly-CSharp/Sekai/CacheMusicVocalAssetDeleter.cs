using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public class CacheMusicVocalAssetDeleter
	{
		private const int DEFAULT_ASSET_BUNDLE_DELETE_COUNT_PER_FRAME = 10;

		private readonly global::System.Collections.Generic.IReadOnlyDictionary<int, string> _allMusicVocalAssetBundleNames;

		private readonly ClientConfigMusicCacheNumModel _clientConfigMusicCacheNumModel;

		private readonly int _assetBundleDeleteCountPerFrame;

		private int[] _cachedMusicIds;

		private MasterMusicVocal[] _sortedCachedMusicVocals;

		private MasterMusicVocal[] _cachedMusicVocals;

		private MusicCacheNumType _cacheNumType;

		public MasterMusicVocal[] DeleteTargetMusicVocals { get; private set; }

		public int[] CacheTargetMusicVocalIds { get; private set; }

		public double TotalDeleteAssetBundleSize { get; private set; }

		public CacheMusicVocalAssetDeleter(MusicCacheSettingDataModel musicCacheSettingData, ClientConfigMusicCacheNumModel clientConfigMusicCacheNumModel, int assetBundleDeleteCountPerFrame = 10)
		{
			_cachedMusicIds = musicCacheSettingData.CachedMusicIds;
			_cacheNumType = musicCacheSettingData.CacheNumType;
			_clientConfigMusicCacheNumModel = clientConfigMusicCacheNumModel;
			_assetBundleDeleteCountPerFrame = assetBundleDeleteCountPerFrame;
			_allMusicVocalAssetBundleNames = CreateAllMusicVocalAssetBundleNames();
			UpdateCachedMusicVocalAssets();
		}

		public void SetCacheNumType(MusicCacheNumType cacheNumType)
		{
			_cacheNumType = cacheNumType;
			CacheTargetMusicVocalIds = CreateCacheTargetMusicVocalIds();
			UpdateDeleteTargetMusicVocals();
		}

		public async global::Cysharp.Threading.Tasks.UniTask DeleteExtraMusicVocalAssetBundle(global::System.Threading.CancellationToken cancellationToken, global::System.Action<int> onProgressedAssetBundleDelete)
		{
			int i = 0;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				MasterMusicVocal[] array = DeleteTargetMusicVocals;
				if (num >= array.Length)
				{
					break;
				}
				string liveMusicName = AssetBundleNames.GetLiveMusicName(array[(nint)num2].assetbundleName);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(liveMusicName))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.DeleteBundle(liveMusicName);
					int num3 = i;
					int assetBundleDeleteCountPerFrame = _assetBundleDeleteCountPerFrame;
					int num4 = num3;
					int num5 = num3;
					int num6 = assetBundleDeleteCountPerFrame;
					int num7 = num5;
					if (num4 - num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					} * assetBundleDeleteCountPerFrame == 0)
					{
						onProgressedAssetBundleDelete?.Invoke(num3);
						await global::Cysharp.Threading.Tasks.UniTask.Yield(cancellationToken);
					}
				}
				int num8 = i;
				i = num8 + 1;
				num = num8 + 1;
				num2 = (uint)(num8 + 1);
			}
		}

		public void SetMusicCacheSetting(MusicCacheSettingDataModel musicCacheSettingData)
		{
			_cachedMusicIds = musicCacheSettingData.CachedMusicIds;
			_cacheNumType = musicCacheSettingData.CacheNumType;
			UpdateCachedMusicVocalAssets();
		}

		public void UpdateCachedMusicVocalAssets()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal> dictionary = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocalAll()?.Where((MasterMusicVocal musicVocal) => _allMusicVocalAssetBundleNames.ContainsKey(musicVocal.id) && global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsClientBundleFile(_allMusicVocalAssetBundleNames[musicVocal.id])).ToDictionary((MasterMusicVocal musicVocal) => musicVocal.id, (MasterMusicVocal musicVocal) => musicVocal);
			if (dictionary == null)
			{
				dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal>();
			}
			_cachedMusicVocals = CreateCachedMusicVocals(dictionary);
			_sortedCachedMusicVocals = CreateSortedCachedMusicVocals(dictionary);
			CacheTargetMusicVocalIds = CreateCacheTargetMusicVocalIds();
			UpdateDeleteTargetMusicVocals();
		}

		private global::System.Collections.Generic.IReadOnlyDictionary<int, string> CreateAllMusicVocalAssetBundleNames()
		{
			global::System.Collections.Generic.Dictionary<int, string> dictionary = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocalAll()?.ToDictionary((MasterMusicVocal musicVocal) => musicVocal.id, (MasterMusicVocal musicVocal) => AssetBundleNames.GetLiveMusicName(musicVocal.assetbundleName));
			if (dictionary == null)
			{
				dictionary = new global::System.Collections.Generic.Dictionary<int, string>();
			}
			return dictionary;
		}

		private MasterMusicVocal[] CreateCachedMusicVocals(global::System.Collections.Generic.IReadOnlyDictionary<int, global::Sekai.MasterMusicVocal> assetBundleExistsMusicVocals)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal> list = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
			int[] cachedMusicIds = _cachedMusicIds;
			int num = cachedMusicIds.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (assetBundleExistsMusicVocals == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num4 = cachedMusicIds[(nint)num2];
					if (assetBundleExistsMusicVocals.TryGetValue(num4, out var value))
					{
						list.Add(value);
					}
					else
					{
						global::CP.LogUtility.LogError($"保存した楽曲ボーカルIDに対するアセットバンドルが存在しません > musicVocalId : {num4}");
					}
					int num5 = cachedMusicIds.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		private MasterMusicVocal[] CreateSortedCachedMusicVocals(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal> assetBundleExistsMusicVocals)
		{
			return global::System.Linq.Enumerable.Concat(second: (from musicVocalInfo in assetBundleExistsMusicVocals
				where !_cachedMusicIds.Contains(musicVocalInfo.Key)
				orderby musicVocalInfo.Value.archivePublishedAt descending
				select musicVocalInfo.Value).ToList(), first: _cachedMusicVocals).ToArray();
		}

		private int[] CreateCacheTargetMusicVocalIds()
		{
			MusicCacheNumType cacheNumType = _cacheNumType;
			global::System.Collections.Generic.IEnumerable<int> source;
			if ((uint)(cacheNumType + -1) < 3u)
			{
				source = global::System.Linq.Enumerable.Take(count: _clientConfigMusicCacheNumModel.MusicCacheNum[cacheNumType], source: _cachedMusicVocals.Select((MasterMusicVocal musicVocal) => musicVocal.id));
			}
			else
			{
				switch (cacheNumType)
				{
				case MusicCacheNumType.None:
					return new int[0];
				default:
					global::CP.LogUtility.LogError($"不正な楽曲アセット保存数種別です > {cacheNumType}");
					return _cachedMusicIds.ToArray();
				case MusicCacheNumType.MusicsAll:
					break;
				}
				source = _cachedMusicVocals.Select((MasterMusicVocal musicVocal) => musicVocal.id);
			}
			return source.ToArray();
		}

		private void UpdateDeleteTargetMusicVocals()
		{
			DeleteTargetMusicVocals = CreateDeleteTargetMusicVocals();
			TotalDeleteAssetBundleSize = GetTotalDeleteAssetBundleSize();
		}

		private MasterMusicVocal[] CreateDeleteTargetMusicVocals()
		{
			MusicCacheNumType cacheNumType = _cacheNumType;
			if ((uint)(cacheNumType + -1) < 3u)
			{
				int num = _clientConfigMusicCacheNumModel.MusicCacheNum[cacheNumType];
				int num2 = CacheTargetMusicVocalIds.Length;
				return _sortedCachedMusicVocals.Skip((num <= num2) ? num2 : num).ToArray();
			}
			switch (cacheNumType)
			{
			case MusicCacheNumType.None:
				return _sortedCachedMusicVocals;
			default:
				global::CP.LogUtility.LogError($"不正な楽曲アセット保存数種別です。削除する対象が取得できませんでした > {cacheNumType}");
				return new MasterMusicVocal[0];
			case MusicCacheNumType.MusicsAll:
				return new MasterMusicVocal[0];
			}
		}

		private double GetTotalDeleteAssetBundleSize()
		{
			return global::System.Math.Round(global::System.Math.Ceiling((double)DeleteTargetMusicVocals.Select((MasterMusicVocal musicVocal) => global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetClientBundleFileSize(AssetBundleNames.GetLiveMusicName(musicVocal.assetbundleName))).Sum() * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero);
		}
	}
}
