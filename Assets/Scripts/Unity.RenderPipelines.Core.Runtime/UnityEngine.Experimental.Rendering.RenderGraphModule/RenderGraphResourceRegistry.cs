using System;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class RenderGraphResourceRegistry
	{
		private delegate bool ResourceCreateCallback(RenderGraphContext rgContext, IRenderGraphResource res);

		private delegate void ResourceCallback(RenderGraphContext rgContext, IRenderGraphResource res);

		private class RenderGraphResourcesData
		{
			public global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.IRenderGraphResource> resourceArray = new global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.IRenderGraphResource>();

			public int sharedResourcesCount;

			public IRenderGraphResourcePool pool;

			public ResourceCreateCallback createResourceCallback;

			public ResourceCallback releaseResourceCallback;

			public void Clear(bool onException, int frameIndex)
			{
				resourceArray.Resize(sharedResourcesCount);
				pool.CheckFrameAllocation(onException, frameIndex);
			}

			public void Cleanup()
			{
				if (sharedResourcesCount >= 1)
				{
					int num = 0;
					while (true)
					{
						resourceArray[num]?.ReleaseGraphicsResource();
						if (num + 1 >= sharedResourcesCount)
						{
							break;
						}
						num++;
					}
					pool.Cleanup();
				}
				else
				{
					pool.Cleanup();
				}
			}

			public void PurgeUnusedGraphicsResources(int frameIndex)
			{
				pool.PurgeUnusedResources(frameIndex);
			}

			public int AddNewRenderGraphResource<ResType>(out ResType outRes, bool pooledResource = true) where ResType : IRenderGraphResource, new()
			{
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.IRenderGraphResource> dynamicArray = resourceArray;
				int size = dynamicArray.size;
				dynamicArray.Resize(size + 1, keepContent: true);
				if (resourceArray[size] == null)
				{
					resourceArray[size] = new ResType();
				}
				IRenderGraphResource renderGraphResource = resourceArray[size];
				ResType val2;
				if (renderGraphResource is ResType val)
				{
					val2 = val;
					if (val2 == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				outRes = val2;
				if (renderGraphResource is ResType val3 && val3 == null)
				{
					throw new global::System.InvalidCastException();
				}
				IRenderGraphResourcePool renderGraphResourcePool = ((!pooledResource) ? null : pool);
				ResType val4 = outRes;
				val4.Reset(renderGraphResourcePool);
				return size;
			}
		}

		private const int kSharedResourceLifetime = 30;

		private static RenderGraphResourceRegistry m_CurrentRegistry;

		private RenderGraphResourcesData[] m_RenderGraphResources = new RenderGraphResourcesData[2];

		private global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListResource> m_RendererListResources = new global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListResource>();

		private RenderGraphDebugParams m_RenderGraphDebug;

		private RenderGraphLogger m_ResourceLogger = new RenderGraphLogger();

		private RenderGraphLogger m_FrameInformationLogger;

		private int m_CurrentFrameIndex;

		private int m_ExecutionCount;

		private global::UnityEngine.Rendering.RTHandle m_CurrentBackbuffer;

		private const int kInitialRendererListCount = 256;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.RendererList> m_ActiveRendererLists = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.RendererList>(256);

		internal static RenderGraphResourceRegistry current
		{
			get
			{
				return m_CurrentRegistry;
			}
			set
			{
				m_CurrentRegistry = value;
			}
		}

		internal global::UnityEngine.Rendering.RTHandle GetTexture(in TextureHandle handle)
		{
			if (!handle.IsValid())
			{
				return null;
			}
			TextureResource textureResource = GetTextureResource(in handle.handle);
			global::UnityEngine.Rendering.RTHandle graphicsResource = textureResource.graphicsResource;
			if (graphicsResource != null)
			{
				return graphicsResource;
			}
			if (textureResource.imported)
			{
				return null;
			}
			throw new global::System.InvalidOperationException("Trying to use a texture (" + textureResource.GetName() + ") that was already released or not yet created. Make sure you declare it for reading in your pass or you don't read it before it's been written to at least once.");
		}

		internal bool TextureNeedsFallback(in TextureHandle handle)
		{
			if (handle.IsValid())
			{
				return GetTextureResource(in handle.handle).NeedsFallBack();
			}
			return false;
		}

		internal global::UnityEngine.Rendering.RendererList GetRendererList(in RendererListHandle handle)
		{
			RendererListHandle rendererListHandle = handle;
			if (rendererListHandle.IsValid())
			{
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListResource> rendererListResources = m_RendererListResources;
				if (rendererListResources.size <= rendererListHandle.handle)
				{
					return global::UnityEngine.Rendering.RendererList.nullRendererList;
				}
				return rendererListResources[rendererListHandle.handle].rendererList;
			}
			return global::UnityEngine.Rendering.RendererList.nullRendererList;
		}

		internal global::UnityEngine.ComputeBuffer GetComputeBuffer(in ComputeBufferHandle handle)
		{
			if (handle.IsValid())
			{
				global::UnityEngine.ComputeBuffer graphicsResource = GetComputeBufferResource(in handle.handle).graphicsResource;
				if (graphicsResource != null)
				{
					return graphicsResource;
				}
				throw new global::System.InvalidOperationException("Trying to use a compute buffer ({bufferResource.GetName()}) that was already released or not yet created. Make sure you declare it for reading in your pass or you don't read it before it's been written to at least once.");
			}
			return null;
		}

		private RenderGraphResourceRegistry()
		{
		}

		internal RenderGraphResourceRegistry(RenderGraphDebugParams renderGraphDebug, RenderGraphLogger frameInformationLogger)
		{
			m_RenderGraphDebug = renderGraphDebug;
			m_FrameInformationLogger = frameInformationLogger;
			RenderGraphResourcesData[] renderGraphResources = m_RenderGraphResources;
			long num = 0L;
			bool flag = true;
			while (true)
			{
				RenderGraphResourcesData renderGraphResourcesData = new RenderGraphResourcesData();
				if (renderGraphResources == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (renderGraphResourcesData != null)
				{
					object obj = renderGraphResourcesData;
					if (((!renderGraphResources.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				renderGraphResources[(nint)num] = renderGraphResourcesData;
				renderGraphResources = m_RenderGraphResources;
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
			renderGraphResources[0].createResourceCallback = CreateTextureCallback;
			m_RenderGraphResources[0].releaseResourceCallback = ReleaseTextureCallback;
			m_RenderGraphResources[0].pool = new TexturePool();
			m_RenderGraphResources[1].pool = new ComputeBufferPool();
		}

		internal void BeginRenderGraph(int executionCount)
		{
			m_ExecutionCount = executionCount;
			ResourceHandle.NewFrame(executionCount);
			if (m_RenderGraphDebug.enableLogging)
			{
				m_ResourceLogger.Initialize("RenderGraph Resources");
			}
		}

		internal void BeginExecute(int currentFrameIndex)
		{
			m_CurrentFrameIndex = currentFrameIndex;
			ManageSharedRenderGraphResources();
			m_CurrentRegistry = this;
		}

		internal void EndExecute()
		{
			m_CurrentRegistry = null;
		}

		private void CheckHandleValidity(in ResourceHandle res)
		{
			CheckHandleValidity(res.type, (ushort)res.index);
		}

		private void CheckHandleValidity(RenderGraphResourceType type, int index)
		{
			if (m_RenderGraphResources[(int)type].resourceArray.size > index)
			{
				return;
			}
			throw new global::System.ArgumentException($"Trying to access resource of type {type} with an invalid resource index {index}");
		}

		internal void IncrementWriteCount(in ResourceHandle res)
		{
			CheckHandleValidity(in res);
			ResourceHandle resourceHandle = res;
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.IRenderGraphResource> resourceArray = m_RenderGraphResources[resourceHandle.iType].resourceArray;
			if (resourceArray == null)
			{
				throw new global::System.NullReferenceException();
			}
			resourceArray[(ushort)res.index].IncrementWriteCount();
		}

		internal string GetRenderGraphResourceName(in ResourceHandle res)
		{
			CheckHandleValidity(in res);
			ResourceHandle resourceHandle = res;
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.IRenderGraphResource> resourceArray = m_RenderGraphResources[resourceHandle.iType].resourceArray;
			if (resourceArray == null)
			{
				throw new global::System.NullReferenceException();
			}
			return resourceArray[(ushort)res.index].GetName();
		}

		internal string GetRenderGraphResourceName(RenderGraphResourceType type, int index)
		{
			CheckHandleValidity(type, index);
			return m_RenderGraphResources[(int)type].resourceArray[index].GetName();
		}

		internal bool IsRenderGraphResourceImported(in ResourceHandle res)
		{
			CheckHandleValidity(in res);
			ResourceHandle resourceHandle = res;
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.IRenderGraphResource> resourceArray = m_RenderGraphResources[resourceHandle.iType].resourceArray;
			if (resourceArray == null)
			{
				throw new global::System.NullReferenceException();
			}
			return resourceArray[(ushort)res.index].imported;
		}

		internal bool IsRenderGraphResourceShared(RenderGraphResourceType type, int index)
		{
			CheckHandleValidity(type, index);
			return m_RenderGraphResources[(int)type].sharedResourcesCount > index;
		}

		internal bool IsGraphicsResourceCreated(in ResourceHandle res)
		{
			CheckHandleValidity(in res);
			ResourceHandle resourceHandle = res;
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.IRenderGraphResource> resourceArray = m_RenderGraphResources[resourceHandle.iType].resourceArray;
			if (resourceArray == null)
			{
				throw new global::System.NullReferenceException();
			}
			return resourceArray[(ushort)res.index].IsCreated();
		}

		internal bool IsRendererListCreated(in RendererListHandle res)
		{
			return m_RendererListResources[res.handle].rendererList.isValid;
		}

		internal bool IsRenderGraphResourceImported(RenderGraphResourceType type, int index)
		{
			CheckHandleValidity(type, index);
			return m_RenderGraphResources[(int)type].resourceArray[index].imported;
		}

		internal int GetRenderGraphResourceTransientIndex(in ResourceHandle res)
		{
			CheckHandleValidity(in res);
			ResourceHandle resourceHandle = res;
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.IRenderGraphResource> resourceArray = m_RenderGraphResources[resourceHandle.iType].resourceArray;
			if (resourceArray == null)
			{
				throw new global::System.NullReferenceException();
			}
			return resourceArray[(ushort)res.index].transientPassIndex;
		}

		internal TextureHandle ImportTexture(global::UnityEngine.Rendering.RTHandle rt)
		{
			int handle = m_RenderGraphResources[0].AddNewRenderGraphResource<TextureResource>(out var outRes);
			outRes.graphicsResource = rt;
			outRes.imported = true;
			TextureHandle textureHandle = default;
			return new TextureHandle(handle);
		}

		internal TextureHandle CreateSharedTexture(in TextureDesc desc, bool explicitRelease)
		{
			RenderGraphResourcesData renderGraphResourcesData = m_RenderGraphResources[0];
			int sharedResourcesCount = renderGraphResourcesData.sharedResourcesCount;
			if (sharedResourcesCount >= 1)
			{
				int num = 0;
				while (true)
				{
					if (renderGraphResourcesData.resourceArray[num].shared)
					{
						if (sharedResourcesCount == num + 1)
						{
							break;
						}
						num++;
						continue;
					}
					IRenderGraphResource renderGraphResource = renderGraphResourcesData.resourceArray[num];
					if (renderGraphResource != null)
					{
						bool flag = renderGraphResource is TextureResource;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						TextureResource textureResource = renderGraphResource as TextureResource;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					if (!(renderGraphResource is TextureResource textureResource2))
					{
						break;
					}
					textureResource2.imported = true;
					textureResource2.shared = true;
					textureResource2.sharedExplicitRelease = explicitRelease;
					textureResource2.desc = desc;
					TextureHandle textureHandle = default;
					return new TextureHandle(num, shared: true);
				}
			}
			int handle = m_RenderGraphResources[0].AddNewRenderGraphResource<TextureResource>(out var outRes, pooledResource: false);
			renderGraphResourcesData.sharedResourcesCount++;
			outRes.imported = true;
			outRes.shared = true;
			outRes.sharedExplicitRelease = explicitRelease;
			TextureDesc desc2 = desc;
			outRes.desc = desc2;
			TextureHandle textureHandle2 = default;
			return new TextureHandle(handle, shared: true);
		}

		internal void RefreshSharedTextureDesc(TextureHandle texture, in TextureDesc desc)
		{
			if (IsRenderGraphResourceShared(RenderGraphResourceType.Texture, texture.handle))
			{
				TextureResource textureResource = GetTextureResource((ResourceHandle)texture.handle);
				textureResource.ReleaseGraphicsResource();
				textureResource.desc = desc;
				return;
			}
			throw new global::System.InvalidOperationException($"Trying to refresh texture {texture} that is not a shared resource.");
		}

		internal void ReleaseSharedTexture(TextureHandle texture)
		{
			RenderGraphResourcesData renderGraphResourcesData = m_RenderGraphResources[0];
			if ((int)texture.handle < renderGraphResourcesData.sharedResourcesCount)
			{
				int num = texture.handle;
				if (num == renderGraphResourcesData.sharedResourcesCount + -1)
				{
					renderGraphResourcesData.sharedResourcesCount = num;
				}
				TextureResource textureResource = GetTextureResource((ResourceHandle)texture.handle);
				textureResource.ReleaseGraphicsResource();
				textureResource.Reset(null);
				return;
			}
			throw new global::System.InvalidOperationException("Tried to release a non shared texture.");
		}

		internal TextureHandle ImportBackbuffer(global::UnityEngine.Rendering.RenderTargetIdentifier rt)
		{
			global::UnityEngine.Rendering.RTHandle currentBackbuffer = m_CurrentBackbuffer;
			if (currentBackbuffer != null)
			{
				currentBackbuffer.SetTexture(rt);
			}
			else
			{
				m_CurrentBackbuffer = global::UnityEngine.Rendering.RTHandles.Alloc(rt, "Backbuffer");
			}
			int handle = m_RenderGraphResources[0].AddNewRenderGraphResource<TextureResource>(out var outRes);
			global::UnityEngine.Rendering.RTHandle currentBackbuffer2 = m_CurrentBackbuffer;
			outRes.graphicsResource = currentBackbuffer2;
			outRes.imported = true;
			TextureHandle textureHandle = default;
			return new TextureHandle(handle);
		}

		internal TextureHandle CreateTexture(in TextureDesc desc, int transientPassIndex = -1)
		{
			int handle = m_RenderGraphResources[0].AddNewRenderGraphResource<TextureResource>(out var outRes);
			TextureDesc desc2 = desc;
			outRes.desc = desc2;
			outRes.transientPassIndex = transientPassIndex;
			bool fallBackToBlackTexture = desc.fallBackToBlackTexture;
			outRes.requestFallBack = fallBackToBlackTexture;
			TextureHandle textureHandle = default;
			return new TextureHandle(handle);
		}

		internal int GetResourceCount(RenderGraphResourceType type)
		{
			return m_RenderGraphResources[(int)type].resourceArray.size;
		}

		internal int GetTextureResourceCount()
		{
			return GetResourceCount(RenderGraphResourceType.Texture);
		}

		internal TextureResource GetTextureResource(in ResourceHandle handle)
		{
			IRenderGraphResource renderGraphResource = m_RenderGraphResources[0].resourceArray[handle];
			if (renderGraphResource != null)
			{
				if (!(renderGraphResource is TextureResource))
				{
					return null;
				}
				return renderGraphResource as TextureResource;
			}
			return null;
		}

		internal TextureDesc GetTextureResourceDesc(in ResourceHandle handle)
		{
			return (m_RenderGraphResources[0].resourceArray[handle] as TextureResource).desc;
		}

		internal RendererListHandle CreateRendererList(in global::UnityEngine.Rendering.RendererUtils.RendererListDesc desc)
		{
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListResource> rendererListResources = m_RendererListResources;
			global::UnityEngine.Rendering.RendererUtils.RendererListDesc desc2 = desc;
			return new RendererListHandle(rendererListResources.Add(new RendererListResource
			{
				desc = desc2
			}));
		}

		internal ComputeBufferHandle ImportComputeBuffer(global::UnityEngine.ComputeBuffer computeBuffer)
		{
			int value = m_RenderGraphResources[1].AddNewRenderGraphResource<ComputeBufferResource>(out var outRes);
			outRes.graphicsResource = computeBuffer;
			outRes.imported = true;
			ResourceHandle resourceHandle = default;
			resourceHandle = new ResourceHandle(value, RenderGraphResourceType.ComputeBuffer, shared: false);
			return new ComputeBufferHandle
			{
				handle = resourceHandle
			};
		}

		internal ComputeBufferHandle CreateComputeBuffer(in ComputeBufferDesc desc, int transientPassIndex = -1)
		{
			int value = m_RenderGraphResources[1].AddNewRenderGraphResource<ComputeBufferResource>(out var outRes);
			ComputeBufferDesc desc2 = desc;
			outRes.desc = desc2;
			outRes.transientPassIndex = transientPassIndex;
			ResourceHandle resourceHandle = default;
			resourceHandle = new ResourceHandle(value, RenderGraphResourceType.ComputeBuffer, shared: false);
			return new ComputeBufferHandle
			{
				handle = resourceHandle
			};
		}

		internal ComputeBufferDesc GetComputeBufferResourceDesc(in ResourceHandle handle)
		{
			return (m_RenderGraphResources[1].resourceArray[handle] as ComputeBufferResource).desc;
		}

		internal int GetComputeBufferResourceCount()
		{
			return GetResourceCount(RenderGraphResourceType.ComputeBuffer);
		}

		private ComputeBufferResource GetComputeBufferResource(in ResourceHandle handle)
		{
			IRenderGraphResource renderGraphResource = m_RenderGraphResources[1].resourceArray[handle];
			if (renderGraphResource != null)
			{
				if (!(renderGraphResource is ComputeBufferResource))
				{
					return null;
				}
				return renderGraphResource as ComputeBufferResource;
			}
			return null;
		}

		internal void UpdateSharedResourceLastFrameIndex(int type, int index)
		{
			m_RenderGraphResources[type].resourceArray[index].sharedResourceLastFrameUsed = m_ExecutionCount;
		}

		private void ManageSharedRenderGraphResources()
		{
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RenderGraphResourcesData renderGraphResourcesData = m_RenderGraphResources[(nint)num];
				if (renderGraphResourcesData.sharedResourcesCount >= 1)
				{
					int num3 = 0;
					while (true)
					{
						IRenderGraphResource renderGraphResource = m_RenderGraphResources[(nint)num].resourceArray[num3];
						bool flag = renderGraphResource.IsCreated();
						int sharedResourceLastFrameUsed = renderGraphResource.sharedResourceLastFrameUsed;
						int executionCount = m_ExecutionCount;
						if (!flag && sharedResourceLastFrameUsed == executionCount)
						{
							renderGraphResource.CreateGraphicsResource(renderGraphResource.GetName());
						}
						else if (flag && sharedResourceLastFrameUsed + 30 < executionCount && !renderGraphResource.sharedExplicitRelease)
						{
							renderGraphResource.ReleaseGraphicsResource();
						}
						if (num3 + 1 >= renderGraphResourcesData.sharedResourcesCount)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 == 2)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		internal bool CreatePooledResource(RenderGraphContext rgContext, int type, int index)
		{
			bool? flag = null;
			flag = false;
			IRenderGraphResource renderGraphResource = m_RenderGraphResources[type].resourceArray[index];
			bool flag2;
			if (renderGraphResource.imported)
			{
				flag2 = flag == true;
			}
			else
			{
				renderGraphResource.CreatePooledGraphicsResource();
				if (m_RenderGraphDebug.enableLogging)
				{
					renderGraphResource.LogCreation(m_FrameInformationLogger);
				}
				ResourceCreateCallback createResourceCallback = m_RenderGraphResources[type].createResourceCallback;
				if (createResourceCallback == null)
				{
					flag2 = false;
				}
				else
				{
					bool value = createResourceCallback(rgContext, renderGraphResource);
					bool? flag3 = null;
					flag2 = new bool?(value) == true;
				}
			}
			return flag2;
		}

		internal bool CreatePooledResource(RenderGraphContext rgContext, ResourceHandle handle)
		{
			return CreatePooledResource(rgContext, ((ResourceHandle)handle).iType, (int)(handle.m_Value & 0xFFFF));
		}

		private bool CreateTextureCallback(RenderGraphContext rgContext, IRenderGraphResource res)
		{
			if (!(res is TextureResource))
			{
				throw new global::System.NullReferenceException();
			}
			TextureResource textureResource = res as TextureResource;
			if (textureResource.desc.fastMemoryDesc.inFastMemory)
			{
				textureResource.graphicsResource.SwitchToFastMemory(rgContext.cmd, textureResource.desc.fastMemoryDesc.residencyFraction, textureResource.desc.fastMemoryDesc.flags);
			}
			bool clearBuffer = textureResource.desc.clearBuffer;
			RenderGraphDebugParams renderGraphDebug = m_RenderGraphDebug;
			if (clearBuffer || renderGraphDebug.clearRenderTargetsAtCreation)
			{
				bool clearRenderTargetsAtCreation = renderGraphDebug.clearRenderTargetsAtCreation;
				global::UnityEngine.Rendering.CommandBuffer cmd = rgContext.cmd;
				global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get((!(clearBuffer | !clearRenderTargetsAtCreation)) ? RenderGraphProfileId.RenderGraphClearDebug : RenderGraphProfileId.RenderGraphClear);
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler);
				global::UnityEngine.Rendering.DepthBits depthBufferBits = textureResource.desc.depthBufferBits;
				float r;
				float g;
				float b;
				float a;
				if (clearBuffer | !clearRenderTargetsAtCreation)
				{
					r = textureResource.desc.clearColor.r;
					g = textureResource.desc.clearColor.g;
					b = textureResource.desc.clearColor.b;
					a = textureResource.desc.clearColor.a;
				}
				else
				{
					r = 1f;
					g = 0f;
					b = 1f;
					a = 1f;
				}
				global::UnityEngine.Rendering.CommandBuffer cmd2 = rgContext.cmd;
				global::UnityEngine.Rendering.RTHandle graphicsResource = textureResource.graphicsResource;
				try
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd2, graphicsResource, (depthBufferBits == global::UnityEngine.Rendering.DepthBits.None) ? global::UnityEngine.Rendering.ClearFlag.Color : global::UnityEngine.Rendering.ClearFlag.DepthStencil, new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					});
					return true;
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			return false;
		}

		internal void ReleasePooledResource(RenderGraphContext rgContext, int type, int index)
		{
			IRenderGraphResource renderGraphResource = m_RenderGraphResources[type].resourceArray[index];
			if (!renderGraphResource.imported)
			{
				m_RenderGraphResources[type].releaseResourceCallback?.Invoke(rgContext, renderGraphResource);
				if (m_RenderGraphDebug.enableLogging)
				{
					renderGraphResource.LogRelease(m_FrameInformationLogger);
				}
				renderGraphResource.ReleasePooledGraphicsResource(m_CurrentFrameIndex);
			}
		}

		internal void ReleasePooledResource(RenderGraphContext rgContext, ResourceHandle handle)
		{
			ReleasePooledResource(rgContext, ((ResourceHandle)handle).iType, (int)(handle.m_Value & 0xFFFF));
		}

		private void ReleaseTextureCallback(RenderGraphContext rgContext, IRenderGraphResource res)
		{
			TextureResource textureResource = ((res != null) ? (res as TextureResource) : null);
			if (!m_RenderGraphDebug.clearRenderTargetsAtRelease)
			{
				return;
			}
			global::UnityEngine.Rendering.CommandBuffer cmd = rgContext.cmd;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(RenderGraphProfileId.RenderGraphClearDebug);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(rgContext.cmd, textureResource.graphicsResource, (textureResource.desc.depthBufferBits == global::UnityEngine.Rendering.DepthBits.None) ? global::UnityEngine.Rendering.ClearFlag.Color : global::UnityEngine.Rendering.ClearFlag.DepthStencil, new global::UnityEngine.Color
				{
					r = 1f,
					b = 1f,
					a = 1f
				});
			}
		}

		private void ValidateTextureDesc(in TextureDesc desc)
		{
		}

		private void ValidateRendererListDesc(in global::UnityEngine.Rendering.RendererUtils.RendererListDesc desc)
		{
		}

		private void ValidateComputeBufferDesc(in ComputeBufferDesc desc)
		{
		}

		internal void CreateRendererLists(global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle> rendererLists, global::UnityEngine.Rendering.ScriptableRenderContext context, bool manualDispatch = false)
		{
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			m_ActiveRendererLists.Clear();
			foreach (RendererListHandle rendererList in rendererLists)
			{
				ref RendererListResource reference = ref m_RendererListResources[rendererList.handle];
				global::UnityEngine.Rendering.RendererList item = (reference.rendererList = scriptableRenderContext.CreateRendererList(reference.desc));
				m_ActiveRendererLists.Add(item);
			}
			if (manualDispatch)
			{
				scriptableRenderContext.PrepareRendererListsAsync(m_ActiveRendererLists);
			}
		}

		internal void Clear(bool onException)
		{
			LogResources();
			long num = 0L;
			bool flag = true;
			while (true)
			{
				m_RenderGraphResources[(nint)num].Clear(onException, m_CurrentFrameIndex);
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
			m_RendererListResources.Clear();
			m_ActiveRendererLists.Clear();
		}

		internal void PurgeUnusedGraphicsResources()
		{
			long num = 0L;
			bool flag = true;
			while (true)
			{
				m_RenderGraphResources[(nint)num].pool.PurgeUnusedResources(m_CurrentFrameIndex);
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
		}

		internal void Cleanup()
		{
			long num = 0L;
			bool flag = true;
			while (true)
			{
				m_RenderGraphResources[(nint)num].Cleanup();
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
			global::UnityEngine.Rendering.RTHandles.Release(m_CurrentBackbuffer);
		}

		internal void FlushLogs()
		{
			global::UnityEngine.Debug.Log(m_ResourceLogger.GetAllLogs());
		}

		private void LogResources()
		{
			if (!m_RenderGraphDebug.enableLogging)
			{
				return;
			}
			m_ResourceLogger.LogLine("==== Allocated Resources ====\n");
			long num = 0L;
			bool flag = true;
			while (true)
			{
				m_RenderGraphResources[(nint)num].pool.LogResources(m_ResourceLogger);
				m_ResourceLogger.LogLine("");
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
		}
	}
}
