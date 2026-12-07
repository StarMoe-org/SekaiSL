using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	internal struct ProbeDilationSettings
	{
		public bool enableDilation;

		public float dilationDistance;

		public float dilationValidityThreshold;

		public int dilationIterations;

		public bool squaredDistWeighting;

		internal void SetDefaults()
		{
			enableDilation = true;
			dilationIterations = 1;
			dilationDistance = 1f;
			dilationValidityThreshold = 0.25f;
			squaredDistWeighting = true;
		}

		internal void UpgradeFromTo(ProbeVolumeBakingProcessSettings.SettingsVersion from, ProbeVolumeBakingProcessSettings.SettingsVersion to)
		{
		}
	}
}
