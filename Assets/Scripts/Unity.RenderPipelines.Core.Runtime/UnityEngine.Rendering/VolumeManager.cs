using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Rendering
{
	public sealed class VolumeManager
	{
		private static readonly global::System.Lazy<global::UnityEngine.Rendering.VolumeManager> s_Instance = new global::System.Lazy<global::UnityEngine.Rendering.VolumeManager>(() => new VolumeManager());

		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<(string, global::System.Type)>> s_SupportedVolumeComponentsForRenderPipeline = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<(string, global::System.Type)>>();

		private const int k_MaxLayerCount = 32;

		private readonly global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>> m_SortedVolumes;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume> m_Volumes;

		private readonly global::System.Collections.Generic.Dictionary<int, bool> m_SortNeeded;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> m_ComponentsDefaultState;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Collider> m_TempColliders;

		private VolumeStack m_DefaultStack;

		public static VolumeManager instance => s_Instance.Value;

		public VolumeStack stack { get; set; }

		[global::System.ObsoleteAttribute("Please use baseComponentTypeArray instead.")]
		public global::System.Collections.Generic.IEnumerable<global::System.Type> baseComponentTypes
		{
			get
			{
				return baseComponentTypeArray;
			}
			private set
			{
				baseComponentTypeArray = value.ToArray();
			}
		}

		public global::System.Type[] baseComponentTypeArray { get; private set; }

		internal static global::System.Collections.Generic.List<(string, global::System.Type)> GetSupportedVolumeComponents(global::System.Type currentPipelineType)
		{
			global::System.Collections.Generic.List<(string, global::System.Type)> list;
			if (s_SupportedVolumeComponentsForRenderPipeline.TryGetValue(currentPipelineType, out var value))
			{
				list = value;
			}
			else
			{
				list = FilterVolumeComponentTypes(instance.baseComponentTypeArray, currentPipelineType);
				s_SupportedVolumeComponentsForRenderPipeline[currentPipelineType] = list;
			}
			return list;
		}

		private static global::System.Collections.Generic.List<(string, global::System.Type)> FilterVolumeComponentTypes(global::System.Type[] types, global::System.Type currentPipelineType)
		{
			global::System.Collections.Generic.List<(string, global::System.Type)> list = new global::System.Collections.Generic.List<(string, global::System.Type)>();
			if (types.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::System.Type type = types[(nint)num];
					string text = string.Empty;
					object[] customAttributes = type.GetCustomAttributes(inherit: false);
					bool flag;
					if (customAttributes.Length >= 1)
					{
						long num3 = 0L;
						flag = false;
						while (true)
						{
							object obj = customAttributes[(nint)num3];
							if (obj != null)
							{
								if (obj is VolumeComponentMenu)
								{
									text = (obj as VolumeComponentMenu).menu;
									if (obj is VolumeComponentMenuForRenderPipeline)
									{
										bool flag2 = (obj as VolumeComponentMenuForRenderPipeline).pipelineTypes.Contains(currentPipelineType);
										flag = flag || !flag2;
									}
								}
								else if (obj is global::UnityEngine.HideInInspector || obj is global::System.ObsoleteAttribute)
								{
									flag = true;
								}
							}
							if (num3 + 1L >= customAttributes.Length)
							{
								break;
							}
							num3++;
						}
					}
					else
					{
						flag = false;
					}
					if (!flag)
					{
						if (string.IsNullOrEmpty(text))
						{
							text = type.Name;
						}
						(string, global::System.Type) tuple = default;
						list.Add((text, type));
					}
					if (num2 + 1 >= types.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			return list.OrderBy(((string, global::System.Type) i) => i.Item1).ToList();
		}

		internal VolumeComponent GetDefaultVolumeComponent(global::System.Type volumeComponentType)
		{
			foreach (VolumeComponent item in m_ComponentsDefaultState)
			{
				if (!(item.GetType() == volumeComponentType))
				{
					continue;
				}
				return item;
			}
			return null;
		}

		private VolumeManager()
		{
			m_SortedVolumes = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>>();
			m_Volumes = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>();
			m_SortNeeded = new global::System.Collections.Generic.Dictionary<int, bool>();
			m_TempColliders = new global::System.Collections.Generic.List<global::UnityEngine.Collider>(8);
			m_ComponentsDefaultState = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent>();
			ReloadBaseTypes();
			m_DefaultStack = CreateStack();
			stack = m_DefaultStack;
		}

		public VolumeStack CreateStack()
		{
			VolumeStack volumeStack = new VolumeStack();
			volumeStack.Reload(m_ComponentsDefaultState);
			return volumeStack;
		}

		public void ResetMainStack()
		{
			stack = m_DefaultStack;
		}

		public void DestroyStack(VolumeStack stack)
		{
			stack.Clear();
		}

		private void ReloadBaseTypes()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> componentsDefaultState = m_ComponentsDefaultState;
			int count = componentsDefaultState.Count;
			componentsDefaultState.Clear();
			baseComponentTypeArray = (from t in CoreUtils.GetAllTypesDerivedFrom<VolumeComponent>()
				where !t.IsAbstract
				select t).ToArray();
			global::System.Type[] array = baseComponentTypeArray;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::System.Type type = array[(nint)num];
				global::System.Reflection.MethodInfo method = type.GetMethod("Init", global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
				if (method is not null)
				{
					object obj = method.Invoke(null, null);
				}
				global::UnityEngine.ScriptableObject scriptableObject = global::UnityEngine.ScriptableObject.CreateInstance(type);
				if (scriptableObject is not null)
				{
					bool flag = scriptableObject is VolumeComponent;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					VolumeComponent volumeComponent = scriptableObject as VolumeComponent;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				m_ComponentsDefaultState.Add(scriptableObject as VolumeComponent);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Register(Volume volume, int layer)
		{
			if (m_Volumes.Contains(volume))
			{
				return;
			}
			m_Volumes.Add(volume);
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>> sortedVolume in m_SortedVolumes)
			{
				if (((1 << layer) & sortedVolume.Key) != 0 && !sortedVolume.Value.Contains(volume))
				{
					sortedVolume.Value.Add(volume);
				}
			}
			SetLayerDirty(layer);
		}

		public void Unregister(Volume volume, int layer)
		{
			if (!m_Volumes.Remove(volume))
			{
				return;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>> sortedVolume in m_SortedVolumes)
			{
				if (((1 << layer) & sortedVolume.Key) != 0)
				{
					bool flag = sortedVolume.Value.Remove(volume);
				}
			}
		}

		public bool IsComponentActiveInMask<T>(global::UnityEngine.LayerMask layerMask) where T : VolumeComponent
		{
			int value = ((global::UnityEngine.LayerMask)layerMask).value;
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>>.Enumerator enumerator = m_SortedVolumes.GetEnumerator();
			bool flag = false;
			int num;
			try
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						num = 7;
						break;
					}
					global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>> current = enumerator.Current;
					if (value != current.Key)
					{
						continue;
					}
					using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>.Enumerator enumerator2 = current.Value.GetEnumerator())
					{
						while (true)
						{
							if (!enumerator2.MoveNext())
							{
								num = 2;
								break;
							}
							Volume current2 = enumerator2.Current;
							if (!current2.enabled || current2.profileRef == null || !current2.profileRef.TryGet<T>(out var component) || !component.active)
							{
								continue;
							}
							num = 6;
							flag = true;
							break;
						}
					}
					if ((num | 2) == 2)
					{
						continue;
					}
					break;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return flag && num == 6;
		}

		internal void SetLayerDirty(int layer)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>> sortedVolume in m_SortedVolumes)
			{
				if (((1 << layer) & sortedVolume.Key) != 0)
				{
					m_SortNeeded[sortedVolume.Key] = true;
				}
			}
		}

		internal void UpdateVolumeLayer(Volume volume, int prevLayer, int newLayer)
		{
			Unregister(volume, prevLayer);
			Register(volume, newLayer);
		}

		private void OverrideData(VolumeStack stack, global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> components, float interpFactor)
		{
			int count = components.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				VolumeComponent volumeComponent = components[num];
				if (volumeComponent.active)
				{
					volumeComponent.Override(stack.GetComponent(volumeComponent.GetType()), interpFactor);
				}
				if (count == num + 1)
				{
					break;
				}
				num++;
			}
		}

		internal void ReplaceData(VolumeStack stack)
		{
			(VolumeParameter, VolumeParameter)[] defaultParameters = stack.defaultParameters;
			int num = defaultParameters.Length;
			if (num < 1)
			{
				return;
			}
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			long num2 = 0L;
			int num3 = 1;
			while (true)
			{
				VolumeParameter item = defaultParameters[(nint)num2].Item1;
				VolumeParameter item2 = defaultParameters[(nint)num2].Item2;
				item.overrideState = false;
				item.SetValue(item2);
				if (num == num3)
				{
					return;
				}
				if ((uint)num3 >= (uint)defaultParameters.Length)
				{
					break;
				}
				num2 = num3;
				num3++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public void CheckBaseTypes()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> componentsDefaultState = m_ComponentsDefaultState;
			if (componentsDefaultState != null)
			{
				if (componentsDefaultState.Count >= 1 && componentsDefaultState[0] == null)
				{
					ReloadBaseTypes();
				}
			}
			else
			{
				ReloadBaseTypes();
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public void CheckStack(VolumeStack stack)
		{
			global::System.Collections.Generic.Dictionary<global::System.Type, global::UnityEngine.Rendering.VolumeComponent> components = stack.components;
			if (components != null)
			{
				foreach (global::System.Collections.Generic.KeyValuePair<global::System.Type, global::UnityEngine.Rendering.VolumeComponent> item in components)
				{
					if (item.Key == null)
					{
						stack.Reload(m_ComponentsDefaultState);
						break;
					}
					if (item.Value == null)
					{
						stack.Reload(m_ComponentsDefaultState);
						break;
					}
				}
				return;
			}
			stack.Reload(m_ComponentsDefaultState);
		}

		private bool CheckUpdateRequired(VolumeStack stack)
		{
			int count = m_Volumes.Count;
			if (count == 0)
			{
				if (stack.requiresReset)
				{
					stack.requiresReset = (byte)(count & 0xFF) != 0;
					return true;
				}
				return false;
			}
			stack.requiresReset = true;
			return true;
		}

		public void Update(global::UnityEngine.Transform trigger, global::UnityEngine.LayerMask layerMask)
		{
			Update(stack, trigger, layerMask);
		}

		public void Update(VolumeStack stack, global::UnityEngine.Transform trigger, global::UnityEngine.LayerMask layerMask)
		{
			if (!CheckUpdateRequired(stack))
			{
				return;
			}
			ReplaceData(stack);
			bool flag = trigger == null;
			float num;
			float num2;
			float z;
			if (flag)
			{
				num = global::UnityEngine.Vector3.zero.x;
				num2 = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			else
			{
				global::UnityEngine.Vector3 position = trigger.position;
				float x = position.x;
				float y = position.y;
				z = position.z;
				num2 = y;
				num = x;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume> list = GrabVolumes(layerMask);
			if (!flag)
			{
				bool flag2 = trigger.TryGetComponent<global::UnityEngine.Camera>(out var _);
			}
			int count = list.Count;
			if (count < 1)
			{
				return;
			}
			int num3 = 0;
			while (true)
			{
				Volume volume = list[num3];
				if (!(volume == null) && volume.enabled && !(volume.profileRef == null) && !(volume.weight <= 0f))
				{
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> components;
					float interpFactor;
					if (volume.isGlobal)
					{
						VolumeProfile profileRef = volume.profileRef;
						float weight = volume.weight;
						components = profileRef.components;
						float num8;
						if (!(weight < 0f))
						{
							float num4 = 1f;
							float num5 = weight;
							uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
							uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
							num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
						}
						else
						{
							num8 = 0f;
						}
						interpFactor = num8;
						OverrideData(stack, components, interpFactor);
						goto IL_0819;
					}
					if (!flag)
					{
						global::System.Collections.Generic.List<global::UnityEngine.Collider> tempColliders = m_TempColliders;
						volume.GetComponents(tempColliders);
						int count2 = tempColliders.Count;
						if (count2 != 0)
						{
							float num10;
							if (count2 >= 1)
							{
								int num9 = 0;
								num10 = float.PositiveInfinity;
								while (true)
								{
									global::UnityEngine.Collider collider = tempColliders[num9];
									if (collider.enabled)
									{
										global::UnityEngine.Vector3 vector = collider.ClosestPoint(new global::UnityEngine.Vector3
										{
											x = num,
											y = num2,
											z = z
										});
										if ((vector.z - z) * (vector.z - z) + ((vector.x - num) * (vector.x - num) + (vector.y - num2) * (vector.y - num2)) < num10)
										{
											num10 = (vector.z - z) * (vector.z - z) + ((vector.x - num) * (vector.x - num) + (vector.y - num2) * (vector.y - num2));
										}
									}
									if (count2 == num9 + 1)
									{
										break;
									}
									num9++;
								}
								int count3 = tempColliders.Count;
								tempColliders.Clear();
							}
							else
							{
								tempColliders.Clear();
								num10 = float.PositiveInfinity;
							}
							float blendDistance = volume.blendDistance;
							if (!(num10 > blendDistance * blendDistance))
							{
								float num11 = ((blendDistance * blendDistance > 0f) ? (1f - num10 / (blendDistance * blendDistance)) : 1f);
								VolumeProfile profileRef2 = volume.profileRef;
								float weight2 = volume.weight;
								components = profileRef2.components;
								float num16;
								if (!(weight2 < 0f))
								{
									float num12 = 1f;
									float num13 = weight2;
									uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
									uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
									num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
								}
								else
								{
									num16 = 0f;
								}
								interpFactor = num11 * num16;
								OverrideData(stack, components, interpFactor);
							}
						}
					}
				}
				IL_0819:
				if (num3 + 1 == count)
				{
					break;
				}
				num3++;
			}
		}

		public Volume[] GetVolumes(global::UnityEngine.LayerMask layerMask)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume> list = GrabVolumes(layerMask);
			int num = list.RemoveAll((Volume v) => v == null);
			return list.ToArray();
		}

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume> GrabVolumes(global::UnityEngine.LayerMask mask)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume> list;
			if (m_SortedVolumes.TryGetValue(mask, out var value))
			{
				list = value;
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume>();
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume> volumes = m_Volumes;
				int count = volumes.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						Volume volume = volumes[num];
						if ((((uint)(int)mask >> volume.gameObject.layer) & 1) != 0)
						{
							list.Add(volume);
							m_SortNeeded[mask] = true;
						}
						if (count == num + 1)
						{
							break;
						}
						volumes = m_Volumes;
						num++;
					}
					m_SortedVolumes.Add(mask, list);
				}
				else
				{
					m_SortedVolumes.Add(mask, list);
				}
			}
			if (m_SortNeeded.TryGetValue(mask, out var value2) && value2)
			{
				m_SortNeeded[mask] = false;
				SortByPriority(list);
			}
			return list;
		}

		private static void SortByPriority(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Volume> volumes)
		{
			if (volumes.Count < 2)
			{
				return;
			}
			int num = 1;
			int num2 = 2;
			while (true)
			{
				Volume volume = volumes[num];
				int num3 = num2;
				int index;
				while (true)
				{
					if (!(volumes[num3 + -2].priority > volume.priority))
					{
						index = num3 + -1;
						break;
					}
					volumes[num3 + -1] = volumes[num3 + -2];
					if (num3 + -1 >= 2)
					{
						num3 += -1;
						continue;
					}
					index = 0;
					break;
				}
				volumes[index] = volume;
				if (num + 1 >= volumes.Count)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private static bool IsVolumeRenderedByCamera(Volume volume, global::UnityEngine.Camera camera)
		{
			return true;
		}
	}
}
