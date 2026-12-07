using System;

namespace UnityEngine.Rendering.Universal
{
	public class DebugDisplaySettingsLighting : global::UnityEngine.Rendering.IDebugDisplaySettingsData, global::UnityEngine.Rendering.IDebugDisplaySettingsQuery
	{
		internal static class Strings
		{
			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip LightingDebugMode = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Lighting Debug Mode",
				tooltip = "Use the drop-down to select which lighting and shadow debug information to overlay on the screen."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip LightingFeatures = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Lighting Features",
				tooltip = "Filter and debug selected lighting features in the system."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip HDRDebugMode = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "HDR Debug Mode",
				tooltip = "Select which HDR brightness debug information to overlay on the screen."
			};
		}

		internal static class WidgetFactory
		{
			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateLightingDebugMode(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.LightingDebugMode;
				enumField.autoEnum = typeof(DebugLightingMode);
				enumField.getter = () => (int)panel.data.lightingDebugMode;
				enumField.setter = (int value) =>
				{
					panel.data.lightingDebugMode = (DebugLightingMode)value;
				};
				enumField.getIndex = () => (int)panel.data.lightingDebugMode;
				enumField.setIndex = (int value) =>
				{
					panel.data.lightingDebugMode = (DebugLightingMode)value;
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateLightingFeatures(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.BitField bitField = new global::UnityEngine.Rendering.DebugUI.BitField();
				bitField.nameAndTooltip = Strings.LightingFeatures;
				bitField.getter = () => panel.data.lightingFeatureFlags;
				bitField.setter = (global::System.Enum value) =>
				{
					DebugDisplaySettingsLighting data = panel.data;
					if (data == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (value == null)
					{
						throw new global::System.NullReferenceException();
					}
					data.lightingFeatureFlags = (DebugLightingFeatureFlags)value;
				};
				bitField.enumType = typeof(DebugLightingFeatureFlags);
				return bitField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateHDRDebugMode(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.HDRDebugMode;
				enumField.autoEnum = typeof(HDRDebugMode);
				enumField.getter = () => (int)panel.data.hdrDebugMode;
				enumField.setter = (int value) =>
				{
					panel.data.hdrDebugMode = (HDRDebugMode)value;
				};
				enumField.getIndex = () => (int)panel.data.hdrDebugMode;
				enumField.setIndex = (int value) =>
				{
					panel.data.hdrDebugMode = (HDRDebugMode)value;
				};
				return enumField;
			}
		}

		[global::UnityEngine.Rendering.DisplayInfoAttribute(name = "Lighting", order = 3)]
		internal class SettingsPanel : global::UnityEngine.Rendering.DebugDisplaySettingsPanel<global::UnityEngine.Rendering.Universal.DebugDisplaySettingsLighting>
		{
			public SettingsPanel(DebugDisplaySettingsLighting data)
				: base(data)
			{
				AddWidget(DebugDisplaySettingsCommon.WidgetFactory.CreateMissingDebugShadersWarning());
				global::UnityEngine.Rendering.DebugUI.Foldout foldout = new global::UnityEngine.Rendering.DebugUI.Foldout
				{
					displayName = "Lighting Debug Modes"
				};
				global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children = foldout.children;
				foldout.flags = global::UnityEngine.Rendering.DebugUI.Flags.FrequentlyUsed;
				foldout.opened = true;
				foldout.isHeader = true;
				children.Add(WidgetFactory.CreateLightingDebugMode(this));
				foldout.children.Add(WidgetFactory.CreateHDRDebugMode(this));
				foldout.children.Add(WidgetFactory.CreateLightingFeatures(this));
				AddWidget(foldout);
			}
		}

		public DebugLightingMode lightingDebugMode { get; set; }

		public DebugLightingFeatureFlags lightingFeatureFlags { get; set; }

		public HDRDebugMode hdrDebugMode { get; set; }

		public bool AreAnySettingsActive
		{
			get
			{
				if (lightingDebugMode == DebugLightingMode.None)
				{
					if (lightingFeatureFlags != DebugLightingFeatureFlags.None)
					{
						return true;
					}
					return hdrDebugMode != HDRDebugMode.None;
				}
				return true;
			}
		}

		public bool IsPostProcessingAllowed => (uint)lightingDebugMode >> 1 << 1 != 4;

		public bool IsLightingActive => true;

		public bool TryGetScreenClearColor(ref global::UnityEngine.Color color)
		{
			return false;
		}

		global::UnityEngine.Rendering.IDebugDisplaySettingsPanelDisposable global::UnityEngine.Rendering.IDebugDisplaySettingsData.CreatePanel()
		{
			return new SettingsPanel(this);
		}
	}
}
