using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class AreaObjectStatic : AreaObjectBase
	{
		public enum PositionType
		{
			Grid,
			Direct
		}

		[global::UnityEngine.SerializeField]
		protected AreaObjectStaticView viewComponent;

		[global::UnityEngine.SerializeField]
		protected PositionType positionType;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Vector2Int buildCellPosition;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Vector2Int objectGridSize = new global::UnityEngine.Vector2Int(1, 1);

		[global::UnityEngine.SerializeField]
		protected int orderOffset;

		public override AreaObjectRoleType RoleType => AreaObjectRoleType.StaticItem;

		protected override void Awake()
		{
		}

		private void AwakeProcess()
		{
			base.Awake();
			AreaObjectStaticView areaObjectStaticView = viewComponent;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			calcCellPos = default;
			calcPosition = zero;
			areaObjectStaticView.SetUp();
			global::UnityEngine.Transform transform = viewComponent.transform;
			global::UnityEngine.Vector3 localPosition = viewComponent.transform.localPosition;
			global::UnityEngine.Vector3 localPosition2 = viewComponent.transform.localPosition;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition2.y
			};
		}

		public void Setup(AreaDataController dataController)
		{
			AwakeProcess();
			gridData = dataController.GridData;
			viewType = dataController.AreaViewType;
			ViewToCalcPosition();
			UpdateDrawOrder();
		}

		protected override void Start()
		{
			base.Start();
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
			viewComponent.SetDrawOrder(drawOrder);
		}

		private void UpdateDrawOrderForEditor()
		{
			AreaDataController componentInParent = GetComponentInParent<AreaDataController>();
			if (!(componentInParent == null) && !(componentInParent.GridData == null))
			{
				GridData = componentInParent.GridData;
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

		public void AdjustPosition(bool isViewToCell = false)
		{
			if (viewComponent == null)
			{
				return;
			}
			AreaDataController componentInParent = GetComponentInParent<AreaDataController>();
			if (componentInParent == null || componentInParent.GridData == null)
			{
				return;
			}
			GridData = componentInParent.GridData;
			if (gridData == null)
			{
				return;
			}
			PositionType positionType = this.positionType;
			viewType = componentInParent.AreaViewType;
			if (positionType != PositionType.Direct)
			{
				if (positionType != PositionType.Grid)
				{
					goto IL_099d;
				}
				AreaGridData areaGridData;
				if (viewComponent != null && isViewToCell)
				{
					ViewToCalcPosition();
					buildCellPosition = ConvertCalcToCellPosition(calcPosition);
					areaGridData = gridData;
					float x = calcPosition.x;
					float x2 = areaGridData.Offset.x;
					float y = areaGridData.Offset.y;
					float x3 = areaGridData.CellSize.x;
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
					float y2 = areaGridData.CellSize.y;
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
				else
				{
					areaGridData = gridData;
				}
				calcPosition = ConvertCellToCalcPosition(((global::UnityEngine.Vector2Int)buildCellPosition).x, ((global::UnityEngine.Vector2Int)buildCellPosition).y, areaGridData.CellSize.x, areaGridData.CellSize.y);
				UpdateCellPosition();
				calcCellPos = buildCellPosition;
				UpdateViewPosition();
				if (!(viewComponent != null))
				{
					UpdateDrawOrder();
					return;
				}
			}
			else
			{
				if (!(viewComponent != null))
				{
					UpdateDrawOrder();
					return;
				}
				ViewToCalcPosition();
				UpdateCellPosition();
				UpdateViewPosition();
			}
			global::UnityEngine.Transform transform = viewComponent.transform;
			global::UnityEngine.Vector3 position = base.transform.position;
			global::UnityEngine.Vector3 position2 = base.transform.position;
			transform.position = new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position2.y
			};
			global::UnityEngine.Transform transform2 = viewComponent.transform;
			global::UnityEngine.Vector3 localPosition = viewComponent.transform.localPosition;
			global::UnityEngine.Vector3 localPosition2 = viewComponent.transform.localPosition;
			transform2.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition2.y
			};
			IL_099d:
			UpdateDrawOrder();
		}
	}
}
