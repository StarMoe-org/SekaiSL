using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.Scripting.APIUpdating.MovedFromAttribute("UnityEngine.Experimental.Rendering.Universal")]
	[global::UnityEngine.AddComponentMenu("Rendering/2D/Shadow Caster 2D")]
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.DisallowMultipleComponent]
	public class ShadowCaster2D : ShadowCasterGroup2D, global::UnityEngine.ISerializationCallbackReceiver
	{
		public enum ComponentVersions
		{
			Version_Unserialized,
			Version_1
		}

		private const ComponentVersions k_CurrentComponentVersion = ComponentVersions.Version_1;

		[global::UnityEngine.SerializeField]
		private ComponentVersions m_ComponentVersion;

		[global::UnityEngine.SerializeField]
		private bool m_HasRenderer;

		[global::UnityEngine.SerializeField]
		private bool m_UseRendererSilhouette = true;

		[global::UnityEngine.SerializeField]
		private bool m_CastsShadows = true;

		[global::UnityEngine.SerializeField]
		private bool m_SelfShadows;

		[global::UnityEngine.SerializeField]
		private int[] m_ApplyToSortingLayers;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3[] m_ShapePath;

		[global::UnityEngine.SerializeField]
		private int m_ShapePathHash;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Mesh m_Mesh;

		[global::UnityEngine.SerializeField]
		private int m_InstanceId;

		internal ShadowCasterGroup2D m_ShadowCasterGroup;

		internal ShadowCasterGroup2D m_PreviousShadowCasterGroup;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Bounds m_LocalBounds;

		internal global::UnityEngine.BoundingSphere m_BoundingSphere;

		private int m_PreviousShadowGroup;

		private bool m_PreviousCastsShadows = true;

		private int m_PreviousPathHash;

		internal global::UnityEngine.Vector3 m_CachedPosition;

		internal global::UnityEngine.Vector3 m_CachedLossyScale;

		internal global::UnityEngine.Quaternion m_CachedRotation;

		internal global::UnityEngine.Matrix4x4 m_CachedShadowMatrix;

		internal global::UnityEngine.Matrix4x4 m_CachedInverseShadowMatrix;

		internal global::UnityEngine.Matrix4x4 m_CachedLocalToWorldMatrix;

		public global::UnityEngine.Mesh mesh => m_Mesh;

		public global::UnityEngine.Vector3[] shapePath => m_ShapePath;

		internal int shapePathHash
		{
			get
			{
				return m_ShapePathHash;
			}
			set
			{
				m_ShapePathHash = value;
			}
		}

		public bool useRendererSilhouette
		{
			get
			{
				if (m_UseRendererSilhouette)
				{
					return m_HasRenderer;
				}
				return false;
			}
			set
			{
				m_UseRendererSilhouette = value;
			}
		}

		public bool selfShadows
		{
			get
			{
				return m_SelfShadows;
			}
			set
			{
				m_SelfShadows = value;
			}
		}

		public bool castsShadows
		{
			get
			{
				return m_CastsShadows;
			}
			set
			{
				m_CastsShadows = value;
			}
		}

		internal override void CacheValues()
		{
			m_CachedPosition = transform.position;
			m_CachedLossyScale = transform.lossyScale;
			m_CachedShadowMatrix = global::UnityEngine.Matrix4x4.TRS(q: m_CachedRotation = transform.rotation, pos: m_CachedPosition, s: global::UnityEngine.Vector3.one);
			m_CachedInverseShadowMatrix = m_CachedShadowMatrix.inverse;
			m_CachedLocalToWorldMatrix = transform.localToWorldMatrix;
		}

		private static int[] SetDefaultSortingLayers()
		{
			int num = global::UnityEngine.SortingLayer.layers.Length;
			int[] array = new int[num];
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.SortingLayer[] layers = global::UnityEngine.SortingLayer.layers;
					if ((uint)num2 >= (uint)layers.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num2] = layers[(nint)num2].id;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				return array;
			}
			return array;
		}

		internal bool IsLit(Light2D light)
		{
			float x = light.m_CachedPosition.x;
			float x2 = m_BoundingSphere.position.x;
			float y = light.m_CachedPosition.y;
			float z = light.m_CachedPosition.z;
			float y2 = m_BoundingSphere.position.y;
			float z2 = m_BoundingSphere.position.z;
			float radius = light.boundingSphere.radius;
			float radius2 = m_BoundingSphere.radius;
			return (x - x2) * (x - x2) + (y - y2) * (y - y2) + (z - z2) * (z - z2) <= (radius + radius2) * (radius + radius2);
		}

		internal bool IsShadowedLayer(int layer)
		{
			int[] applyToSortingLayers = m_ApplyToSortingLayers;
			if (applyToSortingLayers == null)
			{
				return false;
			}
			return (uint)global::System.Array.IndexOf(applyToSortingLayers, layer) >> 31 == 0;
		}

		private void Awake()
		{
			if (m_ApplyToSortingLayers == null)
			{
				m_ApplyToSortingLayers = SetDefaultSortingLayers();
			}
			global::UnityEngine.Vector3 position = transform.position;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			global::UnityEngine.Renderer component = GetComponent<global::UnityEngine.Renderer>();
			float num;
			float num2;
			float num3;
			float num4;
			if (component != null)
			{
				global::UnityEngine.Bounds bounds = component.bounds;
				float x2 = bounds.center.x;
				float x3 = bounds.extents.x;
				float y2 = bounds.center.y;
				num = bounds.extents.y;
				num2 = y2;
				num3 = x3;
				num4 = x2;
			}
			else
			{
				global::UnityEngine.Collider2D component2 = GetComponent<global::UnityEngine.Collider2D>();
				if (component2 != null)
				{
					global::UnityEngine.Bounds bounds = component2.bounds;
					float x4 = bounds.center.x;
					float x5 = bounds.extents.x;
					float y3 = bounds.center.y;
					num = bounds.extents.y;
					num2 = y3;
					num3 = x5;
					num4 = x4;
				}
				else
				{
					float x6 = position.x;
					float num5 = x * 0.5f;
					float y4 = position.y;
					num = y * 0.5f;
					num2 = y4;
					num3 = num5;
					num4 = x6;
				}
			}
			float num6 = global::UnityEngine.Vector3.zero.x;
			float num7 = global::UnityEngine.Vector3.zero.y;
			global::UnityEngine.Vector3 position2 = transform.position;
			float num8;
			float num9;
			float num10;
			if (transform.lossyScale.x == 0f)
			{
				float x7 = position2.x;
				float y5 = position2.y;
				num8 = position2.z;
				num9 = y5;
				num10 = x7;
			}
			else if (transform.lossyScale.y == 0f)
			{
				float x8 = position2.x;
				float y6 = position2.y;
				num8 = position2.z;
				num9 = y6;
				num10 = x8;
			}
			else
			{
				global::UnityEngine.Vector3 lossyScale = transform.lossyScale;
				global::UnityEngine.Vector3 lossyScale2 = transform.lossyScale;
				global::UnityEngine.Vector3 position3 = transform.position;
				global::UnityEngine.Vector3 position4 = transform.position;
				float num11 = 1f / lossyScale.x;
				float num12 = 1f / lossyScale.x * -position3.x;
				float num13 = 1f / lossyScale2.y;
				float num14 = 1f / lossyScale2.y * -position4.y;
				num8 = 0f;
				num9 = num14;
				num7 = num13;
				num10 = num12;
				num6 = num11;
			}
			global::UnityEngine.Vector3[] array = m_ShapePath;
			if (array == null || array.Length == 0)
			{
				global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[4];
				int num15 = array2.Length;
				array2[0] = new global::UnityEngine.Vector3
				{
					x = (num4 - num3) * num6 + num10,
					y = (num2 - num) * num7 + num9,
					z = num8 + 0f
				};
				if (num15 == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[1] = new global::UnityEngine.Vector3
				{
					x = (num4 - num3) * num6 + num10,
					y = (num2 + num) * num7 + num9,
					z = num8 + 0f
				};
				array2[2] = new global::UnityEngine.Vector3
				{
					x = (num4 + num3) * num6 + num10,
					y = (num2 + num) * num7 + num9,
					z = num8 + 0f
				};
				if (num15 == 3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[3] = new global::UnityEngine.Vector3
				{
					x = (num4 + num3) * num6 + num10,
					y = (num2 - num) * num7 + num9,
					z = num8 + 0f
				};
				m_ShapePath = array2;
			}
		}

		protected void OnEnable()
		{
			if (m_Mesh == null || m_InstanceId != GetInstanceID())
			{
				m_Mesh = new global::UnityEngine.Mesh();
				m_LocalBounds = ShadowUtility.GenerateShadowMesh(m_Mesh, m_ShapePath);
				m_InstanceId = GetInstanceID();
			}
			m_ShadowCasterGroup = null;
		}

		protected void OnDisable()
		{
			ShadowCasterGroup2DManager.RemoveFromShadowCasterGroup(this, m_ShadowCasterGroup);
		}

		public void Update()
		{
			bool hasRenderer = TryGetComponent<global::UnityEngine.Renderer>(out var _);
			int a = m_ShapePathHash;
			m_HasRenderer = hasRenderer;
			if (LightUtility.CheckForChange(a, ref m_PreviousPathHash))
			{
				m_LocalBounds = ShadowUtility.GenerateShadowMesh(m_Mesh, m_ShapePath);
			}
			m_PreviousShadowCasterGroup = m_ShadowCasterGroup;
			if (ShadowCasterGroup2DManager.AddToShadowCasterGroup(this, ref m_ShadowCasterGroup) && m_ShadowCasterGroup != null)
			{
				if (m_PreviousShadowCasterGroup == this)
				{
					ShadowCasterGroup2DManager.RemoveGroup(this);
				}
				ShadowCasterGroup2DManager.RemoveFromShadowCasterGroup(this, m_PreviousShadowCasterGroup);
				if (m_ShadowCasterGroup == this)
				{
					ShadowCasterGroup2DManager.AddGroup(this);
				}
			}
			if (LightUtility.CheckForChange(m_ShadowGroup, ref m_PreviousShadowGroup))
			{
				ShadowCasterGroup2DManager.RemoveGroup(this);
				ShadowCasterGroup2DManager.AddGroup(this);
			}
			if (LightUtility.CheckForChange(m_CastsShadows, ref m_PreviousCastsShadows))
			{
				if (m_CastsShadows)
				{
					ShadowCasterGroup2DManager.AddGroup(this);
				}
				else
				{
					ShadowCasterGroup2DManager.RemoveGroup(this);
				}
			}
			UpdateBoundingSphere();
		}

		public void OnBeforeSerialize()
		{
			m_ComponentVersion = ComponentVersions.Version_1;
		}

		public void OnAfterDeserialize()
		{
			if (m_ComponentVersion == ComponentVersions.Version_Unserialized)
			{
				global::UnityEngine.Bounds localBounds = ShadowUtility.CalculateLocalBounds(m_ShapePath);
				m_ComponentVersion = ComponentVersions.Version_1;
				m_LocalBounds = localBounds;
			}
		}

		private void UpdateBoundingSphere()
		{
			global::UnityEngine.Transform transform = base.transform;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z = ((global::UnityEngine.Bounds)m_LocalBounds).center.z;
			float z2 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.z;
			float x = ((global::UnityEngine.Bounds)m_LocalBounds).center.x;
			float y = ((global::UnityEngine.Bounds)m_LocalBounds).center.y;
			float x2 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.x;
			float y2 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.y;
			global::UnityEngine.Vector3 vector = transform.TransformPoint(new global::UnityEngine.Vector3
			{
				x = x + x2,
				y = y + y2,
				z = z + z2
			});
			global::UnityEngine.Transform transform2 = base.transform;
			if (transform2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z3 = ((global::UnityEngine.Bounds)m_LocalBounds).center.z;
			float z4 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.z;
			float x3 = ((global::UnityEngine.Bounds)m_LocalBounds).center.x;
			float y3 = ((global::UnityEngine.Bounds)m_LocalBounds).center.y;
			float x4 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.x;
			float y4 = ((global::UnityEngine.Bounds)m_LocalBounds).extents.y;
			global::UnityEngine.Vector3 vector2 = transform2.TransformPoint(new global::UnityEngine.Vector3
			{
				x = x3 - x4,
				y = y3 - y4,
				z = z3 - z4
			});
			global::UnityEngine.BoundingSphere boundingSphere = default;
			boundingSphere = new global::UnityEngine.BoundingSphere(new global::UnityEngine.Vector3
			{
				x = (vector.x + vector2.x) * 0.5f,
				y = (vector.y + vector2.y) * 0.5f,
				z = (vector.z + vector2.z) * 0.5f
			}, (float)global::System.Math.Sqrt((vector.z - (vector.z + vector2.z) * 0.5f) * (vector.z - (vector.z + vector2.z) * 0.5f) + ((vector.x - (vector.x + vector2.x) * 0.5f) * (vector.x - (vector.x + vector2.x) * 0.5f) + (vector.y - (vector.y + vector2.y) * 0.5f) * (vector.y - (vector.y + vector2.y) * 0.5f))));
			m_BoundingSphere = boundingSphere;
		}
	}
}
