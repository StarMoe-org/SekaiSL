using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public class DynamicResolutionHandler
	{
		private struct ScalerContainer
		{
			public DynamicResScalePolicyType type;

			public PerformDynamicRes method;
		}

		public enum UpsamplerScheduleType
		{
			BeforePost,
			AfterDepthOfField,
			AfterPost
		}

		private bool m_Enabled;

		private bool m_UseMipBias;

		private float m_MinScreenFraction;

		private float m_MaxScreenFraction;

		private float m_CurrentFraction;

		private bool m_ForcingRes;

		private bool m_CurrentCameraRequest;

		private float m_PrevFraction;

		private bool m_ForceSoftwareFallback;

		private bool m_RunUpscalerFilterOnFullResolution;

		private float m_PrevHWScaleWidth;

		private float m_PrevHWScaleHeight;

		private global::UnityEngine.Vector2Int m_LastScaledSize;

		private static DynamicResScalerSlot s_ActiveScalerSlot = DynamicResScalerSlot.User;

		private static ScalerContainer[] s_ScalerContainers;

		private global::UnityEngine.Vector2Int cachedOriginalSize;

		private static global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.DynamicResUpscaleFilter> s_CameraUpscaleFilters;

		private DynamicResolutionType type;

		private GlobalDynamicResolutionSettings m_CachedSettings = new GlobalDynamicResolutionSettings
		{
			DLSSUseOptimalSettings = true,
			DLSSSharpness = 0.5f,
			fsrSharpness = 0.92f,
			maxPercentage = 100f,
			minPercentage = 100f,
			dynResType = DynamicResolutionType.Hardware,
			upsampleFilter = DynamicResUpscaleFilter.CatmullRom,
			forcedPercentage = 100f,
			rayTracingHalfResThreshold = 50f,
			lowResVolumetricCloudsMinimumThreshold = 50f
		};

		private const int CameraDictionaryMaxcCapacity = 32;

		private global::System.WeakReference m_OwnerCameraWeakRef;

		private static global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.DynamicResolutionHandler> s_CameraInstances;

		private static DynamicResolutionHandler s_DefaultInstance;

		private static int s_ActiveCameraId;

		private static DynamicResolutionHandler s_ActiveInstance;

		private static bool s_ActiveInstanceDirty;

		private static float s_GlobalHwFraction;

		private static bool s_GlobalHwUpresActive;

		private UpsamplerScheduleType m_UpsamplerSchedule = UpsamplerScheduleType.AfterPost;

		public DynamicResUpscaleFilter filter { get; private set; }

		public global::UnityEngine.Vector2Int finalViewport { get; set; }

		public bool runUpscalerFilterOnFullResolution
		{
			get
			{
				if (m_RunUpscalerFilterOnFullResolution)
				{
					return true;
				}
				return filter == DynamicResUpscaleFilter.EdgeAdaptiveScalingUpres;
			}
			set
			{
				m_RunUpscalerFilterOnFullResolution = value;
			}
		}

		public UpsamplerScheduleType upsamplerSchedule
		{
			get
			{
				return m_UpsamplerSchedule;
			}
			set
			{
				m_UpsamplerSchedule = value;
			}
		}

		public static DynamicResolutionHandler instance => s_ActiveInstance;

		private void Reset()
		{
			m_Enabled = false;
			m_UseMipBias = false;
			m_ForceSoftwareFallback = false;
			m_RunUpscalerFilterOnFullResolution = false;
			m_LastScaledSize = default;
			m_MinScreenFraction = 1f;
			m_MaxScreenFraction = 1f;
			m_CurrentFraction = 1f;
			m_ForcingRes = false;
			m_CurrentCameraRequest = true;
			m_PrevFraction = -1f;
			m_PrevHWScaleWidth = 1f;
			m_PrevHWScaleHeight = 1f;
			filter = DynamicResUpscaleFilter.CatmullRom;
		}

		private bool FlushScalableBufferManagerState()
		{
			bool forceSoftwareFallback = m_ForceSoftwareFallback;
			bool flag = s_GlobalHwUpresActive;
			int num;
			if (forceSoftwareFallback)
			{
				num = 0;
			}
			else
			{
				bool currentCameraRequest = m_CurrentCameraRequest;
				if (!currentCameraRequest)
				{
					num = (currentCameraRequest ? 1 : 0);
				}
				else
				{
					bool enabled = m_Enabled;
					num = (enabled ? (((type == DynamicResolutionType.Hardware) ? 1 : 0) & 1) : (enabled ? 1 : 0));
				}
			}
			int num2;
			if ((flag ? 1 : 0) != num)
			{
				num2 = (forceSoftwareFallback ? 1 : 0);
			}
			else
			{
				if (s_GlobalHwFraction == m_CurrentFraction)
				{
					return false;
				}
				num2 = (m_ForceSoftwareFallback ? 1 : 0);
			}
			bool flag2;
			int num3;
			if (num2 == 0)
			{
				if (!m_CurrentCameraRequest)
				{
					flag2 = false;
					num3 = 0;
				}
				else if (!m_Enabled)
				{
					flag2 = false;
					num3 = 0;
				}
				else
				{
					DynamicResolutionType dynamicResolutionType = type;
					bool flag3 = dynamicResolutionType == DynamicResolutionType.Hardware;
					num3 = ((dynamicResolutionType == DynamicResolutionType.Hardware) ? 1 : 0) & 1;
					flag2 = flag3;
				}
			}
			else
			{
				flag2 = false;
				num3 = 0;
			}
			s_GlobalHwUpresActive = flag2;
			s_GlobalHwFraction = m_CurrentFraction;
			float num4 = ((num3 != 0) ? s_GlobalHwFraction : 1f);
			global::UnityEngine.ScalableBufferManager.ResizeBuffers(num4, num4);
			return true;
		}

		private static DynamicResolutionHandler GetOrCreateDrsInstanceHandler(global::UnityEngine.Camera camera)
		{
			DynamicResolutionHandler dynamicResolutionHandler;
			if (camera == null)
			{
				dynamicResolutionHandler = null;
			}
			else
			{
				int instanceID = camera.GetInstanceID();
				if (s_CameraInstances.TryGetValue(instanceID, out var value))
				{
					dynamicResolutionHandler = value;
				}
				else
				{
					if (s_CameraInstances.Count < 32)
					{
						dynamicResolutionHandler = value;
					}
					else
					{
						global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.DynamicResolutionHandler>.Enumerator enumerator = s_CameraInstances.GetEnumerator();
						while (true)
						{
							bool isAlive;
							try
							{
								if (enumerator.MoveNext())
								{
									global::System.WeakReference ownerCameraWeakRef = enumerator.Current.Value.m_OwnerCameraWeakRef;
									if (ownerCameraWeakRef == null)
									{
										goto IL_0180;
									}
									isAlive = ownerCameraWeakRef.IsAlive;
									goto IL_016b;
								}
							}
							catch (global::System.Exception ex)
							{
								enumerator.Dispose();
								if (ex == null)
								{
									dynamicResolutionHandler = value;
									break;
								}
								throw;
							}
							enumerator.Dispose();
							dynamicResolutionHandler = value;
							break;
							IL_0180:
							((global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.DynamicResolutionHandler>.Enumerator)enumerator).Dispose();
							bool flag = s_CameraInstances.Remove(enumerator.Current.Key);
							bool flag2 = s_CameraUpscaleFilters.Remove(enumerator.Current.Key);
							dynamicResolutionHandler = enumerator.Current.Value;
							break;
							IL_016b:
							if (isAlive)
							{
								continue;
							}
							goto IL_0180;
						}
					}
					if (dynamicResolutionHandler != null)
					{
						global::System.WeakReference ownerCameraWeakRef2 = dynamicResolutionHandler.m_OwnerCameraWeakRef;
						dynamicResolutionHandler.m_CurrentFraction = 1f;
						dynamicResolutionHandler.m_Enabled = false;
						dynamicResolutionHandler.m_UseMipBias = false;
						dynamicResolutionHandler.m_ForceSoftwareFallback = false;
						dynamicResolutionHandler.m_RunUpscalerFilterOnFullResolution = false;
						dynamicResolutionHandler.m_MinScreenFraction = 1f;
						dynamicResolutionHandler.m_MaxScreenFraction = 1f;
						dynamicResolutionHandler.m_ForcingRes = false;
						dynamicResolutionHandler.m_CurrentCameraRequest = true;
						dynamicResolutionHandler.m_PrevFraction = -1f;
						dynamicResolutionHandler.m_PrevHWScaleWidth = 1f;
						dynamicResolutionHandler.m_PrevHWScaleHeight = 1f;
						dynamicResolutionHandler.m_LastScaledSize = default;
						dynamicResolutionHandler.filter = DynamicResUpscaleFilter.CatmullRom;
						ownerCameraWeakRef2.Target = camera;
					}
					else
					{
						dynamicResolutionHandler = new DynamicResolutionHandler();
						dynamicResolutionHandler.m_OwnerCameraWeakRef = new global::System.WeakReference(camera);
					}
					s_CameraInstances.Add(instanceID, dynamicResolutionHandler);
				}
			}
			return dynamicResolutionHandler;
		}

		private DynamicResolutionHandler()
		{
			m_Enabled = false;
			m_UseMipBias = false;
			m_ForceSoftwareFallback = false;
			m_RunUpscalerFilterOnFullResolution = false;
			m_LastScaledSize = default;
			m_MinScreenFraction = 1f;
			m_MaxScreenFraction = 1f;
			m_CurrentFraction = 1f;
			m_ForcingRes = false;
			m_CurrentCameraRequest = true;
			m_PrevFraction = -1f;
			m_PrevHWScaleWidth = 1f;
			m_PrevHWScaleHeight = 1f;
			filter = DynamicResUpscaleFilter.CatmullRom;
		}

		private static float DefaultDynamicResMethod()
		{
			return 1f;
		}

		private void ProcessSettings(GlobalDynamicResolutionSettings settings)
		{
			bool enabled;
			int num;
			if (!settings.enabled)
			{
				enabled = false;
				num = 0;
			}
			else if (global::UnityEngine.Application.isPlaying)
			{
				enabled = true;
				num = 1;
			}
			else
			{
				byte b = (byte)((settings.forceResolution ? 1u : 0u) & 1u);
				num = (byte)((settings.forceResolution ? 1 : 0) & 1);
				enabled = b != 0;
			}
			m_Enabled = enabled;
			if (num != 0)
			{
				type = settings.dynResType;
				m_UseMipBias = settings.useMipBias;
				float minScreenFraction;
				if (!(settings.minPercentage / 100f < 0.1f))
				{
					float num2 = settings.minPercentage / 100f;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					minScreenFraction = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					minScreenFraction = 0.1f;
				}
				m_MinScreenFraction = minScreenFraction;
				float num7 = settings.maxPercentage / 100f;
				float num13;
				if (!(settings.minPercentage / 100f < 0.1f))
				{
					float num8 = settings.minPercentage / 100f;
					float num9 = 1f;
					float num10 = num8;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
				}
				else
				{
					num13 = 0.1f;
				}
				float maxScreenFraction;
				if (!(num7 < num13))
				{
					float num14 = settings.maxPercentage / 100f;
					float num15 = 3f;
					float num16 = num14;
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					maxScreenFraction = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
				}
				else if (!(settings.minPercentage / 100f < 0.1f))
				{
					float num19 = settings.minPercentage / 100f;
					float num20 = 1f;
					float num21 = num19;
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
					maxScreenFraction = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21))))));
				}
				else
				{
					maxScreenFraction = 0.1f;
				}
				m_MaxScreenFraction = maxScreenFraction;
				filter = ((!s_CameraUpscaleFilters.TryGetValue(s_ActiveCameraId, out var value)) ? settings.upsampleFilter : value);
				m_ForcingRes = settings.forceResolution;
				if (settings.forceResolution)
				{
					float currentFraction;
					if (!(settings.forcedPercentage / 100f < 0.1f))
					{
						float num24 = settings.forcedPercentage / 100f;
						float num25 = 1.5f;
						float num26 = num24;
						uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
						uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
						currentFraction = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 < num25)) ? num25 : num26))))));
					}
					else
					{
						currentFraction = 0.1f;
					}
					m_CurrentFraction = currentFraction;
				}
			}
			else
			{
				m_CurrentFraction = 1f;
			}
			m_CachedSettings = settings;
		}

		public global::UnityEngine.Vector2 GetResolvedScale()
		{
			float num;
			float y;
			if (m_Enabled)
			{
				if (!m_CurrentCameraRequest)
				{
					num = 1f;
					y = 1f;
				}
				else
				{
					bool forceSoftwareFallback = m_ForceSoftwareFallback;
					num = m_CurrentFraction;
					if (forceSoftwareFallback)
					{
						y = num;
					}
					else
					{
						if (type != DynamicResolutionType.Hardware)
						{
							y = num;
							return new global::UnityEngine.Vector2
							{
								x = num,
								y = y
							};
						}
						num = global::UnityEngine.ScalableBufferManager.widthScaleFactor;
						y = global::UnityEngine.ScalableBufferManager.heightScaleFactor;
					}
				}
			}
			else
			{
				num = 1f;
				y = 1f;
			}
			return new global::UnityEngine.Vector2
			{
				x = num,
				y = y
			};
		}

		public float CalculateMipBias(global::UnityEngine.Vector2Int inputResolution, global::UnityEngine.Vector2Int outputResolution, bool forceApply = false)
		{
			if (!m_UseMipBias && !forceApply)
			{
				return 0f;
			}
			return (float)global::System.Math.Log((double)inputResolution.x / (double)outputResolution.x, 2.0);
		}

		public static void SetDynamicResScaler(PerformDynamicRes scaler, DynamicResScalePolicyType scalerType = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor)
		{
			s_ScalerContainers[0] = new ScalerContainer
			{
				type = scalerType,
				method = scaler
			};
		}

		public static void SetSystemDynamicResScaler(PerformDynamicRes scaler, DynamicResScalePolicyType scalerType = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor)
		{
			s_ScalerContainers[1] = new ScalerContainer
			{
				type = scalerType,
				method = scaler
			};
		}

		public static void SetActiveDynamicScalerSlot(DynamicResScalerSlot slot)
		{
			s_ActiveScalerSlot = slot;
		}

		public static void ClearSelectedCamera()
		{
			s_ActiveInstance = s_DefaultInstance;
			s_ActiveCameraId = 0;
			s_ActiveInstanceDirty = true;
		}

		public static void SetUpscaleFilter(global::UnityEngine.Camera camera, DynamicResUpscaleFilter filter)
		{
			int instanceID = camera.GetInstanceID();
			bool flag = s_CameraUpscaleFilters.ContainsKey(instanceID);
			global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.DynamicResUpscaleFilter> dictionary = s_CameraUpscaleFilters;
			if (flag)
			{
				dictionary[instanceID] = filter;
			}
			else
			{
				dictionary.Add(instanceID, filter);
			}
		}

		public void SetCurrentCameraRequest(bool cameraRequest)
		{
			m_CurrentCameraRequest = cameraRequest;
		}

		public static void UpdateAndUseCamera(global::UnityEngine.Camera camera, GlobalDynamicResolutionSettings? settings = null, global::System.Action OnResolutionChange = null)
		{
			int num;
			if (!(camera == null))
			{
				s_ActiveInstance = GetOrCreateDrsInstanceHandler(camera);
				num = camera.GetInstanceID();
			}
			else
			{
				s_ActiveInstance = s_DefaultInstance;
				num = 0;
			}
			int num2 = s_ActiveCameraId;
			s_ActiveCameraId = num;
			s_ActiveInstanceDirty = num != num2;
			DynamicResolutionHandler dynamicResolutionHandler = s_ActiveInstance;
			float lowResVolumetricCloudsMinimumThreshold;
			float lowResSSGIMinimumThreshold2;
			float rayTracingHalfResThreshold2;
			float lowResTransparencyMinimumThreshold2;
			float forcedPercentage2;
			bool forceResolution2;
			DynamicResUpscaleFilter upsampleFilter2;
			DynamicResolutionType dynResType2;
			float minPercentage2;
			float maxPercentage2;
			float fsrSharpness2;
			bool fsrOverrideSharpness2;
			float dLSSSharpness2;
			bool dLSSUseOptimalSettings2;
			UpsamplerScheduleType dLSSInjectionPoint2;
			uint dLSSPerfQualitySetting2;
			bool enableDLSS2;
			bool useMipBias2;
			bool enabled2;
			if (settings.HasValue)
			{
				GlobalDynamicResolutionSettings value = ((GlobalDynamicResolutionSettings?)settings).Value;
				if (dynamicResolutionHandler == null)
				{
					throw new global::System.NullReferenceException();
				}
				bool enabled = value.enabled;
				bool useMipBias = value.useMipBias;
				bool enableDLSS = value.enableDLSS;
				uint dLSSPerfQualitySetting = value.DLSSPerfQualitySetting;
				UpsamplerScheduleType dLSSInjectionPoint = value.DLSSInjectionPoint;
				bool dLSSUseOptimalSettings = value.DLSSUseOptimalSettings;
				float dLSSSharpness = value.DLSSSharpness;
				bool fsrOverrideSharpness = value.fsrOverrideSharpness;
				float fsrSharpness = value.fsrSharpness;
				float maxPercentage = value.maxPercentage;
				float minPercentage = value.minPercentage;
				DynamicResolutionType dynResType = value.dynResType;
				DynamicResUpscaleFilter upsampleFilter = value.upsampleFilter;
				bool forceResolution = value.forceResolution;
				float forcedPercentage = value.forcedPercentage;
				float lowResTransparencyMinimumThreshold = value.lowResTransparencyMinimumThreshold;
				float rayTracingHalfResThreshold = value.rayTracingHalfResThreshold;
				float lowResSSGIMinimumThreshold = value.lowResSSGIMinimumThreshold;
				lowResVolumetricCloudsMinimumThreshold = value.lowResVolumetricCloudsMinimumThreshold;
				lowResSSGIMinimumThreshold2 = lowResSSGIMinimumThreshold;
				rayTracingHalfResThreshold2 = rayTracingHalfResThreshold;
				lowResTransparencyMinimumThreshold2 = lowResTransparencyMinimumThreshold;
				forcedPercentage2 = forcedPercentage;
				forceResolution2 = forceResolution;
				upsampleFilter2 = upsampleFilter;
				dynResType2 = dynResType;
				minPercentage2 = minPercentage;
				maxPercentage2 = maxPercentage;
				fsrSharpness2 = fsrSharpness;
				fsrOverrideSharpness2 = fsrOverrideSharpness;
				dLSSSharpness2 = dLSSSharpness;
				dLSSUseOptimalSettings2 = dLSSUseOptimalSettings;
				dLSSInjectionPoint2 = dLSSInjectionPoint;
				dLSSPerfQualitySetting2 = dLSSPerfQualitySetting;
				enableDLSS2 = enableDLSS;
				useMipBias2 = useMipBias;
				enabled2 = enabled;
			}
			else
			{
				DynamicResolutionHandler dynamicResolutionHandler2 = s_ActiveInstance;
				float lowResTransparencyMinimumThreshold3 = dynamicResolutionHandler2.m_CachedSettings.lowResTransparencyMinimumThreshold;
				rayTracingHalfResThreshold2 = dynamicResolutionHandler2.m_CachedSettings.rayTracingHalfResThreshold;
				lowResSSGIMinimumThreshold2 = dynamicResolutionHandler2.m_CachedSettings.lowResSSGIMinimumThreshold;
				lowResVolumetricCloudsMinimumThreshold = dynamicResolutionHandler2.m_CachedSettings.lowResVolumetricCloudsMinimumThreshold;
				minPercentage2 = dynamicResolutionHandler2.m_CachedSettings.minPercentage;
				dynResType2 = dynamicResolutionHandler2.m_CachedSettings.dynResType;
				upsampleFilter2 = dynamicResolutionHandler2.m_CachedSettings.upsampleFilter;
				forceResolution2 = dynamicResolutionHandler2.m_CachedSettings.forceResolution;
				forcedPercentage2 = dynamicResolutionHandler2.m_CachedSettings.forcedPercentage;
				lowResTransparencyMinimumThreshold2 = dynamicResolutionHandler2.m_CachedSettings.lowResTransparencyMinimumThreshold;
				dLSSSharpness2 = dynamicResolutionHandler2.m_CachedSettings.DLSSSharpness;
				fsrOverrideSharpness2 = dynamicResolutionHandler2.m_CachedSettings.fsrOverrideSharpness;
				fsrSharpness2 = dynamicResolutionHandler2.m_CachedSettings.fsrSharpness;
				maxPercentage2 = dynamicResolutionHandler2.m_CachedSettings.maxPercentage;
				enabled2 = dynamicResolutionHandler2.m_CachedSettings.enabled;
				useMipBias2 = dynamicResolutionHandler2.m_CachedSettings.useMipBias;
				enableDLSS2 = dynamicResolutionHandler2.m_CachedSettings.enableDLSS;
				dLSSPerfQualitySetting2 = dynamicResolutionHandler2.m_CachedSettings.DLSSPerfQualitySetting;
				dLSSInjectionPoint2 = dynamicResolutionHandler2.m_CachedSettings.DLSSInjectionPoint;
				dLSSUseOptimalSettings2 = dynamicResolutionHandler2.m_CachedSettings.DLSSUseOptimalSettings;
				if (dynamicResolutionHandler == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			dynamicResolutionHandler.Update(new GlobalDynamicResolutionSettings
			{
				enabled = enabled2,
				useMipBias = useMipBias2,
				enableDLSS = enableDLSS2,
				DLSSPerfQualitySetting = dLSSPerfQualitySetting2,
				DLSSInjectionPoint = dLSSInjectionPoint2,
				DLSSUseOptimalSettings = dLSSUseOptimalSettings2,
				DLSSSharpness = dLSSSharpness2,
				fsrOverrideSharpness = fsrOverrideSharpness2,
				fsrSharpness = fsrSharpness2,
				maxPercentage = maxPercentage2,
				minPercentage = minPercentage2,
				dynResType = dynResType2,
				upsampleFilter = upsampleFilter2,
				forceResolution = forceResolution2,
				forcedPercentage = forcedPercentage2,
				lowResTransparencyMinimumThreshold = lowResTransparencyMinimumThreshold2,
				rayTracingHalfResThreshold = rayTracingHalfResThreshold2,
				lowResSSGIMinimumThreshold = lowResSSGIMinimumThreshold2,
				lowResVolumetricCloudsMinimumThreshold = lowResVolumetricCloudsMinimumThreshold
			}, OnResolutionChange);
		}

		public void Update(GlobalDynamicResolutionSettings settings, global::System.Action OnResolutionChange = null)
		{
			ProcessSettings(settings);
			if (m_Enabled)
			{
				if (!s_ActiveInstanceDirty)
				{
					bool flag = FlushScalableBufferManagerState();
					s_ActiveInstanceDirty = false;
					return;
				}
				if (!m_ForcingRes)
				{
					ScalerContainer[] array = s_ScalerContainers;
					DynamicResScalerSlot dynamicResScalerSlot = s_ActiveScalerSlot;
					switch (array[(int)dynamicResScalerSlot].type)
					{
					case DynamicResScalePolicyType.ReturnsMinMaxLerpFactor:
					{
						float num14 = array[(int)dynamicResScalerSlot].method();
						float minScreenFraction2 = m_MinScreenFraction;
						float maxScreenFraction2 = m_MaxScreenFraction;
						float num15 = maxScreenFraction2 - minScreenFraction2;
						float num20;
						if (!(num14 < 0f))
						{
							float num16 = 1f;
							float num17 = num14;
							uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
							uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
							num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
						}
						else
						{
							num20 = 0f;
						}
						float num21 = 0f;
						float num22 = num20;
						uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
						uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
						m_CurrentFraction = minScreenFraction2 + num15 * ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 > num21)) ? num21 : num22))))));
						break;
					}
					case DynamicResScalePolicyType.ReturnsPercentage:
					{
						float num = array[(int)dynamicResScalerSlot].method();
						float minScreenFraction = m_MinScreenFraction;
						float maxScreenFraction = m_MaxScreenFraction;
						float num2 = 5f;
						float num3 = num;
						uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
						float currentFraction;
						if (!(((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))) / 100f < minScreenFraction))
						{
							float num6 = 5f;
							float num7 = num;
							uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
							uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
							if (((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : ((!(num7 > num6)) ? num6 : num7)))))) / 100f > maxScreenFraction)
							{
								currentFraction = maxScreenFraction;
							}
							else
							{
								float num10 = 5f;
								float num11 = num;
								uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
								uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
								currentFraction = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : ((!(num11 > num10)) ? num10 : num11)))))) / 100f;
							}
						}
						else
						{
							currentFraction = minScreenFraction;
						}
						m_CurrentFraction = currentFraction;
						break;
					}
					}
				}
				float currentFraction2 = m_CurrentFraction;
				float prevFraction = m_PrevFraction;
				bool forceSoftwareFallback = m_ForceSoftwareFallback;
				m_PrevFraction = currentFraction2;
				bool flag2;
				int num26;
				if (forceSoftwareFallback)
				{
					uint num25 = ((currentFraction2 != prevFraction) ? 1u : 0u) & 1u;
					flag2 = false;
					num26 = (int)num25;
				}
				else
				{
					DynamicResolutionType dynamicResolutionType = type;
					if (dynamicResolutionType != DynamicResolutionType.Hardware)
					{
						uint num27 = ((currentFraction2 != prevFraction) ? 1u : 0u) & 1u;
						flag2 = false;
						num26 = (int)num27;
					}
					else
					{
						flag2 = FlushScalableBufferManagerState();
						if (global::UnityEngine.ScalableBufferManager.widthScaleFactor == m_PrevHWScaleWidth)
						{
							if (global::UnityEngine.ScalableBufferManager.heightScaleFactor == m_PrevHWScaleHeight)
							{
								num26 = ((dynamicResolutionType == DynamicResolutionType.Hardware) ? ((!forceSoftwareFallback) ? (((currentFraction2 != prevFraction) ? 1 : 0) & 1) : 0) : 0);
							}
							else
							{
								num26 = ((dynamicResolutionType == DynamicResolutionType.Hardware) ? ((!forceSoftwareFallback) ? (((currentFraction2 != prevFraction) ? 1 : 0) & 1) : 0) : 0);
								flag2 = true;
							}
						}
						else
						{
							num26 = ((!forceSoftwareFallback) ? (((currentFraction2 != prevFraction) ? 1 : 0) & 1) : 0);
							flag2 = true;
						}
					}
				}
				if (OnResolutionChange != null && (num26 | (flag2 ? 1 : 0)) != 0)
				{
					OnResolutionChange();
				}
				s_ActiveInstanceDirty = false;
				m_PrevHWScaleWidth = global::UnityEngine.ScalableBufferManager.widthScaleFactor;
				m_PrevHWScaleHeight = global::UnityEngine.ScalableBufferManager.heightScaleFactor;
			}
			else
			{
				bool flag = FlushScalableBufferManagerState();
				s_ActiveInstanceDirty = false;
			}
		}

		public bool SoftwareDynamicResIsEnabled()
		{
			if (m_CurrentCameraRequest)
			{
				if (!m_Enabled)
				{
					return false;
				}
				if (m_CurrentFraction == 1f && !m_RunUpscalerFilterOnFullResolution && filter != DynamicResUpscaleFilter.EdgeAdaptiveScalingUpres)
				{
					return false;
				}
				if (m_ForceSoftwareFallback)
				{
					return true;
				}
				return type == DynamicResolutionType.Software;
			}
			return false;
		}

		public bool HardwareDynamicResIsEnabled()
		{
			if (!m_ForceSoftwareFallback)
			{
				if (!m_CurrentCameraRequest)
				{
					return false;
				}
				if (!m_Enabled)
				{
					return false;
				}
				return type == DynamicResolutionType.Hardware;
			}
			return false;
		}

		public bool RequestsHardwareDynamicResolution()
		{
			if (m_ForceSoftwareFallback)
			{
				return false;
			}
			return type == DynamicResolutionType.Hardware;
		}

		public bool DynamicResolutionEnabled()
		{
			if (m_CurrentCameraRequest)
			{
				if (!m_Enabled)
				{
					return false;
				}
				if (m_CurrentFraction == 1f)
				{
					if (m_RunUpscalerFilterOnFullResolution)
					{
						return true;
					}
					return filter == DynamicResUpscaleFilter.EdgeAdaptiveScalingUpres;
				}
				return true;
			}
			return false;
		}

		public void ForceSoftwareFallback()
		{
			m_ForceSoftwareFallback = true;
		}

		public global::UnityEngine.Vector2Int GetScaledSize(global::UnityEngine.Vector2Int size)
		{
			bool enabled = m_Enabled;
			cachedOriginalSize = size;
			global::UnityEngine.Vector2Int result;
			if (!enabled)
			{
				result = size;
			}
			else
			{
				if (!m_CurrentCameraRequest)
				{
					return size;
				}
				result = (m_LastScaledSize = ApplyScalesOnSize(size, GetResolvedScale()));
			}
			return result;
		}

		public global::UnityEngine.Vector2Int ApplyScalesOnSize(global::UnityEngine.Vector2Int size)
		{
			return ApplyScalesOnSize(size, GetResolvedScale());
		}

		internal global::UnityEngine.Vector2Int ApplyScalesOnSize(global::UnityEngine.Vector2Int size, global::UnityEngine.Vector2 scales)
		{
			int val;
			int val2;
			if (!m_ForceSoftwareFallback)
			{
				if (type == DynamicResolutionType.Hardware)
				{
					int num;
					if ((float)global::System.Math.Ceiling(scales.x * (float)size.x) == float.PositiveInfinity)
					{
						num = int.MinValue;
					}
					else
					{
						float num2 = (float)global::System.Math.Ceiling(scales.x * (float)size.x);
						num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
					}
					int num3;
					if ((float)global::System.Math.Ceiling(scales.y * (float)size.y) == float.PositiveInfinity)
					{
						num3 = int.MinValue;
					}
					else
					{
						float num4 = (float)global::System.Math.Ceiling(scales.y * (float)size.y);
						num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
					}
					val = num3;
					val2 = num;
				}
				else
				{
					int num5;
					if ((float)global::System.Math.Ceiling(scales.x * (float)size.x) == float.PositiveInfinity)
					{
						num5 = 0;
					}
					else
					{
						float num6 = (float)global::System.Math.Ceiling(scales.x * (float)size.x);
						num5 = (((((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) & 1) != 0) ? 1 : 0);
					}
					byte num7 = (byte)num5;
					int num8;
					if ((float)global::System.Math.Ceiling(scales.x * (float)size.x) == float.PositiveInfinity)
					{
						num8 = int.MinValue;
					}
					else
					{
						float num9 = (float)global::System.Math.Ceiling(scales.x * (float)size.x);
						num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
					}
					int num10 = num7 + num8;
					int num11;
					if ((float)global::System.Math.Ceiling(scales.y * (float)size.y) == float.PositiveInfinity)
					{
						num11 = 0;
					}
					else
					{
						float num12 = (float)global::System.Math.Ceiling(scales.y * (float)size.y);
						num11 = (((((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0) & 1) != 0) ? 1 : 0);
					}
					byte num13 = (byte)num11;
					int num14;
					if ((float)global::System.Math.Ceiling(scales.y * (float)size.y) == float.PositiveInfinity)
					{
						num14 = int.MinValue;
					}
					else
					{
						float num15 = (float)global::System.Math.Ceiling(scales.y * (float)size.y);
						num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
					}
					val = num13 + num14;
					val2 = num10;
				}
			}
			else
			{
				int num16;
				if ((float)global::System.Math.Ceiling(scales.x * (float)size.x) == float.PositiveInfinity)
				{
					num16 = 0;
				}
				else
				{
					float num17 = (float)global::System.Math.Ceiling(scales.x * (float)size.x);
					num16 = (((((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0) & 1) != 0) ? 1 : 0);
				}
				byte num18 = (byte)num16;
				int num19;
				if ((float)global::System.Math.Ceiling(scales.x * (float)size.x) == float.PositiveInfinity)
				{
					num19 = int.MinValue;
				}
				else
				{
					float num20 = (float)global::System.Math.Ceiling(scales.x * (float)size.x);
					num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
				}
				int num21 = num18 + num19;
				int num22;
				if ((float)global::System.Math.Ceiling(scales.y * (float)size.y) == float.PositiveInfinity)
				{
					num22 = 0;
				}
				else
				{
					float num23 = (float)global::System.Math.Ceiling(scales.y * (float)size.y);
					num22 = (((((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0) & 1) != 0) ? 1 : 0);
				}
				byte num24 = (byte)num22;
				int num25;
				if ((float)global::System.Math.Ceiling(scales.y * (float)size.y) == float.PositiveInfinity)
				{
					num25 = int.MinValue;
				}
				else
				{
					float num26 = (float)global::System.Math.Ceiling(scales.y * (float)size.y);
					num25 = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
				}
				val = num24 + num25;
				val2 = num21;
			}
			return new global::UnityEngine.Vector2Int(global::System.Math.Min(val2, size.x), global::System.Math.Min(val, size.y));
		}

		public float GetCurrentScale()
		{
			if (!m_Enabled)
			{
				return 1f;
			}
			if (!m_CurrentCameraRequest)
			{
				return 1f;
			}
			return m_CurrentFraction;
		}

		public global::UnityEngine.Vector2Int GetLastScaledSize()
		{
			return m_LastScaledSize;
		}

		public float GetLowResMultiplier(float targetLowRes)
		{
			return GetLowResMultiplier(targetLowRes, m_CachedSettings.lowResTransparencyMinimumThreshold);
		}

		public float GetLowResMultiplier(float targetLowRes, float minimumThreshold)
		{
			if (!m_Enabled)
			{
				return targetLowRes;
			}
			float num = global::System.Math.Min(minimumThreshold / 100f, targetLowRes);
			float currentFraction = m_CurrentFraction;
			if (currentFraction * targetLowRes >= num)
			{
				return targetLowRes;
			}
			if (num / currentFraction < 0f)
			{
				return 0f;
			}
			float num2 = num / currentFraction;
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			return (num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))));
		}

		static DynamicResolutionHandler()
		{
			ScalerContainer[] array = new ScalerContainer[2];
			PerformDynamicRes method = DefaultDynamicResMethod;
			array[0] = new ScalerContainer
			{
				type = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor,
				method = method
			};
			PerformDynamicRes method2 = DefaultDynamicResMethod;
			array[1] = new ScalerContainer
			{
				type = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor,
				method = method2
			};
			s_ScalerContainers = array;
			s_CameraUpscaleFilters = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.DynamicResUpscaleFilter>();
			s_CameraInstances = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.DynamicResolutionHandler>(32);
			s_DefaultInstance = new DynamicResolutionHandler();
			s_ActiveInstance = s_DefaultInstance;
			s_ActiveCameraId = 0;
			s_ActiveInstanceDirty = true;
			s_GlobalHwFraction = 1f;
			s_GlobalHwUpresActive = false;
		}
	}
}
