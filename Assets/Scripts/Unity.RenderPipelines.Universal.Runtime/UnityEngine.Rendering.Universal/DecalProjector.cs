using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.AddComponentMenu("Rendering/URP Decal Projector")]
	[global::UnityEngine.ExecuteAlways]
	public class DecalProjector : global::UnityEngine.MonoBehaviour
	{
		internal delegate void DecalProjectorAction(DecalProjector decalProjector);

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material m_Material;

		[global::UnityEngine.SerializeField]
		private float m_DrawDistance = 1000f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float m_FadeScale = 0.9f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 180f)]
		private float m_StartAngleFade = 180f;

		[global::UnityEngine.RangeAttribute(0f, 180f)]
		[global::UnityEngine.SerializeField]
		private float m_EndAngleFade = 180f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 m_UVScale;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 m_UVBias;

		[global::UnityEngine.SerializeField]
		private uint m_DecalLayerMask;

		[global::UnityEngine.SerializeField]
		private DecalScaleMode m_ScaleMode;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Vector3 m_Offset;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Vector3 m_Size;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float m_FadeFactor;

		private global::UnityEngine.Material m_OldMaterial;

		internal static global::UnityEngine.Material defaultMaterial { get; set; }

		internal static bool isSupported => DecalProjector.onDecalAdd != null;

		internal DecalEntity decalEntity { get; set; }

		public global::UnityEngine.Material material
		{
			get
			{
				return m_Material;
			}
			set
			{
				m_Material = value;
				OnValidate();
			}
		}

		public float drawDistance
		{
			get
			{
				return m_DrawDistance;
			}
			set
			{
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				m_DrawDistance = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value > num)) ? num : value))))));
				OnValidate();
			}
		}

		public float fadeScale
		{
			get
			{
				return m_FadeScale;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				m_FadeScale = num4;
				OnValidate();
			}
		}

		public float startAngleFade
		{
			get
			{
				return m_StartAngleFade;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 180f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				m_StartAngleFade = num4;
				OnValidate();
			}
		}

		public float endAngleFade
		{
			get
			{
				return m_EndAngleFade;
			}
			set
			{
				float num = m_StartAngleFade;
				float num5;
				if (!(num > value))
				{
					float num2 = 180f;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num5 = ((value == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(value < num2)) ? num2 : value))))));
				}
				else
				{
					num5 = num;
				}
				m_EndAngleFade = num5;
				OnValidate();
			}
		}

		public global::UnityEngine.Vector2 uvScale
		{
			get
			{
				return m_UVScale;
			}
			set
			{
				m_UVScale = value;
				OnValidate();
			}
		}

		public global::UnityEngine.Vector2 uvBias
		{
			get
			{
				return m_UVBias;
			}
			set
			{
				m_UVBias = value;
				OnValidate();
			}
		}

		public uint renderingLayerMask
		{
			get
			{
				return m_DecalLayerMask;
			}
			set
			{
				m_DecalLayerMask = value;
			}
		}

		public DecalScaleMode scaleMode
		{
			get
			{
				return m_ScaleMode;
			}
			set
			{
				m_ScaleMode = value;
				OnValidate();
			}
		}

		public global::UnityEngine.Vector3 pivot
		{
			get
			{
				return m_Offset;
			}
			set
			{
				m_Offset = value;
				OnValidate();
			}
		}

		public global::UnityEngine.Vector3 size
		{
			get
			{
				return m_Size;
			}
			set
			{
				m_Size = value;
				OnValidate();
			}
		}

		public float fadeFactor
		{
			get
			{
				return m_FadeFactor;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				m_FadeFactor = num4;
				OnValidate();
			}
		}

		internal global::UnityEngine.Vector3 effectiveScale
		{
			get
			{
				if (m_ScaleMode == DecalScaleMode.InheritFromHierarchy)
				{
					return transform.lossyScale;
				}
				return global::UnityEngine.Vector3.one;
			}
		}

		internal global::UnityEngine.Vector3 decalSize
		{
			get
			{
				float y = m_Size.y;
				float z = m_Size.z;
				float x = m_Size.x;
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = z,
					z = y
				};
			}
		}

		internal global::UnityEngine.Vector3 decalOffset
		{
			get
			{
				float y = m_Offset.y;
				float z = m_Offset.z;
				float x = m_Offset.x;
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = -z,
					z = y
				};
			}
		}

		internal global::UnityEngine.Vector4 uvScaleBias
		{
			get
			{
				float x = m_UVScale.x;
				float y = m_UVScale.y;
				float x2 = m_UVBias.x;
				float y2 = m_UVBias.y;
				return new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = x2,
					w = y2
				};
			}
		}

		internal static event DecalProjectorAction onDecalAdd;

		internal static event DecalProjectorAction onDecalRemove;

		internal static event DecalProjectorAction onDecalPropertyChange;

		internal static event global::System.Action onAllDecalPropertyChange;

		internal static event DecalProjectorAction onDecalMaterialChange;

		private void InitMaterial()
		{
			_ = m_Material == null;
		}

		private void OnEnable()
		{
			InitMaterial();
			m_OldMaterial = m_Material;
			DecalProjector.onDecalAdd?.Invoke(this);
		}

		private void OnDisable()
		{
			DecalProjector.onDecalRemove?.Invoke(this);
		}

		internal void OnValidate()
		{
			if (isActiveAndEnabled)
			{
				global::UnityEngine.Material oldMaterial = m_OldMaterial;
				if (m_Material != oldMaterial)
				{
					DecalProjector.onDecalMaterialChange?.Invoke(this);
					m_OldMaterial = m_Material;
				}
				else
				{
					DecalProjector.onDecalPropertyChange?.Invoke(this);
				}
			}
		}

		public bool IsValid()
		{
			if (m_Material == null)
			{
				return false;
			}
			if (m_Material.FindPass("DBufferProjector") == -1)
			{
				if (m_Material.FindPass("DecalProjectorForwardEmissive") != -1)
				{
					return true;
				}
				if (m_Material.FindPass("DecalScreenSpaceProjector") != -1)
				{
					return true;
				}
				return m_Material.FindPass("DecalGBufferProjector") != -1;
			}
			return true;
		}

		internal static void UpdateAllDecalProperties()
		{
			DecalProjector.onAllDecalPropertyChange?.Invoke();
		}

		public DecalProjector()
		{
			m_UVScale.x = 1f;
			m_UVScale.y = 1f;
			m_UVBias.x = 0f;
			m_UVBias.y = 0f;
			m_DecalLayerMask = 1u;
			m_Size.y = 1f;
			m_Size.z = 1f;
			m_Offset.x = 0f;
			m_Offset.y = 0f;
			m_Offset.z = 0.5f;
			m_Size.x = 1f;
			m_FadeFactor = 1f;
		}
	}
}
