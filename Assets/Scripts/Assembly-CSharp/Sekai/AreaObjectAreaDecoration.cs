using System;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class AreaObjectAreaDecoration : AreaObjectBase, IAreaObjectAreaDecoration, IAreaObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject debugPrefab;

		[global::UnityEngine.SerializeField]
		private AreaObjectAreaItem.PositionType positionType;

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

		private AreaObjectAreaDecorationView viewController;

		private global::Sekai.ApiData.MasterAreaDecoration masterDecoration;

		private global::UnityEngine.Transform instantiateParent;

		public global::UnityEngine.Vector3 WorldPosition => transform.position;

		public ColorFader ColorFader => viewController?.ColorFader;

		public override global::UnityEngine.Vector2 Size => global::UnityEngine.Vector2.zero;

		public int DecorationId => masterDecoration?.id ?? 0;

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

		public override AreaObjectRoleType RoleType => AreaObjectRoleType.AreaDecoration;

		public bool IsPut => viewController != null;

		public global::UnityEngine.Transform InstantiateParent
		{
			get
			{
				if (instantiateParent == null)
				{
					instantiateParent = GetComponentInParent<AreaDataController>().ViewAreaObjectsParent;
				}
				return instantiateParent;
			}
		}

		protected override void Awake()
		{
		}

		private void AwakeProcess()
		{
			base.Awake();
		}

		protected override void Start()
		{
		}

		public void DeleteObject()
		{
			if (IsPut)
			{
				UnityEngine.Object.Destroy(viewController.gameObject);
				viewController = null;
				masterDecoration = null;
				viewObjectTransform = null;
			}
		}

		public void InstantiateObject(AreaDecorationCacheData cacheData)
		{
			base.Awake();
			masterDecoration = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaDecoration(cacheData.DecorationId);
			if (masterDecoration != null)
			{
				InstantiateResource(cacheData);
				return;
			}
			object[] array = new object[1];
			object obj = cacheData.DecorationId;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("[AreaObjectAreaDecoration] MasterAreaDecoration not found: decorationId={0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("[AreaObjectAreaDecoration] MasterAreaDecoration not found: decorationId={0}", array);
			}
		}

		private void UpdateDrawOrder()
		{
			if (!(viewController == null))
			{
				AreaGridData areaGridData = gridData;
				AreaObjectAreaDecorationView areaObjectAreaDecorationView = viewController;
				if (areaObjectAreaDecorationView is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector2Int vector2Int = objectGridSize;
				areaObjectAreaDecorationView.SetDrawOrder(GetDrawOrder(cellSize: areaGridData.CellSize, orderInLayerOffset: orderOffset, objectGridSize: new global::UnityEngine.Vector2
				{
					x = vector2Int.x,
					y = vector2Int.y
				}));
			}
		}

		private void InstantiateResource(AreaDecorationCacheData cacheData)
		{
			global::UnityEngine.GameObject decorationPrefab = cacheData.DecorationPrefab;
			if (decorationPrefab == null)
			{
				object[] array = new object[2];
				global::Sekai.ApiData.MasterAreaDecoration masterAreaDecoration = masterDecoration;
				int? num;
				if (masterAreaDecoration != null)
				{
					int id = masterAreaDecoration.id;
					num = null;
					num = id;
				}
				else
				{
					num = null;
				}
				array[0] = num;
				string text = base.gameObject.name;
				if (text != null)
				{
					array[1] = text;
					global::CP.LogUtility.LogError("[AreaObjectAreaDecoration] AreaDecoration prefab is null: decorationId={0}, spawnPoint={1}", array);
				}
				else
				{
					array[1] = text;
					global::CP.LogUtility.LogError("[AreaObjectAreaDecoration] AreaDecoration prefab is null: decorationId={0}, spawnPoint={1}", array);
				}
				return;
			}
			global::UnityEngine.Transform parent = InstantiateParent;
			global::Sekai.ApiData.MasterAreaDecoration masterAreaDecoration2 = masterDecoration;
			int? num2;
			if (masterAreaDecoration2 == null)
			{
				num2 = null;
			}
			else
			{
				int id2 = masterAreaDecoration2.id;
				num2 = null;
				num2 = id2;
			}
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(decorationPrefab, parent, "AreaDecoration" + num2);
			viewController = gameObject.GetComponent<AreaObjectAreaDecorationView>();
			if (viewController == null)
			{
				viewController = gameObject.AddComponent<AreaObjectAreaDecorationView>();
			}
			viewController.Initialize();
			if (gameObject.GetComponent<global::UnityEngine.BoxCollider2D>() != null && gameObject.GetComponent<EventSystemGestureHandler>() != null)
			{
				RegisterTapEvent(gameObject.transform);
			}
			AdjustPosition();
			viewObjectTransform = viewController.transform;
			UpdateViewObjectPosition();
		}

		public void PlayAnimation(string animationName, bool isLoop = false)
		{
			if (!(viewController == null))
			{
				viewController.PlayAnimation(animationName, isLoop);
			}
		}

		public void PauseAnimation()
		{
			if (!(viewController == null))
			{
				viewController.PauseAnimation();
			}
		}

		public void ResumeAnimation(float timeScale = 1f)
		{
			if (!(viewController == null))
			{
				viewController.ResumeAnimation(timeScale);
			}
		}

		public void Visible(bool isVisible)
		{
			if (!(viewController == null))
			{
				AreaObjectAreaDecorationView areaObjectAreaDecorationView = viewController;
				if (isVisible)
				{
					areaObjectAreaDecorationView.ResumeAnimation();
				}
				else
				{
					areaObjectAreaDecorationView.PauseAnimation();
				}
				viewController.gameObject.SetActive(isVisible);
			}
		}

		public void AdjustPosition(bool isViewToCell = false)
		{
			if (viewController == null)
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
				if (viewController != null)
				{
					ViewToCalcPosition();
					UpdateCellPosition();
					UpdateViewPosition();
					global::UnityEngine.Transform transform = viewController.transform;
					global::UnityEngine.Vector3 position = base.transform.position;
					global::UnityEngine.Vector3 position2 = base.transform.position;
					transform.position = new global::UnityEngine.Vector3
					{
						x = position.x,
						y = position2.y
					};
					global::UnityEngine.Transform transform2 = viewController.transform;
					global::UnityEngine.Vector3 localPosition = viewController.transform.localPosition;
					global::UnityEngine.Vector3 localPosition2 = viewController.transform.localPosition;
					transform2.localPosition = new global::UnityEngine.Vector3
					{
						x = localPosition.x,
						y = localPosition2.y
					};
				}
				UpdateDrawOrder();
			}
		}
	}
}
