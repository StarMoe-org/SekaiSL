using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public class DebugDisplaySettingsUI : IDebugData
	{
		private global::System.Collections.Generic.IEnumerable<global::UnityEngine.Rendering.IDebugDisplaySettingsPanelDisposable> m_DisposablePanels;

		private IDebugDisplaySettings m_Settings;

		private void Reset()
		{
			IDebugDisplaySettings settings = m_Settings;
			if (settings != null)
			{
				settings.Reset();
				UnregisterDebug();
				RegisterDebug(m_Settings);
				DebugManager.instance.refreshEditorRequested = true;
			}
		}

		public void RegisterDebug(IDebugDisplaySettings settings)
		{
			DebugManager debugManager = DebugManager.instance;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.IDebugDisplaySettingsPanelDisposable> panels = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.IDebugDisplaySettingsPanelDisposable>();
			debugManager.RegisterData(this);
			m_Settings = settings;
			m_DisposablePanels = panels;
			global::System.Action<global::UnityEngine.Rendering.IDebugDisplaySettingsData> onExecute = (IDebugDisplaySettingsData data) =>
			{
				IDebugDisplaySettingsPanelDisposable debugDisplaySettingsPanelDisposable = data.CreatePanel();
				DebugUI.Widget[] widgets = debugDisplaySettingsPanelDisposable.Widgets;
				DebugUI.Panel panel = debugManager.GetPanel(debugDisplaySettingsPanelDisposable.PanelName, createIfNull: true, (debugDisplaySettingsPanelDisposable is DebugDisplaySettingsPanel) ? (debugDisplaySettingsPanelDisposable as DebugDisplaySettingsPanel).Order : 0);
				ObservableList<DebugUI.Widget> children = panel.children;
				panel.flags = debugDisplaySettingsPanelDisposable.Flags;
				panels.Add(debugDisplaySettingsPanelDisposable);
				children.Add(widgets);
			};
			m_Settings.ForEach(onExecute);
		}

		public void UnregisterDebug()
		{
			DebugManager instance = DebugManager.instance;
			foreach (IDebugDisplaySettingsPanelDisposable disposablePanel in m_DisposablePanels)
			{
				DebugUI.Widget[] widgets = disposablePanel.Widgets;
				ObservableList<DebugUI.Widget> children = instance.GetPanel(disposablePanel.PanelName, createIfNull: true).children;
				disposablePanel.Dispose();
				int num = children.Remove(widgets);
			}
			m_DisposablePanels = null;
			instance.UnregisterData(this);
		}

		public global::System.Action GetReset()
		{
			return Reset;
		}
	}
}
