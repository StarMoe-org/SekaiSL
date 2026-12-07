using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.SceneManagement;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public class ProbeVolumeSceneData : global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::System.SerializableAttribute]
		private struct SerializableBoundItem
		{
			[global::UnityEngine.SerializeField]
			public string sceneGUID;

			[global::UnityEngine.SerializeField]
			public global::UnityEngine.Bounds bounds;
		}

		[global::System.SerializableAttribute]
		private struct SerializableHasPVItem
		{
			[global::UnityEngine.SerializeField]
			public string sceneGUID;

			[global::UnityEngine.SerializeField]
			public bool hasProbeVolumes;
		}

		[global::System.SerializableAttribute]
		private struct SerializablePVProfile
		{
			[global::UnityEngine.SerializeField]
			public string sceneGUID;

			[global::UnityEngine.SerializeField]
			public ProbeReferenceVolumeProfile profile;
		}

		[global::System.SerializableAttribute]
		private struct SerializablePVBakeSettings
		{
			public string sceneGUID;

			public ProbeVolumeBakingProcessSettings settings;
		}

		[global::System.SerializableAttribute]
		internal class BakingSet
		{
			public string name;

			public global::System.Collections.Generic.List<string> sceneGUIDs = new global::System.Collections.Generic.List<string>();

			public ProbeVolumeBakingProcessSettings settings;

			public ProbeReferenceVolumeProfile profile;

			public global::System.Collections.Generic.List<string> lightingScenarios = new global::System.Collections.Generic.List<string>();

			internal string CreateScenario(string name)
			{
				string text;
				if (lightingScenarios.Contains(name))
				{
					int num = 1;
					while (true)
					{
						text = $"{name} ({num})";
						if (!lightingScenarios.Contains(text))
						{
							break;
						}
						num++;
					}
				}
				else
				{
					text = name;
				}
				lightingScenarios.Add(text);
				return text;
			}

			internal bool RemoveScenario(string name)
			{
				return lightingScenarios.Remove(name);
			}
		}

		private static global::System.Reflection.PropertyInfo s_SceneGUID = typeof(global::UnityEngine.SceneManagement.Scene).GetProperty("guid", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.NonPublic);

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializableBoundItem> serializedBounds;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializableHasPVItem> serializedHasVolumes;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializablePVProfile> serializedProfiles;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializablePVBakeSettings> serializedBakeSettings;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.BakingSet> serializedBakingSets;

		internal global::UnityEngine.Object parentAsset;

		internal string parentSceneDataPropertyName;

		public global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Bounds> sceneBounds;

		internal global::System.Collections.Generic.Dictionary<string, bool> hasProbeVolumes;

		internal global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeReferenceVolumeProfile> sceneProfiles;

		internal global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeBakingProcessSettings> sceneBakingSettings;

		internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.BakingSet> bakingSets;

		[global::UnityEngine.SerializeField]
		private string m_LightingScenario = ProbeReferenceVolume.defaultLightingScenario;

		private string m_OtherScenario;

		private float m_ScenarioBlendingFactor;

		internal string lightingScenario => m_LightingScenario;

		internal string otherScenario => m_OtherScenario;

		internal float scenarioBlendingFactor => m_ScenarioBlendingFactor;

		internal static string GetSceneGUID(global::UnityEngine.SceneManagement.Scene scene)
		{
			object value = s_SceneGUID.GetValue(scene);
			if (value != null && !(value is string))
			{
				throw new global::System.InvalidCastException();
			}
			return value as string;
		}

		internal void SetActiveScenario(string scenario)
		{
			if (m_LightingScenario == scenario && m_ScenarioBlendingFactor == 0f)
			{
				return;
			}
			m_LightingScenario = scenario;
			m_OtherScenario = null;
			m_ScenarioBlendingFactor = 0f;
			foreach (ProbeVolumePerSceneData perSceneData in ProbeReferenceVolume.instance.perSceneDataList)
			{
				perSceneData.UpdateActiveScenario(m_LightingScenario, m_OtherScenario);
			}
			bool enableScenarioBlending = ProbeReferenceVolume.instance.enableScenarioBlending;
			ProbeReferenceVolume instance = ProbeReferenceVolume.instance;
			if (enableScenarioBlending)
			{
				instance.ScenarioBlendingChanged(scenarioChanged: true);
			}
			else
			{
				instance.UnloadAllCells();
			}
		}

		internal void BlendLightingScenario(string otherScenario, float blendingFactor)
		{
			if (ProbeReferenceVolume.instance.enableScenarioBlending)
			{
				string text = ((otherScenario == m_LightingScenario) ? null : (string.IsNullOrEmpty(otherScenario) ? null : otherScenario));
				if (text == m_OtherScenario)
				{
					float num = m_ScenarioBlendingFactor;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					float num2;
					if (text == null)
					{
						num2 = 0f;
					}
					else if (!(blendingFactor < 0f))
					{
						float num3 = 1f;
						uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(blendingFactor);
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						num2 = ((blendingFactor == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(blendingFactor < num3)) ? num3 : blendingFactor))))));
					}
					else
					{
						num2 = 0f;
					}
					float num6 = global::System.Math.Abs(num - num2);
					float value;
					if (text == null)
					{
						value = 0f;
					}
					else if (!(blendingFactor < 0f))
					{
						float num7 = 1f;
						uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(blendingFactor);
						uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
						value = ((blendingFactor == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(blendingFactor < num7)) ? num7 : blendingFactor))))));
					}
					else
					{
						value = 0f;
					}
					float num13;
					if (global::System.Math.Abs(value) > global::System.Math.Abs(num))
					{
						float value2;
						if (text == null)
						{
							value2 = 0f;
						}
						else if (!(blendingFactor < 0f))
						{
							float num10 = 1f;
							uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(blendingFactor);
							uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
							value2 = ((blendingFactor == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(blendingFactor < num10)) ? num10 : blendingFactor))))));
						}
						else
						{
							value2 = 0f;
						}
						num13 = global::System.Math.Abs(value2);
					}
					else
					{
						num13 = global::System.Math.Abs(num);
					}
					float num21;
					if (num13 * 1E-06f > epsilon * 8f)
					{
						float value3;
						if (text == null)
						{
							value3 = 0f;
						}
						else if (!(blendingFactor < 0f))
						{
							float num14 = 1f;
							uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(blendingFactor);
							uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
							value3 = ((blendingFactor == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(blendingFactor < num14)) ? num14 : blendingFactor))))));
						}
						else
						{
							value3 = 0f;
						}
						float num20;
						if (global::System.Math.Abs(value3) > global::System.Math.Abs(num))
						{
							float value4;
							if (text == null)
							{
								value4 = 0f;
							}
							else if (!(blendingFactor < 0f))
							{
								float num17 = 1f;
								uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(blendingFactor);
								uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
								value4 = ((blendingFactor == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(blendingFactor < num17)) ? num17 : blendingFactor))))));
							}
							else
							{
								value4 = 0f;
							}
							num20 = global::System.Math.Abs(value4);
						}
						else
						{
							num20 = global::System.Math.Abs(num);
						}
						num21 = num20 * 1E-06f;
					}
					else
					{
						num21 = epsilon * 8f;
					}
					if (num6 < num21)
					{
						return;
					}
				}
				bool flag = text != m_OtherScenario;
				m_OtherScenario = text;
				float num22;
				if (text == null)
				{
					num22 = 0f;
				}
				else if (!(blendingFactor < 0f))
				{
					float num23 = 1f;
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(blendingFactor);
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					num22 = ((blendingFactor == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(blendingFactor < num23)) ? num23 : blendingFactor))))));
				}
				else
				{
					num22 = 0f;
				}
				m_ScenarioBlendingFactor = num22;
				if (flag)
				{
					foreach (ProbeVolumePerSceneData perSceneData in ProbeReferenceVolume.instance.perSceneDataList)
					{
						perSceneData.UpdateActiveScenario(m_LightingScenario, m_OtherScenario);
					}
				}
				ProbeReferenceVolume.instance.ScenarioBlendingChanged(flag);
			}
			else
			{
				global::UnityEngine.Debug.LogError(ProbeBrickBlendingPool.isSupported ? "Blending between lighting scenarios is disabled in the render pipeline settings." : "Blending between lighting scenarios is not supported by this render pipeline.");
			}
		}

		public ProbeVolumeSceneData(global::UnityEngine.Object parentAsset, string parentSceneDataPropertyName)
		{
			this.parentAsset = parentAsset;
			this.parentSceneDataPropertyName = parentSceneDataPropertyName;
			sceneBounds = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Bounds>();
			hasProbeVolumes = new global::System.Collections.Generic.Dictionary<string, bool>();
			sceneProfiles = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeReferenceVolumeProfile>();
			sceneBakingSettings = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeBakingProcessSettings>();
			bakingSets = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.BakingSet>();
			serializedBounds = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializableBoundItem>();
			serializedHasVolumes = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializableHasPVItem>();
			serializedProfiles = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializablePVProfile>();
			serializedBakeSettings = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializablePVBakeSettings>();
			UpdateBakingSets();
		}

		public void SetParentObject(global::UnityEngine.Object parent, string parentSceneDataPropertyName)
		{
			parentAsset = parent;
			this.parentSceneDataPropertyName = parentSceneDataPropertyName;
			UpdateBakingSets();
		}

		public void OnAfterDeserialize()
		{
			if (serializedBounds == null || serializedHasVolumes == null || serializedProfiles == null || serializedBakeSettings == null)
			{
				return;
			}
			sceneBounds = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Bounds>();
			hasProbeVolumes = new global::System.Collections.Generic.Dictionary<string, bool>();
			sceneProfiles = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeReferenceVolumeProfile>();
			sceneBakingSettings = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeBakingProcessSettings>();
			bakingSets = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.BakingSet>();
			foreach (SerializableBoundItem serializedBound in serializedBounds)
			{
				sceneBounds.Add(serializedBound.sceneGUID, serializedBound.bounds);
			}
			foreach (SerializableHasPVItem serializedHasVolume in serializedHasVolumes)
			{
				hasProbeVolumes.Add(serializedHasVolume.sceneGUID, serializedHasVolume.hasProbeVolumes);
			}
			foreach (SerializablePVProfile serializedProfile in serializedProfiles)
			{
				sceneProfiles.Add(serializedProfile.sceneGUID, serializedProfile.profile);
			}
			foreach (SerializablePVBakeSettings serializedBakeSetting in serializedBakeSettings)
			{
				sceneBakingSettings.Add(serializedBakeSetting.sceneGUID, serializedBakeSetting.settings);
			}
			if (string.IsNullOrEmpty(m_LightingScenario))
			{
				m_LightingScenario = ProbeReferenceVolume.defaultLightingScenario;
			}
			foreach (BakingSet serializedBakingSet in serializedBakingSets)
			{
				ProbeVolumeBakingProcessSettings.SettingsVersion version = serializedBakingSet.settings.m_Version;
				if (version != ProbeVolumeBakingProcessSettings.SettingsVersion.ThreadedVirtualOffset)
				{
					if (version <= ProbeVolumeBakingProcessSettings.SettingsVersion.Initial)
					{
						serializedBakingSet.settings.virtualOffsetSettings.rayOriginBias = -0.001f;
						serializedBakingSet.settings.virtualOffsetSettings.maxHitsPerRay = 10;
						global::UnityEngine.LayerMask collisionMask = -5;
						serializedBakingSet.settings.virtualOffsetSettings.collisionMask = collisionMask;
					}
					serializedBakingSet.settings.m_Version = ProbeVolumeBakingProcessSettings.SettingsVersion.ThreadedVirtualOffset;
				}
				bakingSets.Add(serializedBakingSet);
			}
			if (m_OtherScenario == "")
			{
				m_OtherScenario = null;
			}
		}

		private void UpdateBakingSets()
		{
			foreach (BakingSet serializedBakingSet in serializedBakingSets)
			{
				if (serializedBakingSet.profile == null)
				{
					InitializeBakingSet(serializedBakingSet, null);
				}
				if (serializedBakingSet.lightingScenarios.Count == 0)
				{
					InitializeScenarios(serializedBakingSet);
				}
			}
			SyncBakingSetSettings();
		}

		public void OnBeforeSerialize()
		{
			if (sceneBounds == null || hasProbeVolumes == null || sceneBakingSettings == null || sceneProfiles == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializableBoundItem> list = serializedBounds;
			if (list == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializableHasPVItem> list2 = serializedHasVolumes;
			if (list2 == null || serializedBakeSettings == null || serializedProfiles == null || serializedBakingSets == null)
			{
				return;
			}
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list2 = serializedHasVolumes;
			}
			int count2 = list2.Count;
			list2.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializablePVProfile> list3 = serializedProfiles;
			int count3 = list3.Count;
			list3.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.SerializablePVBakeSettings> list4 = serializedBakeSettings;
			int count4 = list4.Count;
			list4.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumeSceneData.BakingSet> list5 = serializedBakingSets;
			int count5 = list5.Count;
			list5.Clear();
			foreach (string key in sceneBounds.Keys)
			{
				global::UnityEngine.Bounds bounds = sceneBounds[key];
				serializedBounds.Add(new SerializableBoundItem
				{
					bounds = bounds,
					sceneGUID = key
				});
			}
			foreach (string key2 in hasProbeVolumes.Keys)
			{
				bool flag = hasProbeVolumes[key2];
				serializedHasVolumes.Add(new SerializableHasPVItem
				{
					sceneGUID = key2,
					hasProbeVolumes = flag
				});
			}
			foreach (string key3 in sceneBakingSettings.Keys)
			{
				ProbeVolumeBakingProcessSettings settings = sceneBakingSettings[key3];
				serializedBakeSettings.Add(new SerializablePVBakeSettings
				{
					settings = settings,
					sceneGUID = key3
				});
			}
			foreach (string key4 in sceneProfiles.Keys)
			{
				ProbeReferenceVolumeProfile profile = sceneProfiles[key4];
				serializedProfiles.Add(new SerializablePVProfile
				{
					sceneGUID = key4,
					profile = profile
				});
			}
			foreach (BakingSet bakingSet in bakingSets)
			{
				serializedBakingSets.Add(bakingSet);
			}
		}

		internal BakingSet CreateNewBakingSet(string name)
		{
			BakingSet bakingSet = new BakingSet();
			InitializeBakingSet(bakingSet, null);
			bakingSets.Add(bakingSet);
			return bakingSet;
		}

		private void InitializeBakingSet(BakingSet set, string name)
		{
			ProbeReferenceVolumeProfile probeReferenceVolumeProfile = global::UnityEngine.ScriptableObject.CreateInstance<ProbeReferenceVolumeProfile>();
			set.name = probeReferenceVolumeProfile.name;
			set.profile = probeReferenceVolumeProfile;
			global::UnityEngine.LayerMask collisionMask = -5;
			set.settings = new ProbeVolumeBakingProcessSettings
			{
				m_Version = ProbeVolumeBakingProcessSettings.SettingsVersion.ThreadedVirtualOffset,
				dilationSettings = 
				{
					enableDilation = true,
					dilationDistance = 1f,
					dilationValidityThreshold = 0.25f,
					dilationIterations = 1,
					squaredDistWeighting = true
				},
				virtualOffsetSettings = 
				{
					useVirtualOffset = true,
					outOfGeoOffset = 0.01f,
					searchMultiplier = 0.2f,
					rayOriginBias = -0.001f,
					maxHitsPerRay = 10,
					collisionMask = collisionMask
				}
			};
			InitializeScenarios(set);
		}

		private void InitializeScenarios(BakingSet set)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(ProbeReferenceVolume.defaultLightingScenario);
			set.lightingScenarios = list;
		}

		internal void SyncBakingSetSettings()
		{
			foreach (BakingSet bakingSet in bakingSets)
			{
				foreach (string sceneGUID in bakingSet.sceneGUIDs)
				{
					ProbeVolumeBakingProcessSettings settings = bakingSet.settings;
					sceneBakingSettings[sceneGUID] = settings;
					sceneProfiles[sceneGUID] = bakingSet.profile;
				}
			}
		}
	}
}
