using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class AreaPostProcessRenderPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class PropertyId
		{
			public static readonly int FilterParams = global::UnityEngine.Shader.PropertyToID("_FilterParams");

			public static readonly int Intensity = global::UnityEngine.Shader.PropertyToID("_Intensity");

			public static readonly int SourceTex = global::UnityEngine.Shader.PropertyToID("_SourceTex");

			public static readonly int DownSamplingDelta = global::UnityEngine.Shader.PropertyToID("_DownSamplingDelta");

			public static readonly int BrightnessIntensity = global::UnityEngine.Shader.PropertyToID("_BrightnessIntensity");

			public static readonly int BloomColor = global::UnityEngine.Shader.PropertyToID("_BloomColor");

			public static readonly int VignettePower = global::UnityEngine.Shader.PropertyToID("_VignettePower");

			public static readonly int VignetteTop = global::UnityEngine.Shader.PropertyToID("_VignetteTop");

			public static readonly int VignetteBottom = global::UnityEngine.Shader.PropertyToID("_VignetteBottom");

			public static readonly int VignetteColor = global::UnityEngine.Shader.PropertyToID("_VignetteColor");
		}

		public class BloomParam
		{
			public float Threshold;

			public float SoftThreshold;

			public float Intensity;

			public int Iterations;

			public float DownSamplingDelta;

			public float BrightnessIntensity;

			public global::UnityEngine.Color Color;

			public bool IsUpSampling;
		}

		public class VignetteParam
		{
			public float Power;

			public float Top;

			public float Bottom;

			public global::UnityEngine.Color Color;
		}

		public static class Param
		{
			public const int EFFECT_TYPE_NONE = 0;

			public const int EFFECT_TYPE_BLOOM = 1;

			public const int EFFECT_TYPE_VIGNETTE = 2;

			public static int ApplyEffect = 0;

			public static BloomParam Bloom = new BloomParam();

			public static VignetteParam Vignette = new VignetteParam();

			public static void Reset()
			{
				ApplyEffect = 0;
			}
		}

		private const int PASS_BLOOM_TARGET = 0;

		private const int PASS_BLOOM_DOWNSAMPLING = 1;

		private const int PASS_BLOOM_UPSAMPLING = 2;

		private const int PASS_BLOOM_FINAL = 3;

		private const int PASS_BLOOM_DEBUG = 4;

		private const int PASS_VIGNETTE_ADD = 5;

		private const int PASS_VIGNETTE_MULTIPLY = 6;

		private const int MAX_SAMPLING = 8;

		private const string ProfilerTag = "AreaPostProcessRenderPass";

		private static readonly string BloomTexName = "_BloomTex";

		private bool isCreate;

		private global::UnityEngine.Material material;

		private global::UnityEngine.Rendering.RTHandle cameraColorTargetHandle;

		private global::UnityEngine.Rendering.RTHandle bloomTexHandle;

		private int BloomTexPropertyId;

		private global::UnityEngine.Rendering.RTHandle[] bloomSamplingHandles;

		private readonly string[] bloomSamplingTargetHandleNames = new string[8] { "_AreaBloomSamplingTargetTemp0", "_AreaBloomSamplingTargetTemp1", "_AreaBloomSamplingTargetTemp2", "_AreaBloomSamplingTargetTemp3", "_AreaBloomSamplingTargetTemp4", "_AreaBloomSamplingTargetTemp5", "_AreaBloomSamplingTargetTemp6", "_AreaBloomSamplingTargetTemp7" };

		public AreaPostProcessRenderPass(global::UnityEngine.Material material)
		{
			this.material = material;
			renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.AfterRenderingTransparents;
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("ProfilerTag");
		}

		private bool IsApplyEffect(int effectType)
		{
			return (Param.ApplyEffect & effectType) > 0;
		}

		private bool IsApplyEffectAny()
		{
			return Param.ApplyEffect != 0;
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle targetHandle)
		{
			if (!isCreate)
			{
				cameraColorTargetHandle = targetHandle;
				bloomTexHandle = global::UnityEngine.Rendering.RTHandles.Alloc(targetHandle.rt.descriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, BloomTexName);
				BloomTexPropertyId = global::UnityEngine.Shader.PropertyToID(BloomTexName);
				AllocBloomSamplingHandles(targetHandle.rt.descriptor, requireReAlloc: false);
				isCreate = true;
			}
		}

		private void AllocBloomSamplingHandles(global::UnityEngine.RenderTextureDescriptor cameraColorDesc, bool requireReAlloc)
		{
			if (bloomSamplingHandles == null)
			{
				bloomSamplingHandles = new global::UnityEngine.Rendering.RTHandle[8];
			}
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraColorDesc;
			renderTextureDescriptor.depthBufferBits = 0;
			int width = renderTextureDescriptor.width;
			int num = renderTextureDescriptor.height;
			int num2 = width;
			long num3 = 0L;
			long num4 = -8L;
			while (renderTextureDescriptor.width >= 4 && renderTextureDescriptor.height >= 4)
			{
				global::UnityEngine.Rendering.RTHandle[] array = bloomSamplingHandles;
				if (requireReAlloc)
				{
					int height = (int)((uint)num >> 1 << 1) >> 1;
					int width2 = (int)((uint)num2 >> 1 << 1) >> 1;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					string[] array2 = bloomSamplingTargetHandleNames;
					if ((uint)(num4 + 8L) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string name = array2[(nint)num3];
					if ((uint)(num4 + 8L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
					renderTextureDescriptor2.width = width2;
					renderTextureDescriptor2.height = height;
					bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref array[(nint)num3], (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor2, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
				}
				else
				{
					int height2 = (int)((uint)num >> 1 << 1) >> 1;
					int width3 = (int)((uint)num2 >> 1 << 1) >> 1;
					string[] array3 = bloomSamplingTargetHandleNames;
					if ((uint)(num4 + 8L) >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string name2 = array3[(nint)num3];
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor;
					renderTextureDescriptor3.width = width3;
					renderTextureDescriptor3.height = height2;
					global::UnityEngine.Rendering.RTHandle rTHandle = global::UnityEngine.Rendering.RTHandles.Alloc((global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor3, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name2);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (rTHandle != null)
					{
						object obj = rTHandle;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					if ((uint)(num4 + 8L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num3] = rTHandle;
				}
				int num5 = (int)((uint)num >> 1 << 1) >> 1;
				int num6 = (int)((uint)num2 >> 1 << 1) >> 1;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = renderTextureDescriptor;
				renderTextureDescriptor4.width = num6;
				renderTextureDescriptor4.height = num5;
				if ((ulong)num4 >= ulong.MaxValue)
				{
					break;
				}
				renderTextureDescriptor = renderTextureDescriptor4;
				num4++;
				num3++;
				num2 = num6;
				num = num5;
			}
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get("AreaPostProcessRenderPass");
			commandBuffer.Clear();
			cameraColorTargetHandle = renderingData.cameraData.renderer.cameraColorTargetHandle;
			commandBuffer.SetViewProjectionMatrices(global::UnityEngine.Matrix4x4.identity, global::UnityEngine.Matrix4x4.identity);
			if (IsApplyEffect(1))
			{
				RenderBloom(commandBuffer, renderingData.cameraData.cameraTargetDescriptor);
			}
			if (IsApplyEffect(2))
			{
				RenderVignette(commandBuffer, ref renderingData);
			}
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			commandBuffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private void RenderBloom(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor desc)
		{
			BloomParam bloom = Param.Bloom;
			float threshold = bloom.Threshold;
			float softThreshold = bloom.SoftThreshold;
			material.SetVector(PropertyId.FilterParams, new global::UnityEngine.Vector4
			{
				x = threshold,
				y = threshold - threshold * softThreshold,
				z = threshold * softThreshold + threshold * softThreshold,
				w = 0.25f / (threshold * softThreshold + 1E-05f)
			});
			BloomParam bloom2 = Param.Bloom;
			material.SetFloat(PropertyId.Intensity, bloom2.Intensity);
			BloomParam bloom3 = Param.Bloom;
			material.SetFloat(PropertyId.DownSamplingDelta, bloom3.DownSamplingDelta);
			BloomParam bloom4 = Param.Bloom;
			material.SetFloat(PropertyId.BrightnessIntensity, bloom4.BrightnessIntensity);
			BloomParam bloom5 = Param.Bloom;
			material.SetColor(PropertyId.BloomColor, bloom5.Color);
			AllocBloomSamplingHandles(desc, requireReAlloc: true);
			global::UnityEngine.Rendering.RTHandle rTHandle = cameraColorTargetHandle;
			int height = desc.height;
			int width = desc.width;
			uint num = (uint)desc.height >> 1;
			int num2 = (int)((uint)desc.width >> 1);
			int num3 = (int)num;
			int num4 = 0;
			int num5 = width;
			int num6 = height;
			long num7 = 0L;
			while (num7 < Param.Bloom.Iterations && num6 >= 4 && num5 >= 4)
			{
				global::UnityEngine.Rendering.RTHandle rTHandle2 = bloomSamplingHandles[(nint)num7];
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, rTHandle, rTHandle2, material, ((num7 != 0L) ? 1 : 0) & 1);
				num7++;
				num6 = num3 << 1 >> 1;
				num5 = num2 << 1 >> 1;
				rTHandle = rTHandle2;
				num4++;
				num3 = (int)((uint)(num3 << 1 >> 1) >> 1);
				num2 = (int)((uint)(num2 << 1 >> 1) >> 1);
			}
			global::UnityEngine.Rendering.RTHandle rTHandle3;
			if (Param.Bloom.IsUpSampling && (uint)(num4 + -2) >> 31 << 31 == 0)
			{
				long num8 = (uint)(num4 + -2);
				while (true)
				{
					rTHandle3 = bloomSamplingHandles[(nint)num8];
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, rTHandle, rTHandle3, material, 2);
					if (num8 <= 0L)
					{
						break;
					}
					num8 += -1L;
					rTHandle = rTHandle3;
				}
			}
			else
			{
				rTHandle3 = rTHandle;
			}
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, rTHandle3, cameraColorTargetHandle, material, 3);
		}

		private void RenderVignette(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData data)
		{
			if (Param.Vignette.Power != 0f)
			{
				float power = Param.Vignette.Power;
				float power2 = Param.Vignette.Power;
				material.SetFloat(PropertyId.VignettePower, global::System.Math.Abs(power2));
				VignetteParam vignette = Param.Vignette;
				material.SetFloat(PropertyId.VignetteTop, vignette.Top);
				VignetteParam vignette2 = Param.Vignette;
				material.SetFloat(PropertyId.VignetteBottom, vignette2.Bottom);
				VignetteParam vignette3 = Param.Vignette;
				material.SetColor(PropertyId.VignetteColor, vignette3.Color);
				global::UnityEngine.Mesh fullscreenMesh = global::UnityEngine.Rendering.Universal.RenderingUtils.fullscreenMesh;
				global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
				if (cmd == null)
				{
					throw new global::System.NullReferenceException();
				}
				cmd.DrawMesh(fullscreenMesh, identity, material, 0, (!(power > 0f)) ? 5 : 6);
			}
		}

		public override void FrameCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
		}

		public void Dispose()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(material);
			bloomTexHandle?.Release();
			global::UnityEngine.Rendering.RTHandle[] array = bloomSamplingHandles;
			if (array != null)
			{
				long num = -7L;
				long num2 = 0L;
				while (true)
				{
					if ((uint)(num + 7L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Rendering.RTHandle rTHandle = array[(nint)num2];
					if (rTHandle != null)
					{
						rTHandle.Release();
						array = bloomSamplingHandles;
					}
					if ((uint)(num + 7L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num2] = null;
					if (num2 * 8L + 32L == 88L)
					{
						break;
					}
					array = bloomSamplingHandles;
					num++;
					num2++;
				}
				bloomSamplingHandles = null;
				isCreate = false;
			}
			else
			{
				bloomSamplingHandles = null;
				isCreate = false;
			}
		}
	}
}
