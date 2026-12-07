using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public class RTHandleSystem : global::System.IDisposable
	{
		internal enum ResizeMode
		{
			Auto,
			OnDemand
		}

		private bool m_HardwareDynamicResRequested;

		private global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.RTHandle> m_AutoSizedRTs;

		private RTHandle[] m_AutoSizedRTsArray;

		private global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.RTHandle> m_ResizeOnDemandRTs;

		private RTHandleProperties m_RTHandleProperties;

		private int m_MaxWidths;

		private int m_MaxHeights;

		public RTHandleProperties rtHandleProperties => m_RTHandleProperties;

		public RTHandleSystem()
		{
			m_AutoSizedRTs = new global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.RTHandle>();
			m_ResizeOnDemandRTs = new global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.RTHandle>();
			m_MaxWidths = 1;
			m_MaxHeights = 1;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}

		public void Initialize(int width, int height)
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.RTHandle> autoSizedRTs = m_AutoSizedRTs;
			if (autoSizedRTs.Count != 0)
			{
				global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.RTHandle>.Enumerator enumerator = autoSizedRTs.GetEnumerator();
				string arg = "Unreleased RTHandles:";
				try
				{
					while (enumerator.MoveNext())
					{
						arg = $"{arg}\n    {enumerator.Current.m_Name}";
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				global::UnityEngine.Debug.LogError($"RTHandle.Initialize should only be called once before allocating any Render Texture. This may be caused by an unreleased RTHandle resource.\n{arg}\n");
			}
			m_MaxWidths = width;
			m_MaxHeights = height;
			m_HardwareDynamicResRequested = DynamicResolutionHandler.instance.RequestsHardwareDynamicResolution();
		}

		[global::System.ObsoleteAttribute("useLegacyDynamicResControl is deprecated. Please use SetHardwareDynamicResolutionState() instead.")]
		public void Initialize(int width, int height, bool useLegacyDynamicResControl = false)
		{
			Initialize(width, height);
			if (useLegacyDynamicResControl)
			{
				m_HardwareDynamicResRequested = true;
			}
		}

		public void Release(RTHandle rth)
		{
			rth?.Release();
		}

		internal void Remove(RTHandle rth)
		{
			m_AutoSizedRTs.Remove(rth);
		}

		public void ResetReferenceSize(int width, int height)
		{
			m_MaxWidths = width;
			m_MaxHeights = height;
			SetReferenceSize(width, height, reset: true);
		}

		public void SetReferenceSize(int width, int height)
		{
			SetReferenceSize(width, height, reset: false);
		}

		public void SetReferenceSize(int width, int height, bool reset)
		{
			global::UnityEngine.Vector2Int currentViewportSize = m_RTHandleProperties.currentViewportSize;
			global::UnityEngine.Vector2Int currentRenderTargetSize = m_RTHandleProperties.currentRenderTargetSize;
			int num = m_MaxWidths;
			int num2 = m_MaxHeights;
			m_RTHandleProperties.previousViewportSize = currentViewportSize;
			m_RTHandleProperties.previousRenderTargetSize = currentRenderTargetSize;
			int num4;
			int num5;
			global::UnityEngine.Vector2Int vector2Int2;
			int num6;
			if (((width <= 1) ? 1 : width) <= num && ((height <= 1) ? 1 : height) <= num2 && !reset)
			{
				int x = currentViewportSize.x;
				global::UnityEngine.Vector2Int vector2Int = new global::UnityEngine.Vector2Int(num, num2);
				int num3 = num;
				num4 = num2;
				num5 = num3;
				vector2Int2 = vector2Int;
				num6 = x;
			}
			else
			{
				Resize((width <= 1) ? 1 : width, (height <= 1) ? 1 : height, sizeChanged: false);
				num5 = m_MaxWidths;
				num4 = m_MaxHeights;
				num6 = ((global::UnityEngine.Vector2Int)m_RTHandleProperties.previousViewportSize).x;
				vector2Int2 = new global::UnityEngine.Vector2Int(num5, num4);
			}
			m_RTHandleProperties.currentViewportSize = new global::UnityEngine.Vector2Int((width <= 1) ? 1 : width, (height <= 1) ? 1 : height);
			m_RTHandleProperties.currentRenderTargetSize = vector2Int2;
			if (num6 == 0)
			{
				m_RTHandleProperties.previousViewportSize = new global::UnityEngine.Vector2Int((width <= 1) ? 1 : width, (height <= 1) ? 1 : height);
				m_RTHandleProperties.previousRenderTargetSize = vector2Int2;
				num = num5;
				num2 = num4;
			}
			global::UnityEngine.Vector2 vector = CalculateRatioAgainstMaxSize(in m_RTHandleProperties.currentViewportSize);
			float z;
			float w;
			if (DynamicResolutionHandler.instance.HardwareDynamicResIsEnabled())
			{
				if (!m_HardwareDynamicResRequested)
				{
					int x2 = ((global::UnityEngine.Vector2Int)m_RTHandleProperties.previousViewportSize).x;
					int y = ((global::UnityEngine.Vector2Int)m_RTHandleProperties.previousViewportSize).y;
					z = (float)x2 / (float)num;
					w = (float)y / (float)num2;
				}
				else
				{
					z = m_RTHandleProperties.rtHandleScale.x;
					w = m_RTHandleProperties.rtHandleScale.y;
				}
			}
			else
			{
				int x2 = ((global::UnityEngine.Vector2Int)m_RTHandleProperties.previousViewportSize).x;
				int y = ((global::UnityEngine.Vector2Int)m_RTHandleProperties.previousViewportSize).y;
				z = (float)x2 / (float)num;
				w = (float)y / (float)num2;
			}
			m_RTHandleProperties.rtHandleScale = new global::UnityEngine.Vector4
			{
				x = vector.x,
				y = vector.y,
				z = z,
				w = w
			};
		}

		internal global::UnityEngine.Vector2 CalculateRatioAgainstMaxSize(in global::UnityEngine.Vector2Int viewportSize)
		{
			int num = m_MaxWidths;
			int num2 = m_MaxHeights;
			int x;
			int y;
			if (DynamicResolutionHandler.instance.HardwareDynamicResIsEnabled())
			{
				if (!m_HardwareDynamicResRequested)
				{
					x = viewportSize.x;
					y = viewportSize.y;
					return new global::UnityEngine.Vector2
					{
						x = (float)x / (float)num,
						y = (float)y / (float)num2
					};
				}
				global::UnityEngine.Vector2Int vector2Int = viewportSize;
				DynamicResolutionHandler instance = DynamicResolutionHandler.instance;
				int x2 = instance.finalViewport.x;
				if (vector2Int.x == x2)
				{
					int y2 = instance.finalViewport.y;
					if (vector2Int.y == y2)
					{
						x = viewportSize.x;
						y = viewportSize.y;
						return new global::UnityEngine.Vector2
						{
							x = (float)x / (float)num,
							y = (float)y / (float)num2
						};
					}
				}
				int x3 = viewportSize.x;
				int y3 = viewportSize.y;
				DynamicResolutionHandler instance2 = DynamicResolutionHandler.instance;
				int x4 = instance2.finalViewport.x;
				int y4 = instance2.finalViewport.y;
				DynamicResolutionHandler instance3 = DynamicResolutionHandler.instance;
				if (instance3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector2Int vector2Int2 = instance3.ApplyScalesOnSize(new global::UnityEngine.Vector2Int(m_MaxWidths, m_MaxHeights), new global::UnityEngine.Vector2
				{
					x = (float)x3 / (float)x4,
					y = (float)y3 / (float)y4
				});
				int x5 = vector2Int2.x;
				num2 = vector2Int2.y;
				num = x5;
			}
			x = viewportSize.x;
			y = viewportSize.y;
			return new global::UnityEngine.Vector2
			{
				x = (float)x / (float)num,
				y = (float)y / (float)num2
			};
		}

		public void SetHardwareDynamicResolutionState(bool enableHWDynamicRes)
		{
			if (m_HardwareDynamicResRequested == enableHWDynamicRes)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.RTHandle> autoSizedRTs = m_AutoSizedRTs;
			m_HardwareDynamicResRequested = enableHWDynamicRes;
			global::System.Array.Resize(newSize: autoSizedRTs.Count, array: ref m_AutoSizedRTsArray);
			m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
			RTHandle[] autoSizedRTsArray = m_AutoSizedRTsArray;
			int num = autoSizedRTsArray.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				RTHandle rTHandle = autoSizedRTsArray[(nint)num2];
				global::UnityEngine.RenderTexture rT = rTHandle.m_RT;
				if ((bool)rT)
				{
					rT.Release();
					bool hardwareDynamicResRequested = m_HardwareDynamicResRequested;
					rT.useDynamicScale = (hardwareDynamicResRequested ? rTHandle.m_EnableHWDynamicScale : hardwareDynamicResRequested);
					bool flag = rT.Create();
				}
				if (num == num3 + 1)
				{
					break;
				}
				autoSizedRTsArray = m_AutoSizedRTsArray;
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		internal void SwitchResizeMode(RTHandle rth, ResizeMode mode)
		{
			if (!rth.useScaling)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.RTHandle> hashSet;
			switch (mode)
			{
			default:
				return;
			case ResizeMode.OnDemand:
			{
				bool flag2 = m_AutoSizedRTs.Remove(rth);
				hashSet = m_ResizeOnDemandRTs;
				break;
			}
			case ResizeMode.Auto:
			{
				if (m_ResizeOnDemandRTs.Contains(rth))
				{
					DemandResize(rth);
				}
				bool flag = m_ResizeOnDemandRTs.Remove(rth);
				hashSet = m_AutoSizedRTs;
				break;
			}
			}
			hashSet.Add(rth);
		}

		private void DemandResize(RTHandle rth)
		{
			int maxWidths = m_MaxWidths;
			int maxHeights = m_MaxHeights;
			global::UnityEngine.RenderTexture rT = rth.m_RT;
			rth.referenceSize = new global::UnityEngine.Vector2Int(maxWidths, maxHeights);
			global::UnityEngine.Vector2Int scaledSize = rth.GetScaledSize(new global::UnityEngine.Vector2Int(maxWidths, maxHeights));
			int x = global::UnityEngine.Vector2Int.one.x;
			int y = global::UnityEngine.Vector2Int.one.y;
			if (rT.width != ((x <= scaledSize.x) ? scaledSize.x : x) || rT.height != ((y <= scaledSize.y) ? scaledSize.y : y))
			{
				rT.Release();
				rT.width = ((x <= scaledSize.x) ? scaledSize.x : x);
				rT.height = ((y <= scaledSize.y) ? scaledSize.y : y);
				rT.name = CoreUtils.GetRenderTargetAutoName(rT.width, rT.height, rT.volumeDepth, rT.graphicsFormat, rT.dimension, rth.m_Name, rT.useMipMap, rth.m_EnableMSAA, (MSAASamples)rT.antiAliasing, rT.useDynamicScale);
				rT.Create();
			}
		}

		public int GetMaxWidth()
		{
			return m_MaxWidths;
		}

		public int GetMaxHeight()
		{
			return m_MaxHeights;
		}

		internal void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			global::System.Array.Resize(newSize: m_AutoSizedRTs.Count, array: ref m_AutoSizedRTsArray);
			m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
			RTHandle[] autoSizedRTsArray = m_AutoSizedRTsArray;
			int num = autoSizedRTsArray.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					autoSizedRTsArray[(nint)num2]?.Release();
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					autoSizedRTsArray = m_AutoSizedRTsArray;
					num2++;
				}
			}
			m_AutoSizedRTs.Clear();
			global::System.Array.Resize(newSize: m_ResizeOnDemandRTs.Count, array: ref m_AutoSizedRTsArray);
			m_ResizeOnDemandRTs.CopyTo(m_AutoSizedRTsArray);
			RTHandle[] autoSizedRTsArray2 = m_AutoSizedRTsArray;
			int num3 = autoSizedRTsArray2.Length;
			if (num3 >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					autoSizedRTsArray2[(nint)num4]?.Release();
					if ((uint)num3 == num4 + 1L)
					{
						break;
					}
					autoSizedRTsArray2 = m_AutoSizedRTsArray;
					num4++;
				}
				m_ResizeOnDemandRTs.Clear();
				m_AutoSizedRTsArray = null;
			}
			else
			{
				m_ResizeOnDemandRTs.Clear();
				m_AutoSizedRTsArray = null;
			}
		}

		private void Resize(int width, int height, bool sizeChanged)
		{
			int maxWidths = global::System.Math.Max(width, m_MaxWidths);
			int maxHeights = m_MaxHeights;
			m_MaxWidths = maxWidths;
			int num = global::System.Math.Max(height, maxHeights);
			global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.RTHandle> autoSizedRTs = m_AutoSizedRTs;
			m_MaxHeights = num;
			int count = autoSizedRTs.Count;
			int maxWidths2 = m_MaxWidths;
			global::System.Array.Resize(ref m_AutoSizedRTsArray, count);
			m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
			RTHandle[] autoSizedRTsArray = m_AutoSizedRTsArray;
			int num2 = autoSizedRTsArray.Length;
			if (num2 < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				RTHandle rTHandle = autoSizedRTsArray[(nint)num3];
				global::UnityEngine.RenderTexture rT = rTHandle.m_RT;
				rTHandle.referenceSize = new global::UnityEngine.Vector2Int(maxWidths2, num);
				rT.Release();
				global::UnityEngine.Vector2Int scaledSize = rTHandle.GetScaledSize(new global::UnityEngine.Vector2Int(maxWidths2, num));
				rT.width = ((scaledSize.x <= 1) ? 1 : scaledSize.x);
				rT.height = ((scaledSize.y <= 1) ? 1 : scaledSize.y);
				rT.name = CoreUtils.GetRenderTargetAutoName(rT.width, rT.height, rT.volumeDepth, rT.graphicsFormat, rT.dimension, rTHandle.m_Name, rT.useMipMap, rTHandle.m_EnableMSAA, (MSAASamples)rT.antiAliasing, rT.useDynamicScale);
				bool flag = rT.Create();
				if (num2 == num4 + 1)
				{
					break;
				}
				autoSizedRTsArray = m_AutoSizedRTsArray;
				num3 = (uint)(num4 + 1);
				num4++;
			}
		}

		public RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = DepthBits.None, global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, global::UnityEngine.RenderTextureMemoryless memoryless = global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage vrUsage = global::UnityEngine.VRTextureUsage.None, string name = "")
		{
			return Alloc(width, height, wrapMode, wrapMode, wrapMode, slices, depthBufferBits, colorFormat, filterMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		public RTHandle Alloc(int width, int height, global::UnityEngine.TextureWrapMode wrapModeU, global::UnityEngine.TextureWrapMode wrapModeV, global::UnityEngine.TextureWrapMode wrapModeW = global::UnityEngine.TextureWrapMode.Repeat, int slices = 1, DepthBits depthBufferBits = DepthBits.None, global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, global::UnityEngine.RenderTextureMemoryless memoryless = global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage vrUsage = global::UnityEngine.VRTextureUsage.None, string name = "")
		{
			bool bindTextureMS2;
			if (msaaSamples != MSAASamples.None)
			{
				bindTextureMS2 = bindTextureMS;
			}
			else if (!bindTextureMS)
			{
				bindTextureMS2 = bindTextureMS;
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("RTHandle allocated without MSAA but with bindMS set to true, forcing bindMS to false.");
				bindTextureMS2 = false;
			}
			global::UnityEngine.RenderTexture renderTexture;
			string renderTargetAutoName;
			if (depthBufferBits == DepthBits.None && !isShadowMap)
			{
				renderTexture = new global::UnityEngine.RenderTexture(width, height, 0, colorFormat);
				renderTexture.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
				renderTexture.volumeDepth = slices;
				renderTexture.filterMode = filterMode;
				renderTexture.wrapModeU = wrapModeU;
				renderTexture.wrapModeV = wrapModeV;
				renderTexture.wrapModeW = wrapModeW;
				renderTexture.dimension = dimension;
				renderTexture.enableRandomWrite = enableRandomWrite;
				renderTexture.useMipMap = useMipMap;
				renderTexture.autoGenerateMips = autoGenerateMips;
				renderTexture.anisoLevel = anisoLevel;
				renderTexture.mipMapBias = mipMapBias;
				renderTexture.antiAliasing = (int)msaaSamples;
				renderTexture.bindTextureMS = bindTextureMS2;
				bool hardwareDynamicResRequested = m_HardwareDynamicResRequested;
				renderTexture.useDynamicScale = useDynamicScale && hardwareDynamicResRequested;
				renderTexture.memorylessMode = memoryless;
				renderTexture.vrUsage = vrUsage;
				renderTargetAutoName = CoreUtils.GetRenderTargetAutoName(width, height, slices, colorFormat, dimension, name, useMipMap, msaaSamples != MSAASamples.None, msaaSamples, useDynamicScale);
			}
			else
			{
				int stencilFormat = ((!isShadowMap) ? (global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UInt, global::UnityEngine.Experimental.Rendering.FormatUsage.StencilSampling) ? 13 : 0) : 0);
				renderTexture = new global::UnityEngine.RenderTexture(width, height, (int)depthBufferBits, (!isShadowMap) ? global::UnityEngine.RenderTextureFormat.Depth : global::UnityEngine.RenderTextureFormat.Shadowmap, global::UnityEngine.RenderTextureReadWrite.Linear);
				renderTexture.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
				renderTexture.volumeDepth = slices;
				renderTexture.filterMode = filterMode;
				renderTexture.wrapModeU = wrapModeU;
				renderTexture.wrapModeV = wrapModeV;
				renderTexture.wrapModeW = wrapModeW;
				renderTexture.dimension = dimension;
				renderTexture.enableRandomWrite = enableRandomWrite;
				renderTexture.useMipMap = useMipMap;
				renderTexture.autoGenerateMips = autoGenerateMips;
				renderTexture.anisoLevel = anisoLevel;
				renderTexture.mipMapBias = mipMapBias;
				renderTexture.stencilFormat = (global::UnityEngine.Experimental.Rendering.GraphicsFormat)stencilFormat;
				renderTexture.antiAliasing = (int)msaaSamples;
				renderTexture.bindTextureMS = bindTextureMS2;
				bool hardwareDynamicResRequested2 = m_HardwareDynamicResRequested;
				renderTexture.useDynamicScale = useDynamicScale && hardwareDynamicResRequested2;
				renderTexture.memorylessMode = memoryless;
				renderTexture.vrUsage = vrUsage;
				renderTargetAutoName = CoreUtils.GetRenderTargetAutoName(width, height, slices, (!isShadowMap) ? global::UnityEngine.RenderTextureFormat.Depth : global::UnityEngine.RenderTextureFormat.Shadowmap, name, useMipMap, msaaSamples != MSAASamples.None, msaaSamples);
			}
			renderTexture.name = renderTargetAutoName;
			bool flag = renderTexture.Create();
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.SetRenderTexture(renderTexture);
			rTHandle.useScaling = false;
			rTHandle.m_EnableRandomWrite = enableRandomWrite;
			rTHandle.m_EnableMSAA = msaaSamples != MSAASamples.None;
			rTHandle.m_EnableHWDynamicScale = useDynamicScale;
			rTHandle.m_Name = name;
			rTHandle.referenceSize = new global::UnityEngine.Vector2Int(width, height);
			return rTHandle;
		}

		public RTHandle Alloc(global::UnityEngine.Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = DepthBits.None, global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, global::UnityEngine.RenderTextureMemoryless memoryless = global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage vrUsage = global::UnityEngine.VRTextureUsage.None, string name = "")
		{
			int maxWidths = m_MaxWidths;
			double num3;
			if (!(scaleFactor.x * (float)maxWidths >= 0f))
			{
				if ((((double)(scaleFactor.x * (float)maxWidths) != global::System.Math.Truncate(scaleFactor.x * (float)maxWidths)) ? ((double)(scaleFactor.x * (float)maxWidths) - global::System.Math.Truncate(scaleFactor.x * (float)maxWidths)) : (((double)(scaleFactor.x * (float)maxWidths) == 0.0) ? ((double)(scaleFactor.x * (float)maxWidths)) : ((!((double)(scaleFactor.x * (float)maxWidths) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate(scaleFactor.x * (float)maxWidths);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(scaleFactor.x * (float)maxWidths) + num) : global::System.Math.Truncate(scaleFactor.x * (float)maxWidths));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)(scaleFactor.x * (float)maxWidths) + -0.5);
				}
			}
			else if ((((double)(scaleFactor.x * (float)maxWidths) != global::System.Math.Truncate(scaleFactor.x * (float)maxWidths)) ? ((double)(scaleFactor.x * (float)maxWidths) - global::System.Math.Truncate(scaleFactor.x * (float)maxWidths)) : (((double)(scaleFactor.x * (float)maxWidths) == 0.0) ? ((double)(scaleFactor.x * (float)maxWidths)) : ((!((double)(scaleFactor.x * (float)maxWidths) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate(scaleFactor.x * (float)maxWidths);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(scaleFactor.x * (float)maxWidths) + num) : global::System.Math.Truncate(scaleFactor.x * (float)maxWidths));
			}
			else
			{
				num3 = global::System.Math.Floor((double)(scaleFactor.x * (float)maxWidths) + 0.5);
			}
			int maxHeights = m_MaxHeights;
			double num7;
			if (!(scaleFactor.y * (float)maxHeights >= 0f))
			{
				if ((((double)(scaleFactor.y * (float)maxHeights) != global::System.Math.Truncate(scaleFactor.y * (float)maxHeights)) ? ((double)(scaleFactor.y * (float)maxHeights) - global::System.Math.Truncate(scaleFactor.y * (float)maxHeights)) : (((double)(scaleFactor.y * (float)maxHeights) == 0.0) ? ((double)(scaleFactor.y * (float)maxHeights)) : ((!((double)(scaleFactor.y * (float)maxHeights) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num5 = -1.0;
					double num6 = global::System.Math.Truncate(scaleFactor.y * (float)maxHeights);
					num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(scaleFactor.y * (float)maxHeights) + num5) : global::System.Math.Truncate(scaleFactor.y * (float)maxHeights));
				}
				else
				{
					num7 = global::System.Math.Ceiling((double)(scaleFactor.y * (float)maxHeights) + -0.5);
				}
			}
			else if ((((double)(scaleFactor.y * (float)maxHeights) != global::System.Math.Truncate(scaleFactor.y * (float)maxHeights)) ? ((double)(scaleFactor.y * (float)maxHeights) - global::System.Math.Truncate(scaleFactor.y * (float)maxHeights)) : (((double)(scaleFactor.y * (float)maxHeights) == 0.0) ? ((double)(scaleFactor.y * (float)maxHeights)) : ((!((double)(scaleFactor.y * (float)maxHeights) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num5 = 1.0;
				double num8 = global::System.Math.Truncate(scaleFactor.y * (float)maxHeights);
				num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(scaleFactor.y * (float)maxHeights) + num5) : global::System.Math.Truncate(scaleFactor.y * (float)maxHeights));
			}
			else
			{
				num7 = global::System.Math.Floor((double)(scaleFactor.y * (float)maxHeights) + 0.5);
			}
			int num9;
			if (num3 == double.PositiveInfinity)
			{
				num9 = int.MinValue;
			}
			else
			{
				double num10 = num3;
				num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
			}
			int width;
			if (num9 > 1)
			{
				if (num3 == double.PositiveInfinity)
				{
					width = int.MinValue;
				}
				else
				{
					double num11 = num3;
					width = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
				}
			}
			else
			{
				width = 1;
			}
			int num12;
			if (num7 == double.PositiveInfinity)
			{
				num12 = int.MinValue;
			}
			else
			{
				double num13 = num7;
				num12 = ((num13 == num13) ? ((!(num13 < 2147483648.0)) ? int.MaxValue : ((num13 > -2147483648.0) ? ((int)num13) : int.MinValue)) : 0);
			}
			int height;
			if (num12 > 1)
			{
				if (num7 == double.PositiveInfinity)
				{
					height = int.MinValue;
				}
				else
				{
					double num14 = num7;
					height = ((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
				}
			}
			else
			{
				height = 1;
			}
			RTHandle rTHandle = AllocAutoSizedRenderTexture(width, height, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			rTHandle.scaleFactor = scaleFactor;
			int num15;
			if (num3 == double.PositiveInfinity)
			{
				num15 = int.MinValue;
			}
			else
			{
				double num16 = num3;
				num15 = ((num16 == num16) ? ((!(num16 < 2147483648.0)) ? int.MaxValue : ((num16 > -2147483648.0) ? ((int)num16) : int.MinValue)) : 0);
			}
			int x;
			if (num15 > 1)
			{
				if (num3 == double.PositiveInfinity)
				{
					x = int.MinValue;
				}
				else
				{
					double num17 = num3;
					x = ((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0);
				}
			}
			else
			{
				x = 1;
			}
			int num18;
			if (num7 == double.PositiveInfinity)
			{
				num18 = int.MinValue;
			}
			else
			{
				double num19 = num7;
				num18 = ((num19 == num19) ? ((!(num19 < 2147483648.0)) ? int.MaxValue : ((num19 > -2147483648.0) ? ((int)num19) : int.MinValue)) : 0);
			}
			int y;
			if (num18 > 1)
			{
				if (num7 == double.PositiveInfinity)
				{
					y = int.MinValue;
				}
				else
				{
					double num20 = num7;
					y = ((num20 == num20) ? ((!(num20 < 2147483648.0)) ? int.MaxValue : ((num20 > -2147483648.0) ? ((int)num20) : int.MinValue)) : 0);
				}
			}
			else
			{
				y = 1;
			}
			rTHandle.referenceSize = new global::UnityEngine.Vector2Int(x, y);
			return rTHandle;
		}

		public RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = DepthBits.None, global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, global::UnityEngine.RenderTextureMemoryless memoryless = global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage vrUsage = global::UnityEngine.VRTextureUsage.None, string name = "")
		{
			if (scaleFunc == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector2Int vector2Int = scaleFunc(new global::UnityEngine.Vector2Int(m_MaxWidths, m_MaxHeights));
			RTHandle rTHandle = AllocAutoSizedRenderTexture((vector2Int.x <= 1) ? 1 : vector2Int.x, (vector2Int.y <= 1) ? 1 : vector2Int.y, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
			rTHandle.referenceSize = new global::UnityEngine.Vector2Int((vector2Int.x <= 1) ? 1 : vector2Int.x, (vector2Int.y <= 1) ? 1 : vector2Int.y);
			rTHandle.scaleFunc = scaleFunc;
			return rTHandle;
		}

		private RTHandle AllocAutoSizedRenderTexture(int width, int height, int slices, DepthBits depthBufferBits, global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, global::UnityEngine.FilterMode filterMode, global::UnityEngine.TextureWrapMode wrapMode, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, global::UnityEngine.RenderTextureMemoryless memoryless, global::UnityEngine.VRTextureUsage vrUsage, string name)
		{
			bool bindTextureMS2;
			if (msaaSamples != MSAASamples.None)
			{
				bindTextureMS2 = bindTextureMS;
			}
			else if (!bindTextureMS)
			{
				bindTextureMS2 = bindTextureMS;
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("RTHandle allocated without MSAA but with bindMS set to true, forcing bindMS to false.");
				bindTextureMS2 = false;
			}
			bool enableRandomWrite2;
			if (msaaSamples == MSAASamples.None)
			{
				enableRandomWrite2 = enableRandomWrite;
			}
			else if (!enableRandomWrite)
			{
				enableRandomWrite2 = enableRandomWrite;
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("RTHandle that is MSAA-enabled cannot allocate MSAA RT with 'enableRandomWrite = true'.");
				enableRandomWrite2 = false;
			}
			global::UnityEngine.RenderTexture renderTexture;
			if (depthBufferBits == DepthBits.None && !isShadowMap)
			{
				renderTexture = new global::UnityEngine.RenderTexture(width, height, 0, colorFormat);
				renderTexture.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
				renderTexture.volumeDepth = slices;
				renderTexture.filterMode = filterMode;
				renderTexture.wrapMode = wrapMode;
				renderTexture.dimension = dimension;
				renderTexture.enableRandomWrite = enableRandomWrite2;
				renderTexture.useMipMap = useMipMap;
				renderTexture.autoGenerateMips = autoGenerateMips;
				renderTexture.anisoLevel = anisoLevel;
				renderTexture.mipMapBias = mipMapBias;
				renderTexture.antiAliasing = (int)msaaSamples;
				renderTexture.bindTextureMS = bindTextureMS2;
				bool hardwareDynamicResRequested = m_HardwareDynamicResRequested;
				renderTexture.useDynamicScale = useDynamicScale && hardwareDynamicResRequested;
				renderTexture.memorylessMode = memoryless;
			}
			else
			{
				int stencilFormat = ((!isShadowMap) ? (global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UInt, global::UnityEngine.Experimental.Rendering.FormatUsage.StencilSampling) ? 13 : 0) : 0);
				renderTexture = new global::UnityEngine.RenderTexture(width, height, (int)depthBufferBits, (!isShadowMap) ? global::UnityEngine.RenderTextureFormat.Depth : global::UnityEngine.RenderTextureFormat.Shadowmap, global::UnityEngine.RenderTextureReadWrite.Linear);
				renderTexture.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
				renderTexture.volumeDepth = slices;
				renderTexture.filterMode = filterMode;
				renderTexture.wrapMode = wrapMode;
				renderTexture.dimension = dimension;
				renderTexture.enableRandomWrite = enableRandomWrite2;
				renderTexture.useMipMap = useMipMap;
				renderTexture.autoGenerateMips = autoGenerateMips;
				renderTexture.anisoLevel = anisoLevel;
				renderTexture.mipMapBias = mipMapBias;
				renderTexture.antiAliasing = (int)msaaSamples;
				renderTexture.bindTextureMS = bindTextureMS2;
				bool hardwareDynamicResRequested2 = m_HardwareDynamicResRequested;
				renderTexture.useDynamicScale = useDynamicScale && hardwareDynamicResRequested2;
				renderTexture.memorylessMode = memoryless;
				renderTexture.stencilFormat = (global::UnityEngine.Experimental.Rendering.GraphicsFormat)stencilFormat;
			}
			renderTexture.vrUsage = vrUsage;
			renderTexture.name = CoreUtils.GetRenderTargetAutoName(width, height, slices, colorFormat, dimension, name, useMipMap, msaaSamples != MSAASamples.None, msaaSamples, useDynamicScale);
			bool flag = renderTexture.Create();
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.SetRenderTexture(renderTexture);
			rTHandle.m_EnableHWDynamicScale = useDynamicScale;
			rTHandle.m_EnableMSAA = msaaSamples != MSAASamples.None;
			rTHandle.m_EnableRandomWrite = enableRandomWrite2;
			rTHandle.useScaling = true;
			rTHandle.m_Name = name;
			bool flag2 = m_AutoSizedRTs.Add(rTHandle);
			return rTHandle;
		}

		public RTHandle Alloc(global::UnityEngine.RenderTexture texture)
		{
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.SetRenderTexture(texture);
			rTHandle.m_EnableMSAA = false;
			rTHandle.m_EnableRandomWrite = false;
			rTHandle.useScaling = false;
			rTHandle.m_EnableHWDynamicScale = false;
			rTHandle.m_Name = texture.name;
			return rTHandle;
		}

		public RTHandle Alloc(global::UnityEngine.Texture texture)
		{
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.SetTexture(texture);
			rTHandle.m_EnableMSAA = false;
			rTHandle.m_EnableRandomWrite = false;
			rTHandle.useScaling = false;
			rTHandle.m_EnableHWDynamicScale = false;
			rTHandle.m_Name = texture.name;
			return rTHandle;
		}

		public RTHandle Alloc(RenderTargetIdentifier texture)
		{
			return Alloc(texture, "");
		}

		public RTHandle Alloc(RenderTargetIdentifier texture, string name)
		{
			RTHandle rTHandle = new RTHandle(this);
			rTHandle.m_RT = null;
			rTHandle.m_ExternalTexture = null;
			rTHandle.m_EnableMSAA = false;
			rTHandle.m_EnableRandomWrite = false;
			rTHandle.useScaling = false;
			rTHandle.m_EnableHWDynamicScale = false;
			rTHandle.m_NameID = texture;
			rTHandle.m_Name = name;
			return rTHandle;
		}

		private static RTHandle Alloc(RTHandle tex)
		{
			global::UnityEngine.Debug.LogError("Allocation a RTHandle from another one is forbidden.");
			return null;
		}

		internal string DumpRTInfo()
		{
			global::System.Array.Resize(newSize: m_AutoSizedRTs.Count, array: ref m_AutoSizedRTsArray);
			m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
			RTHandle[] autoSizedRTsArray = m_AutoSizedRTsArray;
			int num = autoSizedRTsArray.Length;
			if (num < 1)
			{
				return "";
			}
			int num2 = 0;
			string text = "";
			long num3 = 0L;
			while (true)
			{
				global::UnityEngine.RenderTexture rT = autoSizedRTsArray[(nint)num3].m_RT;
				text = $"{text}\nRT ({num2})\t Format: {rT.format} W: {rT.width} H {rT.height}\n";
				if (num == num2 + 1)
				{
					break;
				}
				autoSizedRTsArray = m_AutoSizedRTsArray;
				num3 = (uint)(num2 + 1);
				num2++;
			}
			return text;
		}
	}
}
