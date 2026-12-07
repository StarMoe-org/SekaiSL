using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	internal class ProbeBrickBlendingPool
	{
		private static global::UnityEngine.ComputeShader stateBlendShader;

		private static int scenarioBlendingKernel = -1;

		private static readonly int _PoolDim_LerpFactor = global::UnityEngine.Shader.PropertyToID("_PoolDim_LerpFactor");

		private static readonly int _ChunkList = global::UnityEngine.Shader.PropertyToID("_ChunkList");

		private static readonly int _State0_L0_L1Rx = global::UnityEngine.Shader.PropertyToID("_State0_L0_L1Rx");

		private static readonly int _State0_L1G_L1Ry = global::UnityEngine.Shader.PropertyToID("_State0_L1G_L1Ry");

		private static readonly int _State0_L1B_L1Rz = global::UnityEngine.Shader.PropertyToID("_State0_L1B_L1Rz");

		private static readonly int _State0_L2_0 = global::UnityEngine.Shader.PropertyToID("_State0_L2_0");

		private static readonly int _State0_L2_1 = global::UnityEngine.Shader.PropertyToID("_State0_L2_1");

		private static readonly int _State0_L2_2 = global::UnityEngine.Shader.PropertyToID("_State0_L2_2");

		private static readonly int _State0_L2_3 = global::UnityEngine.Shader.PropertyToID("_State0_L2_3");

		private static readonly int _State1_L0_L1Rx = global::UnityEngine.Shader.PropertyToID("_State1_L0_L1Rx");

		private static readonly int _State1_L1G_L1Ry = global::UnityEngine.Shader.PropertyToID("_State1_L1G_L1Ry");

		private static readonly int _State1_L1B_L1Rz = global::UnityEngine.Shader.PropertyToID("_State1_L1B_L1Rz");

		private static readonly int _State1_L2_0 = global::UnityEngine.Shader.PropertyToID("_State1_L2_0");

		private static readonly int _State1_L2_1 = global::UnityEngine.Shader.PropertyToID("_State1_L2_1");

		private static readonly int _State1_L2_2 = global::UnityEngine.Shader.PropertyToID("_State1_L2_2");

		private static readonly int _State1_L2_3 = global::UnityEngine.Shader.PropertyToID("_State1_L2_3");

		private static readonly int _Out_L0_L1Rx = global::UnityEngine.Shader.PropertyToID("_Out_L0_L1Rx");

		private static readonly int _Out_L1G_L1Ry = global::UnityEngine.Shader.PropertyToID("_Out_L1G_L1Ry");

		private static readonly int _Out_L1B_L1Rz = global::UnityEngine.Shader.PropertyToID("_Out_L1B_L1Rz");

		private static readonly int _Out_L2_0 = global::UnityEngine.Shader.PropertyToID("_Out_L2_0");

		private static readonly int _Out_L2_1 = global::UnityEngine.Shader.PropertyToID("_Out_L2_1");

		private static readonly int _Out_L2_2 = global::UnityEngine.Shader.PropertyToID("_Out_L2_2");

		private static readonly int _Out_L2_3 = global::UnityEngine.Shader.PropertyToID("_Out_L2_3");

		private global::UnityEngine.Vector4[] m_ChunkList;

		private int m_MappedChunks;

		private ProbeBrickPool m_State0;

		private ProbeBrickPool m_State1;

		private ProbeVolumeTextureMemoryBudget m_MemoryBudget;

		private ProbeVolumeSHBands m_ShBands;

		internal static bool isSupported => stateBlendShader != null;

		internal bool isAllocated => m_State0 != null;

		internal int estimatedVMemCost
		{
			get
			{
				ProbeBrickPool state = m_State0;
				if (state != null)
				{
					ProbeBrickPool state2 = m_State1;
					int num = state.estimatedVMemCost;
					return state2.estimatedVMemCost + num;
				}
				return 0;
			}
		}

		internal static void Initialize(in ProbeVolumeSystemParameters parameters)
		{
			stateBlendShader = parameters.scenarioBlendingShader;
			scenarioBlendingKernel = ((!stateBlendShader) ? (-1) : stateBlendShader.FindKernel("BlendScenarios"));
		}

		internal int GetPoolWidth()
		{
			return m_State0.m_Pool.width;
		}

		internal int GetPoolHeight()
		{
			return m_State0.m_Pool.height;
		}

		internal int GetPoolDepth()
		{
			return m_State0.m_Pool.depth;
		}

		internal ProbeBrickBlendingPool(ProbeVolumeBlendingTextureMemoryBudget memoryBudget, ProbeVolumeSHBands shBands)
		{
			m_MemoryBudget = (ProbeVolumeTextureMemoryBudget)memoryBudget;
			m_ShBands = shBands;
		}

		internal void AllocateResourcesIfNeeded()
		{
			if (m_State0 == null)
			{
				m_State0 = new ProbeBrickPool(m_MemoryBudget, m_ShBands, allocateValidityData: false);
				m_State1 = new ProbeBrickPool(m_MemoryBudget, m_ShBands, allocateValidityData: false);
				ProbeBrickPool state = m_State0;
				int width = state.m_Pool.width;
				int height = state.m_Pool.height;
				int depth = state.m_Pool.depth;
				m_ChunkList = new global::UnityEngine.Vector4[((int)((uint)((height >= 0) ? height : (height + 3)) >> 2 << 2) >> 2) * ((int)((uint)((width >= 0) ? width : (width + 511)) >> 9 << 9) >> 9) * ((int)((uint)((depth >= 0) ? depth : (depth + 3)) >> 2 << 2) >> 2)];
				m_MappedChunks = 0;
			}
		}

		internal void Update(ProbeBrickPool.DataLocation source, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> srcLocations, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> dstLocations, int destStartIndex, ProbeVolumeSHBands bands, int state)
		{
			((state != 0) ? m_State1 : m_State0).Update(source, srcLocations, dstLocations, destStartIndex, bands);
		}

		private static int DivRoundUp(int x, int y)
		{
			int num = x + y + -1;
			int num2 = y;
			int num3 = num;
			return num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			};
		}

		internal void PerformBlending(CommandBuffer cmd, float factor, ProbeBrickPool dstPool)
		{
			if (m_MappedChunks != 0)
			{
				cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State0_L0_L1Rx, m_State0.m_Pool.TexL0_L1rx);
				global::UnityEngine.Texture texL1_G_ry = m_State0.m_Pool.TexL1_G_ry;
				cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State0_L1G_L1Ry, texL1_G_ry);
				global::UnityEngine.Texture texL1_B_rz = m_State0.m_Pool.TexL1_B_rz;
				cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State0_L1B_L1Rz, texL1_B_rz);
				global::UnityEngine.Texture texL0_L1rx = m_State1.m_Pool.TexL0_L1rx;
				cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State1_L0_L1Rx, texL0_L1rx);
				global::UnityEngine.Texture texL1_G_ry2 = m_State1.m_Pool.TexL1_G_ry;
				cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State1_L1G_L1Ry, texL1_G_ry2);
				global::UnityEngine.Texture texL1_B_rz2 = m_State1.m_Pool.TexL1_B_rz;
				cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State1_L1B_L1Rz, texL1_B_rz2);
				global::UnityEngine.Texture texL0_L1rx2 = dstPool.m_Pool.TexL0_L1rx;
				cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _Out_L0_L1Rx, texL0_L1rx2);
				cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _Out_L1G_L1Ry, dstPool.m_Pool.TexL1_G_ry);
				cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _Out_L1B_L1Rz, dstPool.m_Pool.TexL1_B_rz);
				ProbeVolumeSHBands shBands = m_ShBands;
				global::UnityEngine.ComputeShader computeShader = stateBlendShader;
				if (shBands == ProbeVolumeSHBands.SphericalHarmonicsL2)
				{
					computeShader.EnableKeyword("PROBE_VOLUMES_L2");
					global::UnityEngine.Texture texL2_ = m_State0.m_Pool.TexL2_0;
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State0_L2_0, texL2_);
					global::UnityEngine.Texture texL2_2 = m_State0.m_Pool.TexL2_1;
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State0_L2_1, texL2_2);
					global::UnityEngine.Texture texL2_3 = m_State0.m_Pool.TexL2_2;
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State0_L2_2, texL2_3);
					global::UnityEngine.Texture texL2_4 = m_State0.m_Pool.TexL2_3;
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State0_L2_3, texL2_4);
					global::UnityEngine.Texture texL2_5 = m_State1.m_Pool.TexL2_0;
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State1_L2_0, texL2_5);
					global::UnityEngine.Texture texL2_6 = m_State1.m_Pool.TexL2_1;
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State1_L2_1, texL2_6);
					global::UnityEngine.Texture texL2_7 = m_State1.m_Pool.TexL2_2;
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State1_L2_2, texL2_7);
					global::UnityEngine.Texture texL2_8 = m_State1.m_Pool.TexL2_3;
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _State1_L2_3, texL2_8);
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _Out_L2_0, dstPool.m_Pool.TexL2_0);
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _Out_L2_1, dstPool.m_Pool.TexL2_1);
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _Out_L2_2, dstPool.m_Pool.TexL2_2);
					cmd.SetComputeTextureParam(stateBlendShader, scenarioBlendingKernel, _Out_L2_3, dstPool.m_Pool.TexL2_3);
				}
				else
				{
					computeShader.DisableKeyword("PROBE_VOLUMES_L2");
				}
				int width = dstPool.m_Pool.width;
				int height = dstPool.m_Pool.height;
				cmd.SetComputeVectorArrayParam(stateBlendShader, _ChunkList, m_ChunkList);
				cmd.SetComputeVectorParam(stateBlendShader, _PoolDim_LerpFactor, new global::UnityEngine.Vector4
				{
					x = width,
					y = height,
					z = factor
				});
				cmd.DispatchCompute(stateBlendShader, scenarioBlendingKernel, 128, 1, m_MappedChunks);
				m_MappedChunks = 0;
			}
		}

		internal void BlendChunks(ProbeReferenceVolume.BlendingCellInfo blendingCell, ProbeBrickPool dstPool)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList = blendingCell.chunkList;
			for (int num = 0; num < chunkList.Count; num++)
			{
				ProbeBrickPool.BrickChunkAlloc brickChunkAlloc = chunkList[num];
				ProbeBrickPool.BrickChunkAlloc brickChunkAlloc2 = blendingCell.cellInfo.chunkList[num];
				int mappedChunks = m_MappedChunks;
				global::UnityEngine.Vector4[] chunkList2 = m_ChunkList;
				int width = dstPool.m_Pool.width;
				int height = dstPool.m_Pool.height;
				m_MappedChunks = mappedChunks + 1;
				chunkList2[mappedChunks] = new global::UnityEngine.Vector4
				{
					x = brickChunkAlloc.x,
					y = brickChunkAlloc.y,
					z = brickChunkAlloc.z,
					w = brickChunkAlloc2.x + (brickChunkAlloc2.y + height * brickChunkAlloc2.z) * width
				};
				chunkList = blendingCell.chunkList;
			}
		}

		internal void Clear()
		{
			m_State0?.Clear();
		}

		internal bool Allocate(int numberOfBrickChunks, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> outAllocations)
		{
			AllocateResourcesIfNeeded();
			ProbeBrickPool state = m_State0;
			if (state.GetRemainingChunkCount() < numberOfBrickChunks)
			{
				return false;
			}
			return state.Allocate(numberOfBrickChunks, outAllocations, ignoreErrorLog: false);
		}

		internal void Deallocate(global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> allocations)
		{
			if (allocations.Count != 0)
			{
				m_State0.Deallocate(allocations);
			}
		}

		internal void EnsureTextureValidity()
		{
			ProbeBrickPool state = m_State0;
			if (state != null)
			{
				state.EnsureTextureValidity();
				m_State1.EnsureTextureValidity();
			}
		}

		internal void Cleanup()
		{
			ProbeBrickPool state = m_State0;
			if (state != null)
			{
				state.m_Pool.Cleanup();
				m_State1.m_Pool.Cleanup();
			}
		}
	}
}
