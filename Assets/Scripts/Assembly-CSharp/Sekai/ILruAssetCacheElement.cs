using System;

namespace Sekai
{
	public interface ILruAssetCacheElement<out TAsset>
	{
		LruAssetCacheLoadingState LoadingState { get; }

		TAsset LoadedAsset { get; }

		event global::System.Action<global::Sekai.LruAssetCacheLoadingState, TAsset> LoadingStateChanged;

		void DecrementReference();
	}
}
