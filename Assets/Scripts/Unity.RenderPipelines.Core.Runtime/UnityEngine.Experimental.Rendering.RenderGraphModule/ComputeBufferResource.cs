using System;
using System.Diagnostics;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[global::System.Diagnostics.DebuggerDisplayAttribute("ComputeBufferResource ({desc.name})")]
	internal class ComputeBufferResource : RenderGraphResource<ComputeBufferDesc, global::UnityEngine.ComputeBuffer>
	{
		public override string GetName()
		{
			return imported ? "ImportedComputeBuffer" : desc.name;
		}

		public override void CreatePooledGraphicsResource()
		{
			global::UnityEngine.Rendering.HashFNV1A32 hashFNV1A = global::UnityEngine.Rendering.HashFNV1A32.Create();
			if (graphicsResource == null)
			{
				IRenderGraphResourcePool pool = m_Pool;
				if (!(pool is ComputeBufferPool))
				{
					throw new global::System.NullReferenceException();
				}
				ComputeBufferPool computeBufferPool = pool as ComputeBufferPool;
				int count = desc.count;
				int stride = desc.stride;
				global::UnityEngine.ComputeBufferType type = desc.type;
				if (!computeBufferPool.TryGetResource((((((count ^ hashFNV1A.value) * 16777619) ^ stride) * 16777619) ^ (int)type) * 16777619, out graphicsResource))
				{
					CreateGraphicsResource(desc.name);
				}
				int hash = (((((count ^ hashFNV1A.value) * 16777619) ^ stride) * 16777619) ^ (int)type) * 16777619;
				global::UnityEngine.ComputeBuffer value = graphicsResource;
				cachedHash = hash;
				computeBufferPool.RegisterFrameAllocation(hash, value);
				graphicsResource.name = desc.name;
				return;
			}
			throw new global::System.InvalidOperationException($"ComputeBufferResource: Trying to create an already created resource ({GetName()}). Resource was probably declared for writing more than once in the same pass.");
		}

		public override void ReleasePooledGraphicsResource(int frameIndex)
		{
			global::UnityEngine.ComputeBuffer computeBuffer = graphicsResource;
			if (computeBuffer != null)
			{
				IRenderGraphResourcePool pool = m_Pool;
				if (pool != null)
				{
					if (!(pool is ComputeBufferPool))
					{
						Reset(null);
						return;
					}
					ComputeBufferPool computeBufferPool = pool as ComputeBufferPool;
					computeBufferPool.ReleaseResource(cachedHash, computeBuffer, frameIndex);
					computeBufferPool.UnregisterFrameAllocation(cachedHash, graphicsResource);
				}
				Reset(null);
				return;
			}
			throw new global::System.InvalidOperationException("ComputeBufferResource: Tried to release a resource (" + GetName() + ") that was never created. Check that there is at least one pass writing to it first.");
		}

		public override void CreateGraphicsResource(string name = "")
		{
			graphicsResource = new global::UnityEngine.ComputeBuffer(desc.count, desc.stride, desc.type);
			graphicsResource.name = ((name == "") ? $"RenderGraphComputeBuffer_{desc.count}_{desc.stride}_{desc.type}" : name);
		}

		public override void ReleaseGraphicsResource()
		{
			graphicsResource?.Release();
			base.ReleaseGraphicsResource();
		}

		public override void LogCreation(RenderGraphLogger logger)
		{
			logger.LogLine("Created ComputeBuffer: " + desc.name);
		}

		public override void LogRelease(RenderGraphLogger logger)
		{
			logger.LogLine("Released ComputeBuffer: " + desc.name);
		}
	}
}
