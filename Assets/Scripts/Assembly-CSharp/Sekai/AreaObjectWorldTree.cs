using System;
using CP;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class AreaObjectWorldTree : AreaObjectDynamic, IAreaObjectWorldTree, IAreaObject
	{
		public enum PositionType
		{
			Grid,
			Direct
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject debugPrefab;

		[global::UnityEngine.SerializeField]
		private PositionType positionType;

		[global::UnityEngine.SerializeField]
		protected bool adjustPosition;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Vector2Int buildCellPosition;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Vector2Int objectGridSize = new global::UnityEngine.Vector2Int(1, 1);

		[global::UnityEngine.SerializeField]
		protected int orderOffset;

		[global::UnityEngine.SerializeField]
		private bool debugInstance;

		private AreaObjectWorldTreeView _viewController;

		private MasterAreaSpiritWorldTree _masterWorldTree;

		private global::UnityEngine.Transform _instantiateParent;

		private global::UnityEngine.GameObject _particleObject;

		private global::UnityEngine.Transform _spineParent;

		public global::UnityEngine.Vector3 WorldPosition => transform.position;

		public ColorFader ColorFader => _viewController.ColorFader;

		public override global::UnityEngine.Vector2 Size => global::UnityEngine.Vector2.zero;

		public int WorldTreeId => _masterWorldTree.id;

		public global::UnityEngine.Vector2 TalkBalloonOffset => _viewController.TalkBalloonOffset;

		public override global::System.Action<global::Sekai.IAreaObject> OnClick
		{
			get
			{
				return onClick;
			}
			set
			{
				onClick = value;
			}
		}

		public override AreaObjectRoleType RoleType => AreaObjectRoleType.WorldTree;

		public bool IsPut => _viewController != null;

		public MasterAreaSpiritWorldTree Master => _masterWorldTree;

		public global::UnityEngine.Transform InstantiateParent
		{
			get
			{
				if (_instantiateParent == null)
				{
					_instantiateParent = GetComponentInParent<AreaDataController>().ViewAreaObjectsParent;
				}
				return _instantiateParent;
			}
		}

		public global::UnityEngine.Transform Transform => transform;

		protected override void Awake()
		{
		}

		private void AwakeProcess()
		{
			base.Awake();
		}

		protected unsafe override void Start()
		{
			((delegate*<Sekai.AreaObjectBase, void>)typeof(Sekai.AreaObjectBase).GetMethod("Start", (global::System.Reflection.BindingFlags)60, null, new global::System.Type[] { }, null).MethodHandle.GetFunctionPointer())(this);
		}

		public void DeleteObject()
		{
			if (IsPut)
			{
				UnityEngine.Object.Destroy(_viewController.gameObject);
				_viewController = null;
				_masterWorldTree = null;
			}
		}

		public void DeleteObjectImmediate()
		{
			if (IsPut)
			{
				UnityEngine.Object.DestroyImmediate(_viewController.gameObject);
				_viewController = null;
				_masterWorldTree = null;
			}
		}

		public void CreateDebugInstance()
		{
			if (_viewController == null)
			{
				AreaDataController componentInParent = GetComponentInParent<AreaDataController>();
				componentInParent.SetupHierarchy();
				_instantiateParent = componentInParent.ViewAreaObjectsParent;
				InstantiatResource(null);
			}
			if (_viewController != null)
			{
				AdjustPosition();
			}
		}

		public void InstantiateObject(WorldTreeCacheData worldTreeCache)
		{
			base.Awake();
			_masterWorldTree = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaSpiritWorldTree(worldTreeCache.WorldTreeId);
			InstantiatResource(worldTreeCache);
		}

		protected override void OnClickObject()
		{
			base.OnClickObject();
			_viewController.PlayAnimation(TreeState.sway, isLoop: false);
		}

		public void PlaySpawnAnimation()
		{
		}

		public void RemoveSpawnAnimation()
		{
		}

		public void UpdateMasterAreaItem(MasterAreaSpiritWorldTree masterAreaSpiritWorldTree)
		{
			_masterWorldTree = masterAreaSpiritWorldTree;
		}

		private void UpdateDrawOrder()
		{
			AreaGridData areaGridData = gridData;
			global::UnityEngine.Vector2Int vector2Int = objectGridSize;
			int drawOrder = GetDrawOrder(cellSize: areaGridData.CellSize, orderInLayerOffset: orderOffset, objectGridSize: new global::UnityEngine.Vector2
			{
				x = vector2Int.x,
				y = vector2Int.y
			});
			_viewController.SetDrawOrder(drawOrder);
		}

		private void InstantiatResource(WorldTreeCacheData worldTreeCache)
		{
			global::UnityEngine.GameObject itemPrefab = worldTreeCache.ItemPrefab;
			if (itemPrefab == null)
			{
				global::UnityEngine.Debug.LogError("prefab is null:");
				return;
			}
			_viewController = global::CP.GameObjectUtility.Instantiate(itemPrefab, InstantiateParent, "Tree" + _masterWorldTree.id).GetComponent<AreaObjectWorldTreeView>();
			MasterAreaSpiritWorldTree masterWorldTree = _masterWorldTree;
			_viewController.Initialize(worldTreeCache.WorldTreeId, masterWorldTree.TreeType);
			AdjustPosition();
			viewObjectTransform = _viewController.transform;
			UpdateViewObjectPosition();
			_spineParent = _viewController.transform.Find("parent");
			if (_masterWorldTree.TreeType != WorldTreeType.bud)
			{
				RegisterTapEvent(_spineParent);
			}
		}

		public void PlayAnimation(TreeState state, bool isLoop = false)
		{
			if (!(_viewController == null))
			{
				_viewController.PlayAnimation(state, isLoop);
			}
		}

		public void PauseAnimation()
		{
			if (!(_viewController == null))
			{
				_viewController.PauseAnimation();
			}
		}

		public void PlayEffect(string assetBundleName, TreeState state)
		{
			_viewController.PlayTreeEffect(assetBundleName, state);
		}

		public void PlayEffect(TreeState state)
		{
			_viewController.PlayTreeEffect(state);
		}

		public void DestroyOneShotEffect()
		{
			_viewController.DestroyOneShotEffect();
		}

		public void ResumeAnimation(float timeScale = 1f)
		{
			if (!(_viewController == null))
			{
				_viewController.ResumuAnimation(timeScale);
			}
		}

		public void Visible(bool isVisible)
		{
			if (!(_viewController == null))
			{
				AreaObjectWorldTreeView viewController = _viewController;
				if (isVisible)
				{
					viewController.ResumuAnimation();
				}
				else
				{
					viewController.PauseAnimation();
				}
				_viewController.gameObject.SetActive(isVisible);
			}
		}

		public void AdjustPosition(bool isViewToCell = false)
		{
			if (_viewController == null)
			{
				return;
			}
			AreaDataController componentInParent = GetComponentInParent<AreaDataController>();
			if (componentInParent == null || componentInParent.GridData == null)
			{
				return;
			}
			GridData = componentInParent.GridData;
			AreaViewType areaViewType = componentInParent.AreaViewType;
			AreaGridData areaGridData = gridData;
			viewType = areaViewType;
			if (!(areaGridData == null))
			{
				if (_viewController != null)
				{
					ViewToCalcPosition();
					UpdateCellPosition();
					UpdateViewPosition();
					global::UnityEngine.Transform transform = _viewController.transform;
					global::UnityEngine.Vector3 position = base.transform.position;
					global::UnityEngine.Vector3 position2 = base.transform.position;
					transform.position = new global::UnityEngine.Vector3
					{
						x = position.x,
						y = position2.y
					};
					global::UnityEngine.Transform transform2 = _viewController.transform;
					global::UnityEngine.Vector3 localPosition = _viewController.transform.localPosition;
					global::UnityEngine.Vector3 localPosition2 = _viewController.transform.localPosition;
					transform2.localPosition = new global::UnityEngine.Vector3
					{
						x = localPosition.x,
						y = localPosition2.y
					};
				}
				UpdateDrawOrder();
			}
		}

		private void UpdateDrawOrderForEditor()
		{
			AreaDataController componentInParent = GetComponentInParent<AreaDataController>();
			if (!(componentInParent == null) && !(componentInParent.GridData == null))
			{
				gridData = componentInParent.GridData;
				AreaViewType areaViewType = componentInParent.AreaViewType;
				AreaGridData areaGridData = gridData;
				viewType = areaViewType;
				if (!(areaGridData == null))
				{
					UpdateDrawOrder();
				}
			}
		}

		private new void Update()
		{
		}
	}
}
