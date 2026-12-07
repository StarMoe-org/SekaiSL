using System;
using System.Collections.Generic;
using System.Reflection;

namespace UnityEngine.Rendering
{
	public abstract class DebugDisplaySettingsPanel : IDebugDisplaySettingsPanelDisposable, IDebugDisplaySettingsPanel, global::System.IDisposable
	{
		private readonly global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget> m_Widgets = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget>();

		private readonly DisplayInfoAttribute m_DisplayInfo;

		public virtual string PanelName
		{
			get
			{
				string text = m_DisplayInfo?.name;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}
		}

		public virtual int Order => m_DisplayInfo?.order ?? 0;

		public DebugUI.Widget[] Widgets => m_Widgets.ToArray();

		public virtual DebugUI.Flags Flags => DebugUI.Flags.None;

		protected void AddWidget(DebugUI.Widget widget)
		{
			if (widget != null)
			{
				m_Widgets.Add(widget);
				return;
			}
			throw new global::System.ArgumentNullException("widget");
		}

		protected void Clear()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget> widgets = m_Widgets;
			int count = widgets.Count;
			widgets.Clear();
		}

		public void Dispose()
		{
			Clear();
		}

		protected DebugDisplaySettingsPanel()
		{
			m_DisplayInfo = GetType().GetCustomAttribute<DisplayInfoAttribute>();
			if (m_DisplayInfo == null)
			{
				global::UnityEngine.Debug.Log(string.Format("Type {0} should specify the attribute {1}", GetType(), "DisplayInfoAttribute"));
			}
		}
	}
	public abstract class DebugDisplaySettingsPanel<T> : DebugDisplaySettingsPanel where T : IDebugDisplaySettingsData
	{
		internal T m_Data;

		public T data
		{
			get
			{
				return m_Data;
			}
			internal set
			{
				m_Data = value;
			}
		}

		protected DebugDisplaySettingsPanel(T data)
		{
			m_Data = data;
		}
	}
}
