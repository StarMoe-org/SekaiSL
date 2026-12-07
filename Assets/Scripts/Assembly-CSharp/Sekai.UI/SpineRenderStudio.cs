using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	public class SpineRenderStudio : global::UnityEngine.MonoBehaviour
	{
		public const int STUDIO_MAX = 6;

		public static int StudioIndex;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera renderCamera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform stageRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject characterPrefab;

		private string assetBundleNameFull;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> areaCharacterResourceMap;

		private global::Sekai.CharacterCacheData characterResource;

		

		public global::UnityEngine.RenderTexture RenderTexture { get; private set; }

		

		public void Initialize()
		{
			RenderTexture = new global::UnityEngine.RenderTexture(256, 256, 24, global::UnityEngine.RenderTextureFormat.ARGB32);
			renderCamera.targetTexture = RenderTexture;
			assetBundleNameFull = string.Empty;
			
			areaCharacterResourceMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData>();
			
			
			global::UnityEngine.Transform transform = base.transform;
			int studioIndex = StudioIndex;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = (float)studioIndex * 4f
			};
			global::UnityEngine.Transform transform2 = base.transform;
			float rootScale = global::Sekai.ScreenManager.Instance.RootScale;
			float rootScale2 = global::Sekai.ScreenManager.Instance.RootScale;
			transform2.localScale = new global::UnityEngine.Vector3
			{
				x = rootScale,
				y = rootScale2,
				z = 1f
			};
			int studioIndex2 = StudioIndex;
			StudioIndex = studioIndex2 + 1 - ((int)((ulong)((studioIndex2 + 1) * 715827883L) >> 32) + (int)((ulong)((studioIndex2 + 1) * 715827883L) >> 63)) * 6;
		}

		public void Destroy()
		{
			UnloadModel();
			if (RenderTexture != null)
			{
				RenderTexture.Release();
				RenderTexture = null;
			}
			UnityEngine.Object.Destroy(gameObject);
		}

		public void LoadModel(string assetBundleName, global::System.Action<bool> onFinished)
		{
			if (assetBundleNameFull == assetBundleName)
			{
				onFinished?.Invoke(obj: true);
				return;
			}
			UnloadModel();
			assetBundleNameFull = assetBundleName;
			StartCoroutine(LoadModelCore(onFinished));
		}

		private global::System.Collections.IEnumerator LoadModelCore(global::System.Action<bool> onFinished)
		{
			bool isError = false;
			
			
			if (isError)
			{
				yield break;
			}
			
			{
				characterResource = new global::Sekai.CharacterCacheData();
				characterResource.InitFullName(assetBundleNameFull);
				yield return StartCoroutine(characterResource.LoadBundleAsync(this, () =>
				{
					isError = true;
				}));
				if (!isError)
				{
					isError = false;
					yield return StartCoroutine(characterResource.LoadResourceAsync(this, () =>
					{
						isError = true;
					}));
					if (!isError)
					{
						
						
						
						onFinished?.Invoke(obj: true);
						yield break;
					}
				}
				global::CP.LogUtility.LogErrorNoPrefix("[LoadActionSetAndCharacters]spine resource load error:{0}", assetBundleNameFull);
			}
			onFinished?.Invoke(obj: false);
		}

		private void UnloadModel()
		{
			global::Sekai.CharacterCacheData characterCacheData = characterResource;
			if (characterCacheData != null)
			{
				if (!areaCharacterResourceMap.ContainsKey(characterCacheData.BundleNameBase))
				{
					characterResource.UnloadTexture();
					characterResource.UnloadBundle(unloadABResource: true);
				}
				
				characterResource = null;
				
			}
		}

		

		private global::System.Collections.IEnumerator LoadBaseModel(global::System.Action onError, bool isV2SpineModel)
		{
			string baseCharacterModelName = (isV2SpineModel ? "BaseModelV2" : "BaseModel");
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.GetCacheGameObject(baseCharacterModelName) != null)
			{
				yield break;
			}
			string baseModelBundleName = (isV2SpineModel ? "v2_base_model" : "base_model");
			global::Sekai.CharacterCacheData baseModelData = new global::Sekai.CharacterCacheData();
			baseModelData.Init(baseModelBundleName);
			if (baseModelData.LoadBundle())
			{
				yield return null;
				if (baseModelData.LoadResource())
				{
					global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(characterPrefab, transform);
					gameObject.name = baseCharacterModelName;
					global::Sekai.AreaObjectCharacter component = gameObject.GetComponent<global::Sekai.AreaObjectCharacter>();
					if (!(component == null))
					{
						component.ViewObjectParent = transform;
						global::UnityEngine.GameObject gameObject2 = component.BuildSpineModel(baseModelData);
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.AddCacheGameObject(baseCharacterModelName, gameObject2, duplicateModel: true);
						baseModelData.UnloadTexture();
						baseModelData.UnloadBundle();
						UnityEngine.Object.Destroy(gameObject2);
						UnityEngine.Object.Destroy(gameObject);
						yield break;
					}
					global::CP.LogUtility.LogError("loadBaseModel is not found. {0}", baseModelBundleName);
				}
			}
			onError();
		}
	}
}
