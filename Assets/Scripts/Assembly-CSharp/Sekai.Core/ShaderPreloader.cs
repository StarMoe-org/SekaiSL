using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Core
{
	public static class ShaderPreloader
	{
		public enum PreloadStatus
		{
			None,
			WaitLoading,
			Loading,
			Finished
		}

		private const string RESOURCE_NAME_BASE = "ShaderVariantCollection/{0}";

		public static PreloadStatus Status { get; private set; }

		public static bool ShouldWait => (uint)(Status + -1) < 2u;

		private static global::UnityEngine.ShaderVariantCollection GetAssetBundleShaderVariantCollection(string bundleName)
		{
			return global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.ShaderVariantCollection>(global::Sekai.AssetBundleNames.GetShaderGroupName(bundleName), bundleName);
		}

		private static bool TryGetAssetBundleShaderVariantCollection(string assetName, out global::UnityEngine.ShaderVariantCollection shaderVariantCollection)
		{
			string shaderGroupName = global::Sekai.AssetBundleNames.GetShaderGroupName(assetName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(shaderGroupName))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(shaderGroupName))
				{
					shaderVariantCollection = null;
					return false;
				}
				shaderVariantCollection = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.ShaderVariantCollection>(shaderGroupName, assetName);
				return true;
			}
			shaderVariantCollection = null;
			return false;
		}

		private static global::UnityEngine.ShaderVariantCollection GetResourcesShaderVariantCollection(string resourceName)
		{
			return global::UnityEngine.Resources.Load<global::UnityEngine.ShaderVariantCollection>($"ShaderVariantCollection/{resourceName}");
		}

		private static void WarmUpWhenNotLoaded(global::UnityEngine.ShaderVariantCollection shaderVariantCollection)
		{
			if (!(shaderVariantCollection == null) && !shaderVariantCollection.isWarmedUp)
			{
				shaderVariantCollection.WarmUp();
			}
		}

		public static void SetupLoadingStatus(PreloadStatus status)
		{
			Status = status;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask PreloadShadersInLive()
		{
			PreloadStatus preloadStatus = Status;
			if (preloadStatus != PreloadStatus.WaitLoading)
			{
				global::CP.LogUtility.LogError($"PreloadStatusがWaitLoadingでないのにPreloadが呼ばれています: {preloadStatus}");
			}
			Status = PreloadStatus.Loading;
			global::UnityEngine.ShaderVariantCollection liveBundle = GetAssetBundleShaderVariantCollection("live");
			global::UnityEngine.ShaderVariantCollection commonBundle = GetAssetBundleShaderVariantCollection("common");
			global::UnityEngine.ShaderVariantCollection unlitBundle = GetAssetBundleShaderVariantCollection("unlit");
			global::UnityEngine.ShaderVariantCollection particlesBundle = GetAssetBundleShaderVariantCollection("particles");
			global::UnityEngine.ShaderVariantCollection sandbox = GetAssetBundleShaderVariantCollection("sandbox");
			global::UnityEngine.ShaderVariantCollection live = GetResourcesShaderVariantCollection("Live");
			global::UnityEngine.ShaderVariantCollection resourcesShaderVariantCollection = GetResourcesShaderVariantCollection("liveUberPost");
			if (TryGetAssetBundleShaderVariantCollection("extend_live", out var shaderVariantCollection))
			{
				WarmUpWhenNotLoaded(shaderVariantCollection);
			}
			await ProgressiveWarmupShaderVariant(resourcesShaderVariantCollection, ShaderPreloadSettings.UberPostPreloadCount);
			await ProgressiveWarmupShaderVariant(liveBundle, ShaderPreloadSettings.LivePreloadCount);
			WarmUpWhenNotLoaded(commonBundle);
			WarmUpWhenNotLoaded(unlitBundle);
			WarmUpWhenNotLoaded(particlesBundle);
			WarmUpWhenNotLoaded(live);
			WarmUpWhenNotLoaded(sandbox);
			Status = PreloadStatus.Finished;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask ProgressiveWarmupShaderVariant(global::UnityEngine.ShaderVariantCollection s, int variantCount)
		{
			if (s.isWarmedUp)
			{
				await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
				return;
			}
			ProgressiveShaderPreloader preloader = ProgressiveShaderPreloader.WarmupShaderVariant(s, variantCount);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => preloader.IsFinished);
			preloader.Destroy();
		}
	}
}
