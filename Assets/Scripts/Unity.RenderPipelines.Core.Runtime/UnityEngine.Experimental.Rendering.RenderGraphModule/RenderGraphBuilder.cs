using System;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public struct RenderGraphBuilder : global::System.IDisposable
	{
		private RenderGraphPass m_RenderPass;

		private RenderGraphResourceRegistry m_Resources;

		private RenderGraph m_RenderGraph;

		private bool m_Disposed;

		public TextureHandle UseColorBuffer(in TextureHandle input, int index)
		{
			m_Resources.IncrementWriteCount(in input.handle);
			m_RenderPass.SetColorBuffer(input, index);
			return input;
		}

		public TextureHandle UseDepthBuffer(in TextureHandle input, DepthAccess flags)
		{
			if ((((uint)flags >> 1) & 1) << 1 != 0)
			{
				m_Resources.IncrementWriteCount(in input.handle);
			}
			if ((flags & DepthAccess.Read) != 0 && !m_Resources.IsRenderGraphResourceImported(in input.handle) && m_Resources.TextureNeedsFallback(in input))
			{
				TextureHandle textureHandle = WriteTexture(in input);
			}
			m_RenderPass.SetDepthBuffer(input, flags);
			return input;
		}

		public TextureHandle ReadTexture(in TextureHandle input)
		{
			TextureHandle inputCopy = input;
			TextureHandle fallback = default;
			TextureHandle referenceHolder = default;
			if (!m_Resources.IsRenderGraphResourceImported(in input.handle))
			{
				if (!m_Resources.TextureNeedsFallback(in input))
				{
					m_RenderPass.AddResourceRead(in input.handle);
					return inputCopy;
				}
				else
				{
					TextureResource textureResource = m_Resources.GetTextureResource(in input.handle);
					textureResource.desc.clearBuffer = true;
					textureResource.desc.clearColor = new global::UnityEngine.Color
					{
						a = 1f
					};
					if (m_RenderGraph.GetImportedFallback(textureResource.desc, out fallback))
					{
						return fallback;
					}
					else
					{
						TextureHandle textureHandle = WriteTexture(in input);
						m_RenderPass.AddResourceRead(in input.handle);
						return inputCopy;
					}
				}
			}
			else
			{
				m_RenderPass.AddResourceRead(in input.handle);
				return inputCopy;
			}
			return referenceHolder;
		}

		public TextureHandle WriteTexture(in TextureHandle input)
		{
			m_Resources.IncrementWriteCount(in input.handle);
			m_RenderPass.AddResourceWrite(in input.handle);
			return input;
		}

		public TextureHandle ReadWriteTexture(in TextureHandle input)
		{
			m_Resources.IncrementWriteCount(in input.handle);
			m_RenderPass.AddResourceWrite(in input.handle);
			m_RenderPass.AddResourceRead(in input.handle);
			return input;
		}

		public TextureHandle CreateTransientTexture(in TextureDesc desc)
		{
			RenderGraphPass renderPass = m_RenderPass;
			TextureHandle result = m_Resources.CreateTexture(in desc, renderPass.index);
			m_RenderPass.AddTransientResource((ResourceHandle)result.handle);
			return result;
		}

		public TextureHandle CreateTransientTexture(in TextureHandle texture)
		{
			TextureDesc desc = m_Resources.GetTextureResourceDesc(in texture.handle);
			RenderGraphPass renderPass = m_RenderPass;
			TextureHandle result = m_Resources.CreateTexture(in desc, renderPass.index);
			m_RenderPass.AddTransientResource((ResourceHandle)result.handle);
			return result;
		}

		public RendererListHandle UseRendererList(in RendererListHandle input)
		{
			m_RenderPass.UseRendererList(input);
			return input;
		}

		public ComputeBufferHandle ReadComputeBuffer(in ComputeBufferHandle input)
		{
			m_RenderPass.AddResourceRead(in input.handle);
			return input;
		}

		public ComputeBufferHandle WriteComputeBuffer(in ComputeBufferHandle input)
		{
			m_RenderPass.AddResourceWrite(in input.handle);
			m_Resources.IncrementWriteCount(in input.handle);
			return input;
		}

		public ComputeBufferHandle CreateTransientComputeBuffer(in ComputeBufferDesc desc)
		{
			RenderGraphPass renderPass = m_RenderPass;
			ComputeBufferHandle result = m_Resources.CreateComputeBuffer(in desc, renderPass.index);
			m_RenderPass.AddTransientResource((ResourceHandle)result.handle);
			return result;
		}

		public ComputeBufferHandle CreateTransientComputeBuffer(in ComputeBufferHandle computebuffer)
		{
			ComputeBufferDesc desc = m_Resources.GetComputeBufferResourceDesc(in computebuffer.handle);
			RenderGraphPass renderPass = m_RenderPass;
			ComputeBufferHandle result = m_Resources.CreateComputeBuffer(in desc, renderPass.index);
			m_RenderPass.AddTransientResource((ResourceHandle)result.handle);
			return result;
		}

		public void SetRenderFunc<PassData>(RenderFunc<PassData> renderFunc) where PassData : class, new()
		{
			RenderGraphPass renderPass = m_RenderPass;
			if (renderPass == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(renderPass is RenderGraphPass<PassData>))
			{
				throw new global::System.InvalidCastException();
			}
			RenderGraphPass<PassData> renderGraphPass = renderPass as RenderGraphPass<PassData>;
			if (!(renderPass is RenderGraphPass<PassData>))
			{
				throw new global::System.InvalidCastException();
			}
			renderGraphPass.renderFunc = renderFunc;
			if (!(renderPass is RenderGraphPass<PassData>))
			{
				throw new global::System.InvalidCastException();
			}
		}

		public void EnableAsyncCompute(bool value)
		{
			m_RenderPass.EnableAsyncCompute(value);
		}

		public void AllowPassCulling(bool value)
		{
			m_RenderPass.AllowPassCulling(value);
		}

		public void Dispose()
		{
			Dispose(disposing: false);
		}

		public void AllowRendererListCulling(bool value)
		{
			m_RenderPass.AllowRendererListCulling(value);
		}

		public RendererListHandle DependsOn(in RendererListHandle input)
		{
			m_RenderPass.UseRendererList(input);
			return input;
		}

		internal RenderGraphBuilder(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph)
		{
			m_RenderPass = renderPass;
			m_Resources = resources;
			m_RenderGraph = renderGraph;
			m_Disposed = false;
		}

		internal void Dispose(bool disposing)
		{
			if (!m_Disposed)
			{
				m_RenderGraph.OnPassAdded(m_RenderPass);
				m_Disposed = true;
			}
		}

		private void CheckResource(in ResourceHandle res, bool dontCheckTransientReadWrite = false)
		{
		}

		internal void GenerateDebugData(bool value)
		{
			m_RenderPass.GenerateDebugData(value);
		}
	}
}
