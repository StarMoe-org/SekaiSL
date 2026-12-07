using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Sekai.Live;

namespace Sekai
{
	public static class MVSaveSettingUtility
	{
		internal struct MVCacheKey : global::System.IEquatable<global::Sekai.MVSaveSettingUtility.MVCacheKey>
		{
			public int MusicId;

			public int VariantId;

			public bool IsLegacy;

			public MVCacheKey(int musicId, int variantId, bool isLegacy)
			{
				MusicId = musicId;
				VariantId = variantId;
				IsLegacy = isLegacy;
			}

			public bool Equals(MVCacheKey other)
			{
				if (MusicId == other.MusicId)
				{
					return VariantId == other.VariantId;
				}
				return false;
			}

			public override bool Equals(object obj)
			{
				if (obj != null)
				{
					if (!(obj is MVCacheKey))
					{
						return false;
					}
					MVCacheKey reference = (MVCacheKey)obj;
					int musicId = reference.MusicId;
					int variantId = reference.VariantId;
					if (MusicId != musicId)
					{
						return false;
					}
					return VariantId == variantId;
				}
				return false;
			}

			public override int GetHashCode()
			{
				return (MusicId * 397) ^ VariantId;
			}
		}

		public static string ConvertMVCacheSettingTypeToSettingText(MVCacheSettingType type)
		{
			return WordingManager.Get(((uint)(type + -1) > 3u) ? "WORD_NOT_SAVE" : (type switch
			{
				MVCacheSettingType.Musics10 => "WORD_10_SONGS", 
				MVCacheSettingType.Musics30 => "WORD_30_SONGS", 
				MVCacheSettingType.Musics50 => "WORD_50_SONGS", 
				_ => "WORD_ALL_SAVE", 
			}));
		}

		public static int ConvertMVCacheSettingTypeToCacheNum(MVCacheSettingType type)
		{
			if ((uint)(type + -1) <= 3u)
			{
				return (type + -1 == MVCacheSettingType.None) ? 10 : ((type + -1 == MVCacheSettingType.Musics10) ? 30 : ((type + -1 != MVCacheSettingType.Musics30) ? 100000 : 50));
			}
			return 0;
		}

		private static global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> GetCacheKeyList(MVCacheSettingData mvCacheSettingDataConfig, MusicCategory category)
		{
			global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> list = new global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey>();
			global::System.Collections.Generic.HashSet<global::Sekai.MVSaveSettingUtility.MVCacheKey> keySet = new global::System.Collections.Generic.HashSet<global::Sekai.MVSaveSettingUtility.MVCacheKey>();
			global::System.Collections.Generic.List<int> cacheMVIdsByCategory = mvCacheSettingDataConfig.GetCacheMVIdsByCategory(category);
			if (cacheMVIdsByCategory != null)
			{
				foreach (int item in cacheMVIdsByCategory)
				{
					AddKeyIfNotExists(list, keySet, new MVCacheKey
					{
						MusicId = item,
						IsLegacy = true
					});
				}
			}
			if (category == MusicCategory.mv_2d)
			{
				foreach (MVCacheEntry orCreateCache2DMVEntry in mvCacheSettingDataConfig.GetOrCreateCache2DMVEntries())
				{
					int musicId = orCreateCache2DMVEntry.MusicId;
					int variantId = orCreateCache2DMVEntry.VariantId;
					AddKeyIfNotExists(list, keySet, new MVCacheKey
					{
						MusicId = musicId,
						VariantId = variantId
					});
				}
			}
			return list;
		}

		private static void ApplyCacheKeyList(MVCacheSettingData mvCacheSettingDataConfig, MusicCategory category, global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> keyList)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::Sekai.MVCacheEntry> list2 = new global::System.Collections.Generic.List<global::Sekai.MVCacheEntry>();
			foreach (MVCacheKey key in keyList)
			{
				if (!key.IsLegacy)
				{
					MVCacheEntry mVCacheEntry = new MVCacheEntry();
					mVCacheEntry.MusicId = key.MusicId;
					mVCacheEntry.VariantId = key.VariantId;
					list2.Add(mVCacheEntry);
				}
				else
				{
					list.Add(key.MusicId);
				}
			}
			mvCacheSettingDataConfig.SetCacheMVIds(category, list);
			if (category == MusicCategory.mv_2d)
			{
				mvCacheSettingDataConfig.SetCache2DMVEntries(list2);
			}
		}

		private static void AddKeyIfNotExists(global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> keyList, global::System.Collections.Generic.HashSet<global::Sekai.MVSaveSettingUtility.MVCacheKey> keySet, MVCacheKey key)
		{
			if (keySet.Add(key))
			{
				keyList.Add(key);
			}
		}

		private static global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> GetLocalCacheMVKeyList(MusicCategory category, global::System.Collections.Generic.List<global::Sekai.MasterMusicAll> masterMusicAllList)
		{
			global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> list = new global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey>();
			global::System.Collections.Generic.HashSet<global::Sekai.MVSaveSettingUtility.MVCacheKey> keySet = new global::System.Collections.Generic.HashSet<global::Sekai.MVSaveSettingUtility.MVCacheKey>();
			foreach (MasterMusicAll masterMusicAll in masterMusicAllList)
			{
				if (!masterMusicAll.music.Categories.Contains(category))
				{
					continue;
				}
				if (category == MusicCategory.mv_2d)
				{
					MasterMusicVocal[] musicVocals = masterMusicAll.musicVocals;
					int num = musicVocals.Length;
					if (num < 1)
					{
						continue;
					}
					int num2 = 0;
					uint num3 = (uint)num;
					long num4 = 0L;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						MasterMusic music = masterMusicAll.music;
						if (music == null)
						{
							throw new global::System.NullReferenceException();
						}
						MasterMusicVocal masterMusicVocal = musicVocals[(nint)num4];
						int id = music.id;
						int id2 = masterMusicVocal.id;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
						MasterMusicAssetVariant masterMusicAssetVariant = MusicUtility.ResolveMv2dVariant(id, id2);
						MasterMusic music2 = masterMusicAll.music;
						int variantId = masterMusicAssetVariant?.id ?? 0;
						int id3 = music2.id;
						global::System.Collections.Generic.List<string> mVBundleNameList = GetMVBundleNameList(MusicCategory.mv_2d, new MVCacheKey
						{
							MusicId = id3,
							VariantId = variantId
						});
						if (mVBundleNameList.Count != 0 && mVBundleNameList.All((string bundleName) => global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsClientBundleFile(bundleName)))
						{
							AddKeyIfNotExists(list, keySet, new MVCacheKey
							{
								MusicId = id3,
								VariantId = variantId
							});
						}
						int num5 = musicVocals.Length;
						if (num2 + 1 >= num5)
						{
							break;
						}
						num3 = (uint)num5;
						num4 = (uint)(num2 + 1);
						num2++;
					}
				}
				else
				{
					int id4 = masterMusicAll.music.id;
					if (GetMVBundleNameList(category, new MVCacheKey
					{
						MusicId = id4,
						IsLegacy = true
					}).All((string bundleName) => global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsClientBundleFile(bundleName)))
					{
						AddKeyIfNotExists(list, keySet, new MVCacheKey
						{
							MusicId = id4,
							IsLegacy = true
						});
					}
				}
			}
			return list;
		}

		private static long GetLocalMVTotalSize(MusicCategory category, MVCacheSettingType type)
		{
			if (type != MVCacheSettingType.MusicsAll)
			{
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				MVCacheSettingData mVCacheSettingData = applicationLocalSettings.MVCacheSettingDataConfig;
				if (mVCacheSettingData == null)
				{
					mVCacheSettingData = applicationLocalSettings.SetupMVCacheSettingData();
				}
				global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> cacheKeyList = GetCacheKeyList(mVCacheSettingData, category);
				global::System.Collections.Generic.List<global::Sekai.MasterMusicAll> masterMusicAllList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap().Values.OrderBy((MasterMusicAll master) => TimeUtility.TimestampToDateTime(master.music.publishedAt)).ToList();
				global::System.Collections.Generic.HashSet<global::Sekai.MVSaveSettingUtility.MVCacheKey> keySet = new global::System.Collections.Generic.HashSet<global::Sekai.MVSaveSettingUtility.MVCacheKey>(cacheKeyList);
				foreach (MVCacheKey localCacheMVKey in GetLocalCacheMVKeyList(category, masterMusicAllList))
				{
					AddKeyIfNotExists(cacheKeyList, keySet, localCacheMVKey);
				}
				int count = cacheKeyList.Count;
				int num = (((uint)(type + -1) <= 3u) ? ((type + -1 == MVCacheSettingType.None) ? (-10) : ((type + -1 == MVCacheSettingType.Musics10) ? (-30) : ((type + -1 != MVCacheSettingType.Musics30) ? (-100000) : (-50)))) : 0);
				if (num + count <= 0)
				{
					return 0L;
				}
				global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
				int num2 = 0;
				while (true)
				{
					hashSet.UnionWith(GetMVBundleNameList(category, cacheKeyList[num2]));
					if (num + count == num2 + 1)
					{
						break;
					}
					num2++;
				}
				return hashSet.Sum((string bundleName) => global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.GetClientBundleFileSize(bundleName));
			}
			return 0L;
		}

		public static long GetAllCacheMVTotalSize(MVCacheSettingType cacheSettingTypeBy3DMV, MVCacheSettingType cacheSettingTypBy2DMV, MVCacheSettingType cacheSettingTypByOriginalMV)
		{
			long localMVTotalSize = GetLocalMVTotalSize(MusicCategory.mv, cacheSettingTypeBy3DMV);
			return GetLocalMVTotalSize(MusicCategory.mv_2d, cacheSettingTypBy2DMV) + localMVTotalSize + GetLocalMVTotalSize(MusicCategory.original, cacheSettingTypByOriginalMV);
		}

		public static global::System.Collections.Generic.List<string> GetMVBundleNameList(MusicCategory category, int id)
		{
			return GetMVBundleNameList(category, new MVCacheKey
			{
				MusicId = id,
				IsLegacy = true
			});
		}

		private static global::System.Collections.Generic.List<string> GetMVBundleNameList(MusicCategory category, MVCacheKey key)
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			switch (category)
			{
			case MusicCategory.mv:
				hashSet.UnionWith(global::Sekai.Live.LiveConfig.TimelineBundleNames.Select((string x) => AssetBundleNames.GetLiveTimelinelName(key.MusicId, x, isConvertNotExistFileToDefaultFile: false)));
				break;
			case MusicCategory.mv_2d:
				if (key.VariantId != 0)
				{
					MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					int variantId = key.VariantId;
					int? num = null;
					MasterMusicAssetVariant masterMusicAssetVariant = instance.GetMasterMusicAssetVariant(variantId);
					if (masterMusicAssetVariant != null && masterMusicAssetVariant.MusicAssetType == MusicAssetType.mv)
					{
						bool flag = hashSet.Add(AssetBundleNames.Get2DModeSekaiMVAssetBundleName(key.MusicId, masterMusicAssetVariant));
					}
				}
				else
				{
					bool flag = hashSet.Add(AssetBundleNames.Get2DModeSekaiMVAssetBundleName(key.MusicId, null));
				}
				break;
			case MusicCategory.original:
			{
				bool flag = hashSet.Add(AssetBundleNames.Get2DModeOriginalMVAssetBundleName(((int)key.MusicId).ToString("0000")));
				break;
			}
			}
			return hashSet.ToList();
		}

		public static global::System.Collections.IEnumerator UpdateMVCache(MusicCategory category, bool initialized = false)
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			MVCacheSettingData mvCacheSettingDataConfig = applicationLocalSettings.MVCacheSettingDataConfig;
			MVCacheSettingData mVCacheSettingData = mvCacheSettingDataConfig;
			if (mVCacheSettingData == null)
			{
				mvCacheSettingDataConfig = applicationLocalSettings.SetupMVCacheSettingData();
				mVCacheSettingData = mvCacheSettingDataConfig;
			}
			int mVCacheSettingToggleIndexByCategory = mVCacheSettingData.GetMVCacheSettingToggleIndexByCategory(category);
			int num;
			bool flag;
			int num2;
			if ((uint)(mVCacheSettingToggleIndexByCategory + -1) > 3u)
			{
				num = 0;
				flag = true;
				num2 = 1;
			}
			else
			{
				switch (mVCacheSettingToggleIndexByCategory + -1)
				{
				default:
					num = 10;
					flag = false;
					num2 = 0;
					break;
				case 0:
					num = 10;
					flag = false;
					num2 = 0;
					break;
				case 1:
					num = 30;
					flag = false;
					num2 = 0;
					break;
				case 2:
					num = 50;
					flag = false;
					num2 = 0;
					break;
				case 3:
					num = 100000;
					flag = false;
					num2 = 0;
					break;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> list = new global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey>();
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> keyList = GetCacheKeyList(mvCacheSettingDataConfig, category);
			global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> list2 = keyList;
			int count = list2.Count;
			if (count > num)
			{
				if (count - num >= 1)
				{
					int num3 = 0;
					while (true)
					{
						hashSet.UnionWith(GetMVBundleNameList(category, keyList[num3]));
						list.Add(keyList[num3]);
						if (count - num == num3 + 1)
						{
							break;
						}
						num3++;
					}
				}
			}
			else
			{
				bool flag2 = initialized;
				if (flag || flag2)
				{
					if (num2 != 0)
					{
						list2.Clear();
					}
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.MVSaveSettingUtility.MVCacheKey> localCacheMVKeyList = GetLocalCacheMVKeyList(category, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap().Values.OrderBy((MasterMusicAll master) => TimeUtility.TimestampToDateTime(master.music.publishedAt)).ToList());
					global::System.Collections.Generic.HashSet<global::Sekai.MVSaveSettingUtility.MVCacheKey> keySet = new global::System.Collections.Generic.HashSet<global::Sekai.MVSaveSettingUtility.MVCacheKey>(keyList);
					int num4 = global::System.Math.Min(num, localCacheMVKeyList.Count);
					if (num4 >= 1)
					{
						int num5 = 0;
						while (true)
						{
							AddKeyIfNotExists(keyList, keySet, localCacheMVKeyList[num5]);
							if (num4 == num5 + 1)
							{
								break;
							}
							num5++;
						}
					}
				}
			}
			global::System.Collections.Generic.HashSet<string> hashSet2 = new global::System.Collections.Generic.HashSet<string>();
			foreach (MVCacheKey item in keyList)
			{
				hashSet2.UnionWith(GetMVBundleNameList(category, item));
			}
			foreach (MVCacheKey localCacheMVKey in GetLocalCacheMVKeyList(category, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap().Values.ToList()))
			{
				foreach (string mVBundleName in GetMVBundleNameList(category, localCacheMVKey))
				{
					if (!hashSet2.Contains(mVBundleName))
					{
						hashSet.Add(mVBundleName);
					}
				}
			}
			list.ForEach((MVCacheKey key) =>
			{
				keyList.Remove(key);
			});
			global::System.Collections.Generic.HashSet<string> hashSet3 = new global::System.Collections.Generic.HashSet<string>();
			foreach (MVCacheKey item2 in keyList)
			{
				hashSet3.UnionWith(GetMVBundleNameList(category, item2));
			}
			hashSet.ExceptWith(hashSet3);
			int deleteIndex = 0;
			global::System.Collections.Generic.HashSet<string>.Enumerator enumerator5 = hashSet.GetEnumerator();
			try
			{
				while (enumerator5.MoveNext())
				{
					string assetBundleName = ((global::System.Collections.Generic.HashSet<string>.Enumerator)enumerator5).Current;
					int num6 = deleteIndex;
					if ((uint)((int)((((uint)(num6 * -858993459) >> 1) + 214748364) & 0x7FFFFFFF) | ((num6 & 1) << 31)) < 429496729u)
					{
						yield return null;
						num6 = deleteIndex;
					}
					deleteIndex = num6 + 1;
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsClientBundleFile(assetBundleName))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.DeleteBundle(assetBundleName);
					}
				}
			}
			finally
			{
				enumerator5.Dispose();
			}
			ApplyCacheKeyList(mvCacheSettingDataConfig, category, keyList);
			applicationLocalSettings.MVCacheSettingDataConfig = mvCacheSettingDataConfig;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}

		public static void AddMVCache(BootDataBase bootData)
		{
			if (bootData == null)
			{
				return;
			}
			if (bootData is LiveBootDataBase)
			{
				LiveBootDataBase liveBootDataBase = bootData as LiveBootDataBase;
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				MVCacheSettingData mVCacheSettingDataConfig = applicationLocalSettings.MVCacheSettingDataConfig;
				if (mVCacheSettingDataConfig != null)
				{
					LiveMusicData musicData = liveBootDataBase.MusicData;
					AddCache(musicVocalId: musicData.Vocal?.id ?? 0, category: liveBootDataBase.MusicCategory, mvCacheSettingDataConfig: mVCacheSettingDataConfig, musicId: musicData.Music.id);
					ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
				}
			}
			else { }
		}

		public static void AddMVCache(LobbyMonitorData monitorData)
		{
			if (monitorData != null)
			{
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				MVCacheSettingData mVCacheSettingDataConfig = applicationLocalSettings.MVCacheSettingDataConfig;
				if (mVCacheSettingDataConfig != null)
				{
					AddCache(mVCacheSettingDataConfig, monitorData.Category, monitorData.MusicVocal.musicId, 0);
					ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
				}
			}
		}

		private static void AddCache(MVCacheSettingData mvCacheSettingDataConfig, MusicCategory category, int musicId, int musicVocalId)
		{
			switch (category)
			{
			case MusicCategory.mv:
				mvCacheSettingDataConfig.AddCache3DMVId(musicId);
				break;
			case MusicCategory.mv_2d:
				mvCacheSettingDataConfig.AddCache2DMVEntry(musicId, MusicUtility.ResolveMv2dVariant(musicId, musicVocalId)?.id ?? 0);
				break;
			case MusicCategory.original:
				mvCacheSettingDataConfig.AddCacheOriginalMVId(musicId);
				break;
			}
		}
	}
}
