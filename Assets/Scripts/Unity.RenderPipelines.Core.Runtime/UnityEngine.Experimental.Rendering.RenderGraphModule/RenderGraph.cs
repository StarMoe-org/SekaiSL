using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public class RenderGraph
	{
		internal struct CompiledResourceInfo
		{
			public global::System.Collections.Generic.List<int> producers;

			public global::System.Collections.Generic.List<int> consumers;

			public int refCount;

			public bool imported;

			public void Reset()
			{
				if (producers == null)
				{
					producers = new global::System.Collections.Generic.List<int>();
				}
				if (consumers == null)
				{
					consumers = new global::System.Collections.Generic.List<int>();
				}
				producers.Clear();
				consumers.Clear();
				refCount = 0;
				imported = false;
			}
		}

		[global::System.Diagnostics.DebuggerDisplayAttribute("RenderPass: {pass.name} (Index:{pass.index} Async:{enableAsyncCompute})")]
		internal struct CompiledPassInfo
		{
			public RenderGraphPass pass;

			public global::System.Collections.Generic.List<int>[] resourceCreateList;

			public global::System.Collections.Generic.List<int>[] resourceReleaseList;

			public int refCount;

			public bool culled;

			public bool culledByRendererList;

			public bool hasSideEffect;

			public int syncToPassIndex;

			public int syncFromPassIndex;

			public bool needGraphicsFence;

			public global::UnityEngine.Rendering.GraphicsFence fence;

			public bool enableAsyncCompute;

			public bool allowPassCulling => pass.allowPassCulling;

			public void Reset(RenderGraphPass pass)
			{
				this.pass = pass;
				bool flag = pass.enableAsyncCompute;
				global::System.Collections.Generic.List<int>[] array = resourceCreateList;
				enableAsyncCompute = flag;
				if (array == null)
				{
					resourceCreateList = new global::System.Collections.Generic.List<int>[2];
					resourceReleaseList = new global::System.Collections.Generic.List<int>[2];
					long num = 0L;
					bool flag2 = true;
					while (true)
					{
						global::System.Collections.Generic.List<int>[] array2 = resourceCreateList;
						global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (list != null)
						{
							object obj = list;
							if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						array2[(nint)num] = list;
						global::System.Collections.Generic.List<int>[] array3 = resourceReleaseList;
						global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (list2 != null)
						{
							object obj2 = list2;
							if (((!array3.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						array3[(nint)num] = list2;
						if (!flag2)
						{
							break;
						}
						num = 1L;
						flag2 = false;
					}
					array = resourceCreateList;
				}
				long num2 = 0L;
				bool flag3 = true;
				while (true)
				{
					array[(nint)num2].Clear();
					resourceReleaseList[(nint)num2].Clear();
					if (!flag3)
					{
						break;
					}
					num2 = 1L;
					flag3 = false;
				}
				refCount = (refCount & 0xFFFFFF) | 0;
				culled = false;
				culledByRendererList = false;
				hasSideEffect = false;
				refCount = 0;
				syncToPassIndex = -1;
				syncFromPassIndex = -1;
				needGraphicsFence = false;
			}
		}

		internal class ProfilingScopePassData
		{
			public global::UnityEngine.Rendering.ProfilingSampler sampler;
		}

		internal delegate void OnGraphRegisteredDelegate(RenderGraph graph);

		internal delegate void OnExecutionRegisteredDelegate(RenderGraph graph, string executionName);

		public static readonly int kMaxMRTCount = 8;

		private RenderGraphResourceRegistry m_Resources;

		private RenderGraphObjectPool m_RenderGraphPool = new RenderGraphObjectPool();

		private global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass> m_RenderPasses = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass>(64);

		private global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle> m_RendererLists = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle>(32);

		private RenderGraphDebugParams m_DebugParameters = new RenderGraphDebugParams();

		private RenderGraphLogger m_FrameInformationLogger = new RenderGraphLogger();

		private RenderGraphDefaultResources m_DefaultResources = new RenderGraphDefaultResources();

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.ProfilingSampler> m_DefaultProfilingSamplers = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.ProfilingSampler>();

		private bool m_ExecutionExceptionWasRaised;

		private RenderGraphContext m_RenderGraphContext = new RenderGraphContext();

		private global::UnityEngine.Rendering.CommandBuffer m_PreviousCommandBuffer;

		private int m_CurrentImmediatePassIndex;

		private global::System.Collections.Generic.List<int>[] m_ImmediateModeResourceList = new global::System.Collections.Generic.List<int>[2];

		private global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>[] m_CompiledResourcesInfos = new global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>[2];

		private global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> m_CompiledPassInfos = new global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo>();

		private global::System.Collections.Generic.Stack<int> m_CullingStack = new global::System.Collections.Generic.Stack<int>();

		private int m_ExecutionCount;

		private int m_CurrentFrameIndex;

		private bool m_HasRenderGraphBegun;

		private string m_CurrentExecutionName;

		private bool m_RendererListCulling;

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData> m_DebugData = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData>();

		private static global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph> s_RegisteredGraphs = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph>();

		public string name { get; private set; } = "RenderGraph";

		internal static bool requireDebugData { get; set; } = false;

		public RenderGraphDefaultResources defaultResources => m_DefaultResources;

		internal static event OnGraphRegisteredDelegate onGraphRegistered;

		internal static event OnGraphRegisteredDelegate onGraphUnregistered;

		internal static event OnExecutionRegisteredDelegate onExecutionRegistered;

		internal static event OnExecutionRegisteredDelegate onExecutionUnregistered;

		public RenderGraph(string name = "RenderGraph")
		{
			this.name = name;
			m_Resources = new RenderGraphResourceRegistry(m_DebugParameters, m_FrameInformationLogger);
			long num = 0L;
			bool flag = true;
			while (true)
			{
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>[] compiledResourcesInfos = m_CompiledResourcesInfos;
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo> dynamicArray = new global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>();
				if (compiledResourcesInfos == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (dynamicArray != null)
				{
					object obj = dynamicArray;
					if (((!compiledResourcesInfos.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				compiledResourcesInfos[(nint)num] = dynamicArray;
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
			s_RegisteredGraphs.Add(this);
			RenderGraph.onGraphRegistered?.Invoke(this);
		}

		public void Cleanup()
		{
			m_Resources.Cleanup();
			m_DefaultResources.Cleanup();
			m_RenderGraphPool.Cleanup();
			bool flag = s_RegisteredGraphs.Remove(this);
			RenderGraph.onGraphUnregistered?.Invoke(this);
		}

		public void RegisterDebug(global::UnityEngine.Rendering.DebugUI.Panel panel = null)
		{
			m_DebugParameters.RegisterDebug(name, panel);
		}

		public void UnRegisterDebug()
		{
			m_DebugParameters.UnRegisterDebug(null);
		}

		public static global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph> GetRegisteredRenderGraphs()
		{
			return s_RegisteredGraphs;
		}

		internal RenderGraphDebugData GetDebugData(string executionName)
		{
			RenderGraphDebugData value;
			return (!m_DebugData.TryGetValue(executionName, out value)) ? null : value;
		}

		public void EndFrame()
		{
			m_Resources.PurgeUnusedGraphicsResources();
			RenderGraphDebugParams debugParameters = m_DebugParameters;
			if (debugParameters.logFrameInformation)
			{
				global::UnityEngine.Debug.Log(m_FrameInformationLogger.GetAllLogs());
				debugParameters = m_DebugParameters;
				debugParameters.logFrameInformation = false;
			}
			if (debugParameters.logResources)
			{
				m_Resources.FlushLogs();
				m_DebugParameters.logResources = false;
			}
		}

		public TextureHandle ImportTexture(global::UnityEngine.Rendering.RTHandle rt)
		{
			return m_Resources.ImportTexture(rt);
		}

		public TextureHandle ImportBackbuffer(global::UnityEngine.Rendering.RenderTargetIdentifier rt)
		{
			RenderGraphResourceRegistry resources = m_Resources;
			if (resources == null)
			{
				throw new global::System.NullReferenceException();
			}
			return resources.ImportBackbuffer(rt);
		}

		public TextureHandle CreateTexture(in TextureDesc desc)
		{
			return m_Resources.CreateTexture(in desc);
		}

		public TextureHandle CreateSharedTexture(in TextureDesc desc, bool explicitRelease = false)
		{
			if (!m_HasRenderGraphBegun)
			{
				return m_Resources.CreateSharedTexture(in desc, explicitRelease);
			}
			throw new global::System.InvalidOperationException("A shared texture can only be created outside of render graph execution.");
		}

		public void RefreshSharedTextureDesc(TextureHandle handle, in TextureDesc desc)
		{
			m_Resources.RefreshSharedTextureDesc(handle, in desc);
		}

		public void ReleaseSharedTexture(TextureHandle texture)
		{
			if (!m_HasRenderGraphBegun)
			{
				m_Resources.ReleaseSharedTexture(texture);
				return;
			}
			throw new global::System.InvalidOperationException("A shared texture can only be release outside of render graph execution.");
		}

		public TextureHandle CreateTexture(TextureHandle texture)
		{
			RenderGraphResourceRegistry resources = m_Resources;
			return resources.CreateTexture(resources.GetTextureResourceDesc((ResourceHandle)texture.handle));
		}

		public void CreateTextureIfInvalid(in TextureDesc desc, ref TextureHandle texture)
		{
			if (!texture.IsValid())
			{
				texture = m_Resources.CreateTexture(in desc);
			}
		}

		public TextureDesc GetTextureDesc(TextureHandle texture)
		{
			return m_Resources.GetTextureResourceDesc((ResourceHandle)texture.handle);
		}

		public RendererListHandle CreateRendererList(in global::UnityEngine.Rendering.RendererUtils.RendererListDesc desc)
		{
			return m_Resources.CreateRendererList(in desc);
		}

		public ComputeBufferHandle ImportComputeBuffer(global::UnityEngine.ComputeBuffer computeBuffer)
		{
			return m_Resources.ImportComputeBuffer(computeBuffer);
		}

		public ComputeBufferHandle CreateComputeBuffer(in ComputeBufferDesc desc)
		{
			return m_Resources.CreateComputeBuffer(in desc);
		}

		public ComputeBufferHandle CreateComputeBuffer(in ComputeBufferHandle computeBuffer)
		{
			RenderGraphResourceRegistry resources = m_Resources;
			return resources.CreateComputeBuffer(resources.GetComputeBufferResourceDesc(in computeBuffer.handle));
		}

		public ComputeBufferDesc GetComputeBufferDesc(in ComputeBufferHandle computeBuffer)
		{
			return m_Resources.GetComputeBufferResourceDesc(in computeBuffer.handle);
		}

		public RenderGraphBuilder AddRenderPass<PassData>(string passName, out PassData passData, global::UnityEngine.Rendering.ProfilingSampler sampler) where PassData : class, new()
		{
			RenderGraphPass<PassData> renderGraphPass = m_RenderGraphPool.Get<RenderGraphPass<PassData>>();
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass> renderPasses = m_RenderPasses;
			RenderGraphObjectPool renderGraphPool = m_RenderGraphPool;
			if (renderGraphPool == null)
			{
				throw new global::System.NullReferenceException();
			}
			renderGraphPass.Initialize(renderPasses.Count, renderGraphPool.Get<PassData>(), passName, sampler);
			passData = renderGraphPass.data;
			m_RenderPasses.Add(renderGraphPass);
			RenderGraphResourceRegistry resources = m_Resources;
			RenderGraphBuilder renderGraphBuilder = default;
			return new RenderGraphBuilder(renderGraphPass, resources, this);
		}

		public RenderGraphBuilder AddRenderPass<PassData>(string passName, out PassData passData) where PassData : class, new()
		{
			return AddRenderPass<PassData>(passName, out passData, GetDefaultProfilingSampler(passName));
		}

		public RenderGraphExecution RecordAndExecute(in RenderGraphParameters parameters)
		{
			m_CurrentFrameIndex = parameters.currentFrameIndex;
			string executionName = parameters.executionName;
			m_CurrentExecutionName = ((executionName != null) ? executionName : "RenderGraphExecution");
			int executionCount = m_ExecutionCount;
			m_HasRenderGraphBegun = true;
			bool rendererListCulling = parameters.rendererListCulling;
			RenderGraphResourceRegistry resources = m_Resources;
			m_ExecutionCount = executionCount + 1;
			m_RendererListCulling = rendererListCulling;
			resources.BeginRenderGraph(executionCount);
			if (m_DebugParameters.enableLogging)
			{
				m_FrameInformationLogger.Initialize(m_CurrentExecutionName);
			}
			m_DefaultResources.InitializeForRendering(this);
			m_RenderGraphContext.cmd = parameters.commandBuffer;
			m_RenderGraphContext.renderContext = parameters.scriptableRenderContext;
			m_RenderGraphContext.renderGraphPool = m_RenderGraphPool;
			m_RenderGraphContext.defaultResources = m_DefaultResources;
			if (m_DebugParameters.immediateMode)
			{
				LogFrameInformation();
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
				compiledPassInfos.Resize(compiledPassInfos.capacity);
				global::System.Collections.Generic.List<int>[] immediateModeResourceList = m_ImmediateModeResourceList;
				m_CurrentImmediatePassIndex = 0;
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					if ((uint)num >= (uint)immediateModeResourceList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (immediateModeResourceList[(nint)num2] == null)
					{
						global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
						if (list != null)
						{
							object obj = list;
							if (((!immediateModeResourceList.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						if ((uint)num >= (uint)immediateModeResourceList.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						immediateModeResourceList[(nint)num2] = list;
						immediateModeResourceList = m_ImmediateModeResourceList;
					}
					if ((uint)num >= (uint)immediateModeResourceList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					immediateModeResourceList[(nint)num2].Clear();
					if (num + 1 == 2)
					{
						break;
					}
					num++;
					num2++;
				}
				m_Resources.BeginExecute(m_CurrentFrameIndex);
			}
			return new RenderGraphExecution(this);
		}

		internal void Execute()
		{
			global::System.Exception ex;
			try
			{
				m_ExecutionExceptionWasRaised = false;
				if (m_RenderGraphContext.cmd == null)
				{
					throw new global::System.InvalidOperationException("RenderGraph.RecordAndExecute was not called before executing the render graph.");
				}
				if (m_DebugParameters.immediateMode)
				{
					ex = null;
				}
				else
				{
					LogFrameInformation();
					CompileRenderGraph();
					m_Resources.BeginExecute(m_CurrentFrameIndex);
					ExecuteRenderGraph();
					ex = null;
				}
			}
			catch (global::System.Exception exception)
			{
				try
				{
					global::UnityEngine.Debug.LogError("Render Graph Execution error");
					if (!m_ExecutionExceptionWasRaised)
					{
						global::UnityEngine.Debug.LogException(exception);
					}
				}
				catch (global::System.Exception ex2)
				{
					ex = ex2;
					goto end_IL_00c9;
				}
				m_ExecutionExceptionWasRaised = true;
				ex = null;
				end_IL_00c9:;
			}
			GenerateDebugData();
			if (m_DebugParameters.immediateMode)
			{
				ReleaseImmediateModeResources();
			}
			ClearCompiledGraph();
			m_Resources.EndExecute();
			InvalidateContext();
			m_HasRenderGraphBegun = false;
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		public void BeginProfilingSampler(global::UnityEngine.Rendering.ProfilingSampler sampler)
		{
			RenderGraphBuilder renderGraphBuilder = default;
			RenderGraphBuilder renderGraphBuilder2 = AddRenderPass<ProfilingScopePassData>("BeginProfile", out var passData, null);
			try
			{
				renderGraphBuilder = renderGraphBuilder2;
				passData.sampler = sampler;
				renderGraphBuilder2.AllowPassCulling(value: false);
				renderGraphBuilder2.GenerateDebugData(value: false);
				renderGraphBuilder.SetRenderFunc((ProfilingScopePassData data, RenderGraphContext ctx) =>
				{
					data.sampler.Begin(ctx.cmd);
				});
			}
			finally
			{
				renderGraphBuilder.Dispose(disposing: false);
			}
		}

		public void EndProfilingSampler(global::UnityEngine.Rendering.ProfilingSampler sampler)
		{
			RenderGraphBuilder renderGraphBuilder = default;
			RenderGraphBuilder renderGraphBuilder2 = AddRenderPass<ProfilingScopePassData>("EndProfile", out var passData, null);
			try
			{
				renderGraphBuilder = renderGraphBuilder2;
				passData.sampler = sampler;
				renderGraphBuilder2.AllowPassCulling(value: false);
				renderGraphBuilder2.GenerateDebugData(value: false);
				renderGraphBuilder.SetRenderFunc((ProfilingScopePassData data, RenderGraphContext ctx) =>
				{
					data.sampler.End(ctx.cmd);
				});
			}
			finally
			{
				renderGraphBuilder.Dispose(disposing: false);
			}
		}

		internal global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> GetCompiledPassInfos()
		{
			return m_CompiledPassInfos;
		}

		internal void ClearCompiledGraph()
		{
			ClearRenderPasses();
			m_Resources.Clear(m_ExecutionExceptionWasRaised);
			m_RendererLists.Clear();
			long num = 0L;
			bool flag = true;
			while (true)
			{
				m_CompiledResourcesInfos[(nint)num].Clear();
				if (!flag)
				{
					break;
				}
				num = 1L;
				flag = false;
			}
			m_CompiledPassInfos.Clear();
		}

		private void InvalidateContext()
		{
			m_RenderGraphContext.cmd = null;
			m_RenderGraphContext.renderGraphPool = null;
			m_RenderGraphContext.defaultResources = null;
		}

		internal void OnPassAdded(RenderGraphPass pass)
		{
			if (m_DebugParameters.immediateMode)
			{
				ExecuteCompiledPass(ref CompilePassImmediatly(pass), m_CurrentImmediatePassIndex + -1);
			}
		}

		private void InitResourceInfosData(global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo> resourceInfos, int count)
		{
			resourceInfos.Resize(count);
			if (resourceInfos.size < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				resourceInfos[num].Reset();
				if (num + 1 >= resourceInfos.size)
				{
					break;
				}
				num++;
			}
		}

		private void InitializeCompilationData()
		{
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>[] compiledResourcesInfos = m_CompiledResourcesInfos;
			InitResourceInfosData(compiledResourcesInfos[0], m_Resources.GetResourceCount(RenderGraphResourceType.Texture));
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>[] compiledResourcesInfos2 = m_CompiledResourcesInfos;
			int num = compiledResourcesInfos2.Length;
			InitResourceInfosData(compiledResourcesInfos2[1], m_Resources.GetResourceCount(RenderGraphResourceType.ComputeBuffer));
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass> renderPasses = m_RenderPasses;
			m_CompiledPassInfos.Resize(renderPasses.Count);
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
			for (int num2 = 0; num2 < compiledPassInfos.size; num2++)
			{
				compiledPassInfos[num2].Reset(m_RenderPasses[num2]);
				compiledPassInfos = m_CompiledPassInfos;
			}
		}

		private void CountReferences()
		{
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
			for (int num = 0; num < compiledPassInfos.size; num++)
			{
				ref CompiledPassInfo reference = ref compiledPassInfos[num];
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					foreach (ResourceHandle item in reference.pass.resourceReadLists[(nint)num2])
					{
						ref CompiledResourceInfo reference2 = ref m_CompiledResourcesInfos[(nint)num2][item];
						bool imported = m_Resources.IsRenderGraphResourceImported(item);
						global::System.Collections.Generic.List<int> consumers = reference2.consumers;
						reference2.imported = imported;
						consumers.Add(num);
						reference2.refCount++;
					}
					foreach (ResourceHandle item2 in reference.pass.resourceWriteLists[(nint)num2])
					{
						ref CompiledResourceInfo reference3 = ref m_CompiledResourcesInfos[(nint)num2][item2];
						bool imported2 = m_Resources.IsRenderGraphResourceImported(item2);
						global::System.Collections.Generic.List<int> producers = reference3.producers;
						reference3.imported = imported2;
						producers.Add(num);
						bool imported3 = reference3.imported;
						int refCount = reference.refCount;
						reference.hasSideEffect = imported3;
						reference.refCount = refCount + 1;
					}
					foreach (ResourceHandle item3 in reference.pass.transientResourceList[(nint)num2])
					{
						int index = item3;
						ref CompiledResourceInfo reference4 = ref m_CompiledResourcesInfos[(nint)num2][index];
						int refCount2 = reference4.refCount;
						global::System.Collections.Generic.List<int> consumers2 = reference4.consumers;
						reference4.refCount = refCount2 + 1;
						consumers2.Add(num);
						reference4.producers.Add(num);
					}
					if (num3 + 1 == 2)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				compiledPassInfos = m_CompiledPassInfos;
			}
		}

		private void CullUnusedPasses()
		{
			RenderGraphDebugParams debugParameters = m_DebugParameters;
			if (debugParameters.disablePassCulling)
			{
				if (debugParameters.enableLogging)
				{
					m_FrameInformationLogger.LogLine("- Pass Culling Disabled -\n");
				}
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>[] compiledResourcesInfos = m_CompiledResourcesInfos;
				if ((uint)num >= (uint)compiledResourcesInfos.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Stack<int> cullingStack = m_CullingStack;
				if (cullingStack == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo> dynamicArray = compiledResourcesInfos[(nint)num2];
				cullingStack.Clear();
				if (dynamicArray.size >= 1)
				{
					int num3 = 0;
					while (true)
					{
						if (dynamicArray[num3].refCount == 0)
						{
							m_CullingStack.Push(num3);
						}
						if (num3 + 1 >= dynamicArray.size)
						{
							break;
						}
						num3++;
					}
				}
				while (true)
				{
					global::System.Collections.Generic.Stack<int> cullingStack2 = m_CullingStack;
					if (cullingStack2.Count == 0)
					{
						break;
					}
					foreach (int producer in dynamicArray[cullingStack2.Pop()].producers)
					{
						ref CompiledPassInfo reference = ref m_CompiledPassInfos[producer];
						int refCount = reference.refCount;
						reference.refCount = refCount + -1;
						if (refCount != 1 || reference.hasSideEffect)
						{
							continue;
						}
						RenderGraphPass pass = reference.pass;
						if (!pass.allowPassCulling)
						{
							continue;
						}
						reference.culled = true;
						foreach (ResourceHandle item in pass.resourceReadLists[(nint)num2])
						{
							ref CompiledResourceInfo reference2 = ref dynamicArray[item];
							int refCount2 = reference2.refCount;
							reference2.refCount = refCount2 + -1;
							if (refCount2 == 1)
							{
								m_CullingStack.Push(item);
							}
						}
					}
				}
				if (num + 1 == 2)
				{
					break;
				}
				num2 = (uint)(num + 1);
				num++;
			}
			LogCulledPasses();
		}

		private void UpdatePassSynchronization(ref CompiledPassInfo currentPassInfo, ref CompiledPassInfo producerPassInfo, int currentPassIndex, int lastProducer, ref int intLastSyncIndex)
		{
			currentPassInfo.syncToPassIndex = lastProducer;
			intLastSyncIndex = lastProducer;
			int syncFromPassIndex = producerPassInfo.syncFromPassIndex;
			producerPassInfo.needGraphicsFence = true;
			if (syncFromPassIndex == -1)
			{
				producerPassInfo.syncFromPassIndex = currentPassIndex;
			}
		}

		private void UpdateResourceSynchronization(ref int lastGraphicsPipeSync, ref int lastComputePipeSync, int currentPassIndex, in CompiledResourceInfo resource)
		{
			int latestProducerIndex = GetLatestProducerIndex(currentPassIndex, in resource);
			if (latestProducerIndex == -1)
			{
				return;
			}
			ref CompiledPassInfo reference = ref m_CompiledPassInfos[currentPassIndex];
			bool enableAsyncCompute = m_CompiledPassInfos[latestProducerIndex].enableAsyncCompute;
			bool enableAsyncCompute2 = reference.enableAsyncCompute;
			if (enableAsyncCompute == enableAsyncCompute2)
			{
				return;
			}
			CompiledPassInfo reference2Holder = default;
			ref CompiledPassInfo reference2 = ref reference2Holder;
			int syncFromPassIndex;
			if (enableAsyncCompute2)
			{
				if (latestProducerIndex <= lastGraphicsPipeSync)
				{
					return;
				}
				reference2 = ref m_CompiledPassInfos[latestProducerIndex];
				reference.syncToPassIndex = latestProducerIndex;
				lastGraphicsPipeSync = latestProducerIndex;
				syncFromPassIndex = reference2.syncFromPassIndex;
				reference2.needGraphicsFence = true;
			}
			else
			{
				if (latestProducerIndex <= lastComputePipeSync)
				{
					return;
				}
				reference2 = ref m_CompiledPassInfos[latestProducerIndex];
				reference.syncToPassIndex = latestProducerIndex;
				lastComputePipeSync = latestProducerIndex;
				syncFromPassIndex = reference2.syncFromPassIndex;
				reference2.needGraphicsFence = true;
			}
			if (syncFromPassIndex == -1)
			{
				reference2.syncFromPassIndex = currentPassIndex;
			}
		}

		private int GetFirstValidConsumerIndex(int passIndex, in CompiledResourceInfo info)
		{
			foreach (int consumer in info.consumers)
			{
				if (consumer <= passIndex || m_CompiledPassInfos[consumer].culled)
				{
					continue;
				}
				return consumer;
			}
			return -1;
		}

		private int FindTextureProducer(int consumerPass, in CompiledResourceInfo info, out int index)
		{
			index = 0;
			global::System.Collections.Generic.List<int> producers = info.producers;
			int result;
			if (producers.Count >= 1)
			{
				int index2 = 0;
				result = 0;
				while (true)
				{
					int num = producers[index2];
					if (m_CompiledPassInfos[num].culled)
					{
						if (num >= consumerPass)
						{
							break;
						}
						int num2 = index;
						index = num2 + 1;
						producers = info.producers;
						if (num2 + 1 < producers.Count)
						{
							index2 = num2 + 1;
							result = num;
							continue;
						}
						result = num;
						break;
					}
					result = num;
					break;
				}
			}
			else
			{
				result = 0;
			}
			return result;
		}

		private int GetLatestProducerIndex(int passIndex, in CompiledResourceInfo info)
		{
			global::System.Collections.Generic.List<int>.Enumerator enumerator = info.producers.GetEnumerator();
			int result = -1;
			try
			{
				while (enumerator.MoveNext())
				{
					int current = enumerator.Current;
					ref CompiledPassInfo reference = ref m_CompiledPassInfos[current];
					if (current >= passIndex)
					{
						break;
					}
					bool culled = reference.culled;
					if (reference.culledByRendererList || culled)
					{
						break;
					}
					result = current;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return result;
		}

		private int GetLatestValidReadIndex(in CompiledResourceInfo info)
		{
			global::System.Collections.Generic.List<int> consumers = info.consumers;
			int num = consumers.Count;
			if (num != 0)
			{
				while (true)
				{
					if (num + -1 < 0)
					{
						return -1;
					}
					if (!m_CompiledPassInfos[consumers[num + -1]].culled)
					{
						break;
					}
					num += -1;
				}
				return consumers[num + -1];
			}
			return -1;
		}

		private int GetFirstValidWriteIndex(in CompiledResourceInfo info)
		{
			global::System.Collections.Generic.List<int> producers = info.producers;
			if (producers.Count >= 1)
			{
				int num = 0;
				while (m_CompiledPassInfos[producers[num]].culled)
				{
					if (num + 1 < producers.Count)
					{
						num++;
						continue;
					}
					return -1;
				}
				return producers[num];
			}
			return -1;
		}

		private int GetLatestValidWriteIndex(in CompiledResourceInfo info)
		{
			global::System.Collections.Generic.List<int> producers = info.producers;
			int num = producers.Count;
			if (num != 0)
			{
				while (true)
				{
					if (num + -1 < 0)
					{
						return -1;
					}
					if (!m_CompiledPassInfos[producers[num + -1]].culled)
					{
						break;
					}
					num += -1;
				}
				return producers[num + -1];
			}
			return -1;
		}

		private void CreateRendererLists()
		{
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
			for (int num = 0; num < compiledPassInfos.size; num++)
			{
				ref CompiledPassInfo reference = ref compiledPassInfos[num];
				if (!reference.culled)
				{
					RenderGraphPass pass = reference.pass;
					m_RendererLists.AddRange(pass.usedRendererListList);
				}
				compiledPassInfos = m_CompiledPassInfos;
			}
			RenderGraphContext renderGraphContext = m_RenderGraphContext;
			m_Resources.CreateRendererLists(m_RendererLists, renderGraphContext.renderContext, m_RendererListCulling);
		}

		internal bool GetImportedFallback(TextureDesc desc, out TextureHandle fallback)
		{
			fallback = TextureHandle.nullHandle;
			if (!desc.bindTextureMS)
			{
				if (desc.depthBufferBits == global::UnityEngine.Rendering.DepthBits.None)
				{
					if (!(desc.clearColor.b * desc.clearColor.b + (desc.clearColor.r * desc.clearColor.r + desc.clearColor.g * desc.clearColor.g) + (desc.clearColor.a + -1f) * (desc.clearColor.a + -1f) < 9.9999994E-11f) && !(desc.clearColor.a * desc.clearColor.a + (desc.clearColor.b * desc.clearColor.b + (desc.clearColor.r * desc.clearColor.r + desc.clearColor.g * desc.clearColor.g)) < 9.9999994E-11f))
					{
						if (!((desc.clearColor.a + -1f) * (desc.clearColor.a + -1f) + ((desc.clearColor.b + -1f) * (desc.clearColor.b + -1f) + ((desc.clearColor.r + -1f) * (desc.clearColor.r + -1f) + (desc.clearColor.g + -1f) * (desc.clearColor.g + -1f))) < 9.9999994E-11f))
						{
							return fallback.IsValid();
						}
						global::UnityEngine.Rendering.TextureDimension dimension = global::UnityEngine.Rendering.TextureXR.dimension;
						if (desc.dimension == dimension)
						{
							fallback = m_DefaultResources.whiteTextureXR;
						}
						else if (desc.dimension == global::UnityEngine.Rendering.TextureDimension.Tex2D)
						{
							fallback = m_DefaultResources.whiteTexture;
						}
					}
					else
					{
						global::UnityEngine.Rendering.TextureDimension dimension2 = global::UnityEngine.Rendering.TextureXR.dimension;
						if (desc.dimension == dimension2)
						{
							fallback = m_DefaultResources.blackTextureXR;
						}
						else if (desc.dimension != global::UnityEngine.Rendering.TextureDimension.Tex2D)
						{
							if (desc.dimension != global::UnityEngine.Rendering.TextureDimension.Tex3D)
							{
								return fallback.IsValid();
							}
							fallback = m_DefaultResources.blackTexture3DXR;
						}
						else
						{
							fallback = m_DefaultResources.blackTexture;
						}
					}
				}
				else
				{
					fallback = m_DefaultResources.whiteTexture;
				}
			}
			return fallback.IsValid();
		}

		private void AllocateCulledPassResources(ref CompiledPassInfo passInfo, int passIndex)
		{
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>[] compiledResourcesInfos = m_CompiledResourcesInfos;
				if ((uint)num >= (uint)compiledResourcesInfos.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle> list = passInfo.pass.resourceWriteLists[(nint)num2];
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo> dynamicArray = compiledResourcesInfos[(nint)num2];
				foreach (ResourceHandle item in list)
				{
					ref CompiledResourceInfo reference = ref dynamicArray[item];
					int firstValidConsumerIndex = GetFirstValidConsumerIndex(passIndex, in reference);
					int num3 = FindTextureProducer(firstValidConsumerIndex, in reference, out var index);
					if (firstValidConsumerIndex == -1 || num3 != passIndex)
					{
						continue;
					}
					if (num == 0)
					{
						TextureResource textureResource = m_Resources.GetTextureResource(item);
						if (!textureResource.desc.disableFallBackToImportedTexture && GetImportedFallback(textureResource.desc, out var fallback))
						{
							reference.imported = true;
							textureResource.imported = true;
							textureResource.graphicsResource = m_Resources.GetTexture((TextureHandle)fallback);
							continue;
						}
						textureResource.desc.sizeMode = TextureSizeMode.Explicit;
						textureResource.desc.width = 1;
						textureResource.desc.height = 1;
						textureResource.desc.clearBuffer = true;
					}
					reference.producers[index + -1] = firstValidConsumerIndex;
				}
				if (num + 1 == 2)
				{
					break;
				}
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private void UpdateResourceAllocationAndSynchronization()
		{
			int lastComputePipeSync = -1;
			int lastGraphicsPipeSync = -1;
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
			for (int num = 0; num < compiledPassInfos.size; num++)
			{
				ref CompiledPassInfo reference = ref compiledPassInfos[num];
				if (reference.culledByRendererList)
				{
					AllocateCulledPassResources(ref reference, num);
				}
				if (!reference.culled)
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>[] compiledResourcesInfos = m_CompiledResourcesInfos;
						if ((uint)num2 >= (uint)compiledResourcesInfos.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle> list = reference.pass.resourceReadLists[(nint)num3];
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo> dynamicArray = compiledResourcesInfos[(nint)num3];
						foreach (ResourceHandle item in list)
						{
							UpdateResourceSynchronization(ref lastGraphicsPipeSync, ref lastComputePipeSync, num, in dynamicArray[item]);
						}
						foreach (ResourceHandle item2 in reference.pass.resourceWriteLists[(nint)num3])
						{
							UpdateResourceSynchronization(ref lastGraphicsPipeSync, ref lastComputePipeSync, num, in dynamicArray[item2]);
						}
						if (num2 + 1 == 2)
						{
							break;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
				}
				compiledPassInfos = m_CompiledPassInfos;
			}
			long num4 = 0L;
			int num5 = 0;
			while (true)
			{
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo> dynamicArray2 = m_CompiledResourcesInfos[(nint)num4];
				if (dynamicArray2.size >= 1)
				{
					int num6 = 0;
					while (true)
					{
						ref CompiledResourceInfo reference2 = ref dynamicArray2[num6];
						int refCount = reference2.refCount;
						bool imported = reference2.imported;
						CompiledResourceInfo info = reference2;
						bool flag = m_Resources.IsRenderGraphResourceShared((RenderGraphResourceType)num5, num6);
						int firstValidWriteIndex;
						bool flag2;
						if (!(!flag && imported))
						{
							firstValidWriteIndex = GetFirstValidWriteIndex((CompiledResourceInfo)info);
							if (firstValidWriteIndex != -1)
							{
								global::System.Collections.Generic.List<int>[] resourceCreateList = m_CompiledPassInfos[firstValidWriteIndex].resourceCreateList;
								if ((uint)num5 >= (uint)resourceCreateList.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								resourceCreateList[(nint)num4].Add(num6);
							}
							int latestValidReadIndex = GetLatestValidReadIndex((CompiledResourceInfo)info);
							int latestValidWriteIndex = GetLatestValidWriteIndex(in info);
							if (imported || firstValidWriteIndex != -1)
							{
								int num7 = global::System.Math.Max(latestValidWriteIndex, latestValidReadIndex);
								if (num7 != -1)
								{
									ref CompiledPassInfo reference3 = ref m_CompiledPassInfos[num7];
									global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos2 = m_CompiledPassInfos;
									bool enableAsyncCompute = reference3.enableAsyncCompute;
									ref CompiledPassInfo reference4 = ref compiledPassInfos2[num7];
									global::System.Collections.Generic.List<int>[] resourceReleaseList;
									int num12;
									if (enableAsyncCompute)
									{
										int num8 = reference4.syncFromPassIndex;
										int num10;
										if (num8 == -1)
										{
											int num9 = num7;
											while (true)
											{
												global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos3 = m_CompiledPassInfos;
												if (num9 >= compiledPassInfos3.size + -1)
												{
													num8 = -1;
													break;
												}
												num8 = ((!compiledPassInfos3[num9 + 1].enableAsyncCompute) ? (-1) : m_CompiledPassInfos[num9 + 1].syncFromPassIndex);
												if (num8 != -1)
												{
													break;
												}
												num9++;
											}
											num10 = num9 + 1;
										}
										else
										{
											num10 = num7;
										}
										global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos4 = m_CompiledPassInfos;
										if (num10 == compiledPassInfos4.size)
										{
											if (!compiledPassInfos4[num7].hasSideEffect)
											{
												throw new global::System.InvalidOperationException(string.Format("{0} resource '{1}' in asynchronous pass '{2}' is missing synchronization on the graphics pipeline.", (RenderGraphResourceType)num5, "<unknown>", m_RenderPasses[num7].name));
											}
											num8 = num10;
										}
										int num11 = global::System.Math.Max(0, num8 + -1);
										global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos5 = m_CompiledPassInfos;
										while (compiledPassInfos5[num11].culled)
										{
											num11 = global::System.Math.Max(0, num11 + -1);
											compiledPassInfos5 = m_CompiledPassInfos;
										}
										resourceReleaseList = m_CompiledPassInfos[num11].resourceReleaseList;
										num12 = resourceReleaseList.Length;
									}
									else
									{
										resourceReleaseList = reference4.resourceReleaseList;
										num12 = resourceReleaseList.Length;
									}
									if ((uint)num5 >= (uint)num12)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									resourceReleaseList[(nint)num4].Add(num6);
									flag2 = false;
									goto IL_097f;
								}
							}
							flag2 = true;
							goto IL_097f;
						}
						IL_09f2:
						if (num6 + 1 >= dynamicArray2.size)
						{
							break;
						}
						num6++;
						continue;
						IL_097f:
						if ((firstValidWriteIndex != -1 || !flag2) && flag)
						{
							m_Resources.UpdateSharedResourceLastFrameIndex(num5, num6);
						}
						goto IL_09f2;
					}
				}
				if (num5 + 1 == 2)
				{
					break;
				}
				num4 = (uint)(num5 + 1);
				num5++;
			}
		}

		private bool AreRendererListsEmpty(global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle> rendererLists)
		{
			foreach (RendererListHandle rendererList2 in rendererLists)
			{
				global::UnityEngine.Rendering.RendererList rendererList = m_Resources.GetRendererList(rendererList2);
				if (m_RenderGraphContext.renderContext.QueryRendererListStatus(rendererList) != global::UnityEngine.Rendering.RendererListStatus.kRendererListPopulated)
				{
					continue;
				}
				return false;
			}
			return rendererLists.Count > 0;
		}

		private void TryCullPassAtIndex(int passIndex)
		{
			ref CompiledPassInfo reference = ref m_CompiledPassInfos[passIndex];
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
			RenderGraphPass pass = reference.pass;
			if (!compiledPassInfos[passIndex].culled && pass.allowPassCulling && pass.allowRendererListCulling && !m_CompiledPassInfos[passIndex].hasSideEffect && AreRendererListsEmpty(pass.usedRendererListList))
			{
				ref CompiledPassInfo reference2 = ref m_CompiledPassInfos[passIndex];
				m_CompiledPassInfos[passIndex].culledByRendererList = true;
				reference2.culled = true;
			}
		}

		private void CullRendererLists()
		{
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
			for (int num = 0; num < compiledPassInfos.size; num++)
			{
				if (!compiledPassInfos[num].culled && !m_CompiledPassInfos[num].hasSideEffect && m_CompiledPassInfos[num].pass.usedRendererListList.Count >= 1)
				{
					TryCullPassAtIndex(num);
				}
				compiledPassInfos = m_CompiledPassInfos;
			}
		}

		internal void CompileRenderGraph()
		{
			global::UnityEngine.Rendering.CommandBuffer cmd = m_RenderGraphContext.cmd;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(RenderGraphProfileId.CompileRenderGraph);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				InitializeCompilationData();
				CountReferences();
				CullUnusedPasses();
				CreateRendererLists();
				if (m_RendererListCulling)
				{
					CullRendererLists();
				}
				UpdateResourceAllocationAndSynchronization();
				LogRendererListsCreation();
			}
		}

		private ref CompiledPassInfo CompilePassImmediatly(RenderGraphPass pass)
		{
			global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
			int currentImmediatePassIndex = m_CurrentImmediatePassIndex;
			int size = compiledPassInfos.size;
			if (currentImmediatePassIndex < size)
			{
				m_CurrentImmediatePassIndex = currentImmediatePassIndex + 1;
			}
			else
			{
				compiledPassInfos.Resize((size & 0x7FFFFFFF) << 1);
				currentImmediatePassIndex = m_CurrentImmediatePassIndex;
				compiledPassInfos = m_CompiledPassInfos;
				m_CurrentImmediatePassIndex = currentImmediatePassIndex + 1;
			}
			ref CompiledPassInfo reference = ref compiledPassInfos[currentImmediatePassIndex];
			reference.Reset(pass);
			reference.enableAsyncCompute = false;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				foreach (ResourceHandle item in pass.transientResourceList[(nint)num])
				{
					reference.resourceCreateList[(nint)num].Add(item);
					reference.resourceReleaseList[(nint)num].Add(item);
				}
				foreach (ResourceHandle item2 in pass.resourceWriteLists[(nint)num])
				{
					if (!pass.transientResourceList[(nint)num].Contains(item2) && !m_Resources.IsGraphicsResourceCreated(item2))
					{
						reference.resourceCreateList[(nint)num].Add(item2);
						m_ImmediateModeResourceList[(nint)num].Add(item2);
					}
				}
				using (global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>.Enumerator enumerator3 = pass.resourceReadLists[(nint)num].GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
					}
				}
				if (num2 + 1 == 2)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
			foreach (RendererListHandle usedRendererList in pass.usedRendererListList)
			{
				if (!m_Resources.IsRendererListCreated(usedRendererList))
				{
					m_RendererLists.Add(usedRendererList);
				}
			}
			RenderGraphContext renderGraphContext = m_RenderGraphContext;
			m_Resources.CreateRendererLists(m_RendererLists, renderGraphContext.renderContext);
			m_RendererLists.Clear();
			return ref reference;
		}

		private void ExecutePassImmediately(RenderGraphPass pass)
		{
			ExecuteCompiledPass(ref CompilePassImmediatly(pass), m_CurrentImmediatePassIndex + -1);
		}

		private void ExecuteCompiledPass(ref CompiledPassInfo passInfo, int passIndex)
		{
			if (passInfo.culled)
			{
				return;
			}
			if (passInfo.pass.HasRenderFunc())
			{
				try
				{
					RenderGraphContext renderGraphContext = m_RenderGraphContext;
					RenderGraphPass pass = passInfo.pass;
					global::UnityEngine.Rendering.CommandBuffer cmd = renderGraphContext.cmd;
					global::UnityEngine.Rendering.ProfilingSampler customSampler = pass.customSampler;
					global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
					using (new global::UnityEngine.Rendering.ProfilingScope(cmd, customSampler))
					{
						LogRenderPassBegin(in passInfo);
						RenderGraphLogger frameInformationLogger = m_FrameInformationLogger;
						RenderGraphLogIndent renderGraphLogIndent = default;
						renderGraphLogIndent = new RenderGraphLogIndent(frameInformationLogger);
						RenderGraphContext renderGraphContext2 = m_RenderGraphContext;
						try
						{
							PreRenderPassExecute(in passInfo, renderGraphContext2);
							passInfo.pass.Execute(m_RenderGraphContext);
							PostRenderPassExecute(ref passInfo, m_RenderGraphContext);
							return;
						}
						finally
						{
							renderGraphLogIndent.Dispose();
						}
					}
				}
				catch (global::System.Exception exception)
				{
					m_ExecutionExceptionWasRaised = true;
					global::UnityEngine.Debug.LogError($"Render Graph Execution error at pass {passInfo.pass.name} ({passIndex})");
					global::UnityEngine.Debug.LogException(exception);
					throw;
				}
			}
			throw new global::System.InvalidOperationException($"RenderPass {passInfo.pass.name} was not provided with an execute function.");
		}

		private void ExecuteRenderGraph()
		{
			global::UnityEngine.Rendering.CommandBuffer cmd = m_RenderGraphContext.cmd;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(RenderGraphProfileId.ExecuteRenderGraph);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
				for (int num = 0; num < compiledPassInfos.size; num++)
				{
					ExecuteCompiledPass(ref compiledPassInfos[num], num);
					compiledPassInfos = m_CompiledPassInfos;
				}
			}
		}

		private void PreRenderPassSetRenderTargets(in CompiledPassInfo passInfo, RenderGraphContext rgContext)
		{
			RenderGraphPass pass = passInfo.pass;
			if (!pass.depthBuffer.IsValid() && pass.colorBufferMaxIndex == -1)
			{
				return;
			}
			global::UnityEngine.Rendering.RenderTargetIdentifier[] tempArray = rgContext.renderGraphPool.GetTempArray<global::UnityEngine.Rendering.RenderTargetIdentifier>(pass.colorBufferMaxIndex + 1);
			if (pass.colorBufferMaxIndex >= 1)
			{
				TextureHandle[] colorBuffers = pass.colorBuffers;
				int num = 0;
				long num2 = 0L;
				string message;
				while (true)
				{
					if ((uint)num >= (uint)colorBuffers.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (colorBuffers[(nint)num2].IsValid())
					{
						RenderGraphResourceRegistry resources = m_Resources;
						if (resources == null)
						{
							throw new global::System.NullReferenceException();
						}
						if ((uint)num >= (uint)colorBuffers.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = resources.GetTexture(in colorBuffers[(nint)num2]);
						if ((uint)num >= (uint)tempArray.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						tempArray[(nint)num2] = renderTargetIdentifier;
						if (num + 1 <= pass.colorBufferMaxIndex)
						{
							num2 = (uint)(num + 1);
							num++;
							continue;
						}
						if (pass.depthBuffer.IsValid())
						{
							RenderGraphResourceRegistry resources2 = m_Resources;
							TextureHandle handle = pass.depthBuffer;
							global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(rgContext.cmd, tempArray, resources2.GetTexture(in handle));
							return;
						}
						message = "Setting MRTs without a depth buffer is not supported.";
						break;
					}
					message = "MRT setup is invalid. Some indices are not used.";
					break;
				}
				throw new global::System.InvalidOperationException(message);
			}
			if (pass.depthBuffer.IsValid())
			{
				int colorBufferMaxIndex = pass.colorBufferMaxIndex;
				global::UnityEngine.Rendering.CommandBuffer cmd = rgContext.cmd;
				RenderGraphResourceRegistry resources3 = m_Resources;
				if ((uint)colorBufferMaxIndex >> 31 << 31 == 0)
				{
					TextureHandle[] colorBuffers2 = pass.colorBuffers;
					if (resources3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, resources3.GetTexture(in colorBuffers2[0]), m_Resources.GetTexture(pass.depthBuffer));
				}
				else
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, resources3.GetTexture(pass.depthBuffer));
				}
			}
			else
			{
				TextureHandle[] colorBuffers3 = pass.colorBuffers;
				RenderGraphResourceRegistry resources4 = m_Resources;
				if (resources4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (colorBuffers3.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(rgContext.cmd, resources4.GetTexture(in colorBuffers3[0]));
			}
		}

		private void PreRenderPassExecute(in CompiledPassInfo passInfo, RenderGraphContext rgContext)
		{
			RenderGraphPass pass = passInfo.pass;
			m_PreviousCommandBuffer = rgContext.cmd;
			long num = 0L;
			int num2 = 0;
			bool flag = false;
			while (true)
			{
				foreach (int item in passInfo.resourceCreateList[(nint)num])
				{
					bool flag2 = m_Resources.CreatePooledResource(rgContext, num2, item);
					flag = flag || flag2;
				}
				if (num2 + 1 == 2)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
			PreRenderPassSetRenderTargets(in passInfo, rgContext);
			if (passInfo.enableAsyncCompute)
			{
				global::UnityEngine.Rendering.GraphicsFence fence = ((!flag) ? default(global::UnityEngine.Rendering.GraphicsFence) : rgContext.cmd.CreateGraphicsFence(global::UnityEngine.Rendering.GraphicsFenceType.AsyncQueueSynchronisation, global::UnityEngine.Rendering.SynchronisationStageFlags.AllGPUOperations));
				global::UnityEngine.Rendering.CommandBuffer cmd = rgContext.cmd;
				rgContext.renderContext.ExecuteCommandBuffer(cmd);
				rgContext.cmd.Clear();
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get(pass.name);
				commandBuffer.SetExecutionFlags(global::UnityEngine.Rendering.CommandBufferExecutionFlags.AsyncCompute);
				rgContext.cmd = commandBuffer;
				if (flag)
				{
					rgContext.cmd.WaitOnAsyncGraphicsFence(fence);
				}
			}
			int syncToPassIndex = passInfo.syncToPassIndex;
			if (syncToPassIndex != -1)
			{
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
				rgContext.cmd.WaitOnAsyncGraphicsFence(compiledPassInfos[syncToPassIndex].fence);
			}
		}

		private void PostRenderPassExecute(ref CompiledPassInfo passInfo, RenderGraphContext rgContext)
		{
			if (passInfo.needGraphicsFence)
			{
				passInfo.fence = rgContext.cmd.CreateAsyncGraphicsFence();
			}
			if (passInfo.enableAsyncCompute)
			{
				global::UnityEngine.Rendering.CommandBuffer cmd = rgContext.cmd;
				rgContext.renderContext.ExecuteCommandBufferAsync(cmd, global::UnityEngine.Rendering.ComputeQueueType.Background);
				global::UnityEngine.Rendering.CommandBufferPool.Release(rgContext.cmd);
				rgContext.cmd = m_PreviousCommandBuffer;
			}
			m_RenderGraphPool.ReleaseAllTempAlloc();
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				foreach (int item in passInfo.resourceReleaseList[(nint)num])
				{
					m_Resources.ReleasePooledResource(rgContext, num2, item);
				}
				if (num2 + 1 == 2)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void ClearRenderPasses()
		{
			foreach (RenderGraphPass renderPass in m_RenderPasses)
			{
				renderPass.Release(m_RenderGraphPool);
			}
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass> renderPasses = m_RenderPasses;
			int count = renderPasses.Count;
			renderPasses.Clear();
		}

		private void ReleaseImmediateModeResources()
		{
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				foreach (int item in m_ImmediateModeResourceList[(nint)num])
				{
					m_Resources.ReleasePooledResource(m_RenderGraphContext, num2, item);
				}
				if (num2 + 1 == 2)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void LogFrameInformation()
		{
			if (!m_DebugParameters.enableLogging)
			{
				return;
			}
			string currentExecutionName = m_CurrentExecutionName;
			m_FrameInformationLogger.LogLine("==== Staring render graph frame for: " + currentExecutionName + " ====");
			if (!m_DebugParameters.immediateMode)
			{
				RenderGraphLogger frameInformationLogger = m_FrameInformationLogger;
				object[] array = new object[1];
				object obj = m_RenderPasses.Count;
				if (obj != null)
				{
					array[0] = obj;
					frameInformationLogger.LogLine("Number of passes declared: {0}\n", array);
				}
				else
				{
					array[0] = obj;
					frameInformationLogger.LogLine("Number of passes declared: {0}\n", array);
				}
			}
		}

		private void LogRendererListsCreation()
		{
			if (m_DebugParameters.enableLogging)
			{
				RenderGraphLogger frameInformationLogger = m_FrameInformationLogger;
				object[] array = new object[1];
				object obj = m_RendererLists.Count;
				if (obj != null)
				{
					array[0] = obj;
					frameInformationLogger.LogLine("Number of renderer lists created: {0}\n", array);
				}
				else
				{
					array[0] = obj;
					frameInformationLogger.LogLine("Number of renderer lists created: {0}\n", array);
				}
			}
		}

		private void LogRenderPassBegin(in CompiledPassInfo passInfo)
		{
			if (!m_DebugParameters.enableLogging)
			{
				return;
			}
			RenderGraphPass pass = passInfo.pass;
			m_FrameInformationLogger.LogLine("[{0}][{1}] \"{2}\"", pass.index, passInfo.pass.enableAsyncCompute ? "Compute" : "Graphics", pass.name);
			RenderGraphLogger frameInformationLogger = m_FrameInformationLogger;
			RenderGraphLogIndent renderGraphLogIndent = default;
			renderGraphLogIndent = new RenderGraphLogIndent(frameInformationLogger);
			if (passInfo.syncToPassIndex != -1)
			{
				RenderGraphLogger frameInformationLogger2 = m_FrameInformationLogger;
				try
				{
					object[] array = new object[1];
					object obj = passInfo.syncToPassIndex;
					if (obj != null)
					{
						array[0] = obj;
						frameInformationLogger2.LogLine("Synchronize with [{0}]", array);
					}
					else
					{
						array[0] = obj;
						frameInformationLogger2.LogLine("Synchronize with [{0}]", array);
					}
					return;
				}
				finally
				{
					renderGraphLogIndent.Dispose();
				}
			}
			global::System.Exception ex = null;
			renderGraphLogIndent.Dispose();
			if (ex == null)
			{
				return;
			}
			throw ex;
		}

		private void LogCulledPasses()
		{
			if (!m_DebugParameters.enableLogging)
			{
				return;
			}
			m_FrameInformationLogger.LogLine("Pass Culling Report:");
			RenderGraphLogger frameInformationLogger = m_FrameInformationLogger;
			RenderGraphLogIndent renderGraphLogIndent = default;
			renderGraphLogIndent = new RenderGraphLogIndent(frameInformationLogger);
			try
			{
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
				for (int num = 0; num < compiledPassInfos.size; num++)
				{
					if (compiledPassInfos[num].culled)
					{
						RenderGraphPass renderGraphPass = m_RenderPasses[num];
						m_FrameInformationLogger.LogLine("[{0}] {1}", renderGraphPass.index, renderGraphPass.name);
					}
					compiledPassInfos = m_CompiledPassInfos;
				}
				m_FrameInformationLogger.LogLine("\n");
			}
			finally
			{
				renderGraphLogIndent.Dispose();
			}
		}

		private global::UnityEngine.Rendering.ProfilingSampler GetDefaultProfilingSampler(string name)
		{
			int hashCode = name.GetHashCode();
			global::UnityEngine.Rendering.ProfilingSampler profilingSampler;
			if (m_DefaultProfilingSamplers.TryGetValue(hashCode, out var value))
			{
				profilingSampler = value;
			}
			else
			{
				profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(name);
				m_DefaultProfilingSamplers.Add(hashCode, profilingSampler);
			}
			return profilingSampler;
		}

		private void UpdateImportedResourceLifeTime(ref RenderGraphDebugData.ResourceDebugData data, global::System.Collections.Generic.List<int> passList)
		{
			foreach (int pass in passList)
			{
				int creationPassIndex = data.creationPassIndex;
				int creationPassIndex2 = ((creationPassIndex != -1) ? global::System.Math.Min(creationPassIndex, pass) : pass);
				int releasePassIndex = data.releasePassIndex;
				data.creationPassIndex = creationPassIndex2;
				data.releasePassIndex = ((releasePassIndex != -1) ? global::System.Math.Max(releasePassIndex, pass) : pass);
			}
		}

		private void GenerateDebugData()
		{
			if (m_ExecutionExceptionWasRaised)
			{
				return;
			}
			if (requireDebugData)
			{
				RenderGraphDebugData renderGraphDebugData;
				if (m_DebugData.TryGetValue(m_CurrentExecutionName, out var value))
				{
					renderGraphDebugData = value;
				}
				else
				{
					RenderGraph.onExecutionRegistered?.Invoke(this, m_CurrentExecutionName);
					renderGraphDebugData = new RenderGraphDebugData();
					m_DebugData.Add(m_CurrentExecutionName, renderGraphDebugData);
				}
				renderGraphDebugData.Clear();
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo>[] compiledResourcesInfos = m_CompiledResourcesInfos;
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					int num3 = 0;
					while (true)
					{
						global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledResourceInfo> dynamicArray = compiledResourcesInfos[(nint)num];
						if (num3 >= dynamicArray.size)
						{
							break;
						}
						ref CompiledResourceInfo reference = ref dynamicArray[num3];
						string renderGraphResourceName = m_Resources.GetRenderGraphResourceName((RenderGraphResourceType)num2, num3);
						bool flag = m_Resources.IsRenderGraphResourceImported((RenderGraphResourceType)num2, num3);
						global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(reference.consumers);
						global::System.Collections.Generic.List<int> producerList = new global::System.Collections.Generic.List<int>(reference.producers);
						RenderGraphDebugData.ResourceDebugData data;
						if (!flag)
						{
							data = new RenderGraphDebugData.ResourceDebugData
							{
								name = renderGraphResourceName,
								imported = flag,
								creationPassIndex = -1,
								releasePassIndex = -1,
								consumerList = list,
								producerList = producerList
							};
						}
						else
						{
							data = new RenderGraphDebugData.ResourceDebugData
							{
								name = renderGraphResourceName,
								imported = flag,
								creationPassIndex = -1,
								releasePassIndex = -1,
								consumerList = list,
								producerList = producerList
							};
							UpdateImportedResourceLifeTime(ref data, list);
							UpdateImportedResourceLifeTime(ref data, data.producerList);
						}
						renderGraphDebugData.resourceLists[(nint)num].Add(data);
						compiledResourcesInfos = m_CompiledResourcesInfos;
						num3++;
					}
					if (num2 + 1 == 2)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				global::UnityEngine.Rendering.DynamicArray<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph.CompiledPassInfo> compiledPassInfos = m_CompiledPassInfos;
				for (int num4 = 0; num4 < compiledPassInfos.size; num4++)
				{
					ref CompiledPassInfo reference2 = ref compiledPassInfos[num4];
					string text = reference2.pass.name;
					bool culled = reference2.culled;
					bool enableAsyncCompute = reference2.enableAsyncCompute;
					bool generateDebugData = reference2.pass.generateDebugData;
					global::System.Collections.Generic.List<int>[] array = new global::System.Collections.Generic.List<int>[2];
					global::System.Collections.Generic.List<int>[] array2 = new global::System.Collections.Generic.List<int>[2];
					int syncToPassIndex = reference2.syncToPassIndex;
					int syncFromPassIndex = reference2.syncFromPassIndex;
					long num5 = 0L;
					int num6 = 0;
					while (true)
					{
						global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (list2 == null || list2 is global::System.Collections.Generic.List<int>)
						{
							array[(nint)num5] = list2;
							global::System.Collections.Generic.List<int> list3 = new global::System.Collections.Generic.List<int>();
							if (array2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (list3 != null && !(list3 is global::System.Collections.Generic.List<int>))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2[(nint)num5] = list3;
							foreach (ResourceHandle item in reference2.pass.resourceReadLists[(nint)num5])
							{
								array[(nint)num5].Add(item);
							}
							foreach (ResourceHandle item2 in reference2.pass.resourceWriteLists[(nint)num5])
							{
								array2[(nint)num5].Add(item2);
							}
							foreach (int item3 in reference2.resourceCreateList[(nint)num5])
							{
								RenderGraphDebugData.ResourceDebugData resourceDebugData = renderGraphDebugData.resourceLists[(nint)num5][item3];
								if (!resourceDebugData.imported)
								{
									global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData>[] resourceLists = renderGraphDebugData.resourceLists;
									if ((uint)num6 >= (uint)resourceLists.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData> list4 = resourceLists[(nint)num5];
									if (list4 == null)
									{
										throw new global::System.NullReferenceException();
									}
									list4[item3] = new RenderGraphDebugData.ResourceDebugData
									{
										name = resourceDebugData.name,
										imported = resourceDebugData.imported,
										creationPassIndex = num4,
										releasePassIndex = resourceDebugData.releasePassIndex,
										consumerList = resourceDebugData.consumerList,
										producerList = resourceDebugData.producerList
									};
								}
							}
							foreach (int item4 in reference2.resourceReleaseList[(nint)num5])
							{
								RenderGraphDebugData.ResourceDebugData resourceDebugData2 = renderGraphDebugData.resourceLists[(nint)num5][item4];
								if (!resourceDebugData2.imported)
								{
									global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData>[] resourceLists2 = renderGraphDebugData.resourceLists;
									if ((uint)num6 >= (uint)resourceLists2.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData> list5 = resourceLists2[(nint)num5];
									if (list5 == null)
									{
										throw new global::System.NullReferenceException();
									}
									list5[item4] = new RenderGraphDebugData.ResourceDebugData
									{
										name = resourceDebugData2.name,
										imported = resourceDebugData2.imported,
										creationPassIndex = resourceDebugData2.creationPassIndex,
										releasePassIndex = num4,
										consumerList = resourceDebugData2.consumerList,
										producerList = resourceDebugData2.producerList
									};
								}
							}
							if (num6 + 1 == 2)
							{
								break;
							}
							num5 = (uint)(num6 + 1);
							num6++;
							continue;
						}
						throw new global::System.ArrayTypeMismatchException();
					}
					renderGraphDebugData.passList.Add(new RenderGraphDebugData.PassDebugData
					{
						name = text,
						resourceReadLists = array,
						resourceWriteLists = array2,
						culled = culled,
						async = enableAsyncCompute,
						syncToPassIndex = syncToPassIndex,
						syncFromPassIndex = syncFromPassIndex,
						generateDebugData = generateDebugData
					});
					compiledPassInfos = m_CompiledPassInfos;
				}
			}
			else
			{
				CleanupDebugData();
			}
		}

		private void CleanupDebugData()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData> debugDatum in m_DebugData)
			{
				RenderGraph.onExecutionUnregistered?.Invoke(this, debugDatum.Key);
			}
			m_DebugData.Clear();
		}
	}
}
