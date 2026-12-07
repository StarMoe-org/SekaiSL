using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	internal struct ProbeVolumeBakingProcessSettings
	{
		internal enum SettingsVersion
		{
			Initial = 0,
			ThreadedVirtualOffset = 1,
			Max = 2,
			Current = ThreadedVirtualOffset
		}

		[global::UnityEngine.SerializeField]
		internal SettingsVersion m_Version;

		public ProbeDilationSettings dilationSettings;

		public VirtualOffsetSettings virtualOffsetSettings;

		internal static ProbeVolumeBakingProcessSettings Default
		{
			get
			{
				global::UnityEngine.LayerMask collisionMask = -5;
				return new ProbeVolumeBakingProcessSettings
				{
					m_Version = SettingsVersion.ThreadedVirtualOffset,
					dilationSettings = 
					{
						enableDilation = true,
						dilationDistance = 1f,
						dilationValidityThreshold = 0.25f,
						dilationIterations = 1,
						squaredDistWeighting = true
					},
					virtualOffsetSettings = 
					{
						useVirtualOffset = true,
						outOfGeoOffset = 0.01f,
						searchMultiplier = 0.2f,
						rayOriginBias = -0.001f,
						maxHitsPerRay = 10,
						collisionMask = collisionMask
					}
				};
			}
		}

		internal ProbeVolumeBakingProcessSettings(ProbeDilationSettings dilationSettings, VirtualOffsetSettings virtualOffsetSettings)
		{
			m_Version = SettingsVersion.ThreadedVirtualOffset;
			this.dilationSettings = dilationSettings;
			this.virtualOffsetSettings = virtualOffsetSettings;
		}

		internal void SetDefaults()
		{
			m_Version = SettingsVersion.ThreadedVirtualOffset;
			dilationSettings.enableDilation = true;
			dilationSettings.dilationIterations = 1;
			dilationSettings.squaredDistWeighting = true;
			virtualOffsetSettings.useVirtualOffset = true;
			dilationSettings.dilationDistance = 1f;
			dilationSettings.dilationValidityThreshold = 0.25f;
			virtualOffsetSettings.outOfGeoOffset = 0.01f;
			virtualOffsetSettings.searchMultiplier = 0.2f;
			virtualOffsetSettings.rayOriginBias = -0.001f;
			virtualOffsetSettings.maxHitsPerRay = 10;
			global::UnityEngine.LayerMask collisionMask = -5;
			virtualOffsetSettings.collisionMask = collisionMask;
		}

		internal void Upgrade()
		{
			SettingsVersion version = m_Version;
			if (version != SettingsVersion.ThreadedVirtualOffset)
			{
				if (version <= SettingsVersion.Initial)
				{
					virtualOffsetSettings.rayOriginBias = -0.001f;
					virtualOffsetSettings.maxHitsPerRay = 10;
					global::UnityEngine.LayerMask collisionMask = -5;
					virtualOffsetSettings.collisionMask = collisionMask;
				}
				m_Version = SettingsVersion.ThreadedVirtualOffset;
			}
		}
	}
}
