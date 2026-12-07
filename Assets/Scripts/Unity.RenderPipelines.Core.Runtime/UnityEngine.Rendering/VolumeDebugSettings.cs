using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Rendering
{
	public abstract class VolumeDebugSettings<T> : IVolumeDebugSettings2, IVolumeDebugSettings where T : global::UnityEngine.MonoBehaviour, IAdditionalData
	{
		private global::UnityEngine.Camera m_SelectedCamera;

		protected int m_SelectedCameraIndex = -1;

		private global::UnityEngine.Camera[] m_CamerasArray;

		private global::System.Collections.Generic.List<global::UnityEngine.Camera> m_Cameras = new global::System.Collections.Generic.List<global::UnityEngine.Camera>();

		private static global::System.Collections.Generic.List<(string, global::System.Type)> s_ComponentPathAndType;

		private float[] weights;

		private Volume[] volumes;

		private VolumeParameter[,] savedStates;

		private static global::System.Collections.Generic.List<global::System.Type> s_ComponentTypes;

		public int selectedComponent { get; set; }

		public global::UnityEngine.Camera selectedCamera => m_SelectedCamera;

		public int selectedCameraIndex
		{
			get
			{
				return m_SelectedCameraIndex;
			}
			set
			{
				m_SelectedCameraIndex = value;
				int num = cameras.Count();
				if (num != 0)
				{
					int num2 = m_SelectedCameraIndex;
					global::System.Collections.Generic.IEnumerable<global::UnityEngine.Camera> source = cameras;
					m_SelectedCamera = (((uint)num2 >> 31 << 31 != 0 || num2 >= num) ? source.First() : source.ElementAt(m_SelectedCameraIndex));
				}
				else
				{
					m_SelectedCamera = null;
				}
			}
		}

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Camera> cameras
		{
			get
			{
				global::System.Collections.Generic.List<global::UnityEngine.Camera> list = m_Cameras;
				int count = list.Count;
				list.Clear();
				global::UnityEngine.Camera[] camerasArray = m_CamerasArray;
				if (camerasArray != null)
				{
					if (global::UnityEngine.Camera.allCamerasCount != camerasArray.Length)
					{
						m_CamerasArray = new global::UnityEngine.Camera[global::UnityEngine.Camera.allCamerasCount];
					}
				}
				else
				{
					m_CamerasArray = new global::UnityEngine.Camera[global::UnityEngine.Camera.allCamerasCount];
				}
				int allCameras = global::UnityEngine.Camera.GetAllCameras(m_CamerasArray);
				global::UnityEngine.Camera[] camerasArray2 = m_CamerasArray;
				if (camerasArray2.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::UnityEngine.Camera camera = camerasArray2[(nint)num];
						if (!(camera == null) && camera.cameraType != global::UnityEngine.CameraType.Preview && camera.cameraType != global::UnityEngine.CameraType.Reflection && ((!camera.TryGetComponent<T>(out var component)) ? camera.gameObject.AddComponent<T>() : component) != null)
						{
							m_Cameras.Add(camera);
						}
						if (num + 1L >= camerasArray2.Length)
						{
							break;
						}
						num++;
					}
					return m_Cameras;
				}
				return m_Cameras;
			}
		}

		public abstract VolumeStack selectedCameraVolumeStack { get; }

		public abstract global::UnityEngine.LayerMask selectedCameraLayerMask { get; }

		public abstract global::UnityEngine.Vector3 selectedCameraPosition { get; }

		public global::System.Type selectedComponentType
		{
			get
			{
				return volumeComponentsPathAndType[selectedComponent + -1].Item2;
			}
			set
			{
				int num = volumeComponentsPathAndType.FindIndex(((string, global::System.Type) t) =>
				{
					global::System.Type type = value;
					return t.Item2 == type;
				});
				if (num != -1)
				{
					selectedComponent = num + 1;
				}
			}
		}

		public global::System.Collections.Generic.List<(string, global::System.Type)> volumeComponentsPathAndType
		{
			get
			{
				global::System.Collections.Generic.List<(string, global::System.Type)> list = s_ComponentPathAndType;
				if (list == null)
				{
					list = (s_ComponentPathAndType = VolumeManager.GetSupportedVolumeComponents(targetRenderPipeline));
				}
				return list;
			}
		}

		public abstract global::System.Type targetRenderPipeline { get; }

		[global::System.ObsoleteAttribute("Please use volumeComponentsPathAndType instead, and get the second element of the tuple", false)]
		public static global::System.Collections.Generic.List<global::System.Type> componentTypes
		{
			get
			{
				if (s_ComponentTypes == null)
				{
					s_ComponentTypes = (from t in (global::System.Type[])VolumeManager.instance.baseComponentTypes
						where !t.IsDefined(typeof(global::UnityEngine.HideInInspector), inherit: false)
						where !t.IsDefined(typeof(global::System.ObsoleteAttribute), inherit: false)
						orderby ComponentDisplayName(t)
						select t).ToList();
				}
				return s_ComponentTypes;
			}
		}

		[global::System.ObsoleteAttribute("Cameras are auto registered/unregistered, use property cameras", false)]
		protected static global::System.Collections.Generic.List<T> additionalCameraDatas { get; private set; } = new global::System.Collections.Generic.List<T>();

		internal VolumeParameter GetParameter(VolumeComponent component, global::System.Reflection.FieldInfo field)
		{
			object value = field.GetValue(component);
			if (value != null)
			{
				bool flag = value is VolumeParameter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				VolumeParameter volumeParameter = value as VolumeParameter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			return value as VolumeParameter;
		}

		internal VolumeParameter GetParameter(global::System.Reflection.FieldInfo field)
		{
			VolumeStack volumeStack = selectedCameraVolumeStack;
			if (volumeStack != null)
			{
				return this.GetParameter(volumeStack.GetComponent(selectedComponentType), field);
			}
			return null;
		}

		internal VolumeParameter GetParameter(Volume volume, global::System.Reflection.FieldInfo field)
		{
			if (((!volume.HasInstantiatedProfile()) ? volume.sharedProfile : volume.profile).TryGet<VolumeComponent>(selectedComponentType, out var component))
			{
				VolumeParameter parameter = this.GetParameter(component, field);
				return (!parameter.overrideState) ? null : parameter;
			}
			return null;
		}

		private float ComputeWeight(Volume volume, global::UnityEngine.Vector3 triggerPos)
		{
			if (volume == null)
			{
				return 0f;
			}
			VolumeProfile volumeProfile = ((!volume.HasInstantiatedProfile()) ? volume.sharedProfile : volume.profile);
			if (!volume.gameObject.activeInHierarchy)
			{
				return 0f;
			}
			if (!volume.enabled)
			{
				return 0f;
			}
			if (volumeProfile == null)
			{
				return 0f;
			}
			if (volume.weight <= 0f)
			{
				return 0f;
			}
			if (!volumeProfile.TryGet<VolumeComponent>(selectedComponentType, out var component))
			{
				return 0f;
			}
			if (!component.active)
			{
				return 0f;
			}
			float weight = volume.weight;
			if (!volume.isGlobal)
			{
				global::UnityEngine.Collider[] components = volume.GetComponents<global::UnityEngine.Collider>();
				float num2;
				if (components.Length >= 1)
				{
					long num = 0L;
					num2 = float.PositiveInfinity;
					int num3 = 0;
					while (true)
					{
						global::UnityEngine.Collider collider = components[(nint)num];
						if (collider.enabled)
						{
							global::UnityEngine.Vector3 vector = collider.ClosestPoint(triggerPos);
							if ((vector.z - triggerPos.z) * (vector.z - triggerPos.z) + ((vector.x - triggerPos.x) * (vector.x - triggerPos.x) + (vector.y - triggerPos.y) * (vector.y - triggerPos.y)) < num2)
							{
								num2 = (vector.z - triggerPos.z) * (vector.z - triggerPos.z) + ((vector.x - triggerPos.x) * (vector.x - triggerPos.x) + (vector.y - triggerPos.y) * (vector.y - triggerPos.y));
							}
						}
						if (num3 + 1 >= components.Length)
						{
							break;
						}
						num = (uint)(num3 + 1);
						num3++;
					}
				}
				else
				{
					num2 = float.PositiveInfinity;
				}
				float blendDistance = volume.blendDistance;
				if (num2 > blendDistance * blendDistance)
				{
					return 0f;
				}
				if (!(blendDistance * blendDistance > 0f))
				{
					float result;
					if (!(weight < 0f))
					{
						float num4 = 1f;
						float num5 = weight;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						result = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
					}
					else
					{
						result = 0f;
					}
					return result;
				}
				float num12;
				if (!(weight < 0f))
				{
					float num8 = 1f;
					float num9 = weight;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				return num12 * (1f - num2 / (blendDistance * blendDistance));
			}
			float result2;
			if (!(weight < 0f))
			{
				float num13 = 1f;
				float num14 = weight;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				result2 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
			}
			else
			{
				result2 = 0f;
			}
			return result2;
		}

		public Volume[] GetVolumes()
		{
			return (from v in VolumeManager.instance.GetVolumes(selectedCameraLayerMask)
				where v.sharedProfile != null
				select v).Reverse().ToArray();
		}

		private VolumeParameter[,] GetStates()
		{
			global::System.Reflection.FieldInfo[] array = (from t in selectedComponentType.GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic)
				where t.FieldType.IsSubclassOf(typeof(VolumeParameter))
				select t).ToArray();
			VolumeParameter[,] array2 = new VolumeParameter[volumes.Length, array.Length];
			Volume[] array3 = volumes;
			int num = 0;
			long num2 = 0L;
			while (num < array3.Length)
			{
				bool flag = array3[(nint)num2].HasInstantiatedProfile();
				Volume volume = volumes[(nint)num2];
				if (((!flag) ? volume.sharedProfile : volume.profile).TryGet<VolumeComponent>(selectedComponentType, out var component) && array.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						VolumeParameter volumeParameter = this.GetParameter(field: array[(nint)num3], component: component);
						bool overrideState = volumeParameter.overrideState;
						if ((uint)num >= (uint)array2.GetLength(0))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num3 >= (uint)array2.GetLength(1))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[num, num4] = ((!overrideState) ? null : volumeParameter);
						if (num3 + 1L >= array.Length)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				array3 = volumes;
				num++;
				num2++;
			}
			return array2;
		}

		private bool ChangedStates(VolumeParameter[,] newStates)
		{
			if (savedStates.GetLength(1) != newStates.GetLength(1))
			{
				return true;
			}
			VolumeParameter[,] array = savedStates;
			long num = 0L;
			int num2 = 0;
			while (num < array.GetLength(0))
			{
				if (savedStates.GetLength(1) >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						VolumeParameter[,] array2 = savedStates;
						if ((uint)num >= (uint)array2.GetLength(0))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num3 >= (uint)array2.GetLength(1))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num >= (uint)newStates.GetLength(0))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num3 >= (uint)newStates.GetLength(1))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array2[num2, num4] != null != (newStates[num2, num4] == null))
						{
							if (num3 + 1L >= array2.GetLength(1))
							{
								break;
							}
							num3++;
							num4++;
							continue;
						}
						return true;
					}
				}
				array = savedStates;
				num++;
				num2++;
			}
			return false;
		}

		public bool RefreshVolumes(Volume[] newVolumes)
		{
			Volume[] array = volumes;
			bool result;
			if (array != null && newVolumes.SequenceEqual(array))
			{
				VolumeParameter[,] states = GetStates();
				if (savedStates != null)
				{
					if (ChangedStates(states))
					{
						savedStates = states;
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					savedStates = states;
					result = true;
				}
			}
			else
			{
				object obj = newVolumes.Clone();
				if (obj != null)
				{
					if (!(obj is Volume[] array2))
					{
						throw new global::System.InvalidCastException();
					}
					volumes = array2;
					if (!(obj is Volume[]))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					volumes = null;
				}
				savedStates = GetStates();
				result = true;
			}
			global::UnityEngine.Vector3 triggerPos = selectedCameraPosition;
			weights = new float[volumes.Length];
			Volume[] array3 = volumes;
			for (long num = 0L; num < array3.Length; num++)
			{
				Volume volume = array3[(nint)num];
				weights[(nint)num] = ComputeWeight(volume, triggerPos);
				array3 = volumes;
			}
			return result;
		}

		public float GetVolumeWeight(Volume volume)
		{
			return ComputeWeight(volume, selectedCameraPosition);
		}

		public bool VolumeHasInfluence(Volume volume)
		{
			return ComputeWeight(volume, selectedCameraPosition) > 0f;
		}

		[global::System.ObsoleteAttribute("Please use componentPathAndType instead, and get the first element of the tuple", false)]
		public static string ComponentDisplayName(global::System.Type component)
		{
			global::System.Attribute customAttribute = component.GetCustomAttribute(typeof(VolumeComponentMenuForRenderPipeline), inherit: false);
			if (customAttribute != null)
			{
				bool flag = customAttribute is VolumeComponentMenuForRenderPipeline;
				if (flag && flag)
				{
					return (customAttribute as VolumeComponentMenuForRenderPipeline).menu;
				}
			}
			global::System.Attribute customAttribute2 = component.GetCustomAttribute(typeof(VolumeComponentMenu), inherit: false);
			if (customAttribute2 != null)
			{
				bool flag2 = customAttribute2 is VolumeComponentMenuForRenderPipeline;
				if (!flag2)
				{
					return component.Name;
				}
				if (!flag2)
				{
					return component.Name;
				}
				return (customAttribute2 as VolumeComponentMenuForRenderPipeline).menu;
			}
			return component.Name;
		}

		[global::System.ObsoleteAttribute("Cameras are auto registered/unregistered", false)]
		public static void RegisterCamera(T additionalCamera)
		{
			if (!additionalCameraDatas.Contains(additionalCamera))
			{
				additionalCameraDatas.Add(additionalCamera);
			}
		}

		[global::System.ObsoleteAttribute("Cameras are auto registered/unregistered", false)]
		public static void UnRegisterCamera(T additionalCamera)
		{
			if (additionalCameraDatas.Contains(additionalCamera))
			{
				additionalCameraDatas.Remove(additionalCamera);
			}
		}
	}
}
