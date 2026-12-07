using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiCopyColorPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private int m_SampleOffsetShaderHandle;

		private global::UnityEngine.Material m_SamplingMaterial;

		private global::UnityEngine.Rendering.Universal.Downsampling m_DownsamplingMethod;

		private global::UnityEngine.Material m_CopyColorMaterial;

		private int source { get; set; }

		private int destination { get; set; }

		public MysekaiCopyColorPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Material samplingMaterial, global::UnityEngine.Material copyColorMaterial = null)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("MysekaiCopyColorPass");
			m_SamplingMaterial = samplingMaterial;
			m_CopyColorMaterial = copyColorMaterial;
			m_SampleOffsetShaderHandle = global::UnityEngine.Shader.PropertyToID("_SampleOffset");
			renderPassEvent = evt;
			m_DownsamplingMethod = global::UnityEngine.Rendering.Universal.Downsampling.None;
		}

		public void Setup(int source, int destination, global::UnityEngine.Rendering.Universal.Downsampling downsampling)
		{
			this.source = source;
			this.destination = destination;
			m_DownsamplingMethod = downsampling;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			base.Configure(cmd, cameraTextureDescriptor);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTextureDescriptor;
			renderTextureDescriptor.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.depthBufferBits = 0;
			global::UnityEngine.Rendering.Universal.Downsampling downsamplingMethod = m_DownsamplingMethod;
			int width;
			int volumeDepth;
			int msaaSamples2;
			int height;
			if ((uint)(downsamplingMethod + -2) < 2u)
			{
				int num = (int)((uint)((renderTextureDescriptor2.width >= 0) ? renderTextureDescriptor2.width : (renderTextureDescriptor2.width + 3)) >> 2 << 2) >> 2;
				int num2 = 4;
				width = num;
				int num3 = renderTextureDescriptor2.height;
				int num4 = num2;
				int num5 = num3;
				int num6 = num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				};
				int msaaSamples = renderTextureDescriptor2.msaaSamples;
				volumeDepth = renderTextureDescriptor2.volumeDepth;
				msaaSamples2 = msaaSamples;
				height = num6;
			}
			else if (downsamplingMethod != global::UnityEngine.Rendering.Universal.Downsampling._2xBilinear)
			{
				int width2 = renderTextureDescriptor2.width;
				int height2 = renderTextureDescriptor2.height;
				int msaaSamples3 = renderTextureDescriptor2.msaaSamples;
				volumeDepth = renderTextureDescriptor2.volumeDepth;
				msaaSamples2 = msaaSamples3;
				height = height2;
				width = width2;
			}
			else
			{
				int num7 = (int)((uint)((renderTextureDescriptor2.width < 0) ? (renderTextureDescriptor2.width + 1) : renderTextureDescriptor2.width) >> 1 << 1) >> 1;
				int num2 = 2;
				width = num7;
				int num8 = renderTextureDescriptor2.height;
				int num9 = num2;
				int num10 = num8;
				int num11 = num9 switch
				{
					0 => 0, 
					-1 => -num10, 
					_ => num10 / num9, 
				};
				int msaaSamples4 = renderTextureDescriptor2.msaaSamples;
				volumeDepth = renderTextureDescriptor2.volumeDepth;
				msaaSamples2 = msaaSamples4;
				height = num11;
			}
			int nameID = destination;
			global::UnityEngine.FilterMode filter = ((downsamplingMethod != global::UnityEngine.Rendering.Universal.Downsampling.None) ? global::UnityEngine.FilterMode.Bilinear : global::UnityEngine.FilterMode.Point);
			if (cmd == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor2;
			desc.width = width;
			desc.height = height;
			desc.msaaSamples = msaaSamples2;
			desc.volumeDepth = volumeDepth;
			cmd.GetTemporaryRT(nameID, desc, filter);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (m_SamplingMaterial == null)
			{
				object[] array = new object[2] { m_SamplingMaterial, null };
				string name = GetType().Name;
				if (name != null)
				{
					array[1] = name;
					global::UnityEngine.Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", array);
				}
				else
				{
					array[1] = name;
					global::UnityEngine.Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", array);
				}
			}
		}

		public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (cmd != null)
			{
				cmd.ReleaseTemporaryRT(destination);
				return;
			}
			throw new global::System.ArgumentNullException("cmd");
		}
	}
}
