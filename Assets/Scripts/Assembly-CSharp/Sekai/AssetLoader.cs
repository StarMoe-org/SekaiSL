using System;
using System.Collections;
using UnityEngine;

namespace Sekai
{
	public class AssetLoader
	{
		public enum LoadState
		{
			Ready,
			Loading,
			Done,
			Error
		}

		protected global::System.Collections.IEnumerator loadCoroutine;

		protected global::System.Action<global::Sekai.AssetLoader> onFinish;

		protected LoadState resourceLoadState;

		public virtual string AssetName => string.Empty;

		public virtual LoadState ResourceLoadState => resourceLoadState;

		public AssetLoader()
		{
			loadCoroutine = null;
			resourceLoadState = LoadState.Ready;
		}

		public virtual global::System.Collections.IEnumerator WaitForLoadedResource()
		{
			while (resourceLoadState == LoadState.Loading)
			{
				yield return null;
			}
		}

		public virtual T LoadResource<T>(string name) where T : UnityEngine.Object
		{
			return null;
		}

		public virtual int LoadResourceAsync<T>(string name, global::UnityEngine.MonoBehaviour mb, global::System.Action<T> onFinish) where T : UnityEngine.Object
		{
			return 0;
		}

		public virtual T GetAsyncLoadedResource<T>() where T : UnityEngine.Object
		{
			return null;
		}

		public virtual void Unload(bool unloadLoadedAssets = false)
		{
		}

		public virtual void Unload()
		{
		}

		public virtual void UnloadImmediate(bool unloadLoadedAssets = false)
		{
		}

		public virtual void OnDestroyUnload()
		{
		}
	}
}
