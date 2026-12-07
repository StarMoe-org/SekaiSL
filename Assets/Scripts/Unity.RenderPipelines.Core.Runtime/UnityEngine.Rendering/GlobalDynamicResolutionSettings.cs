using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public struct GlobalDynamicResolutionSettings
	{
		public bool enabled;

		public bool useMipBias;

		public bool enableDLSS;

		public uint DLSSPerfQualitySetting;

		public DynamicResolutionHandler.UpsamplerScheduleType DLSSInjectionPoint;

		public bool DLSSUseOptimalSettings;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float DLSSSharpness;

		public bool fsrOverrideSharpness;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float fsrSharpness;

		public float maxPercentage;

		public float minPercentage;

		public DynamicResolutionType dynResType;

		public DynamicResUpscaleFilter upsampleFilter;

		public bool forceResolution;

		public float forcedPercentage;

		public float lowResTransparencyMinimumThreshold;

		public float rayTracingHalfResThreshold;

		public float lowResSSGIMinimumThreshold;

		public float lowResVolumetricCloudsMinimumThreshold;

		public static GlobalDynamicResolutionSettings NewDefault()
		{
			return new GlobalDynamicResolutionSettings
			{
				DLSSUseOptimalSettings = true,
				DLSSSharpness = 0.5f,
				fsrSharpness = 0.92f,
				maxPercentage = 100f,
				minPercentage = 100f,
				dynResType = DynamicResolutionType.Hardware,
				upsampleFilter = DynamicResUpscaleFilter.CatmullRom,
				forcedPercentage = 100f,
				rayTracingHalfResThreshold = 50f,
				lowResVolumetricCloudsMinimumThreshold = 50f
			};
		}
	}
}
