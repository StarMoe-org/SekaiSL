using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class DebugDisplayStats : global::UnityEngine.Rendering.IDebugDisplaySettingsData, global::UnityEngine.Rendering.IDebugDisplaySettingsQuery
	{
		[global::UnityEngine.Rendering.DisplayInfoAttribute(name = "Display Stats", order = int.MinValue)]
		private class StatsPanel : global::UnityEngine.Rendering.DebugDisplaySettingsPanel
		{
			public override global::UnityEngine.Rendering.DebugUI.Flags Flags => global::UnityEngine.Rendering.DebugUI.Flags.RuntimeOnly;

			public StatsPanel(global::UnityEngine.Rendering.DebugFrameTiming frameTiming)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget>();
				frameTiming.RegisterDebugUI(list);
				foreach (global::UnityEngine.Rendering.DebugUI.Widget item in list)
				{
					AddWidget(item);
				}
			}
		}

		private global::UnityEngine.Rendering.DebugFrameTiming m_DebugFrameTiming = new global::UnityEngine.Rendering.DebugFrameTiming();

		public bool AreAnySettingsActive => false;

		public bool IsPostProcessingAllowed => true;

		public bool IsLightingActive => true;

		public void UpdateFrameTiming()
		{
			m_DebugFrameTiming.UpdateFrameTiming();
		}

		public bool TryGetScreenClearColor(ref global::UnityEngine.Color _)
		{
			return false;
		}

		public global::UnityEngine.Rendering.IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			return new StatsPanel(m_DebugFrameTiming);
		}
	}
}
