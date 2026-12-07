using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class AreaSpriteRenderer : global::UnityEngine.MonoBehaviour, ICustomSpriteRenderer
	{
		public enum MaterialType
		{
			Default,
			Additive,
			Manual
		}

		public enum PixcelSizeType
		{
			Auto,
			Manual
		}

		private static global::System.Collections.Generic.Dictionary<global::Sekai.AreaSpriteRenderer.MaterialType, global::UnityEngine.Material> useMaterials = new global::System.Collections.Generic.Dictionary<global::Sekai.AreaSpriteRenderer.MaterialType, global::UnityEngine.Material>();

		[global::UnityEngine.SerializeField]
		private PixcelSizeType pixcelSizeType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 pixcelSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color baseColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color multiplicationColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer> groupSprites;

		[global::UnityEngine.SerializeField]
		private MaterialType defaultMaterial;

		[global::UnityEngine.SerializeField]
		private int orderInLayer;

		[global::UnityEngine.SerializeField]
		private int orderInLayerOffset;

		private global::UnityEngine.SpriteRenderer spriteRenderer;

		public global::UnityEngine.SpriteRenderer Sprite => spriteRenderer;

		public PixcelSizeType SizeType
		{
			get
			{
				return pixcelSizeType;
			}
			set
			{
				pixcelSizeType = value;
				if (value == PixcelSizeType.Manual)
				{
					UpdateScale();
				}
				else
				{
					SetupPixcelSize();
				}
			}
		}

		public global::UnityEngine.Vector2 PixcelSize
		{
			get
			{
				return pixcelSize;
			}
			set
			{
				if (pixcelSizeType == PixcelSizeType.Manual)
				{
					pixcelSize = value;
					UpdateScale();
				}
			}
		}

		public float Width
		{
			get
			{
				return pixcelSize.x;
			}
			set
			{
				pixcelSize.x = value;
				UpdateScale();
			}
		}

		public float Height
		{
			get
			{
				return pixcelSize.y;
			}
			set
			{
				pixcelSize.y = value;
				UpdateScale();
			}
		}

		public global::UnityEngine.Color BaseColor
		{
			get
			{
				return baseColor;
			}
			set
			{
				baseColor = value;
				UpdateColor();
			}
		}

		public global::UnityEngine.Vector2 Pivot => spriteRenderer.sprite.pivot;

		public global::UnityEngine.Color MultiplicationColor
		{
			get
			{
				return multiplicationColor;
			}
			set
			{
				multiplicationColor = value;
				UpdateColor();
			}
		}

		public int SortingOrder
		{
			get
			{
				return orderInLayer;
			}
			set
			{
				if (spriteRenderer == null)
				{
					spriteRenderer = GetComponent<global::UnityEngine.SpriteRenderer>();
				}
				orderInLayer = value;
				UpdateOrder();
			}
		}

		public int OrderInLayerOffset
		{
			get
			{
				return orderInLayerOffset;
			}
			set
			{
				if (spriteRenderer == null)
				{
					spriteRenderer = GetComponent<global::UnityEngine.SpriteRenderer>();
				}
				orderInLayerOffset = value;
				UpdateOrder();
			}
		}

		public string SortingLayerName
		{
			get
			{
				return spriteRenderer.sortingLayerName;
			}
			set
			{
				spriteRenderer.sortingLayerName = value;
			}
		}

		public static global::UnityEngine.Material GetUseMaterial(MaterialType materialType)
		{
			if (useMaterials.ContainsKey(materialType))
			{
				return useMaterials[materialType];
			}
			global::UnityEngine.Material value;
			string path;
			if (materialType != MaterialType.Additive)
			{
				if (materialType != MaterialType.Default)
				{
					value = null;
					useMaterials.Add(materialType, value);
					return useMaterials[materialType];
				}
				path = "Area/Materials/SpriteDefault";
			}
			else
			{
				path = "Area/Materials/SpriteAdditive";
			}
			UnityEngine.Object obj = global::UnityEngine.Resources.Load(path);
			if (obj is null)
			{
				value = null;
			}
			else
			{
				bool flag = obj is global::UnityEngine.Material;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				value = obj as global::UnityEngine.Material;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			useMaterials.Add(materialType, value);
			return useMaterials[materialType];
		}

		private void Awake()
		{
			spriteRenderer = GetComponent<global::UnityEngine.SpriteRenderer>();
			AttachDefaultMaterial();
			UpdateColor();
			SetupPixcelSize();
		}

		private void SetupPixcelSize()
		{
			if (!(this.spriteRenderer == null) && !(this.spriteRenderer.sprite == null) && pixcelSizeType == PixcelSizeType.Auto)
			{
				global::UnityEngine.Bounds bounds = this.spriteRenderer.sprite.bounds;
				global::UnityEngine.SpriteRenderer spriteRenderer = this.spriteRenderer;
				pixcelSize.x = bounds.extents.x + bounds.extents.x;
				global::UnityEngine.Bounds bounds2 = spriteRenderer.sprite.bounds;
				pixcelSize.y = bounds2.extents.y + bounds2.extents.y;
			}
		}

		private void OnValidate()
		{
			spriteRenderer = GetComponent<global::UnityEngine.SpriteRenderer>();
			SetupPixcelSize();
			UpdateScale();
			UpdateColor();
			UpdateOrder();
			AttachDefaultMaterial();
		}

		private void AttachDefaultMaterial()
		{
			MaterialType materialType = defaultMaterial;
			if (materialType != MaterialType.Manual)
			{
				spriteRenderer.material = GetUseMaterial(materialType);
			}
		}

		private void UpdateScale()
		{
			if (!(this.spriteRenderer == null) && !(this.spriteRenderer.sprite == null) && pixcelSizeType != PixcelSizeType.Auto)
			{
				global::UnityEngine.Bounds bounds = this.spriteRenderer.sprite.bounds;
				global::UnityEngine.SpriteRenderer spriteRenderer = this.spriteRenderer;
				global::UnityEngine.Vector2 vector = pixcelSize;
				float z = global::UnityEngine.Vector3.one.z;
				spriteRenderer.transform.localScale = new global::UnityEngine.Vector3
				{
					x = vector.x / (bounds.extents.x + bounds.extents.x),
					y = vector.y / (bounds.extents.y + bounds.extents.y),
					z = z
				};
			}
		}

		public void UpdateColor()
		{
			if (!(this.spriteRenderer == null))
			{
				global::UnityEngine.SpriteRenderer spriteRenderer = this.spriteRenderer;
				global::UnityEngine.Color color = baseColor;
				global::UnityEngine.Color color2 = multiplicationColor;
				spriteRenderer.color = new global::UnityEngine.Color
				{
					r = color.r * color2.r,
					g = color.g * color2.g,
					b = color.b * color2.b,
					a = color.a * color2.a
				};
			}
		}

		public void UpdateOrder()
		{
			spriteRenderer.sortingOrder = orderInLayer + orderInLayerOffset;
		}

		public void SetOrderInLayerOfGroup(int orderInLayer)
		{
			if (this.spriteRenderer == null)
			{
				this.spriteRenderer = GetComponent<global::UnityEngine.SpriteRenderer>();
			}
			global::UnityEngine.SpriteRenderer spriteRenderer = this.spriteRenderer;
			this.orderInLayer = orderInLayer;
			int num = orderInLayerOffset;
			spriteRenderer.sortingOrder = num + orderInLayer;
			global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer> list = groupSprites;
			if (list == null || list.Count < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				list[num2].SortingOrder = num + orderInLayer;
				list = groupSprites;
				if (num2 + 1 >= list.Count)
				{
					break;
				}
				num2++;
			}
		}

		public void SetSortingLayerNameOfGroup(string sortingLayerName)
		{
			if (spriteRenderer == null)
			{
				spriteRenderer = GetComponent<global::UnityEngine.SpriteRenderer>();
			}
			spriteRenderer.sortingLayerName = sortingLayerName;
			global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer> list = groupSprites;
			if (list == null || list.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				list[num].spriteRenderer.sortingLayerName = sortingLayerName;
				list = groupSprites;
				if (num + 1 >= list.Count)
				{
					break;
				}
				num++;
			}
		}
	}
}
