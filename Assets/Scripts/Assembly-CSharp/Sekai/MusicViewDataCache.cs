using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class MusicViewDataCache
	{
		public enum Status
		{
			Ready,
			Executing
		}

		private const float TIMEOUT = 3f;

		private const int ASYNC_CREATE_COUNT = 10;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> allMusicViewData;

		private global::System.Threading.CancellationTokenSource cts;

		private Status CurrentStatus { get; set; }

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase> CacheData => allMusicViewData;

		private void Cancel()
		{
			cts?.Cancel();
		}

		public async global::Cysharp.Threading.Tasks.UniTask CreateCacheAsync()
		{
			try
			{
				if (CurrentStatus == Status.Executing)
				{
					cts?.Cancel();
					if (await WaitForCacheCompleteAsync())
					{
						return;
					}
				}
				if (allMusicViewData != null)
				{
					Dispose();
				}
				CurrentStatus = Status.Executing;
				cts = new global::System.Threading.CancellationTokenSource();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> masterMusicAllMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap();
				allMusicViewData = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase>(masterMusicAllMap.Values.Count);
				ApplicationLocalSettings localSettings = ApplicationLocalSettings.LoadFromStorage();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>.KeyCollection.Enumerator enumerator = masterMusicAllMap.Keys.GetEnumerator();
				try
				{
					while (true)
					{
						IL_02ee:
						int num = 11;
						while (enumerator.MoveNext())
						{
							global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> dictionary = masterMusicAllMap;
							int current = ((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>.KeyCollection.Enumerator)enumerator).Current;
							allMusicViewData.Add(current, new MusicViewDataBase(new MasterMusicAllModel(dictionary[current]), localSettings.DefaultMusicType));
							if (num != 1)
							{
								num += -1;
								continue;
							}
							await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cts.Token);
							goto IL_02ee;
						}
						break;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 16 : 15) != 15)
				{
					global::CP.LogUtility.LogException(ex);
				}
			}
			finally
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = cts;
				if (cancellationTokenSource == null)
				{
					cts = null;
					CurrentStatus = Status.Ready;
				}
				else
				{
					cancellationTokenSource.Dispose();
					cts = null;
					CurrentStatus = Status.Ready;
				}
			}
		}

		private void CreateCache()
		{
			try
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> masterMusicAllMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap();
				allMusicViewData = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicViewDataBase>(masterMusicAllMap.Values.Count);
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				foreach (int key in masterMusicAllMap.Keys)
				{
					allMusicViewData.Add(key, new MusicViewDataBase(new MasterMusicAllModel(masterMusicAllMap[key]), applicationLocalSettings.DefaultMusicType));
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void UpdateTypes(MusicPlayType playType, LiveType liveType, DefaultMusicType defaultMusicType)
		{
			if (allMusicViewData.Values.Count < 1)
			{
				return;
			}
			if (allMusicViewData.Values.First().DefaultMusicType == defaultMusicType)
			{
				foreach (MusicViewDataBase value in allMusicViewData.Values)
				{
					value.UpdateTypes(playType, liveType);
				}
				return;
			}
			foreach (MusicViewDataBase value2 in allMusicViewData.Values)
			{
				value2.UpdateTypes(playType, liveType, defaultMusicType);
			}
		}

		public void WaitForCacheComplete()
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			do
			{
				if (CurrentStatus != Status.Executing)
				{
					return;
				}
			}
			while (!(global::UnityEngine.Time.realtimeSinceStartup - realtimeSinceStartup > 3f));
			global::UnityEngine.Debug.LogError("MusicViewDataCache.WaitForCacheComplete: Timeout");
			CreateCache();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> WaitForCacheCompleteAsync()
		{
			float start = global::UnityEngine.Time.realtimeSinceStartup;
			Status status;
			while (true)
			{
				status = CurrentStatus;
				if (status != Status.Executing)
				{
					break;
				}
				if (global::UnityEngine.Time.realtimeSinceStartup - start > 3f)
				{
					global::UnityEngine.Debug.LogError("MusicViewDataCache.WaitForCacheComplete: Timeout");
					CreateCache();
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			return status == Status.Executing;
		}

		public void Dispose()
		{
			cts?.Cancel();
			allMusicViewData?.Clear();
			allMusicViewData = null;
		}
	}
}
