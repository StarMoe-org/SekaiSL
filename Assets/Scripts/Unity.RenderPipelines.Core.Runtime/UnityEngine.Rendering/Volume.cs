using System.Collections.Generic;
using UnityEngine.Serialization;

namespace UnityEngine.Rendering
{
	[global::UnityEngine.AddComponentMenu("Miscellaneous/Volume")]
	[global::UnityEngine.ExecuteAlways]
	public class Volume : global::UnityEngine.MonoBehaviour, IVolume
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("isGlobal")]
		[global::UnityEngine.SerializeField]
		private bool m_IsGlobal = true;

		[global::UnityEngine.DelayedAttribute]
		[global::UnityEngine.TooltipAttribute("A value which determines which Volume is being used when Volumes have an equal amount of influence on the Scene. Volumes with a higher priority will override lower ones.")]
		public float priority;

		[global::UnityEngine.TooltipAttribute("Sets the outer distance to start blending from. A value of 0 means no blending and Unity applies the Volume overrides immediately upon entry.")]
		public float blendDistance;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("Sets the total weight of this Volume in the Scene. 0 means no effect and 1 means full effect.")]
		public float weight = 1f;

		public VolumeProfile sharedProfile;

		internal global::System.Collections.Generic.List<global::UnityEngine.Collider> m_Colliders = new global::System.Collections.Generic.List<global::UnityEngine.Collider>();

		private int m_PreviousLayer;

		private float m_PreviousPriority;

		private VolumeProfile m_InternalProfile;

		[global::UnityEngine.TooltipAttribute("When enabled, the Volume is applied to the entire Scene.")]
		public bool isGlobal
		{
			get
			{
				return m_IsGlobal;
			}
			set
			{
				m_IsGlobal = value;
			}
		}

		public VolumeProfile profile
		{
			get
			{
				if (m_InternalProfile == null)
				{
					m_InternalProfile = global::UnityEngine.ScriptableObject.CreateInstance<VolumeProfile>();
					if (sharedProfile != null)
					{
						VolumeProfile volumeProfile = sharedProfile;
						m_InternalProfile.name = volumeProfile.name;
						foreach (VolumeComponent component in sharedProfile.components)
						{
							VolumeComponent item = global::UnityEngine.Object.Instantiate(component);
							m_InternalProfile.components.Add(item);
						}
					}
				}
				return m_InternalProfile;
			}
			set
			{
				m_InternalProfile = value;
			}
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Collider> colliders => m_Colliders;

		internal VolumeProfile profileRef => (!(m_InternalProfile == null)) ? m_InternalProfile : sharedProfile;

		public bool HasInstantiatedProfile()
		{
			return m_InternalProfile != null;
		}

		private void OnEnable()
		{
			m_PreviousLayer = gameObject.layer;
			VolumeManager.instance.Register(this, m_PreviousLayer);
			GetComponents(m_Colliders);
		}

		private void OnDisable()
		{
			VolumeManager.instance.Unregister(this, gameObject.layer);
		}

		private void Update()
		{
			UpdateLayer();
			if (priority != m_PreviousPriority)
			{
				VolumeManager.instance.SetLayerDirty(gameObject.layer);
				m_PreviousPriority = priority;
			}
		}

		internal void UpdateLayer()
		{
			int layer = gameObject.layer;
			if (layer != m_PreviousLayer)
			{
				VolumeManager instance = VolumeManager.instance;
				instance.Unregister(this, m_PreviousLayer);
				instance.Register(this, layer);
				m_PreviousLayer = layer;
			}
		}
	}
}
