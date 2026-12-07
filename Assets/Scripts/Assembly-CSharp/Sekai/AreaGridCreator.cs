using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaGridCreator : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private AreaGridData attachData;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 cellSize = new global::UnityEngine.Vector2
		{
			x = 150f,
			y = 150f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2Int cellRange;

		[global::UnityEngine.SerializeField]
		private bool showCellPointInfo;

		private readonly global::UnityEngine.Color SafeColor = new global::UnityEngine.Color
		{
			g = 1f,
			a = 0.5f
		};

		private readonly global::UnityEngine.Color BaseColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 0.5f
		};

		public bool ShowCellPointInfo
		{
			get
			{
				return showCellPointInfo;
			}
			set
			{
				showCellPointInfo = value;
			}
		}

		public void AttachGridData(AreaGridData gridData)
		{
			attachData = gridData;
			if (!(attachData == null))
			{
				AreaGridData areaGridData = attachData;
				cellSize = areaGridData.CellSize;
				cellRange = areaGridData.CellRange;
				global::UnityEngine.Transform transform = base.transform;
				AreaGridData areaGridData2 = attachData;
				float x = areaGridData2.Offset.x;
				float y = areaGridData2.Offset.y;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = x,
					y = y
				};
			}
		}

		public void Create(AreaGridData gridData)
		{
			AttachGridData(gridData);
			global::UnityEngine.GameObject gameObject = base.gameObject;
			int layer = global::UnityEngine.LayerMask.NameToLayer("Area");
			global::UnityEngine.Sprite sprite = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>("Area/grid_cell");
			global::UnityEngine.Vector2 pixcelSize = gridData.CellSize;
			global::UnityEngine.Debug.LogFormat("Range {0},{1}", ((global::UnityEngine.Vector2Int)gridData.CellRange).x, ((global::UnityEngine.Vector2Int)gridData.CellRange).y);
			global::UnityEngine.Debug.LogFormat("Cells {0}", gridData.Cells.Length);
			if (((global::UnityEngine.Vector2Int)gridData.CellRange).y < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::UnityEngine.GameObject gameObject2 = new global::UnityEngine.GameObject();
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.name = "row" + num;
				gameObject2.transform.localScale = global::UnityEngine.Vector3.one;
				gameObject2.transform.localPosition = global::UnityEngine.Vector3.zero;
				gameObject2.transform.localRotation = global::UnityEngine.Quaternion.identity;
				gameObject2.layer = layer;
				global::UnityEngine.Transform transform = gameObject2.transform;
				float y = gridData.CellSize.y;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					y = -y * (float)num
				};
				if (((global::UnityEngine.Vector2Int)gridData.CellRange).x >= 1)
				{
					int num2 = 0;
					uint num3 = 0u;
					long num4 = 0L;
					while (true)
					{
						AreaGridCell areaGridCell = gridData.Cell(num2, num);
						global::UnityEngine.GameObject gameObject3 = new global::UnityEngine.GameObject();
						gameObject3.transform.parent = gameObject2.transform;
						gameObject3.transform.localPosition = global::UnityEngine.Vector3.zero;
						gameObject3.transform.localScale = global::UnityEngine.Vector3.one;
						gameObject3.transform.localRotation = global::UnityEngine.Quaternion.identity;
						gameObject3.layer = layer;
						AreaGridEditorCell areaGridEditorCell = gameObject3.AddComponent<AreaGridEditorCell>();
						areaGridEditorCell.Position = new global::UnityEngine.Vector2Int(num2, (int)num3 | num);
						areaGridEditorCell.Shadow = areaGridCell.Shadow;
						gameObject3.name = $"cell[{num2},{num}]";
						global::UnityEngine.SpriteRenderer spriteRenderer = gameObject3.AddComponent<global::UnityEngine.SpriteRenderer>();
						spriteRenderer.sprite = sprite;
						spriteRenderer.sortingLayerName = "AreaBG";
						spriteRenderer.sortingOrder = 15;
						AreaSpriteRenderer areaSpriteRenderer = gameObject3.AddComponent<AreaSpriteRenderer>();
						areaSpriteRenderer.SizeType = AreaSpriteRenderer.PixcelSizeType.Manual;
						areaSpriteRenderer.PixcelSize = pixcelSize;
						UpdateView(areaGridEditorCell);
						areaSpriteRenderer.SortingOrder = 15;
						global::UnityEngine.Transform transform2 = gameObject3.transform;
						float x = gridData.CellSize.x;
						float height = gridData.Cell(num2, num).Height;
						transform2.localPosition = new global::UnityEngine.Vector3
						{
							x = x * (float)num2,
							z = -height
						};
						if (showCellPointInfo)
						{
							AttachTextInfo(gameObject3, layer, num2, num);
						}
						if (num4 + 1L >= ((global::UnityEngine.Vector2Int)gridData.CellRange).x)
						{
							break;
						}
						num2++;
						num3 = (uint)((ulong)(num4 + 1L) >> 32);
						num4++;
					}
				}
				int y2 = ((global::UnityEngine.Vector2Int)gridData.CellRange).y;
				if (num + 1 >= y2)
				{
					break;
				}
				num++;
			}
		}

		public void UpdateView(AreaGridEditorCell editorCell)
		{
			AreaSpriteRenderer component = editorCell.GetComponent<AreaSpriteRenderer>();
			float r;
			float a;
			float b;
			float g;
			if ((uint)(((global::UnityEngine.Vector2Int)editorCell.Position).y + -25) <= 3u)
			{
				int x = ((global::UnityEngine.Vector2Int)editorCell.Position).x;
				if (x >= 9 && x < ((global::UnityEngine.Vector2Int)cellRange).x + -9)
				{
					r = SafeColor.r;
					a = SafeColor.a;
					b = SafeColor.b;
					g = SafeColor.g;
					goto IL_0146;
				}
			}
			r = BaseColor.r;
			a = BaseColor.a;
			b = BaseColor.b;
			g = BaseColor.g;
			IL_0146:
			component.BaseColor = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			float shadow = editorCell.Shadow;
			float r2 = component.BaseColor.r;
			float g2 = component.BaseColor.g;
			float b2 = component.BaseColor.b;
			float a2 = component.BaseColor.a;
			component.BaseColor = new global::UnityEngine.Color
			{
				r = (1f - shadow) * r2,
				g = (1f - shadow) * g2,
				b = (1f - shadow) * b2,
				a = a2
			};
		}

		private void AttachTextInfo(global::UnityEngine.GameObject targetObject, int layer, int x, int y)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
			gameObject.transform.parent = targetObject.transform;
			gameObject.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = 45f,
				y = -45f
			};
			gameObject.transform.localScale = global::UnityEngine.Vector3.one;
			gameObject.transform.localRotation = global::UnityEngine.Quaternion.identity;
			gameObject.layer = layer;
			gameObject.name = "point";
			global::UnityEngine.TextMesh textMesh = gameObject.AddComponent<global::UnityEngine.TextMesh>();
			textMesh.fontSize = 16;
			textMesh.characterSize = 16f;
			textMesh.anchor = global::UnityEngine.TextAnchor.MiddleCenter;
			textMesh.alignment = global::UnityEngine.TextAlignment.Center;
			textMesh.text = $"{x},{y}";
			global::CP.OrderInLayerSetter orderInLayerSetter = gameObject.AddComponent<global::CP.OrderInLayerSetter>();
			orderInLayerSetter.LayerName = "AreaOverlay";
			orderInLayerSetter.OrderInLayer = 100;
		}

		public void Delete()
		{
			global::UnityEngine.GameObject gameObject = base.gameObject;
			int num = gameObject.transform.childCount;
			if (num < 1)
			{
				return;
			}
			while (true)
			{
				global::UnityEngine.Object.DestroyImmediate(gameObject.transform.GetChild(0).gameObject);
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public void Create(global::UnityEngine.Vector2Int cellRange, global::UnityEngine.Vector2 cellSize)
		{
			global::UnityEngine.GameObject gameObject = base.gameObject;
			int layer = global::UnityEngine.LayerMask.NameToLayer("Area");
			global::UnityEngine.Sprite sprite = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>("Area/grid_cell");
			Delete();
			if (cellRange.y < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::UnityEngine.GameObject gameObject2 = new global::UnityEngine.GameObject();
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.name = "row" + num;
				gameObject2.transform.localScale = global::UnityEngine.Vector3.one;
				gameObject2.transform.localPosition = global::UnityEngine.Vector3.zero;
				gameObject2.transform.localRotation = global::UnityEngine.Quaternion.identity;
				gameObject2.layer = layer;
				gameObject2.transform.localPosition = new global::UnityEngine.Vector3
				{
					y = -cellSize.y * (float)num
				};
				if (cellRange.x >= 1)
				{
					int num2 = 0;
					uint num3 = 0u;
					long num4 = 0L;
					while (true)
					{
						global::UnityEngine.GameObject gameObject3 = new global::UnityEngine.GameObject();
						gameObject3.transform.parent = gameObject2.transform;
						gameObject3.transform.localPosition = global::UnityEngine.Vector3.zero;
						gameObject3.transform.localScale = global::UnityEngine.Vector3.one;
						gameObject3.transform.localRotation = global::UnityEngine.Quaternion.identity;
						gameObject3.layer = layer;
						AreaGridEditorCell areaGridEditorCell = gameObject3.AddComponent<AreaGridEditorCell>();
						areaGridEditorCell.Shadow = 0f;
						areaGridEditorCell.Position = new global::UnityEngine.Vector2Int(num2, (int)num3 | num);
						gameObject3.name = $"cell[{num2},{num}]";
						global::UnityEngine.SpriteRenderer spriteRenderer = gameObject3.AddComponent<global::UnityEngine.SpriteRenderer>();
						spriteRenderer.sprite = sprite;
						spriteRenderer.sortingLayerName = "AreaBG";
						spriteRenderer.sortingOrder = 15;
						AreaSpriteRenderer areaSpriteRenderer = gameObject3.AddComponent<AreaSpriteRenderer>();
						areaSpriteRenderer.SizeType = AreaSpriteRenderer.PixcelSizeType.Manual;
						areaSpriteRenderer.PixcelSize = cellSize;
						UpdateView(areaGridEditorCell);
						areaSpriteRenderer.SortingOrder = 15;
						gameObject3.transform.localPosition = new global::UnityEngine.Vector3
						{
							x = cellSize.x * (float)num2
						};
						if (showCellPointInfo)
						{
							AttachTextInfo(gameObject3, layer, num2, num);
						}
						if ((uint)cellRange.x == num4 + 1L)
						{
							break;
						}
						num2++;
						num3 = (uint)((ulong)(num4 + 1L) >> 32);
						num4++;
					}
				}
				if (num + 1 >= cellRange.y)
				{
					break;
				}
				num++;
			}
		}
	}
}
