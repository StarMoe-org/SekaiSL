using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaItemController : global::UnityEngine.MonoBehaviour
	{
		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaItemCacheData> areaItemCacheMap;

		private global::UnityEngine.MonoBehaviour coroutineExecutor;

		private global::System.Collections.Generic.HashSet<int> putAreaItemMap;

		private MasterAreaItem replaceAreaItem;

		private AreaDataController areaDataController;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectAreaItem> spawnItems;

		public MasterAreaItem PutAreaItem { get; set; }

		private void Awake()
		{
			areaItemCacheMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaItemCacheData>();
			spawnItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectAreaItem>();
			putAreaItemMap = new global::System.Collections.Generic.HashSet<int>();
		}

		public void Initialized(global::UnityEngine.MonoBehaviour coroutineExecutor)
		{
			this.coroutineExecutor = coroutineExecutor;
		}

		public AreaItemCacheData GetCacheData(int areaItemId)
		{
			return AreaController.GetResourceCache(areaItemCacheMap, areaItemId);
		}

		public void CreatePutAreaItemDictionary(global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> userAreaMap)
		{
			putAreaItemMap.Clear();
			foreach (UserArea value in userAreaMap.Values)
			{
				UserAreaItem[] areaItems = value.areaItems;
				if (areaItems == null)
				{
					continue;
				}
				int num = areaItems.Length;
				if (num == 0 || num < 1)
				{
					continue;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					UserAreaItem userAreaItem = areaItems[(nint)num2];
					if (!putAreaItemMap.Contains(userAreaItem.areaItemId))
					{
						bool flag = putAreaItemMap.Add(userAreaItem.areaItemId);
					}
					if (num3 + 1 >= areaItems.Length)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
		}

		public AreaObjectAreaItem GetSpawnedItemById(int areaItemId)
		{
			if (spawnItems.ContainsKey(areaItemId))
			{
				return spawnItems[areaItemId];
			}
			return null;
		}

		public void Instantiate(int areaId, global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> userAreaMap, AreaDataController areaDataController)
		{
			this.areaDataController = areaDataController;
			spawnItems.Clear();
			if (!userAreaMap.ContainsKey(areaId))
			{
				return;
			}
			UserAreaItem[] areaItems = userAreaMap[areaId].areaItems;
			if (areaItems == null || areaItems.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				AreaObjectAreaItem areaItemSpawnObject = areaDataController.GetAreaItemSpawnObject(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItem(areaItems[(nint)num].areaItemId).spawnPoint);
				if (!(areaItemSpawnObject == null))
				{
					areaItemSpawnObject.InstantiateObject(GetCacheData(areaItems[(nint)num].areaItemId));
					UserAreaItem userAreaItem = areaItems[(nint)num];
					spawnItems.Add(userAreaItem.areaItemId, areaItemSpawnObject);
				}
				if (num2 + 1 >= areaItems.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public global::System.Collections.IEnumerator PlaySpawnAnimation(AreaObjectAreaItem areaItem, int areaItemId, global::System.Action onFinished)
		{
			yield return coroutineExecutor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(0.25f));
			AreaItemCacheData data = GetCacheData(areaItemId);
			while (data.ItemPrefab == null)
			{
				yield return null;
			}
			areaItem.InstantiateObject(data);
			areaItem.PlaySpawnAnimation();
			if (!spawnItems.ContainsKey(areaItemId))
			{
				spawnItems.Add(areaItemId, areaItem);
			}
			yield return coroutineExecutor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(1.5f));
			areaItem.RemoveSpawnAnimation();
			global::CP.SystemUtility.SafeCallback(onFinished);
		}

		public bool IsPutAreaItem(int areaItemId)
		{
			return putAreaItemMap.Contains(areaItemId);
		}

		public global::System.Collections.Generic.HashSet<int> DuplicatePutAreaItemMap()
		{
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			foreach (int item in putAreaItemMap)
			{
				bool flag = hashSet.Add(item);
			}
			return hashSet;
		}

		public global::System.Collections.IEnumerator LoadAreaItemOneAsync(int areaId, global::System.Action onError)
		{
			AreaItemCacheData cache = AreaController.GetResourceCache(areaItemCacheMap, areaId);
			global::UnityEngine.MonoBehaviour monoBehaviour = coroutineExecutor;
			yield return monoBehaviour.StartCoroutine(cache.LoadBundleAsync(monoBehaviour, () =>
			{
				onError();
			}));
			global::UnityEngine.MonoBehaviour monoBehaviour2 = coroutineExecutor;
			yield return monoBehaviour2.StartCoroutine(cache.LoadResourceAsync(monoBehaviour2, () =>
			{
				onError();
			}));
		}

		public void Unload()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaItemCacheData> dictionary = areaItemCacheMap;
			if (dictionary == null)
			{
				return;
			}
			foreach (AreaItemCacheData value in dictionary.Values)
			{
				value.Destroy();
			}
			areaItemCacheMap.Clear();
			areaItemCacheMap = null;
		}
	}
}
