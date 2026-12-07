using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	public class SekaiRenderLoop : global::System.IDisposable
	{
		private bool disposed;

		private global::UnityEngine.Rendering.CullingResults cullingResults;

		private global::UnityEngine.Rendering.CommandBuffer commandBuffer;

		private SekaiRenderPipelineInstance pipelineInstance;

		private global::UnityEngine.Material renderLoopMaterial;

		private BloomPass bloomPass;

		private FlareLightPass flareLightPass;

		private BlurBlendPass blurBlendPass;

		private ChromaticAberrationPass chromaticAberrationPass;

		public RenderPassData CurrentPassData { get; private set; }

		public SekaiRenderLoop(SekaiRenderPipelineInstance pipelineInstance)
		{
			this.pipelineInstance = pipelineInstance;
			renderLoopMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/SekaiRP/RenderLoop"));
			SekaiRenderPipelineAsset asset = pipelineInstance.Asset;
			bloomPass = new BloomPass();
			bloomPass.Setup();
			flareLightPass = new FlareLightPass(asset.FlareLightMesh, asset.FlareLightTexture);
			flareLightPass.Setup();
			blurBlendPass = new BlurBlendPass();
			blurBlendPass.Setup();
			chromaticAberrationPass = new ChromaticAberrationPass();
			chromaticAberrationPass.Setup();
		}

		public void Render(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, global::UnityEngine.RenderTexture screenShotRenderTexture)
		{
			
			
			commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get("SekaiRP");
			SetupRenderPassData(default, camera);
			
			GetRenderTextures(context, null);
			global::UnityEngine.Rendering.ScriptableRenderContext context2 = context;
			context2.SetupCameraProperties(camera);
			if (camera.TryGetCullingParameters(stereoAware: false, out var cullingParameters))
			{
				global::UnityEngine.Rendering.ScriptableCullingParameters parameters = cullingParameters;
				cullingResults = context2.Cull(ref parameters);
				ClearBaseRT(context2, camera);
				if (CurrentPassData.CameraData.EnableMultiResolutionRendering)
				{
					DrawLowOpaque(context2, camera);
					BlitLowToBase(context2, null);
				}
				DrawOpaque(context2, camera);
				if (camera.clearFlags == global::UnityEngine.CameraClearFlags.Skybox)
				{
					context2.DrawSkybox(camera);
				}
				if (CurrentPassData.CameraData.CameraType == RenderCameraSettings.CameraType.Main)
				{
					RenderPassData renderPassData = CurrentPassData;
					bloomPass.Execute(context2, camera, renderPassData);
					if (CurrentPassData.CameraData.EnableBlurBlend)
					{
						RenderPassData renderPassData2 = CurrentPassData;
						blurBlendPass.Execute(context2, camera, renderPassData2);
					}
				}
				RestoreCompositeColor(context2, flareLightPass, camera);
				DrawBlend(context2, camera, drawToComposite: true);
				if (CurrentPassData.CameraData.CameraType == RenderCameraSettings.CameraType.Main)
				{
					RenderPassData renderPassData3 = CurrentPassData;
					chromaticAberrationPass.ExecuteOnComposite(context2, renderPassData3);
				}
				BlitCompositeToCameraTarget(context2);
				CaptureScreenshot(context2, screenShotRenderTexture);
				DrawUI(context2, camera);
				ReleaseRenderTexture(context2);
				global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
			}
			else
			{
				global::UnityEngine.Debug.LogError("Failed culling.");
			}
		}

		

		public void Dispose()
		{
			if (!disposed)
			{
				bloomPass.Dispose();
				flareLightPass.Dispose();
				blurBlendPass.Dispose();
				chromaticAberrationPass.Dispose();
				UnityEngine.Object.DestroyImmediate(renderLoopMaterial);
				disposed = true;
			}
		}

		private void SetupRenderPassData(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			global::UnityEngine.RenderTexture targetTexture = camera.targetTexture;
			bool flag = targetTexture != null;
			RenderCameraSettings.Data settingData = RenderCameraSettings.GetSettingData(camera);
			int num;
			int num2;
			if (!flag)
			{
				num = ((!settingData.isOverrideResolution) ? global::UnityEngine.Screen.width : settingData.overrideWidth);
				num2 = ((!settingData.isOverrideResolution) ? global::UnityEngine.Screen.height : settingData.overrideHeight);
			}
			else
			{
				num = targetTexture.width;
				num2 = targetTexture.height;
			}
			double num5;
			if (!((float)num / (float)num2 * 256f >= 0f))
			{
				if ((((double)((float)num / (float)num2 * 256f) != global::System.Math.Truncate((float)num / (float)num2 * 256f)) ? ((double)((float)num / (float)num2 * 256f) - global::System.Math.Truncate((float)num / (float)num2 * 256f)) : (((double)((float)num / (float)num2 * 256f) == 0.0) ? ((double)((float)num / (float)num2 * 256f)) : ((!((double)((float)num / (float)num2 * 256f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num3 = -1.0;
					double num4 = global::System.Math.Truncate((float)num / (float)num2 * 256f);
					num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)num / (float)num2 * 256f) + num3) : global::System.Math.Truncate((float)num / (float)num2 * 256f));
				}
				else
				{
					num5 = global::System.Math.Ceiling((double)((float)num / (float)num2 * 256f) + -0.5);
				}
			}
			else if ((((double)((float)num / (float)num2 * 256f) != global::System.Math.Truncate((float)num / (float)num2 * 256f)) ? ((double)((float)num / (float)num2 * 256f) - global::System.Math.Truncate((float)num / (float)num2 * 256f)) : (((double)((float)num / (float)num2 * 256f) == 0.0) ? ((double)((float)num / (float)num2 * 256f)) : ((!((double)((float)num / (float)num2 * 256f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num3 = 1.0;
				double num6 = global::System.Math.Truncate((float)num / (float)num2 * 256f);
				num5 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)num / (float)num2 * 256f) + num3) : global::System.Math.Truncate((float)num / (float)num2 * 256f));
			}
			else
			{
				num5 = global::System.Math.Floor((double)((float)num / (float)num2 * 256f) + 0.5);
			}
			float blendBufferSize = pipelineInstance.Asset.BlendBufferSize;
			RenderPassData renderPassData = new RenderPassData
			{
				CameraData = settingData,
				RenderWidth = num,
				RenderHeight = num2
			};
			int postEffectWidth;
			if (num5 == double.PositiveInfinity)
			{
				postEffectWidth = int.MinValue;
			}
			else
			{
				double num7 = num5;
				postEffectWidth = ((num7 == num7) ? ((!(num7 < 2147483648.0)) ? int.MaxValue : ((num7 > -2147483648.0) ? ((int)num7) : int.MinValue)) : 0);
			}
			renderPassData.PostEffectWidth = postEffectWidth;
			renderPassData.PostEffectHeight = 256;
			int blendBufferWidth;
			if (blendBufferSize * (float)num == float.PositiveInfinity)
			{
				blendBufferWidth = int.MinValue;
			}
			else
			{
				float num8 = blendBufferSize * (float)num;
				blendBufferWidth = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
			}
			renderPassData.BlendBufferWidth = blendBufferWidth;
			int blendBufferHeight;
			if (blendBufferSize * (float)num2 == float.PositiveInfinity)
			{
				blendBufferHeight = int.MinValue;
			}
			else
			{
				float num9 = blendBufferSize * (float)num2;
				blendBufferHeight = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
			}
			renderPassData.BlendBufferHeight = blendBufferHeight;
			CurrentPassData = renderPassData;
		}

		private void GetRenderTextures(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			this.commandBuffer.Clear();
			bool enableMultiResolutionRendering = CurrentPassData.CameraData.EnableMultiResolutionRendering;
			int renderWidth = CurrentPassData.RenderWidth;
			int renderHeight = CurrentPassData.RenderHeight;
			if (enableMultiResolutionRendering)
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
				int[] bufferTypeIds = RenderProperty.BufferTypeIds;
				if (3u >= (uint)bufferTypeIds.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (commandBuffer == null)
				{
					throw new global::System.NullReferenceException();
				}
				int nameID = bufferTypeIds[3];
				int width;
				if ((float)renderWidth * 0.65f == float.PositiveInfinity)
				{
					width = int.MinValue;
				}
				else
				{
					float num = (float)renderWidth * 0.65f;
					width = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				int height;
				if ((float)renderHeight * 0.65f == float.PositiveInfinity)
				{
					height = int.MinValue;
				}
				else
				{
					float num2 = (float)renderHeight * 0.65f;
					height = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				commandBuffer.GetTemporaryRT(nameID, width, height, 0, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.RenderTextureFormat.Default);
				int[] bufferTypeIds2 = RenderProperty.BufferTypeIds;
				if (4u >= (uint)bufferTypeIds2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = this.commandBuffer;
				if (commandBuffer2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int nameID2 = bufferTypeIds2[4];
				int width2;
				if ((float)renderWidth * 0.65f == float.PositiveInfinity)
				{
					width2 = int.MinValue;
				}
				else
				{
					float num3 = (float)renderWidth * 0.65f;
					width2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				int height2;
				if ((float)renderHeight * 0.65f == float.PositiveInfinity)
				{
					height2 = int.MinValue;
				}
				else
				{
					float num4 = (float)renderHeight * 0.65f;
					height2 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				commandBuffer2.GetTemporaryRT(nameID2, width2, height2, 0, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.RenderTextureFormat.ARGB32);
				int[] bufferTypeIds3 = RenderProperty.BufferTypeIds;
				if (5u >= (uint)bufferTypeIds3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.CommandBuffer commandBuffer3 = this.commandBuffer;
				if (commandBuffer3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int nameID3 = bufferTypeIds3[5];
				int width3;
				if ((float)renderWidth * 0.65f == float.PositiveInfinity)
				{
					width3 = int.MinValue;
				}
				else
				{
					float num5 = (float)renderWidth * 0.65f;
					width3 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				int height3;
				if ((float)renderHeight * 0.65f == float.PositiveInfinity)
				{
					height3 = int.MinValue;
				}
				else
				{
					float num6 = (float)renderHeight * 0.65f;
					height3 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				commandBuffer3.GetTemporaryRT(nameID3, width3, height3, 24, global::UnityEngine.FilterMode.Point, global::UnityEngine.RenderTextureFormat.Depth);
			}
			this.commandBuffer.GetTemporaryRT(RenderProperty.BufferTypeIds[0], renderWidth, renderHeight, 0, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.RenderTextureFormat.Default);
			int[] bufferTypeIds4 = RenderProperty.BufferTypeIds;
			int num7 = bufferTypeIds4.Length;
			this.commandBuffer.GetTemporaryRT(bufferTypeIds4[1], renderWidth, renderHeight, 0, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.RenderTextureFormat.ARGB32);
			int[] bufferTypeIds5 = RenderProperty.BufferTypeIds;
			int num8 = bufferTypeIds5.Length;
			this.commandBuffer.GetTemporaryRT(bufferTypeIds5[2], renderWidth, renderHeight, 24, global::UnityEngine.FilterMode.Point, global::UnityEngine.RenderTextureFormat.Depth);
			int[] bufferTypeIds6 = RenderProperty.BufferTypeIds;
			int num9 = bufferTypeIds6.Length;
			this.commandBuffer.GetTemporaryRT(bufferTypeIds6[11], renderWidth, renderHeight, 0, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.RenderTextureFormat.Default);
			int[] bufferTypeIds7 = RenderProperty.BufferTypeIds;
			if (6u >= (uint)bufferTypeIds7.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Rendering.CommandBuffer commandBuffer4 = this.commandBuffer;
			if (commandBuffer4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			commandBuffer4.GetTemporaryRT(width: CurrentPassData.PostEffectWidth, height: CurrentPassData.PostEffectHeight, nameID: bufferTypeIds7[6], depthBuffer: 0, filter: global::UnityEngine.FilterMode.Bilinear);
			if (CurrentPassData.CameraData.EnableBlurBlend)
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer5 = this.commandBuffer;
				int[] bufferTypeIds8 = RenderProperty.BufferTypeIds;
				if (8u >= (uint)bufferTypeIds8.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (commandBuffer5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				commandBuffer5.GetTemporaryRT(width: CurrentPassData.PostEffectWidth, height: CurrentPassData.PostEffectHeight, nameID: bufferTypeIds8[8], depthBuffer: 0, filter: global::UnityEngine.FilterMode.Bilinear);
			}
			if (pipelineInstance.Asset.UseBlendBuffer)
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer6 = this.commandBuffer;
				int[] bufferTypeIds9 = RenderProperty.BufferTypeIds;
				if (9u >= (uint)bufferTypeIds9.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (commandBuffer6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				commandBuffer6.GetTemporaryRT(bufferTypeIds9[9], CurrentPassData.BlendBufferWidth, CurrentPassData.BlendBufferHeight, 0, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.RenderTextureFormat.Default);
				int[] bufferTypeIds10 = RenderProperty.BufferTypeIds;
				if (10u >= (uint)bufferTypeIds10.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.CommandBuffer commandBuffer7 = this.commandBuffer;
				if (commandBuffer7 == null)
				{
					throw new global::System.NullReferenceException();
				}
				commandBuffer7.GetTemporaryRT(bufferTypeIds10[10], CurrentPassData.BlendBufferWidth, CurrentPassData.BlendBufferHeight, 16, global::UnityEngine.FilterMode.Point, global::UnityEngine.RenderTextureFormat.Depth);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(this.commandBuffer);
		}

		private void SetRenderTarget(bool isMRT)
		{
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num = identifiers.Length;
			global::UnityEngine.Rendering.RenderTargetIdentifier depth = identifiers[2];
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderProperty).TypeHandle);
			if (!isMRT)
			{
				commandBuffer.SetRenderTarget(RenderProperty.Identifiers[0], depth);
			}
			else
			{
				commandBuffer.SetRenderTarget(RenderProperty.ColorRenderTargets, depth);
			}
		}

		private void ClearBaseRT(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			this.commandBuffer.Clear();
			bool enableMultiResolutionRendering = CurrentPassData.CameraData.EnableMultiResolutionRendering;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer4;
			if (enableMultiResolutionRendering)
			{
				int num = identifiers.Length;
				commandBuffer.SetRenderTarget(identifiers[3], identifiers[5]);
				if (camera.clearFlags != global::UnityEngine.CameraClearFlags.Depth)
				{
					if (camera.clearFlags == global::UnityEngine.CameraClearFlags.Skybox)
					{
						global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = this.commandBuffer;
						bool clearColor = false;
						float r = 0f;
						float g = 0f;
						float b = 0f;
						float a = 1f;
						commandBuffer2.ClearRenderTarget(clearDepth: true, clearColor, new global::UnityEngine.Color
						{
							r = r,
							g = g,
							b = b,
							a = a
						}, 1f);
					}
					else if (camera.clearFlags == global::UnityEngine.CameraClearFlags.Color)
					{
						global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = this.commandBuffer;
						global::UnityEngine.Color backgroundColor = camera.backgroundColor;
						float r2 = backgroundColor.r;
						float g2 = backgroundColor.g;
						float b2 = backgroundColor.b;
						float a = backgroundColor.a;
						float b = b2;
						float g = g2;
						float r = r2;
						commandBuffer2.ClearRenderTarget(clearDepth: true, clearColor: true, new global::UnityEngine.Color
						{
							r = r,
							g = g,
							b = b,
							a = a
						}, 1f);
					}
				}
				else
				{
					global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = this.commandBuffer;
					bool clearColor = false;
					float r = 0f;
					float g = 0f;
					float b = 0f;
					float a = 1f;
					commandBuffer2.ClearRenderTarget(clearDepth: true, clearColor, new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					}, 1f);
				}
				global::UnityEngine.Rendering.CommandBuffer commandBuffer3 = this.commandBuffer;
				global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers2 = RenderProperty.Identifiers;
				int num2 = identifiers2.Length;
				commandBuffer3.SetRenderTarget(identifiers2[4]);
				commandBuffer4 = this.commandBuffer;
			}
			else
			{
				int num3 = identifiers.Length;
				commandBuffer.SetRenderTarget(identifiers[0], identifiers[2]);
				if (camera.clearFlags != global::UnityEngine.CameraClearFlags.Depth)
				{
					if (camera.clearFlags == global::UnityEngine.CameraClearFlags.Skybox)
					{
						global::UnityEngine.Rendering.CommandBuffer commandBuffer5 = this.commandBuffer;
						bool clearColor2 = false;
						float r3 = 0f;
						float g3 = 0f;
						float b3 = 0f;
						float a2 = 1f;
						commandBuffer5.ClearRenderTarget(clearDepth: true, clearColor2, new global::UnityEngine.Color
						{
							r = r3,
							g = g3,
							b = b3,
							a = a2
						}, 1f);
					}
					else if (camera.clearFlags == global::UnityEngine.CameraClearFlags.Color)
					{
						global::UnityEngine.Rendering.CommandBuffer commandBuffer5 = this.commandBuffer;
						global::UnityEngine.Color backgroundColor2 = camera.backgroundColor;
						float r4 = backgroundColor2.r;
						float g4 = backgroundColor2.g;
						float b4 = backgroundColor2.b;
						float a2 = backgroundColor2.a;
						float b3 = b4;
						float g3 = g4;
						float r3 = r4;
						commandBuffer5.ClearRenderTarget(clearDepth: true, clearColor: true, new global::UnityEngine.Color
						{
							r = r3,
							g = g3,
							b = b3,
							a = a2
						}, 1f);
					}
				}
				else
				{
					global::UnityEngine.Rendering.CommandBuffer commandBuffer5 = this.commandBuffer;
					bool clearColor2 = false;
					float r3 = 0f;
					float g3 = 0f;
					float b3 = 0f;
					float a2 = 1f;
					commandBuffer5.ClearRenderTarget(clearDepth: true, clearColor2, new global::UnityEngine.Color
					{
						r = r3,
						g = g3,
						b = b3,
						a = a2
					}, 1f);
				}
				global::UnityEngine.Rendering.CommandBuffer commandBuffer6 = this.commandBuffer;
				global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers3 = RenderProperty.Identifiers;
				int num4 = identifiers3.Length;
				commandBuffer6.SetRenderTarget(identifiers3[1]);
				commandBuffer4 = this.commandBuffer;
			}
			commandBuffer4.ClearRenderTarget(clearDepth: false, clearColor: true, new global::UnityEngine.Color
			{
				a = 1f
			});
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(this.commandBuffer);
		}

		private void DrawLowOpaque(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			this.commandBuffer.Clear();
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num = identifiers.Length;
			commandBuffer.SetRenderTarget(depth: identifiers[5], colors: RenderProperty.LowColorRenderTargets);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = this.commandBuffer;
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer2);
			global::UnityEngine.Rendering.SortingSettings sortingSettings = default;
			sortingSettings = new global::UnityEngine.Rendering.SortingSettings(camera);
			sortingSettings.criteria = global::UnityEngine.Rendering.SortingCriteria.CommonOpaque;
			global::UnityEngine.Rendering.ShaderTagId lowBaseTagId = RenderProperty.LowBaseTagId;
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = default;
			drawingSettings = new global::UnityEngine.Rendering.DrawingSettings(lowBaseTagId, sortingSettings);
			drawingSettings.enableInstancing = true;
			drawingSettings.enableDynamicBatching = false;
			global::UnityEngine.Rendering.RenderQueueRange renderQueueRange = default;
			renderQueueRange = new global::UnityEngine.Rendering.RenderQueueRange(0, 2500);
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int cullingMask = camera.cullingMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, cullingMask);
			scriptableRenderContext.DrawRenderers(cullingResults, ref drawingSettings, ref filteringSettings);
		}

		private void BlitLowToBase(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			this.commandBuffer.Clear();
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num = identifiers.Length;
			commandBuffer.Blit(identifiers[3], identifiers[0]);
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers2 = RenderProperty.Identifiers;
			int num2 = identifiers2.Length;
			global::UnityEngine.Rendering.RenderTargetIdentifier source = identifiers2[4];
			this.commandBuffer.Blit(source, identifiers2[1]);
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers3 = RenderProperty.Identifiers;
			int num3 = identifiers3.Length;
			global::UnityEngine.Rendering.RenderTargetIdentifier source2 = identifiers3[5];
			this.commandBuffer.Blit(source2, identifiers3[2], renderLoopMaterial, 0);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(this.commandBuffer);
		}

		private void DrawOpaque(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			this.commandBuffer.Clear();
			SetRenderTarget(isMRT: true);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.SortingSettings sortingSettings = default;
			sortingSettings = new global::UnityEngine.Rendering.SortingSettings(camera);
			sortingSettings.criteria = global::UnityEngine.Rendering.SortingCriteria.CommonOpaque;
			global::UnityEngine.Rendering.ShaderTagId baseTagId = RenderProperty.BaseTagId;
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = default;
			drawingSettings = new global::UnityEngine.Rendering.DrawingSettings(baseTagId, sortingSettings);
			drawingSettings.enableInstancing = true;
			drawingSettings.enableDynamicBatching = false;
			drawingSettings.SetShaderPassName(1, RenderProperty.Add1TagId);
			drawingSettings.SetShaderPassName(2, RenderProperty.Add2TagId);
			if (!CurrentPassData.CameraData.EnableMultiResolutionRendering)
			{
				drawingSettings.SetShaderPassName(3, RenderProperty.LowBaseTagId);
			}
			int num = camera.cullingMask;
			
			
			global::UnityEngine.Rendering.RenderQueueRange renderQueueRange = default;
			renderQueueRange = new global::UnityEngine.Rendering.RenderQueueRange(0, 2500);
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, num);
			scriptableRenderContext.DrawRenderers(cullingResults, ref drawingSettings, ref filteringSettings);
		}

		private void DrawBlend(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, bool drawToComposite = false)
		{
			global::UnityEngine.Rendering.SortingSettings sortingSettings = default;
			sortingSettings = new global::UnityEngine.Rendering.SortingSettings(camera);
			sortingSettings.criteria = global::UnityEngine.Rendering.SortingCriteria.CommonTransparent;
			global::UnityEngine.Rendering.ShaderTagId blendTagId = RenderProperty.BlendTagId;
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = default;
			drawingSettings = new global::UnityEngine.Rendering.DrawingSettings(blendTagId, sortingSettings);
			drawingSettings.enableInstancing = true;
			drawingSettings.enableDynamicBatching = false;
			global::UnityEngine.Rendering.RenderQueueRange renderQueueRange = default;
			renderQueueRange = new global::UnityEngine.Rendering.RenderQueueRange(2500, 3010);
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int cullingMask = camera.cullingMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, cullingMask);
			bool flag = drawToComposite || !pipelineInstance.Asset.UseBlendBuffer;
			this.commandBuffer.Clear();
			if (drawToComposite)
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
				global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
				int num = identifiers.Length;
				commandBuffer.SetRenderTarget(identifiers[11], identifiers[2]);
			}
			else if (flag)
			{
				SetRenderTarget(isMRT: false);
			}
			else
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = this.commandBuffer;
				global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers2 = RenderProperty.Identifiers;
				int num2 = identifiers2.Length;
				commandBuffer2.Blit(identifiers2[2], identifiers2[10], renderLoopMaterial, 0);
				global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers3 = RenderProperty.Identifiers;
				int num3 = identifiers3.Length;
				global::UnityEngine.Rendering.RenderTargetIdentifier color = identifiers3[9];
				this.commandBuffer.SetRenderTarget(color, identifiers3[10]);
				this.commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, new global::UnityEngine.Color
				{
					a = 1f
				}, 1f);
			}
			if (pipelineInstance.Asset.UseDepthFade)
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer3 = this.commandBuffer;
				global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers4 = RenderProperty.Identifiers;
				int num4 = identifiers4.Length;
				commandBuffer3.SetGlobalTexture(value: identifiers4[2], nameID: RenderProperty.DepthTexProperty);
			}
			global::UnityEngine.Rendering.CommandBuffer commandBuffer4 = this.commandBuffer;
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer4);
			scriptableRenderContext.DrawRenderers(cullingResults, ref drawingSettings, ref filteringSettings);
			if (!flag)
			{
				this.commandBuffer.Clear();
				global::UnityEngine.Rendering.CommandBuffer commandBuffer5 = this.commandBuffer;
				global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers5 = RenderProperty.Identifiers;
				int num5 = identifiers5.Length;
				commandBuffer5.SetRenderTarget(identifiers5[0], identifiers5[2]);
				SetRenderTarget(isMRT: false);
				scriptableRenderContext.ExecuteCommandBuffer(this.commandBuffer);
			}
		}

		private void DrawTransparent(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			this.commandBuffer.Clear();
			SetRenderTarget(isMRT: false);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.SortingSettings sortingSettings = default;
			sortingSettings = new global::UnityEngine.Rendering.SortingSettings(camera);
			sortingSettings.criteria = global::UnityEngine.Rendering.SortingCriteria.CommonTransparent;
			global::UnityEngine.Rendering.ShaderTagId baseTagId = RenderProperty.BaseTagId;
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = default;
			drawingSettings = new global::UnityEngine.Rendering.DrawingSettings(baseTagId, sortingSettings);
			drawingSettings.enableInstancing = true;
			drawingSettings.enableDynamicBatching = false;
			global::UnityEngine.Rendering.RenderQueueRange renderQueueRange = default;
			renderQueueRange = new global::UnityEngine.Rendering.RenderQueueRange(2500, 3010);
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int cullingMask = camera.cullingMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, cullingMask);
			scriptableRenderContext.DrawRenderers(cullingResults, ref drawingSettings, ref filteringSettings);
		}

		private void DrawUI(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			this.commandBuffer.Clear();
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
			renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget);
			this.commandBuffer.SetRenderTarget(renderTargetIdentifier);
			this.commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: false, default);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.SortingSettings sortingSettings = default;
			sortingSettings = new global::UnityEngine.Rendering.SortingSettings(camera);
			sortingSettings.criteria = global::UnityEngine.Rendering.SortingCriteria.SortingLayer;
			global::UnityEngine.Rendering.ShaderTagId uITagId = RenderProperty.UITagId;
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = default;
			drawingSettings = new global::UnityEngine.Rendering.DrawingSettings(uITagId, sortingSettings);
			drawingSettings.enableInstancing = true;
			drawingSettings.enableDynamicBatching = false;
			global::UnityEngine.Rendering.RenderQueueRange renderQueueRange = default;
			renderQueueRange = new global::UnityEngine.Rendering.RenderQueueRange(2500, 3000);
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int cullingMask = camera.cullingMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, cullingMask);
			scriptableRenderContext.DrawRenderers(cullingResults, ref drawingSettings, ref filteringSettings);
		}

		private void RestoreCompositeColor(global::UnityEngine.Rendering.ScriptableRenderContext context, FlareLightPass flareLightPass, global::UnityEngine.Camera camera)
		{
			this.commandBuffer.Clear();
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num = identifiers.Length;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = identifiers[11];
			this.commandBuffer.SetRenderTarget(renderTargetIdentifier);
			this.commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, new global::UnityEngine.Color
			{
				a = 1f
			});
			RenderCameraSettings.CameraType cameraType = CurrentPassData.CameraData.CameraType;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderProperty).TypeHandle);
			if (cameraType != RenderCameraSettings.CameraType.Main)
			{
				commandBuffer.Blit(RenderProperty.Identifiers[0], renderTargetIdentifier);
				((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(this.commandBuffer);
				return;
			}
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers2 = RenderProperty.Identifiers;
			int num2 = identifiers2.Length;
			commandBuffer.SetGlobalTexture(value: identifiers2[6], nameID: RenderProperty.BloomTexProperty);
			bool enableBlurBlend = CurrentPassData.CameraData.EnableBlurBlend;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = this.commandBuffer;
			if (enableBlurBlend)
			{
				global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers3 = RenderProperty.Identifiers;
				int num3 = identifiers3.Length;
				commandBuffer2.SetGlobalTexture(value: identifiers3[8], nameID: RenderProperty.BlurBlendTexProperty);
				RenderCameraSettings.Data cameraData = CurrentPassData.CameraData;
				global::UnityEngine.Rendering.CommandBuffer commandBuffer3 = this.commandBuffer;
				if (commandBuffer3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				commandBuffer3.SetGlobalFloat(RenderProperty.BlurBlendAlphaProperty, cameraData.BlurBlendAlpha);
				this.commandBuffer.EnableShaderKeyword("ENABLE_BLUR_BLEND");
			}
			else
			{
				commandBuffer2.DisableShaderKeyword("ENABLE_BLUR_BLEND");
			}
			this.commandBuffer.Blit(RenderProperty.Identifiers[0], renderTargetIdentifier, renderLoopMaterial, 2);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer4 = this.commandBuffer;
			global::UnityEngine.Rendering.ScriptableRenderContext context2 = context;
			context2.ExecuteCommandBuffer(commandBuffer4);
			this.commandBuffer.Clear();
			if (flareLightPass == null)
			{
				throw new global::System.NullReferenceException();
			}
			flareLightPass.Execute(context2, camera, default, renderTargetIdentifier);
		}

		private void BlitCompositeToCameraTarget(global::UnityEngine.Rendering.ScriptableRenderContext context)
		{
			this.commandBuffer.Clear();
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
			renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget);
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num = identifiers.Length;
			global::UnityEngine.Rendering.RenderTargetIdentifier source = identifiers[11];
			RenderCameraSettings.CameraType cameraType = CurrentPassData.CameraData.CameraType;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			if (cameraType != RenderCameraSettings.CameraType.Main)
			{
				commandBuffer.Blit(source, renderTargetIdentifier);
			}
			else
			{
				commandBuffer.Blit(source, renderTargetIdentifier, renderLoopMaterial, 5);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(this.commandBuffer);
		}

		private void CaptureScreenshot(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.RenderTexture screenShotRenderTexture)
		{
			if (!(screenShotRenderTexture == null) && CurrentPassData.CameraData.CameraType == RenderCameraSettings.CameraType.Main)
			{
				this.commandBuffer.Clear();
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
				renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget);
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderProperty).TypeHandle);
				if (commandBuffer == null)
				{
					throw new global::System.NullReferenceException();
				}
				commandBuffer.GetTemporaryRT(RenderProperty.ScreenShotBufferId, CurrentPassData.RenderWidth, CurrentPassData.RenderHeight, 0, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.RenderTextureFormat.Default);
				this.commandBuffer.Blit(renderTargetIdentifier, RenderProperty.ScreenShotBufferId);
				this.commandBuffer.Blit(RenderProperty.ScreenShotBufferId, screenShotRenderTexture, renderLoopMaterial, 4);
				global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = this.commandBuffer;
				if (commandBuffer2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				commandBuffer2.ReleaseTemporaryRT(RenderProperty.ScreenShotBufferId);
				((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(this.commandBuffer);
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEVELOP")]
		private void ViewDebug(global::UnityEngine.Rendering.ScriptableRenderContext context)
		{
		}

		private void ReleaseRenderTexture(global::UnityEngine.Rendering.ScriptableRenderContext context)
		{
			this.commandBuffer.Clear();
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = this.commandBuffer;
			int num = 0;
			while (true)
			{
				commandBuffer.ReleaseTemporaryRT(num);
				commandBuffer = this.commandBuffer;
				if (num + 1 == 12)
				{
					break;
				}
				num++;
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
		}
	}
}
