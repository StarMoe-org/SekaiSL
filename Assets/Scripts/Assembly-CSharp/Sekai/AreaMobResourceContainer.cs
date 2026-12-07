using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaMobResourceContainer
	{
		public enum MobType
		{
			Common,
			Limited
		}

		public const int MOB_POOL_MAX = 3;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaMobPool> poolMap;

		private global::UnityEngine.Transform mobBackyardTrans;

		private global::UnityEngine.GameObject characterPrefab;

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaMobPool> PoolMap => poolMap;

		public AreaMobResourceContainer()
		{
			poolMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaMobPool>();
		}

		public void Initialize(global::UnityEngine.Transform backyard, global::UnityEngine.GameObject characterPrefab)
		{
			mobBackyardTrans = backyard;
			this.characterPrefab = characterPrefab;
		}

		public void DestroyPoolAll()
		{
			foreach (AreaMobPool value in poolMap.Values)
			{
				for (int num = 0; num < value.Count; num++)
				{
					value[num].Unload();
				}
				value.Clear();
			}
			global::CP.GameObjectUtility.DestroyInTransform(mobBackyardTrans);
			poolMap.Clear();
		}

		public void DestroyPool(string assetBundleNameBase)
		{
			if (poolMap.ContainsKey(assetBundleNameBase))
			{
				poolMap[assetBundleNameBase].Clear();
			}
			poolMap.Remove(assetBundleNameBase);
		}

		public void AddPool(MobType type, AreaDataController areaDataController, CharacterCacheData mobResource, AreaClock clock, int count)
		{
			global::UnityEngine.GameObject cacheGameObject = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.GetCacheGameObject("BaseModelMob");
			if (cacheGameObject == null)
			{
				global::CP.LogUtility.LogError("cachedbaseModel is null.");
			}
			else
			{
				if (poolMap.ContainsKey(mobResource.BundleNameBase))
				{
					return;
				}
				poolMap.Add(mobResource.BundleNameBase, new AreaMobPool());
				AreaMobPool areaMobPool = poolMap[mobResource.BundleNameBase];
				areaMobPool.MobType = type;
				if (count < 1)
				{
					return;
				}
				int num = count;
				while (true)
				{
					global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(characterPrefab, mobBackyardTrans);
					gameObject.name = $"{mobResource.BundleNameBase}{areaMobPool.Count}";
					AreaObjectCharacter component = gameObject.GetComponent<AreaObjectCharacter>();
					component.ViewObjectParent = mobBackyardTrans;
					
					bool isChangeTexture;
					if (areaMobPool.Count != 0)
					{
						
						isChangeTexture = false;
					}
					else
					{
						
						isChangeTexture = true;
					}
					
					component.Enabled = false;
					areaMobPool.Add(component);
					if (num == 1)
					{
						break;
					}
					num += -1;
				}
			}
		}

		public void DumpPool()
		{
			foreach (string key in poolMap.Keys)
			{
				int count = poolMap[key].Count;
			}
		}

		public AreaObjectCharacter GetResourceRandom()
		{
			int num = UnityEngine.Random.Range(0, poolMap.Keys.Count);
			if (poolMap.Keys.Count != 0)
			{
				global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaMobPool> dictionary = poolMap;
				if (dictionary.TryGetValue(dictionary.Keys.ElementAt(num), out var value))
				{
					return value.GetResource();
				}
				global::CP.LogUtility.LogError($"mobEmitterのpoolの取得に失敗 index: {num}");
				return null;
			}
			global::CP.LogUtility.LogError("mobEmitterのpoolが空");
			return null;
		}

		public AreaObjectCharacter GetResourceRandom(MobType type)
		{
			AreaObjectCharacter result;
			try
			{
				MobType type2 = type;
				int num = UnityEngine.Random.Range(0, poolMap.Keys.Where((string x) => poolMap[x].MobType == type2).Count());
				global::System.Collections.Generic.Dictionary<string, global::Sekai.AreaMobPool>.ValueCollection.Enumerator enumerator = poolMap.Values.GetEnumerator();
				int num2 = 0;
				try
				{
					while (true)
					{
						if (enumerator.MoveNext())
						{
							AreaMobPool current = enumerator.Current;
							if (current.MobType == type2)
							{
								if (num2 == num)
								{
									result = current.GetResource();
									break;
								}
								num2++;
							}
							continue;
						}
						result = null;
						goto end_IL_00b3;
					}
					goto IL_01a4;
					end_IL_00b3:;
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			result = GetResourceRandom();
			IL_01a4:
			return result;
		}

		public AreaObjectCharacter GetResource(string bundleName)
		{
			try
			{
				if (string.IsNullOrEmpty(bundleName))
				{
					return GetResourceRandom();
				}
				if (poolMap.ContainsKey(bundleName))
				{
					return poolMap[bundleName].GetResource();
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return GetResourceRandom();
		}
	}
}
