using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class PlayerFrameCombinationLoader : global::System.IDisposable
	{
		private readonly global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleLoader> _partLoaders = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleLoader>();

		public void Load(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type, global::System.Action<global::Sekai.PlayerFramePartPosition, global::Sekai.AssetBundleLoader> onLoadPart)
		{
			global::Sekai.ApiData.UserPlayerFrame userPlayerFrame = model._userPlayerFrame;
			if (userPlayerFrame == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem> partsLayout = userPlayerFrame.partsLayout;
			if (partsLayout == null || partsLayout.Count == 0)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			foreach (global::Sekai.ApiData.PlayerFramePartsLayoutItem item in partsLayout)
			{
				string partAssetBundleName = model.GetPartAssetBundleName(type, item.gameCharacterId);
				if (!string.IsNullOrEmpty(partAssetBundleName))
				{
					AssetBundleLoader orLoadPartLoader = GetOrLoadPartLoader(partAssetBundleName);
					if (orLoadPartLoader != null)
					{
						bool flag = hashSet.Add(partAssetBundleName);
						onLoadPart(item.Position, orLoadPartLoader);
					}
				}
			}
			DisposeUnusedLoaders(hashSet);
		}

		private AssetBundleLoader GetOrLoadPartLoader(string partBundleName)
		{
			AssetBundleLoader assetBundleLoader;
			if (_partLoaders.TryGetValue(partBundleName, out var value))
			{
				assetBundleLoader = value;
			}
			else
			{
				assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(partBundleName);
				while (true)
				{
					if (assetBundleLoader != null)
					{
						if (assetBundleLoader.AssetBundleLoadState != AssetLoader.LoadState.Done)
						{
							assetBundleLoader = null;
							continue;
						}
						_partLoaders[partBundleName] = assetBundleLoader;
						break;
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(partBundleName);
					assetBundleLoader = null;
					break;
				}
			}
			return assetBundleLoader;
		}

		private void DisposeUnusedLoaders(global::System.Collections.Generic.HashSet<string> usedBundleNames)
		{
			foreach (string item in _partLoaders.Keys.Where((string key) => !usedBundleNames.Contains(key)).ToList())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_partLoaders[item]);
				bool flag = _partLoaders.Remove(item);
			}
		}

		public void Dispose()
		{
			foreach (AssetBundleLoader value in _partLoaders.Values)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(value);
			}
			_partLoaders.Clear();
		}
	}
}
