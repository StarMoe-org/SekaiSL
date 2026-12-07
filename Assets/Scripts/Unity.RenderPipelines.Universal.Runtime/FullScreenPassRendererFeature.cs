using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FullScreenPassRendererFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature, global::UnityEngine.ISerializationCallbackReceiver
{
	public enum InjectionPoint
	{
		BeforeRenderingTransparents = 450,
		BeforeRenderingPostProcessing = 550,
		AfterRenderingPostProcessing = 600
	}

	internal class FullScreenRenderPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private global::UnityEngine.Material m_Material;

		private int m_PassIndex;

		private bool m_CopyActiveColor;

		private bool m_BindDepthStencilAttachment;

		private global::UnityEngine.Rendering.RTHandle m_CopiedColor;

		private static global::UnityEngine.MaterialPropertyBlock s_SharedPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();

		public FullScreenRenderPass(string passName)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(passName);
		}

		public void SetupMembers(global::UnityEngine.Material material, int passIndex, bool copyActiveColor, bool bindDepthStencilAttachment)
		{
			m_Material = material;
			m_PassIndex = passIndex;
			m_CopyActiveColor = copyActiveColor;
			m_BindDepthStencilAttachment = bindDepthStencilAttachment;
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			ResetTarget();
			if (m_CopyActiveColor)
			{
				ReAllocate(renderingData.cameraData.cameraTargetDescriptor);
			}
		}

		internal void ReAllocate(global::UnityEngine.RenderTextureDescriptor desc)
		{
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = desc;
			renderTextureDescriptor.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor descriptor = renderTextureDescriptor;
			descriptor.depthBufferBits = 0;
			global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref m_CopiedColor, in descriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_FullscreenPassColorCopy");
		}

		public void Dispose()
		{
			m_CopiedColor?.Release();
		}

		private static void ExecuteCopyColorPass(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle sourceTexture)
		{
			global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, sourceTexture, new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f
			}, 0f, bilinear: false);
		}

		private static void ExecuteMainPass(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle sourceTexture, global::UnityEngine.Material material, int passIndex)
		{
			s_SharedPropertyBlock.Clear();
			if (sourceTexture != null)
			{
				s_SharedPropertyBlock.SetTexture(global::UnityEngine.Rendering.Universal.ShaderPropertyId.blitTexture, sourceTexture);
			}
			s_SharedPropertyBlock.SetVector(global::UnityEngine.Rendering.Universal.ShaderPropertyId.blitScaleBias, new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f
			});
			global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
			if (cmd == null)
			{
				throw new global::System.NullReferenceException();
			}
			cmd.DrawProcedural(identity, material, passIndex, global::UnityEngine.MeshTopology.Triangles, 3, 1, s_SharedPropertyBlock);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				if (m_CopyActiveColor)
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(commandBuffer, m_CopiedColor);
					ExecuteCopyColorPass(commandBuffer, renderingData.cameraData.renderer.cameraColorTargetHandle);
				}
				bool bindDepthStencilAttachment = m_BindDepthStencilAttachment;
				global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer = renderingData.cameraData.renderer;
				if (bindDepthStencilAttachment)
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(commandBuffer, renderer.cameraColorTargetHandle, renderingData.cameraData.renderer.cameraDepthTargetHandle);
				}
				else
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(commandBuffer, renderer.cameraColorTargetHandle);
				}
				ExecuteMainPass(commandBuffer, (!m_CopyActiveColor) ? null : m_CopiedColor, m_Material, m_PassIndex);
			}
		}
	}

	private enum Version
	{
		Uninitialised = -1,
		Initial = 0,
		AddFetchColorBufferCheckbox = 1,
		Count = 2,
		Latest = AddFetchColorBufferCheckbox
	}

	public InjectionPoint injectionPoint = InjectionPoint.AfterRenderingPostProcessing;

	public bool fetchColorBuffer = true;

	public global::UnityEngine.Rendering.Universal.ScriptableRenderPassInput requirements;

	public global::UnityEngine.Material passMaterial;

	internal bool showAdditionalProperties;

	public int passIndex;

	public bool bindDepthStencilAttachment;

	private FullScreenRenderPass m_FullScreenPass;

	[global::UnityEngine.SerializeField]
	[global::UnityEngine.HideInInspector]
	private Version m_Version = Version.Uninitialised;

	public override void Create()
	{
		m_FullScreenPass = new FullScreenRenderPass(name);
	}

	internal override bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out global::UnityEngine.Rendering.Universal.RenderingLayerUtils.Event atEvent, out global::UnityEngine.Rendering.Universal.RenderingLayerUtils.MaskSize maskSize)
	{
		atEvent = global::UnityEngine.Rendering.Universal.RenderingLayerUtils.Event.Opaque;
		maskSize = global::UnityEngine.Rendering.Universal.RenderingLayerUtils.MaskSize.Bits8;
		return false;
	}

	public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
	{
		global::UnityEngine.CameraType cameraType = renderingData.cameraData.cameraType;
		if (cameraType == global::UnityEngine.CameraType.Preview || cameraType == global::UnityEngine.CameraType.Reflection)
		{
			return;
		}
		object[] array;
		string format;
		if (passMaterial == null)
		{
			array = new object[1];
			string text = name;
			if (text != null)
			{
				if (!(text is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = text;
				format = "The full screen feature \"{0}\" will not execute - no material is assigned. Please make sure a material is assigned for this feature on the renderer asset.";
			}
			else
			{
				array[0] = text;
				format = "The full screen feature \"{0}\" will not execute - no material is assigned. Please make sure a material is assigned for this feature on the renderer asset.";
			}
		}
		else
		{
			int num = passIndex;
			if ((uint)num >> 31 << 31 == 0 && num < passMaterial.passCount)
			{
				FullScreenRenderPass fullScreenPass = m_FullScreenPass;
				fullScreenPass.renderPassEvent = (global::UnityEngine.Rendering.Universal.RenderPassEvent)injectionPoint;
				fullScreenPass.ConfigureInput(requirements);
				fullScreenPass.SetupMembers(passMaterial, passIndex, fetchColorBuffer, bindDepthStencilAttachment);
				renderer.EnqueuePass(m_FullScreenPass);
				return;
			}
			array = new object[1];
			string text2 = name;
			if (text2 != null)
			{
				if (!(text2 is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = text2;
				format = "The full screen feature \"{0}\" will not execute - the pass index is out of bounds for the material.";
			}
			else
			{
				array[0] = text2;
				format = "The full screen feature \"{0}\" will not execute - the pass index is out of bounds for the material.";
			}
		}
		global::UnityEngine.Debug.LogWarningFormat(format, array);
		return;
	}

	protected override void Dispose(bool disposing)
	{
		m_FullScreenPass.Dispose();
	}

	private void UpgradeIfNeeded()
	{
	}

	void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		if (m_Version == Version.Uninitialised)
		{
			m_Version = Version.AddFetchColorBufferCheckbox;
		}
	}

	void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		if (m_Version == Version.Uninitialised)
		{
			m_Version = Version.Initial;
		}
	}
}
