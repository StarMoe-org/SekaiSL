using System;
using System.Collections;
using System.Collections.Generic;
using CP;

using UnityEngine;

namespace Sekai
{
	public class CharacterCacheData : IMapResourceCacheData
	{
		private string bundleName;

		private AssetBundleLoader loader;

		private string bundleNameBase;

		

		

		private global::System.Collections.Generic.List<global::UnityEngine.TextAsset> animAssets;

		

		public string BundleName => bundleName;

		public string BundleNameBase => bundleNameBase;

		

		

		

		public global::System.Collections.Generic.List<global::UnityEngine.TextAsset> AdditionalAnimationAssets => animAssets;

		public CharacterCacheData()
		{
			loader = null;
			
			
			animAssets = null;
			
		}

		public void Init(int id)
		{
			int num = id;
			bundleNameBase = num.ToString();
			bundleName = AssetBundleNames.GetAreaSDName(num.ToString());
		}

		public void Init(string id)
		{
			bundleNameBase = id;
			bundleName = AssetBundleNames.GetAreaSDName(id);
		}

		public void InitFullName(string abNameFull)
		{
			string[] array = abNameFull.Split('/');
			bundleName = abNameFull;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num != 0)
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bundleNameBase = array[num + -1];
			}
		}

		public bool LoadBundle()
		{
			if (loader == null)
			{
				loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
				if (loader.AssetBundleLoadState != AssetLoader.LoadState.Error)
				{
					return true;
				}
				object[] array = new object[1];
				string text = bundleName;
				if (text != null)
				{
					array[0] = text;
					global::CP.LogUtility.LogError("[CharacterCacheData] LoadAssetBundle Error {0}", array);
					return false;
				}
				array[0] = text;
				global::CP.LogUtility.LogError("[CharacterCacheData] LoadAssetBundle Error {0}", array);
				return false;
			}
			return true;
		}

		public global::System.Collections.IEnumerator LoadBundleAsync(global::UnityEngine.MonoBehaviour executor, global::System.Action onError)
		{
			if (loader == null)
			{
				loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, null);
				yield return executor.StartCoroutine(loader.WaitForLoadedAssetBundle());
				if (loader.AssetBundleLoadState == AssetLoader.LoadState.Error)
				{
					global::CP.LogUtility.LogError("[CharacterCacheData] LoadBundleAsync Error {0}", bundleName);
					onError();
				}
			}
		}

		public bool LoadResource()
		{
			
			object[] array2;
			string formatMessage;
			{
				return true;
			}
			
			
			
			animAssets = new global::System.Collections.Generic.List<global::UnityEngine.TextAsset>();
			
			
			
			long num6 = 0L;
			
			string text3;
			while (true)
			{
				
				AssetBundleLoader assetBundleLoader2 = loader;
				
				global::UnityEngine.TextAsset textAsset = assetBundleLoader2.LoadResource<global::UnityEngine.TextAsset>(text3);
				if (textAsset == null)
				{
					break;
				}
				animAssets.Add(textAsset);
				
				
				return true;
			}
			array2 = new object[2];
			string text4 = bundleName;
			if (text4 != null && !(text4 is object))
			{
				throw new global::System.ArrayTypeMismatchException();
			}
			array2[0] = text4;
			if (text3 != null)
			{
				if (!(text3 is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[1] = text3;
				formatMessage = "[CharacterCacheData] animation is null {0}.{1}";
			}
			else
			{
				array2[1] = text3;
				formatMessage = "[CharacterCacheData] animation is null {0}.{1}";
			}
			IL_0845:
			global::CP.LogUtility.LogError(formatMessage, array2);
			return false;
		}

		public global::System.Collections.IEnumerator LoadResourceAsync(global::UnityEngine.MonoBehaviour executor, global::System.Action onError)
		{
			{
				yield break;
			}
			yield return loader.AB.LoadAllAssetsAsync();
			
			yield return executor.StartCoroutine(loader.WaitForLoadedResource());
			
			string formatMessage;
			object[] array;
			{
				{
					
					
					yield return executor.StartCoroutine(loader.WaitForLoadedResource());
					
					
				}
				
				string[] textures2;
				int num;
				string textureName;
				
				
				
				animAssets = new global::System.Collections.Generic.List<global::UnityEngine.TextAsset>();
				
				num = 0;
				int num5 = 0;
				long num6 = 0L;
				while (true)
				{
					string[] array3 = textures2;
					if (num5 >= array3.Length)
					{
						yield break;
					}
					textureName = array3[(nint)num6];
					loader.LoadResourceAsync<global::UnityEngine.TextAsset>(textureName, executor, null);
					yield return executor.StartCoroutine(loader.WaitForLoadedResource());
					global::UnityEngine.TextAsset asyncLoadedResource2 = loader.GetAsyncLoadedResource<global::UnityEngine.TextAsset>("animationName");
					if (asyncLoadedResource2 == null)
					{
						break;
					}
					animAssets.Add(asyncLoadedResource2);
					int num7 = num;
					num = num7 + 1;
					num5 = num7 + 1;
					num6 = (uint)(num7 + 1);
				}
				array = new object[2];
				string text2 = bundleName;
				if (text2 == null || text2 is object)
				{
					array[0] = text2;
					string text3 = textureName;
					if (text3 == null || text3 is object)
					{
						array[1] = text3;
						formatMessage = "[CharacterCacheData] animation is null {0}.{1}";
						goto IL_0685;
					}
				}
				throw new global::System.ArrayTypeMismatchException();
			}
			IL_0685:
			global::CP.LogUtility.LogError(formatMessage, array);
			onError();
		}

		public void Destroy()
		{
			
			if (loader != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.ExistsInstance)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(loader);
				}
				loader = null;
			}
		}

		public void UnloadBundle(bool unloadABResource = false)
		{
			if (loader != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.ExistsInstance)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(loader, unloadABResource);
				}
				loader = null;
			}
		}

		public void UnloadTexture()
		{
			
			
			
			
			
			
			
		}

		public void UnloadAnimation()
		{
			global::System.Collections.Generic.List<global::UnityEngine.TextAsset> list = animAssets;
			if (list == null)
			{
				return;
			}
			foreach (global::UnityEngine.TextAsset item in list)
			{
				global::UnityEngine.Resources.UnloadAsset(item);
			}
			global::System.Collections.Generic.List<global::UnityEngine.TextAsset> list2 = animAssets;
			int count = list2.Count;
			list2.Clear();
			animAssets = null;
		}
	}
}
