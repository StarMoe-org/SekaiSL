using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaObjectBase : global::UnityEngine.MonoBehaviour, IAreaObject
	{
		protected static readonly global::UnityEngine.Quaternion InversPersRotate = global::UnityEngine.Quaternion.Euler(-60f, 0f, 45f);

		protected AreaObjectRoleType roleType;

		protected global::System.Action<global::Sekai.IAreaObject> onClick;

		protected internal global::UnityEngine.Vector3 calcPosition;

		protected global::UnityEngine.Vector3 viewPosition;

		protected AreaGridData gridData;

		protected global::UnityEngine.Vector2Int calcCellPos;

		protected global::UnityEngine.Matrix4x4 viewMatrix;

		protected global::UnityEngine.Transform viewObjectTransform;

		protected global::UnityEngine.Vector3 viewObjectPosition;

		protected global::UnityEngine.BoxCollider2D tapCollider;

		protected EventSystemGestureHandler eventGestureHandler;

		protected global::UnityEngine.Vector2 cellCenter;

		protected AreaViewType viewType;

		protected AreaGridData GridData
		{
			get
			{
				return gridData;
			}
			set
			{
				gridData = value;
				global::UnityEngine.Vector2 cellSize = gridData.CellSize;
				cellCenter = new global::UnityEngine.Vector2
				{
					x = cellSize.x * 0.5f,
					y = cellSize.y * 0.5f
				};
			}
		}

		public virtual global::UnityEngine.Vector2 Size => global::UnityEngine.Vector2.one;

		public virtual AreaObjectRoleType RoleType => roleType;

		public virtual global::System.Action<global::Sekai.IAreaObject> OnClick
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

		public global::UnityEngine.Vector2Int CellPosition => calcCellPos;

		public EventSystemGestureHandler EventGestureHandler => eventGestureHandler;

		public bool IsTapEvent
		{
			get
			{
				if (tapCollider == null)
				{
					return false;
				}
				return tapCollider.enabled;
			}
		}

		public virtual void SetTapEvent(bool enable)
		{
			if (tapCollider != null)
			{
				tapCollider.enabled = enable;
			}
		}

		protected virtual void Awake()
		{
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			global::UnityEngine.Quaternion inversPersRotate = InversPersRotate;
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			viewMatrix.SetTRS(zero, inversPersRotate, one);
		}

		protected void CreateViewMatrix(global::UnityEngine.Transform persTrans)
		{
			global::UnityEngine.Vector3 vector = persTrans.rotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			global::UnityEngine.Vector3 vector3 = persTrans.rotation.eulerAngles;
			global::UnityEngine.Vector3 vector4 = vector3;
			global::UnityEngine.Vector3 vector5 = persTrans.rotation.eulerAngles;
			global::UnityEngine.Vector3 vector6 = vector5;
			global::UnityEngine.Quaternion q = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
			{
				x = vector2.x * (-(float)3.141592653589793 / 180f),
				y = vector4.y * (-(float)3.141592653589793 / 180f),
				z = vector6.z * (-(float)3.141592653589793 / 180f)
			} * 57.29578f);
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			viewMatrix.SetTRS(zero, q, one);
		}

		protected virtual void Start()
		{
		}

		protected void ViewToCalcPosition()
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			calcPosition.x = localPosition.x;
			global::UnityEngine.Vector3 localPosition2 = transform.localPosition;
			calcPosition.z = localPosition2.y;
			global::UnityEngine.Vector3 localPosition3 = transform.localPosition;
			float x = calcPosition.x;
			float z = calcPosition.z;
			calcPosition.y = -localPosition3.z;
			viewPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = z
			};
			transform.localPosition = viewPosition;
		}

		protected global::UnityEngine.Vector2Int ConvertCalcToCellPosition(global::UnityEngine.Vector3 calcpos)
		{
			AreaGridData areaGridData = gridData;
			float x = areaGridData.Offset.x;
			float y = areaGridData.Offset.y;
			float x2 = areaGridData.CellSize.x;
			float y2 = areaGridData.CellSize.y;
			long num;
			if (-(calcpos.z - y) / y2 == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = -(calcpos.z - y) / y2;
				num = (long)((ulong)(uint)((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) << 32);
			}
			uint num3 = (uint)(num & 0xFFFFFFFFL);
			long num4;
			if ((calcpos.x - x) / x2 == float.PositiveInfinity)
			{
				num4 = 2147483648L;
			}
			else
			{
				float num5 = (calcpos.x - x) / x2;
				num4 = (uint)((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int x3 = (int)num3 | (int)(num4 & 0xFFFFFFFFL);
			long num6;
			if (-(calcpos.z - y) / y2 == float.PositiveInfinity)
			{
				num6 = long.MinValue;
			}
			else
			{
				float num7 = -(calcpos.z - y) / y2;
				num6 = (long)((ulong)(uint)((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) << 32);
			}
			uint num8 = (uint)((ulong)num6 >> 32);
			long num9;
			if ((calcpos.x - x) / x2 == float.PositiveInfinity)
			{
				num9 = 2147483648L;
			}
			else
			{
				float num10 = (calcpos.x - x) / x2;
				num9 = (uint)((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
			}
			return new global::UnityEngine.Vector2Int(x3, (int)num8 | (int)((ulong)num9 >> 32));
		}

		protected void UpdateCellPosition()
		{
			AreaGridData areaGridData = gridData;
			float x = calcPosition.x;
			float x2 = areaGridData.Offset.x;
			float y = areaGridData.Offset.y;
			float x3 = areaGridData.CellSize.x;
			float z = calcPosition.z;
			ref global::UnityEngine.Vector2Int reference = ref calcCellPos;
			int x4;
			if ((x - x2) / x3 == float.PositiveInfinity)
			{
				x4 = int.MinValue;
			}
			else
			{
				float num = (x - x2) / x3;
				x4 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			reference.x = x4;
			float y2 = areaGridData.CellSize.y;
			ref global::UnityEngine.Vector2Int reference2 = ref calcCellPos;
			int y3;
			if (-(z - y) / y2 == float.PositiveInfinity)
			{
				y3 = int.MinValue;
			}
			else
			{
				float num2 = -(z - y) / y2;
				y3 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			reference2.y = y3;
		}

		protected void UpdateCellPosition(float cellOffsetX, float cellOffsetY)
		{
			AreaGridData areaGridData = gridData;
			float x = calcPosition.x;
			float x2 = areaGridData.Offset.x;
			float y = areaGridData.Offset.y;
			float x3 = areaGridData.CellSize.x;
			float z = calcPosition.z;
			ref global::UnityEngine.Vector2Int reference = ref calcCellPos;
			int x4;
			if ((x - cellOffsetX - x2) / x3 == float.PositiveInfinity)
			{
				x4 = int.MinValue;
			}
			else
			{
				float num = (x - cellOffsetX - x2) / x3;
				x4 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			reference.x = x4;
			float y2 = areaGridData.CellSize.y;
			ref global::UnityEngine.Vector2Int reference2 = ref calcCellPos;
			int y3;
			if (-(z + cellOffsetY - y) / y2 == float.PositiveInfinity)
			{
				y3 = int.MinValue;
			}
			else
			{
				float num2 = -(z + cellOffsetY - y) / y2;
				y3 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			reference2.y = y3;
		}

		protected float GetGridShadow(int cellPosX, int cellPosY)
		{
			return gridData.Cell(cellPosX, cellPosY)?.Shadow ?? 0f;
		}

		protected global::UnityEngine.Vector3 ConvertCellToCalcPosition(float x, float y, float cellOffsetX, float cellOffsetY)
		{
			float num = default;
			float num2 = default;
			float num3 = default;
			float x3;
			float y3;
			float x4;
			float y4;
			AreaGridCell areaGridCell;
			float x5;
			float num4;
			float num5;
			try
			{
				AreaGridData areaGridData = gridData;
				float z = global::UnityEngine.Vector3.zero.z;
				if (areaGridData is null)
				{
					float x2 = global::UnityEngine.Vector3.zero.x;
					float y2 = global::UnityEngine.Vector3.zero.y;
					num = x2;
					num2 = z;
					num3 = y2;
					throw new global::System.NullReferenceException();
				}
				x3 = areaGridData.CellSize.x;
				y3 = areaGridData.CellSize.y;
				x4 = areaGridData.Offset.x;
				y4 = areaGridData.Offset.y;
				num = x4 + (x3 * x + cellOffsetX);
				num2 = z;
				num3 = y3 * y + cellOffsetY - y4;
				int column;
				if (x == float.PositiveInfinity)
				{
					column = int.MinValue;
				}
				else
				{
					column = ((x == x) ? ((!(x < 2.1474836E+09f)) ? int.MaxValue : ((x > -2.1474836E+09f) ? ((int)x) : int.MinValue)) : 0);
				}
				int row;
				if (y == float.PositiveInfinity)
				{
					row = int.MinValue;
				}
				else
				{
					row = ((y == y) ? ((!(y < 2.1474836E+09f)) ? int.MaxValue : ((y > -2.1474836E+09f) ? ((int)y) : int.MinValue)) : 0);
				}
				areaGridCell = areaGridData.Cell(column, row);
				if (areaGridCell == null)
				{
					num = x4 + (x3 * x + cellOffsetX);
					num2 = 0f;
					num3 = y3 * y + cellOffsetY - y4;
					object[] array = new object[2];
					num = x4 + (x3 * x + cellOffsetX);
					num2 = 0f;
					num3 = y3 * y + cellOffsetY - y4;
					object obj = x;
					num = x4 + (x3 * x + cellOffsetX);
					num2 = 0f;
					num3 = y3 * y + cellOffsetY - y4;
					if (obj != null)
					{
						object obj2 = obj as object;
						num = x4 + (x3 * x + cellOffsetX);
						num2 = 0f;
						num3 = y3 * y + cellOffsetY - y4;
						if (obj2 == null)
						{
							num = x4 + (x3 * x + cellOffsetX);
							num2 = 0f;
							num3 = y3 * y + cellOffsetY - y4;
							global::System.ArrayTypeMismatchException ex = new global::System.ArrayTypeMismatchException();
							num = x4 + (x3 * x + cellOffsetX);
							num2 = 0f;
							num3 = y3 * y + cellOffsetY - y4;
							throw ex;
						}
					}
					num = x4 + (x3 * x + cellOffsetX);
					num2 = 0f;
					num3 = y3 * y + cellOffsetY - y4;
					array[0] = obj;
					num = x4 + (x3 * x + cellOffsetX);
					num2 = 0f;
					num3 = y3 * y + cellOffsetY - y4;
					num = x4 + (x3 * x + cellOffsetX);
					num2 = 0f;
					num3 = y3 * y + cellOffsetY - y4;
					object obj3 = y;
					if (obj3 != null)
					{
						object obj4 = obj3 as object;
						num = x4 + (x3 * x + cellOffsetX);
						num2 = 0f;
						num3 = y3 * y + cellOffsetY - y4;
						if (obj4 == null)
						{
							num = x4 + (x3 * x + cellOffsetX);
							num2 = 0f;
							num3 = y3 * y + cellOffsetY - y4;
							global::System.ArrayTypeMismatchException ex2 = new global::System.ArrayTypeMismatchException();
							num = x4 + (x3 * x + cellOffsetX);
							num2 = 0f;
							num3 = y3 * y + cellOffsetY - y4;
							throw ex2;
						}
					}
					num = x4 + (x3 * x + cellOffsetX);
					num2 = 0f;
					num3 = y3 * y + cellOffsetY - y4;
					array[1] = obj3;
					num = x4 + (x3 * x + cellOffsetX);
					num2 = 0f;
					num3 = y3 * y + cellOffsetY - y4;
					num = x4 + (x3 * x + cellOffsetX);
					num2 = 0f;
					num3 = y3 * y + cellOffsetY - y4;
					global::CP.LogUtility.LogError("Grid Out of Range!({0},{1})", array);
					goto IL_0715;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				x5 = num;
				num4 = num2;
				num5 = num3;
				return new global::UnityEngine.Vector3
				{
					x = x5,
					y = -num4,
					z = -num5
				};
			}
			float height = areaGridCell.Height;
			float num6 = x4 + (x3 * x + cellOffsetX);
			float num7 = -height;
			num5 = y3 * y + cellOffsetY - y4;
			num4 = num7;
			x5 = num6;
			return new global::UnityEngine.Vector3
			{
				x = x5,
				y = -num4,
				z = -num5
			};
			IL_0715:
			x5 = x4 + (x3 * x + cellOffsetX);
			num4 = 0f;
			num5 = y3 * y + cellOffsetY - y4;
			return new global::UnityEngine.Vector3
			{
				x = x5,
				y = -num4,
				z = -num5
			};
		}

		protected void AdjustCellPosition()
		{
			global::UnityEngine.Vector2Int vector2Int = ConvertCalcToCellPosition(calcPosition);
			calcPosition = ConvertCellToCalcPosition(cellOffsetX: cellCenter.x, cellOffsetY: cellCenter.y, x: vector2Int.x, y: vector2Int.y);
		}

		protected void AdjustCellPosition(float cellX, float cellY)
		{
			calcPosition = ConvertCellToCalcPosition(cellX, cellY, cellCenter.x, cellCenter.y);
		}

		protected void UpdateViewPosition()
		{
			float x = calcPosition.x;
			float y = calcPosition.y;
			float z = calcPosition.z;
			viewPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = z,
				z = -y
			};
			transform.localPosition = viewPosition;
		}

		protected void UpdateViewObjectPosition()
		{
			viewObjectPosition = (transform.localToWorldMatrix * viewMatrix).MultiplyPoint(global::UnityEngine.Vector3.zero);
			if (viewObjectTransform != null)
			{
				viewObjectTransform.position = viewObjectPosition;
			}
		}

		protected virtual void OnClickObject()
		{
			global::CP.SystemUtility.SafeCallback(onClick, this);
		}

		public virtual void AddTapEvent()
		{
			if (tapCollider == null)
			{
				tapCollider = gameObject.AddComponent<global::UnityEngine.BoxCollider2D>();
				tapCollider.size = Size;
				global::UnityEngine.BoxCollider2D boxCollider2D = tapCollider;
				global::UnityEngine.Vector2 size = Size;
				boxCollider2D.offset = new global::UnityEngine.Vector2
				{
					y = size.y * 0.5f
				};
			}
			else
			{
				tapCollider.enabled = true;
			}
			if (eventGestureHandler == null)
			{
				eventGestureHandler = gameObject.AddComponent<EventSystemGestureHandler>();
			}
			eventGestureHandler.OnClickEvent.AddListener(OnClickObject);
		}

		protected void AddTapEvent(global::UnityEngine.Transform targetTransform, global::UnityEngine.Vector2 colSize, global::UnityEngine.Vector2 colOffset)
		{
			if (tapCollider == null)
			{
				tapCollider = targetTransform.gameObject.AddComponent<global::UnityEngine.BoxCollider2D>();
				tapCollider.size = colSize;
				tapCollider.offset = colOffset;
			}
			tapCollider.enabled = true;
			if (eventGestureHandler == null)
			{
				eventGestureHandler = targetTransform.gameObject.AddComponent<EventSystemGestureHandler>();
				eventGestureHandler.OnClickEvent.AddListener(OnClickObject);
			}
		}

		protected void RegisterTapEvent(global::UnityEngine.Transform targetTransform)
		{
			if (tapCollider == null)
			{
				tapCollider = targetTransform.gameObject.GetComponent<global::UnityEngine.BoxCollider2D>();
			}
			tapCollider.enabled = true;
			if (eventGestureHandler == null)
			{
				eventGestureHandler = targetTransform.gameObject.GetComponent<EventSystemGestureHandler>();
				eventGestureHandler.OnClickEvent.AddListener(OnClickObject);
			}
		}

		protected void RemoveTapEvent()
		{
			if (tapCollider != null)
			{
				tapCollider.enabled = false;
				UnityEngine.Object.Destroy(tapCollider);
				tapCollider = null;
			}
		}

		protected int GetDrawOrder(global::UnityEngine.Vector2 objectGridSize, global::UnityEngine.Vector2 cellSize, int orderInLayerOffset)
		{
			AreaViewType areaViewType = viewType;
			float z = calcPosition.z;
			int num3;
			switch (areaViewType)
			{
			case AreaViewType.quarter_view:
			{
				float x = calcPosition.x;
				int num4;
				if (-z - cellSize.y * (objectGridSize.y * 0.5f) + (x - cellSize.x * (objectGridSize.x * 0.5f)) == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = -z - cellSize.y * (objectGridSize.y * 0.5f) + (x - cellSize.x * (objectGridSize.x * 0.5f));
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				num3 = num4;
				break;
			}
			default:
				return 0;
			case AreaViewType.side_view:
			{
				int num;
				if (z == float.NegativeInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					float num2 = -z;
					num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				num3 = num;
				break;
			}
			}
			return num3 + orderInLayerOffset;
		}
	}
}
