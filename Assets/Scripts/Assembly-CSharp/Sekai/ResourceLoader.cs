using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai
{
	public class ResourceLoader : AssetLoader
	{
		protected global::System.Collections.Generic.List<global::UnityEngine.Object> resources;

		private string resourceName;

		private global::UnityEngine.ResourceRequest request;

		public override string AssetName => resourceName;

		public UnityEngine.Object Resource => resources?[0];

		public global::System.Collections.Generic.List<global::UnityEngine.Object> AllResources => resources;

		public ResourceLoader()
		{
			resources = null;
		}

		public override T LoadResource<T>(string name)
		{
			resourceName = name;
			resources = new global::System.Collections.Generic.List<global::UnityEngine.Object>();
			T val = global::UnityEngine.Resources.Load<T>(name);
			if (val != null)
			{
				resources.Add(val);
			}
			return val;
		}

		public T[] LoadResourcesAll<T>(string name) where T : UnityEngine.Object
		{
			T[] array = global::UnityEngine.Resources.LoadAll<T>(name);
			if (array != null)
			{
				resources = ((global::System.Collections.Generic.IEnumerable<global::UnityEngine.Object>)array).ToList();
			}
			return array;
		}

		public override int LoadResourceAsync<T>(string name, global::UnityEngine.MonoBehaviour mb, global::System.Action<T> onFinish)
		{
			global::UnityEngine.Coroutine coroutine = mb.StartCoroutine(LoadResourceAsyncCore(name, onFinish));
			return 0;
		}

		public global::System.Collections.IEnumerator LoadResourceAsyncCore<T>(string name, global::System.Action<T> onFinish) where T : UnityEngine.Object
		{
			resourceLoadState = LoadState.Loading;
			resourceName = name;
			request = global::UnityEngine.Resources.LoadAsync(name);
			yield return request;
			LoadState loadState;
			if (!(request.asset != null))
			{
				loadState = LoadState.Error;
			}
			else
			{
				resources = new global::System.Collections.Generic.List<global::UnityEngine.Object>();
				global::UnityEngine.ResourceRequest resourceRequest = request;
				resources.Add(resourceRequest.asset);
				loadState = LoadState.Done;
			}
			resourceLoadState = loadState;
			if (onFinish == null)
			{
				yield break;
			}
			UnityEngine.Object asset = request.asset;
			T val;
			if (asset is null)
			{
				val = null;
			}
			else
			{
				val = asset as T;
				if (val is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			onFinish(val);
		}

		public override T GetAsyncLoadedResource<T>()
		{
			global::UnityEngine.ResourceRequest resourceRequest = request;
			T val;
			if (resourceRequest == null)
			{
				val = null;
			}
			else
			{
				if (resourceRequest.asset == null)
				{
					return null;
				}
				if (resourceLoadState == LoadState.Done)
				{
					UnityEngine.Object asset = request.asset;
					if (asset is null)
					{
						val = null;
					}
					else
					{
						val = asset as T;
						if (val is null)
						{
							throw new global::System.InvalidCastException();
						}
					}
				}
				else
				{
					val = null;
				}
			}
			return val;
		}

		public override void Unload(bool unloadLoadedAssets)
		{
			if (unloadLoadedAssets)
			{
				Unload();
			}
		}

		public override void Unload()
		{
			foreach (UnityEngine.Object resource in resources)
			{
				global::UnityEngine.Resources.UnloadAsset(resource);
			}
			global::System.Collections.Generic.List<global::UnityEngine.Object> list = resources;
			int count = list.Count;
			list.Clear();
			resources = null;
		}

		public override void OnDestroyUnload()
		{
		}
	}
}
