using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	public static class RenderingUtils
	{
		private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> m_LegacyShaderPassNames;

		private static global::UnityEngine.Rendering.AttachmentDescriptor s_EmptyAttachment;

		private static global::UnityEngine.Mesh s_FullscreenMesh;

		private static global::UnityEngine.Material s_ErrorMaterial;

		private static global::System.Collections.Generic.Dictionary<global::UnityEngine.RenderTextureFormat, bool> m_RenderTextureFormatSupport;

		private static global::System.Collections.Generic.Dictionary<global::UnityEngine.Experimental.Rendering.GraphicsFormat, global::System.Collections.Generic.Dictionary<global::UnityEngine.Experimental.Rendering.FormatUsage, bool>> m_GraphicsFormatSupport;

		internal static global::UnityEngine.Rendering.AttachmentDescriptor emptyAttachment => s_EmptyAttachment;

		[global::System.ObsoleteAttribute("Use Blitter.BlitCameraTexture instead of CommandBuffer.DrawMesh(fullscreenMesh, ...)")]
		public static global::UnityEngine.Mesh fullscreenMesh
		{
			get
			{
				if (!(s_FullscreenMesh != null))
				{
					global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
					mesh.name = "Fullscreen Quad";
					s_FullscreenMesh = mesh;
					global::UnityEngine.Mesh mesh2 = s_FullscreenMesh;
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
					list.Add(new global::UnityEngine.Vector3
					{
						x = -1f,
						y = -1f
					});
					list.Add(new global::UnityEngine.Vector3
					{
						x = -1f,
						y = 1f
					});
					list.Add(new global::UnityEngine.Vector3
					{
						x = 1f,
						y = -1f
					});
					list.Add(new global::UnityEngine.Vector3
					{
						x = 1f,
						y = 1f
					});
					mesh2.SetVertices(list);
					global::UnityEngine.Mesh mesh3 = s_FullscreenMesh;
					global::System.Collections.Generic.List<global::UnityEngine.Vector2> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
					list2.Add(default);
					list2.Add(new global::UnityEngine.Vector2
					{
						y = 1f
					});
					list2.Add(new global::UnityEngine.Vector2
					{
						x = 1f
					});
					list2.Add(new global::UnityEngine.Vector2
					{
						x = 1f,
						y = 1f
					});
					mesh3.SetUVs(0, list2);
					s_FullscreenMesh.SetIndices(new int[6] { 0, 1, 2, 2, 1, 3 }, global::UnityEngine.MeshTopology.Triangles, 0, calculateBounds: false);
					s_FullscreenMesh.UploadMeshData(markNoLongerReadable: true);
				}
				return s_FullscreenMesh;
			}
		}

		internal static bool useStructuredBuffer => false;

		private static global::UnityEngine.Material errorMaterial
		{
			get
			{
				if (s_ErrorMaterial == null)
				{
					try
					{
						s_ErrorMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/Universal Render Pipeline/FallbackError"));
					}
					catch (global::System.Exception ex)
					{
						if (!(ex is object))
						{
							throw ex;
						}
					}
				}
				return s_ErrorMaterial;
			}
		}

		internal static bool SupportsLightLayers(global::UnityEngine.Rendering.GraphicsDeviceType type)
		{
			return type != global::UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2;
		}

		public static void SetViewAndProjectionMatrices(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Matrix4x4 viewMatrix, global::UnityEngine.Matrix4x4 projectionMatrix, bool setInverseMatrices)
		{
			global::UnityEngine.Matrix4x4 value = projectionMatrix * viewMatrix;
			cmd.SetGlobalMatrix(ShaderPropertyId.viewMatrix, viewMatrix);
			cmd.SetGlobalMatrix(ShaderPropertyId.projectionMatrix, projectionMatrix);
			cmd.SetGlobalMatrix(ShaderPropertyId.viewAndProjectionMatrix, value);
			if (setInverseMatrices)
			{
				global::UnityEngine.Matrix4x4 matrix4x = global::UnityEngine.Matrix4x4.Inverse(viewMatrix);
				global::UnityEngine.Matrix4x4 matrix4x2 = global::UnityEngine.Matrix4x4.Inverse(projectionMatrix);
				global::UnityEngine.Matrix4x4 value2 = matrix4x * matrix4x2;
				cmd.SetGlobalMatrix(ShaderPropertyId.inverseViewMatrix, matrix4x);
				cmd.SetGlobalMatrix(ShaderPropertyId.inverseProjectionMatrix, matrix4x2);
				cmd.SetGlobalMatrix(ShaderPropertyId.inverseViewAndProjectionMatrix, value2);
			}
		}

		internal static void SetScaleBiasRt(global::UnityEngine.Rendering.CommandBuffer cmd, in RenderingData renderingData)
		{
			float num;
			float y;
			if (renderingData.cameraData.cameraType == global::UnityEngine.CameraType.Game)
			{
				ScriptableRenderer renderer = renderingData.cameraData.renderer;
				global::UnityEngine.Camera camera = renderingData.cameraData.camera;
				if (!(renderer.cameraColorTargetHandle.nameID == global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget))
				{
					num = -1f;
					y = 1f;
				}
				else if (!(camera.targetTexture == null))
				{
					num = -1f;
					y = 1f;
				}
				else
				{
					num = 1f;
					y = 0f;
				}
			}
			else
			{
				num = -1f;
				y = 1f;
			}
			cmd.SetGlobalVector(global::UnityEngine.Shader.PropertyToID("_ScaleBiasRt"), new global::UnityEngine.Vector4
			{
				x = num,
				y = y,
				z = num,
				w = 1f
			});
		}

		internal static void Blit(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rect viewport, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Rendering.RenderBufferLoadAction loadAction, global::UnityEngine.Rendering.RenderBufferStoreAction storeAction, global::UnityEngine.Rendering.ClearFlag clearFlag, global::UnityEngine.Color clearColor, global::UnityEngine.Material material, int passIndex = 0)
		{
			float y;
			float x2;
			if (source.useScaling)
			{
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				y = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, destination, loadAction, storeAction, global::UnityEngine.Rendering.ClearFlag.None, default);
			cmd.SetViewport(viewport);
			global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, source, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, material, passIndex);
		}

		internal static void Blit(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rect viewport, global::UnityEngine.Rendering.RTHandle destinationColor, global::UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, global::UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, global::UnityEngine.Rendering.RTHandle destinationDepthStencil, global::UnityEngine.Rendering.RenderBufferLoadAction depthStencilLoadAction, global::UnityEngine.Rendering.RenderBufferStoreAction depthStencilStoreAction, global::UnityEngine.Rendering.ClearFlag clearFlag, global::UnityEngine.Color clearColor, global::UnityEngine.Material material, int passIndex = 0)
		{
			float y;
			float x2;
			if (source.useScaling)
			{
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				y = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, destinationColor, colorLoadAction, colorStoreAction, destinationDepthStencil, depthStencilLoadAction, depthStencilStoreAction, clearFlag, clearColor);
			cmd.SetViewport(viewport);
			global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, source, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, material, passIndex);
		}

		internal static void FinalBlit(global::UnityEngine.Rendering.CommandBuffer cmd, ref CameraData cameraData, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Rendering.RenderBufferLoadAction loadAction, global::UnityEngine.Rendering.RenderBufferStoreAction storeAction, global::UnityEngine.Material material, int passIndex)
		{
			bool isSceneViewCamera = cameraData.isSceneViewCamera;
			bool flag;
			if (cameraData.xr.enabled)
			{
				global::UnityEngine.Rendering.RenderTargetIdentifier nameID = destination.nameID;
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
				renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID, 0, global::UnityEngine.CubemapFace.Unknown, -1);
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTarget = cameraData.xr.renderTarget;
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = default;
				flag = renderTargetIdentifier == new global::UnityEngine.Rendering.RenderTargetIdentifier(renderTarget, 0, global::UnityEngine.CubemapFace.Unknown, -1);
			}
			else
			{
				flag = !isSceneViewCamera;
			}
			float num;
			float x2;
			if (source.useScaling)
			{
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				num = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				num = global::UnityEngine.Vector2.one.y;
			}
			float w;
			if (!flag)
			{
				w = 0f;
			}
			else if (!(cameraData.targetTexture == null))
			{
				w = 0f;
			}
			else
			{
				bool graphicsUVStartsAtTop = global::UnityEngine.SystemInfo.graphicsUVStartsAtTop;
				float num2 = ((!graphicsUVStartsAtTop) ? num : (-num));
				w = ((!graphicsUVStartsAtTop) ? 0f : num);
				num = num2;
			}
			global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, destination, loadAction, storeAction, global::UnityEngine.Rendering.ClearFlag.None, default);
			if (flag)
			{
				cmd.SetViewport(cameraData.pixelRect);
			}
			if (global::UnityEngine.GL.wireframe && cameraData.isSceneViewCamera)
			{
				cmd.SetRenderTarget(global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget, loadAction, storeAction, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.DontCare);
				cmd.Blit(source.nameID, destination.nameID);
			}
			else if (source.rt == null)
			{
				global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, source.nameID, new global::UnityEngine.Vector4
				{
					x = x2,
					y = num,
					w = w
				}, material, passIndex);
			}
			else
			{
				global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, source, new global::UnityEngine.Vector4
				{
					x = x2,
					y = num,
					w = w
				}, material, passIndex);
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("DEVELOPMENT_BUILD")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		internal static void RenderObjectsWithError(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.CullingResults cullResults, global::UnityEngine.Camera camera, global::UnityEngine.Rendering.FilteringSettings filterSettings, global::UnityEngine.Rendering.SortingCriteria sortFlags)
		{
			if (!(errorMaterial == null))
			{
				global::UnityEngine.Rendering.SortingSettings sortingSettings = default;
				sortingSettings = new global::UnityEngine.Rendering.SortingSettings(camera);
				sortingSettings.criteria = sortFlags;
				global::UnityEngine.Rendering.ShaderTagId shaderPassName = m_LegacyShaderPassNames[0];
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = default;
				drawingSettings = new global::UnityEngine.Rendering.DrawingSettings(shaderPassName, sortingSettings);
				drawingSettings.perObjectData = global::UnityEngine.Rendering.PerObjectData.None;
				drawingSettings.overrideMaterial = errorMaterial;
				drawingSettings.overrideMaterialPassIndex = 0;
				for (int num = 1; num < m_LegacyShaderPassNames.Count; num++)
				{
					drawingSettings.SetShaderPassName(num, m_LegacyShaderPassNames[num]);
				}
				global::UnityEngine.Rendering.CullingResults cullingResults = cullResults;
				global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = filterSettings;
				scriptableRenderContext.DrawRenderers(cullingResults, ref drawingSettings, ref filteringSettings);
			}
		}

		internal static void ClearSystemInfoCache()
		{
			m_RenderTextureFormatSupport.Clear();
			m_GraphicsFormatSupport.Clear();
		}

		public static bool SupportsRenderTextureFormat(global::UnityEngine.RenderTextureFormat format)
		{
			bool flag;
			if (m_RenderTextureFormatSupport.TryGetValue(format, out var value))
			{
				flag = value;
			}
			else
			{
				flag = global::UnityEngine.SystemInfo.SupportsRenderTextureFormat(format);
				m_RenderTextureFormatSupport.Add(format, flag);
			}
			return flag;
		}

		public static bool SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat format, global::UnityEngine.Experimental.Rendering.FormatUsage usage)
		{
			bool flag;
			if (m_GraphicsFormatSupport.TryGetValue(format, out var value))
			{
				if (value.TryGetValue(usage, out var value2))
				{
					flag = value2;
				}
				else
				{
					flag = global::UnityEngine.SystemInfo.IsFormatSupported(format, usage);
					value.Add(usage, flag);
				}
			}
			else
			{
				global::System.Collections.Generic.Dictionary<global::UnityEngine.Experimental.Rendering.FormatUsage, bool> dictionary = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Experimental.Rendering.FormatUsage, bool>();
				flag = global::UnityEngine.SystemInfo.IsFormatSupported(format, usage);
				dictionary.Add(usage, flag);
				m_GraphicsFormatSupport.Add(format, dictionary);
			}
			return flag;
		}

		internal static int GetLastValidColorBufferIndex(global::UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers)
		{
			int num = colorBuffers.Length;
			bool flag = (uint)(num + -1) >> 31 != 0;
			int num2 = num + -1;
			long num3 = (uint)(num + -1);
			int num4 = num2;
			bool flag2 = flag;
			while (!flag2)
			{
				if ((uint)num4 >= (uint)colorBuffers.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (!(colorBuffers[(nint)num3] != 0))
				{
					bool flag3 = (uint)(num4 + -1) >> 31 != 0;
					int num5 = num4 + -1;
					num3 = (uint)(num4 + -1);
					num4 = num5;
					flag2 = flag3;
					continue;
				}
				return num4;
			}
			return num4;
		}

		[global::System.ObsoleteAttribute("Use RTHandles for colorBuffers")]
		internal static uint GetValidColorBufferCount(global::UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers)
		{
			if (colorBuffers != null)
			{
				int num = colorBuffers.Length;
				if (num < 1)
				{
					return 0u;
				}
				long num2 = 0L;
				uint num3 = (uint)num;
				int num4 = 0;
				bool flag;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					flag = colorBuffers[(nint)num2] != 0;
					int num5 = colorBuffers.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					num4 += (flag ? 1 : 0);
				}
				return (uint)num4 + (flag ? 1u : 0u);
			}
			return 0u;
		}

		internal static uint GetValidColorBufferCount(global::UnityEngine.Rendering.RTHandle[] colorBuffers)
		{
			int num2;
			if (colorBuffers != null)
			{
				int num = colorBuffers.Length;
				if (num < 1)
				{
					num2 = 0;
				}
				else
				{
					long num3 = 0L;
					uint num4 = (uint)num;
					num2 = 0;
					while (true)
					{
						global::UnityEngine.Rendering.RTHandle rTHandle = colorBuffers[(nint)num3];
						if (rTHandle != null)
						{
							bool flag = rTHandle.nameID != 0;
							num4 = (uint)colorBuffers.Length;
							num2 += (flag ? 1 : 0);
						}
						if (num3 + 1L >= (int)num4)
						{
							break;
						}
						num3++;
					}
				}
			}
			else
			{
				num2 = 0;
			}
			return (uint)num2;
		}

		[global::System.ObsoleteAttribute("Use RTHandles for colorBuffers")]
		internal static bool IsMRT(global::UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers)
		{
			return GetValidColorBufferCount(colorBuffers) > 1;
		}

		internal static bool IsMRT(global::UnityEngine.Rendering.RTHandle[] colorBuffers)
		{
			return GetValidColorBufferCount(colorBuffers) > 1;
		}

		internal static bool Contains(global::UnityEngine.Rendering.RenderTargetIdentifier[] source, global::UnityEngine.Rendering.RenderTargetIdentifier value)
		{
			int num = source.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			uint num2 = (uint)num;
			long num3 = 0L;
			int num4;
			while (true)
			{
				if ((uint)num3 >= num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (source[(nint)num3] == value)
				{
					return result;
				}
				num4 = source.Length;
				if (num3 + 1L >= num4)
				{
					break;
				}
				long num5 = num3 + 1L;
				result = num3 + 1L < num4;
				num2 = (uint)num4;
				num3 = num5;
			}
			return num3 + 1L < num4;
		}

		internal static int IndexOf(global::UnityEngine.Rendering.RenderTargetIdentifier[] source, global::UnityEngine.Rendering.RenderTargetIdentifier value)
		{
			int num = source.Length;
			int num4;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				num4 = 0;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (source[(nint)num2] == value)
					{
						break;
					}
					int num5 = source.Length;
					if (num2 + 1L < num5)
					{
						num2++;
						num3 = (uint)num5;
						num4++;
						continue;
					}
					num4 = -1;
					break;
				}
			}
			else
			{
				num4 = -1;
			}
			return num4;
		}

		internal static uint CountDistinct(global::UnityEngine.Rendering.RenderTargetIdentifier[] source, global::UnityEngine.Rendering.RenderTargetIdentifier value)
		{
			int num = source.Length;
			int num4;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				num4 = 0;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (source[(nint)num2] != value)
					{
						if ((uint)num2 >= (uint)source.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num4 += ((source[(nint)num2] != 0) ? 1 : 0);
					}
					int num5 = source.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
				}
			}
			else
			{
				num4 = 0;
			}
			return (uint)num4;
		}

		internal static int LastValid(global::UnityEngine.Rendering.RenderTargetIdentifier[] source)
		{
			int num = source.Length;
			while (num + -1 >= 0)
			{
				if ((uint)(num + -1) >= (uint)source.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (!(source[num + -1] != 0))
				{
					num += -1;
					continue;
				}
				return num + -1;
			}
			return -1;
		}

		internal static bool Contains(global::UnityEngine.Rendering.ClearFlag a, global::UnityEngine.Rendering.ClearFlag b)
		{
			return (b & ~a) == 0;
		}

		internal static bool SequenceEqual(global::UnityEngine.Rendering.RenderTargetIdentifier[] left, global::UnityEngine.Rendering.RenderTargetIdentifier[] right)
		{
			int num = left.Length;
			if (num == right.Length)
			{
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					bool flag;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = left[(nint)num2];
						if ((uint)num2 >= (uint)right.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						flag = renderTargetIdentifier != right[(nint)num2];
						if (flag)
						{
							break;
						}
						int num4 = left.Length;
						if (num2 + 1L < num4)
						{
							num2++;
							num3 = (uint)num4;
							continue;
						}
						return !flag;
					}
					return !flag;
				}
				return true;
			}
			return false;
		}

		internal static bool MultisampleDepthResolveSupported()
		{
			if (global::UnityEngine.Application.platform != global::UnityEngine.RuntimePlatform.OSXEditor)
			{
				if (global::UnityEngine.Application.platform == global::UnityEngine.RuntimePlatform.OSXPlayer)
				{
					return false;
				}
				if (!global::UnityEngine.SystemInfo.supportsMultisampleResolveDepth)
				{
					return false;
				}
				return global::UnityEngine.SystemInfo.supportsMultisampleResolveStencil;
			}
			return false;
		}

		internal static bool RTHandleNeedsReAlloc(global::UnityEngine.Rendering.RTHandle handle, in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc descriptor, bool scaled)
		{
			if (handle != null && !(handle.rt == null) && !handle.useScaling != scaled && (scaled || (handle.rt.width == descriptor.width && handle.rt.height == descriptor.height)) && handle.rt.descriptor.depthBufferBits == (int)descriptor.depthBufferBits && (handle.rt.descriptor.depthBufferBits != 0 || descriptor.isShadowMap || handle.rt.descriptor.graphicsFormat == descriptor.colorFormat))
			{
				global::UnityEngine.RenderTextureDescriptor descriptor2 = handle.rt.descriptor;
				global::UnityEngine.Rendering.TextureDimension dimension = descriptor.dimension;
				if (descriptor2.dimension == dimension)
				{
					bool enableRandomWrite = handle.rt.descriptor.enableRandomWrite;
					if (descriptor.enableRandomWrite == enableRandomWrite)
					{
						bool useMipMap = handle.rt.descriptor.useMipMap;
						if (descriptor.useMipMap == useMipMap)
						{
							bool autoGenerateMips = handle.rt.descriptor.autoGenerateMips;
							if (descriptor.autoGenerateMips == autoGenerateMips)
							{
								global::UnityEngine.RenderTextureDescriptor descriptor3 = handle.rt.descriptor;
								global::UnityEngine.Rendering.MSAASamples msaaSamples = descriptor.msaaSamples;
								if (descriptor3.msaaSamples == (int)msaaSamples)
								{
									bool bindMS = handle.rt.descriptor.bindMS;
									if (descriptor.bindTextureMS == bindMS)
									{
										bool useDynamicScale = handle.rt.descriptor.useDynamicScale;
										if (descriptor.useDynamicScale == useDynamicScale)
										{
											global::UnityEngine.RenderTextureDescriptor descriptor4 = handle.rt.descriptor;
											global::UnityEngine.RenderTextureMemoryless memoryless = descriptor.memoryless;
											if (descriptor4.memoryless == memoryless && handle.rt.filterMode == descriptor.filterMode && handle.rt.wrapMode == descriptor.wrapMode && handle.rt.anisoLevel == descriptor.anisoLevel && handle.rt.mipMapBias == descriptor.mipMapBias)
											{
												return handle.name != descriptor.name;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return true;
		}

		internal static global::UnityEngine.Rendering.RenderTargetIdentifier GetCameraTargetIdentifier(ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier;
			if (renderingData.cameraData.targetTexture != null)
			{
				global::UnityEngine.RenderTexture targetTexture = renderingData.cameraData.targetTexture;
				renderTargetIdentifier = default;
				renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(targetTexture);
			}
			else
			{
				renderTargetIdentifier = global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget;
			}
			if (((CameraData)renderingData.cameraData).xr.enabled)
			{
				bool singlePassEnabled = ((CameraData)renderingData.cameraData).xr.singlePassEnabled;
				global::UnityEngine.Experimental.Rendering.XRPass xr = ((CameraData)renderingData.cameraData).xr;
				renderTargetIdentifier = ((!singlePassEnabled) ? new global::UnityEngine.Rendering.RenderTargetIdentifier(depthSlice: xr.GetTextureArraySlice(), renderTargetIdentifier: ((CameraData)renderingData.cameraData).xr.renderTarget, mipLevel: 0) : xr.renderTarget);
			}
			return renderTargetIdentifier;
		}

		public static bool ReAllocateIfNeeded(ref global::UnityEngine.Rendering.RTHandle handle, in global::UnityEngine.RenderTextureDescriptor descriptor, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc texDesc = RTHandleResourcePool.CreateTextureDesc(descriptor, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode.Explicit, anisoLevel, 0f, filterMode, wrapMode, name);
			if (!RTHandleNeedsReAlloc(handle, (global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc)texDesc, scaled: false))
			{
				return false;
			}
			global::UnityEngine.Rendering.RTHandle rTHandle = handle;
			if (rTHandle != null && rTHandle.rt != null)
			{
				AddStaleResourceToPoolOrRelease(RTHandleResourcePool.CreateTextureDesc(handle.rt.descriptor, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode.Explicit, handle.rt.anisoLevel, handle.rt.mipMapBias, handle.rt.filterMode, handle.rt.wrapMode, handle.name), handle);
			}
			if (UniversalRenderPipeline.s_RTHandlePool.TryGetResource(in texDesc, out handle))
			{
				return true;
			}
			handle = global::UnityEngine.Rendering.RTHandles.Alloc(in descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			return true;
		}

		public static bool ReAllocateIfNeeded(ref global::UnityEngine.Rendering.RTHandle handle, global::UnityEngine.Vector2 scaleFactor, in global::UnityEngine.RenderTextureDescriptor descriptor, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			global::UnityEngine.Rendering.RTHandle rTHandle = handle;
			bool flag;
			if (rTHandle != null)
			{
				if (!rTHandle.useScaling)
				{
					flag = true;
				}
				else
				{
					float x = rTHandle.scaleFactor.x;
					float y = rTHandle.scaleFactor.y;
					flag = !((x - scaleFactor.x) * (x - scaleFactor.x) + (y - scaleFactor.y) * (y - scaleFactor.y) < 9.9999994E-11f);
				}
			}
			else
			{
				flag = true;
			}
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc texDesc = RTHandleResourcePool.CreateTextureDesc(descriptor, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode.Scale, anisoLevel, 0f, filterMode, wrapMode);
			if (!flag && !RTHandleNeedsReAlloc(handle, (global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc)texDesc, scaled: true))
			{
				return false;
			}
			global::UnityEngine.Rendering.RTHandle rTHandle2 = handle;
			if (rTHandle2 != null && rTHandle2.rt != null)
			{
				AddStaleResourceToPoolOrRelease(RTHandleResourcePool.CreateTextureDesc(handle.rt.descriptor, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode.Scale, handle.rt.anisoLevel, handle.rt.mipMapBias, handle.rt.filterMode, handle.rt.wrapMode), handle);
			}
			if (UniversalRenderPipeline.s_RTHandlePool.TryGetResource(in texDesc, out handle))
			{
				return true;
			}
			handle = global::UnityEngine.Rendering.RTHandles.Alloc(scaleFactor, in descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			return true;
		}

		public static bool ReAllocateIfNeeded(ref global::UnityEngine.Rendering.RTHandle handle, global::UnityEngine.Rendering.ScaleFunc scaleFunc, in global::UnityEngine.RenderTextureDescriptor descriptor, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			global::UnityEngine.Rendering.RTHandle rTHandle = handle;
			bool flag;
			if (rTHandle != null)
			{
				if (!rTHandle.useScaling)
				{
					flag = true;
				}
				else
				{
					global::UnityEngine.Vector2 scaleFactor = rTHandle.scaleFactor;
					global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
					flag = !((scaleFactor.x - zero.x) * (scaleFactor.x - zero.x) + (scaleFactor.y - zero.y) * (scaleFactor.y - zero.y) < 9.9999994E-11f);
				}
			}
			else
			{
				flag = true;
			}
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc texDesc = RTHandleResourcePool.CreateTextureDesc(descriptor, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode.Functor, anisoLevel, 0f, filterMode, wrapMode);
			if (!flag && !RTHandleNeedsReAlloc(handle, (global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc)texDesc, scaled: true))
			{
				return false;
			}
			global::UnityEngine.Rendering.RTHandle rTHandle2 = handle;
			if (rTHandle2 != null && rTHandle2.rt != null)
			{
				AddStaleResourceToPoolOrRelease(RTHandleResourcePool.CreateTextureDesc(handle.rt.descriptor, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode.Functor, handle.rt.anisoLevel, handle.rt.mipMapBias, handle.rt.filterMode, handle.rt.wrapMode), handle);
			}
			if (UniversalRenderPipeline.s_RTHandlePool.TryGetResource(in texDesc, out handle))
			{
				return true;
			}
			handle = global::UnityEngine.Rendering.RTHandles.Alloc(scaleFunc, in descriptor, filterMode, wrapMode, isShadowMap, anisoLevel, mipMapBias, name);
			return true;
		}

		public static bool SetMaxRTHandlePoolCapacity(int capacity)
		{
			RTHandleResourcePool s_RTHandlePool = UniversalRenderPipeline.s_RTHandlePool;
			if (s_RTHandlePool != null)
			{
				UniversalRenderPipeline.s_RTHandlePool.staleResourceCapacity = capacity;
			}
			return s_RTHandlePool != null;
		}

		internal static void AddStaleResourceToPoolOrRelease(global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc desc, global::UnityEngine.Rendering.RTHandle handle)
		{
			if (!UniversalRenderPipeline.s_RTHandlePool.AddResourceToPool((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc)desc, handle, global::UnityEngine.Time.frameCount))
			{
				global::UnityEngine.Rendering.RTHandles.Release(handle);
			}
		}

		public static global::UnityEngine.Rendering.DrawingSettings CreateDrawingSettings(global::UnityEngine.Rendering.ShaderTagId shaderTagId, ref RenderingData renderingData, global::UnityEngine.Rendering.SortingCriteria sortingCriteria)
		{
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			global::UnityEngine.Rendering.SortingSettings sortingSettings = default;
			sortingSettings = new global::UnityEngine.Rendering.SortingSettings(camera);
			sortingSettings.criteria = sortingCriteria;
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = default;
			drawingSettings = new global::UnityEngine.Rendering.DrawingSettings(shaderTagId, sortingSettings);
			drawingSettings.perObjectData = renderingData.perObjectData;
			drawingSettings.mainLightIndex = renderingData.lightData.mainLightIndex;
			drawingSettings.enableDynamicBatching = renderingData.supportsDynamicBatching;
			drawingSettings.enableInstancing = camera.cameraType != global::UnityEngine.CameraType.Preview;
			return drawingSettings;
		}

		public static global::UnityEngine.Rendering.DrawingSettings CreateDrawingSettings(global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList, ref RenderingData renderingData, global::UnityEngine.Rendering.SortingCriteria sortingCriteria)
		{
			global::UnityEngine.Rendering.DrawingSettings result;
			if (shaderTagIdList != null && shaderTagIdList.Count != 0)
			{
				result = CreateDrawingSettings(shaderTagIdList[0], ref renderingData, sortingCriteria);
				if (shaderTagIdList.Count >= 2)
				{
					int num = 1;
					while (true)
					{
						result.SetShaderPassName(num, shaderTagIdList[num]);
						if (num + 1 >= shaderTagIdList.Count)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("ShaderTagId list is invalid. DrawingSettings is created with default pipeline ShaderTagId");
				global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
				result = CreateDrawingSettings(new global::UnityEngine.Rendering.ShaderTagId("UniversalPipeline"), ref renderingData, sortingCriteria);
			}
			return result;
		}

		static RenderingUtils()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			list.Add(new global::UnityEngine.Rendering.ShaderTagId("Always"));
			global::UnityEngine.Rendering.ShaderTagId shaderTagId2 = default;
			list.Add(new global::UnityEngine.Rendering.ShaderTagId("ForwardBase"));
			global::UnityEngine.Rendering.ShaderTagId shaderTagId3 = default;
			list.Add(new global::UnityEngine.Rendering.ShaderTagId("PrepassBase"));
			global::UnityEngine.Rendering.ShaderTagId shaderTagId4 = default;
			list.Add(new global::UnityEngine.Rendering.ShaderTagId("Vertex"));
			global::UnityEngine.Rendering.ShaderTagId shaderTagId5 = default;
			list.Add(new global::UnityEngine.Rendering.ShaderTagId("VertexLMRGBM"));
			global::UnityEngine.Rendering.ShaderTagId shaderTagId6 = default;
			list.Add(new global::UnityEngine.Rendering.ShaderTagId("VertexLM"));
			m_LegacyShaderPassNames = list;
			global::UnityEngine.Rendering.AttachmentDescriptor attachmentDescriptor = default;
			s_EmptyAttachment = new global::UnityEngine.Rendering.AttachmentDescriptor(global::UnityEngine.Experimental.Rendering.GraphicsFormat.None);
			s_FullscreenMesh = null;
			m_RenderTextureFormatSupport = new global::System.Collections.Generic.Dictionary<global::UnityEngine.RenderTextureFormat, bool>();
			m_GraphicsFormatSupport = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Experimental.Rendering.GraphicsFormat, global::System.Collections.Generic.Dictionary<global::UnityEngine.Experimental.Rendering.FormatUsage, bool>>();
		}
	}
}
