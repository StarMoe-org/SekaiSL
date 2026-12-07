using System;

namespace UnityEngine.Rendering.Universal
{
	public class DebugDisplaySettingsMaterial : global::UnityEngine.Rendering.IDebugDisplaySettingsData, global::UnityEngine.Rendering.IDebugDisplaySettingsQuery
	{
		public enum AlbedoDebugValidationPreset
		{
			DefaultLuminance,
			BlackAcrylicPaint,
			DarkSoil,
			WornAsphalt,
			DryClaySoil,
			GreenGrass,
			OldConcrete,
			RedClayTile,
			DrySand,
			NewConcrete,
			WhiteAcrylicPaint,
			FreshSnow,
			BlueSky,
			Foliage,
			Custom
		}

		private struct AlbedoDebugValidationPresetData
		{
			public string name;

			public global::UnityEngine.Color color;

			public float minLuminance;

			public float maxLuminance;
		}

		private static class Strings
		{
			public const string AlbedoSettingsContainerName = "Albedo Settings";

			public const string MetallicSettingsContainerName = "Metallic Settings";

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip MaterialOverride = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Material Override",
				tooltip = "Use the drop-down to select a Material property to visualize on every GameObject on screen."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip VertexAttribute = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Vertex Attribute",
				tooltip = "Use the drop-down to select a 3D GameObject attribute, like Texture Coordinates or Vertex Color, to visualize on screen."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip MaterialValidationMode = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Material Validation Mode",
				tooltip = "Debug and validate material properties."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip ValidationPreset = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Validation Preset",
				tooltip = "Validate using a list of preset surfaces and inputs based on real-world surfaces."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip AlbedoCustomColor = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Target Color",
				tooltip = "Custom target color for albedo validation."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip AlbedoMinLuminance = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Min Luminance",
				tooltip = "Any values set below this field are invalid and appear red on screen."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip AlbedoMaxLuminance = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Max Luminance",
				tooltip = "Any values set above this field are invalid and appear blue on screen."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip AlbedoHueTolerance = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Hue Tolerance",
				tooltip = "Validate a material based on a specific hue."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip AlbedoSaturationTolerance = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Saturation Tolerance",
				tooltip = "Validate a material based on a specific Saturation."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip MetallicMinValue = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Min Value",
				tooltip = "Any values set below this field are invalid and appear red on screen."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip MetallicMaxValue = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Max Value",
				tooltip = "Any values set above this field are invalid and appear blue on screen."
			};
		}

		internal static class WidgetFactory
		{
			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateMaterialOverride(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.MaterialOverride;
				enumField.autoEnum = typeof(DebugMaterialMode);
				enumField.getter = () => (int)panel.data.materialDebugMode;
				enumField.setter = (int value) =>
				{
					panel.data.materialDebugMode = (DebugMaterialMode)value;
				};
				enumField.getIndex = () => (int)panel.data.materialDebugMode;
				enumField.setIndex = (int value) =>
				{
					panel.data.materialDebugMode = (DebugMaterialMode)value;
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateVertexAttribute(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.VertexAttribute;
				enumField.autoEnum = typeof(DebugVertexAttributeMode);
				enumField.getter = () => (int)panel.data.vertexAttributeDebugMode;
				enumField.setter = (int value) =>
				{
					panel.data.vertexAttributeDebugMode = (DebugVertexAttributeMode)value;
				};
				enumField.getIndex = () => (int)panel.data.vertexAttributeDebugMode;
				enumField.setIndex = (int value) =>
				{
					panel.data.vertexAttributeDebugMode = (DebugVertexAttributeMode)value;
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateMaterialValidationMode(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.MaterialValidationMode;
				enumField.autoEnum = typeof(DebugMaterialValidationMode);
				enumField.getter = () => (int)panel.data.materialValidationMode;
				enumField.setter = (int value) =>
				{
					panel.data.materialValidationMode = (DebugMaterialValidationMode)value;
				};
				enumField.getIndex = () => (int)panel.data.materialValidationMode;
				enumField.setIndex = (int value) =>
				{
					panel.data.materialValidationMode = (DebugMaterialValidationMode)value;
				};
				enumField.onValueChanged = (global::UnityEngine.Rendering.DebugUI.Field<int> _, int _) =>
				{
					global::UnityEngine.Rendering.DebugManager.instance.ReDrawOnScreenDebug();
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateAlbedoPreset(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField enumField = new global::UnityEngine.Rendering.DebugUI.EnumField();
				enumField.nameAndTooltip = Strings.ValidationPreset;
				enumField.autoEnum = typeof(AlbedoDebugValidationPreset);
				enumField.getter = () => (int)panel.data.m_AlbedoValidationPreset;
				enumField.setter = (int value) =>
				{
					panel.data.albedoValidationPreset = (AlbedoDebugValidationPreset)value;
				};
				enumField.getIndex = () => (int)panel.data.m_AlbedoValidationPreset;
				enumField.setIndex = (int value) =>
				{
					panel.data.albedoValidationPreset = (AlbedoDebugValidationPreset)value;
				};
				enumField.onValueChanged = (global::UnityEngine.Rendering.DebugUI.Field<int> _, int _) =>
				{
					global::UnityEngine.Rendering.DebugManager.instance.ReDrawOnScreenDebug();
				};
				return enumField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateAlbedoCustomColor(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.ColorField colorField = new global::UnityEngine.Rendering.DebugUI.ColorField();
				colorField.nameAndTooltip = Strings.AlbedoCustomColor;
				colorField.getter = () => panel.data.albedoCompareColor;
				colorField.setter = (global::UnityEngine.Color value) =>
				{
					panel.data.albedoCompareColor = value;
				};
				colorField.isHiddenCallback = () => panel.data.m_AlbedoValidationPreset != AlbedoDebugValidationPreset.Custom;
				return colorField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateAlbedoMinLuminance(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.FloatField floatField = new global::UnityEngine.Rendering.DebugUI.FloatField();
				floatField.nameAndTooltip = Strings.AlbedoMinLuminance;
				floatField.getter = () => panel.data.albedoMinLuminance;
				floatField.setter = (float value) =>
				{
					panel.data.albedoMinLuminance = value;
				};
				floatField.incStep = 0.01f;
				return floatField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateAlbedoMaxLuminance(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.FloatField floatField = new global::UnityEngine.Rendering.DebugUI.FloatField();
				floatField.nameAndTooltip = Strings.AlbedoMaxLuminance;
				floatField.getter = () => panel.data.albedoMaxLuminance;
				floatField.setter = (float value) =>
				{
					panel.data.albedoMaxLuminance = value;
				};
				floatField.incStep = 0.01f;
				return floatField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateAlbedoHueTolerance(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.FloatField floatField = new global::UnityEngine.Rendering.DebugUI.FloatField();
				floatField.nameAndTooltip = Strings.AlbedoHueTolerance;
				floatField.getter = () =>
				{
					DebugDisplaySettingsMaterial data = panel.data;
					return (data.m_AlbedoValidationPreset != AlbedoDebugValidationPreset.DefaultLuminance) ? data.m_AlbedoHueTolerance : 1f;
				};
				floatField.setter = (float value) =>
				{
					panel.data.m_AlbedoHueTolerance = value;
				};
				floatField.incStep = 0.01f;
				floatField.isHiddenCallback = () => panel.data.m_AlbedoValidationPreset == AlbedoDebugValidationPreset.DefaultLuminance;
				return floatField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateAlbedoSaturationTolerance(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.FloatField floatField = new global::UnityEngine.Rendering.DebugUI.FloatField();
				floatField.nameAndTooltip = Strings.AlbedoSaturationTolerance;
				floatField.getter = () =>
				{
					DebugDisplaySettingsMaterial data = panel.data;
					return (data.m_AlbedoValidationPreset != AlbedoDebugValidationPreset.DefaultLuminance) ? data.m_AlbedoSaturationTolerance : 1f;
				};
				floatField.setter = (float value) =>
				{
					panel.data.m_AlbedoSaturationTolerance = value;
				};
				floatField.incStep = 0.01f;
				floatField.isHiddenCallback = () => panel.data.m_AlbedoValidationPreset == AlbedoDebugValidationPreset.DefaultLuminance;
				return floatField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateMetallicMinValue(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.FloatField floatField = new global::UnityEngine.Rendering.DebugUI.FloatField();
				floatField.nameAndTooltip = Strings.MetallicMinValue;
				floatField.getter = () => panel.data.metallicMinValue;
				floatField.setter = (float value) =>
				{
					panel.data.metallicMinValue = value;
				};
				floatField.incStep = 0.01f;
				return floatField;
			}

			internal static global::UnityEngine.Rendering.DebugUI.Widget CreateMetallicMaxValue(SettingsPanel panel)
			{
				global::UnityEngine.Rendering.DebugUI.FloatField floatField = new global::UnityEngine.Rendering.DebugUI.FloatField();
				floatField.nameAndTooltip = Strings.MetallicMaxValue;
				floatField.getter = () => panel.data.metallicMaxValue;
				floatField.setter = (float value) =>
				{
					panel.data.metallicMaxValue = value;
				};
				floatField.incStep = 0.01f;
				return floatField;
			}
		}

		[global::UnityEngine.Rendering.DisplayInfoAttribute(name = "Material", order = 2)]
		internal class SettingsPanel : global::UnityEngine.Rendering.DebugDisplaySettingsPanel<global::UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial>
		{
			public SettingsPanel(DebugDisplaySettingsMaterial data)
				: base(data)
			{
				AddWidget(DebugDisplaySettingsCommon.WidgetFactory.CreateMissingDebugShadersWarning());
				global::UnityEngine.Rendering.DebugUI.Foldout foldout = new global::UnityEngine.Rendering.DebugUI.Foldout
				{
					displayName = "Material Filters"
				};
				global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children = foldout.children;
				foldout.flags = global::UnityEngine.Rendering.DebugUI.Flags.FrequentlyUsed;
				foldout.opened = true;
				foldout.isHeader = true;
				children.Add(WidgetFactory.CreateMaterialOverride(this));
				foldout.children.Add(WidgetFactory.CreateVertexAttribute(this));
				AddWidget(foldout);
				global::UnityEngine.Rendering.DebugUI.Foldout foldout2 = new global::UnityEngine.Rendering.DebugUI.Foldout
				{
					displayName = "Material Validation"
				};
				global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children2 = foldout2.children;
				foldout2.opened = true;
				foldout2.isHeader = true;
				children2.Add(WidgetFactory.CreateMaterialValidationMode(this));
				foldout2.children.Add(new global::UnityEngine.Rendering.DebugUI.Container
				{
					displayName = "Albedo Settings",
					isHiddenCallback = () => data.materialValidationMode != DebugMaterialValidationMode.Albedo,
					children = 
					{
						WidgetFactory.CreateAlbedoPreset(this),
						WidgetFactory.CreateAlbedoCustomColor(this),
						WidgetFactory.CreateAlbedoMinLuminance(this),
						WidgetFactory.CreateAlbedoMaxLuminance(this),
						WidgetFactory.CreateAlbedoHueTolerance(this),
						WidgetFactory.CreateAlbedoSaturationTolerance(this)
					}
				});
				foldout2.children.Add(new global::UnityEngine.Rendering.DebugUI.Container
				{
					displayName = "Metallic Settings",
					isHiddenCallback = () => data.materialValidationMode != DebugMaterialValidationMode.Metallic,
					children = 
					{
						WidgetFactory.CreateMetallicMinValue(this),
						WidgetFactory.CreateMetallicMaxValue(this)
					}
				});
				AddWidget(foldout2);
			}
		}

		private AlbedoDebugValidationPresetData[] m_AlbedoDebugValidationPresetData;

		private AlbedoDebugValidationPreset m_AlbedoValidationPreset;

		private float m_AlbedoHueTolerance;

		private float m_AlbedoSaturationTolerance;

		public AlbedoDebugValidationPreset albedoValidationPreset
		{
			get
			{
				return m_AlbedoValidationPreset;
			}
			set
			{
				AlbedoDebugValidationPresetData[] albedoDebugValidationPresetData = m_AlbedoDebugValidationPresetData;
				m_AlbedoValidationPreset = value;
				if ((uint)value >= (uint)albedoDebugValidationPresetData.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float minLuminance = albedoDebugValidationPresetData[(int)value].minLuminance;
				float maxLuminance = albedoDebugValidationPresetData[(int)value].maxLuminance;
				global::UnityEngine.Color color = albedoDebugValidationPresetData[(int)value].color;
				albedoMinLuminance = minLuminance;
				albedoMaxLuminance = maxLuminance;
				albedoCompareColor = color;
			}
		}

		public float albedoMinLuminance { get; set; }

		public float albedoMaxLuminance { get; set; }

		public float albedoHueTolerance
		{
			get
			{
				if (m_AlbedoValidationPreset != AlbedoDebugValidationPreset.DefaultLuminance)
				{
					return m_AlbedoHueTolerance;
				}
				return 1f;
			}
			set
			{
				m_AlbedoHueTolerance = value;
			}
		}

		public float albedoSaturationTolerance
		{
			get
			{
				if (m_AlbedoValidationPreset != AlbedoDebugValidationPreset.DefaultLuminance)
				{
					return m_AlbedoSaturationTolerance;
				}
				return 1f;
			}
			set
			{
				m_AlbedoSaturationTolerance = value;
			}
		}

		public global::UnityEngine.Color albedoCompareColor { get; set; }

		public float metallicMinValue { get; set; }

		public float metallicMaxValue { get; set; }

		public DebugMaterialValidationMode materialValidationMode { get; set; }

		public DebugMaterialMode materialDebugMode { get; set; }

		public DebugVertexAttributeMode vertexAttributeDebugMode { get; set; }

		public bool AreAnySettingsActive
		{
			get
			{
				if (materialDebugMode == DebugMaterialMode.None)
				{
					if (vertexAttributeDebugMode != DebugVertexAttributeMode.None)
					{
						return true;
					}
					return materialValidationMode != DebugMaterialValidationMode.None;
				}
				return true;
			}
		}

		public bool IsPostProcessingAllowed
		{
			get
			{
				if (materialDebugMode == DebugMaterialMode.None)
				{
					if (vertexAttributeDebugMode != DebugVertexAttributeMode.None)
					{
						return false;
					}
					return materialValidationMode == DebugMaterialValidationMode.None;
				}
				return false;
			}
		}

		public bool IsLightingActive
		{
			get
			{
				if (materialDebugMode == DebugMaterialMode.None)
				{
					if (vertexAttributeDebugMode != DebugVertexAttributeMode.None)
					{
						return false;
					}
					return materialValidationMode == DebugMaterialValidationMode.None;
				}
				return false;
			}
		}

		public bool TryGetScreenClearColor(ref global::UnityEngine.Color color)
		{
			return false;
		}

		global::UnityEngine.Rendering.IDebugDisplaySettingsPanelDisposable global::UnityEngine.Rendering.IDebugDisplaySettingsData.CreatePanel()
		{
			return new SettingsPanel(this);
		}

		public DebugDisplaySettingsMaterial()
		{
			AlbedoDebugValidationPresetData[] array = new AlbedoDebugValidationPresetData[15];
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = new AlbedoDebugValidationPresetData
			{
				name = "Default Luminance",
				color = 
				{
					r = 127f / 255f,
					g = 127f / 255f,
					b = 127f / 255f,
					a = 1f
				},
				minLuminance = 0.01f,
				maxLuminance = 0.9f
			};
			if (1u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new AlbedoDebugValidationPresetData
			{
				name = "Black Acrylic Paint",
				color = 
				{
					r = 56f / 255f,
					g = 56f / 255f,
					b = 56f / 255f,
					a = 1f
				},
				minLuminance = 0.03f,
				maxLuminance = 0.07f
			};
			if (2u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[2] = new AlbedoDebugValidationPresetData
			{
				name = "Dark Soil",
				color = 
				{
					r = 1f / 3f,
					g = 61f / 255f,
					b = 49f / 255f,
					a = 1f
				},
				minLuminance = 0.05f,
				maxLuminance = 0.14f
			};
			if (3u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new AlbedoDebugValidationPresetData
			{
				name = "Worn Asphalt",
				color = 
				{
					r = 91f / 255f,
					g = 91f / 255f,
					b = 91f / 255f,
					a = 1f
				},
				minLuminance = 0.1f,
				maxLuminance = 0.15f
			};
			if (4u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[4] = new AlbedoDebugValidationPresetData
			{
				name = "Dry Clay Soil",
				color = 
				{
					r = 137f / 255f,
					g = 120f / 255f,
					b = 0.4f,
					a = 1f
				},
				minLuminance = 0.15f,
				maxLuminance = 0.35f
			};
			if (5u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new AlbedoDebugValidationPresetData
			{
				name = "Green Grass",
				color = 
				{
					r = 123f / 255f,
					g = 131f / 255f,
					b = 74f / 255f,
					a = 1f
				},
				minLuminance = 0.16f,
				maxLuminance = 0.26f
			};
			if (6u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[6] = new AlbedoDebugValidationPresetData
			{
				name = "Old Concrete",
				color = 
				{
					r = 135f / 255f,
					g = 8f / 15f,
					b = 131f / 255f,
					a = 1f
				},
				minLuminance = 0.17f,
				maxLuminance = 0.3f
			};
			if (7u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = new AlbedoDebugValidationPresetData
			{
				name = "Red Clay Tile",
				color = 
				{
					r = 197f / 255f,
					g = 125f / 255f,
					b = 100f / 255f,
					a = 1f
				},
				minLuminance = 0.23f,
				maxLuminance = 0.33f
			};
			if (8u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[8] = new AlbedoDebugValidationPresetData
			{
				name = "Dry Sand",
				color = 
				{
					r = 177f / 255f,
					g = 167f / 255f,
					b = 132f / 255f,
					a = 1f
				},
				minLuminance = 0.2f,
				maxLuminance = 0.45f
			};
			if (9u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[9] = new AlbedoDebugValidationPresetData
			{
				name = "New Concrete",
				color = 
				{
					r = 185f / 255f,
					g = 182f / 255f,
					b = 175f / 255f,
					a = 1f
				},
				minLuminance = 0.32f,
				maxLuminance = 0.55f
			};
			if (10u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[10] = new AlbedoDebugValidationPresetData
			{
				name = "White Acrylic Paint",
				color = 
				{
					r = 227f / 255f,
					g = 227f / 255f,
					b = 227f / 255f,
					a = 1f
				},
				minLuminance = 0.75f,
				maxLuminance = 0.85f
			};
			if (11u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[11] = new AlbedoDebugValidationPresetData
			{
				name = "Fresh Snow",
				color = 
				{
					r = 243f / 255f,
					g = 243f / 255f,
					b = 243f / 255f,
					a = 1f
				},
				minLuminance = 0.85f,
				maxLuminance = 0.95f
			};
			float num = global::UnityEngine.Mathf.GammaToLinearSpace(93f / 255f);
			float num2 = global::UnityEngine.Mathf.GammaToLinearSpace(123f / 255f);
			float num3 = global::UnityEngine.Mathf.GammaToLinearSpace(157f / 255f);
			float num4 = global::UnityEngine.Mathf.GammaToLinearSpace(93f / 255f);
			float num5 = global::UnityEngine.Mathf.GammaToLinearSpace(123f / 255f);
			float num6 = global::UnityEngine.Mathf.GammaToLinearSpace(157f / 255f);
			if (12u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[12] = new AlbedoDebugValidationPresetData
			{
				name = "Blue Sky",
				color = 
				{
					r = 93f / 255f,
					g = 123f / 255f,
					b = 157f / 255f,
					a = 1f
				},
				minLuminance = ((!(((!(num > num2)) ? num2 : num) > num3)) ? num3 : ((!(num > num2)) ? num2 : num)) + -0.05f,
				maxLuminance = ((!(((!(num4 > num5)) ? num5 : num4) > num6)) ? num6 : ((!(num4 > num5)) ? num5 : num4)) + 0.05f
			};
			float num7 = global::UnityEngine.Mathf.GammaToLinearSpace(91f / 255f);
			float num8 = global::UnityEngine.Mathf.GammaToLinearSpace(108f / 255f);
			float num9 = global::UnityEngine.Mathf.GammaToLinearSpace(65f / 255f);
			float num10 = global::UnityEngine.Mathf.GammaToLinearSpace(91f / 255f);
			float num11 = global::UnityEngine.Mathf.GammaToLinearSpace(108f / 255f);
			float num12 = global::UnityEngine.Mathf.GammaToLinearSpace(65f / 255f);
			if (13u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[13] = new AlbedoDebugValidationPresetData
			{
				name = "Foliage",
				color = 
				{
					r = 91f / 255f,
					g = 108f / 255f,
					b = 65f / 255f,
					a = 1f
				},
				minLuminance = ((!(((!(num7 > num8)) ? num8 : num7) > num9)) ? num9 : ((!(num7 > num8)) ? num8 : num7)) + -0.05f,
				maxLuminance = ((!(((!(num10 > num11)) ? num11 : num10) > num12)) ? num12 : ((!(num10 > num11)) ? num11 : num10)) + 0.05f
			};
			if (14u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[14] = new AlbedoDebugValidationPresetData
			{
				name = "Custom",
				color = 
				{
					r = 127f / 255f,
					g = 127f / 255f,
					b = 127f / 255f,
					a = 1f
				},
				minLuminance = 0.01f,
				maxLuminance = 0.9f
			};
			m_AlbedoDebugValidationPresetData = array;
			albedoCompareColor = new global::UnityEngine.Color
			{
				r = 127f / 255f,
				g = 127f / 255f,
				b = 127f / 255f,
				a = 1f
			};
			albedoMinLuminance = 0.01f;
			albedoMaxLuminance = 0.9f;
			m_AlbedoHueTolerance = 0.104f;
			m_AlbedoSaturationTolerance = 0.214f;
			metallicMaxValue = 0.9f;
		}
	}
}
