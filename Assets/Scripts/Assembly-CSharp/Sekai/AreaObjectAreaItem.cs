using System;
using CP;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class AreaObjectAreaItem : AreaObjectBase, IAreaObjectAreaItem, IAreaObject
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

		internal AreaObjectAreaItemView viewController;

		private MasterAreaItem masterAreaItem;

		private global::UnityEngine.Transform instantiateParent;

		private global::UnityEngine.GameObject particleObject;

		public global::UnityEngine.Vector3 WorldPosition => transform.position;

		public ColorFader ColorFader => viewController.ColorFader;

		public override global::UnityEngine.Vector2 Size => global::UnityEngine.Vector2.zero;

		public int AreaItemId => masterAreaItem.id;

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

		public override AreaObjectRoleType RoleType => AreaObjectRoleType.AreaItem;

		public bool IsPut => viewController != null;

		public MasterAreaItem Master => masterAreaItem;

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
				masterAreaItem = null;
			}
		}

		public void DeleteObjectImmediate()
		{
			if (IsPut)
			{
				UnityEngine.Object.DestroyImmediate(viewController.gameObject);
				viewController = null;
				masterAreaItem = null;
			}
		}

		public void CreateDebugInstance()
		{
			if (viewController == null)
			{
				AreaDataController componentInParent = GetComponentInParent<AreaDataController>();
				componentInParent.SetupHierarchy();
				instantiateParent = componentInParent.ViewAreaObjectsParent;
				InstantiatResource(null);
			}
			if (viewController != null)
			{
				AdjustPosition();
			}
		}

		public void InstantiateObject(AreaItemCacheData areaItemCache)
		{
			base.Awake();
			masterAreaItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItem(areaItemCache.AreaItemId);
			InstantiatResource(areaItemCache);
		}

		public void PlaySpawnAnimation()
		{
			if (!IsPut)
			{
				return;
			}
			global::UnityEngine.Transform transform = viewController.gameObject.transform.Find("root");
			if (transform != null)
			{
				particleObject = global::CP.GameObjectUtility.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Area/Prefabs/Effects/fx_areaitem_spawn"), transform.parent, "fx_areaitem_spawn");
				global::UnityEngine.ParticleSystem[] componentsInChildren = particleObject.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.ParticleSystem particleSystem = componentsInChildren[(nint)num];
						global::UnityEngine.ParticleSystemRenderer component = particleSystem.GetComponent<global::UnityEngine.ParticleSystemRenderer>();
						bool flag = particleSystem.name == "wave";
						component.sortingOrder = viewController.DrawOrder + (flag ? (-1) : 10);
						if (num2 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
			}
			viewController.gameObject.AddComponent<global::UnityEngine.Animator>().runtimeAnimatorController = global::UnityEngine.Resources.Load<global::UnityEngine.RuntimeAnimatorController>("Area/Animation/AreaItemSpawn");
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_AREA_PLACE");
		}

		public void RemoveSpawnAnimation()
		{
			global::UnityEngine.Animator component = viewController.gameObject.GetComponent<global::UnityEngine.Animator>();
			if (component != null)
			{
				component.enabled = false;
				UnityEngine.Object.Destroy(component);
			}
			if (particleObject != null)
			{
				UnityEngine.Object.Destroy(particleObject);
			}
		}

		public void UpdateMasterAreaItem(MasterAreaItem masterAreaItem)
		{
			this.masterAreaItem = masterAreaItem;
		}

		private void UpdateDrawOrder()
		{
			AreaGridData areaGridData = gridData;
			AreaObjectAreaItemView areaObjectAreaItemView = viewController;
			if (areaObjectAreaItemView is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector2Int vector2Int = objectGridSize;
			areaObjectAreaItemView.SetDrawOrder(GetDrawOrder(cellSize: areaGridData.CellSize, orderInLayerOffset: orderOffset, objectGridSize: new global::UnityEngine.Vector2
			{
				x = vector2Int.x,
				y = vector2Int.y
			}));
		}

		private void InstantiatResource(AreaItemCacheData areaItemCache)
		{
			global::UnityEngine.GameObject itemPrefab = areaItemCache.ItemPrefab;
			if (itemPrefab == null)
			{
				global::UnityEngine.Debug.LogError("prefab is null:");
				return;
			}
			viewController = global::CP.GameObjectUtility.Instantiate(itemPrefab, InstantiateParent, "AreaItem" + masterAreaItem.id).GetComponent<AreaObjectAreaItemView>();
			viewController.Initialize();
			AdjustPosition();
			viewObjectTransform = viewController.transform;
			UpdateViewObjectPosition();
		}

		public void PlayAnimation(string animationName, float normalizedStartTime, bool isLoop = false)
		{
			if (!(viewController == null))
			{
				viewController.PlayAnimation(animationName, normalizedStartTime, isLoop);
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
				viewController.ResumuAnimation(timeScale);
			}
		}

		public void Visible(bool isVisible)
		{
			if (!(viewController == null))
			{
				AreaObjectAreaItemView areaObjectAreaItemView = viewController;
				if (isVisible)
				{
					areaObjectAreaItemView.ResumuAnimation();
				}
				else
				{
					areaObjectAreaItemView.PauseAnimation();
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
			if (areaGridData == null)
			{
				return;
			}
			PositionType positionType = this.positionType;
			if (positionType != PositionType.Direct)
			{
				if (positionType != PositionType.Grid)
				{
					goto IL_0a4a;
				}
				if (viewController != null && isViewToCell)
				{
					ViewToCalcPosition();
					buildCellPosition = ConvertCalcToCellPosition(calcPosition);
					AreaGridData areaGridData2 = gridData;
					float x = calcPosition.x;
					float x2 = areaGridData2.Offset.x;
					float y = areaGridData2.Offset.y;
					float x3 = areaGridData2.CellSize.x;
					float z = calcPosition.z;
					int num;
					if (x - x2 == float.PositiveInfinity)
					{
						num = int.MinValue;
					}
					else
					{
						float num2 = x - x2;
						num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
					}
					int num3 = num;
					int num4;
					if (x - x2 == float.PositiveInfinity)
					{
						num4 = int.MinValue;
					}
					else
					{
						float num5 = x - x2;
						num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
					}
					int num6 = num4;
					int num7;
					if (x3 == float.PositiveInfinity)
					{
						num7 = int.MinValue;
					}
					else
					{
						float num8 = x3;
						num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
					}
					int num9 = num7;
					int num10 = num6;
					uint num11 = num9 switch
					{
						0 => 0u, 
						-1 => (uint)(-num10), 
						_ => (uint)(num10 / num9), 
					};
					int num12;
					if (x3 == float.PositiveInfinity)
					{
						num12 = int.MinValue;
					}
					else
					{
						float num13 = x3;
						num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
					}
					if (num3 - (int)num11 * num12 == 0)
					{
						int x4 = ((global::UnityEngine.Vector2Int)buildCellPosition).x;
						buildCellPosition.x = x4 + -1;
					}
					float y2 = areaGridData2.CellSize.y;
					int num14;
					if (z - y == float.PositiveInfinity)
					{
						num14 = int.MinValue;
					}
					else
					{
						float num15 = z - y;
						num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
					}
					int num16 = num14;
					int num17;
					if (z - y == float.PositiveInfinity)
					{
						num17 = int.MinValue;
					}
					else
					{
						float num18 = z - y;
						num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
					}
					int num19 = num17;
					int num20;
					if (y2 == float.PositiveInfinity)
					{
						num20 = int.MinValue;
					}
					else
					{
						float num21 = y2;
						num20 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
					}
					int num22 = num20;
					int num23 = num19;
					uint num24 = num22 switch
					{
						0 => 0u, 
						-1 => (uint)(-num23), 
						_ => (uint)(num23 / num22), 
					};
					int num25;
					if (y2 == float.PositiveInfinity)
					{
						num25 = int.MinValue;
					}
					else
					{
						float num26 = y2;
						num25 = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
					}
					if (num16 - (int)num24 * num25 == 0)
					{
						int y3 = ((global::UnityEngine.Vector2Int)buildCellPosition).y;
						buildCellPosition.y = y3 + -1;
					}
				}
				float z2;
				float y5;
				float x6;
				if ((uint)viewController.OriginPosition <= 1u)
				{
					global::UnityEngine.Vector3 vector = ConvertCellToCalcPosition(((global::UnityEngine.Vector2Int)buildCellPosition).x, ((global::UnityEngine.Vector2Int)buildCellPosition).y, cellCenter.x, cellCenter.y);
					float x5 = vector.x;
					float y4 = vector.y;
					z2 = vector.z;
					y5 = y4;
					x6 = x5;
				}
				else
				{
					x6 = global::UnityEngine.Vector3.zero.x;
					y5 = global::UnityEngine.Vector3.zero.y;
					z2 = global::UnityEngine.Vector3.zero.z;
				}
				calcPosition = new global::UnityEngine.Vector3
				{
					x = x6,
					y = y5,
					z = z2
				};
				UpdateCellPosition();
				calcCellPos = buildCellPosition;
				UpdateViewPosition();
				if (!(viewController != null))
				{
					UpdateDrawOrder();
					return;
				}
			}
			else
			{
				if (!(viewController != null))
				{
					UpdateDrawOrder();
					return;
				}
				ViewToCalcPosition();
				UpdateCellPosition();
				UpdateViewPosition();
			}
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
			IL_0a4a:
			UpdateDrawOrder();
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

		private void Update()
		{
		}
	}
}
