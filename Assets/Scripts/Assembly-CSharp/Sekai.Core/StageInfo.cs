using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct StageInfo
	{
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int id;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool overrideTexture;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private PenlightInfo penlightInfo;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private StageDecorationInfo[] stageDecorationInfos;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private bool enableLensFlare;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private bool enableWaterCaustics;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool enableHeightFog;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool enablePlanarReflection;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool enablePlanarReflectionSorting;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool enableEffectDistortion;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool inheritStage;

		private int[] additionalOverrideTextureMusicVideoIds;

		private bool overrideAdditionalStageTexture;

		private StageDecorationInfo[] additionalStageDecorationInfos;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool skipBaseStageLoad;

		public int Id => id;

		public bool OverrideTexture => overrideTexture;

		public PenlightInfo PenlightInfo => penlightInfo;

		public StageDecorationInfo[] StageDecorationInfos => stageDecorationInfos;

		public bool EnableLensFlare => enableLensFlare;

		public bool EnableWaterCaustics => enableWaterCaustics;

		public bool EnableHeightFog => enableHeightFog;

		public bool EnablePlanarReflection => enablePlanarReflection;

		public bool EnablePlanarReflectionSorting => enablePlanarReflectionSorting;

		public bool EnableEffectDistortion => enableEffectDistortion;

		public bool InheritStage => inheritStage;

		public int[] AdditionalOverrideTextureMusicVideoIds
		{
			get
			{
				return additionalOverrideTextureMusicVideoIds;
			}
			set
			{
				additionalOverrideTextureMusicVideoIds = value;
			}
		}

		public bool OverrideAdditionalStageTexture
		{
			get
			{
				return overrideAdditionalStageTexture;
			}
			set
			{
				overrideAdditionalStageTexture = value;
			}
		}

		public StageDecorationInfo[] AdditionalStageDecorationInfos
		{
			get
			{
				return additionalStageDecorationInfos;
			}
			set
			{
				additionalStageDecorationInfos = value;
			}
		}

		public bool SkipBaseStageLoad => skipBaseStageLoad;

		public StageInfo(int id = 1)
		{
			this.id = id;
			overrideTexture = false;
			penlightInfo = default;
			stageDecorationInfos = new StageDecorationInfo[0];
			additionalOverrideTextureMusicVideoIds = null;
			enableLensFlare = false;
			enableWaterCaustics = false;
			enableHeightFog = false;
			enablePlanarReflection = false;
			enablePlanarReflection = false;
			enablePlanarReflectionSorting = false;
			enableEffectDistortion = false;
			inheritStage = false;
			overrideAdditionalStageTexture = false;
			additionalStageDecorationInfos = new StageDecorationInfo[0];
			skipBaseStageLoad = false;
		}

		public StageInfo(int id, bool overrideTexture, PenlightInfo penlightInfo, StageDecorationInfo[] stageDecorationInfos, bool enableLensFlare, bool enableWaterCaustics, bool enableHeightFog, bool enablePlanarReflection, bool enablePlanarReflectionSorting, bool enableEffectDistortion, bool inheritStage, int[] additionalOverrideTextureMusicVideoIds, bool overrideAdditionalStageTexture, StageDecorationInfo[] additionalStageDecorationInfos, bool skipBaseStageLoad = false)
		{
			this.id = id;
			this.penlightInfo = penlightInfo;
			this.overrideTexture = overrideTexture;
			this.stageDecorationInfos = stageDecorationInfos;
			this.enableLensFlare = enableLensFlare;
			this.enableWaterCaustics = enableWaterCaustics;
			this.enableHeightFog = enableHeightFog;
			this.enablePlanarReflection = enablePlanarReflection;
			this.enablePlanarReflectionSorting = enablePlanarReflectionSorting;
			this.enableEffectDistortion = enableEffectDistortion;
			this.inheritStage = inheritStage;
			this.additionalOverrideTextureMusicVideoIds = additionalOverrideTextureMusicVideoIds;
			this.additionalStageDecorationInfos = additionalStageDecorationInfos;
			this.overrideAdditionalStageTexture = overrideAdditionalStageTexture;
			this.skipBaseStageLoad = skipBaseStageLoad;
		}
	}
}
