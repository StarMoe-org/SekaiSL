using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	public class AreaDecorationController : global::UnityEngine.MonoBehaviour
	{
		private const int INVALID_AREA_ID = -1;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaDecorationCacheData> _decorationCacheMap;

		private global::UnityEngine.MonoBehaviour _coroutineExecutor;

		private AreaDataController _areaDataController;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectAreaDecoration> _spawnDecorations;

		private global::Sekai.ApiData.MasterAreaDecoration[] _releasedDecorations;

		private int _releasedDecorationsAreaId;

		private global::Sekai.ApiData.MasterAreaDecoration[] _loadTargetDecorations;

		private int _loadTargetAreaId;

		private void Awake()
		{
			_decorationCacheMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaDecorationCacheData>();
			_spawnDecorations = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectAreaDecoration>();
			_releasedDecorationsAreaId = -1;
			_loadTargetAreaId = -1;
		}

		public void Initialized(global::UnityEngine.MonoBehaviour coroutineExecutor)
		{
			_coroutineExecutor = coroutineExecutor;
		}

		public AreaDecorationCacheData GetCacheData(int decorationId)
		{
			return AreaController.GetResourceCache(_decorationCacheMap, decorationId);
		}

		public void InvalidateReleasedDecorations()
		{
			_releasedDecorations = null;
			_releasedDecorationsAreaId = -1;
		}

		public global::Sekai.ApiData.MasterAreaDecoration[] GetReleasedDecorations(int areaId)
		{
			global::Sekai.ApiData.MasterAreaDecoration[] releasedDecorations = _releasedDecorations;
			if (releasedDecorations == null || _releasedDecorationsAreaId != areaId)
			{
				global::Sekai.ApiData.MasterAreaDecoration[] masterAreaDecorationsInArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaDecorationsInArea(areaId);
				if (masterAreaDecorationsInArea == null)
				{
					return null;
				}
				_releasedDecorationsAreaId = areaId;
				_releasedDecorations = masterAreaDecorationsInArea.Where((global::Sekai.ApiData.MasterAreaDecoration d) => ReleaseConditionUtility.IsClearOrReleasedByDate(d.releaseConditionId1) || ReleaseConditionUtility.IsClearOrReleasedByDate(d.releaseConditionId2)).ToArray();
				releasedDecorations = _releasedDecorations;
			}
			return releasedDecorations;
		}

		public global::Sekai.ApiData.MasterAreaDecoration[] CaptureLoadTargetDecorations(int areaId)
		{
			_loadTargetDecorations = GetReleasedDecorations(areaId);
			global::Sekai.ApiData.MasterAreaDecoration[] loadTargetDecorations = _loadTargetDecorations;
			_loadTargetAreaId = areaId;
			return loadTargetDecorations;
		}

		public void Instantiate(int areaId, AreaDataController areaDataController)
		{
			_areaDataController = areaDataController;
			_spawnDecorations.Clear();
			global::Sekai.ApiData.MasterAreaDecoration[] array;
			if (_loadTargetAreaId == areaId)
			{
				array = _loadTargetDecorations;
				if (array == null)
				{
					return;
				}
			}
			else
			{
				array = GetReleasedDecorations(areaId);
				if (array == null)
				{
					return;
				}
			}
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.MasterAreaDecoration masterAreaDecoration = array[(nint)num];
				AreaObjectAreaDecoration areaDecorationSpawnObject = areaDataController.GetAreaDecorationSpawnObject(masterAreaDecoration.spawnPoint);
				if (!(areaDecorationSpawnObject == null) && !areaDecorationSpawnObject.IsPut)
				{
					areaDecorationSpawnObject.InstantiateObject(GetCacheData(masterAreaDecoration.id));
					if (!_spawnDecorations.ContainsKey(masterAreaDecoration.id))
					{
						_spawnDecorations.Add(masterAreaDecoration.id, areaDecorationSpawnObject);
					}
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public global::System.Collections.IEnumerator LoadAreaDecorationOneAsync(int decorationId, global::System.Action onError)
		{
			AreaDecorationCacheData cache = AreaController.GetResourceCache(_decorationCacheMap, decorationId);
			bool hasError = false;
			global::UnityEngine.MonoBehaviour coroutineExecutor = _coroutineExecutor;
			yield return coroutineExecutor.StartCoroutine(cache.LoadBundleAsync(coroutineExecutor, () =>
			{
				global::System.Action action = onError;
				hasError = true;
				action();
			}));
			if (!hasError)
			{
				AreaDecorationCacheData areaDecorationCacheData = cache;
				global::UnityEngine.MonoBehaviour coroutineExecutor2 = _coroutineExecutor;
				yield return coroutineExecutor2.StartCoroutine(areaDecorationCacheData.LoadResourceAsync(coroutineExecutor2, onError));
			}
		}

		public void Unload()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectAreaDecoration> spawnDecorations = _spawnDecorations;
			if (spawnDecorations != null)
			{
				foreach (AreaObjectAreaDecoration value in spawnDecorations.Values)
				{
					value.DeleteObject();
				}
				_spawnDecorations.Clear();
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaDecorationCacheData> decorationCacheMap = _decorationCacheMap;
			if (decorationCacheMap != null)
			{
				foreach (AreaDecorationCacheData value2 in decorationCacheMap.Values)
				{
					value2.Destroy();
				}
				_decorationCacheMap.Clear();
				_decorationCacheMap = null;
			}
			_releasedDecorations = null;
			_loadTargetDecorations = null;
			_releasedDecorationsAreaId = -1;
			_loadTargetAreaId = -1;
		}
	}
}
