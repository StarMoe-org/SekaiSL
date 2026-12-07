using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal class HDRDebugViewPass : ScriptableRenderPass
	{
		private enum HDRDebugPassId
		{
			CIExyPrepass,
			DebugViewPass
		}

		private class PassData
		{
			internal global::UnityEngine.Material material;

			internal HDRDebugMode hdrDebugMode;

			internal global::UnityEngine.Vector4 luminanceParameters;

			internal CameraData cameraData;
		}

		internal class ShaderConstants
		{
			public static readonly int _DebugHDRModeId = global::UnityEngine.Shader.PropertyToID("_DebugHDRMode");

			public static readonly int _HDRDebugParamsId = global::UnityEngine.Shader.PropertyToID("_HDRDebugParams");

			public static readonly int _xyTextureId = global::UnityEngine.Shader.PropertyToID("_xyBuffer");

			public static readonly int _SizeOfHDRXYMapping = 512;

			public static readonly int _CIExyUAVIndex = 1;
		}

		private PassData m_PassData;

		private global::UnityEngine.Rendering.RTHandle m_CIExyTarget;

		private global::UnityEngine.Rendering.RTHandle m_PassthroughRT;

		private global::UnityEngine.Rendering.RTHandle m_CameraTargetHandle;

		public HDRDebugViewPass(global::UnityEngine.Material mat)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("HDRDebugViewPass");
			renderPassEvent = (RenderPassEvent)1003;
			m_PassData = new PassData
			{
				material = mat
			};
			useNativeRenderPass = false;
		}

		public static void ConfigureDescriptor(ref global::UnityEngine.RenderTextureDescriptor descriptor)
		{
			descriptor.useMipMap = false;
			descriptor.autoGenerateMips = false;
			descriptor.useDynamicScale = true;
			descriptor.depthBufferBits = 0;
		}

		public static void ConfigureDescriptorForCIEPrepass(ref global::UnityEngine.RenderTextureDescriptor descriptor)
		{
			descriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat;
			descriptor.height = (descriptor.width = ShaderConstants._SizeOfHDRXYMapping);
			descriptor.enableRandomWrite = true;
			descriptor.msaaSamples = 1;
			descriptor.dimension = global::UnityEngine.Rendering.TextureDimension.Tex2D;
			descriptor.vrUsage = global::UnityEngine.VRTextureUsage.None;
		}

		internal static global::UnityEngine.Vector4 GetLuminanceParameters(ref CameraData cameraData)
		{
			float x = global::UnityEngine.Vector4.zero.x;
			float y = global::UnityEngine.Vector4.zero.y;
			float z = global::UnityEngine.Vector4.zero.z;
			float w = global::UnityEngine.Vector4.zero.w;
			float z3;
			if (cameraData.isHDROutputActive)
			{
				UniversalRenderPipeline.GetHDROutputLuminanceParameters(tonemapping: global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<Tonemapping>(), hdrDisplayInformation: cameraData.hdrDisplayInformation, hdrDisplayColorGamut: cameraData.hdrDisplayColorGamut, hdrOutputParameters: out var hdrOutputParameters);
				float x2 = hdrOutputParameters.x;
				float y2 = hdrOutputParameters.y;
				float z2 = hdrOutputParameters.z;
				w = hdrOutputParameters.w;
				z3 = z2;
				y = y2;
				x = x2;
			}
			else
			{
				z3 = 1f;
			}
			return new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z3,
				w = w
			};
		}

		private static void ExecuteCIExyPrepass(global::UnityEngine.Rendering.CommandBuffer cmd, PassData data, global::UnityEngine.Rendering.RTHandle sourceTexture, global::UnityEngine.Rendering.RTHandle xyTarget, global::UnityEngine.Rendering.RTHandle destTexture)
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = new global::UnityEngine.Rendering.ProfilingSampler("Generate HDR DebugView CIExy");
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, destTexture, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, global::UnityEngine.Rendering.ClearFlag.None, default);
				int sizeOfHDRXYMapping = ShaderConstants._SizeOfHDRXYMapping;
				cmd.SetRandomWriteTarget(ShaderConstants._CIExyUAVIndex, xyTarget);
				data.material.SetVector(ShaderConstants._HDRDebugParamsId, new global::UnityEngine.Vector4
				{
					x = sizeOfHDRXYMapping,
					y = sizeOfHDRXYMapping
				});
				data.material.SetVector(ShaderPropertyId.hdrOutputLuminanceParams, data.luminanceParameters);
				float y;
				float x2;
				if (sourceTexture.useScaling)
				{
					global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = sourceTexture.rtHandleProperties;
					global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties2 = sourceTexture.rtHandleProperties;
					float x = rtHandleProperties.rtHandleScale.x;
					y = rtHandleProperties2.rtHandleScale.y;
					x2 = x;
				}
				else
				{
					x2 = global::UnityEngine.Vector2.one.x;
					y = global::UnityEngine.Vector2.one.y;
				}
				global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, sourceTexture, new global::UnityEngine.Vector4
				{
					x = x2,
					y = y
				}, data.material, 0);
				cmd.ClearRandomWriteTargets();
			}
		}

		private static void ExecuteHDRDebugViewFinalPass(global::UnityEngine.Rendering.CommandBuffer cmd, PassData data, global::UnityEngine.Rendering.RTHandle sourceTexture, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Rendering.RTHandle xyTarget)
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = new global::UnityEngine.Rendering.ProfilingSampler("HDR DebugView");
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				if (data.cameraData.isHDROutputActive)
				{
					global::UnityEngine.Rendering.HDROutputUtils.ConfigureHDROutput(data.material, data.cameraData.hdrDisplayColorGamut, global::UnityEngine.Rendering.HDROutputUtils.Operation.ColorEncoding);
				}
				data.material.SetTexture(ShaderConstants._xyTextureId, xyTarget);
				global::UnityEngine.Material material = data.material;
				int sizeOfHDRXYMapping = ShaderConstants._SizeOfHDRXYMapping;
				material.SetVector(ShaderConstants._HDRDebugParamsId, new global::UnityEngine.Vector4
				{
					x = sizeOfHDRXYMapping,
					y = sizeOfHDRXYMapping
				});
				data.material.SetVector(ShaderPropertyId.hdrOutputLuminanceParams, data.luminanceParameters);
				data.material.SetInteger(ShaderConstants._DebugHDRModeId, (int)data.hdrDebugMode);
				RenderingUtils.FinalBlit(material: data.material, cmd: cmd, cameraData: ref data.cameraData, source: sourceTexture, destination: destination, loadAction: global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, storeAction: global::UnityEngine.Rendering.RenderBufferStoreAction.Store, passIndex: 1);
			}
		}

		public void Dispose()
		{
			m_CIExyTarget?.Release();
			m_PassthroughRT?.Release();
			m_CameraTargetHandle?.Release();
		}

		public void Setup(ref CameraData cameraData, HDRDebugMode hdrdebugMode)
		{
			global::UnityEngine.RenderTextureDescriptor descriptor = cameraData.cameraTargetDescriptor;
			DebugHandler.ConfigureColorDescriptorForDebugScreen(ref descriptor, cameraData.pixelWidth, cameraData.pixelHeight);
			bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_PassthroughRT, (global::UnityEngine.RenderTextureDescriptor)descriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_HDRDebugDummyRT");
			ConfigureDescriptorForCIEPrepass(ref descriptor);
			bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_CIExyTarget, in descriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_xyBuffer");
			m_PassData.hdrDebugMode = hdrdebugMode;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			m_PassData.luminanceParameters = GetLuminanceParameters(ref renderingData.cameraData);
			m_PassData.cameraData = renderingData.cameraData;
			global::UnityEngine.Rendering.RTHandle cameraColorTargetHandle = renderingData.cameraData.renderer.cameraColorTargetHandle;
			global::UnityEngine.Rendering.RenderTargetIdentifier cameraTargetIdentifier = RenderingUtils.GetCameraTargetIdentifier(ref renderingData);
			if (m_CameraTargetHandle != cameraTargetIdentifier)
			{
				m_CameraTargetHandle?.Release();
				m_CameraTargetHandle = global::UnityEngine.Rendering.RTHandles.Alloc(cameraTargetIdentifier);
			}
			m_PassData.material.enabledKeywords = null;
			global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(commandBuffer, m_CIExyTarget, global::UnityEngine.Rendering.ClearFlag.Color, default, 0, global::UnityEngine.CubemapFace.Unknown, -1);
			ExecutePass(commandBuffer, m_PassData, cameraColorTargetHandle, m_CIExyTarget);
		}

		private void ExecutePass(global::UnityEngine.Rendering.CommandBuffer cmd, PassData data, global::UnityEngine.Rendering.RTHandle sourceTexture, global::UnityEngine.Rendering.RTHandle xyTarget)
		{
			ExecuteCIExyPrepass(cmd, data, sourceTexture, xyTarget, m_PassthroughRT);
			ExecuteHDRDebugViewFinalPass(cmd, data, m_PassthroughRT, m_CameraTargetHandle, xyTarget);
			ScriptableRenderer renderer = data.cameraData.renderer;
			global::UnityEngine.Rendering.RTHandle cameraTargetHandle = m_CameraTargetHandle;
			renderer.ConfigureCameraTarget(cameraTargetHandle, cameraTargetHandle);
		}
	}
}
