using System;

namespace UnityEngine.Rendering.Universal
{
	public class DebugDisplaySettingsRendering : global::UnityEngine.Rendering.IDebugDisplaySettingsData, global::UnityEngine.Rendering.IDebugDisplaySettingsQuery
	{
		public enum TaaDebugMode
		{
			None,
			ShowRawFrame,
			ShowRawFrameNoJitter,
			ShowClampedHistory
		}

		private static class Strings
		{
			public const string RangeValidationSettingsContainerName = "Pixel Range Settings";

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip MapOverlays = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Map Overlays",
				tooltip = "Overlays render pipeline textures to validate the scene."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip MapSize = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Map Size",
				tooltip = "Set the size of the render pipeline texture in the scene."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip AdditionalWireframeModes = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Additional Wireframe Modes",
				tooltip = "Debug the scene with additional wireframe shader views that are different from those in the scene view."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip WireframeNotSupportedWarning = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Warning: This platform might not support wireframe rendering.",
				tooltip = "Some platforms, for example, mobile platforms using OpenGL ES and Vulkan, might not support wireframe rendering."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip OverdrawMode = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Overdraw Mode",
				tooltip = "Debug anywhere materials that overdrawn pixels top of each other."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip MaxOverdrawCount = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Max Overdraw Count",
				tooltip = "Maximum overdraw count allowed for a single pixel."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip PostProcessing = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Post-processing",
				tooltip = "Override the controls for Post Processing in the scene."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip MSAA = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "MSAA",
				tooltip = "Use the checkbox to disable MSAA in the scene."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip HDR = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "HDR",
				tooltip = "Use the checkbox to disable High Dynamic Range in the scene."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip TaaDebugMode = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "TAA Debug Mode",
				tooltip = "Choose whether to force TAA to output the raw jittered frame or clamped reprojected history."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip PixelValidationMode = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Pixel Validation Mode",
				tooltip = "Choose between modes that validate pixel on screen."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip Channels = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Channels",
				tooltip = "Choose the texture channel used to validate the scene."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip ValueRangeMin = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Value Range Min",
				tooltip = "Any values set below this field will be considered invalid and will appear red on screen."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip ValueRangeMax = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Value Range Max",
				tooltip = "Any values set above this field will be considered invalid and will appear blue on screen."
			};
		}

		internal static class WidgetFactory
		{
			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateMapOverlays(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.MapOverlays;
				enumField.autoEnum = typeof(DebugFullScreenMode);
				enumField.getter = () => (int)panel.data.fullScreenDebugMode;
				enumField.setter = (int value) =>
				{
					panel.data.fullScreenDebugMode = (DebugFullScreenMode)value;
				};
				enumField.getIndex = () => (int)panel.data.fullScreenDebugMode;
				enumField.setIndex = (int value) =>
				{
					panel.data.fullScreenDebugMode = (DebugFullScreenMode)value;
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateMapOverlaySize(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.Container container = new global::UnityEngine.Rendering.DebugUI.Container();
				global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children = container.children;
				global::UnityEngine.Rendering.DebugUI.IntField intField = new global::UnityEngine.Rendering.DebugUI.IntField();
				intField.nameAndTooltip = Strings.MapSize;
				intField.getter = () => panel.data.fullScreenDebugModeOutputSizeScreenPercent;
				intField.setter = (int value) =>
				{
					panel.data.fullScreenDebugModeOutputSizeScreenPercent = value;
				};
				intField.incStep = 10;
				intField.min = () => 0;
				intField.max = () => 100;
				children.Add(intField);
				return container;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateAdditionalWireframeShaderViews(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.AdditionalWireframeModes;
				enumField.autoEnum = typeof(DebugWireframeMode);
				enumField.getter = () => (int)panel.data.m_WireframeMode;
				enumField.setter = (int value) =>
				{
					DebugDisplaySettingsRendering data = panel.data;
					data.m_WireframeMode = (DebugWireframeMode)value;
					data.sceneOverrideMode = (DebugSceneOverrideMode)(((uint)(value + -1) >= 3u) ? (((data.m_OverdrawMode != DebugOverdrawMode.None) ? 1 : 0) & 1) : (value + 1));
				};
				enumField.getIndex = () => (int)panel.data.m_WireframeMode;
				enumField.setIndex = (int value) =>
				{
					DebugDisplaySettingsRendering data = panel.data;
					data.m_WireframeMode = (DebugWireframeMode)value;
					data.sceneOverrideMode = (DebugSceneOverrideMode)(((uint)(value + -1) >= 3u) ? (((data.m_OverdrawMode != DebugOverdrawMode.None) ? 1 : 0) & 1) : (value + 1));
				};
				enumField.onValueChanged = (global::UnityEngine.Rendering.DebugUI.Field<int> _, int _) =>
				{
					global::UnityEngine.Rendering.DebugManager.instance.ReDrawOnScreenDebug();
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateWireframeNotSupportedWarning(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.MessageBox messageBox = new global::UnityEngine.Rendering.DebugUI.MessageBox();
				messageBox.nameAndTooltip = Strings.WireframeNotSupportedWarning;
				messageBox.style = global::UnityEngine.Rendering.DebugUI.MessageBox.Style.Warning;
				messageBox.isHiddenCallback = () =>
				{
					global::UnityEngine.Rendering.GraphicsDeviceType graphicsDeviceType = global::UnityEngine.SystemInfo.graphicsDeviceType;
					if ((uint)graphicsDeviceType > 21u)
					{
						return true;
					}
					return (((((uint)(1 << (int)graphicsDeviceType) >> 8) & 1) << 8) | ((((uint)(1 << (int)graphicsDeviceType) >> 11) & 1) << 11) | ((((uint)(1 << (int)graphicsDeviceType) >> 21) & 1) << 21)) == 0 || panel.data.m_WireframeMode == DebugWireframeMode.None;
				};
				return messageBox;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateOverdrawMode(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.OverdrawMode;
				enumField.autoEnum = typeof(DebugOverdrawMode);
				enumField.getter = () => (int)panel.data.m_OverdrawMode;
				enumField.setter = (int value) =>
				{
					DebugDisplaySettingsRendering data = panel.data;
					DebugWireframeMode wireframeMode = data.m_WireframeMode;
					data.m_OverdrawMode = (DebugOverdrawMode)value;
					data.sceneOverrideMode = (((uint)(wireframeMode + -1) < 3u) ? ((DebugSceneOverrideMode)(wireframeMode + 1)) : ((DebugSceneOverrideMode)(((value != 0) ? 1 : 0) & 1)));
				};
				enumField.getIndex = () => (int)panel.data.m_OverdrawMode;
				enumField.setIndex = (int value) =>
				{
					DebugDisplaySettingsRendering data = panel.data;
					DebugWireframeMode wireframeMode = data.m_WireframeMode;
					data.m_OverdrawMode = (DebugOverdrawMode)value;
					data.sceneOverrideMode = (((uint)(wireframeMode + -1) < 3u) ? ((DebugSceneOverrideMode)(wireframeMode + 1)) : ((DebugSceneOverrideMode)(((value != 0) ? 1 : 0) & 1)));
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateMaxOverdrawCount(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.Container container = new global::UnityEngine.Rendering.DebugUI.Container();
				container.isHiddenCallback = () => panel.data.m_OverdrawMode == DebugOverdrawMode.None;
				global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children = container.children;
				global::UnityEngine.Rendering.DebugUI.IntField intField = new global::UnityEngine.Rendering.DebugUI.IntField();
				intField.nameAndTooltip = Strings.MaxOverdrawCount;
				intField.getter = () => panel.data.maxOverdrawCount;
				intField.setter = (int value) =>
				{
					panel.data.maxOverdrawCount = value;
				};
				intField.incStep = 10;
				intField.min = () => 1;
				intField.max = () => 500;
				children.Add(intField);
				return container;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreatePostProcessing(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.PostProcessing;
				enumField.autoEnum = typeof(DebugPostProcessingMode);
				enumField.getter = () => (int)panel.data.postProcessingDebugMode;
				enumField.setter = (int value) =>
				{
					panel.data.postProcessingDebugMode = (DebugPostProcessingMode)value;
				};
				enumField.getIndex = () => (int)panel.data.postProcessingDebugMode;
				enumField.setIndex = (int value) =>
				{
					panel.data.postProcessingDebugMode = (DebugPostProcessingMode)value;
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateMSAA(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.BoolField boolField = new global::UnityEngine.Rendering.DebugUI.BoolField();
				boolField.nameAndTooltip = Strings.MSAA;
				boolField.getter = () => panel.data.enableMsaa;
				boolField.setter = (bool value) =>
				{
					panel.data.enableMsaa = value;
				};
				return boolField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateHDR(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.BoolField boolField = new global::UnityEngine.Rendering.DebugUI.BoolField();
				boolField.nameAndTooltip = Strings.HDR;
				boolField.getter = () => panel.data.enableHDR;
				boolField.setter = (bool value) =>
				{
					panel.data.enableHDR = value;
				};
				return boolField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateTaaDebugMode(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.TaaDebugMode;
				enumField.autoEnum = typeof(TaaDebugMode);
				enumField.getter = () => (int)panel.data.taaDebugMode;
				enumField.setter = (int value) =>
				{
					panel.data.taaDebugMode = (TaaDebugMode)value;
				};
				enumField.getIndex = () => (int)panel.data.taaDebugMode;
				enumField.setIndex = (int value) =>
				{
					panel.data.taaDebugMode = (TaaDebugMode)value;
				};
				enumField.onValueChanged = (global::UnityEngine.Rendering.DebugUI.Field<int> _, int _) =>
				{
					global::UnityEngine.Rendering.DebugManager.instance.ReDrawOnScreenDebug();
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreatePixelValidationMode(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.PixelValidationMode;
				enumField.autoEnum = typeof(DebugValidationMode);
				enumField.getter = () => (int)panel.data.validationMode;
				enumField.setter = (int value) =>
				{
					panel.data.validationMode = (DebugValidationMode)value;
				};
				enumField.getIndex = () => (int)panel.data.validationMode;
				enumField.setIndex = (int value) =>
				{
					panel.data.validationMode = (DebugValidationMode)value;
				};
				enumField.onValueChanged = (global::UnityEngine.Rendering.DebugUI.Field<int> _, int _) =>
				{
					global::UnityEngine.Rendering.DebugManager.instance.ReDrawOnScreenDebug();
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreatePixelValidationChannels(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.Channels;
				enumField.autoEnum = typeof(PixelValidationChannels);
				enumField.getter = () => (int)panel.data.validationChannels;
				enumField.setter = (int value) =>
				{
					panel.data.validationChannels = (PixelValidationChannels)value;
				};
				enumField.getIndex = () => (int)panel.data.validationChannels;
				enumField.setIndex = (int value) =>
				{
					panel.data.validationChannels = (PixelValidationChannels)value;
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreatePixelValueRangeMin(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.FloatField floatField = new global::UnityEngine.Rendering.DebugUI.FloatField();
				floatField.nameAndTooltip = Strings.ValueRangeMin;
				floatField.getter = () => panel.data.validationRangeMin;
				floatField.setter = (float value) =>
				{
					panel.data.validationRangeMin = value;
				};
				floatField.incStep = 0.01f;
				return floatField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreatePixelValueRangeMax(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.FloatField floatField = new global::UnityEngine.Rendering.DebugUI.FloatField();
				floatField.nameAndTooltip = Strings.ValueRangeMax;
				floatField.getter = () => panel.data.validationRangeMax;
				floatField.setter = (float value) =>
				{
					panel.data.validationRangeMax = value;
				};
				floatField.incStep = 0.01f;
				return floatField;
			}
		}

		[global::UnityEngine.Rendering.DisplayInfoAttribute(name = "Rendering", order = 1)]
		internal class SettingsPanel : global::UnityEngine.Rendering.DebugDisplaySettingsPanel<global::UnityEngine.Rendering.Universal.DebugDisplaySettingsRendering>
		{
			public SettingsPanel(DebugDisplaySettingsRendering data)
				: base(data)
			{
				AddWidget(DebugDisplaySettingsCommon.WidgetFactory.CreateMissingDebugShadersWarning());
				global::UnityEngine.Rendering.DebugUI.Foldout foldout = new global::UnityEngine.Rendering.DebugUI.Foldout
				{
					displayName = "Rendering Debug"
				};
				global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children = foldout.children;
				foldout.flags = global::UnityEngine.Rendering.DebugUI.Flags.FrequentlyUsed;
				foldout.opened = true;
				foldout.isHeader = true;
				children.Add(WidgetFactory.CreateMapOverlays(this));
				foldout.children.Add(WidgetFactory.CreateMapOverlaySize(this));
				foldout.children.Add(WidgetFactory.CreateHDR(this));
				foldout.children.Add(WidgetFactory.CreateMSAA(this));
				foldout.children.Add(WidgetFactory.CreateTaaDebugMode(this));
				foldout.children.Add(WidgetFactory.CreatePostProcessing(this));
				foldout.children.Add(WidgetFactory.CreateAdditionalWireframeShaderViews(this));
				foldout.children.Add(WidgetFactory.CreateWireframeNotSupportedWarning(this));
				foldout.children.Add(WidgetFactory.CreateOverdrawMode(this));
				foldout.children.Add(WidgetFactory.CreateMaxOverdrawCount(this));
				AddWidget(foldout);
				global::UnityEngine.Rendering.DebugUI.Foldout foldout2 = new global::UnityEngine.Rendering.DebugUI.Foldout
				{
					displayName = "Pixel Validation"
				};
				global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children2 = foldout2.children;
				foldout2.opened = true;
				foldout2.isHeader = true;
				children2.Add(WidgetFactory.CreatePixelValidationMode(this));
				foldout2.children.Add(new global::UnityEngine.Rendering.DebugUI.Container
				{
					displayName = "Pixel Range Settings",
					isHiddenCallback = () => data.validationMode != DebugValidationMode.HighlightOutsideOfRange,
					children = 
					{
						WidgetFactory.CreatePixelValidationChannels(this),
						WidgetFactory.CreatePixelValueRangeMin(this),
						WidgetFactory.CreatePixelValueRangeMax(this)
					}
				});
				AddWidget(foldout2);
			}
		}

		private DebugWireframeMode m_WireframeMode;

		private bool m_Overdraw;

		private DebugOverdrawMode m_OverdrawMode;

		public DebugWireframeMode wireframeMode
		{
			get
			{
				return m_WireframeMode;
			}
			set
			{
				m_WireframeMode = value;
				sceneOverrideMode = (((uint)(value + -1) >= 3u) ? ((DebugSceneOverrideMode)(((m_OverdrawMode != DebugOverdrawMode.None) ? 1 : 0) & 1)) : ((DebugSceneOverrideMode)(value + 1)));
			}
		}

		[global::System.ObsoleteAttribute("overdraw has been deprecated. Use overdrawMode instead.", false)]
		public bool overdraw
		{
			get
			{
				return m_Overdraw;
			}
			set
			{
				DebugWireframeMode debugWireframeMode = m_WireframeMode;
				m_Overdraw = value;
				sceneOverrideMode = (((uint)(debugWireframeMode + -1) >= 3u) ? ((DebugSceneOverrideMode)(((m_OverdrawMode != DebugOverdrawMode.None) ? 1 : 0) & 1)) : ((DebugSceneOverrideMode)(debugWireframeMode + 1)));
			}
		}

		public DebugOverdrawMode overdrawMode
		{
			get
			{
				return m_OverdrawMode;
			}
			set
			{
				DebugWireframeMode debugWireframeMode = m_WireframeMode;
				m_OverdrawMode = value;
				sceneOverrideMode = (((uint)(debugWireframeMode + -1) < 3u) ? ((DebugSceneOverrideMode)(debugWireframeMode + 1)) : ((DebugSceneOverrideMode)(((value != DebugOverdrawMode.None) ? 1 : 0) & 1)));
			}
		}

		public int maxOverdrawCount { get; set; } = 10;

		public DebugFullScreenMode fullScreenDebugMode { get; set; }

		public int fullScreenDebugModeOutputSizeScreenPercent { get; set; } = 50;

		internal DebugSceneOverrideMode sceneOverrideMode { get; set; }

		internal DebugMipInfoMode mipInfoMode { get; set; }

		public DebugPostProcessingMode postProcessingDebugMode { get; set; } = DebugPostProcessingMode.Auto;

		public bool enableMsaa { get; set; } = true;

		public bool enableHDR { get; set; } = true;

		public TaaDebugMode taaDebugMode { get; set; }

		public DebugValidationMode validationMode { get; set; }

		public PixelValidationChannels validationChannels { get; set; }

		public float validationRangeMin { get; set; }

		public float validationRangeMax { get; set; } = 1f;

		public bool AreAnySettingsActive
		{
			get
			{
				if (postProcessingDebugMode == DebugPostProcessingMode.Auto && fullScreenDebugMode == DebugFullScreenMode.None && sceneOverrideMode == DebugSceneOverrideMode.None && mipInfoMode == DebugMipInfoMode.None && validationMode == DebugValidationMode.None && enableMsaa && enableHDR)
				{
					return taaDebugMode != TaaDebugMode.None;
				}
				return true;
			}
		}

		public bool IsPostProcessingAllowed
		{
			get
			{
				if (postProcessingDebugMode != DebugPostProcessingMode.Disabled)
				{
					if (sceneOverrideMode != DebugSceneOverrideMode.None)
					{
						return false;
					}
					return mipInfoMode == DebugMipInfoMode.None;
				}
				return false;
			}
		}

		public bool IsLightingActive
		{
			get
			{
				if (sceneOverrideMode != DebugSceneOverrideMode.None)
				{
					return false;
				}
				return mipInfoMode == DebugMipInfoMode.None;
			}
		}

		private void UpdateDebugSceneOverrideMode()
		{
			DebugWireframeMode debugWireframeMode = m_WireframeMode;
			sceneOverrideMode = (((uint)(debugWireframeMode + -1) >= 3u) ? ((DebugSceneOverrideMode)(((m_OverdrawMode != DebugOverdrawMode.None) ? 1 : 0) & 1)) : ((DebugSceneOverrideMode)(debugWireframeMode + 1)));
		}

		public bool TryGetScreenClearColor(ref global::UnityEngine.Color color)
		{
			DebugSceneOverrideMode debugSceneOverrideMode = sceneOverrideMode;
			if ((uint)debugSceneOverrideMode <= 4u)
			{
				switch (debugSceneOverrideMode)
				{
				default:
					return false;
				case DebugSceneOverrideMode.None:
					return false;
				case DebugSceneOverrideMode.ShadedWireframe:
					return false;
				case DebugSceneOverrideMode.Wireframe:
				case DebugSceneOverrideMode.SolidWireframe:
					color = new global::UnityEngine.Color
					{
						r = 0.1f,
						g = 0.1f,
						b = 0.1f,
						a = 1f
					};
					return true;
				case DebugSceneOverrideMode.Overdraw:
					color = new global::UnityEngine.Color
					{
						a = 1f
					};
					return true;
				}
			}
			throw new global::System.ArgumentOutOfRangeException("color");
		}

		global::UnityEngine.Rendering.IDebugDisplaySettingsPanelDisposable global::UnityEngine.Rendering.IDebugDisplaySettingsData.CreatePanel()
		{
			return new SettingsPanel(this);
		}
	}
}
