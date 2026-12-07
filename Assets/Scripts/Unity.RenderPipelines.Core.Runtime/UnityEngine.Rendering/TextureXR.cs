using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public static class TextureXR
	{
		private static int m_MaxViews = 1;

		private static global::UnityEngine.Texture m_BlackUIntTexture2DArray;

		private static global::UnityEngine.Texture m_BlackUIntTexture;

		private static RTHandle m_BlackUIntTexture2DArrayRTH;

		private static RTHandle m_BlackUIntTextureRTH;

		private static global::UnityEngine.Texture2DArray m_ClearTexture2DArray;

		private static global::UnityEngine.Texture2D m_ClearTexture;

		private static RTHandle m_ClearTexture2DArrayRTH;

		private static RTHandle m_ClearTextureRTH;

		private static global::UnityEngine.Texture2DArray m_MagentaTexture2DArray;

		private static global::UnityEngine.Texture2D m_MagentaTexture;

		private static RTHandle m_MagentaTexture2DArrayRTH;

		private static RTHandle m_MagentaTextureRTH;

		private static global::UnityEngine.Texture2D m_BlackTexture;

		private static global::UnityEngine.Texture3D m_BlackTexture3D;

		private static global::UnityEngine.Texture2DArray m_BlackTexture2DArray;

		private static RTHandle m_BlackTexture2DArrayRTH;

		private static RTHandle m_BlackTextureRTH;

		private static RTHandle m_BlackTexture3DRTH;

		private static global::UnityEngine.Texture2DArray m_WhiteTexture2DArray;

		private static RTHandle m_WhiteTexture2DArrayRTH;

		private static RTHandle m_WhiteTextureRTH;

		public static int maxViews
		{
			set
			{
				m_MaxViews = value;
			}
		}

		public static int slices => m_MaxViews;

		public static bool useTexArray
		{
			get
			{
				GraphicsDeviceType graphicsDeviceType = global::UnityEngine.SystemInfo.graphicsDeviceType;
				if (graphicsDeviceType > GraphicsDeviceType.Metal)
				{
					switch (graphicsDeviceType)
					{
					case GraphicsDeviceType.Direct3D12:
						return true;
					case GraphicsDeviceType.Vulkan:
						return true;
					}
					if ((uint)graphicsDeviceType >> 1 << 1 == 26)
					{
						return true;
					}
				}
				else if ((uint)(graphicsDeviceType + -2) < 15u)
				{
					return ((18433u >> (int)(graphicsDeviceType + -2)) & 1) != 0;
				}
				return false;
			}
		}

		public static TextureDimension dimension => (!useTexArray) ? TextureDimension.Tex2D : TextureDimension.Tex2DArray;

		public static RTHandle GetBlackUIntTexture()
		{
			return (!useTexArray) ? m_BlackUIntTextureRTH : m_BlackUIntTexture2DArrayRTH;
		}

		public static RTHandle GetClearTexture()
		{
			return (!useTexArray) ? m_ClearTextureRTH : m_ClearTexture2DArrayRTH;
		}

		public static RTHandle GetMagentaTexture()
		{
			return (!useTexArray) ? m_MagentaTextureRTH : m_MagentaTexture2DArrayRTH;
		}

		public static RTHandle GetBlackTexture()
		{
			return (!useTexArray) ? m_BlackTextureRTH : m_BlackTexture2DArrayRTH;
		}

		public static RTHandle GetBlackTextureArray()
		{
			return m_BlackTexture2DArrayRTH;
		}

		public static RTHandle GetBlackTexture3D()
		{
			return m_BlackTexture3DRTH;
		}

		public static RTHandle GetWhiteTexture()
		{
			return (!useTexArray) ? m_WhiteTextureRTH : m_WhiteTexture2DArrayRTH;
		}

		public static void Initialize(CommandBuffer cmd, global::UnityEngine.ComputeShader clearR32_UIntShader)
		{
			if (m_BlackUIntTexture2DArray == null)
			{
				RTHandles.Release(m_BlackUIntTexture2DArrayRTH);
				m_BlackUIntTexture2DArray = CreateBlackUIntTextureArray(cmd, clearR32_UIntShader);
				m_BlackUIntTexture2DArrayRTH = RTHandles.Alloc(m_BlackUIntTexture2DArray);
				RTHandles.Release(m_BlackUIntTextureRTH);
				m_BlackUIntTexture = CreateBlackUintTexture(cmd, clearR32_UIntShader);
				m_BlackUIntTextureRTH = RTHandles.Alloc(m_BlackUIntTexture);
				RTHandles.Release(m_ClearTextureRTH);
				global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(1, 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
				texture2D.name = "Clear Texture";
				m_ClearTexture = texture2D;
				m_ClearTexture.SetPixel(0, 0, default);
				m_ClearTexture.Apply();
				m_ClearTextureRTH = RTHandles.Alloc(m_ClearTexture);
				RTHandles.Release(m_ClearTexture2DArrayRTH);
				m_ClearTexture2DArray = CreateTexture2DArrayFromTexture2D(m_ClearTexture, "Clear Texture2DArray");
				m_ClearTexture2DArrayRTH = RTHandles.Alloc(m_ClearTexture2DArray);
				RTHandles.Release(m_MagentaTextureRTH);
				global::UnityEngine.Texture2D texture2D2 = new global::UnityEngine.Texture2D(1, 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
				texture2D2.name = "Magenta Texture";
				m_MagentaTexture = texture2D2;
				m_MagentaTexture.SetPixel(0, 0, new global::UnityEngine.Color
				{
					r = 1f,
					b = 1f,
					a = 1f
				});
				m_MagentaTexture.Apply();
				m_MagentaTextureRTH = RTHandles.Alloc(m_MagentaTexture);
				RTHandles.Release(m_MagentaTexture2DArrayRTH);
				m_MagentaTexture2DArray = CreateTexture2DArrayFromTexture2D(m_MagentaTexture, "Magenta Texture2DArray");
				m_MagentaTexture2DArrayRTH = RTHandles.Alloc(m_MagentaTexture2DArray);
				RTHandles.Release(m_BlackTextureRTH);
				global::UnityEngine.Texture2D texture2D3 = new global::UnityEngine.Texture2D(1, 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
				texture2D3.name = "Black Texture";
				m_BlackTexture = texture2D3;
				m_BlackTexture.SetPixel(0, 0, new global::UnityEngine.Color
				{
					a = 1f
				});
				m_BlackTexture.Apply();
				m_BlackTextureRTH = RTHandles.Alloc(m_BlackTexture);
				RTHandles.Release(m_BlackTexture2DArrayRTH);
				m_BlackTexture2DArray = CreateTexture2DArrayFromTexture2D(m_BlackTexture, "Black Texture2DArray");
				m_BlackTexture2DArrayRTH = RTHandles.Alloc(m_BlackTexture2DArray);
				RTHandles.Release(m_BlackTexture3DRTH);
				m_BlackTexture3D = CreateBlackTexture3D("Black Texture3D");
				m_BlackTexture3DRTH = RTHandles.Alloc(m_BlackTexture3D);
				RTHandles.Release(m_WhiteTextureRTH);
				m_WhiteTextureRTH = RTHandles.Alloc(global::UnityEngine.Texture2D.whiteTexture);
				RTHandles.Release(m_WhiteTexture2DArrayRTH);
				m_WhiteTexture2DArray = CreateTexture2DArrayFromTexture2D(global::UnityEngine.Texture2D.whiteTexture, "White Texture2DArray");
				m_WhiteTexture2DArrayRTH = RTHandles.Alloc(m_WhiteTexture2DArray);
			}
		}

		private static global::UnityEngine.Texture2DArray CreateTexture2DArrayFromTexture2D(global::UnityEngine.Texture2D source, string name)
		{
			global::UnityEngine.Texture2DArray texture2DArray = new global::UnityEngine.Texture2DArray(source.width, source.height, m_MaxViews, source.format, mipChain: false);
			texture2DArray.name = name;
			for (int num = 0; num < m_MaxViews; num++)
			{
				global::UnityEngine.Graphics.CopyTexture(source, 0, 0, texture2DArray, num, 0);
			}
			return texture2DArray;
		}

		private static global::UnityEngine.Texture CreateBlackUIntTextureArray(CommandBuffer cmd, global::UnityEngine.ComputeShader clearR32_UIntShader)
		{
			global::UnityEngine.RenderTexture renderTexture = new global::UnityEngine.RenderTexture(1, 1, 0, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_UInt);
			renderTexture.dimension = TextureDimension.Tex2DArray;
			renderTexture.volumeDepth = m_MaxViews;
			renderTexture.useMipMap = false;
			renderTexture.autoGenerateMips = false;
			renderTexture.enableRandomWrite = true;
			renderTexture.name = "Black UInt Texture Array";
			bool flag = renderTexture.Create();
			int kernelIndex = clearR32_UIntShader.FindKernel("ClearUIntTextureArray");
			cmd.SetComputeTextureParam(clearR32_UIntShader, kernelIndex, "_TargetArray", renderTexture);
			cmd.DispatchCompute(clearR32_UIntShader, kernelIndex, 1, 1, m_MaxViews);
			return renderTexture;
		}

		private static global::UnityEngine.Texture CreateBlackUintTexture(CommandBuffer cmd, global::UnityEngine.ComputeShader clearR32_UIntShader)
		{
			global::UnityEngine.RenderTexture renderTexture = new global::UnityEngine.RenderTexture(1, 1, 0, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_UInt);
			renderTexture.dimension = TextureDimension.Tex2D;
			renderTexture.volumeDepth = 1;
			renderTexture.useMipMap = false;
			renderTexture.autoGenerateMips = false;
			renderTexture.enableRandomWrite = true;
			renderTexture.name = "Black UInt Texture";
			bool flag = renderTexture.Create();
			int kernelIndex = clearR32_UIntShader.FindKernel("ClearUIntTexture");
			cmd.SetComputeTextureParam(clearR32_UIntShader, kernelIndex, "_Target", renderTexture);
			cmd.DispatchCompute(clearR32_UIntShader, kernelIndex, 1, 1, 1);
			return renderTexture;
		}

		private static global::UnityEngine.Texture3D CreateBlackTexture3D(string name)
		{
			global::UnityEngine.Texture3D texture3D = new global::UnityEngine.Texture3D(1, 1, 1, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
			texture3D.name = name;
			texture3D.SetPixel(0, 0, 0, new global::UnityEngine.Color
			{
				a = 1f
			}, 0);
			texture3D.Apply(updateMipmaps: false);
			return texture3D;
		}
	}
}
