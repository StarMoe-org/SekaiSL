using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class AssetBundleLoader : AssetLoader
	{
		public class LoadSnippet
		{
			public global::UnityEngine.AssetBundleRequest AssetBundleRequest { get; set; }

			public LoadState LoadStatus { get; set; }

			public int Id { get; set; }

			public LoadSnippet()
			{
				LoadStatus = LoadState.Ready;
			}
		}

		private AssetBundleResource assetBundle;

		protected internal LoadState assetbundleLoadState;

		protected string bundleName;

		protected LoadSnippet mainLoadSnippet;

		protected global::System.Action<global::Sekai.AssetBundleLoader> onFinishBundle;

		protected global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader.LoadSnippet> assetLoadSnippets;

		protected internal int nextLoadSnippetIndex;

		protected global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> resourceCacheMap = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object>();

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object[]> resourceArrayCacheMap = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object[]>();

		public AssetBundleElement AssetBundleElement => assetBundle?.Element;

		public AssetBundleResource AssetBundleResource => assetBundle;

		public LoadState AssetBundleLoadState => assetbundleLoadState;

		public string BundleName => bundleName;

		public override string AssetName => bundleName;

		public global::UnityEngine.AssetBundle AB => assetBundle?.Bundle;

		public float ResourceProgress => mainLoadSnippet.AssetBundleRequest?.progress ?? 0f;

		public override LoadState ResourceLoadState => mainLoadSnippet.LoadStatus;

		public virtual bool HasAssetData => assetBundle?.Bundle != null;

		public AssetBundleLoader()
		{
			assetbundleLoadState = LoadState.Ready;
			assetLoadSnippets = new global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader.LoadSnippet>();
			assetLoadSnippets.Add(new LoadSnippet());
			mainLoadSnippet = assetLoadSnippets[0];
			assetBundle = null;
			nextLoadSnippetIndex = 0;
		}

		public override global::System.Collections.IEnumerator WaitForLoadedResource()
		{
			while (mainLoadSnippet.LoadStatus == LoadState.Loading)
			{
				yield return null;
			}
		}

		public global::System.Collections.IEnumerator WaitForLoadedResource(int id)
		{
			AssetBundleLoader assetBundleLoader = this;
			int num = id;
			global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader.LoadSnippet> list = assetBundleLoader.assetLoadSnippets;
			if (num < list.Count)
			{
				LoadSnippet snippet = list[num];
				while (snippet.LoadStatus == LoadState.Loading)
				{
					yield return null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("[WaitForLoadedResource] invalid id " + id);
			}
		}

		public virtual void LoadAssetBundleAsync(string bundleName, global::UnityEngine.MonoBehaviour mb, global::System.Action<global::Sekai.AssetBundleLoader> onFinish, uint readBufferSize = 65536u)
		{
			this.bundleName = bundleName;
			global::System.Collections.IEnumerator enumerator = loadCoroutine;
			if (enumerator != null)
			{
				mb.StopCoroutine(enumerator);
				loadCoroutine = null;
			}
			assetbundleLoadState = LoadState.Loading;
			onFinishBundle = onFinish;
			AssetBundleManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			global::System.Collections.IEnumerator routine = instance.LoadAssetBundleAsyncCore(bundleName, OnLoadAssetBundleFinished, readBufferSize);
			global::UnityEngine.Coroutine coroutine = instance.StartCoroutine(routine);
			loadCoroutine = routine;
			mb.StartCoroutine(loadCoroutine);
		}

		public virtual void LoadAssetBundle(string bundleName)
		{
			this.bundleName = bundleName;
			assetbundleLoadState = LoadState.Loading;
			assetBundle = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.LoadAssetBundle(bundleName);
			assetbundleLoadState = ((assetBundle == null) ? LoadState.Error : LoadState.Done);
		}

		public virtual string GetFullAssetName(string abbreviatedAssetName)
		{
			string[] allAssetNames = assetBundle.Bundle.GetAllAssetNames();
			string value = abbreviatedAssetName.ToLower();
			if (allAssetNames.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (!allAssetNames[(nint)num].Contains(value))
				{
					if (num2 + 1 < allAssetNames.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return string.Empty;
				}
				return allAssetNames[(nint)num];
			}
			return string.Empty;
		}

		public virtual string[] GetAllAssetNames()
		{
			if (assetBundle?.Bundle != null)
			{
				return assetBundle.Bundle.GetAllAssetNames();
			}
			return global::System.Array.Empty<string>();
		}

		public virtual T LoadAssetBundle<T>(string bundleName, string fileName) where T : UnityEngine.Object
		{
			this.bundleName = bundleName;
			assetbundleLoadState = LoadState.Loading;
			assetBundle = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.LoadAssetBundle(bundleName);
			AssetBundleResource assetBundleResource = assetBundle;
			assetbundleLoadState = ((assetBundleResource == null) ? LoadState.Error : LoadState.Done);
			return assetBundleResource?.Bundle.LoadAsset<T>(fileName);
		}

		public global::System.Collections.IEnumerator WaitForLoadedAssetBundle()
		{
			float timeout = 0f;
			while (true)
			{
				if (assetbundleLoadState != LoadState.Loading)
				{
					yield break;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.IsOnDemandBusy)
				{
					// SekaiCP: first loads download and convert; only count the time when nothing is in progress.
					timeout = 0f;
				}
				float num = timeout;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				timeout = num + deltaTime;
				if (num + deltaTime >= 5f)
				{
					break;
				}
				yield return null;
			}
			global::CP.LogUtility.LogError("[AssetLoaderManager] WaitForLoadedAssetBundle Timeout:" + timeout);
			assetbundleLoadState = LoadState.Error;
		}

		public global::System.Collections.IEnumerator WaitForLoadedAssetBundle(float timeoutSec)
		{
			float timeout = 0f;
			while (true)
			{
				if (assetbundleLoadState != LoadState.Loading)
				{
					yield break;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.IsOnDemandBusy)
				{
					timeout = 0f;
				}
				float num = timeout;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				timeout = num + deltaTime;
				if (num + deltaTime >= timeoutSec)
				{
					break;
				}
				yield return null;
			}
			global::CP.LogUtility.LogError("[AssetLoaderManager] WaitForLoadedAssetBundle Timeout:" + timeout + " timeoutSec:" + timeoutSec);
			assetbundleLoadState = LoadState.Error;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public override T LoadResource<T>(string name)
		{
			T val2;
			LoadSnippet loadSnippet;
			LoadState loadStatus;
			if (assetbundleLoadState == LoadState.Done)
			{
				if (GetResourceCache(name) is T val)
				{
					val2 = val;
					if (val2 is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				if (val2 != null)
				{
					loadSnippet = mainLoadSnippet;
					loadStatus = LoadState.Done;
				}
				else
				{
					T val3 = default;
					try
					{
						AssetBundleResource assetBundleResource = assetBundle;
						val3 = val2;
						global::UnityEngine.AssetBundle bundle = assetBundleResource.Bundle;
						val3 = val2;
						val3 = val2;
						val2 = bundle.LoadAsset<T>(name);
						val3 = val2;
						AddResourceCache(name, val2);
						loadSnippet = mainLoadSnippet;
						val3 = val2;
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						loadSnippet = mainLoadSnippet;
						val2 = val3;
						loadStatus = LoadState.Error;
						goto IL_01a0;
					}
					loadStatus = LoadState.Done;
				}
			}
			else
			{
				loadSnippet = mainLoadSnippet;
				val2 = null;
				loadStatus = LoadState.Error;
			}
			IL_01a0:
			loadSnippet.LoadStatus = loadStatus;
			return val2;
		}

		public virtual T FindAssetByPattern<T>(AssetBundleLoader loader, global::System.Text.RegularExpressions.Regex pattern) where T : UnityEngine.Object
		{
			if (loader != null)
			{
				AssetBundleResource assetBundleResource = loader.assetBundle;
				if (assetBundleResource == null)
				{
					return null;
				}
				if (assetBundleResource.Bundle == null)
				{
					return null;
				}
				string[] allAssetNames = loader.assetBundle.Bundle.GetAllAssetNames();
				int num = allAssetNames.Length;
				if (num < 1)
				{
					return null;
				}
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (pattern == null)
					{
						throw new global::System.NullReferenceException();
					}
					string text = allAssetNames[(nint)num2];
					if (pattern.IsMatch(text))
					{
						T val = loader.LoadResource<T>(text);
						if (!(val == null))
						{
							return val;
						}
					}
					int num4 = allAssetNames.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				return null;
			}
			return null;
		}

		public global::UnityEngine.Sprite LoadResourceMultipleSprite(string name, string spriteName)
		{
			global::UnityEngine.Sprite result;
			if (assetbundleLoadState == LoadState.Done)
			{
				global::UnityEngine.Sprite[] sprites = GetResourceArrayCache(name) as global::UnityEngine.Sprite[];
				if (sprites == null)
				{
					sprites = assetBundle.Bundle.LoadAssetWithSubAssets<global::UnityEngine.Sprite>(name);
					AddResourceArrayCache(name, sprites);
				}
				result = GetSprite(ref sprites, spriteName);
				mainLoadSnippet.LoadStatus = LoadState.Done;
			}
			else
			{
				mainLoadSnippet.LoadStatus = LoadState.Error;
				result = null;
			}
			return result;
		}

		public global::UnityEngine.Sprite LoadResourceMultipleSprite(string name, int spriteIndex)
		{
			global::UnityEngine.Sprite result;
			if (assetbundleLoadState == LoadState.Done)
			{
				global::UnityEngine.Sprite[] array = GetResourceArrayCache(name) as global::UnityEngine.Sprite[];
				if (array != null)
				{
					if (array != null)
					{
						result = ((array.Length < spriteIndex) ? array[spriteIndex] : null);
						mainLoadSnippet.LoadStatus = LoadState.Done;
						return result;
					}
					result = null;
				}
				else
				{
					array = assetBundle.Bundle.LoadAssetWithSubAssets<global::UnityEngine.Sprite>(name);
					AddResourceArrayCache(name, array);
					if (array != null)
					{
						result = ((array.Length < spriteIndex) ? array[spriteIndex] : null);
						mainLoadSnippet.LoadStatus = LoadState.Done;
						return result;
					}
					result = null;
				}
				mainLoadSnippet.LoadStatus = LoadState.Done;
				return result;
			}
			mainLoadSnippet.LoadStatus = LoadState.Error;
			result = null;
			return result;
		}

		private global::UnityEngine.Sprite GetSprite(ref global::UnityEngine.Sprite[] sprites, string spriteName)
		{
			global::UnityEngine.Sprite[] array = sprites;
			if (array != null)
			{
				int num = 4;
				long num2 = 4L;
				while (true)
				{
					int num3 = array.Length;
					if (num + -4 >= num3)
					{
						return null;
					}
					if ((uint)(num + -4) >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array[(nint)(num2 + -4L)].name == spriteName)
					{
						break;
					}
					array = sprites;
					num++;
					num2++;
				}
				global::UnityEngine.Sprite[] array2 = sprites;
				if ((uint)(num + -4) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return array2[(nint)(num2 + -4L)];
			}
			return null;
		}

		private global::UnityEngine.Sprite GetSprite(ref global::UnityEngine.Sprite[] sprites, int spriteIndex)
		{
			global::UnityEngine.Sprite[] array = sprites;
			if (array != null)
			{
				if (array.Length >= spriteIndex)
				{
					return null;
				}
				return array[spriteIndex];
			}
			return null;
		}

		public global::UnityEngine.Sprite[] LoadResourceMultipleSprites(string name)
		{
			global::UnityEngine.Sprite[] array;
			if (assetbundleLoadState == LoadState.Done)
			{
				array = GetResourceArrayCache(name) as global::UnityEngine.Sprite[];
				if (array == null)
				{
					array = assetBundle.Bundle.LoadAssetWithSubAssets<global::UnityEngine.Sprite>(name);
					AddResourceArrayCache(name, array);
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		public virtual T[] LoadResources<T>() where T : UnityEngine.Object
		{
			if (assetbundleLoadState == LoadState.Done)
			{
				return assetBundle.Bundle.LoadAllAssets<T>();
			}
			return null;
		}

		private LoadSnippet GetLoadSnippet()
		{
			LoadSnippet loadSnippet = default;
			LoadSnippet loadSnippet2;
			int num;
			global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader.LoadSnippet> list2;
			try
			{
				global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader.LoadSnippet> list = assetLoadSnippets;
				loadSnippet = null;
				int index = nextLoadSnippetIndex;
				loadSnippet = null;
				loadSnippet2 = list[index];
				loadSnippet = loadSnippet2;
				num = nextLoadSnippetIndex;
				LoadState loadStatus = loadSnippet2.LoadStatus;
				loadSnippet2.Id = num;
				list2 = assetLoadSnippets;
				if (loadStatus == LoadState.Loading)
				{
					loadSnippet = null;
					int num2 = -1;
					while (true)
					{
						int count = list2.Count;
						if (num2 + 1 < count)
						{
							int num3 = nextLoadSnippetIndex;
							int num4 = num3 + 1;
							int num5 = num3 + 1;
							int num6 = count;
							int num7 = num5;
							nextLoadSnippetIndex = num4 - num6 switch
							{
								0 => 0, 
								-1 => -num7, 
								_ => num7 / num6, 
							} * count;
							loadSnippet = null;
							global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader.LoadSnippet> list3 = list2;
							int num8 = num3 + 1;
							int num9 = num3 + 1;
							int num10 = count;
							int num11 = num9;
							LoadSnippet loadSnippet3 = list3[num8 - num10 switch
							{
								0 => 0, 
								-1 => -num11, 
								_ => num11 / num10, 
							} * count];
							loadSnippet = null;
							if (loadSnippet3.LoadStatus == LoadState.Loading)
							{
								list2 = assetLoadSnippets;
								loadSnippet = null;
								num2++;
								continue;
							}
							global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader.LoadSnippet> list4 = assetLoadSnippets;
							loadSnippet = null;
							int index2 = nextLoadSnippetIndex;
							loadSnippet = null;
							loadSnippet2 = list4[index2];
							if (loadSnippet2 != null)
							{
								break;
							}
						}
						loadSnippet = null;
						loadSnippet = null;
						loadSnippet2 = new LoadSnippet();
						global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader.LoadSnippet> list5 = assetLoadSnippets;
						loadSnippet = null;
						loadSnippet2.Id = list5.Count;
						list5.Add(loadSnippet2);
						nextLoadSnippetIndex = 0;
						return loadSnippet2;
					}
					return loadSnippet2;
				}
				loadSnippet = loadSnippet2;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				loadSnippet2 = loadSnippet;
				return loadSnippet2;
			}
			int count2 = list2.Count;
			int num12 = num + 1;
			int num13 = num + 1;
			int num14 = count2;
			int num15 = num13;
			nextLoadSnippetIndex = num12 - num14 switch
			{
				0 => 0, 
				-1 => -num15, 
				_ => num15 / num14, 
			} * count2;
			return loadSnippet2;
		}

		public override int LoadResourceAsync<T>(string name, global::UnityEngine.MonoBehaviour mb, global::System.Action<T> onFinish)
		{
			LoadSnippet loadSnippet = GetLoadSnippet();
			loadSnippet.LoadStatus = LoadState.Loading;
			if (assetbundleLoadState == LoadState.Done)
			{
				T val2;
				if (GetResourceCache(name) is T val)
				{
					val2 = val;
					if (val2 is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				if (val2 != null)
				{
					if (loadSnippet.AssetBundleRequest == null)
					{
						global::UnityEngine.Coroutine coroutine = mb.StartCoroutine(LoadResourceAsyncCore(loadSnippet, name, onFinish));
					}
					else
					{
						loadSnippet.LoadStatus = LoadState.Done;
						onFinish?.Invoke(val2);
					}
				}
				else
				{
					global::UnityEngine.Coroutine coroutine = mb.StartCoroutine(LoadResourceAsyncCore(loadSnippet, name, onFinish));
				}
			}
			else
			{
				loadSnippet.LoadStatus = LoadState.Error;
				onFinish?.Invoke(null);
			}
			return loadSnippet.Id;
		}

		public int LoadResourceAsync<T>(string name, global::System.Action<T> onFinish) where T : UnityEngine.Object
		{
			return LoadResourceAsync(name, global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance, onFinish);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<T> LoadResourceAsync<T>(string name, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken)) where T : UnityEngine.Object
		{
			T result;
			T result2;
			try
			{
				result = null;
				bool isFinished = false;
				LoadResourceAsync(name, global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance, (T x) =>
				{
					result = x;
					isFinished = true;
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result2 = null;
				return result2;
			}
			result2 = result;
			return result2;
		}

		public virtual global::System.Collections.IEnumerator LoadResourceAsyncCore<T>(LoadSnippet snippet, string name, global::System.Action<T> onFinish) where T : UnityEngine.Object
		{
			snippet.AssetBundleRequest = assetBundle.Bundle.LoadAssetAsync<T>(name);
			yield return snippet.AssetBundleRequest;
			if (snippet.AssetBundleRequest.asset != null)
			{
				global::UnityEngine.AssetBundleRequest assetBundleRequest = snippet.AssetBundleRequest;
				snippet.LoadStatus = LoadState.Done;
				AddResourceCache(name, assetBundleRequest.asset);
			}
			else
			{
				snippet.LoadStatus = LoadState.Error;
			}
			if (onFinish == null)
			{
				yield break;
			}
			T val2;
			if (!(snippet.AssetBundleRequest.asset is T val))
			{
				val2 = null;
			}
			else
			{
				val2 = val;
				if (val2 is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			onFinish(val2);
		}

		public override T GetAsyncLoadedResource<T>()
		{
			LoadSnippet loadSnippet = mainLoadSnippet;
			global::UnityEngine.AssetBundleRequest assetBundleRequest = loadSnippet.AssetBundleRequest;
			T val;
			if (assetBundleRequest == null)
			{
				val = null;
			}
			else if (loadSnippet.LoadStatus == LoadState.Done)
			{
				if (!(assetBundleRequest.asset is T val2))
				{
					val = null;
				}
				else
				{
					val = val2;
					if (val is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
			}
			else
			{
				LoadState loadStatus = mainLoadSnippet.LoadStatus;
				global::CP.LogUtility.OnError(loadStatus.ToString());
				val = null;
			}
			return val;
		}

		public T GetAsyncLoadedResource<T>(string fileName) where T : UnityEngine.Object
		{
			T val2;
			if (GetResourceCache(fileName) is T val)
			{
				val2 = val;
				if (val2 is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val2 = null;
			}
			return val2;
		}

		public int LoadResourceMultipleSpriteAsync(string name, string spriteName, global::UnityEngine.MonoBehaviour mb, global::System.Action<global::UnityEngine.Sprite> onFinish)
		{
			LoadSnippet loadSnippet = GetLoadSnippet();
			loadSnippet.LoadStatus = LoadState.Loading;
			if (assetbundleLoadState == LoadState.Done)
			{
				global::UnityEngine.Sprite[] sprites = GetResourceArrayCache(name) as global::UnityEngine.Sprite[];
				if (sprites != null)
				{
					loadSnippet.LoadStatus = LoadState.Done;
					onFinish?.Invoke(GetSprite(ref sprites, spriteName));
				}
				else
				{
					global::UnityEngine.Coroutine coroutine = mb.StartCoroutine(LoadResourceMultipleSpriteAsyncCore(loadSnippet, name, spriteName, onFinish));
				}
			}
			else
			{
				loadSnippet.LoadStatus = LoadState.Error;
				onFinish?.Invoke(null);
			}
			return loadSnippet.Id;
		}

		public global::System.Collections.IEnumerator LoadResourceMultipleSpriteAsyncCore(LoadSnippet snippet, string name, string spriteName, global::System.Action<global::UnityEngine.Sprite> onFinish)
		{
			snippet.AssetBundleRequest = assetBundle.Bundle.LoadAssetWithSubAssetsAsync<global::UnityEngine.Sprite>(name);
			yield return snippet.AssetBundleRequest;
			UnityEngine.Object[] allAssets = snippet.AssetBundleRequest.allAssets;
			LoadSnippet loadSnippet = snippet;
			global::UnityEngine.Sprite[] sprites;
			if (allAssets != null)
			{
				global::UnityEngine.AssetBundleRequest assetBundleRequest = loadSnippet.AssetBundleRequest;
				loadSnippet.LoadStatus = LoadState.Done;
				UnityEngine.Object[] allAssets2 = assetBundleRequest.allAssets;
				sprites = new global::UnityEngine.Sprite[allAssets2.Length];
				if (sprites.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						UnityEngine.Object obj = allAssets2[(nint)num];
						if (obj is not null && !(obj is global::UnityEngine.Sprite))
						{
							throw new global::System.InvalidCastException();
						}
						sprites[(nint)num] = obj as global::UnityEngine.Sprite;
						if (num + 1L >= sprites.Length)
						{
							break;
						}
						num++;
					}
				}
				AddResourceArrayCache(name, sprites);
				loadSnippet = snippet;
			}
			else
			{
				loadSnippet.LoadStatus = LoadState.Error;
				sprites = null;
			}
			if (loadSnippet.AssetBundleRequest.allAssets == null)
			{
				global::UnityEngine.Debug.Log("snippet.AssetBundleRequest.allAssets is null");
			}
			if (snippet.AssetBundleRequest.asset == null)
			{
				global::UnityEngine.Debug.Log("snippet.AssetBundleRequest.asset is null");
			}
			onFinish?.Invoke(GetSprite(ref sprites, spriteName));
		}

		public T[] GetAsyncLoadedaArrayResource<T>() where T : UnityEngine.Object
		{
			LoadSnippet loadSnippet = mainLoadSnippet;
			global::UnityEngine.AssetBundleRequest assetBundleRequest = loadSnippet.AssetBundleRequest;
			if (assetBundleRequest != null)
			{
				if (loadSnippet.LoadStatus == LoadState.Done)
				{
					return assetBundleRequest.allAssets as T[];
				}
				LoadState loadStatus = mainLoadSnippet.LoadStatus;
				global::CP.LogUtility.OnError(loadStatus.ToString());
			}
			return null;
		}

		public T[] GetAsyncLoadedArrayResource<T>(string fileName) where T : UnityEngine.Object
		{
			return GetResourceArrayCache(fileName) as T[];
		}

		public global::UnityEngine.Sprite GetAsyncLoadedMultipleSprite(string fileName, string spriteName)
		{
			global::UnityEngine.Sprite[] sprites = GetResourceArrayCache(fileName) as global::UnityEngine.Sprite[];
			return GetSprite(ref sprites, spriteName);
		}

		protected UnityEngine.Object GetResourceCache(string name)
		{
			UnityEngine.Object obj;
			if (resourceCacheMap.ContainsKey(name))
			{
				obj = resourceCacheMap[name];
				if (obj == null)
				{
					bool flag = resourceCacheMap.Remove(name);
				}
			}
			else
			{
				obj = null;
			}
			return obj;
		}

		protected void AddResourceCache(string name, UnityEngine.Object cache)
		{
			bool flag = resourceCacheMap.ContainsKey(name);
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> dictionary = resourceCacheMap;
			if (flag)
			{
				dictionary[name] = cache;
			}
			else
			{
				dictionary.Add(name, cache);
			}
		}

		private UnityEngine.Object[] GetResourceArrayCache(string name)
		{
			UnityEngine.Object[] array;
			if (resourceArrayCacheMap.ContainsKey(name))
			{
				array = resourceArrayCacheMap[name];
				if (array == null)
				{
					bool flag = resourceArrayCacheMap.Remove(name);
					array = null;
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		private void AddResourceArrayCache(string name, UnityEngine.Object[] caches)
		{
			bool flag = resourceArrayCacheMap.ContainsKey(name);
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object[]> dictionary = resourceArrayCacheMap;
			if (flag)
			{
				dictionary[name] = caches;
			}
			else
			{
				dictionary.Add(name, caches);
			}
		}

		private void OnLoadAssetBundleFinished(AssetBundleResource ab)
		{
			assetbundleLoadState = ((ab == null) ? LoadState.Error : LoadState.Done);
			assetBundle = ab;
			global::CP.SystemUtility.SafeCallback(onFinishBundle, this);
		}

		public override void Unload(bool unloadLoadedAssets)
		{
			if (assetBundle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(UnloadAssetbundle(unloadLoadedAssets));
			}
		}

		public override void UnloadImmediate(bool unloadLoadedAssets)
		{
			if (assetBundle != null)
			{
				UnloadAssetBundleCore(unloadLoadedAssets);
			}
		}

		public override void Unload()
		{
			if (assetBundle != null)
			{
				global::UnityEngine.Coroutine coroutine = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(UnloadAssetbundle(unloadLoadedAssets: false));
				global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader.LoadSnippet> list = assetLoadSnippets;
				int count = list.Count;
				list.Clear();
			}
		}

		public override void OnDestroyUnload()
		{
			AssetBundleResource assetBundleResource = assetBundle;
			if (assetBundleResource != null)
			{
				assetBundleResource.CloseStream();
				assetBundle = null;
			}
		}

		private global::System.Collections.IEnumerator UnloadAssetbundle(bool unloadLoadedAssets)
		{
			yield return null;
			UnloadAssetBundleCore(unloadLoadedAssets);
		}

		private void UnloadAssetBundleCore(bool unloadLoadedAssets)
		{
			resourceCacheMap.Clear();
			resourceArrayCacheMap.Clear();
			assetBundle.Unload(unloadLoadedAssets);
			assetBundle = null;
			assetbundleLoadState = LoadState.Ready;
		}

		public virtual bool ExistsAsset(string assetName)
		{
			return assetBundle?.Bundle.Contains(assetName) ?? false;
		}
	}
}
