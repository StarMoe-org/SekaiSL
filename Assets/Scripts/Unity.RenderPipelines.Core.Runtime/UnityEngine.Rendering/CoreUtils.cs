using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public static class CoreUtils
	{
		public static class Sections
		{
			public const int section1 = 10000;

			public const int section2 = 20000;

			public const int section3 = 30000;

			public const int section4 = 40000;

			public const int section5 = 50000;

			public const int section6 = 60000;

			public const int section7 = 70000;

			public const int section8 = 80000;
		}

		public static class Priorities
		{
			public const int assetsCreateShaderMenuPriority = 83;

			public const int assetsCreateRenderingMenuPriority = 308;

			public const int editMenuPriority = 320;

			public const int gameObjectMenuPriority = 10;

			public const int srpLensFlareMenuPriority = 303;
		}

		public static readonly global::UnityEngine.Vector3[] lookAtList;

		public static readonly global::UnityEngine.Vector3[] upVectorList;

		private const string obsoletePriorityMessage = "Use CoreUtils.Priorities instead";

		[global::System.ObsoleteAttribute("Use CoreUtils.Priorities instead", false)]
		public const int editMenuPriority1 = 320;

		[global::System.ObsoleteAttribute("Use CoreUtils.Priorities instead", false)]
		public const int editMenuPriority2 = 331;

		[global::System.ObsoleteAttribute("Use CoreUtils.Priorities instead", false)]
		public const int editMenuPriority3 = 342;

		[global::System.ObsoleteAttribute("Use CoreUtils.Priorities instead", false)]
		public const int editMenuPriority4 = 353;

		[global::System.ObsoleteAttribute("Use CoreUtils.Priorities instead", false)]
		public const int assetCreateMenuPriority1 = 230;

		[global::System.ObsoleteAttribute("Use CoreUtils.Priorities instead", false)]
		public const int assetCreateMenuPriority2 = 241;

		[global::System.ObsoleteAttribute("Use CoreUtils.Priorities instead", false)]
		public const int assetCreateMenuPriority3 = 300;

		[global::System.ObsoleteAttribute("Use CoreUtils.Priorities instead", false)]
		public const int gameObjectMenuPriority = 10;

		private static global::UnityEngine.Cubemap m_BlackCubeTexture;

		private static global::UnityEngine.Cubemap m_MagentaCubeTexture;

		private static global::UnityEngine.CubemapArray m_MagentaCubeTextureArray;

		private static global::UnityEngine.Cubemap m_WhiteCubeTexture;

		private static global::UnityEngine.RenderTexture m_EmptyUAV;

		private static global::UnityEngine.Texture3D m_BlackVolumeTexture;

		private static global::System.Collections.Generic.IEnumerable<global::System.Type> m_AssemblyTypes;

		public static global::UnityEngine.Cubemap blackCubeTexture
		{
			get
			{
				if (m_BlackCubeTexture == null)
				{
					m_BlackCubeTexture = new global::UnityEngine.Cubemap(1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
					int num = 0;
					global::UnityEngine.Cubemap cubemap;
					while (true)
					{
						cubemap = m_BlackCubeTexture;
						if (num == 6)
						{
							break;
						}
						cubemap.SetPixel((global::UnityEngine.CubemapFace)num, 0, 0, new global::UnityEngine.Color
						{
							a = 1f
						});
						num++;
					}
					cubemap.Apply();
				}
				return m_BlackCubeTexture;
			}
		}

		public static global::UnityEngine.Cubemap magentaCubeTexture
		{
			get
			{
				if (m_MagentaCubeTexture == null)
				{
					m_MagentaCubeTexture = new global::UnityEngine.Cubemap(1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
					int num = 0;
					global::UnityEngine.Cubemap cubemap;
					while (true)
					{
						cubemap = m_MagentaCubeTexture;
						if (num == 6)
						{
							break;
						}
						cubemap.SetPixel((global::UnityEngine.CubemapFace)num, 0, 0, new global::UnityEngine.Color
						{
							r = 1f,
							b = 1f,
							a = 1f
						});
						num++;
					}
					cubemap.Apply();
				}
				return m_MagentaCubeTexture;
			}
		}

		public static global::UnityEngine.CubemapArray magentaCubeTextureArray
		{
			get
			{
				if (m_MagentaCubeTextureArray == null)
				{
					m_MagentaCubeTextureArray = new global::UnityEngine.CubemapArray(1, 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32G32B32A32_SFloat, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
					int num = 0;
					while (true)
					{
						global::UnityEngine.Color[] colors = new global::UnityEngine.Color[1]
						{
							new global::UnityEngine.Color
							{
								r = 1f,
								b = 1f,
								a = 1f
							}
						};
						m_MagentaCubeTextureArray.SetPixels(colors, (global::UnityEngine.CubemapFace)num, 0);
						if (num + 1 == 6)
						{
							break;
						}
						num++;
					}
					m_MagentaCubeTextureArray.Apply();
				}
				return m_MagentaCubeTextureArray;
			}
		}

		public static global::UnityEngine.Cubemap whiteCubeTexture
		{
			get
			{
				if (m_WhiteCubeTexture == null)
				{
					m_WhiteCubeTexture = new global::UnityEngine.Cubemap(1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
					int num = 0;
					global::UnityEngine.Cubemap cubemap;
					while (true)
					{
						cubemap = m_WhiteCubeTexture;
						if (num == 6)
						{
							break;
						}
						cubemap.SetPixel((global::UnityEngine.CubemapFace)num, 0, 0, new global::UnityEngine.Color
						{
							r = 1f,
							g = 1f,
							b = 1f,
							a = 1f
						});
						num++;
					}
					cubemap.Apply();
				}
				return m_WhiteCubeTexture;
			}
		}

		public static global::UnityEngine.RenderTexture emptyUAV
		{
			get
			{
				if (m_EmptyUAV == null)
				{
					m_EmptyUAV = new global::UnityEngine.RenderTexture(1, 1, 0);
					m_EmptyUAV.enableRandomWrite = true;
					bool flag = m_EmptyUAV.Create();
				}
				return m_EmptyUAV;
			}
		}

		public static global::UnityEngine.Texture3D blackVolumeTexture
		{
			get
			{
				if (m_BlackVolumeTexture == null)
				{
					global::UnityEngine.Color[] colors = new global::UnityEngine.Color[1]
					{
						new global::UnityEngine.Color
						{
							a = 1f
						}
					};
					m_BlackVolumeTexture = new global::UnityEngine.Texture3D(1, 1, 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
					m_BlackVolumeTexture.SetPixels(colors, 0);
					m_BlackVolumeTexture.Apply();
				}
				return m_BlackVolumeTexture;
			}
		}

		public static void ClearRenderTarget(CommandBuffer cmd, ClearFlag clearFlag, global::UnityEngine.Color clearColor)
		{
			if (clearFlag != ClearFlag.None)
			{
				cmd.ClearRenderTarget((RTClearFlags)clearFlag, clearColor, 1f, 0u);
			}
		}

		private static int FixupDepthSlice(int depthSlice, RTHandle buffer)
		{
			if (depthSlice != -1)
			{
				return depthSlice;
			}
			global::UnityEngine.RenderTexture rT = buffer.m_RT;
			if (rT is not null)
			{
				if (rT.dimension != TextureDimension.Cube)
				{
					return -1;
				}
				return 0;
			}
			return -1;
		}

		private static int FixupDepthSlice(int depthSlice, global::UnityEngine.CubemapFace cubemapFace)
		{
			return (cubemapFace == global::UnityEngine.CubemapFace.Unknown || depthSlice != -1) ? depthSlice : 0;
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag, global::UnityEngine.Color clearColor, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			if (cmd == null)
			{
				throw new global::System.NullReferenceException();
			}
			cmd.SetRenderTarget(buffer, miplevel, cubemapFace, (depthSlice != -1 || cubemapFace == global::UnityEngine.CubemapFace.Unknown) ? depthSlice : 0);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag = ClearFlag.None, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			SetRenderTarget(cmd, buffer, clearFlag, default, miplevel, cubemapFace, depthSlice);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			SetRenderTarget(cmd, colorBuffer, depthBuffer, ClearFlag.None, default, miplevel, cubemapFace, depthSlice);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			SetRenderTarget(cmd, colorBuffer, depthBuffer, clearFlag, default, miplevel, cubemapFace, depthSlice);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, global::UnityEngine.Color clearColor, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			if (cmd == null)
			{
				throw new global::System.NullReferenceException();
			}
			cmd.SetRenderTarget(colorBuffer, depthBuffer, miplevel, cubemapFace, (depthSlice != -1 || cubemapFace == global::UnityEngine.CubemapFace.Unknown) ? depthSlice : 0);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer)
		{
			SetRenderTarget(cmd, colorBuffers, depthBuffer, ClearFlag.None, default);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag = ClearFlag.None)
		{
			SetRenderTarget(cmd, colorBuffers, depthBuffer, clearFlag, default);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, global::UnityEngine.Color clearColor)
		{
			cmd.SetRenderTarget(colorBuffers, depthBuffer, 0, global::UnityEngine.CubemapFace.Unknown, -1);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, global::UnityEngine.Color clearColor)
		{
			cmd.SetRenderTarget(buffer, loadAction, storeAction);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			RenderTargetIdentifier rt = buffer;
			rt = new RenderTargetIdentifier(buffer, miplevel, cubemapFace, (depthSlice != -1 || cubemapFace == global::UnityEngine.CubemapFace.Unknown) ? depthSlice : 0);
			cmd.SetRenderTarget(rt, loadAction, storeAction);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, global::UnityEngine.Color clearColor, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			RenderTargetIdentifier buffer2 = buffer;
			buffer2 = new RenderTargetIdentifier(buffer, miplevel, cubemapFace, (depthSlice != -1 || cubemapFace == global::UnityEngine.CubemapFace.Unknown) ? depthSlice : 0);
			SetRenderTarget(cmd, buffer2, loadAction, storeAction, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag)
		{
			SetRenderTarget(cmd, buffer, loadAction, storeAction, clearFlag, default);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, global::UnityEngine.Color clearColor)
		{
			cmd.SetRenderTarget(colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			RenderTargetIdentifier color = colorBuffer;
			color = new RenderTargetIdentifier(colorBuffer, miplevel, cubemapFace, (depthSlice != -1 || cubemapFace == global::UnityEngine.CubemapFace.Unknown) ? depthSlice : 0);
			RenderTargetIdentifier depth = depthBuffer;
			depth = new RenderTargetIdentifier(depthBuffer, miplevel, cubemapFace, (depthSlice != -1 || cubemapFace == global::UnityEngine.CubemapFace.Unknown) ? depthSlice : 0);
			cmd.SetRenderTarget(color, colorLoadAction, colorStoreAction, depth, depthLoadAction, depthStoreAction);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, global::UnityEngine.Color clearColor, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			RenderTargetIdentifier colorBuffer2 = colorBuffer;
			colorBuffer2 = new RenderTargetIdentifier(colorBuffer, miplevel, cubemapFace, (depthSlice != -1 || cubemapFace == global::UnityEngine.CubemapFace.Unknown) ? depthSlice : 0);
			RenderTargetIdentifier depthBuffer2 = depthBuffer;
			depthBuffer2 = new RenderTargetIdentifier(depthBuffer, miplevel, cubemapFace, (depthSlice != -1 || cubemapFace == global::UnityEngine.CubemapFace.Unknown) ? depthSlice : 0);
			SetRenderTarget(cmd, colorBuffer2, colorLoadAction, colorStoreAction, depthBuffer2, depthLoadAction, depthStoreAction, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, global::UnityEngine.Color clearColor)
		{
			cmd.SetRenderTarget(buffer, colorLoadAction, colorStoreAction, depthLoadAction, depthStoreAction);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag)
		{
			SetRenderTarget(cmd, colorBuffer, colorLoadAction, colorStoreAction, depthBuffer, depthLoadAction, depthStoreAction, clearFlag, default);
		}

		private static void SetViewportAndClear(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, global::UnityEngine.Color clearColor)
		{
			SetViewport(cmd, buffer);
			ClearRenderTarget(cmd, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, global::UnityEngine.Color clearColor, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			cmd.SetRenderTarget(depthSlice: FixupDepthSlice(depthSlice, buffer), rt: buffer.m_NameID, mipLevel: miplevel, cubemapFace: cubemapFace);
			SetViewportAndClear(cmd, buffer, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag = ClearFlag.None, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			SetRenderTarget(cmd, buffer, clearFlag, default, miplevel, cubemapFace, depthSlice);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			if (colorBuffer.m_RT != null)
			{
				if (!(depthBuffer.m_RT != null))
				{
					SetRenderTarget(cmd, colorBuffer, depthBuffer, ClearFlag.None, default, miplevel, cubemapFace, depthSlice);
					return;
				}
				int width = colorBuffer.m_RT.width;
				int height = colorBuffer.m_RT.height;
				int width2 = depthBuffer.m_RT.width;
				int height2 = depthBuffer.m_RT.height;
			}
			SetRenderTarget(cmd, colorBuffer, depthBuffer, ClearFlag.None, default, miplevel, cubemapFace, depthSlice);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			if (colorBuffer.m_RT != null)
			{
				if (!(depthBuffer.m_RT != null))
				{
					SetRenderTarget(cmd, colorBuffer, depthBuffer, clearFlag, default, miplevel, cubemapFace, depthSlice);
					return;
				}
				int width = colorBuffer.m_RT.width;
				int height = colorBuffer.m_RT.height;
				int width2 = depthBuffer.m_RT.width;
				int height2 = depthBuffer.m_RT.height;
			}
			SetRenderTarget(cmd, colorBuffer, depthBuffer, clearFlag, default, miplevel, cubemapFace, depthSlice);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, global::UnityEngine.Color clearColor, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			RenderTargetIdentifier nameID;
			if (colorBuffer.m_RT != null)
			{
				if (depthBuffer.m_RT != null)
				{
					int width = colorBuffer.m_RT.width;
					int height = colorBuffer.m_RT.height;
					int width2 = depthBuffer.m_RT.width;
					int height2 = depthBuffer.m_RT.height;
				}
				nameID = colorBuffer.m_NameID;
			}
			else
			{
				nameID = colorBuffer.m_NameID;
			}
			SetRenderTarget(cmd, nameID, depthBuffer.m_NameID, miplevel, cubemapFace, depthSlice);
			SetViewportAndClear(cmd, colorBuffer, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, global::UnityEngine.Color clearColor, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			SetRenderTarget(cmd, buffer.m_NameID, loadAction, storeAction, miplevel, cubemapFace, depthSlice);
			SetViewportAndClear(cmd, buffer, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RTHandle depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, global::UnityEngine.Color clearColor, int miplevel = 0, global::UnityEngine.CubemapFace cubemapFace = global::UnityEngine.CubemapFace.Unknown, int depthSlice = -1)
		{
			RenderTargetIdentifier nameID;
			if (colorBuffer.m_RT != null)
			{
				if (depthBuffer.m_RT != null)
				{
					int width = colorBuffer.m_RT.width;
					int height = colorBuffer.m_RT.height;
					int width2 = depthBuffer.m_RT.width;
					int height2 = depthBuffer.m_RT.height;
				}
				nameID = colorBuffer.m_NameID;
			}
			else
			{
				nameID = colorBuffer.m_NameID;
			}
			SetRenderTarget(cmd, nameID, colorLoadAction, colorStoreAction, depthBuffer.m_NameID, depthLoadAction, depthStoreAction, miplevel, cubemapFace, depthSlice);
			SetViewportAndClear(cmd, colorBuffer, clearFlag, clearColor);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer)
		{
			SetRenderTarget(cmd, colorBuffers, depthBuffer.m_NameID, ClearFlag.None, default);
			SetViewport(cmd, depthBuffer);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag = ClearFlag.None)
		{
			SetRenderTarget(cmd, colorBuffers, depthBuffer.m_NameID);
			SetViewportAndClear(cmd, depthBuffer, clearFlag, default);
		}

		public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag, global::UnityEngine.Color clearColor)
		{
			cmd.SetRenderTarget(colorBuffers, depthBuffer.m_NameID, 0, global::UnityEngine.CubemapFace.Unknown, -1);
			SetViewportAndClear(cmd, depthBuffer, clearFlag, clearColor);
		}

		public static void SetViewport(CommandBuffer cmd, RTHandle target)
		{
			if (target.useScaling)
			{
				global::UnityEngine.Vector2Int scaledSize = target.GetScaledSize(target.rtHandleProperties.currentViewportSize);
				cmd.SetViewport(new global::UnityEngine.Rect(0f, 0f, scaledSize.x, scaledSize.y));
			}
		}

		public static string GetRenderTargetAutoName(int width, int height, int depth, global::UnityEngine.RenderTextureFormat format, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = MSAASamples.None)
		{
			return GetRenderTargetAutoName(width, height, depth, format.ToString(), TextureDimension.None, name, mips, enableMSAA, msaaSamples, false);
		}

		public static string GetRenderTargetAutoName(int width, int height, int depth, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = MSAASamples.None)
		{
			return GetRenderTargetAutoName(width, height, depth, format.ToString(), TextureDimension.None, name, mips, enableMSAA, msaaSamples, false);
		}

		public static string GetRenderTargetAutoName(int width, int height, int depth, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, TextureDimension dim, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = MSAASamples.None, bool dynamicRes = false)
		{
			return GetRenderTargetAutoName(width, height, depth, format.ToString(), dim, name, mips, enableMSAA, msaaSamples, dynamicRes);
		}

		private static string GetRenderTargetAutoName(int width, int height, int depth, string format, TextureDimension dim, string name, bool mips, bool enableMSAA, MSAASamples msaaSamples, bool dynamicRes)
		{
			string arg = $"{name}_{width}x{height}";
			if (depth >= 2)
			{
				arg = $"{arg}x{depth}";
			}
			if (mips)
			{
				arg = string.Format("{0}_{1}", arg, "Mips");
			}
			string text = $"{arg}_{format}";
			if (dim != TextureDimension.None)
			{
				text = $"{text}_{dim}";
			}
			if (enableMSAA)
			{
				text = $"{text}_{msaaSamples.ToString()}";
			}
			if (dynamicRes)
			{
				text = string.Format("{0}_{1}", text, "dynamic");
			}
			return text;
		}

		public static string GetTextureAutoName(int width, int height, global::UnityEngine.TextureFormat format, TextureDimension dim = TextureDimension.None, string name = "", bool mips = false, int depth = 0)
		{
			return GetTextureAutoName(width, height, format.ToString(), dim, name, mips, depth);
		}

		public static string GetTextureAutoName(int width, int height, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, TextureDimension dim = TextureDimension.None, string name = "", bool mips = false, int depth = 0)
		{
			return GetTextureAutoName(width, height, format.ToString(), dim, name, mips, depth);
		}

		private static string GetTextureAutoName(int width, int height, string format, TextureDimension dim = TextureDimension.None, string name = "", bool mips = false, int depth = 0)
		{
			object[] array;
			string format2;
			if (depth != 0)
			{
				array = new object[5];
				object obj = width;
				if (obj == null || obj is object)
				{
					array[0] = obj;
					object obj2 = height;
					if (obj2 == null || obj2 is object)
					{
						array[1] = obj2;
						object obj3 = depth;
						if (obj3 == null || obj3 is object)
						{
							array[2] = obj3;
							if (((!mips) ? "" : "_Mips") == null || ((!mips) ? "" : "_Mips") is object)
							{
								array[3] = ((!mips) ? "" : "_Mips");
								if (format != null)
								{
									if (!(format is object))
									{
										throw new global::System.ArrayTypeMismatchException();
									}
									array[4] = format;
									format2 = "{0}x{1}x{2}{3}_{4}";
								}
								else
								{
									array[4] = format;
									format2 = "{0}x{1}x{2}{3}_{4}";
								}
								goto IL_0433;
							}
						}
					}
				}
			}
			else
			{
				array = new object[4];
				object obj5 = width;
				if (obj5 == null || obj5 is object)
				{
					array[0] = obj5;
					object obj6 = height;
					if (obj6 == null || obj6 is object)
					{
						array[1] = obj6;
						if (((!mips) ? "" : "_Mips") == null || ((!mips) ? "" : "_Mips") is object)
						{
							array[2] = ((!mips) ? "" : "_Mips");
							if (format != null)
							{
								if (!(format is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array[3] = format;
								format2 = "{0}x{1}{2}_{3}";
							}
							else
							{
								array[3] = format;
								format2 = "{0}x{1}{2}_{3}";
							}
							goto IL_0433;
						}
					}
				}
			}
			throw new global::System.ArrayTypeMismatchException();
			IL_0433:
			string arg = string.Format(format2, array);
			bool flag = name == "";
			return string.Format("{0}_{1}_{2}", (!flag) ? name : "Texture", (dim == TextureDimension.None) ? "" : dim.ToString(), arg);
		}

		public static void ClearCubemap(CommandBuffer cmd, global::UnityEngine.RenderTexture renderTexture, global::UnityEngine.Color clearColor, bool clearMips = false)
		{
			int num;
			if (!renderTexture.useMipMap)
			{
				num = 1;
			}
			else if (!clearMips)
			{
				num = 1;
			}
			else
			{
				double num2 = global::System.Math.Log((float)renderTexture.width, 2.0);
				int num3;
				if ((float)num2 == float.PositiveInfinity)
				{
					num3 = -2147483647;
				}
				else
				{
					float num4 = (float)num2;
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) + 1;
				}
				num = num3;
			}
			int num5 = 0;
			while (true)
			{
				if (num >= 1)
				{
					int num6 = 0;
					while (true)
					{
						RenderTargetIdentifier renderTargetIdentifier = default;
						SetRenderTarget(cmd, new RenderTargetIdentifier(renderTexture), ClearFlag.Color, clearColor, num6, (global::UnityEngine.CubemapFace)num5);
						if (num == num6 + 1)
						{
							break;
						}
						num6++;
					}
				}
				if (num5 + 1 == 6)
				{
					break;
				}
				num5++;
			}
		}

		public static void DrawFullScreen(CommandBuffer commandBuffer, global::UnityEngine.Material material, global::UnityEngine.MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			commandBuffer.DrawProcedural(global::UnityEngine.Matrix4x4.identity, material, shaderPassId, global::UnityEngine.MeshTopology.Triangles, 3, 1, properties);
		}

		public static void DrawFullScreen(CommandBuffer commandBuffer, global::UnityEngine.Material material, RenderTargetIdentifier colorBuffer, global::UnityEngine.MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			commandBuffer.SetRenderTarget(colorBuffer, 0, global::UnityEngine.CubemapFace.Unknown, -1);
			commandBuffer.DrawProcedural(global::UnityEngine.Matrix4x4.identity, material, shaderPassId, global::UnityEngine.MeshTopology.Triangles, 3, 1, properties);
		}

		public static void DrawFullScreen(CommandBuffer commandBuffer, global::UnityEngine.Material material, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthStencilBuffer, global::UnityEngine.MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			commandBuffer.SetRenderTarget(colorBuffer, depthStencilBuffer, 0, global::UnityEngine.CubemapFace.Unknown, -1);
			commandBuffer.DrawProcedural(global::UnityEngine.Matrix4x4.identity, material, shaderPassId, global::UnityEngine.MeshTopology.Triangles, 3, 1, properties);
		}

		public static void DrawFullScreen(CommandBuffer commandBuffer, global::UnityEngine.Material material, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthStencilBuffer, global::UnityEngine.MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			commandBuffer.SetRenderTarget(colorBuffers, depthStencilBuffer, 0, global::UnityEngine.CubemapFace.Unknown, -1);
			commandBuffer.DrawProcedural(global::UnityEngine.Matrix4x4.identity, material, shaderPassId, global::UnityEngine.MeshTopology.Triangles, 3, 1, properties);
		}

		public static void DrawFullScreen(CommandBuffer commandBuffer, global::UnityEngine.Material material, RenderTargetIdentifier[] colorBuffers, global::UnityEngine.MaterialPropertyBlock properties = null, int shaderPassId = 0)
		{
			DrawFullScreen(commandBuffer, material, colorBuffers, colorBuffers[0], properties, shaderPassId);
		}

		public static global::UnityEngine.Color ConvertSRGBToActiveColorSpace(global::UnityEngine.Color color)
		{
			float b;
			float g2;
			float r2;
			if (global::UnityEngine.QualitySettings.activeColorSpace != global::UnityEngine.ColorSpace.Linear)
			{
				float r = color.r;
				float g = color.g;
				b = color.b;
				g2 = g;
				r2 = r;
			}
			else
			{
				r2 = global::UnityEngine.Mathf.GammaToLinearSpace(color.r);
				g2 = global::UnityEngine.Mathf.GammaToLinearSpace(color.g);
				b = global::UnityEngine.Mathf.GammaToLinearSpace(color.b);
			}
			return new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b,
				a = color.a
			};
		}

		public static global::UnityEngine.Color ConvertLinearToActiveColorSpace(global::UnityEngine.Color color)
		{
			float b;
			float g2;
			float r2;
			if (global::UnityEngine.QualitySettings.activeColorSpace == global::UnityEngine.ColorSpace.Linear)
			{
				float r = color.r;
				float g = color.g;
				b = color.b;
				g2 = g;
				r2 = r;
			}
			else
			{
				r2 = global::UnityEngine.Mathf.LinearToGammaSpace(color.r);
				g2 = global::UnityEngine.Mathf.LinearToGammaSpace(color.g);
				b = global::UnityEngine.Mathf.LinearToGammaSpace(color.b);
			}
			return new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b,
				a = color.a
			};
		}

		public static global::UnityEngine.Material CreateEngineMaterial(string shaderPath)
		{
			global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find(shaderPath);
			global::UnityEngine.Material material;
			if (shader == null)
			{
				global::UnityEngine.Debug.LogError("Cannot create required material because shader " + shaderPath + " could not be found");
				material = null;
			}
			else
			{
				material = new global::UnityEngine.Material(shader);
				material.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			}
			return material;
		}

		public static global::UnityEngine.Material CreateEngineMaterial(global::UnityEngine.Shader shader)
		{
			global::UnityEngine.Material material;
			if (shader == null)
			{
				global::UnityEngine.Debug.LogError("Cannot create required material because shader is null");
				material = null;
			}
			else
			{
				material = new global::UnityEngine.Material(shader);
				material.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			}
			return material;
		}

		public static bool HasFlag<T>(T mask, T flag) where T : global::System.IConvertible
		{
			uint num = mask.ToUInt32(null);
			return (flag.ToUInt32(null) & num) != 0;
		}

		public static void Swap<T>(ref T a, ref T b)
		{
			T val = b;
			T val2 = a;
			a = val;
			b = val2;
		}

		public static void SetKeyword(CommandBuffer cmd, string keyword, bool state)
		{
			if (state)
			{
				cmd.EnableShaderKeyword(keyword);
			}
			else
			{
				cmd.DisableShaderKeyword(keyword);
			}
		}

		public static void SetKeyword(global::UnityEngine.Material material, string keyword, bool state)
		{
			if (state)
			{
				material.EnableKeyword(keyword);
			}
			else
			{
				material.DisableKeyword(keyword);
			}
		}

		public static void SetKeyword(global::UnityEngine.ComputeShader cs, string keyword, bool state)
		{
			if (state)
			{
				cs.EnableKeyword(keyword);
			}
			else
			{
				cs.DisableKeyword(keyword);
			}
		}

		public static void Destroy(global::UnityEngine.Object obj)
		{
			if (obj != null)
			{
#if UNITY_EDITOR
                if (!global::UnityEngine.Application.isPlaying)
                {
                    global::UnityEngine.Object.DestroyImmediate(obj);
                    return;
                }
#endif
				global::UnityEngine.Object.Destroy(obj);
			}
		}

		public static global::System.Collections.Generic.IEnumerable<global::System.Type> GetAllAssemblyTypes()
		{
			if (m_AssemblyTypes == null)
			{
				m_AssemblyTypes = global::System.AppDomain.CurrentDomain.GetAssemblies().SelectMany((global::System.Reflection.Assembly t) =>
				{
					global::System.Type[] result = new global::System.Type[0];
					try
					{
						result = t.GetTypes();
					}
					catch (global::System.Exception ex)
					{
						if (!(ex is object))
						{
							throw ex;
						}
					}
					return result;
				});
			}
			return m_AssemblyTypes;
		}

		public static global::System.Collections.Generic.IEnumerable<global::System.Type> GetAllTypesDerivedFrom<T>()
		{
			return from t in GetAllAssemblyTypes()
				where t.IsSubclassOf(typeof(T))
				select t;
		}

		public static void SafeRelease(global::UnityEngine.GraphicsBuffer buffer)
		{
			buffer?.Release();
		}

		public static void SafeRelease(global::UnityEngine.ComputeBuffer buffer)
		{
			buffer?.Release();
		}

		public static global::UnityEngine.Mesh CreateCubeMesh(global::UnityEngine.Vector3 min, global::UnityEngine.Vector3 max)
		{
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[8];
			int num = array.Length;
			array[0] = min;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = max.x,
				y = min.y,
				z = min.z
			};
			array[2] = new global::UnityEngine.Vector3
			{
				x = max.x,
				y = max.y,
				z = min.z
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector3
			{
				x = min.x,
				y = max.y,
				z = min.z
			};
			array[4] = new global::UnityEngine.Vector3
			{
				x = min.x,
				y = min.y,
				z = max.z
			};
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new global::UnityEngine.Vector3
			{
				x = max.x,
				y = min.y,
				z = max.z
			};
			array[6] = max;
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = new global::UnityEngine.Vector3
			{
				x = min.x,
				y = max.y,
				z = max.z
			};
			mesh.vertices = array;
			int[] array2 = new int[36];
			int num2 = array2.Length;
			array2[0] = 0;
			array2[1] = 2;
			array2[2] = 1;
			array2[3] = 0;
			array2[4] = 3;
			array2[5] = 2;
			array2[6] = 1;
			array2[7] = 6;
			array2[8] = 5;
			array2[9] = 1;
			array2[10] = 2;
			array2[11] = 6;
			array2[12] = 5;
			array2[13] = 7;
			array2[14] = 4;
			array2[15] = 5;
			array2[16] = 6;
			array2[17] = 7;
			array2[18] = 4;
			array2[19] = 3;
			array2[20] = 0;
			array2[21] = 4;
			array2[22] = 7;
			array2[23] = 3;
			array2[24] = 3;
			array2[25] = 6;
			array2[26] = 2;
			array2[27] = 3;
			array2[28] = 7;
			array2[29] = 6;
			array2[30] = 4;
			array2[31] = 1;
			array2[32] = 5;
			array2[33] = 4;
			array2[34] = 0;
			array2[35] = 1;
			mesh.triangles = array2;
			return mesh;
		}

		public static bool ArePostProcessesEnabled(global::UnityEngine.Camera camera)
		{
			return true;
		}

		public static bool AreAnimatedMaterialsEnabled(global::UnityEngine.Camera camera)
		{
			return true;
		}

		public static bool IsSceneLightingDisabled(global::UnityEngine.Camera camera)
		{
			return false;
		}

		public static bool IsLightOverlapDebugEnabled(global::UnityEngine.Camera camera)
		{
			return false;
		}

		public static bool IsSceneViewFogEnabled(global::UnityEngine.Camera camera)
		{
			return true;
		}

		public static bool IsSceneFilteringEnabled()
		{
			return false;
		}

		public static bool IsSceneViewPrefabStageContextHidden()
		{
			return false;
		}

		public static void DrawRendererList(ScriptableRenderContext renderContext, CommandBuffer cmd, RendererList rendererList)
		{
			RendererList rendererList2 = rendererList;
			if (rendererList2.isValid)
			{
				cmd.DrawRendererList(rendererList2);
				return;
			}
			throw new global::System.ArgumentException("Invalid renderer list provided to DrawRendererList");
		}

		public static int GetTextureHash(global::UnityEngine.Texture texture)
		{
			int hashCode = texture.GetHashCode();
			int hashCode2 = texture.GetInstanceID().GetHashCode();
			int hashCode3 = ((int)texture.graphicsFormat).GetHashCode();
			int hashCode4 = ((int)texture.wrapMode).GetHashCode();
			int hashCode5 = texture.width.GetHashCode();
			int hashCode6 = texture.height.GetHashCode();
			int hashCode7 = ((int)texture.filterMode).GetHashCode();
			int hashCode8 = texture.anisoLevel.GetHashCode();
			int hashCode9 = texture.mipmapCount.GetHashCode();
			return texture.updateCount.GetHashCode() + (hashCode9 + (hashCode8 + (hashCode7 + (hashCode6 + (hashCode5 + (hashCode4 + (hashCode3 + (hashCode2 + hashCode * 23) * 23) * 23) * 23) * 23) * 23) * 23) * 23) * 23;
		}

		public static int PreviousPowerOfTwo(int size)
		{
			if (size >= 1)
			{
				int num = (int)(((((uint)size >> 2) | ((uint)size >> 3)) & 0x3FFFFFFF) << 2) >> 2;
				int num2 = (int)(((((((uint)size >> 4) | ((uint)size >> 5)) & 0xFFFFFFF) | ((uint)num >> 4)) & 0xFFFFFFF) << 4) >> 4;
				int num3 = (int)(((((((((uint)size >> 8) | ((uint)size >> 9)) & 0xFFFFFF) | ((uint)num >> 8)) & 0xFFFFFF) | ((uint)num2 >> 8)) & 0xFFFFFF) << 8) >> 8;
				return (size | (int)((uint)size >> 1) | num | num2 | num3 | (short)(ushort)((ushort)((ushort)((ushort)((ushort)((uint)size >> 16) | (ushort)((uint)size >> 17)) | (ushort)((uint)num >> 16)) | (ushort)((uint)num2 >> 16)) | (ushort)(sbyte)(byte)((byte)((byte)((byte)((uint)size >> 24) | (byte)((uint)size >> 25)) | (byte)((uint)num >> 24)) | (byte)((uint)num2 >> 24)))) - ((int)(((((((((((((uint)size >> 1) | ((uint)size >> 2)) & 0x7FFFFFFF) | ((uint)num >> 1)) & 0x7FFFFFFF) | ((uint)num2 >> 1)) & 0x7FFFFFFF) | ((uint)num3 >> 1)) & 0x7FFFFFFF) | ((uint)(short)(ushort)((ushort)((ushort)((ushort)((ushort)((uint)size >> 16) | (ushort)((uint)size >> 17)) | (ushort)((uint)num >> 16)) | (ushort)((uint)num2 >> 16)) | (ushort)(sbyte)(byte)((byte)((byte)((byte)((uint)size >> 24) | (byte)((uint)size >> 25)) | (byte)((uint)num >> 24)) | (byte)((uint)num2 >> 24))) >> 1)) & 0x7FFFFFFF) << 1) >> 1);
			}
			return 0;
		}

		public static T GetLastEnumValue<T>() where T : global::System.Enum
		{
			return typeof(T).GetEnumValues().Cast<T>().Last();
		}

		internal static string GetCorePath()
		{
			return "Packages/com.unity.render-pipelines.core/";
		}

		static CoreUtils()
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[6];
			int num = array.Length;
			array[0] = new global::UnityEngine.Vector3
			{
				x = 1f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = -1f
			};
			array[2] = new global::UnityEngine.Vector3
			{
				y = 1f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector3
			{
				y = -1f
			};
			if (4u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[4] = new global::UnityEngine.Vector3
			{
				z = 1f
			};
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new global::UnityEngine.Vector3
			{
				z = -1f
			};
			lookAtList = array;
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[6];
			int num2 = array2.Length;
			if (num2 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[0] = new global::UnityEngine.Vector3
			{
				y = 1f
			};
			if (num2 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[1] = new global::UnityEngine.Vector3
			{
				y = 1f
			};
			if (2u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[2] = new global::UnityEngine.Vector3
			{
				z = -1f
			};
			if (num2 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[3] = new global::UnityEngine.Vector3
			{
				z = 1f
			};
			if (4u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[4] = new global::UnityEngine.Vector3
			{
				y = 1f
			};
			if (num2 == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[5] = new global::UnityEngine.Vector3
			{
				y = 1f
			};
			upVectorList = array2;
		}
	}
}
