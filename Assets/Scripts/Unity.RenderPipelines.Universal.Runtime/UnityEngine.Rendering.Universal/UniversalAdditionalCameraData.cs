using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.DisallowMultipleComponent]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Camera))]
	[global::UnityEngine.ImageEffectAllowedInSceneView]
	[global::UnityEngine.ExecuteAlways]
	public class UniversalAdditionalCameraData : global::UnityEngine.MonoBehaviour, global::UnityEngine.ISerializationCallbackReceiver, global::UnityEngine.Rendering.IAdditionalData
	{
		private const string k_GizmoPath = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/";

		private const string k_BaseCameraGizmoPath = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_Base.png";

		private const string k_OverlayCameraGizmoPath = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_Base.png";

		private const string k_PostProcessingGizmoPath = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_PostProcessing.png";

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("renderShadows")]
		[global::UnityEngine.SerializeField]
		private bool m_RenderShadows = true;

		[global::UnityEngine.SerializeField]
		private CameraOverrideOption m_RequiresDepthTextureOption = CameraOverrideOption.UsePipelineSettings;

		[global::UnityEngine.SerializeField]
		private CameraOverrideOption m_RequiresOpaqueTextureOption = CameraOverrideOption.UsePipelineSettings;

		[global::UnityEngine.SerializeField]
		private CameraRenderType m_CameraType;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Camera> m_Cameras = new global::System.Collections.Generic.List<global::UnityEngine.Camera>();

		[global::UnityEngine.SerializeField]
		private int m_RendererIndex = -1;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.LayerMask m_VolumeLayerMask = 1;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Transform m_VolumeTrigger;

		[global::UnityEngine.SerializeField]
		private VolumeFrameworkUpdateMode m_VolumeFrameworkUpdateModeOption = VolumeFrameworkUpdateMode.UsePipelineSettings;

		[global::UnityEngine.SerializeField]
		private bool m_RenderPostProcessing;

		[global::UnityEngine.SerializeField]
		private AntialiasingMode m_Antialiasing;

		[global::UnityEngine.SerializeField]
		private AntialiasingQuality m_AntialiasingQuality = AntialiasingQuality.High;

		[global::UnityEngine.SerializeField]
		private bool m_StopNaN;

		[global::UnityEngine.SerializeField]
		private bool m_Dithering;

		[global::UnityEngine.SerializeField]
		private bool m_ClearDepth = true;

		[global::UnityEngine.SerializeField]
		private bool m_AllowXRRendering = true;

		[global::UnityEngine.SerializeField]
		private bool m_AllowHDROutput = true;

		[global::UnityEngine.SerializeField]
		private bool m_UseScreenCoordOverride;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector4 m_ScreenSizeOverride;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector4 m_ScreenCoordScaleBias;

		[global::System.NonSerializedAttribute]
		private global::UnityEngine.Camera m_Camera;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("requiresDepthTexture")]
		private bool m_RequiresDepthTexture;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("requiresColorTexture")]
		private bool m_RequiresColorTexture;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private float m_Version = 2f;

		[global::System.NonSerializedAttribute]
		private MotionVectorsPersistentData m_MotionVectorsPersistentData = new MotionVectorsPersistentData();

		[global::System.NonSerializedAttribute]
		private TaaPersistentData m_TaaPersistentData = new TaaPersistentData();

		[global::UnityEngine.SerializeField]
		internal TemporalAA.Settings m_TaaSettings = TemporalAA.Settings.Create();

		private static UniversalAdditionalCameraData s_DefaultAdditionalCameraData;

		private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeStack> s_CachedVolumeStacks;

		private global::UnityEngine.Rendering.VolumeStack m_VolumeStack;

		public float version => m_Version;

		internal static UniversalAdditionalCameraData defaultAdditionalCameraData
		{
			get
			{
				if (s_DefaultAdditionalCameraData == null)
				{
					s_DefaultAdditionalCameraData = new UniversalAdditionalCameraData();
				}
				return s_DefaultAdditionalCameraData;
			}
		}

		internal global::UnityEngine.Camera camera
		{
			get
			{
				if (!m_Camera)
				{
					bool flag = gameObject.TryGetComponent<global::UnityEngine.Camera>(out m_Camera);
				}
				return m_Camera;
			}
		}

		public bool renderShadows
		{
			get
			{
				return m_RenderShadows;
			}
			set
			{
				m_RenderShadows = value;
			}
		}

		public CameraOverrideOption requiresDepthOption
		{
			get
			{
				return m_RequiresDepthTextureOption;
			}
			set
			{
				m_RequiresDepthTextureOption = value;
			}
		}

		public CameraOverrideOption requiresColorOption
		{
			get
			{
				return m_RequiresOpaqueTextureOption;
			}
			set
			{
				m_RequiresOpaqueTextureOption = value;
			}
		}

		public CameraRenderType renderType
		{
			get
			{
				return m_CameraType;
			}
			set
			{
				m_CameraType = value;
			}
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Camera> cameraStack
		{
			get
			{
				if (m_CameraType == CameraRenderType.Base)
				{
					if (scriptableRenderer.SupportsCameraStackingType(CameraRenderType.Base))
					{
						return m_Cameras;
					}
					global::UnityEngine.Debug.LogWarning($"{(gameObject.GetComponent<global::UnityEngine.Camera>().name)}: This camera has a ScriptableRenderer that doesn't support camera stacking. Camera stack is null.");
					return null;
				}
				global::UnityEngine.Debug.LogWarning($"{(gameObject.GetComponent<global::UnityEngine.Camera>().name)}: This camera is of {m_CameraType} type. Only Base cameras can have a camera stack.");
				return null;
			}
		}

		public bool clearDepth => m_ClearDepth;

		public bool requiresDepthTexture
		{
			get
			{
				CameraOverrideOption requiresDepthTextureOption = m_RequiresDepthTextureOption;
				if (requiresDepthTextureOption == CameraOverrideOption.UsePipelineSettings)
				{
					return UniversalRenderPipeline.asset.supportsCameraDepthTexture;
				}
				return requiresDepthTextureOption == CameraOverrideOption.On;
			}
			set
			{
				m_RequiresDepthTextureOption = (value ? CameraOverrideOption.On : CameraOverrideOption.Off);
			}
		}

		public bool requiresColorTexture
		{
			get
			{
				CameraOverrideOption requiresOpaqueTextureOption = m_RequiresOpaqueTextureOption;
				if (requiresOpaqueTextureOption == CameraOverrideOption.UsePipelineSettings)
				{
					return UniversalRenderPipeline.asset.supportsCameraOpaqueTexture;
				}
				return requiresOpaqueTextureOption == CameraOverrideOption.On;
			}
			set
			{
				m_RequiresOpaqueTextureOption = (value ? CameraOverrideOption.On : CameraOverrideOption.Off);
			}
		}

		public ScriptableRenderer scriptableRenderer
		{
			get
			{
				if (UniversalRenderPipeline.asset is not null)
				{
					bool flag = UniversalRenderPipeline.asset.ValidateRendererData(m_RendererIndex);
					UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
					int num;
					if (flag)
					{
						num = m_RendererIndex;
					}
					else
					{
						num = asset.m_DefaultRendererIndex;
						global::UnityEngine.Debug.LogWarning("Renderer at <b>index " + m_RendererIndex + "</b> is missing for camera <b>" + camera.name + "</b>, falling back to Default Renderer. <b>" + UniversalRenderPipeline.asset.m_RendererDataList[num].name + "</b>", UniversalRenderPipeline.asset);
						asset = UniversalRenderPipeline.asset;
					}
					return asset.GetRenderer(num);
				}
				return null;
			}
		}

		public global::UnityEngine.LayerMask volumeLayerMask
		{
			get
			{
				return m_VolumeLayerMask;
			}
			set
			{
				m_VolumeLayerMask = value;
			}
		}

		public global::UnityEngine.Transform volumeTrigger
		{
			get
			{
				return m_VolumeTrigger;
			}
			set
			{
				m_VolumeTrigger = value;
			}
		}

		internal VolumeFrameworkUpdateMode volumeFrameworkUpdateMode
		{
			get
			{
				return m_VolumeFrameworkUpdateModeOption;
			}
			set
			{
				m_VolumeFrameworkUpdateModeOption = value;
			}
		}

		public bool requiresVolumeFrameworkUpdate
		{
			get
			{
				VolumeFrameworkUpdateMode volumeFrameworkUpdateMode = m_VolumeFrameworkUpdateModeOption;
				if (volumeFrameworkUpdateMode == VolumeFrameworkUpdateMode.UsePipelineSettings)
				{
					volumeFrameworkUpdateMode = (VolumeFrameworkUpdateMode)(((UniversalRenderPipeline.asset.volumeFrameworkUpdateMode == VolumeFrameworkUpdateMode.ViaScripting) ? 1 : 0) & 1);
				}
				return volumeFrameworkUpdateMode == VolumeFrameworkUpdateMode.EveryFrame;
			}
		}

		public global::UnityEngine.Rendering.VolumeStack volumeStack
		{
			get
			{
				return m_VolumeStack;
			}
			set
			{
				if (value == null)
				{
					global::UnityEngine.Rendering.VolumeStack volumeStack = m_VolumeStack;
					if (volumeStack == null)
					{
						m_VolumeStack = value;
						return;
					}
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeStack> list = s_CachedVolumeStacks;
					if (list == null)
					{
						s_CachedVolumeStacks = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeStack>(4);
						list = s_CachedVolumeStacks;
						volumeStack = m_VolumeStack;
					}
					list.Add(volumeStack);
				}
				m_VolumeStack = value;
			}
		}

		public bool renderPostProcessing
		{
			get
			{
				return m_RenderPostProcessing;
			}
			set
			{
				m_RenderPostProcessing = value;
			}
		}

		public AntialiasingMode antialiasing
		{
			get
			{
				return m_Antialiasing;
			}
			set
			{
				m_Antialiasing = value;
			}
		}

		public AntialiasingQuality antialiasingQuality
		{
			get
			{
				return m_AntialiasingQuality;
			}
			set
			{
				m_AntialiasingQuality = value;
			}
		}

		internal ref TemporalAA.Settings taaSettings => ref m_TaaSettings;

		internal TaaPersistentData taaPersistentData => m_TaaPersistentData;

		internal MotionVectorsPersistentData motionVectorsPersistentData => m_MotionVectorsPersistentData;

		public bool resetHistory
		{
			get
			{
				return m_TaaSettings.resetHistoryFrames != 0;
			}
			set
			{
				int resetHistoryFrames = m_TaaSettings.resetHistoryFrames;
				MotionVectorsPersistentData motionVectorsPersistentData = m_MotionVectorsPersistentData;
				m_TaaSettings.resetHistoryFrames = resetHistoryFrames + (value ? 1 : 0);
				motionVectorsPersistentData.Reset();
				int frameCount = global::UnityEngine.Time.frameCount;
				m_TaaSettings.jitterFrameCountOffset = 0 - frameCount;
			}
		}

		public bool stopNaN
		{
			get
			{
				return m_StopNaN;
			}
			set
			{
				m_StopNaN = value;
			}
		}

		public bool dithering
		{
			get
			{
				return m_Dithering;
			}
			set
			{
				m_Dithering = value;
			}
		}

		public bool allowXRRendering
		{
			get
			{
				return m_AllowXRRendering;
			}
			set
			{
				m_AllowXRRendering = value;
			}
		}

		public bool useScreenCoordOverride
		{
			get
			{
				return m_UseScreenCoordOverride;
			}
			set
			{
				m_UseScreenCoordOverride = value;
			}
		}

		public global::UnityEngine.Vector4 screenSizeOverride
		{
			get
			{
				return m_ScreenSizeOverride;
			}
			set
			{
				m_ScreenSizeOverride = value;
			}
		}

		public global::UnityEngine.Vector4 screenCoordScaleBias
		{
			get
			{
				return m_ScreenCoordScaleBias;
			}
			set
			{
				m_ScreenCoordScaleBias = value;
			}
		}

		public bool allowHDROutput
		{
			get
			{
				return m_AllowHDROutput;
			}
			set
			{
				m_AllowHDROutput = value;
			}
		}

		internal void UpdateCameraStack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Camera> cameras = m_Cameras;
			int count = cameras.Count;
			int num = cameras.RemoveAll((global::UnityEngine.Camera cam) => cam == null);
			int count2 = m_Cameras.Count;
			if (count != count2)
			{
				string[] array = new string[6] { name, ": ", null, null, null, null };
				int num2 = count - count2;
				array[2] = num2.ToString();
				array[3] = " camera overlay";
				array[4] = ((num2 <= 1) ? "" : "s");
				array[5] = " no longer exists and will be removed from the camera stack.";
				global::UnityEngine.Debug.LogWarning(string.Concat(array));
			}
		}

		public void SetRenderer(int index)
		{
			m_RendererIndex = index;
		}

		internal void GetOrCreateVolumeStack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeStack> list = s_CachedVolumeStacks;
			if (list != null)
			{
				int count = list.Count;
				if (count >= 1)
				{
					volumeStack = list[count + -1];
					s_CachedVolumeStacks.RemoveAt(count + -1);
				}
			}
			if (m_VolumeStack == null)
			{
				volumeStack = global::UnityEngine.Rendering.VolumeManager.instance.CreateStack();
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			if (m_Version <= 1f)
			{
				bool flag = m_RequiresDepthTexture;
				bool flag2 = m_RequiresColorTexture;
				m_RequiresDepthTextureOption = (flag ? CameraOverrideOption.On : CameraOverrideOption.Off);
				m_RequiresOpaqueTextureOption = (flag2 ? CameraOverrideOption.On : CameraOverrideOption.Off);
			}
		}

		public void OnDrawGizmos()
		{
			string value = (((uint)m_CameraType >= 2u) ? "" : "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_Base.png");
			if (!string.IsNullOrEmpty(value))
			{
				global::UnityEngine.Gizmos.DrawIcon(transform.position, value, allowScaling: true, new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
			}
			if (m_RenderPostProcessing)
			{
				global::UnityEngine.Gizmos.DrawIcon(transform.position, "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_PostProcessing.png", allowScaling: true, new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
			}
		}

		public void OnDestroy()
		{
			if (camera.cameraType != global::UnityEngine.CameraType.SceneView)
			{
				scriptableRenderer?.ReleaseRenderTargets();
			}
			((global::UnityEngine.Camera)null).DestroyVolumeStack(this);
			m_TaaPersistentData?.DeallocateTargets();
		}
	}
}
