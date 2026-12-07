using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	internal struct VirtualOffsetSettings
	{
		public bool useVirtualOffset;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float outOfGeoOffset;

		[global::UnityEngine.RangeAttribute(0f, 2f)]
		public float searchMultiplier;

		[global::UnityEngine.RangeAttribute(-0.05f, 0f)]
		public float rayOriginBias;

		[global::UnityEngine.RangeAttribute(4f, 24f)]
		public int maxHitsPerRay;

		public global::UnityEngine.LayerMask collisionMask;

		internal void SetDefaults()
		{
			useVirtualOffset = true;
			outOfGeoOffset = 0.01f;
			searchMultiplier = 0.2f;
			rayOriginBias = -0.001f;
			maxHitsPerRay = 10;
			collisionMask = -5;
		}

		internal void UpgradeFromTo(ProbeVolumeBakingProcessSettings.SettingsVersion from, ProbeVolumeBakingProcessSettings.SettingsVersion to)
		{
			if (from <= ProbeVolumeBakingProcessSettings.SettingsVersion.Initial && to >= ProbeVolumeBakingProcessSettings.SettingsVersion.ThreadedVirtualOffset)
			{
				rayOriginBias = -0.001f;
				maxHitsPerRay = 10;
				collisionMask = -5;
			}
		}
	}
}
