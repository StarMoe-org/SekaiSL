using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai
{
	public class WorldTreeController : global::UnityEngine.MonoBehaviour
	{
		private global::System.Collections.Generic.Dictionary<int, global::Sekai.WorldTreeCacheData> _worldTreeCacheMap;

		private global::UnityEngine.MonoBehaviour _coroutineExecutor;

		private global::System.Collections.Generic.HashSet<int> _putWorldTreeMap;

		private AreaDataController _areaDataController;

		private AreaObjectWorldTree _spawnTree;

		public MasterAreaSpiritWorldTree PutWorldTree { get; set; }

		private void Awake()
		{
			_worldTreeCacheMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.WorldTreeCacheData>();
			_putWorldTreeMap = new global::System.Collections.Generic.HashSet<int>();
		}

		public void Initialized(global::UnityEngine.MonoBehaviour coroutineExecutor)
		{
			_coroutineExecutor = coroutineExecutor;
		}

		public WorldTreeCacheData GetCacheData(int worldTreeId)
		{
			return AreaController.GetResourceCache(_worldTreeCacheMap, worldTreeId);
		}

		public AreaObjectWorldTree GetSpawnedTree()
		{
			return _spawnTree;
		}

		public void Instantiate(int areaId, global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> userAreaMap, AreaDataController areaDataController)
		{
			_areaDataController = areaDataController;
			_spawnTree = null;
			if (userAreaMap.ContainsKey(areaId))
			{
				MasterAreaSpiritWorldTree masterAreaSpiritWorldTree = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaSpiritWorldTreesInArea(areaId)
					orderby x.seq descending
					select x).FirstOrDefault((MasterAreaSpiritWorldTree x) => ReleaseConditionUtility.IsClearOrReleasedByDate(x.releaseConditionId1) || ReleaseConditionUtility.IsClearOrReleasedByDate(x.releaseConditionId2));
				if (masterAreaSpiritWorldTree != null)
				{
					AreaObjectWorldTree worldTreeSpawnObject = areaDataController.GetWorldTreeSpawnObject(areaId);
					worldTreeSpawnObject.InstantiateObject(GetCacheData(masterAreaSpiritWorldTree.id));
					_spawnTree = worldTreeSpawnObject;
					_areaDataController.AttachWorldTreeObjectEvent();
				}
			}
		}

		public global::System.Collections.IEnumerator PlaySpawnAnimation(AreaObjectWorldTree worldTree, int treeId, global::System.Action onFinished)
		{
			return null;
		}

		public global::System.Collections.Generic.HashSet<int> DuplicatePutAreaItemMap()
		{
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			foreach (int item in _putWorldTreeMap)
			{
				bool flag = hashSet.Add(item);
			}
			return hashSet;
		}

		public global::System.Collections.IEnumerator LoadWorldTreeOneAsync(int treeId, global::System.Action onError)
		{
			WorldTreeCacheData cache = AreaController.GetResourceCache(_worldTreeCacheMap, treeId);
			global::UnityEngine.MonoBehaviour coroutineExecutor = _coroutineExecutor;
			yield return coroutineExecutor.StartCoroutine(cache.LoadBundleAsync(coroutineExecutor, () =>
			{
				onError();
			}));
			global::UnityEngine.MonoBehaviour coroutineExecutor2 = _coroutineExecutor;
			yield return coroutineExecutor2.StartCoroutine(cache.LoadResourceAsync(coroutineExecutor2, () =>
			{
				onError();
			}));
		}

		public void PlayTreeEffect(string assetBundleName, TreeState state)
		{
			if (_spawnTree != null)
			{
				_spawnTree.PlayEffect(assetBundleName, state);
			}
		}

		public void PlayTreeEffect(TreeState state)
		{
			if (_spawnTree != null)
			{
				_spawnTree.PlayEffect(state);
			}
		}

		public void DestroyOneShotEffect()
		{
			if (_spawnTree != null)
			{
				_spawnTree.DestroyOneShotEffect();
			}
		}

		public void Unload()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.WorldTreeCacheData> worldTreeCacheMap = _worldTreeCacheMap;
			if (worldTreeCacheMap == null)
			{
				return;
			}
			foreach (WorldTreeCacheData value in worldTreeCacheMap.Values)
			{
				value.Destroy();
			}
			_worldTreeCacheMap.Clear();
			_worldTreeCacheMap = null;
		}
	}
}
