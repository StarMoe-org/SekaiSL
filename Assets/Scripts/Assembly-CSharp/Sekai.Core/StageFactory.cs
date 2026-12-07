using System;
using System.Collections.Generic;
using System.Linq;
using CP;


using Sekai.Rendering;
using Sekai.Rendering.Utility.System;
using UnityEngine;

namespace Sekai.Core
{
	public class StageFactory
	{
		public static global::UnityEngine.GameObject LoadBaseStage(StageInfo stageInfo, string stageName, global::UnityEngine.Transform root)
		{
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(MVDataLoader.LoadBaseStageObj(stageInfo.Id), root);
			gameObject.name = stageName;
			return gameObject;
		}

		public static global::UnityEngine.GameObject LoadStageDecoration(int decorationId, string stageName, global::UnityEngine.Transform root, bool worldPositionStays)
		{
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(MVDataLoader.LoadStageDecorationObj(decorationId), root, worldPositionStays);
			gameObject.name = stageName;
			return gameObject;
		}

		public static global::System.Collections.Generic.List<global::UnityEngine.GameObject> LoadStageDecorations(StageDecorationInfo[] stageDecorationInfos, global::UnityEngine.Transform root, int alreadyInstancedCount)
		{
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
			if (stageDecorationInfos.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					StageDecorationInfo stageDecorationInfo = stageDecorationInfos[(nint)num];
					list.Add(LoadStageDecoration(stageDecorationInfo.Id, "StageDecoration" + (alreadyInstancedCount + num2), root, false));
					if (num + 1L >= stageDecorationInfos.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return list;
			}
			return list;
		}

		public static global::UnityEngine.GameObject OverrideStageTextures(global::UnityEngine.GameObject stage, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> overrideTextureDict, bool isCutin, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> defaultTextureDict)
		{
			if (isCutin)
			{
				OverrideStageTexturesForCutin(stage, overrideTextureDict, defaultTextureDict);
			}
			else
			{
				OverrideStageTextures(stage, overrideTextureDict, defaultTextureDict);
			}
			return stage;
			static void OverrideStageTexturesForCutin(global::UnityEngine.GameObject gameObject, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> overrideTextureDict2, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> defaultTextureDict2 = null)
			{
				global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Material[] sharedMaterials = componentsInChildren[(nint)num].sharedMaterials;
						if (sharedMaterials.Length >= 1)
						{
							long num3 = 0L;
							while (true)
							{
								if (sharedMaterials[(nint)num3] != null)
								{
									global::UnityEngine.Material material = new global::UnityEngine.Material(sharedMaterials[(nint)num3]);
									if (material is not null)
									{
										object obj = material;
										if (((!sharedMaterials.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
										{
											throw new global::System.ArrayTypeMismatchException();
										}
									}
									sharedMaterials[(nint)num3] = material;
									OverrideTexture("_MainTex", sharedMaterials[(nint)num3], overrideTextureDict2, defaultTextureDict2);
									OverrideTexture("_ColorTex", sharedMaterials[(nint)num3], overrideTextureDict2, defaultTextureDict2);
									OverrideTexture("_LightMapTex", sharedMaterials[(nint)num3], overrideTextureDict2, defaultTextureDict2);
									OverrideTexture("_SubTex", sharedMaterials[(nint)num3], overrideTextureDict2, defaultTextureDict2);
								}
								if (num3 + 1L >= sharedMaterials.Length)
								{
									break;
								}
								num3++;
							}
						}
						componentsInChildren[(nint)num].materials = sharedMaterials;
						if (num2 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					
				}
				else
				{
					
				}
			}
		}

		public static global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> CreateOverrideTextureDict(int id, StageInfo stageInfo)
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> dictionary = MVDataLoader.CreateOverrideTextureDict(id);
			if (stageInfo.AdditionalOverrideTextureMusicVideoIds != null)
			{
				if (!stageInfo.OverrideAdditionalStageTexture)
				{
					return dictionary;
				}
				if (stageInfo.AdditionalOverrideTextureMusicVideoIds.Length < 1)
				{
					return dictionary;
				}
				long num = 0L;
				while (true)
				{
					foreach (global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Texture2D> item in MVDataLoader.CreateOverrideTextureDict(stageInfo.AdditionalOverrideTextureMusicVideoIds[(nint)num]))
					{
						if (!dictionary.ContainsKey(item.Key))
						{
							dictionary.Add(item.Key, item.Value);
						}
					}
					if (num + 1L >= stageInfo.AdditionalOverrideTextureMusicVideoIds.Length)
					{
						break;
					}
					num++;
				}
			}
			return dictionary;
		}

		public static global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> CreateCutInOverrideTextureDict(int id)
		{
			return MVDataLoader.CreateOverrideTextureDict(id);
		}

		public static void OverrideStageTextures(global::UnityEngine.GameObject stage, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> overrideTextureDict, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> defaultTextureDict = null)
		{
			global::UnityEngine.Renderer[] componentsInChildren = stage.GetComponentsInChildren<global::UnityEngine.Renderer>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Material[] sharedMaterials = componentsInChildren[(nint)num].sharedMaterials;
					if (sharedMaterials.Length >= 1)
					{
						long num3 = 0L;
						while (true)
						{
							if (sharedMaterials[(nint)num3] != null)
							{
								OverrideTexture("_MainTex", sharedMaterials[(nint)num3], overrideTextureDict, defaultTextureDict);
								OverrideTexture("_ColorTex", sharedMaterials[(nint)num3], overrideTextureDict, defaultTextureDict);
								OverrideTexture("_LightMapTex", sharedMaterials[(nint)num3], overrideTextureDict, defaultTextureDict);
								OverrideTexture("_SubTex", sharedMaterials[(nint)num3], overrideTextureDict, defaultTextureDict);
							}
							if (num3 + 1L >= sharedMaterials.Length)
							{
								break;
							}
							num3++;
						}
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				
			}
			else
			{
				
			}
		}

		private static void OverrideTexture(string key, global::UnityEngine.Material material, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> overrideTextureDict, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> defaultTextureDict = null)
		{
			if (!material.HasProperty(key))
			{
				return;
			}
			global::UnityEngine.Texture texture = material.GetTexture(key);
			global::UnityEngine.Texture2D texture2D = ((texture is null) ? null : (texture as global::UnityEngine.Texture2D));
			if (texture2D != null && overrideTextureDict.ContainsKey(texture2D.name))
			{
				material.SetTexture(key, overrideTextureDict[texture2D.name]);
				if (defaultTextureDict != null && !defaultTextureDict.ContainsKey(texture2D.name))
				{
					defaultTextureDict[texture2D.name] = texture2D;
				}
			}
		}

		public static void UnloadStage(MusicVideoData mvData)
		{
			string liveStageModelName = global::Sekai.AssetBundleNames.GetLiveStageModelName(mvData.StageInfo.Id.ToString("0000"));
			CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(liveStageModelName);
		}

		public static void UnloadDecoration(StageDecorationInfo[] infos)
		{
			if (infos.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				string liveStageDecorationModelName = global::Sekai.AssetBundleNames.GetLiveStageDecorationModelName(((StageDecorationInfo)infos[(nint)num]).Id);
				CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(liveStageDecorationModelName);
				if (num + 1L >= infos.Length)
				{
					break;
				}
				num++;
			}
		}

		public static global::UnityEngine.GameObject LoadHeightFog(int mvId, bool isCutIn, global::UnityEngine.Camera targetCamera, global::UnityEngine.Transform dirLightTransform, global::UnityEngine.Transform rootTransform = null)
		{
			global::UnityEngine.GameObject gameObject = MVDataLoader.LoadHeightFog(mvId, isCutIn, "HeightFog");
			global::UnityEngine.GameObject gameObject2;
			if (gameObject == null)
			{
				gameObject2 = null;
			}
			else
			{
				gameObject2 = UnityEngine.Object.Instantiate(gameObject, rootTransform);
				gameObject2.name = "HeightFog";
				gameObject2.GetComponent<global::Sekai.Rendering.HeightFogController>().Setup(targetCamera, dirLightTransform);
			}
			return gameObject2;
		}

		public static global::UnityEngine.GameObject LoadLensFlareManager(global::UnityEngine.Transform root)
		{
			if (Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Rendering.LensFlareManager>.IsExistInstance)
			{
				return Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Rendering.LensFlareManager>.Instance.gameObject;
			}
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("live_pv/model/sekai_lens_flare/presets/manager_preset/LensFlareManager");
			global::UnityEngine.GameObject gameObject2;
			if (gameObject == null)
			{
				gameObject2 = null;
			}
			else
			{
				gameObject2 = UnityEngine.Object.Instantiate(gameObject, root, worldPositionStays: true);
				global::Sekai.Rendering.ProFlareAtlas component = MVDataLoader.LoadLensFlareAtlas().GetComponent<global::Sekai.Rendering.ProFlareAtlas>();
				global::Sekai.Rendering.LensFlareManager component2 = gameObject2.GetComponent<global::Sekai.Rendering.LensFlareManager>();
				if (!(component2 != null))
				{
					return gameObject2;
				}
				component2.FlareAtlas = component;
				component2.Setup();
			}
			return gameObject2;
		}

		public static global::UnityEngine.GameObject CreatePenlight(PenlightInfo info, global::UnityEngine.Transform parent)
		{
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.AssetBundleNames.GetLivePenlightModelName(info.Id), "penlight");
			global::UnityEngine.GameObject gameObject2;
			if (gameObject == null)
			{
				gameObject2 = null;
			}
			else
			{
				gameObject2 = UnityEngine.Object.Instantiate(gameObject, parent);
				gameObject2.name = "penlight";
			}
			return gameObject2;
		}

		public static void UnloadPenlight(PenlightInfo info)
		{
			string livePenlightModelName = global::Sekai.AssetBundleNames.GetLivePenlightModelName(info.Id);
			CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(livePenlightModelName);
		}

		

		

		

		

		

		

		

		public static global::UnityEngine.GameObject[] CreateVirtualLiveDecorations(StageDecorationInfo[] infos, global::UnityEngine.Transform parent)
		{
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
			if (infos.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					list.Add(UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.AssetBundleNames.GetLiveStageDecorationModelName(((StageDecorationInfo)infos[(nint)num]).Id), "decoration"), parent));
					if (num + 1L >= infos.Length)
					{
						break;
					}
					num++;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		public static void UnloadVirtualLiveDecorations(StageDecorationInfo[] infos)
		{
			if (infos.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				string liveStageDecorationModelName = global::Sekai.AssetBundleNames.GetLiveStageDecorationModelName(((StageDecorationInfo)infos[(nint)num]).Id);
				CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(liveStageDecorationModelName);
				if (num + 1L >= infos.Length)
				{
					break;
				}
				num++;
			}
		}

		public static global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> CreateVirtualLiveOverrideTextures(int musicId, StageInfo stageInfo)
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> result = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D>();
			if (stageInfo.OverrideTexture)
			{
				return global::Sekai.AssetBundleUtility.LoadAssets<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetLiveStageOverrideTextureName(musicId)).ToDictionary((global::UnityEngine.Texture2D x) => x.name);
			}
			return result;
		}

		public static void UnloadVirtualLiveOverrideTextures(int musicId)
		{
			string liveStageOverrideTextureName = global::Sekai.AssetBundleNames.GetLiveStageOverrideTextureName(musicId);
			CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(liveStageOverrideTextureName);
		}

		public static void LogOverrideTextureType(MusicVideoData mvData)
		{
			if (mvData is null)
			{
				throw new global::System.NullReferenceException();
			}
		}
	}
}
