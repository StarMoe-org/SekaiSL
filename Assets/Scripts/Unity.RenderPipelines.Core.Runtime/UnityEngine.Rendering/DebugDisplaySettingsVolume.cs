using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.Rendering
{
	public class DebugDisplaySettingsVolume : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
	{
		private static class Styles
		{
			public static readonly global::UnityEngine.GUIContent none = new global::UnityEngine.GUIContent("None");

			public static readonly global::UnityEngine.GUIContent editorCamera = new global::UnityEngine.GUIContent("Editor Camera");
		}

		private static class Strings
		{
			public static readonly string none = "None";

			public static readonly string camera = "Camera";

			public static readonly string parameter = "Parameter";

			public static readonly string component = "Component";

			public static readonly string debugViewNotSupported = "N/A";

			public static readonly string parameterNotOverrided = "-";

			public static readonly string volumeInfo = "Volume Info";

			public static readonly string gameObject = "GameObject";

			public static readonly string resultValue = "Result";

			public static readonly string resultValueTooltip = "The interpolated result value of the parameter. This value is used to render the camera.";

			public static readonly string globalDefaultValue = "Graphics Settings";

			public static readonly string globalDefaultValueTooltip = "Default value for this parameter, defined by the Default Volume Profile in Global Settings.";

			public static readonly string qualityLevelValue = "Quality Settings";

			public static readonly string qualityLevelValueTooltip = "Override value for this parameter, defined by the Volume Profile in the current SRP Asset.";

			public static readonly string global = "Global";

			public static readonly string local = "Local";

			public static readonly string volumeProfile = "Volume Profile";
		}

		internal static class WidgetFactory
		{
			private struct VolumeParameterChain
			{
				public DebugUI.Widget.NameAndTooltip nameAndTooltip;

				public VolumeProfile volumeProfile;

				public VolumeComponent volumeComponent;

				public Volume volume;
			}

			private static DebugUI.Value s_EmptyDebugUIValue = new DebugUI.Value
			{
				getter = () => string.Empty
			};

			public static DebugUI.EnumField CreateComponentSelector(SettingsPanel panel, global::System.Action<global::UnityEngine.Rendering.DebugUI.Field<int>, int> refresh)
			{
				global::System.Collections.Generic.List<global::UnityEngine.GUIContent> list = new global::System.Collections.Generic.List<global::UnityEngine.GUIContent>();
				list.Add(Styles.none);
				global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
				list2.Add(0);
				global::System.Collections.Generic.List<(string, global::System.Type)>.Enumerator enumerator = panel.m_Data.volumeDebugSettings.volumeComponentsPathAndType.GetEnumerator();
				int num = 1;
				try
				{
					while (enumerator.MoveNext())
					{
						(string, global::System.Type) current = enumerator.Current;
						global::UnityEngine.GUIContent gUIContent = new global::UnityEngine.GUIContent();
						(gUIContent.text, _) = current;
						list.Add(gUIContent);
						list2.Add(num);
						num++;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				DebugUI.EnumField enumField = new DebugUI.EnumField();
				enumField.displayName = Strings.component;
				enumField.getter = () => panel.m_Data.volumeDebugSettings.selectedComponent;
				enumField.setter = (int value) =>
				{
					panel.m_Data.volumeDebugSettings.selectedComponent = value;
				};
				enumField.enumNames = list.ToArray();
				enumField.enumValues = list2.ToArray();
				enumField.getIndex = () => panel.m_Data.volumeComponentEnumIndex;
				enumField.setIndex = (int value) =>
				{
					panel.m_Data.volumeComponentEnumIndex = value;
				};
				enumField.onValueChanged = refresh;
				return enumField;
			}

			public static DebugUI.ObjectPopupField CreateCameraSelector(SettingsPanel panel, global::System.Action<global::UnityEngine.Rendering.DebugUI.Field<global::UnityEngine.Object>, global::UnityEngine.Object> refresh)
			{
				DebugUI.ObjectPopupField objectPopupField = new DebugUI.ObjectPopupField();
				objectPopupField.displayName = Strings.camera;
				objectPopupField.getter = () => panel.m_Data.volumeDebugSettings.selectedCamera;
				objectPopupField.setter = (global::UnityEngine.Object value) =>
				{
					global::UnityEngine.Camera[] array = panel.m_Data.volumeDebugSettings.cameras.ToArray();
					panel.m_Data.volumeDebugSettings.selectedCameraIndex = global::System.Array.IndexOf(array, (value is null) ? null : (value as global::UnityEngine.Camera));
				};
				objectPopupField.getObjects = () => panel.m_Data.volumeDebugSettings.cameras;
				objectPopupField.onValueChanged = refresh;
				return objectPopupField;
			}

			private static DebugUI.Widget CreateVolumeParameterWidget(string name, bool isResultParameter, VolumeParameter param, global::System.Func<bool> isHiddenCallback = null)
			{
				return new DebugUI.Value();
			}

			private static VolumeComponent GetSelectedVolumeComponent(VolumeProfile profile, global::System.Type selectedType)
			{
				if (!(profile != null))
				{
					return null;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent>.Enumerator enumerator = profile.components.GetEnumerator();
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							flag = enumerator.Current.GetType() == selectedType;
							goto IL_00c7;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00c7:
					if (!flag)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
				return null;
			}

			private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugDisplaySettingsVolume.WidgetFactory.VolumeParameterChain> GetResolutionChain(DebugDisplaySettingsVolume data)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugDisplaySettingsVolume.WidgetFactory.VolumeParameterChain> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugDisplaySettingsVolume.WidgetFactory.VolumeParameterChain>();
				global::System.Type selectedComponentType = data.volumeDebugSettings.selectedComponentType;
				if (!(selectedComponentType == null))
				{
					VolumeManager instance = VolumeManager.instance;
					VolumeStack volumeStack = data.volumeDebugSettings.selectedCameraVolumeStack;
					if (volumeStack == null)
					{
						volumeStack = instance.stack;
					}
					VolumeComponent component = volumeStack.GetComponent(selectedComponentType);
					if (component == null)
					{
						return list;
					}
					string resultValue = Strings.resultValue;
					string resultValueTooltip = Strings.resultValueTooltip;
					list.Add(new VolumeParameterChain
					{
						nameAndTooltip = 
						{
							name = resultValue,
							tooltip = resultValueTooltip
						},
						volumeComponent = component
					});
					Volume[] volumes = data.volumeDebugSettings.GetVolumes();
					if (volumes.Length < 1)
					{
						return list;
					}
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						Volume volume = volumes[(nint)num];
						VolumeProfile volumeProfile = ((!volume.HasInstantiatedProfile()) ? volume.sharedProfile : volume.profile);
						VolumeComponent selectedVolumeComponent = GetSelectedVolumeComponent(volumeProfile, selectedComponentType);
						if (selectedVolumeComponent != null)
						{
							string name = volumeProfile.name;
							string name2 = volumeProfile.name;
							list.Add(new VolumeParameterChain
							{
								nameAndTooltip = 
								{
									name = name,
									tooltip = name2
								},
								volumeProfile = volumeProfile,
								volumeComponent = selectedVolumeComponent,
								volume = volume
							});
						}
						if (num2 + 1 >= volumes.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return list;
				}
				return list;
			}

			public static DebugUI.Table CreateVolumeTable(DebugDisplaySettingsVolume data)
			{
				DebugUI.Table table = new DebugUI.Table();
				table.displayName = Strings.parameter;
				table.isReadOnly = true;
				DebugUI.Table table2 = table;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugDisplaySettingsVolume.WidgetFactory.VolumeParameterChain> resolutionChain = GetResolutionChain(data);
				int count = resolutionChain.Count;
				DebugUI.Table table3 = table2;
				if (count != 0)
				{
					GenerateTableRows(table3, resolutionChain);
					GenerateTableColumns(table2, data, resolutionChain);
					DebugDisplaySettingsVolume debugDisplaySettingsVolume = data;
					float timer = 0f;
					float refreshRate = 0.2f;
					Volume[] volumes = debugDisplaySettingsVolume.volumeDebugSettings.GetVolumes();
					table2.isHiddenCallback = () =>
					{
						float num = timer;
						float deltaTime = global::UnityEngine.Time.deltaTime;
						float num2 = refreshRate;
						timer = num + deltaTime;
						if (num + deltaTime >= num2)
						{
							if (data.volumeDebugSettings.selectedCamera != null)
							{
								SetTableColumnVisibility(data, table2);
								Volume[] volumes2 = data.volumeDebugSettings.GetVolumes();
								if (volumes.SequenceEqual(volumes2))
								{
									timer = 0f;
								}
								else
								{
									volumes = volumes2;
									DebugManager.instance.ReDrawOnScreenDebug();
									timer = 0f;
								}
							}
							else
							{
								timer = 0f;
							}
						}
						return false;
					};
					table3 = table2;
				}
				return table3;
			}

			private static void SetTableColumnVisibility(DebugDisplaySettingsVolume data, DebugUI.Table table)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugDisplaySettingsVolume.WidgetFactory.VolumeParameterChain> resolutionChain = GetResolutionChain(data);
				if (resolutionChain.Count < 2)
				{
					return;
				}
				int num = 1;
				while (true)
				{
					bool visible;
					if (resolutionChain[num].volume != null)
					{
						visible = data.volumeDebugSettings.VolumeHasInfluence(resolutionChain[num].volume);
					}
					else
					{
						bool active = resolutionChain[num].volumeComponent.active;
						if (!active)
						{
							visible = active;
						}
						else
						{
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter>.Enumerator enumerator = resolutionChain[num].volumeComponent.parameterList.GetEnumerator();
							int num2;
							while (true)
							{
								bool overrideState;
								try
								{
									if (enumerator.MoveNext())
									{
										overrideState = enumerator.Current.overrideState;
										goto IL_01ba;
									}
								}
								catch (global::System.Exception ex)
								{
									enumerator.Dispose();
									if (ex == null)
									{
										num2 = 0;
										break;
									}
									throw;
								}
								num2 = 0;
								IL_01f0:
								enumerator.Dispose();
								break;
								IL_01ba:
								if (!overrideState)
								{
									continue;
								}
								num2 = 1;
								goto IL_01f0;
							}
							visible = (num2 & (active ? 1 : 0)) != 0;
						}
					}
					table.SetColumnVisibility(num, visible);
					if (num + 1 >= resolutionChain.Count)
					{
						break;
					}
					num++;
				}
			}

			private static void GenerateTableColumns(DebugUI.Table table, DebugDisplaySettingsVolume data, global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugDisplaySettingsVolume.WidgetFactory.VolumeParameterChain> resolutionChain)
			{
				if (resolutionChain.Count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					VolumeParameterChain chain = resolutionChain[num];
					bool flag = chain.volume != null;
					ObservableList<DebugUI.Widget> children = ((DebugUI.Table.Row)table.children[0]).children;
					DebugUI.Value value = new DebugUI.Value();
					string name = chain.nameAndTooltip.name;
					string tooltip = chain.nameAndTooltip.tooltip;
					value.displayName = name;
					value.tooltip = tooltip;
					if (flag)
					{
						value.getter = () =>
						{
							bool isGlobal = chain.volume.isGlobal;
							return string.Concat(isGlobal ? Strings.global : Strings.local, " (", (data.volumeDebugSettings.GetVolumeWeight(chain.volume) * 100f).ToString(), "%)");
						};
						value.refreshRate = 0.2f;
						children.Add(value);
						ObservableList<DebugUI.Widget> children2 = ((DebugUI.Table.Row)table.children[1]).children;
						DebugUI.ObjectField objectField = new DebugUI.ObjectField();
						objectField.displayName = string.Empty;
						objectField.getter = () => chain.volume;
						children2.Add(objectField);
					}
					else
					{
						value.getter = () => string.Empty;
						children.Add(value);
						((DebugUI.Table.Row)table.children[1]).children.Add(s_EmptyDebugUIValue);
					}
					ObservableList<DebugUI.Widget> children3 = ((DebugUI.Table.Row)table.children[2]).children;
					DebugUI.Widget item;
					if (chain.volumeProfile != null)
					{
						DebugUI.ObjectField objectField2 = new DebugUI.ObjectField();
						objectField2.displayName = string.Empty;
						objectField2.getter = () => chain.volumeProfile;
						item = objectField2;
					}
					else
					{
						item = s_EmptyDebugUIValue;
					}
					children3.Add(item);
					((DebugUI.Table.Row)table.children[3]).children.Add(s_EmptyDebugUIValue);
					VolumeComponent volumeComponent = chain.volumeComponent;
					int num2 = 4;
					while (true)
					{
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter> parameterList = volumeComponent.parameterList;
						if (num2 + -4 >= parameterList.Count)
						{
							break;
						}
						VolumeParameter volumeParameter = parameterList[num2 + -4];
						((DebugUI.Table.Row)table.children[num2]).children.Add(CreateVolumeParameterWidget(null, isResultParameter: false, null));
						volumeComponent = chain.volumeComponent;
						num2++;
					}
					if (num + 1 >= resolutionChain.Count)
					{
						break;
					}
					num++;
				}
			}

			private static void GenerateTableRows(DebugUI.Table table, global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugDisplaySettingsVolume.WidgetFactory.VolumeParameterChain> resolutionChain)
			{
				DebugUI.Table.Row row = new DebugUI.Table.Row();
				row.displayName = Strings.volumeInfo;
				row.opened = true;
				table.children.Add(row);
				DebugUI.Table.Row row2 = new DebugUI.Table.Row();
				row2.displayName = Strings.gameObject;
				table.children.Add(row2);
				DebugUI.Table.Row row3 = new DebugUI.Table.Row();
				row3.displayName = Strings.volumeProfile;
				table.children.Add(row3);
				DebugUI.Table.Row row4 = new DebugUI.Table.Row();
				row4.displayName = string.Empty;
				table.children.Add(row4);
				VolumeParameterChain volumeParameterChain = resolutionChain[0];
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter> parameterList = volumeParameterChain.volumeComponent.parameterList;
				if (0 >= parameterList.Count)
				{
					return;
				}
				int index = 0;
				int num = 0;
				while (true)
				{
					VolumeParameter volumeParameter = parameterList[index];
					string displayName = num.ToString();
					ObservableList<DebugUI.Widget> children = table.children;
					DebugUI.Table.Row row5 = new DebugUI.Table.Row();
					row5.displayName = displayName;
					children.Add(row5);
					parameterList = volumeParameterChain.volumeComponent.parameterList;
					int count = parameterList.Count;
					if (num + 1 < count)
					{
						index = num + 1;
						num++;
						continue;
					}
					break;
				}
			}
		}

		[DisplayInfo(name = "Volume", order = int.MaxValue)]
		internal class SettingsPanel : DebugDisplaySettingsPanel<DebugDisplaySettingsVolume>
		{
			private DebugUI.Table m_VolumeTable;

			public SettingsPanel(DebugDisplaySettingsVolume data)
				: base(data)
			{
				AddWidget(WidgetFactory.CreateComponentSelector(this, (DebugUI.Field<int> _, int __) =>
				{
					Refresh();
				}));
				AddWidget(WidgetFactory.CreateCameraSelector(this, (DebugUI.Field<global::UnityEngine.Object> _, global::UnityEngine.Object __) =>
				{
					Refresh();
				}));
			}

			private void Refresh()
			{
				DebugUI.Panel panel = DebugManager.instance.GetPanel(PanelName);
				if (panel != null)
				{
					DebugUI.Table volumeTable = m_VolumeTable;
					if (volumeTable != null)
					{
						bool flag = panel.children.Remove(volumeTable);
					}
					if (m_Data.volumeDebugSettings.selectedComponent >= 1 && m_Data.volumeDebugSettings.selectedCamera != null)
					{
						m_VolumeTable = WidgetFactory.CreateVolumeTable(m_Data);
						AddWidget(m_VolumeTable);
						panel.children.Add(m_VolumeTable);
						DebugManager.instance.ReDrawOnScreenDebug();
					}
					else if (volumeTable != null)
					{
						DebugManager.instance.ReDrawOnScreenDebug();
					}
				}
			}
		}

		internal int volumeComponentEnumIndex;

		public IVolumeDebugSettings2 volumeDebugSettings { get; }

		public bool AreAnySettingsActive => false;

		public bool IsPostProcessingAllowed => true;

		public bool IsLightingActive => true;

		public DebugDisplaySettingsVolume(IVolumeDebugSettings2 volumeDebugSettings)
		{
			this.volumeDebugSettings = volumeDebugSettings;
		}

		public bool TryGetScreenClearColor(ref global::UnityEngine.Color color)
		{
			return false;
		}

		public IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			return new SettingsPanel(this);
		}
	}
}
