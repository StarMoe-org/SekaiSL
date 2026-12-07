using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[global::System.Diagnostics.DebuggerDisplayAttribute("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
	internal abstract class RenderGraphPass
	{
		public string name { get; protected set; }

		public int index { get; protected set; }

		public global::UnityEngine.Rendering.ProfilingSampler customSampler { get; protected set; }

		public bool enableAsyncCompute { get; protected set; }

		public bool allowPassCulling { get; protected set; }

		public TextureHandle depthBuffer { get; protected set; }

		public TextureHandle[] colorBuffers { get; protected set; } = new TextureHandle[RenderGraph.kMaxMRTCount];

		public int colorBufferMaxIndex { get; protected set; } = -1;

		public global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] resourceReadLists = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[2];

		public global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] resourceWriteLists = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[2];

		public global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] transientResourceList = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[2];

		public global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle> usedRendererListList = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle>();

		public int refCount { get; protected set; }

		public bool generateDebugData { get; protected set; }

		public bool allowRendererListCulling { get; protected set; }

		public RenderFunc<PassData> GetExecuteDelegate<PassData>() where PassData : class, new()
		{
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(this is RenderGraphPass<PassData>))
			{
				throw new global::System.InvalidCastException();
			}
			RenderGraphPass<PassData> renderGraphPass = this as RenderGraphPass<PassData>;
			if (!(this is RenderGraphPass<PassData>))
			{
				throw new global::System.InvalidCastException();
			}
			return renderGraphPass.renderFunc;
		}

		public abstract void Execute(RenderGraphContext renderGraphContext);

		public abstract void Release(RenderGraphObjectPool pool);

		public abstract bool HasRenderFunc();

		public RenderGraphPass()
		{
			long num = 0L;
			bool flag = true;
			while (true)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] array = resourceReadLists;
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle> list = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>();
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (list != null)
				{
					object obj = list;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num] = list;
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] array2 = resourceWriteLists;
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>();
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (list2 != null)
				{
					object obj2 = list2;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array2[(nint)num] = list2;
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] array3 = transientResourceList;
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>();
				if (array3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (list3 != null)
				{
					object obj3 = list3;
					if (((!array3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array3[(nint)num] = list3;
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
		}

		public void Clear()
		{
			name = "";
			customSampler = null;
			index = -1;
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] array = resourceReadLists;
			long num = 0L;
			bool flag = true;
			while (true)
			{
				array[(nint)num].Clear();
				resourceWriteLists[(nint)num].Clear();
				transientResourceList[(nint)num].Clear();
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
			usedRendererListList.Clear();
			enableAsyncCompute = false;
			allowPassCulling = true;
			generateDebugData = true;
			allowRendererListCulling = true;
			colorBufferMaxIndex = -1;
			refCount = 0;
			depthBuffer = TextureHandle.nullHandle;
			for (long num2 = 0L; num2 < RenderGraph.kMaxMRTCount; num2++)
			{
				colorBuffers[(nint)num2] = TextureHandle.nullHandle;
			}
		}

		public void AddResourceWrite(in ResourceHandle res)
		{
			ResourceHandle resourceHandle = res;
			resourceWriteLists[resourceHandle.iType].Add(res);
		}

		public void AddResourceRead(in ResourceHandle res)
		{
			ResourceHandle resourceHandle = res;
			resourceReadLists[resourceHandle.iType].Add(res);
		}

		public void AddTransientResource(in ResourceHandle res)
		{
			ResourceHandle resourceHandle = res;
			transientResourceList[resourceHandle.iType].Add(res);
		}

		public void UseRendererList(RendererListHandle rendererList)
		{
			usedRendererListList.Add(rendererList);
		}

		public void EnableAsyncCompute(bool value)
		{
			enableAsyncCompute = value;
		}

		public void AllowPassCulling(bool value)
		{
			allowPassCulling = value;
		}

		public void AllowRendererListCulling(bool value)
		{
			allowRendererListCulling = value;
		}

		public void GenerateDebugData(bool value)
		{
			generateDebugData = value;
		}

		public void SetColorBuffer(TextureHandle resource, int index)
		{
			int num = global::System.Math.Max(colorBufferMaxIndex, index);
			TextureHandle[] array = colorBuffers;
			colorBufferMaxIndex = num;
			array[index] = resource;
			AddResourceWrite((ResourceHandle)resource.handle);
		}

		public void SetDepthBuffer(TextureHandle resource, DepthAccess flags)
		{
			depthBuffer = resource;
			if ((flags & DepthAccess.Read) != 0)
			{
				AddResourceRead((ResourceHandle)resource.handle);
			}
			if ((((uint)flags >> 1) & 1) << 1 != 0)
			{
				AddResourceWrite((ResourceHandle)resource.handle);
			}
		}
	}
	[global::System.Diagnostics.DebuggerDisplayAttribute("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
	internal sealed class RenderGraphPass<PassData> : RenderGraphPass where PassData : class, new()
	{
		internal PassData data;

		internal RenderFunc<PassData> renderFunc;

		public override void Execute(RenderGraphContext renderGraphContext)
		{
			GetExecuteDelegate<PassData>()(data, renderGraphContext);
		}

		public void Initialize(int passIndex, PassData passData, string passName, global::UnityEngine.Rendering.ProfilingSampler sampler)
		{
			Clear();
			index = passIndex;
			data = passData;
			name = passName;
			customSampler = sampler;
		}

		public override void Release(RenderGraphObjectPool pool)
		{
			Clear();
			pool.Release(data);
			data = null;
			renderFunc = null;
			pool.Release(this);
		}

		public override bool HasRenderFunc()
		{
			return renderFunc != null;
		}
	}
}
