using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	public class UniversalRenderPipelineDebugDisplaySettings : global::UnityEngine.Rendering.DebugDisplaySettings<global::UnityEngine.Rendering.Universal.UniversalRenderPipelineDebugDisplaySettings>
	{
		private DebugDisplaySettingsCommon commonSettings { get; set; }

		public DebugDisplaySettingsMaterial materialSettings { get; private set; }

		public DebugDisplaySettingsRendering renderingSettings { get; private set; }

		public DebugDisplaySettingsLighting lightingSettings { get; private set; }

		public global::UnityEngine.Rendering.DebugDisplaySettingsVolume volumeSettings { get; private set; }

		internal DebugDisplayStats displayStats { get; private set; }

		public override bool IsPostProcessingAllowed
		{
			get
			{
				DebugPostProcessingMode postProcessingDebugMode = renderingSettings.postProcessingDebugMode;
				bool flag;
				switch (postProcessingDebugMode)
				{
				case DebugPostProcessingMode.Disabled:
					flag = false;
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException("debugPostProcessingMode", $"Invalid post-processing state {postProcessingDebugMode}");
				case DebugPostProcessingMode.Auto:
				{
					global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.IDebugDisplaySettingsData>.Enumerator enumerator = m_Settings.GetEnumerator();
					flag = true;
					try
					{
						while (enumerator.MoveNext())
						{
							bool isPostProcessingAllowed = enumerator.Current.IsPostProcessingAllowed;
							flag = flag && isPostProcessingAllowed;
						}
					}
					finally
					{
						enumerator.Dispose();
					}
					break;
				}
				case DebugPostProcessingMode.Enabled:
					flag = true;
					break;
				}
				return flag;
			}
		}

		public UniversalRenderPipelineDebugDisplaySettings()
		{
			Reset();
		}

		public override void Reset()
		{
			base.Reset();
			displayStats = Add(new DebugDisplayStats());
			materialSettings = Add(new DebugDisplaySettingsMaterial());
			lightingSettings = Add(new DebugDisplaySettingsLighting());
			renderingSettings = Add(new DebugDisplaySettingsRendering());
			volumeSettings = Add(new global::UnityEngine.Rendering.DebugDisplaySettingsVolume(new UniversalRenderPipelineVolumeDebugSettings()));
			commonSettings = Add(new DebugDisplaySettingsCommon());
		}

		internal void UpdateFrameTiming()
		{
			displayStats?.UpdateFrameTiming();
		}
	}
}
