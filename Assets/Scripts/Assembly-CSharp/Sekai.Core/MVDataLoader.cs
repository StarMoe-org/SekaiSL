using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core
{
	public static class MVDataLoader
	{
		public static global::UnityEngine.Timeline.TimelineAsset LoadTimelineAsset(string timelineName, int mvId)
		{
			return global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Timeline.TimelineAsset>(global::Sekai.AssetBundleNames.GetLiveTimelinelName(mvId, timelineName.ToLower()), "timeline");
		}

		

		public static global::UnityEngine.GameObject LoadMeshFlareParaController()
		{
			return global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(global::Sekai.AssetBundleNames.GetLiveMeshFlareParaControllerFolderPath(), "MeshFlarePara");
		}

		public static global::UnityEngine.GameObject LoadBaseStageObj(int stageId)
		{
			string liveStageModelName = global::Sekai.AssetBundleNames.GetLiveStageModelName(((int)stageId).ToString("0000"));
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadGameObject(liveStageModelName, "stage");
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("ステージモデルアセットが存在しません. path = " + liveStageModelName);
				gameObject = null;
			}
			return gameObject;
		}

		public static global::UnityEngine.GameObject LoadStageDecorationObj(int decorationId)
		{
			string liveStageDecorationModelName = global::Sekai.AssetBundleNames.GetLiveStageDecorationModelName(decorationId);
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadGameObject(liveStageDecorationModelName, "decoration");
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("ステージのデコレーションモデルアセットが存在しません. path = " + liveStageDecorationModelName);
				gameObject = null;
			}
			return gameObject;
		}

		public static global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> CreateOverrideTextureDict(int mvId)
		{
			return global::Sekai.AssetBundleUtility.LoadAssets<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetLiveStageOverrideTextureName(mvId)).ToDictionary((global::UnityEngine.Texture2D x) => x.name);
		}

		public static global::UnityEngine.GameObject LoadHeightFog(int mvId, bool isCutIn, string heightFogName)
		{
			string liveHeightFogPath = global::Sekai.AssetBundleNames.GetLiveHeightFogPath(mvId, isCutIn);
			if (liveHeightFogPath == "")
			{
				return null;
			}
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(liveHeightFogPath, heightFogName);
			if (!(gameObject == null))
			{
				return gameObject;
			}
			global::CP.LogUtility.LogError("HeightFogモデルアセットが存在しません. path = " + liveHeightFogPath);
			return null;
		}

		public static global::UnityEngine.GameObject LoadLensFlareAtlas()
		{
			return global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(global::Sekai.AssetBundleNames.GetLiveSekaiLensFlareMegaPresetsPath(), "MegaAtlas");
		}

		public static global::UnityEngine.GameObject LoadMusicItemModel(int musicItemId)
		{
			string liveMusicItemModelName = global::Sekai.AssetBundleNames.GetLiveMusicItemModelName(((int)musicItemId).ToString("0000"));
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadGameObject(liveMusicItemModelName, "item");
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("MusicItemモデルアセットが存在しません. path = " + liveMusicItemModelName);
				gameObject = null;
			}
			return gameObject;
		}
	}
}
