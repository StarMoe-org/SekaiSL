using System;
using ReSekai.Decompiler;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	internal static class TemporalAA
	{
		internal static class ShaderConstants
		{
			public static readonly int _TaaAccumulationTex = global::UnityEngine.Shader.PropertyToID("_TaaAccumulationTex");

			public static readonly int _TaaMotionVectorTex = global::UnityEngine.Shader.PropertyToID("_TaaMotionVectorTex");

			public static readonly int _TaaFilterWeights = global::UnityEngine.Shader.PropertyToID("_TaaFilterWeights");

			public static readonly int _TaaFrameInfluence = global::UnityEngine.Shader.PropertyToID("_TaaFrameInfluence");

			public static readonly int _TaaVarianceClampScale = global::UnityEngine.Shader.PropertyToID("_TaaVarianceClampScale");

			public static readonly int _CameraDepthTexture = global::UnityEngine.Shader.PropertyToID("_CameraDepthTexture");
		}

		internal static class ShaderKeywords
		{
			public static readonly string TAA_LOW_PRECISION_SOURCE = "TAA_LOW_PRECISION_SOURCE";
		}

		[global::System.SerializableAttribute]
		internal struct Settings
		{
			public TemporalAAQuality quality;

			public float frameInfluence;

			public float jitterScale;

			public float mipBias;

			public float varianceClampScale;

			public float contrastAdaptiveSharpening;

			[global::System.NonSerializedAttribute]
			public int resetHistoryFrames;

			[global::System.NonSerializedAttribute]
			public int jitterFrameCountOffset;

			public static Settings Create()
			{
				return new Settings
				{
					quality = TemporalAAQuality.High,
					frameInfluence = 0.1f,
					jitterScale = 1f,
					varianceClampScale = 0.9f
				};
			}
		}

		internal class TaaPassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle dstTex;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcColorTex;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcDepthTex;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcMotionVectorTex;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcTaaAccumTex;

			internal global::UnityEngine.Material material;

			internal int passIndex;

			internal float taaFrameInfluence;

			internal float taaVarianceClampScale;

			internal float[] taaFilterWeights;

			internal bool taaLowPrecisionSource;
		}

		private static readonly global::UnityEngine.Vector2[] taaFilterOffsets;

		private static readonly float[] taaFilterWeights;

		internal static global::UnityEngine.Matrix4x4 CalculateJitterMatrix(ref CameraData cameraData)
		{
			float m = global::UnityEngine.Matrix4x4.identity.m02;
			float m2 = global::UnityEngine.Matrix4x4.identity.m12;
			float m3 = global::UnityEngine.Matrix4x4.identity.m22;
			float m4 = global::UnityEngine.Matrix4x4.identity.m32;
			float m5 = global::UnityEngine.Matrix4x4.identity.m03;
			float m6 = global::UnityEngine.Matrix4x4.identity.m13;
			float m7 = global::UnityEngine.Matrix4x4.identity.m23;
			float m8 = global::UnityEngine.Matrix4x4.identity.m33;
			float m9 = global::UnityEngine.Matrix4x4.identity.m00;
			float m10 = global::UnityEngine.Matrix4x4.identity.m10;
			float m11 = global::UnityEngine.Matrix4x4.identity.m20;
			float m12 = global::UnityEngine.Matrix4x4.identity.m30;
			float m13 = global::UnityEngine.Matrix4x4.identity.m01;
			float m14 = global::UnityEngine.Matrix4x4.identity.m11;
			float m15 = global::UnityEngine.Matrix4x4.identity.m21;
			float m16 = global::UnityEngine.Matrix4x4.identity.m31;
			if (cameraData.IsTemporalAAEnabled())
			{
				int jitterFrameCountOffset = cameraData.taaSettings.jitterFrameCountOffset;
				int frameCount = global::UnityEngine.Time.frameCount;
				int width = ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).width;
				int height = ((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).height;
				float jitterScale = cameraData.taaSettings.jitterScale;
				global::UnityEngine.Vector2 vector = CalculateJitter(frameCount + jitterFrameCountOffset);
				global::UnityEngine.Matrix4x4 matrix4x = global::UnityEngine.Matrix4x4.Translate(new global::UnityEngine.Vector3
				{
					x = 2f / (float)width * (vector.x * jitterScale),
					y = 2f / (float)height * (vector.y * jitterScale)
				});
				float m17 = matrix4x.m00;
				float m18 = matrix4x.m10;
				float m19 = matrix4x.m20;
				float m20 = matrix4x.m30;
				float m21 = matrix4x.m01;
				float m22 = matrix4x.m11;
				float m23 = matrix4x.m21;
				float m24 = matrix4x.m31;
				float m25 = matrix4x.m02;
				float m26 = matrix4x.m12;
				float m27 = matrix4x.m22;
				float m28 = matrix4x.m32;
				float m29 = matrix4x.m03;
				float m30 = matrix4x.m13;
				float m31 = matrix4x.m23;
				m8 = matrix4x.m33;
				m7 = m31;
				m6 = m30;
				m5 = m29;
				m4 = m28;
				m3 = m27;
				m2 = m26;
				m = m25;
				m16 = m24;
				m15 = m23;
				m14 = m22;
				m13 = m21;
				m12 = m20;
				m11 = m19;
				m10 = m18;
				m9 = m17;
			}
			return new global::UnityEngine.Matrix4x4
			{
				m00 = m9,
				m10 = m10,
				m20 = m11,
				m30 = m12,
				m01 = m13,
				m11 = m14,
				m21 = m15,
				m31 = m16,
				m02 = m,
				m12 = m2,
				m22 = m3,
				m32 = m4,
				m03 = m5,
				m13 = m6,
				m23 = m7,
				m33 = m8
			};
		}

		internal static global::UnityEngine.Vector2 CalculateJitter(int frameIndex)
		{
			float num = global::UnityEngine.Rendering.HaltonSequence.Get((frameIndex & 0x3FF) + 1, 2);
			float num2 = global::UnityEngine.Rendering.HaltonSequence.Get((frameIndex & 0x3FF) + 1, 3);
			return new global::UnityEngine.Vector2
			{
				x = num + -0.5f,
				y = num2 + -0.5f
			};
		}

		internal static float[] CalculateFilterWeights(float jitterScale)
		{
			long num = 0L;
			float num2 = 0f;
			float num3;
			while (true)
			{
				global::UnityEngine.Vector2 vector = CalculateJitter(global::UnityEngine.Time.frameCount);
				global::UnityEngine.Vector2[] array = taaFilterOffsets;
				float x = array[(nint)num].x;
				float y = array[(nint)num].y;
				num3 = (taaFilterWeights[(nint)num] = global::ReSekai.Decompiler.NativeImports.expf(((x - vector.x * jitterScale) * (x - vector.x * jitterScale) + (y - vector.y * jitterScale) * (y - vector.y * jitterScale)) * -2.2727273f));
				if (num + 1L == 9L)
				{
					break;
				}
				num++;
				num2 += num3;
			}
			long num4 = 0L;
			float[] array2;
			while (true)
			{
				array2 = taaFilterWeights;
				if (num4 == 9L)
				{
					break;
				}
				array2[(nint)num4] = array2[(nint)num4] / (num2 + num3);
				num4++;
			}
			return array2;
		}

		internal static string ValidateAndWarn(ref CameraData cameraData)
		{
			string text;
			if (cameraData.taaPersistentData == null && "Disabling TAA due to invalid persistent data." != null)
			{
				text = "Disabling TAA due to invalid persistent data.";
			}
			else
			{
				if (((global::UnityEngine.RenderTextureDescriptor)cameraData.cameraTargetDescriptor).msaaSamples != 1)
				{
					global::UnityEngine.Experimental.Rendering.XRPass xr = cameraData.xr;
					text = ((xr == null) ? "Disabling TAA because MSAA is on." : (xr.enabled ? "Disabling TAA because MSAA is on. MSAA must be disabled globally for all cameras in XR mode." : "Disabling TAA because MSAA is on."));
					if (text != null)
					{
						goto IL_0256;
					}
				}
				if (cameraData.camera.TryGetComponent<UniversalAdditionalCameraData>(out var component) && (component.renderType == CameraRenderType.Overlay || component.cameraStack.Count >= 1) && "Disabling TAA because camera is stacked." != null)
				{
					text = "Disabling TAA because camera is stacked.";
				}
				else
				{
					bool allowDynamicResolution = cameraData.camera.allowDynamicResolution;
					text = (("Disabling TAA because camera has dynamic resolution enabled. You can use a constant render scale instead." == null || !allowDynamicResolution) ? (cameraData.postProcessEnabled ? null : "Disabling TAA because camera has post-processing disabled.") : "Disabling TAA because camera has dynamic resolution enabled. You can use a constant render scale instead.");
				}
			}
			IL_0256:
			int frameCount = global::UnityEngine.Time.frameCount;
			if ((uint)((int)((((uint)(frameCount * -286331153) >> 2) + 35791394) & 0x3FFFFFFF) | ((((frameCount & 3) * 3) & 3) << 30)) <= 71582788u)
			{
				global::UnityEngine.Debug.LogWarning(text);
			}
			return text;
		}

		internal static void ExecutePass(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Material taaMaterial, ref CameraData cameraData, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.RenderTexture motionVectors)
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.TemporalAA);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				global::UnityEngine.Experimental.Rendering.XRPass xr = cameraData.xr;
				TaaPersistentData taaPersistentData = cameraData.taaPersistentData;
				int multipassId = xr.multipassId;
				int lastAccumFrameIndex = taaPersistentData.GetLastAccumFrameIndex(multipassId);
				int frameCount = global::UnityEngine.Time.frameCount;
				global::UnityEngine.Rendering.RTHandle rTHandle = cameraData.taaPersistentData.accumulationTexture(multipassId);
				taaMaterial.SetTexture(ShaderConstants._TaaAccumulationTex, rTHandle);
				taaMaterial.SetTexture(ShaderConstants._TaaMotionVectorTex, (lastAccumFrameIndex == frameCount) ? ((global::UnityEngine.Texture)global::UnityEngine.Texture2D.blackTexture) : ((global::UnityEngine.Texture)motionVectors));
				taaMaterial.SetFloat(ShaderConstants._TaaFrameInfluence, (cameraData.taaSettings.resetHistoryFrames == 0) ? cameraData.taaSettings.frameInfluence : 1f);
				taaMaterial.SetFloat(ShaderConstants._TaaVarianceClampScale, cameraData.taaSettings.varianceClampScale);
				if (cameraData.taaSettings.quality == TemporalAAQuality.VeryHigh)
				{
					taaMaterial.SetFloatArray(ShaderConstants._TaaFilterWeights, CalculateFilterWeights(cameraData.taaSettings.jitterScale));
				}
				global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = rTHandle.rt.graphicsFormat;
				if (graphicsFormat != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm && graphicsFormat != global::UnityEngine.Experimental.Rendering.GraphicsFormat.B8G8R8A8_UNorm && graphicsFormat != global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32)
				{
					taaMaterial.DisableKeyword(ShaderKeywords.TAA_LOW_PRECISION_SOURCE);
				}
				else
				{
					taaMaterial.EnableKeyword(ShaderKeywords.TAA_LOW_PRECISION_SOURCE);
				}
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, taaMaterial, (int)cameraData.taaSettings.quality);
				if (lastAccumFrameIndex != frameCount)
				{
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, destination, rTHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, taaMaterial, taaMaterial.shader.passCount + -1);
					TaaPersistentData taaPersistentData2 = cameraData.taaPersistentData;
					int frameCount2 = global::UnityEngine.Time.frameCount;
					if (taaPersistentData2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (multipassId != 0)
					{
						taaPersistentData2.m_LastAccumUpdateFrameIndex2 = frameCount2;
					}
					else
					{
						taaPersistentData2.m_LastAccumUpdateFrameIndex = frameCount2;
					}
				}
			}
		}

		internal static void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Material taaMaterial, ref CameraData cameraData, ref global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcColor, ref global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcDepth, ref global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcMotionVectors, ref global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle dstColor)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = default;
			global::UnityEngine.Experimental.Rendering.XRPass xr = cameraData.xr;
			TaaPersistentData taaPersistentData = cameraData.taaPersistentData;
			int multipassId = xr.multipassId;
			int lastAccumFrameIndex = taaPersistentData.GetLastAccumFrameIndex(multipassId);
			int frameCount = global::UnityEngine.Time.frameCount;
			float taaFrameInfluence = ((cameraData.taaSettings.resetHistoryFrames == 0) ? cameraData.taaSettings.frameInfluence : 1f);
			global::UnityEngine.Rendering.RTHandle rTHandle = cameraData.taaPersistentData.accumulationTexture(multipassId);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle input = renderGraph.ImportTexture(rTHandle);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle input2;
			global::UnityEngine.Rendering.ProfilingSampler sampler;
			if (lastAccumFrameIndex == frameCount)
			{
				input2 = renderGraph.defaultResources.blackTexture;
				sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.TemporalAA);
			}
			else
			{
				input2 = srcMotionVectors;
				sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.TemporalAA);
			}
			TaaPassData passData;
			using (global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder3 = renderGraph.AddRenderPass<TaaPassData>("Temporal Anti-aliasing", out passData, sampler))
			{
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle dstTex = renderGraphBuilder3.UseColorBuffer(in dstColor, 0);
				passData.dstTex = dstTex;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcColorTex = renderGraphBuilder3.ReadTexture(in srcColor);
				passData.srcColorTex = srcColorTex;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcDepthTex = renderGraphBuilder3.ReadTexture(in srcDepth);
				passData.srcDepthTex = srcDepthTex;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcMotionVectorTex = renderGraphBuilder3.ReadTexture(in input2);
				passData.srcMotionVectorTex = srcMotionVectorTex;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcTaaAccumTex = renderGraphBuilder3.ReadTexture((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)input);
				passData.srcTaaAccumTex = srcTaaAccumTex;
				passData.material = taaMaterial;
				TemporalAAQuality quality = cameraData.taaSettings.quality;
				passData.taaFrameInfluence = taaFrameInfluence;
				passData.passIndex = (int)quality;
				float varianceClampScale = cameraData.taaSettings.varianceClampScale;
				passData.taaVarianceClampScale = varianceClampScale;
				if (quality == TemporalAAQuality.VeryHigh)
				{
					float[] array = CalculateFilterWeights(cameraData.taaSettings.jitterScale);
					passData.taaFilterWeights = array;
				}
				else
				{
					passData.taaFilterWeights = null;
				}
				global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = rTHandle.rt.graphicsFormat;
				if (graphicsFormat != global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm && graphicsFormat != global::UnityEngine.Experimental.Rendering.GraphicsFormat.B8G8R8A8_UNorm && graphicsFormat != global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32)
				{
					passData.taaLowPrecisionSource = false;
				}
				else
				{
					passData.taaLowPrecisionSource = true;
				}
				renderGraphBuilder3.SetRenderFunc((TaaPassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					data.material.SetFloat(ShaderConstants._TaaFrameInfluence, data.taaFrameInfluence);
					data.material.SetFloat(ShaderConstants._TaaVarianceClampScale, data.taaVarianceClampScale);
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcTaaAccumTex2 = data.srcTaaAccumTex;
					data.material.SetTexture(ShaderConstants._TaaAccumulationTex, srcTaaAccumTex2);
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcMotionVectorTex2 = data.srcMotionVectorTex;
					data.material.SetTexture(ShaderConstants._TaaMotionVectorTex, srcMotionVectorTex2);
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcDepthTex2 = data.srcDepthTex;
					data.material.SetTexture(ShaderConstants._CameraDepthTexture, srcDepthTex2);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(data.material, ShaderKeywords.TAA_LOW_PRECISION_SOURCE, data.taaLowPrecisionSource);
					if (data.taaFilterWeights != null)
					{
						data.material.SetFloatArray(ShaderConstants._TaaFilterWeights, data.taaFilterWeights);
					}
					global::UnityEngine.Rendering.CommandBuffer cmd = context.cmd;
					global::UnityEngine.Rendering.RTHandle source = data.srcColorTex;
					global::UnityEngine.Material material = data.material;
					int passIndex = data.passIndex;
					float x = global::UnityEngine.Vector2.one.x;
					float y = global::UnityEngine.Vector2.one.y;
					global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, source, new global::UnityEngine.Vector4
					{
						x = x,
						y = y
					}, material, passIndex);
				});
			}
			if (lastAccumFrameIndex == frameCount)
			{
				return;
			}
			int passCount = taaMaterial.shader.passCount;
			TaaPassData passData2;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder4 = renderGraph.AddRenderPass<TaaPassData>("Temporal Anti-aliasing Copy History", out passData2, new global::UnityEngine.Rendering.ProfilingSampler("TemporalAAHistoryCopy"));
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle dstTex2 = renderGraphBuilder4.UseColorBuffer(in input, 0);
			passData2.dstTex = dstTex2;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle srcColorTex2 = renderGraphBuilder4.ReadTexture(in dstColor);
			passData2.srcColorTex = srcColorTex2;
			passData2.material = taaMaterial;
			passData2.passIndex = passCount + -1;
			renderGraphBuilder4.SetRenderFunc((TaaPassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				global::UnityEngine.Rendering.CommandBuffer cmd = context.cmd;
				global::UnityEngine.Rendering.RTHandle source = data.srcColorTex;
				global::UnityEngine.Material material = data.material;
				int passIndex = data.passIndex;
				float x = global::UnityEngine.Vector2.one.x;
				float y = global::UnityEngine.Vector2.one.y;
				global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, source, new global::UnityEngine.Vector4
				{
					x = x,
					y = y
				}, material, passIndex);
			});
		}

		static TemporalAA()
		{
			global::UnityEngine.Vector2[] array = new global::UnityEngine.Vector2[9];
			int num = array.Length;
			array[0] = default;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			array[2] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector2
			{
				x = -1f
			};
			array[4] = new global::UnityEngine.Vector2
			{
				y = -1f
			};
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new global::UnityEngine.Vector2
			{
				x = -1f,
				y = 1f
			};
			array[6] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = -1f
			};
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			array[8] = new global::UnityEngine.Vector2
			{
				x = -1f,
				y = -1f
			};
			taaFilterOffsets = array;
			taaFilterWeights = new float[taaFilterOffsets.Length + 1];
		}
	}
}
