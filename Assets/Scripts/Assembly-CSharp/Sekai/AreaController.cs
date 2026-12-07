using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Core.Rendering;
using Sekai.Rendering;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai
{
	public class AreaController : global::UnityEngine.MonoBehaviour
	{
		public delegate AreaObjectCharacter InstantiateCharacterMethod(int characterId, int costumeGroupId, AreaObjectCharacter.CharacterDirection initDirection);

		public enum WorldState
		{
			Normal,
			Pause
		}

		public enum ControlState
		{
			Normal,
			Cutscene,
			DoNothing
		}

		public enum CutsceneType
		{
			None,
			FocusCoupling,
			PutAreaItem,
			PutReturnAreaItem,
			FocusShop
		}

		public enum AreaChangeExecuteType
		{
			Foreground,
			Background
		}

		public enum AreaChangeStatus
		{
			None,
			Fadeing,
			FadeFinished,
			FadeAndAsyncLoad,
			DestoryArea,
			InstantiateArea,
			PostProcess
		}

		public const string BASE_CHARACTER_MODEL_NAME = "BaseModel";

		public const string BASE_CHARACTER_MODEL_V2_NAME = "BaseModelV2";

		public const string BASE_MOB_MODEL_NAME = "BaseModelMob";

		public const string BASE_CHARACTER_MODEL_ID = "base_model";

		public const string BASE_CHARACTER_MODEL_V2_ID = "v2_base_model";

		public const string BASE_MOB_MODEL_ID = "base_model_mob";

		private const float BASIC_FOCUS_TARGET_SIZE = 1.0254f;

		[global::UnityEngine.SerializeField]
		private AreaCamera areaCamera;

		[global::UnityEngine.SerializeField]
		private ColorFader coverFader;

		[global::UnityEngine.SerializeField]
		private AreaClock areaClock;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject areaCharacterPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform mobBackyard;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform areaIconHUDParent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject areaCoverPrefab;

		[global::UnityEngine.SerializeField]
		private MemoryEffectController memoryWorldEffectPrefab;

		private ControlState controlState;

		private CutsceneType cutsceneType;

		private AreaChangeExecuteType areaChangeExecType;

		private AreaChangeStatus areaChangeStatus;

		private AreaDataController areaDataController;

		private AreaFocusSelector areaFocusSelector;

		private global::UnityEngine.Camera uiScreenCamera;

		private float backupClockTimeScale = 1f;

		private AreaTransitioner transitioner;

		private MemoryEffectController memoryEffectController;

		private int backupAreaId;

		private int prevAreaId;

		private int nextAreaId;

		private int currentAreaId;

		private global::UnityEngine.GameObject currentAreaObjectRef;

		private global::UnityEngine.Vector3 nextAreaCameraPosition;

		private global::UnityEngine.MonoBehaviour coroutineExecutor;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaCacheData> areaCacheMap;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> characterCacheMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectCharacter> spawnCharacters;

		private AreaObjectWorldTree spawnTree;

		private AreaTalkBalloonController talkBalloonController;

		private TreeTalkBalloonController treeTalkBalloonController;

		private ActionSetController actionSetController;

		private AreaItemController areaItemController;

		private WorldTreeController worldTreeController;

		private AreaDecorationController areaDecorationController;

		

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> userAreaMap;

		private AreaViewType areaViewType;

		private global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData> walkPaths;

		private AreaMobEmitter areaMobEmitter;

		private AreaMobResourceContainer mobResourceContainer;

		private global::UnityEngine.RenderTexture screenRenderTexture;

		private global::UnityEngine.GameObject areaCover;

		private bool enableShop = true;

		private global::System.Collections.Generic.HashSet<string> loadMobNames = new global::System.Collections.Generic.HashSet<string>();

		private global::System.Collections.Generic.HashSet<string> destroyMobNames = new global::System.Collections.Generic.HashSet<string>();

		private AreaObjectCharacter selectCharacter;

		private global::System.Action onChangeAreaFinished;

		private UserActionSetResponse userActionSetResponse;

		private bool isActionSetFocus = true;

		private int balloonIndex;

		private global::System.Threading.CancellationTokenSource cts;

		public static global::System.Collections.Generic.Dictionary<global::Sekai.WorldTreeType, global::Sekai.AssetLoader> WorldTreeEffectLoaderCacheDic { get; set; }

		public AreaTransitioner AreaTransitioner => transitioner;

		public MemoryEffectController MemoryEffectController => memoryEffectController;

		public static long AreaServerTime { get; set; }

		public float AreaChangeSleepTime { get; set; } = 0.75f;

		public AreaCamera AreaCamera => areaCamera;

		public global::UnityEngine.Camera UIScreenCamera => uiScreenCamera;

		public global::UnityEngine.Transform AreaIconHUDParent => areaIconHUDParent;

		public int PrevAreaId => prevAreaId;

		public int NextAreaId => nextAreaId;

		public int CurrentAreaId => currentAreaId;

		public AreaViewType AreaViewType => areaViewType;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectCharacter> SpawnCharacters => spawnCharacters;

		public AreaObjectWorldTree SpawnTree
		{
			get
			{
				if (worldTreeController == null)
				{
					return null;
				}
				return worldTreeController.GetSpawnedTree();
			}
		}

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> CharacterCacheMap => characterCacheMap;

		public WorldState CurrentWorldState { get; set; }

		public global::System.Action OnAreaResourceLoadError { get; set; }

		public global::System.Action OnInstantiateArea { get; set; }

		public global::System.Action OnChangeAreaStart { get; set; }

		public bool IsChangingArea => areaChangeStatus != AreaChangeStatus.None;

		public AreaChangeStatus CurrentAreaChangeStatus
		{
			get
			{
				return areaChangeStatus;
			}
			private set
			{
				areaChangeStatus = value;
			}
		}

		public AreaDataController CurrentAreaDataContoller => areaDataController;

		public AreaTalkBalloonController TalkBalloonController => talkBalloonController;

		public TreeTalkBalloonController TreeTalkBalloonController => treeTalkBalloonController;

		public bool IsRenderArea
		{
			get
			{
				return areaCamera.ViewCamera.enabled;
			}
			set
			{
				areaCamera.ViewCamera.enabled = value;
				areaMobEmitter.Enabled = value;
				if (areaDataController != null)
				{
					areaDataController.gameObject.SetActive(value);
				}
			}
		}

		public global::UnityEngine.GameObject VRButtonObject { get; set; }

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> UserAreaMap => userAreaMap;

		public bool IsInstantiatedArea { get; private set; }

		private void Awake()
		{
			areaCacheMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaCacheData>();
			characterCacheMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData>();
			currentAreaObjectRef = null;
			spawnCharacters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectCharacter>();
			talkBalloonController = GetComponent<AreaTalkBalloonController>();
			treeTalkBalloonController = GetComponent<TreeTalkBalloonController>();
			actionSetController = GetComponent<ActionSetController>();
			areaItemController = GetComponent<AreaItemController>();
			worldTreeController = GetComponent<WorldTreeController>();
			areaDecorationController = GetComponent<AreaDecorationController>();
			if (areaDecorationController == null)
			{
				areaDecorationController = gameObject.AddComponent<AreaDecorationController>();
			}
			
			areaMobEmitter = new AreaMobEmitter();
			mobResourceContainer = new AreaMobResourceContainer();
			loadMobNames = new global::System.Collections.Generic.HashSet<string>();
			destroyMobNames = new global::System.Collections.Generic.HashSet<string>();
			areaFocusSelector = new AreaFocusSelector();
			WorldTreeEffectLoaderCacheDic = new global::System.Collections.Generic.Dictionary<global::Sekai.WorldTreeType, global::Sekai.AssetLoader>();
			global::Sekai.Core.Rendering.RenderConfig.ApplyURP((global::CP.LogFilterType)0);
		}

		public void BootInitialize(int bootAreaId, global::UnityEngine.MonoBehaviour coroutineExecutor)
		{
			AreaServerTime = TimeUtility.GetCurrentTimestamp();
			IsInstantiatedArea = false;
			this.coroutineExecutor = coroutineExecutor;
			actionSetController.Init(this, areaClock, InstantiateCharacter);
			areaItemController.Initialized(coroutineExecutor);
			worldTreeController.Initialized(coroutineExecutor);
			areaDecorationController.Initialized(coroutineExecutor);
			mobResourceContainer.Initialize(mobBackyard, areaCharacterPrefab);
			global::UnityEngine.GameObject prefab = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Area/Prefabs/AreaTransitioner");
			global::UnityEngine.GameObject layerObject = ScreenManager.Instance.GetLayerObject(DisplayLayerType.Layer_BG);
			transitioner = global::CP.GameObjectUtility.Instantiate<AreaTransitioner>(prefab, layerObject.transform);
			memoryEffectController = global::CP.GameObjectUtility.Instantiate<MemoryEffectController>(memoryWorldEffectPrefab.gameObject, layerObject.transform);
			nextAreaId = bootAreaId;
			currentAreaId = bootAreaId;
			prevAreaId = 99999;
			InitClock();
			CurrentWorldState = WorldState.Normal;
			areaChangeStatus = AreaChangeStatus.None;
		}

		public global::System.Collections.IEnumerator BootPostProcess()
		{
			float t = 0f;
			while (true)
			{
				if (ScreenManager.Instance.IsContentSizeFixed)
				{
					float x = ScreenManager.Instance.ContentSize.x;
					float y = ScreenManager.Instance.ContentSize.y;
					int width;
					if (x == float.PositiveInfinity)
					{
						width = int.MinValue;
					}
					else
					{
						float num = x;
						width = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
					}
					int height;
					if (y == float.PositiveInfinity)
					{
						height = int.MinValue;
					}
					else
					{
						float num2 = y;
						height = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
					}
					screenRenderTexture = new global::UnityEngine.RenderTexture(width, height, 1, global::UnityEngine.RenderTextureFormat.ARGBHalf);
					break;
				}
				float num3 = t;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				t = num3 + deltaTime;
				if (num3 + deltaTime >= 5f)
				{
					break;
				}
				yield return null;
			}
		}

		public async void SetupBootArea(AreaTimeType areaTImeType)
		{
			int num = await areaFocusSelector.GetBootArea(userAreaMap, areaTImeType);
			if (num >= 1)
			{
				nextAreaId = num;
				currentAreaId = num;
			}
		}

		public void InitComponent()
		{
			uiScreenCamera = ScreenManager.Instance.RenderCamera;
			AreaCamera areaCamera = this.areaCamera;
			talkBalloonController.Init(coroutineExecutor, spawnCharacters, areaClock: areaClock, uiCamera: uiScreenCamera, areaCamera: areaCamera.ViewCamera);
			AreaCamera areaCamera2 = this.areaCamera;
			treeTalkBalloonController.Init(coroutineExecutor, spawnTree, uiCamera: uiScreenCamera, areaCamera: areaCamera2.ViewCamera);
			coverFader.FindFadeTarget();
		}

		public void InitComponentPostProcess()
		{
		}

		private void InitClock()
		{
			int num = UnityEngine.Random.Range(0, 20);
			this.areaClock.Init(num * 3600, TimeEventHourly);
			AreaClock areaClock = this.areaClock;
			areaClock.StartClock(0f);
			areaClock.AddTimeEvent(10, 0, TimeEvent10_00_0);
			this.areaClock.AddTimeEvent(15, 0, TimeEvent15_00_0);
		}

		private void TimeEvent10_00_0(int mapClockHour, int mapClockMinute)
		{
		}

		private void TimeEvent15_00_0(int mapClockHour, int mapClockMinute)
		{
		}

		private void TimeEventHourly()
		{
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteHomeRefreshAPI(global::System.Action<global::Sekai.APICore<global::Sekai.UserHomeRefreshRequest, global::Sekai.UserHomeRefreshResponse>> onFinish)
		{
			global::System.Collections.Generic.List<global::Sekai.RefreshableType> homeAPIRefreshableTypes = HomeUtility.GetHomeAPIRefreshableTypes();
			homeAPIRefreshableTypes.Add(RefreshableType.lottery_action_set);
			APICore<UserHomeRefreshRequest, UserHomeRefreshResponse> aPICore = await HomeUtility.GetUserHomeRefreshRequestAsync(homeAPIRefreshableTypes);
			onFinish?.Invoke(aPICore);
			OnFinishHomeRefreshAPI(aPICore);
		}

		public APICoreParam RefreshActionSet(global::System.Action<bool> onFinish, APICoreParam.AfterErrorDetectionType errorDetectionType, APICoreParam.AfterInterruptionType errorAfter)
		{
			
		 return default; }

		private void OnFinishHomeRefreshAPI(APICore<UserHomeRefreshRequest, UserHomeRefreshResponse> apiCore)
		{
			if (apiCore.Result.State == APIState.SuccessComplete)
			{
				UserAreaList userAreaList = new UserAreaList();
				userAreaList.userAreas = apiCore.Response.updatedResources.userAreas;
				BootSetupUserAreaList(userAreaList);
			}
			else
			{
				CreateAreaResponseData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaList);
				PauseWorld();
			}
		}

		public void BootSetupUserAreaList(UserAreaList areaList)
		{
			if (CurrentWorldState == WorldState.Pause)
			{
				AreaClock areaClock = this.areaClock;
				CurrentWorldState = WorldState.Normal;
				areaClock.StartClock(backupClockTimeScale);
			}
			CreateAreaResponseData(areaList);
		}

		public UserArea GetUserArea(int areaId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> dictionary = userAreaMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(areaId))
				{
					return null;
				}
				return userAreaMap[areaId];
			}
			return null;
		}

		public void RefreshAreaResponseData()
		{
			CreateAreaResponseData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaList);
		}

		public void CreateAreaResponseData(UserAreaList areaList)
		{
			userAreaMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea>();
			if (areaList != null)
			{
				UserArea[] userAreas = areaList.userAreas;
				if (userAreas == null)
				{
					areaItemController.CreatePutAreaItemDictionary(userAreaMap);
					return;
				}
				if (userAreas.Length < 1)
				{
					areaItemController.CreatePutAreaItemDictionary(userAreaMap);
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserArea userArea = userAreas[(nint)num];
					userAreaMap.Add(userArea.areaId, userArea);
					if (num2 + 1 >= userAreas.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				areaItemController.CreatePutAreaItemDictionary(userAreaMap);
			}
			else
			{
				areaItemController.CreatePutAreaItemDictionary(userAreaMap);
			}
		}

		public static T GetResourceCache<T>(global::System.Collections.Generic.Dictionary<int, T> map, int id) where T : IMapResourceCacheData, new()
		{
			if (map.ContainsKey(id))
			{
				return map[id];
			}
			T val = new T();
			val.Init(id);
			map.Add(id, val);
			return val;
		}

		public static global::UnityEngine.GameObject GetTreeEffectLoadedAsset(WorldTreeType treeType, string fileName, TreeState state)
		{
			if (WorldTreeEffectLoaderCacheDic.TryGetValue(treeType, out var value))
			{
				string text = fileName + "_" + state;
				return value.LoadResource<global::UnityEngine.GameObject>(text);
			}
			global::CP.LogUtility.LogError("WorldTreeEffectLoaderCacheのロードに失敗しています");
			return null;
		}

		public static T GetResourceCache<T>(global::System.Collections.Generic.Dictionary<string, T> map, string id) where T : IMapResourceCacheData, new()
		{
			if (map.ContainsKey(id))
			{
				return map[id];
			}
			T val = new T();
			val.Init(id);
			map.Add(id, val);
			return val;
		}

		public static void DestroyResourceCache<T>(global::System.Collections.Generic.Dictionary<int, T> map, int id) where T : IMapResourceCacheData
		{
			if (map.ContainsKey(id))
			{
				T val = map[id];
				bool flag = map.Remove(id);
				val.Destroy();
			}
		}

		private global::System.Collections.IEnumerator LoadBaseModel(global::System.Action onError, string assetBundleName, string cacheModelName)
		{
			AreaController areaController = this;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.GetCacheGameObject(cacheModelName) != null)
			{
				yield break;
			}
			CharacterCacheData resourceCache = GetResourceCache(areaController.characterCacheMap, assetBundleName);
			if (resourceCache.LoadBundle() && resourceCache.LoadResource())
			{
				global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(areaController.areaCharacterPrefab, areaController.transform);
				gameObject.name = cacheModelName;
				AreaObjectCharacter component = gameObject.GetComponent<AreaObjectCharacter>();
				if (!(component == null))
				{
					component.ViewObjectParent = areaController.transform;
					global::UnityEngine.GameObject gameObject2 = component.BuildSpineModel(resourceCache);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.AddCacheGameObject(cacheModelName, gameObject2, duplicateModel: true);
					resourceCache.UnloadTexture();
					resourceCache.UnloadAnimation();
					resourceCache.UnloadBundle();
					areaController.characterCacheMap.Remove(assetBundleName);
					UnityEngine.Object.Destroy(gameObject2);
					UnityEngine.Object.Destroy(gameObject);
					yield break;
				}
				global::CP.LogUtility.LogError("loadBaseModel is not found. {0}", assetBundleName);
			}
			onError();
		}

		private global::System.Collections.IEnumerator LoadMobModel(int areaId, global::System.Action onError)
		{
			AreaCacheData resourceCache = GetResourceCache(areaCacheMap, areaId);
			if (resourceCache == null || resourceCache.AreaPrefab == null)
			{
				yield break;
			}
			AreaDataController component = resourceCache.AreaPrefab.GetComponent<AreaDataController>();
			if (component == null)
			{
				yield break;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo> apperMobs = component.GetApperMobs();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (apperMobs != null && apperMobs.Count >= 1)
			{
				foreach (PanoramaAreaWalkPathData.ApperMobInfo value in apperMobs.Values)
				{
					MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D((value.character2dId != 0) ? value.character2dId : 33);
					if (masterCharacter2D != null)
					{
						if (masterCharacter2D.characterType != "mob")
						{
							masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(33);
						}
						list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume2d(masterCharacter2D.id, time: AreaServerTime, groupId: (value.costume2dGroupId == 0) ? 1 : value.costume2dGroupId).spineAssetbundleName);
					}
				}
			}
			destroyMobNames.Clear();
			foreach (string loadMobName in loadMobNames)
			{
				if (!list.Contains(loadMobName))
				{
					destroyMobNames.Add(loadMobName);
				}
			}
			foreach (string destroyMobName in destroyMobNames)
			{
				loadMobNames.Remove(destroyMobName);
			}
			global::System.Collections.Generic.List<string>.Enumerator enumerator4 = list.GetEnumerator();
			try
			{
				while (enumerator4.MoveNext())
				{
					string mobname = ((global::System.Collections.Generic.List<string>.Enumerator)enumerator4).Current;
					CharacterCacheData mobResource = GetResourceCache(characterCacheMap, mobname);
					global::UnityEngine.MonoBehaviour monoBehaviour = coroutineExecutor;
					yield return monoBehaviour.StartCoroutine(mobResource.LoadBundleAsync(monoBehaviour, () =>
					{
						onError();
					}));
					if (mobResource.LoadResource())
					{
						if (!loadMobNames.Contains(mobname))
						{
							loadMobNames.Add(mobname);
						}
						continue;
					}
					onError();
					yield break;
				}
			}
			finally
			{
				enumerator4.Dispose();
			}
		}

		private global::System.Collections.IEnumerator LoadActionSetAndCharacters(global::System.Action onError)
		{
			AreaController areaController = this;
			ActionSetController actionSetController = areaController.actionSetController;
			global::System.Collections.Generic.HashSet<string> hashSet = areaController.destroyMobNames;
			global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> dictionary = areaController.characterCacheMap;
			yield return areaController.coroutineExecutor.StartCoroutine(actionSetController.LoadActionSetAndCharacters(onError, dictionary, hashSet));
		}

		private global::System.Collections.IEnumerator LoadActionSetAndCharactersAsync(global::System.Action onError)
		{
			AreaController areaController = this;
			ActionSetController actionSetController = areaController.actionSetController;
			global::System.Collections.Generic.HashSet<string> hashSet = areaController.destroyMobNames;
			global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> dictionary = areaController.characterCacheMap;
			yield return areaController.coroutineExecutor.StartCoroutine(actionSetController.LoadActionSetAndCharactersAsync(onError, dictionary, hashSet));
		}

		private global::System.Collections.IEnumerator LoadAreaItemAsync(int areaId, global::System.Action onError)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> dictionary = userAreaMap;
			if (dictionary == null || !dictionary.ContainsKey(areaId))
			{
				yield break;
			}
			UserAreaItem[] areaItems = userAreaMap[areaId].areaItems;
			if (areaItems == null)
			{
				yield break;
			}
			global::UnityEngine.GameObject areaPrefab = GetResourceCache(areaCacheMap, areaId)?.AreaPrefab;
			int i = 0;
			int num = 0;
			while (true)
			{
				if (num >= areaItems.Length)
				{
					yield return null;
					yield break;
				}
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem> masterAreaItemMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItemMap();
				MasterAreaItem masterAreaItem;
				if (masterAreaItemMap == null)
				{
					masterAreaItem = null;
				}
				else
				{
					masterAreaItemMap.TryGetValue(areaItems[i].areaItemId, out var value);
					masterAreaItem = value;
				}
				bool flag = areaPrefab != null;
				if (masterAreaItem == null || !flag || AreaDataController.ExistsAreaItemSpawnObject(areaPrefab, masterAreaItem.spawnPoint))
				{
					if (this is null)
					{
						break;
					}
					UserAreaItem userAreaItem = areaItems[i];
					AreaItemController areaItemController = this.areaItemController;
					int areaItemId = userAreaItem.areaItemId;
					yield return coroutineExecutor.StartCoroutine(areaItemController.LoadAreaItemOneAsync(areaItemId, onError));
				}
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
			throw new global::System.NullReferenceException();
		}

		private global::System.Collections.IEnumerator LoadWorldTreeAsync(int areaId, global::System.Action onError)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> dictionary = userAreaMap;
			if (dictionary == null || !dictionary.ContainsKey(areaId))
			{
				yield break;
			}
			MasterAreaSpiritWorldTree[] masterAreaSpiritWorldTreesInArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaSpiritWorldTreesInArea(areaId);
			if (masterAreaSpiritWorldTreesInArea == null)
			{
				yield break;
			}
			MasterAreaSpiritWorldTree showTargetTree = null;
			foreach (MasterAreaSpiritWorldTree item in masterAreaSpiritWorldTreesInArea.OrderByDescending((MasterAreaSpiritWorldTree x) => x.seq))
			{
				if (!ReleaseConditionUtility.IsClearOrReleasedByDate(item.releaseConditionId1) && !ReleaseConditionUtility.IsClearOrReleasedByDate(item.releaseConditionId2))
				{
					continue;
				}
				showTargetTree = item;
				break;
			}
			MasterAreaSpiritWorldTree masterAreaSpiritWorldTree = showTargetTree;
			if (masterAreaSpiritWorldTree != null)
			{
				WorldTreeController worldTreeController = this.worldTreeController;
				int id = masterAreaSpiritWorldTree.id;
				yield return coroutineExecutor.StartCoroutine(worldTreeController.LoadWorldTreeOneAsync(id, onError));
				MasterAreaSpiritWorldTree masterAreaSpiritWorldTree2 = showTargetTree;
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
				LoadWorldTreeEffect(masterAreaSpiritWorldTree2.TreeType);
				yield return null;
			}
		}

		private void LoadWorldTreeEffect(WorldTreeType treeType)
		{
			if (!WorldTreeEffectLoaderCacheDic.ContainsKey(treeType))
			{
				AssetBundleLoader value = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(AssetBundleNames.GetWorldTreeEffectAssetBundleName(treeType));
				WorldTreeEffectLoaderCacheDic.Add(treeType, value);
			}
		}

		private global::System.Collections.IEnumerator LoadAreaDecorationAsync(int areaId, global::System.Action onError)
		{
			global::Sekai.ApiData.MasterAreaDecoration[] decorations = this.areaDecorationController.CaptureLoadTargetDecorations(areaId);
			global::Sekai.ApiData.MasterAreaDecoration[] array = decorations;
			if (array == null)
			{
				yield break;
			}
			int i = 0;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= array.Length)
				{
					yield return null;
					yield break;
				}
				if (this is null)
				{
					break;
				}
				global::Sekai.ApiData.MasterAreaDecoration masterAreaDecoration = array[(nint)num2];
				AreaDecorationController areaDecorationController = this.areaDecorationController;
				int id = masterAreaDecoration.id;
				yield return coroutineExecutor.StartCoroutine(areaDecorationController.LoadAreaDecorationOneAsync(id, onError));
				int num3 = i;
				array = decorations;
				i = num3 + 1;
				num = num3 + 1;
				num2 = (uint)(num3 + 1);
			}
			throw new global::System.NullReferenceException();
		}

		private void PrepareAreaLoadState(int areaId)
		{
			AreaUtility.CaptureAreaEvolvedSnapshot(areaId, currentAreaId);
			areaDecorationController.InvalidateReleasedDecorations();
		}

		public global::System.Collections.IEnumerator LoadAreaAssets(int areaId, global::System.Action onError, AreaTimeType areaTimeType)
		{
			PrepareAreaLoadState(areaId);
			AreaCacheData resourceCache = GetResourceCache(areaCacheMap, areaId);
			if (resourceCache.LoadBundle() && resourceCache.LoadResource())
			{
				SetupActionSetPlans(areaId, areaTimeType);
				if (areaTimeType == AreaTimeType.Memory)
				{
					yield return coroutineExecutor.StartCoroutine(LoadBaseModel(onError, "base_model", "BaseModel"));
				}
				yield return coroutineExecutor.StartCoroutine(LoadBaseModel(onError, "v2_base_model", "BaseModelV2"));
				yield return coroutineExecutor.StartCoroutine(LoadBaseModel(onError, "base_model_mob", "BaseModelMob"));
				yield return coroutineExecutor.StartCoroutine(LoadMobModel(areaId, onError));
				yield return coroutineExecutor.StartCoroutine(LoadActionSetAndCharacters(onError));
				yield return coroutineExecutor.StartCoroutine(LoadAreaItemAsync(areaId, onError));
				yield return coroutineExecutor.StartCoroutine(LoadWorldTreeAsync(areaId, onError));
				yield return coroutineExecutor.StartCoroutine(LoadAreaDecorationAsync(areaId, onError));
			}
			else
			{
				onError();
			}
		}

		public global::System.Collections.IEnumerator LoadAreaAssetsAync(int areaId, global::System.Action onError, AreaTimeType areaTimeType)
		{
			PrepareAreaLoadState(areaId);
			AreaCacheData cache = GetResourceCache(areaCacheMap, areaId);
			global::UnityEngine.MonoBehaviour monoBehaviour = coroutineExecutor;
			yield return monoBehaviour.StartCoroutine(cache.LoadBundleAsync(monoBehaviour, () =>
			{
				onError();
			}));
			global::UnityEngine.MonoBehaviour monoBehaviour2 = coroutineExecutor;
			yield return monoBehaviour2.StartCoroutine(cache.LoadResourceAsync(monoBehaviour2, () =>
			{
				onError();
			}));
			SetupActionSetPlans(areaId, areaTimeType);
			if (areaTimeType == AreaTimeType.Memory)
			{
				global::System.Action onError2 = onError;
				yield return coroutineExecutor.StartCoroutine(LoadBaseModel(onError2, "base_model", "BaseModel"));
			}
			global::System.Action onError3 = onError;
			yield return coroutineExecutor.StartCoroutine(LoadBaseModel(onError3, "v2_base_model", "BaseModelV2"));
			global::System.Action onError4 = onError;
			yield return coroutineExecutor.StartCoroutine(LoadBaseModel(onError4, "base_model_mob", "BaseModelMob"));
			global::System.Action onError5 = onError;
			yield return coroutineExecutor.StartCoroutine(LoadMobModel(areaId, onError5));
			global::System.Action onError6 = onError;
			yield return coroutineExecutor.StartCoroutine(LoadActionSetAndCharactersAsync(onError6));
			global::System.Action onError7 = onError;
			yield return coroutineExecutor.StartCoroutine(LoadAreaItemAsync(areaId, onError7));
			global::System.Action onError8 = onError;
			yield return coroutineExecutor.StartCoroutine(LoadWorldTreeAsync(areaId, onError8));
			global::System.Action onError9 = onError;
			yield return coroutineExecutor.StartCoroutine(LoadAreaDecorationAsync(areaId, onError9));
		}

		public void SetupActionSetPlans(int areaId, AreaTimeType areaTimeType)
		{
			actionSetController.CleanPlans();
			if (userAreaMap.ContainsKey(areaId))
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> dictionary = userAreaMap;
				actionSetController.AddPlans(dictionary[areaId].actionSets, areaId, areaTimeType);
			}
		}

		public void InstantiateArea(int areaId, global::UnityEngine.Vector3 cameraPosition, AreaTimeType areaTimeType)
		{
			AreaUtility.PruneAreaEvolvedSnapshot(areaId);
			AreaCacheData resourceCache = GetResourceCache(areaCacheMap, areaId);
			if (!(resourceCache.AreaPrefab == null))
			{
				global::Sekai.Rendering.AreaPostProcessRenderPass.Param.Reset();
				global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(resourceCache.AreaPrefab, transform);
				gameObject.name = resourceCache.AreaPrefab.name;
				currentAreaObjectRef = gameObject;
				this.areaDataController = gameObject.GetComponent<AreaDataController>();
				if (this.areaDataController == null)
				{
					global::CP.LogUtility.LogError($"AreaDataController is null area:{areaId}");
					return;
				}
				this.areaDataController.Setup(this);
				
				this.areaDataController.OnClickCharacter = OnClickCharacter;
				this.areaDataController.OnClickWorldTree = OnClickWorldTree;
				this.areaDataController.OnChangeArea = OnChangeArea;
				walkPaths = this.areaDataController.WalkPathDataList;
				SeupAreaChangeIcons(areaTimeType);
				areaItemController.Instantiate(areaId: areaId, userAreaMap: userAreaMap, areaDataController: this.areaDataController);
				worldTreeController.Instantiate(areaId: areaId, userAreaMap: userAreaMap, areaDataController: this.areaDataController);
				areaDecorationController.Instantiate(areaId, this.areaDataController);
				AreaObjectCharacter.SetupEnvironment(this.areaDataController.AreaViewType);
				spawnCharacters.Clear();
				AreaClock areaClock = this.areaClock;
				actionSetController.PlayPlan(areaId, areaClock.Hour, areaClock.Minute, ActionSetController.ActionSetPlanPlayMode.Reproduction);
				using (global::System.Collections.Generic.HashSet<string>.Enumerator enumerator = loadMobNames.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CharacterCacheData mobResource = GetResourceCache(characterCacheMap, enumerator.Current);
						mobResourceContainer.AddPool(AreaMobResourceContainer.MobType.Common, this.areaDataController, mobResource, this.areaClock, 3);
					}
				}
				areaMobEmitter.Initialize(mobResourceContainer);
				areaMobEmitter.OnEmit = OnEmitMob;
				AreaDataController areaDataController = this.areaDataController;
				areaMobEmitter.Setup(walkPaths, areaClock: this.areaClock, backyardParent: mobBackyard, viewObjParent: areaDataController.ViewAreaObjectsParent, dynamicObjParent: areaDataController.DynamicObjectParent, areaDataController: areaDataController);
				AreaDataController areaDataController2 = this.areaDataController;
				AreaCamera areaCamera = this.areaCamera;
				global::UnityEngine.Vector2 scrollMax = areaDataController2.ScrollMax;
				global::UnityEngine.Vector2 scrollMin = areaDataController2.ScrollMin;
				global::UnityEngine.Vector2 defaultCameraPosition = areaDataController2.DefaultCameraPosition;
				float x = defaultCameraPosition.x;
				float y = defaultCameraPosition.y;
				areaCamera.Setup(areaDataController2.AreaViewType, new global::UnityEngine.Vector3
				{
					x = x,
					y = y
				}, scrollMin, scrollMax);
				AreaDataController areaDataController3 = this.areaDataController;
				this.areaCamera.AddGestureHandlers(areaDataController3.CameraGestureHandlers);
				float x2 = global::UnityEngine.Vector3.zero.x;
				float y2 = global::UnityEngine.Vector3.zero.y;
				float z = global::UnityEngine.Vector3.zero.z;
				if (!((cameraPosition.z - z) * (cameraPosition.z - z) + ((cameraPosition.x - x2) * (cameraPosition.x - x2) + (cameraPosition.y - y2) * (cameraPosition.y - y2)) < 9.9999994E-11f))
				{
					this.areaCamera.SetPosition(cameraPosition);
				}
				IsInstantiatedArea = true;
				global::System.GC.Collect();
				global::CP.SystemUtility.SafeCallback(OnInstantiateArea);
				AreaInCameraFocus(areaTimeType);
				if (CurrentWorldState != WorldState.Normal)
				{
					AreaClock areaClock2 = this.areaClock;
					CurrentWorldState = WorldState.Normal;
					areaClock2.StartClock(backupClockTimeScale);
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"AreaCacheData prefab is null area:{areaId}");
			}
		}

		private void SeupAreaChangeIcons(AreaTimeType areaTimeType)
		{
			AreaIconAreaChange[] areaChangeIcons = areaDataController.GetAreaChangeIcons();
			if (areaChangeIcons == null)
			{
				return;
			}
			int num = areaChangeIcons.Length;
			if (num == 0 || num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			try
			{
				while (true)
				{
					AreaIconAreaChange areaIconAreaChange = areaChangeIcons[(nint)num2];
					if (!AreaUtility.CanExistArea(areaIconAreaChange.NextAreaId, areaTimeType))
					{
						areaIconAreaChange.Enabled = false;
					}
					if (num3 + 1 >= areaChangeIcons.Length)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnEmitMob(AreaMobEmitter.EmitElement element)
		{
		}

		private void AreaInCameraFocus(AreaTimeType areaTimeType)
		{
			AreaCamera areaCamera = this.areaCamera;
			controlState = ControlState.Normal;
			areaCamera.SetSizeWithAdjust(1.2f);
			if (isActionSetFocus)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Transform> forcusCandidate = areaFocusSelector.GetForcusCandidate(actionSetController, areaTimeType);
				if (forcusCandidate != null)
				{
					global::UnityEngine.Vector3 position = forcusCandidate[UnityEngine.Random.Range(0, forcusCandidate.Count)].position;
					controlState = ControlState.Cutscene;
					global::Cysharp.Threading.Tasks.UniTask uniTask = ScreenManager.Instance.SetUIBlurCaptureMode(UIBlurLayerManager.Mode.Always);
					this.areaCamera.FocusTarget(onFinish: OnFinishAreaInCameraFocus, worldPosition: new global::UnityEngine.Vector3
					{
						x = position.x,
						y = position.y + 0.25f,
						z = position.z
					}, pinch: 1.0254f, delay: 0.5f, duration: 1.5f);
				}
			}
		}

		public int ChooseActionSetAreaRandom(bool existCurrentAreaStay)
		{
			if (areaFocusSelector.ExitsActionSet(userAreaMap, currentAreaId, true) && existCurrentAreaStay)
			{
				return currentAreaId;
			}
			return areaFocusSelector.ChooseActionSetAreaRandom(userAreaMap);
		}

		public void AreaInCameraFocusShop(int shopId, global::System.Action onFinishFocus)
		{
			this.areaCamera.ForceStopFocus();
			AreaCamera areaCamera = this.areaCamera;
			controlState = ControlState.Normal;
			areaCamera.SetSizeWithAdjust(1.2f);
			global::UnityEngine.Transform forcusShop = areaFocusSelector.GetForcusShop(actionSetController, shopId);
			if (forcusShop != null)
			{
				global::UnityEngine.Vector3 position = forcusShop.position;
				controlState = ControlState.Cutscene;
				this.areaCamera.FocusTarget(onFinish: () =>
				{
					AreaController areaController = this;
					AreaCamera areaCamera2 = areaController.areaCamera;
					areaController.controlState = ControlState.Normal;
					areaCamera2.FreeScroll();
					onFinishFocus?.Invoke();
				}, worldPosition: new global::UnityEngine.Vector3
				{
					x = position.x,
					y = position.y + 0.25f,
					z = position.z
				}, pinch: 1.0254f, delay: 0.5f, duration: 1.5f);
			}
			else
			{
				global::DG.Tweening.DOVirtual.DelayedCall(1.5f, () =>
				{
					AreaController areaController = this;
					AreaCamera areaCamera2 = areaController.areaCamera;
					areaController.controlState = ControlState.Normal;
					areaCamera2.FreeScroll();
					onFinishFocus?.Invoke();
				});
			}
		}

		private void OnFinishAreaInCameraFocus()
		{
			global::Cysharp.Threading.Tasks.UniTask uniTask = ScreenManager.Instance.SetUIBlurCaptureMode(UIBlurLayerManager.Mode.OnShot);
			AreaCamera areaCamera = this.areaCamera;
			controlState = ControlState.Normal;
			areaCamera.FreeScroll();
		}

		public AreaObjectCharacter InstantiateCharacter(int character2dId, int costumeGroupId, AreaObjectCharacter.CharacterDirection initDirection)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			
			MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(character2dId);
			global::Sekai.ApiData.MasterCostume2d masterCostume2d = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume2d(character2dId, (costumeGroupId == 0) ? 1 : costumeGroupId, AreaServerTime);
			AreaObjectCharacter areaObjectCharacter;
			if (masterCostume2d != null)
			{
				string text = masterCostume2d.spineAssetbundleName;
				bool flag2 = CharacterUtility.IsEnabledFlipDisplay(new Character2DModel(masterCharacter2D));
				if (initDirection == AreaObjectCharacter.CharacterDirection.Right && !flag2)
				{
					text += "_r";
				}
				CharacterCacheData resourceCache = GetResourceCache(characterCacheMap, text);
				{
					global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(areaCharacterPrefab, areaDataController.DynamicObjectParent);
					string text2 = areaCharacterPrefab.name;
					int num = character2dId;
					gameObject.name = text2 + num;
					float realtimeSinceStartup2 = global::UnityEngine.Time.realtimeSinceStartup;
					float realtimeSinceStartup3 = global::UnityEngine.Time.realtimeSinceStartup;
					areaObjectCharacter = gameObject.GetComponent<AreaObjectCharacter>();
					if (areaObjectCharacter == null)
					{
						object[] array = new object[1];
						object obj = num;
						if (obj != null)
						{
							array[0] = obj;
							global::CP.LogUtility.LogError("AreaObjectCharacter is not found. charaId={0}", array);
							areaObjectCharacter = null;
						}
						else
						{
							array[0] = obj;
							global::CP.LogUtility.LogError("AreaObjectCharacter is not found. charaId={0}", array);
							areaObjectCharacter = null;
						}
					}
					else
					{
						
						{
							areaObjectCharacter = null;
							return areaObjectCharacter;
						}
						float realtimeSinceStartup4 = global::UnityEngine.Time.realtimeSinceStartup;
						if (spawnCharacters.ContainsKey(num))
						{
							object[] array2 = new object[1];
							object obj2 = num;
							if (obj2 != null)
							{
								array2[0] = obj2;
								global::CP.LogUtility.LogError("Conflict characterId {0}", array2);
							}
							else
							{
								array2[0] = obj2;
								global::CP.LogUtility.LogError("Conflict characterId {0}", array2);
							}
						}
						else
						{
							spawnCharacters.Add(num, areaObjectCharacter);
						}
					}
				}
			}
			else
			{
				object[] array = new object[2] { character2dId, null };
				object obj3 = ((costumeGroupId == 0) ? 1 : costumeGroupId);
				if (obj3 != null)
				{
					array[1] = obj3;
					global::CP.LogUtility.LogError("costume2D is null. character2dId:{0} costumeGroupId={1}", array);
					areaObjectCharacter = null;
				}
				else
				{
					array[1] = obj3;
					global::CP.LogUtility.LogError("costume2D is null. character2dId:{0} costumeGroupId={1}", array);
					areaObjectCharacter = null;
				}
			}
			return areaObjectCharacter;
		}

		public void OpenShop(global::UnityEngine.Vector3 worldPosition, int shopId)
		{
			if (!enableShop)
			{
				return;
			}
			MasterShop masterShop = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShop(shopId);
			if (masterShop != null)
			{
				if (AreaUtility.IsShopReleased(masterShop))
				{
					global::UnityEngine.Vector3 position = areaCamera.ViewCamera.WorldToScreenPoint(worldPosition);
					global::UnityEngine.Vector3 spawnPosition = ScreenManager.Instance.GetUICamera().ScreenToWorldPoint(position);
					switch (masterShop.shopType)
					{
					case "area_item":
					{
						ScreenManager.Instance.PushUIScreen(MenuScreenType.AreaShop);
						
						
						
						
						break;
					}
					case "music":
						ScreenManager.Instance.PushUIScreen(MenuScreenType.MusicShop);
						
						break;
					case "live_costume":
					{
						ScreenManager.Instance.PushUIScreen(MenuScreenType.CostumeShopCharacterSelect);
						
						break;
					}
					case "music_vocal":
						ScreenManager.Instance.PushUIScreen(MenuScreenType.AnotherVocalShop);
						
						break;
					case "stamp":
						ScreenManager.Instance.PushUIScreen(MenuScreenType.StampShop);
						
						break;
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Not found ShopMaster:" + (int)shopId);
			}
		}

		

		public void OnClickWorldTree(IAreaObject treeObj)
		{
			IAreaObjectWorldTree areaObjectWorldTree = treeObj as IAreaObjectWorldTree;
			MasterAreaSpiritWorldTreeReactionLottery randomLottery = WorldTreeUtility.GetRandomLottery(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaSpiritWorldTree(areaObjectWorldTree.WorldTreeId));
			ShowTreeBalloon(areaObjectWorldTree, randomLottery);
			if (randomLottery.assetbundleName != "none")
			{
				worldTreeController.PlayTreeEffect(randomLottery.assetbundleName, TreeState.sway);
			}
			if (randomLottery.cueName != "none")
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(randomLottery.cueName);
			}
		}

		public void ShowTreeBalloon(IAreaObjectWorldTree tree, MasterAreaSpiritWorldTreeReactionLottery lottery)
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = cts;
			if (cancellationTokenSource != null && !cancellationTokenSource.IsCancellationRequested)
			{
				cts.Cancel();
				cts.Dispose();
			}
			cts = new global::System.Threading.CancellationTokenSource();
			PlayTreeTalkBalloon(tree, lottery, cts.Token).AsTask().ContinueWith((global::System.Threading.Tasks.Task t) =>
			{
				if (cts.Token.IsCancellationRequested)
				{
					treeTalkBalloonController.HidePause();
				}
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayTreeTalkBalloon(IAreaObjectWorldTree tree, MasterAreaSpiritWorldTreeReactionLottery lottery, global::System.Threading.CancellationToken token)
		{
			treeTalkBalloonController.Show(tree.Transform, tree.TalkBalloonOffset, lottery.flavorText);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			treeTalkBalloonController.HidePause();
		}

		public void OnClickCharacter(AreaObjectCharacter character)
		{
			selectCharacter = character;
			selectCharacter.Select();
			ActionSetDetailPlayer currentActionSetDetailPlayer = character.CurrentActionSetDetailPlayer;
			if (currentActionSetDetailPlayer == null)
			{
				return;
			}
			ActionSetDetail detail = currentActionSetDetailPlayer.Detail;
			if (detail.Reaction == ActionSetDetail.ReactionType.Shop)
			{
				bool flag = int.TryParse(detail.ReactionTypeBelongId, out var result);
				global::UnityEngine.Vector3 position = character.transform.position;
				global::UnityEngine.Vector3 position2 = character.transform.position;
				global::UnityEngine.Vector3 position3 = character.transform.position;
				OpenShop(new global::UnityEngine.Vector3
				{
					x = position.x,
					y = position2.y + 0.2f,
					z = position3.z
				}, result);
				return;
			}
			userActionSetResponse = null;
			ScreenManager.Instance.AddScreen(MenuScreenType.Scenario);
			
			
			MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(character.CurrentActionSetDetailPlayer.ActionSetId);
			ActionSetDetailPlayer currentActionSetDetailPlayer2 = character.CurrentActionSetDetailPlayer;
			
			ScreenManager.Instance.BackKeyChecker.EnableQuit = false;
			
			
			
			ScreenManager.Instance.FadeOutLayer(DisplayLayerType.Layer_UI, 0f, 0.2f);
			FadeOutCharacters();
			areaDataController.HideIconObjects();
			talkBalloonController.HidePause();
			treeTalkBalloonController.HidePause();
			ScreenLayerHeader layerComponent2 = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent2 != null)
			{
				layerComponent2.HideScreen();
			}
			bool flag2 = PauseWorld();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_AREA_TOUCH");
			ActionSetDetailPlayer currentActionSetDetailPlayer3 = character.CurrentActionSetDetailPlayer;
			if (actionSetController.GetReadScenarioStatus(currentActionSetDetailPlayer3.ActionSetId) == "unread")
			{
				if (layerComponent2 != null)
				{
					layerComponent2.AutoUpdateRankEnabled = false;
				}
				
				
			}
		}

		private void FadeOutCharacters(float duration = 0.125f, float delay = 0.125f)
		{
			foreach (AreaObjectCharacter value in spawnCharacters.Values)
			{
				value.ViewFadeOutAll(duration, delay);
			}
			talkBalloonController.HidePause(duration);
			treeTalkBalloonController.HidePause(duration);
		}

		private void FadeInCharacters(float duration = 0.125f, float delay = 0.125f)
		{
			foreach (AreaObjectCharacter value in spawnCharacters.Values)
			{
				value.ViewFadeInAll(duration, delay);
			}
			talkBalloonController.ShowResume(duration);
		}

		public static APIErrorHandleActionAssign ErrorHandledAreaTalkAPI(global::CP.UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
		{
			if (httpInfo.ResultInfo.StatusCode == 409)
			{
				return new APIErrorHandleActionAssign(string.Empty, APICoreParam.AfterErrorDetectionType.Through, APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}

		private void OnFinishedPutUserActionSetAPI(APICore<EmptyRequest, UserActionSetResponse> apiCore)
		{
			if (apiCore.CurrentState == APIState.SuccessComplete)
			{
				userActionSetResponse = apiCore.Response;
			}
			else
			{
				userActionSetResponse = null;
			}
		}

		private void OnFinishStartAreaTalk()
		{
			ScreenManager.Instance.FadeInLayer(DisplayLayerType.Layer_UI, 0f, 0.2f);
			if (selectCharacter != null && userActionSetResponse != null)
			{
				selectCharacter.ReleaseSelect();
				AreaObjectCharacter areaObjectCharacter = selectCharacter;
				try
				{
					ActionSetDetailPlayer currentActionSetDetailPlayer = areaObjectCharacter.CurrentActionSetDetailPlayer;
					if (currentActionSetDetailPlayer != null)
					{
						actionSetController.AlreadyReadScenario(currentActionSetDetailPlayer.ActionSetId);
						areaObjectCharacter = selectCharacter;
					}
					global::UnityEngine.Vector3 position = areaObjectCharacter.transform.position;
					global::UnityEngine.Vector3 position2 = areaCamera.ViewCamera.WorldToScreenPoint(new global::UnityEngine.Vector3
					{
						x = position.x,
						y = position.y + 0.2f,
						z = position.z
					});
					global::UnityEngine.Vector3 expStartPosition = uiScreenCamera.ScreenToWorldPoint(position2);
					MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(selectCharacter.CurrentActionSetDetailPlayer.ActionSetId);
					ScreenManager.Instance.AddScreen(MenuScreenType.AreaExpAnimation);
					
					
					
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			FadeInCharacters();
			areaDataController.ShowIconObjects();
			talkBalloonController.ShowResume();
			if (CurrentWorldState != WorldState.Normal)
			{
				AreaClock areaClock = this.areaClock;
				CurrentWorldState = WorldState.Normal;
				areaClock.StartClock(backupClockTimeScale);
			}
		}

		private void OnFinishedAreaTalk()
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.ShowScreen();
			}
			
			ScreenManager.Instance.BackKeyChecker.EnableQuit = true;
		}

		private void OnChangeArea(IAreaObjectAreaChange areaChangeObj)
		{
			if (areaChangeStatus == AreaChangeStatus.None)
			{
				ScreenManager.Instance.DisableTapScreen(this);
				areaChangeStatus = AreaChangeStatus.Fadeing;
				int num = areaChangeObj.NextAreaId;
				AreaCamera areaCamera = this.areaCamera;
				nextAreaId = num;
				global::UnityEngine.Vector3 position = areaCamera.ViewCamera.WorldToScreenPoint(areaChangeObj.WorldPosition);
				global::UnityEngine.Vector3 position2 = uiScreenCamera.ScreenToWorldPoint(position);
				global::UnityEngine.Vector3 uiLocalPosition = transitioner.transform.InverseTransformPoint(position2);
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				global::UnityEngine.Coroutine coroutine = coroutineExecutor.StartCoroutine(StartAreaChangeTransition(GetAreaChangeTransition(), OnFinishedAreaChangeFadeOut, uiLocalPosition));
				global::UnityEngine.Coroutine coroutine2 = coroutineExecutor.StartCoroutine(ChangeAreaProcess(nextAreaId, areaChangeObj.NextAreaCameraPosition, changeBGM: true, (AreaTimeType)applicationLocalSettings.LastAreaTimeType));
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_AREA_TRANSITION");
			}
		}

		public void ChangeArea(AreaTransitioner.TransitionType transitionType, int areaId, global::UnityEngine.Vector3 wipePosition, bool changeBGM, AreaTimeType areaTimeType, global::System.Action callback = null, bool forceReloadResource = false, bool isActionSetFocus = true)
		{
			onChangeAreaFinished = callback;
			this.isActionSetFocus = isActionSetFocus;
			if (forceReloadResource)
			{
				DestroyResourceCache(areaCacheMap, areaId);
			}
			ScreenManager.Instance.DisableTapScreen(this);
			nextAreaId = areaId;
			areaChangeStatus = AreaChangeStatus.Fadeing;
			global::UnityEngine.Coroutine coroutine = coroutineExecutor.StartCoroutine(StartAreaChangeTransition(transitionType, OnFinishedAreaChangeFadeOut, wipePosition));
			bool flag = transitionType.Equals(AreaTransitioner.TransitionType.Immediately);
			global::UnityEngine.Coroutine coroutine2 = coroutineExecutor.StartCoroutine(ChangeAreaProcess(nextAreaId, global::UnityEngine.Vector3.zero, changeBGM, areaTimeType, flag, !flag));
		}

		public void RefreshArea(global::System.Action callback = null, AreaTransitioner.TransitionType transitionType = AreaTransitioner.TransitionType.TextureWipe)
		{
			this.areaCamera.BackupPosition();
			onChangeAreaFinished = () =>
			{
				this.areaCamera.RestorePosition();
				global::CP.SystemUtility.SafeCallback(callback);
			};
			ScreenManager.Instance.DisableTapScreen(this);
			int num = currentAreaId;
			areaChangeStatus = AreaChangeStatus.Fadeing;
			global::UnityEngine.MonoBehaviour monoBehaviour = coroutineExecutor;
			nextAreaId = num;
			global::UnityEngine.Coroutine coroutine = monoBehaviour.StartCoroutine(StartAreaChangeTransition(transitionType, OnFinishedAreaChangeFadeOut, global::UnityEngine.Vector3.zero));
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			AreaCamera areaCamera = this.areaCamera;
			int areaId = nextAreaId;
			global::UnityEngine.Vector3 position = areaCamera.Position;
			int lastAreaTimeType = applicationLocalSettings.LastAreaTimeType;
			coroutineExecutor.StartCoroutine(ChangeAreaProcess(areaId, position, changeBGM: false, (AreaTimeType)lastAreaTimeType));
		}

		public void SetInvalidAreaId()
		{
			currentAreaId = 0;
		}

		public void RefreshMemoryEffect()
		{
			memoryEffectController.Hide();
			memoryEffectController.UpdateEffect();
		}

		public void RefreshMemoryEffect(AreaTimeType areaTimeType)
		{
			memoryEffectController.UpdateEffect(areaTimeType);
		}

		public void SetAreaMobEmitter(AreaMobEmitter areaMobEmitter)
		{
			this.areaMobEmitter = areaMobEmitter;
		}

		public void HideMemoryEffect()
		{
			memoryEffectController.Hide();
		}

		private void OnFinishedAreaChangeFadeOut()
		{
			areaChangeStatus = AreaChangeStatus.FadeFinished;
		}

		private global::System.Collections.IEnumerator StartAreaChangeTransition(AreaTransitioner.TransitionType transitionType, global::System.Action onFinished, global::UnityEngine.Vector3 uiLocalPosition)
		{
			AreaController areaController = this;
			if ((uint)transitionType <= 6u)
			{
				switch (transitionType)
				{
				case AreaTransitioner.TransitionType.LoadAsset:
					areaController.TransitionWithLoadAsset(uiLocalPosition, onFinished);
					break;
				case AreaTransitioner.TransitionType.Immediately:
					onFinished?.Invoke();
					break;
				case AreaTransitioner.TransitionType.TextureZoom:
					areaController.StartCoroutine(areaController.TransitionTextureZoom(uiLocalPosition, onFinished));
					break;
				default:
					areaController.transitioner.FadeOut(transitionType, uiLocalPosition, onFinished);
					break;
				}
			}
			yield break;
		}

		private void TransitionWithLoadAsset(global::UnityEngine.Vector3 uiLocalPosition, global::System.Action onFinished)
		{
			global::UnityEngine.GameObject transitionObj = global::CP.GameObjectUtility.Instantiate(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.GameObject>(AssetBundleNames.GetOutOfRingAreaTransitionAnimationBundleName(nextAreaId), "effect_area_in"), transform);
			transitioner.FadeOut(AreaTransitioner.TransitionType.NoPlayMarkSekai, uiLocalPosition, () =>
			{
				global::CP.GameObjectUtility.Destroy(transitionObj);
				onFinished?.Invoke();
			});
			transitioner.SetTexture(screenRenderTexture);
		}

		private global::System.Collections.IEnumerator TransitionTextureZoom(global::UnityEngine.Vector3 uiLocalPosition, global::System.Action onFinished)
		{
			global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData cameraData = areaCamera.ViewCamera.GetUniversalAdditionalCameraData();
			cameraData.renderType = global::UnityEngine.Rendering.Universal.CameraRenderType.Base;
			areaCamera.ViewCamera.targetTexture = screenRenderTexture;
			yield return new global::UnityEngine.WaitForEndOfFrame();
			cameraData.renderType = global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay;
			transitioner.FadeOut(AreaTransitioner.TransitionType.TextureZoom, uiLocalPosition, onFinished);
			transitioner.SetTexture(screenRenderTexture);
		}

		private AreaTransitioner.TransitionType GetAreaChangeTransition()
		{
			MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(currentAreaId);
			MasterArea masterArea2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(nextAreaId);
			if (masterArea != null && masterArea2 != null)
			{
				switch (masterArea.ViewType)
				{
				default:
					return AreaTransitioner.TransitionType.TextureWipe;
				case AreaViewType.side_view:
					if ((uint)masterArea2.ViewType >= 2u)
					{
						return AreaTransitioner.TransitionType.TextureWipe;
					}
					return AreaTransitioner.TransitionType.TextureZoom;
				case AreaViewType.quarter_view:
				{
					AreaViewType viewType = masterArea2.ViewType;
					return AreaTransitioner.TransitionType.TextureWipe;
				}
				}
			}
			object[] array = new object[2] { currentAreaId, null };
			object obj = nextAreaId;
			if (obj != null)
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("エリアマスタが取得できない：{0} to {1}", array);
				return AreaTransitioner.TransitionType.TextureWipe;
			}
			array[1] = obj;
			global::CP.LogUtility.LogError("エリアマスタが取得できない：{0} to {1}", array);
			return AreaTransitioner.TransitionType.TextureWipe;
		}

		private global::System.Collections.IEnumerator ChangeAreaProcess(int areaId, global::UnityEngine.Vector3 cameraPosition, bool changeBGM, AreaTimeType areaTimeType, bool isFirst = false, bool enableFadeIn = true)
		{
			areaDataController.DeactiveIconObjects(typeof(AreaIconAreaChange));
			global::CP.SystemUtility.SafeCallback(OnChangeAreaStart);
			float startTime = global::UnityEngine.Time.realtimeSinceStartup;
			global::System.Action onError = OnAreaResourceLoadError;
			yield return coroutineExecutor.StartCoroutine(LoadAreaAssetsAync(areaId, onError, areaTimeType));
			while (areaChangeStatus != AreaChangeStatus.FadeFinished)
			{
				yield return null;
			}
			areaCamera.ViewCamera.targetTexture = null;
			areaChangeStatus = AreaChangeStatus.FadeAndAsyncLoad;
			PauseWorld();
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float num = startTime;
			float num2 = AreaChangeSleepTime;
			if (realtimeSinceStartup - num <= num2 && !isFirst)
			{
				yield return coroutineExecutor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(num2 - (realtimeSinceStartup - num)));
			}
			ActionSetController actionSetController = this.actionSetController;
			AreaChangeSleepTime = 0.75f;
			areaChangeStatus = AreaChangeStatus.DestoryArea;
			actionSetController.DestroyCurrentPlayer();
			areaMobEmitter.RecallAll();
			AreaCacheData resourceCache = GetResourceCache(areaCacheMap, currentAreaId);
			if (resourceCache != null && resourceCache.AreaPrefab != null)
			{
				int num3 = nextAreaId;
				if (currentAreaId != num3)
				{
					if (areaDataController != null)
					{
						areaDataController.Unload();
					}
					resourceCache.Destroy();
					areaCacheMap.Remove(currentAreaId);
				}
			}
			if (currentAreaObjectRef != null)
			{
				UnityEngine.Object.Destroy(currentAreaObjectRef);
				currentAreaObjectRef = null;
			}
			if (areaIconHUDParent != null)
			{
				global::CP.GameObjectUtility.DestroyInTransform(areaIconHUDParent);
			}
			int areaId2 = nextAreaId;
			int num4 = currentAreaId;
			areaChangeStatus = AreaChangeStatus.InstantiateArea;
			prevAreaId = num4;
			currentAreaId = areaId2;
			InstantiateArea(areaId2, cameraPosition, areaTimeType);
			areaChangeStatus = AreaChangeStatus.PostProcess;
			if (changeBGM)
			{
				try
				{
					OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.Area);
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			if (enableFadeIn)
			{
				AreaTransitioner areaTransitioner = transitioner;
				areaTransitioner.FadeIn(areaTransitioner.CurrentTransitionType, global::UnityEngine.Vector3.zero, () =>
				{
					ScreenManager.Instance.EnableTapScreen(this);
					global::System.Action action2 = onChangeAreaFinished;
					areaChangeStatus = AreaChangeStatus.None;
					global::CP.SystemUtility.SafeCallback(action2);
				});
			}
			else
			{
				ScreenManager.Instance.EnableTapScreen(this);
				global::System.Action action = onChangeAreaFinished;
				areaChangeStatus = AreaChangeStatus.None;
				global::CP.SystemUtility.SafeCallback(action);
			}
		}

		private bool ExistsAreaItemPutObject(MasterAreaItem master)
		{
			if (master != null)
			{
				if (areaDataController == null)
				{
					return false;
				}
				return areaDataController.GetAreaItemSpawnObject(master.spawnPoint) != null;
			}
			return false;
		}

		private void OnStartAreaItemPutAnimation(MasterAreaItem master)
		{
			if (ExistsAreaItemPutObject(master))
			{
				AreaObjectAreaItem areaItemSpawnObject = areaDataController.GetAreaItemSpawnObject(master.spawnPoint);
				AreaItemController areaItemController = this.areaItemController;
				enableShop = false;
				areaItemController.PutAreaItem = master;
				areaCamera.BackupPosition();
				global::UnityEngine.Vector3 worldPosition = areaItemSpawnObject.WorldPosition;
				global::UnityEngine.Vector3 worldPosition2 = areaItemSpawnObject.WorldPosition;
				global::UnityEngine.Vector3 worldPosition3 = areaItemSpawnObject.WorldPosition;
				areaCamera.FocusTarget(onFinish: OnFinishAreaItemPutFocus, worldPosition: new global::UnityEngine.Vector3
				{
					x = worldPosition.x,
					y = worldPosition2.y + 0.3f,
					z = worldPosition3.z
				}, pinch: 0.8f, delay: 0.2f, duration: 1.5f);
				ScreenManager.Instance.DisableTapScreen(this);
				foreach (AreaObjectCharacter value in spawnCharacters.Values)
				{
					value.IsDenyClick = true;
				}
				AreaItemController areaItemController2 = this.areaItemController;
				global::System.Action onError = OnAreaResourceLoadError;
				int id = master.id;
				global::UnityEngine.Coroutine coroutine = coroutineExecutor.StartCoroutine(areaItemController2.LoadAreaItemOneAsync(id, onError));
			}
			else
			{
				
				
			}
		}

		private void OnFinishAreaItemPutFocus()
		{
			MasterAreaItem putAreaItem = this.areaItemController.PutAreaItem;
			AreaObjectAreaItem areaItemSpawnObject = areaDataController.GetAreaItemSpawnObject(putAreaItem.spawnPoint);
			AreaItemController areaItemController = this.areaItemController;
			MasterAreaItem putAreaItem2 = areaItemController.PutAreaItem;
			coroutineExecutor.StartCoroutine(areaItemController.PlaySpawnAnimation(areaItemSpawnObject, putAreaItem2.id, OnFinishedPutAnimation));
		}

		private void OnFinishedPutAnimation()
		{
			areaCamera.FocusBackup(0f, 1.5f, () =>
			{
				AreaCamera areaCamera = this.areaCamera;
				enableShop = true;
				areaCamera.FreeScroll();
				
				ScreenManager.Instance.EnableTapScreen(this);
				foreach (AreaObjectCharacter value in spawnCharacters.Values)
				{
					if (value is null)
					{
						throw new global::System.NullReferenceException();
					}
					value.IsDenyClick = false;
				}
			});
		}

		public void StartWorld()
		{
			gameObject.SetActive(value: true);
			AreaClock areaClock = this.areaClock;
			CurrentWorldState = WorldState.Normal;
			areaClock.StartClock(1f);
		}

		public void SetActive(bool isActive)
		{
			if (isActive)
			{
				gameObject.SetActive(value: true);
				if (CurrentWorldState != WorldState.Normal)
				{
					AreaClock areaClock = this.areaClock;
					CurrentWorldState = WorldState.Normal;
					areaClock.StartClock(backupClockTimeScale);
				}
			}
			else
			{
				Sleep();
				gameObject.SetActive(value: false);
			}
		}

		public void SetAreaDataController(AreaDataController areaDataController)
		{
			this.areaDataController = areaDataController;
		}

		public void ShowAreaCover(string sortingLayerName = "AreaIcon")
		{
			if (areaCover == null)
			{
				areaCover = global::CP.GameObjectUtility.Instantiate(areaCoverPrefab, areaCamera.transform);
			}
			areaCover.GetComponent<global::UnityEngine.SpriteRenderer>().sortingLayerName = sortingLayerName;
		}

		public void HideAreaCover()
		{
			if (areaCover != null)
			{
				UnityEngine.Object.Destroy(areaCover);
				areaCover = null;
			}
		}

		public void ShowAreaCoverForTutorial(string sortingLayerName = "AreaIcon")
		{
			ShowAreaCover(sortingLayerName);
			areaIconHUDParent.gameObject.SetActive(value: false);
		}

		private void Sleep()
		{
			StopBalloon();
			worldTreeController.DestroyOneShotEffect();
			foreach (AreaObjectCharacter value in spawnCharacters.Values)
			{
				value.ForceColorFadeComplete();
			}
			bool flag = PauseWorld();
		}

		public void StopBalloon()
		{
			if (talkBalloonController != null)
			{
				talkBalloonController.Stop();
			}
			if (treeTalkBalloonController != null)
			{
				treeTalkBalloonController.Stop();
			}
		}

		private void WakeUp()
		{
			if (CurrentWorldState != WorldState.Normal)
			{
				AreaClock areaClock = this.areaClock;
				CurrentWorldState = WorldState.Normal;
				areaClock.StartClock(backupClockTimeScale);
			}
		}

		public void SleepCharacters(float duration, float delay)
		{
			FadeOutCharacters(duration, delay);
			areaMobEmitter.FadeOutAllMob(duration, delay);
			foreach (AreaObjectCharacter value in spawnCharacters.Values)
			{
				value.PauseAnimation();
			}
			areaMobEmitter.PauseAllMob();
		}

		public void WakeUpCharacters(float duration, float delay)
		{
			FadeInCharacters(duration, delay);
			areaMobEmitter.FadeInAllMob(duration, delay);
			foreach (AreaObjectCharacter value in spawnCharacters.Values)
			{
				value.ResumeAnimation();
			}
			areaMobEmitter.ResumeAllMob();
		}

		public bool PauseWorld()
		{
			WorldState worldState = CurrentWorldState;
			if (worldState != WorldState.Pause)
			{
				WorldTreeController worldTreeController = this.worldTreeController;
				CurrentWorldState = WorldState.Pause;
				worldTreeController.DestroyOneShotEffect();
				AreaClock areaClock = this.areaClock;
				backupClockTimeScale = areaClock.TimeScale;
				areaClock.StartClock(0f);
			}
			return worldState != WorldState.Pause;
		}

		public bool ResumeWorld()
		{
			WorldState worldState = CurrentWorldState;
			if (worldState != WorldState.Normal)
			{
				AreaClock areaClock = this.areaClock;
				CurrentWorldState = WorldState.Normal;
				areaClock.StartClock(backupClockTimeScale);
			}
			return worldState != WorldState.Normal;
		}

		public void ShowCover(float delay, float duration)
		{
			coverFader.gameObject.SetActive(value: true);
			bool flag = coverFader.FindFadeTarget();
			coverFader.Play(ColorUtility.BLACK_ALPHA_HALF, delay, duration);
		}

		public void HideCover(float delay, float duration)
		{
			if (coverFader.gameObject.activeSelf)
			{
				global::UnityEngine.Color currentColor = coverFader.CurrentColor;
				ColorFader colorFader = coverFader;
				if (currentColor.a > 0f)
				{
					colorFader.Play(ColorUtility.BLACK_ALPHA_0, delay, duration, OnCoverOFFCompleted);
				}
				else
				{
					colorFader.gameObject.SetActive(value: false);
				}
			}
		}

		private void OnCoverOFFCompleted()
		{
			coverFader.gameObject.SetActive(value: false);
		}

		private void ResetCover()
		{
			if (coverFader.gameObject.activeSelf)
			{
				coverFader.Set(ColorUtility.BLACK_ALPHA_0);
				coverFader.gameObject.SetActive(value: false);
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.Home))
			{
				if (pauseStatus)
				{
					PauseWorld();
				}
				else if (CurrentWorldState != WorldState.Normal)
				{
					AreaClock areaClock = this.areaClock;
					CurrentWorldState = WorldState.Normal;
					areaClock.StartClock(backupClockTimeScale);
				}
			}
		}

		public void UnloadAll()
		{
			if (areaDataController != null)
			{
				areaDataController.Unload();
			}
			actionSetController.UnloadAll();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaCacheData> dictionary = areaCacheMap;
			if (dictionary != null)
			{
				foreach (AreaCacheData value in dictionary.Values)
				{
					value.Destroy();
				}
				areaCacheMap.Clear();
				areaCacheMap = null;
			}
			global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> dictionary2 = characterCacheMap;
			if (dictionary2 != null)
			{
				foreach (CharacterCacheData value2 in dictionary2.Values)
				{
					value2.Destroy();
				}
				characterCacheMap.Clear();
				characterCacheMap = null;
			}
			areaItemController.Unload();
			areaDecorationController.Unload();
			UnloadSpineModel();
			if (currentAreaObjectRef != null)
			{
				UnityEngine.Object.Destroy(currentAreaObjectRef);
			}
		}

		private void UnloadSpawnCharacters()
		{
			foreach (AreaObjectCharacter value in spawnCharacters.Values)
			{
				value.Unload();
			}
			spawnCharacters.Clear();
		}

		private void UnloadSpineModel()
		{
			UnloadSpawnCharacters();
			mobResourceContainer.DestroyPoolAll();
		}

		private void Update()
		{
			if (CurrentWorldState != WorldState.Pause && areaChangeStatus == AreaChangeStatus.None)
			{
				areaMobEmitter.UpdateParam();
			}
		}

		public void TutorialProcessMusicShopSelet()
		{
			HideCover(0f, 0f);
			ShowAreaCoverForTutorial();
			foreach (AreaObjectCharacter value in spawnCharacters.Values)
			{
				ActionSetDetail detail = value.CurrentActionSetDetailPlayer.Detail;
				if (detail.Reaction == ActionSetDetail.ReactionType.Shop && detail.ReactionTypeBelongId == 2.ToString())
				{
					value.TutorialHighlight();
				}
				else
				{
					value.TutorialLowlight();
				}
			}
			areaCamera.ScreenCollider.enabled = false;
			string[] array = new string[2] { "cash_view", "fence_view" };
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					AreaDataController areaDataController = this.areaDataController;
					if (areaDataController is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.GameObject viewObject = areaDataController.GetViewObject(array[(nint)num3]);
					if (!(viewObject == null))
					{
						global::CP.GameObjectUtility.ExecuteProcessRecursion(viewObject.transform, (global::UnityEngine.SpriteRenderer x) =>
						{
							x.sortingLayerName = "AreaHighlight";
							x.color = new global::UnityEngine.Color
							{
								r = 0.5f,
								g = 0.5f,
								b = 0.5f,
								a = 1f
							};
						});
					}
					num = array.Length;
					if (num4 + 1 >= num)
					{
						break;
					}
					num2 = num4 + 1;
					num3 = (uint)(num4 + 1);
					num4++;
				}
				
			}
			else
			{
				
			}
		}

		public void TutorialProcessMusicAreaTalk()
		{
			HideCover(0f, 0f);
			ShowAreaCoverForTutorial();
			foreach (AreaObjectCharacter value in spawnCharacters.Values)
			{
				if (value.CurrentActionSetDetailPlayer.Detail.Reaction == ActionSetDetail.ReactionType.Scenario)
				{
					value.TutorialHighlight();
				}
				else
				{
					value.TutorialLowlight();
				}
			}
			areaCamera.ScreenCollider.enabled = false;
			areaCamera.EnabledInputEvent = false;
			
			
		}

		private void OnDestroy()
		{
			if (screenRenderTexture == null)
			{
				return;
			}
			screenRenderTexture.Release();
			screenRenderTexture = null;
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.WorldTreeType, global::Sekai.AssetLoader> item in WorldTreeEffectLoaderCacheDic)
			{
				item.Value.Unload();
			}
			WorldTreeEffectLoaderCacheDic.Clear();
		}
	}
}
