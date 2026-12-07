using System;
using UnityEngine.Animations;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.Serialization;
using UnityEngine.U2D;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.HelpURLAttribute("https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest/index.html?subfolder=/manual/2DLightProperties.html")]
	[global::UnityEngine.AddComponentMenu("Rendering/2D/Light 2D")]
	[global::UnityEngine.Scripting.APIUpdating.MovedFromAttribute("UnityEngine.Experimental.Rendering.Universal")]
	[global::UnityEngine.DisallowMultipleComponent]
	[global::UnityEngine.ExecuteAlways]
	public sealed class Light2D : global::UnityEngine.U2D.Light2DBase, global::UnityEngine.ISerializationCallbackReceiver
	{
		public enum DeprecatedLightType
		{
			Parametric
		}

		public enum LightType
		{
			Parametric,
			Freeform,
			Sprite,
			Point,
			Global
		}

		public enum NormalMapQuality
		{
			Disabled = 2,
			Fast = 0,
			Accurate = 1
		}

		public enum OverlapOperation
		{
			Additive,
			AlphaBlend
		}

		private enum ComponentVersions
		{
			Version_Unserialized,
			Version_1
		}

		private const ComponentVersions k_CurrentComponentVersion = ComponentVersions.Version_1;

		[global::UnityEngine.SerializeField]
		private ComponentVersions m_ComponentVersion;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Animations.NotKeyableAttribute]
		private LightType m_LightType = LightType.Point;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_LightOperationIndex")]
		[global::UnityEngine.SerializeField]
		private int m_BlendStyleIndex;

		[global::UnityEngine.SerializeField]
		private float m_FalloffIntensity;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.ColorUsageAttribute(true)]
		private global::UnityEngine.Color m_Color;

		[global::UnityEngine.SerializeField]
		private float m_Intensity;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_LightVolumeOpacity")]
		[global::UnityEngine.SerializeField]
		private float m_LightVolumeIntensity;

		[global::UnityEngine.SerializeField]
		private bool m_LightVolumeIntensityEnabled;

		[global::UnityEngine.SerializeField]
		private int[] m_ApplyToSortingLayers;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Rendering.ReloadAttribute("Textures/2D/Sparkle.png", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		internal global::UnityEngine.Sprite m_LightCookieSprite;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_LightCookieSprite")]
		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Sprite m_DeprecatedPointLightCookieSprite;

		[global::UnityEngine.SerializeField]
		private int m_LightOrder;

		[global::UnityEngine.SerializeField]
		private bool m_AlphaBlendOnOverlap;

		[global::UnityEngine.SerializeField]
		private OverlapOperation m_OverlapOperation;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_PointLightDistance")]
		[global::UnityEngine.SerializeField]
		private float m_NormalMapDistance;

		[global::UnityEngine.Animations.NotKeyableAttribute]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_PointLightQuality")]
		[global::UnityEngine.SerializeField]
		private NormalMapQuality m_NormalMapQuality;

		[global::UnityEngine.SerializeField]
		private bool m_UseNormalMap;

		[global::UnityEngine.SerializeField]
		private bool m_ShadowIntensityEnabled;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float m_ShadowIntensity;

		[global::UnityEngine.SerializeField]
		private bool m_ShadowVolumeIntensityEnabled;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float m_ShadowVolumeIntensity;

		private global::UnityEngine.Mesh m_Mesh;

		[global::System.NonSerializedAttribute]
		private LightUtility.LightMeshVertex[] m_Vertices;

		[global::System.NonSerializedAttribute]
		private ushort[] m_Triangles;

		private int m_PreviousLightCookieSprite;

		internal global::UnityEngine.Vector3 m_CachedPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Bounds m_LocalBounds;

		internal bool forceUpdate;

		[global::UnityEngine.SerializeField]
		private float m_PointLightInnerAngle;

		[global::UnityEngine.SerializeField]
		private float m_PointLightOuterAngle;

		[global::UnityEngine.SerializeField]
		private float m_PointLightInnerRadius;

		[global::UnityEngine.SerializeField]
		private float m_PointLightOuterRadius;

		[global::UnityEngine.SerializeField]
		private int m_ShapeLightParametricSides;

		[global::UnityEngine.SerializeField]
		private float m_ShapeLightParametricAngleOffset;

		[global::UnityEngine.SerializeField]
		private float m_ShapeLightParametricRadius;

		[global::UnityEngine.SerializeField]
		private float m_ShapeLightFalloffSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 m_ShapeLightFalloffOffset;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3[] m_ShapePath;

		private float m_PreviousShapeLightFalloffSize;

		private int m_PreviousShapeLightParametricSides;

		private float m_PreviousShapeLightParametricAngleOffset;

		private float m_PreviousShapeLightParametricRadius;

		private int m_PreviousShapePathHash;

		private LightType m_PreviousLightType;

		internal LightUtility.LightMeshVertex[] vertices
		{
			get
			{
				return m_Vertices;
			}
			set
			{
				m_Vertices = value;
			}
		}

		internal ushort[] indices
		{
			get
			{
				return m_Triangles;
			}
			set
			{
				m_Triangles = value;
			}
		}

		internal int[] affectedSortingLayers => m_ApplyToSortingLayers;

		private int lightCookieSpriteInstanceID => m_LightCookieSprite?.GetInstanceID() ?? 0;

		internal global::UnityEngine.BoundingSphere boundingSphere { get; private set; }

		internal global::UnityEngine.Mesh lightMesh
		{
			get
			{
				if (null == m_Mesh)
				{
					m_Mesh = new global::UnityEngine.Mesh();
				}
				return m_Mesh;
			}
		}

		internal bool hasCachedMesh
		{
			get
			{
				if (m_Vertices.Length < 2)
				{
					return false;
				}
				return m_Triangles.Length > 1;
			}
		}

		public LightType lightType
		{
			get
			{
				return m_LightType;
			}
			set
			{
				if (m_LightType != value)
				{
					UpdateMesh();
				}
				m_LightType = value;
				Light2DManager.ErrorIfDuplicateGlobalLight(this);
			}
		}

		public int blendStyleIndex
		{
			get
			{
				return m_BlendStyleIndex;
			}
			set
			{
				m_BlendStyleIndex = value;
			}
		}

		public float shadowIntensity
		{
			get
			{
				return m_ShadowIntensity;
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
				m_ShadowIntensity = num4;
			}
		}

		public bool shadowsEnabled
		{
			get
			{
				return m_ShadowIntensityEnabled;
			}
			set
			{
				m_ShadowIntensityEnabled = value;
			}
		}

		public float shadowVolumeIntensity
		{
			get
			{
				return m_ShadowVolumeIntensity;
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
				m_ShadowVolumeIntensity = num4;
			}
		}

		public bool volumetricShadowsEnabled
		{
			get
			{
				return m_ShadowVolumeIntensityEnabled;
			}
			set
			{
				m_ShadowVolumeIntensityEnabled = value;
			}
		}

		public global::UnityEngine.Color color
		{
			get
			{
				return m_Color;
			}
			set
			{
				m_Color = value;
			}
		}

		public float intensity
		{
			get
			{
				return m_Intensity;
			}
			set
			{
				m_Intensity = value;
			}
		}

		[global::System.ObsoleteAttribute]
		public float volumeOpacity => m_LightVolumeIntensity;

		public float volumeIntensity
		{
			get
			{
				return m_LightVolumeIntensity;
			}
			set
			{
				m_LightVolumeIntensity = value;
			}
		}

		public bool volumeIntensityEnabled
		{
			get
			{
				return m_LightVolumeIntensityEnabled;
			}
			set
			{
				m_LightVolumeIntensityEnabled = value;
			}
		}

		public global::UnityEngine.Sprite lightCookieSprite
		{
			get
			{
				return (m_LightType != LightType.Point) ? m_LightCookieSprite : m_DeprecatedPointLightCookieSprite;
			}
			set
			{
				m_LightCookieSprite = value;
			}
		}

		public float falloffIntensity
		{
			get
			{
				return m_FalloffIntensity;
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
				m_FalloffIntensity = num4;
			}
		}

		[global::System.ObsoleteAttribute]
		public bool alphaBlendOnOverlap => m_OverlapOperation == OverlapOperation.AlphaBlend;

		public OverlapOperation overlapOperation
		{
			get
			{
				return m_OverlapOperation;
			}
			set
			{
				m_OverlapOperation = value;
			}
		}

		public int lightOrder
		{
			get
			{
				return m_LightOrder;
			}
			set
			{
				m_LightOrder = value;
			}
		}

		public float normalMapDistance => m_NormalMapDistance;

		public NormalMapQuality normalMapQuality => m_NormalMapQuality;

		public bool renderVolumetricShadows
		{
			get
			{
				if (m_ShadowVolumeIntensityEnabled)
				{
					return m_ShadowVolumeIntensity > 0f;
				}
				return false;
			}
		}

		public float pointLightInnerAngle
		{
			get
			{
				return m_PointLightInnerAngle;
			}
			set
			{
				m_PointLightInnerAngle = value;
			}
		}

		public float pointLightOuterAngle
		{
			get
			{
				return m_PointLightOuterAngle;
			}
			set
			{
				m_PointLightOuterAngle = value;
			}
		}

		public float pointLightInnerRadius
		{
			get
			{
				return m_PointLightInnerRadius;
			}
			set
			{
				m_PointLightInnerRadius = value;
			}
		}

		public float pointLightOuterRadius
		{
			get
			{
				return m_PointLightOuterRadius;
			}
			set
			{
				m_PointLightOuterRadius = value;
			}
		}

		[global::System.ObsoleteAttribute("pointLightDistance has been changed to normalMapDistance", true)]
		public float pointLightDistance => m_NormalMapDistance;

		[global::System.ObsoleteAttribute("pointLightQuality has been changed to normalMapQuality", true)]
		public NormalMapQuality pointLightQuality => m_NormalMapQuality;

		internal bool isPointLight => m_LightType == LightType.Point;

		public int shapeLightParametricSides => m_ShapeLightParametricSides;

		public float shapeLightParametricAngleOffset => m_ShapeLightParametricAngleOffset;

		public float shapeLightParametricRadius
		{
			get
			{
				return m_ShapeLightParametricRadius;
			}
			internal set
			{
				m_ShapeLightParametricRadius = value;
			}
		}

		public float shapeLightFalloffSize
		{
			get
			{
				return m_ShapeLightFalloffSize;
			}
			set
			{
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				m_ShapeLightFalloffSize = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value > num)) ? num : value))))));
			}
		}

		public global::UnityEngine.Vector3[] shapePath
		{
			get
			{
				return m_ShapePath;
			}
			internal set
			{
				m_ShapePath = value;
			}
		}

		internal void MarkForUpdate()
		{
			forceUpdate = true;
		}

		internal void CacheValues()
		{
			m_CachedPosition = transform.position;
		}

		internal int GetTopMostLitLayer()
		{
			global::UnityEngine.SortingLayer[] cachedSortingLayer = Light2DManager.GetCachedSortingLayer();
			int[] applyToSortingLayers = m_ApplyToSortingLayers;
			long num = 0L;
			uint num2 = 0u;
			int result = int.MinValue;
			while (num < applyToSortingLayers.Length)
			{
				int num3 = cachedSortingLayer.Length;
				if (num3 + -1 >= (int)num2)
				{
					if ((uint)(num3 + -1) >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num4 = (uint)(num3 + -1);
					uint num5 = (uint)(num3 + -1);
					while (true)
					{
						if (cachedSortingLayer[(nint)num4].id == m_ApplyToSortingLayers[(nint)num])
						{
							if (num5 >= (uint)cachedSortingLayer.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							result = cachedSortingLayer[(nint)num4].value;
							num2 = num5;
						}
						if ((int)num5 + -1 < (int)num2)
						{
							break;
						}
						if ((uint)((int)num5 + -1) >= (uint)cachedSortingLayer.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num4 = (uint)((int)num5 + -1);
						num5 += uint.MaxValue;
					}
					applyToSortingLayers = m_ApplyToSortingLayers;
				}
				num++;
			}
			return result;
		}

		internal global::UnityEngine.Bounds UpdateSpriteMesh()
		{
			if (m_LightCookieSprite == null)
			{
				if (m_Vertices.Length == 1 && m_Triangles.Length == 1)
				{
					return LightUtility.GenerateSpriteMesh(this, m_LightCookieSprite);
				}
				m_Vertices = new LightUtility.LightMeshVertex[1];
				m_Triangles = new ushort[1];
			}
			return LightUtility.GenerateSpriteMesh(this, m_LightCookieSprite);
		}

		internal void UpdateMesh(bool forceUpdate = false)
		{
			int shapePathHash = LightUtility.GetShapePathHash(m_ShapePath);
			float num = m_ShapeLightParametricRadius;
			float num2 = m_ShapeLightFalloffSize;
			float previousShapeLightFalloffSize = m_PreviousShapeLightFalloffSize;
			float previousShapeLightParametricRadius = m_PreviousShapeLightParametricRadius;
			int num3 = m_ShapeLightParametricSides;
			int previousShapeLightParametricSides = m_PreviousShapeLightParametricSides;
			float num4 = m_ShapeLightParametricAngleOffset;
			float previousShapeLightParametricAngleOffset = m_PreviousShapeLightParametricAngleOffset;
			global::UnityEngine.Sprite sprite = m_LightCookieSprite;
			m_PreviousShapeLightFalloffSize = num2;
			m_PreviousShapeLightParametricRadius = num;
			m_PreviousShapeLightParametricSides = num3;
			m_PreviousShapeLightParametricAngleOffset = num4;
			int num5 = sprite?.GetInstanceID() ?? 0;
			int previousLightCookieSprite = m_PreviousLightCookieSprite;
			int previousShapePathHash = m_PreviousShapePathHash;
			LightType lightType = m_LightType;
			LightType previousLightType = m_PreviousLightType;
			m_PreviousLightCookieSprite = num5;
			m_PreviousShapePathHash = shapePathHash;
			m_PreviousLightType = lightType;
			if ((previousShapeLightFalloffSize != num2 || previousShapeLightParametricRadius != num || previousShapeLightParametricSides != num3 || previousShapeLightParametricAngleOffset != num4 || previousLightCookieSprite != num5 || previousShapePathHash != shapePathHash || previousLightType != lightType || forceUpdate) && (uint)lightType <= 3u)
			{
				m_LocalBounds = lightType switch
				{
					LightType.Point => LightUtility.GenerateParametricMesh(this, 1.412135f, 0f, 0f, 4), 
					LightType.Sprite => UpdateSpriteMesh(), 
					LightType.Freeform => LightUtility.GenerateShapeMesh(this, m_ShapePath, m_ShapeLightFalloffSize), 
					_ => LightUtility.GenerateParametricMesh(this, m_ShapeLightParametricRadius, m_ShapeLightFalloffSize, m_ShapeLightParametricAngleOffset, m_ShapeLightParametricSides), 
				};
			}
		}

		internal void UpdateBoundingSphere()
		{
			LightType lightType = m_LightType;
			global::UnityEngine.Transform transform = base.transform;
			float rad;
			float z;
			float y2;
			float x2;
			if (lightType == LightType.Point)
			{
				global::UnityEngine.Vector3 position = transform.position;
				rad = m_PointLightOuterRadius;
				float x = position.x;
				float y = position.y;
				z = position.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				float z2 = ((global::UnityEngine.Bounds)m_LocalBounds).center.z;
				float z3 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.z;
				float x3 = ((global::UnityEngine.Bounds)m_LocalBounds).center.x;
				float y3 = ((global::UnityEngine.Bounds)m_LocalBounds).center.y;
				float x4 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.x;
				float y4 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.y;
				global::UnityEngine.Vector2 shapeLightFalloffOffset = m_ShapeLightFalloffOffset;
				global::UnityEngine.Vector3 vector = transform.TransformPoint(new global::UnityEngine.Vector3
				{
					x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x3 + x4) ^ ((global::System.BitConverter.SingleToInt32Bits(x3 + x4) ^ global::System.BitConverter.SingleToInt32Bits(x3 + x4 + shapeLightFalloffOffset.x)) & ~((x3 + x4 > x3 + x4 + shapeLightFalloffOffset.x) ? (-1) : 0))),
					y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y3 + y4) ^ ((global::System.BitConverter.SingleToInt32Bits(y3 + y4) ^ global::System.BitConverter.SingleToInt32Bits(y3 + y4 + shapeLightFalloffOffset.y)) & ~((y3 + y4 > y3 + y4 + shapeLightFalloffOffset.y) ? (-1) : 0))),
					z = ((!(z2 + z3 > z2 + z3 + 0f)) ? (z2 + z3 + 0f) : (z2 + z3))
				});
				global::UnityEngine.Transform transform2 = base.transform;
				if (transform2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				float x5 = ((global::UnityEngine.Bounds)m_LocalBounds).center.x;
				float y5 = ((global::UnityEngine.Bounds)m_LocalBounds).center.y;
				float x6 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.x;
				float y6 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.y;
				float z4 = ((global::UnityEngine.Bounds)m_LocalBounds).center.z;
				float z5 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.z;
				global::UnityEngine.Vector2 shapeLightFalloffOffset2 = m_ShapeLightFalloffOffset;
				global::UnityEngine.Vector3 vector2 = transform2.TransformPoint(new global::UnityEngine.Vector3
				{
					x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x5 - x6) ^ ((global::System.BitConverter.SingleToInt32Bits(x5 - x6) ^ global::System.BitConverter.SingleToInt32Bits(x5 - x6 + shapeLightFalloffOffset2.x)) & ~((x5 - x6 + shapeLightFalloffOffset2.x > x5 - x6) ? (-1) : 0))),
					y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y5 - y6) ^ ((global::System.BitConverter.SingleToInt32Bits(y5 - y6) ^ global::System.BitConverter.SingleToInt32Bits(y5 - y6 + shapeLightFalloffOffset2.y)) & ~((y5 - y6 + shapeLightFalloffOffset2.y > y5 - y6) ? (-1) : 0))),
					z = ((!(z4 - z5 < z4 - z5 + 0f)) ? (z4 - z5 + 0f) : (z4 - z5))
				});
				float num = (vector.x + vector2.x) * 0.5f;
				float num2 = (vector.y + vector2.y) * 0.5f;
				float num3 = (vector.z + vector2.z) * 0.5f;
				rad = (float)global::System.Math.Sqrt((vector.z - (vector.z + vector2.z) * 0.5f) * (vector.z - (vector.z + vector2.z) * 0.5f) + ((vector.x - (vector.x + vector2.x) * 0.5f) * (vector.x - (vector.x + vector2.x) * 0.5f) + (vector.y - (vector.y + vector2.y) * 0.5f) * (vector.y - (vector.y + vector2.y) * 0.5f)));
				z = num3;
				y2 = num2;
				x2 = num;
			}
			global::UnityEngine.BoundingSphere boundingSphere = default;
			boundingSphere = new global::UnityEngine.BoundingSphere(new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			}, rad);
			this.boundingSphere = boundingSphere;
		}

		internal bool IsLitLayer(int layer)
		{
			int[] applyToSortingLayers = m_ApplyToSortingLayers;
			if (applyToSortingLayers != null)
			{
				int num = applyToSortingLayers.Length;
				if (num < 1)
				{
					return false;
				}
				long num2 = 0L;
				int num3 = 0;
				int num4;
				while (true)
				{
					num4 = applyToSortingLayers[(nint)num2];
					if (num3 + 1 >= num)
					{
						return num4 == layer;
					}
					if (num4 == layer)
					{
						break;
					}
					num2++;
					num3++;
				}
				return num4 == layer;
			}
			return false;
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
			m_PreviousLightCookieSprite = m_LightCookieSprite?.GetInstanceID() ?? 0;
			Light2DManager.RegisterLight(this);
		}

		private void OnDisable()
		{
			Light2DManager.DeregisterLight(this);
		}

		private void LateUpdate()
		{
			if (m_LightType != LightType.Global)
			{
				UpdateMesh(forceUpdate);
				UpdateBoundingSphere();
				forceUpdate = false;
			}
		}

		public void OnBeforeSerialize()
		{
			m_ComponentVersion = ComponentVersions.Version_1;
		}

		public void OnAfterDeserialize()
		{
			if (m_ComponentVersion == ComponentVersions.Version_Unserialized)
			{
				float num = m_ShadowVolumeIntensity;
				float num2 = m_ShadowIntensity;
				float lightVolumeIntensity = m_LightVolumeIntensity;
				bool useNormalMap = m_UseNormalMap;
				m_ShadowVolumeIntensityEnabled = num > 0f;
				m_ShadowIntensityEnabled = num2 > 0f;
				m_LightVolumeIntensityEnabled = lightVolumeIntensity > 0f;
				NormalMapQuality normalMapQuality = ((!useNormalMap) ? NormalMapQuality.Disabled : m_NormalMapQuality);
				bool flag = m_AlphaBlendOnOverlap;
				m_NormalMapQuality = normalMapQuality;
				m_OverlapOperation = (flag ? OverlapOperation.AlphaBlend : m_OverlapOperation);
				m_ComponentVersion = ComponentVersions.Version_1;
			}
		}

		public void SetShapePath(global::UnityEngine.Vector3[] path)
		{
			m_ShapePath = path;
		}

		public Light2D()
		{
			m_Color.a = 1f;
			m_Intensity = 1f;
			m_LightVolumeIntensity = 1f;
			m_NormalMapDistance = 3f;
			m_NormalMapQuality = NormalMapQuality.Disabled;
			m_ShadowIntensity = 0.75f;
			m_FalloffIntensity = 0.5f;
			m_Color.r = 1f;
			m_Color.g = 1f;
			m_Color.b = 1f;
			m_ShadowVolumeIntensity = 0.75f;
			m_Vertices = new LightUtility.LightMeshVertex[1];
			m_Triangles = new ushort[1];
			m_PointLightOuterRadius = 1f;
			m_ShapeLightParametricSides = 5;
			m_PointLightInnerAngle = 360f;
			m_PointLightOuterAngle = 360f;
			m_ShapeLightParametricRadius = 1f;
			m_ShapeLightFalloffSize = 0.5f;
			m_ShapeLightFalloffOffset = global::UnityEngine.Vector2.zero;
			m_PreviousShapeLightFalloffSize = -1f;
			m_PreviousShapeLightParametricSides = -1;
			m_PreviousShapeLightParametricAngleOffset = -1f;
			m_PreviousShapeLightParametricRadius = -1f;
			m_PreviousShapePathHash = -1;
		}
	}
}
