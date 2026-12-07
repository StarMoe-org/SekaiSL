using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class DebugDisplaySettingsCommon : global::UnityEngine.Rendering.IDebugDisplaySettingsData, global::UnityEngine.Rendering.IDebugDisplaySettingsQuery
	{
		internal static class WidgetFactory
		{
			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateMissingDebugShadersWarning()
			{
				global::UnityEngine.Rendering.DebugUI.MessageBox messageBox = new global::UnityEngine.Rendering.DebugUI.MessageBox();
				messageBox.displayName = "Warning: the debug shader variants are missing. Ensure that the \"Strip Debug Variants\" option is disabled in URP Global Settings.";
				messageBox.style = global::UnityEngine.Rendering.DebugUI.MessageBox.Style.Warning;
				messageBox.isHiddenCallback = () => !(UniversalRenderPipelineGlobalSettings.instance != null) || !UniversalRenderPipelineGlobalSettings.instance.stripDebugVariants;
				return messageBox;
			}
		}

		[global::UnityEngine.Rendering.DisplayInfoAttribute(name = "Frequently Used", order = -1)]
		private class SettingsPanel : global::UnityEngine.Rendering.DebugDisplaySettingsPanel
		{
			private const string k_GoToSectionString = "Go to Section...";

			public override global::UnityEngine.Rendering.DebugUI.Flags Flags => global::UnityEngine.Rendering.DebugUI.Flags.FrequentlyUsed;

			public SettingsPanel()
			{
				AddWidget(WidgetFactory.CreateMissingDebugShadersWarning());
				global::UnityEngine.Rendering.DebugUI.Widget[] items = global::UnityEngine.Rendering.DebugManager.instance.GetItems(global::UnityEngine.Rendering.DebugUI.Flags.FrequentlyUsed);
				if (items.Length < 1)
				{
					return;
				}
				long num = 0L;
				while (true)
				{
					global::UnityEngine.Rendering.DebugUI.Widget widget = items[(nint)num];
					global::UnityEngine.Rendering.DebugUI.Foldout foldout;
					if (widget != null)
					{
						foldout = widget as global::UnityEngine.Rendering.DebugUI.Foldout;
						if (widget is global::UnityEngine.Rendering.DebugUI.Foldout)
						{
							global::UnityEngine.Rendering.DebugUI.Foldout foldout2 = widget as global::UnityEngine.Rendering.DebugUI.Foldout;
						}
					}
					else
					{
						foldout = null;
					}
					global::UnityEngine.Rendering.DebugUI.Foldout foldout3 = foldout;
					if (foldout3 != null)
					{
						if (foldout3.contextMenuItems == null)
						{
							foldout3.contextMenuItems = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Foldout.ContextMenuItem>();
							foldout3 = foldout;
						}
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Foldout.ContextMenuItem> contextMenuItems = foldout3.contextMenuItems;
						global::System.Action action = () =>
						{
							int num2 = global::UnityEngine.Rendering.DebugManager.instance.PanelIndex(foldout.panel.displayName);
							if ((uint)num2 >> 31 << 31 == 0)
							{
								global::UnityEngine.Rendering.DebugManager.instance.RequestEditorWindowPanelIndex(num2);
							}
						};
						contextMenuItems.Add(new global::UnityEngine.Rendering.DebugUI.Foldout.ContextMenuItem
						{
							displayName = "Go to Section...",
							action = action
						});
					}
					AddWidget(widget);
					if (num + 1L >= items.Length)
					{
						break;
					}
					num++;
				}
			}
		}

		public bool AreAnySettingsActive => false;

		public bool IsPostProcessingAllowed => true;

		public bool IsLightingActive => true;

		public bool TryGetScreenClearColor(ref global::UnityEngine.Color _)
		{
			return false;
		}

		public global::UnityEngine.Rendering.IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			return new SettingsPanel();
		}
	}
}
