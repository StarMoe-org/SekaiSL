using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using ReSekai.Decompiler;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering
{
	internal class ProbeBrickIndex
	{
		[global::System.SerializableAttribute]
		[global::System.Diagnostics.DebuggerDisplayAttribute("Brick [{position}, {subdivisionLevel}]")]
		public struct Brick : global::System.IEquatable<global::UnityEngine.Rendering.ProbeBrickIndex.Brick>
		{
			public global::UnityEngine.Vector3Int position;

			public int subdivisionLevel;

			internal Brick(global::UnityEngine.Vector3Int position, int subdivisionLevel)
			{
				this.position = position;
				this.subdivisionLevel = subdivisionLevel;
			}

			public bool Equals(Brick other)
			{
				int x = ((global::UnityEngine.Vector3Int)position).x;
				int y = ((global::UnityEngine.Vector3Int)position).y;
				if (x == ((global::UnityEngine.Vector3Int)other.position).x)
				{
					if (y != ((global::UnityEngine.Vector3Int)other.position).y)
					{
						return false;
					}
					if (((global::UnityEngine.Vector3Int)position).z != ((global::UnityEngine.Vector3Int)other.position).z)
					{
						return false;
					}
					return subdivisionLevel == other.subdivisionLevel;
				}
				return false;
			}
		}

		[global::System.Diagnostics.DebuggerDisplayAttribute("Brick [{brick.position}, {brick.subdivisionLevel}], {flattenedIdx}")]
		internal struct ReservedBrick
		{
			public Brick brick;

			public int flattenedIdx;
		}

		internal class VoxelMeta
		{
			public ProbeReferenceVolume.Cell cell;

			public global::System.Collections.Generic.List<ushort> brickIndices = new global::System.Collections.Generic.List<ushort>();

			public void Clear()
			{
				cell = null;
				brickIndices.Clear();
			}
		}

		internal class BrickMeta
		{
			public global::System.Collections.Generic.HashSet<global::UnityEngine.Vector3Int> voxels = new global::System.Collections.Generic.HashSet<global::UnityEngine.Vector3Int>();

			public global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.ReservedBrick> bricks = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.ReservedBrick>();

			public void Clear()
			{
				voxels.Clear();
				bricks.Clear();
			}
		}

		public struct CellIndexUpdateInfo
		{
			public int firstChunkIndex;

			public int numberOfChunks;

			public int minSubdivInCell;

			public global::UnityEngine.Vector3Int minValidBrickIndexForCellAtMaxRes;

			public global::UnityEngine.Vector3Int maxValidBrickIndexForCellAtMaxResPlusOne;

			public global::UnityEngine.Vector3Int cellPositionInBricksAtMaxRes;
		}

		internal const int kMaxSubdivisionLevels = 7;

		internal const int kIndexChunkSize = 243;

		private global::System.Collections.BitArray m_IndexChunks;

		private int m_IndexInChunks;

		private int m_NextFreeChunk;

		private int m_AvailableChunkCount;

		private global::UnityEngine.ComputeBuffer m_PhysicalIndexBuffer;

		private int[] m_PhysicalIndexBufferData;

		private global::UnityEngine.Vector3Int m_CenterRS;

		private global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3Int, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.VoxelMeta>> m_VoxelToBricks;

		private global::System.Collections.Generic.Dictionary<global::UnityEngine.Rendering.ProbeReferenceVolume.Cell, global::UnityEngine.Rendering.ProbeBrickIndex.BrickMeta> m_BricksToVoxels;

		private ObjectPool<BrickMeta> m_BrickMetaPool = new ObjectPool<BrickMeta>((BrickMeta x) =>
		{
			x.Clear();
		}, null, collectionCheck: false);

		private ObjectPool<global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.VoxelMeta>> m_VoxelMetaListPool = new ObjectPool<global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.VoxelMeta>>((global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.VoxelMeta> x) =>
		{
			int count = x.Count;
			x.Clear();
		}, null, collectionCheck: false);

		private ObjectPool<VoxelMeta> m_VoxelMetaPool = new ObjectPool<VoxelMeta>((VoxelMeta x) =>
		{
			x.Clear();
		}, null, collectionCheck: false);

		private bool m_NeedUpdateIndexComputeBuffer;

		private int m_UpdateMinIndex = int.MaxValue;

		private int m_UpdateMaxIndex = int.MinValue;

		private static ProbeReferenceVolume.Cell g_Cell;

		internal int estimatedVMemCost { get; private set; }

		private int GetVoxelSubdivLevel()
		{
			int maxSubdivision = ProbeReferenceVolume.instance.GetMaxSubdivision();
			return (maxSubdivision + -1 >= 3) ? 3 : (maxSubdivision + -1);
		}

		private int SizeOfPhysicalIndexFromBudget(ProbeVolumeTextureMemoryBudget memoryBudget)
		{
			return memoryBudget switch
			{
				ProbeVolumeTextureMemoryBudget.MemoryBudgetHigh => 64000000, 
				ProbeVolumeTextureMemoryBudget.MemoryBudgetLow => 16000000, 
				_ => 32000000, 
			};
		}

		internal ProbeBrickIndex(ProbeVolumeTextureMemoryBudget memoryBudget)
		{
			m_CenterRS = default;
			m_VoxelToBricks = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3Int, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.VoxelMeta>>();
			m_BricksToVoxels = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Rendering.ProbeReferenceVolume.Cell, global::UnityEngine.Rendering.ProbeBrickIndex.BrickMeta>();
			m_NeedUpdateIndexComputeBuffer = false;
			float num = memoryBudget switch
			{
				ProbeVolumeTextureMemoryBudget.MemoryBudgetHigh => 64000000f, 
				ProbeVolumeTextureMemoryBudget.MemoryBudgetLow => 16000000f, 
				_ => 32000000f, 
			};
			int indexInChunks;
			if ((float)global::System.Math.Ceiling(num / 243f) == float.PositiveInfinity)
			{
				indexInChunks = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling(num / 243f);
				indexInChunks = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			m_IndexInChunks = indexInChunks;
			int availableChunkCount;
			if ((float)global::System.Math.Ceiling(num / 243f) == float.PositiveInfinity)
			{
				availableChunkCount = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Ceiling(num / 243f);
				availableChunkCount = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			m_AvailableChunkCount = availableChunkCount;
			int num4;
			if ((float)global::System.Math.Ceiling(num / 243f) == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = (float)global::System.Math.Ceiling(num / 243f);
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int length;
			if (num4 > 1)
			{
				if ((float)global::System.Math.Ceiling(num / 243f) == float.PositiveInfinity)
				{
					length = int.MinValue;
				}
				else
				{
					float num6 = (float)global::System.Math.Ceiling(num / 243f);
					length = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
			}
			else
			{
				length = 1;
			}
			m_IndexChunks = new global::System.Collections.BitArray(length);
			int indexInChunks2 = m_IndexInChunks;
			m_PhysicalIndexBufferData = new int[indexInChunks2 * 243];
			m_PhysicalIndexBuffer = new global::UnityEngine.ComputeBuffer(indexInChunks2 * 243, 4, global::UnityEngine.ComputeBufferType.Structured);
			m_NextFreeChunk = 0;
			estimatedVMemCost = indexInChunks2 * 972;
			Clear();
		}

		public int GetRemainingChunkCount()
		{
			return m_AvailableChunkCount;
		}

		internal void UploadIndexData()
		{
			global::UnityEngine.ComputeBuffer physicalIndexBuffer = m_PhysicalIndexBuffer;
			int updateMinIndex = m_UpdateMinIndex;
			physicalIndexBuffer.SetData(m_PhysicalIndexBufferData, updateMinIndex, updateMinIndex, m_UpdateMaxIndex - updateMinIndex + 1);
			m_NeedUpdateIndexComputeBuffer = false;
			m_UpdateMinIndex = int.MaxValue;
			m_UpdateMaxIndex = int.MinValue;
		}

		internal void Clear()
		{
			int[] physicalIndexBufferData = m_PhysicalIndexBufferData;
			int num = physicalIndexBufferData.Length;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = 0L;
				while (true)
				{
					physicalIndexBufferData[(nint)num2] = -1;
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
				}
			}
			global::System.Collections.BitArray indexChunks = m_IndexChunks;
			m_NeedUpdateIndexComputeBuffer = true;
			m_UpdateMinIndex = 0;
			m_UpdateMaxIndex = num + -1;
			m_NextFreeChunk = 0;
			indexChunks.SetAll(value: false);
			foreach (global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.VoxelMeta> value in m_VoxelToBricks.Values)
			{
				foreach (VoxelMeta item in value)
				{
					m_VoxelMetaPool.Release(item);
				}
				m_VoxelMetaListPool.Release(value);
			}
			m_VoxelToBricks.Clear();
			foreach (BrickMeta value2 in m_BricksToVoxels.Values)
			{
				m_BrickMetaPool.Release(value2);
			}
			m_BricksToVoxels.Clear();
		}

		private void MapBrickToVoxels(Brick brick, global::System.Collections.Generic.HashSet<global::UnityEngine.Vector3Int> voxels)
		{
			int voxelSubdivLevel = GetVoxelSubdivLevel();
			float num = global::ReSekai.Decompiler.NativeImports.powf(3f, (brick.subdivisionLevel - voxelSubdivLevel) & ~((int)((uint)(brick.subdivisionLevel - voxelSubdivLevel) >> 31 << 31) >> 31));
			float num2 = global::ReSekai.Decompiler.NativeImports.powf(3f, brick.subdivisionLevel);
			float num3 = global::ReSekai.Decompiler.NativeImports.powf(3f, GetVoxelSubdivLevel());
			int num5;
			int num6;
			int num7;
			if (num != float.PositiveInfinity)
			{
				float num4 = num;
				if (((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) > 1)
				{
					int z = ((global::UnityEngine.Vector3Int)brick.position).z;
					int y = ((global::UnityEngine.Vector3Int)brick.position).y;
					num5 = ((global::UnityEngine.Vector3Int)brick.position).x;
					num6 = y;
					num7 = z;
					goto IL_0844;
				}
			}
			int num8;
			if (num3 == float.PositiveInfinity)
			{
				num8 = int.MinValue;
			}
			else
			{
				float num9 = num3;
				num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
			}
			int num10;
			if ((float)global::System.Math.Floor(1f / (float)num8 * (float)((global::UnityEngine.Vector3Int)brick.position).z) == float.PositiveInfinity)
			{
				num10 = int.MinValue;
			}
			else
			{
				int num11;
				if (num3 == float.PositiveInfinity)
				{
					num11 = int.MinValue;
				}
				else
				{
					float num12 = num3;
					num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
				}
				float num13 = (float)global::System.Math.Floor(1f / (float)num11 * (float)((global::UnityEngine.Vector3Int)brick.position).z);
				num10 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
			}
			int num14 = num10;
			int num15;
			if (num3 == float.PositiveInfinity)
			{
				num15 = int.MinValue;
			}
			else
			{
				float num16 = num3;
				num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
			}
			int num17 = num14 * num15;
			int num18;
			if (num3 == float.PositiveInfinity)
			{
				num18 = int.MinValue;
			}
			else
			{
				float num19 = num3;
				num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
			}
			int num20;
			if ((float)global::System.Math.Floor(1f / (float)num18 * (float)((global::UnityEngine.Vector3Int)brick.position).y) == float.PositiveInfinity)
			{
				num20 = int.MinValue;
			}
			else
			{
				int num21;
				if (num3 == float.PositiveInfinity)
				{
					num21 = int.MinValue;
				}
				else
				{
					float num22 = num3;
					num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
				}
				float num23 = (float)global::System.Math.Floor(1f / (float)num21 * (float)((global::UnityEngine.Vector3Int)brick.position).y);
				num20 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
			}
			int num24 = num20;
			int num25;
			if (num3 == float.PositiveInfinity)
			{
				num25 = int.MinValue;
			}
			else
			{
				float num26 = num3;
				num25 = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
			}
			int num27 = num24 * num25;
			int num28;
			if (num3 == float.PositiveInfinity)
			{
				num28 = int.MinValue;
			}
			else
			{
				float num29 = num3;
				num28 = ((num29 == num29) ? ((!(num29 < 2.1474836E+09f)) ? int.MaxValue : ((num29 > -2.1474836E+09f) ? ((int)num29) : int.MinValue)) : 0);
			}
			int num30;
			if ((float)global::System.Math.Floor(1f / (float)num28 * (float)((global::UnityEngine.Vector3Int)brick.position).x) == float.PositiveInfinity)
			{
				num30 = int.MinValue;
			}
			else
			{
				int num31;
				if (num3 == float.PositiveInfinity)
				{
					num31 = int.MinValue;
				}
				else
				{
					float num32 = num3;
					num31 = ((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0);
				}
				float num33 = (float)global::System.Math.Floor(1f / (float)num31 * (float)((global::UnityEngine.Vector3Int)brick.position).x);
				num30 = ((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0);
			}
			int num34 = num30;
			int num35;
			if (num3 == float.PositiveInfinity)
			{
				num35 = int.MinValue;
			}
			else
			{
				float num36 = num3;
				num35 = ((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0);
			}
			num5 = num34 * num35;
			num6 = num27;
			num7 = num17;
			IL_0844:
			int num37 = num7;
			int num38 = num7;
			int num39;
			if (num2 == float.PositiveInfinity)
			{
				num39 = int.MinValue;
			}
			else
			{
				float num40 = num2;
				num39 = ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0);
			}
			if (num37 >= num38 + num39)
			{
				return;
			}
			int num41 = num7;
			while (true)
			{
				int num42 = num6;
				int num43 = num6;
				int num44;
				if (num2 == float.PositiveInfinity)
				{
					num44 = int.MinValue;
				}
				else
				{
					float num45 = num2;
					num44 = ((num45 == num45) ? ((!(num45 < 2.1474836E+09f)) ? int.MaxValue : ((num45 > -2.1474836E+09f) ? ((int)num45) : int.MinValue)) : 0);
				}
				if (num42 < num43 + num44)
				{
					int num46 = num6;
					while (true)
					{
						int num47 = num5;
						int num48 = num5;
						int num49;
						if (num2 == float.PositiveInfinity)
						{
							num49 = int.MinValue;
						}
						else
						{
							float num50 = num2;
							num49 = ((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0);
						}
						if (num47 < num48 + num49)
						{
							int num51 = num5;
							while (true)
							{
								bool flag = voxels.Add(new global::UnityEngine.Vector3Int(num51, num46, num41));
								int num52 = num51;
								int num53;
								if (num3 == float.PositiveInfinity)
								{
									num53 = int.MinValue;
								}
								else
								{
									float num54 = num3;
									num53 = ((num54 == num54) ? ((!(num54 < 2.1474836E+09f)) ? int.MaxValue : ((num54 > -2.1474836E+09f) ? ((int)num54) : int.MinValue)) : 0);
								}
								int num55 = num52 + num53;
								int num56 = num5;
								int num57;
								if (num2 == float.PositiveInfinity)
								{
									num57 = int.MinValue;
								}
								else
								{
									float num58 = num2;
									num57 = ((num58 == num58) ? ((!(num58 < 2.1474836E+09f)) ? int.MaxValue : ((num58 > -2.1474836E+09f) ? ((int)num58) : int.MinValue)) : 0);
								}
								if (num55 >= num56 + num57)
								{
									break;
								}
								int num59 = num51;
								int num60;
								if (num3 == float.PositiveInfinity)
								{
									num60 = int.MinValue;
								}
								else
								{
									float num61 = num3;
									num60 = ((num61 == num61) ? ((num61 < 2.1474836E+09f) ? ((num61 > -2.1474836E+09f) ? ((int)num61) : int.MinValue) : int.MaxValue) : 0);
								}
								num51 = num59 + num60;
							}
						}
						int num62 = num46;
						int num63;
						if (num3 == float.PositiveInfinity)
						{
							num63 = int.MinValue;
						}
						else
						{
							float num64 = num3;
							num63 = ((num64 == num64) ? ((!(num64 < 2.1474836E+09f)) ? int.MaxValue : ((num64 > -2.1474836E+09f) ? ((int)num64) : int.MinValue)) : 0);
						}
						int num65 = num62 + num63;
						int num66 = num6;
						int num67;
						if (num2 == float.PositiveInfinity)
						{
							num67 = int.MinValue;
						}
						else
						{
							float num68 = num2;
							num67 = ((num68 == num68) ? ((!(num68 < 2.1474836E+09f)) ? int.MaxValue : ((num68 > -2.1474836E+09f) ? ((int)num68) : int.MinValue)) : 0);
						}
						if (num65 >= num66 + num67)
						{
							break;
						}
						int num69 = num46;
						int num70;
						if (num3 == float.PositiveInfinity)
						{
							num70 = int.MinValue;
						}
						else
						{
							float num71 = num3;
							num70 = ((num71 == num71) ? ((num71 < 2.1474836E+09f) ? ((num71 > -2.1474836E+09f) ? ((int)num71) : int.MinValue) : int.MaxValue) : 0);
						}
						num46 = num69 + num70;
					}
				}
				int num72 = num41;
				int num73;
				if (num3 == float.PositiveInfinity)
				{
					num73 = int.MinValue;
				}
				else
				{
					float num74 = num3;
					num73 = ((num74 == num74) ? ((!(num74 < 2.1474836E+09f)) ? int.MaxValue : ((num74 > -2.1474836E+09f) ? ((int)num74) : int.MinValue)) : 0);
				}
				int num75 = num72 + num73;
				int num76 = num7;
				int num77;
				if (num2 == float.PositiveInfinity)
				{
					num77 = int.MinValue;
				}
				else
				{
					float num78 = num2;
					num77 = ((num78 == num78) ? ((!(num78 < 2.1474836E+09f)) ? int.MaxValue : ((num78 > -2.1474836E+09f) ? ((int)num78) : int.MinValue)) : 0);
				}
				if (num75 >= num76 + num77)
				{
					break;
				}
				int num79 = num41;
				int num80;
				if (num3 == float.PositiveInfinity)
				{
					num80 = int.MinValue;
				}
				else
				{
					float num81 = num3;
					num80 = ((num81 == num81) ? ((num81 < 2.1474836E+09f) ? ((num81 > -2.1474836E+09f) ? ((int)num81) : int.MinValue) : int.MaxValue) : 0);
				}
				num41 = num79 + num80;
			}
		}

		private void ClearVoxel(global::UnityEngine.Vector3Int pos, CellIndexUpdateInfo cellInfo)
		{
			ClipToIndexSpace(pos, GetVoxelSubdivLevel(), out var outMinpos, out var outMaxpos, cellInfo);
			UpdatePhysicalIndex(outMinpos, outMaxpos, -1, cellInfo);
		}

		internal void GetRuntimeResources(ref ProbeReferenceVolume.RuntimeResources rr)
		{
			if (m_NeedUpdateIndexComputeBuffer)
			{
				UploadIndexData();
			}
			rr.index = m_PhysicalIndexBuffer;
		}

		internal void Cleanup()
		{
			CoreUtils.SafeRelease(m_PhysicalIndexBuffer);
			m_PhysicalIndexBuffer = null;
		}

		private int MergeIndex(int index, int size)
		{
			return (index & 0xFFFFFFF) | ((size & 7) << 28) | (int)((uint)index >> 31 << 31);
		}

		internal bool AssignIndexChunksToCell(int bricksCount, ref CellIndexUpdateInfo cellUpdateInfo, bool ignoreErrorLog)
		{
			if (m_IndexInChunks >= 1)
			{
				int num = 0;
				while (true)
				{
					if (!m_IndexChunks[num])
					{
						int indexInChunks = m_IndexInChunks;
						int num2 = num;
						int num3;
						if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
						{
							num3 = int.MinValue;
						}
						else
						{
							float num4 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
							num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
						}
						if (num2 + num3 < indexInChunks)
						{
							int num5 = num;
							int num6 = num;
							int num7;
							if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
							{
								num7 = int.MinValue;
							}
							else
							{
								float num8 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
								num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
							}
							int num9;
							if (num5 < num6 + num7)
							{
								num9 = 0;
								while (!m_IndexChunks[num + num9])
								{
									int num10;
									if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
									{
										num10 = int.MinValue;
									}
									else
									{
										float num11 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
										num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
									}
									if (num10 == num9 + 1)
									{
										goto IL_03c2;
									}
									num9++;
								}
							}
							else
							{
								num9 = 0;
							}
							int num12 = num9;
							int num13;
							if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
							{
								num13 = int.MinValue;
							}
							else
							{
								float num14 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
								num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
							}
							if (num12 == num13)
							{
								goto IL_03c2;
							}
						}
					}
					if (num + 1 >= m_IndexInChunks)
					{
						break;
					}
					num++;
					continue;
					IL_03c2:
					cellUpdateInfo.firstChunkIndex = num;
					int numberOfChunks;
					if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
					{
						numberOfChunks = int.MinValue;
					}
					else
					{
						float num15 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
						numberOfChunks = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
					}
					cellUpdateInfo.numberOfChunks = numberOfChunks;
					int num16 = num;
					int num17 = num;
					int num18;
					if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
					{
						num18 = int.MinValue;
					}
					else
					{
						float num19 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
						num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
					}
					if (num16 < num17 + num18)
					{
						int num20 = 0;
						while (true)
						{
							m_IndexChunks[num + num20] = true;
							int num21;
							if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
							{
								num21 = int.MinValue;
							}
							else
							{
								float num22 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
								num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
							}
							if (num21 == num20 + 1)
							{
								break;
							}
							num20++;
						}
					}
					int nextFreeChunk = m_NextFreeChunk;
					int availableChunkCount = m_AvailableChunkCount;
					int num23 = num;
					int num24;
					if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
					{
						num24 = int.MinValue;
					}
					else
					{
						float num25 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
						num24 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
					}
					int nextFreeChunk2;
					if (num23 + num24 - nextFreeChunk > 0)
					{
						int num26 = num;
						int num27;
						if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
						{
							num27 = int.MinValue;
						}
						else
						{
							float num28 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
							num27 = ((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0);
						}
						nextFreeChunk2 = num26 + num27;
					}
					else
					{
						nextFreeChunk2 = nextFreeChunk;
					}
					m_NextFreeChunk = nextFreeChunk2;
					int num29 = availableChunkCount;
					int num30;
					if ((float)global::System.Math.Ceiling((float)bricksCount / 243f) == float.PositiveInfinity)
					{
						num30 = int.MinValue;
					}
					else
					{
						float num31 = (float)global::System.Math.Ceiling((float)bricksCount / 243f);
						num30 = ((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0);
					}
					m_AvailableChunkCount = num29 - num30;
					return true;
				}
			}
			if (!ignoreErrorLog)
			{
				global::UnityEngine.Debug.LogError("APV Index Allocation failed.");
			}
			return false;
		}

		public unsafe void AddBricks(ProbeReferenceVolume.Cell cell, global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.ProbeBrickIndex.Brick> bricks, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> allocations, int allocationSize, int poolWidth, int poolHeight, CellIndexUpdateInfo cellInfo)
		{
			g_Cell = cell;
			BrickMeta brickMeta = m_BrickMetaPool.Get();
			m_BricksToVoxels.Add(cell, brickMeta);
			global::System.Collections.Generic.HashSet<global::UnityEngine.Vector3Int>.Enumerator enumerator2;
			if (allocations.Count >= 1)
			{
				int num = 0;
				int num2 = 0;
				short num3 = 0;
				while (true)
				{
					ProbeBrickPool.BrickChunkAlloc brickChunkAlloc = allocations[num];
					if (((bricks.Length - num2 <= allocationSize) ? (bricks.Length - num2) : allocationSize) >= 1)
					{
						int num4 = num2;
						int x = brickChunkAlloc.x;
						short num5 = num3;
						int num6 = x;
						int num7 = num4;
						while (true)
						{
							Brick brick = *(Brick*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bricks) + (num7 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(Brick));
							int z = ((global::UnityEngine.Vector3Int)((Brick*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bricks) + (num7 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(Brick)))->position).z;
							int subdivisionLevel = ((Brick*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bricks) + (num7 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(Brick)))->subdivisionLevel;
							MapBrickToVoxels(brick, brickMeta.voxels);
							brickMeta.bricks.Add(new ReservedBrick
							{
								brick = brick,
								flattenedIdx = ((((num6 & 0xFFFFFFF) + (((((brickChunkAlloc.y & 0xFFFFFFF) + (((brickChunkAlloc.z & 0xFFFFFFF) * (poolHeight & 0xFFFFFFF)) & 0xFFFFFFF)) & 0xFFFFFFF) * (poolWidth & 0xFFFFFFF)) & 0xFFFFFFF)) & 0xFFFFFFF) | ((subdivisionLevel & 7) << 28) | (int)((uint)(num6 + poolWidth * (brickChunkAlloc.y + poolHeight * brickChunkAlloc.z)) >> 31 << 31))
							});
							foreach (global::UnityEngine.Vector3Int voxel in brickMeta.voxels)
							{
								global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.VoxelMeta> list;
								if (m_VoxelToBricks.TryGetValue(voxel, out var value))
								{
									list = value;
								}
								else
								{
									list = m_VoxelMetaListPool.Get();
									m_VoxelToBricks.Add(voxel, list);
								}
								int num8 = list.FindIndex((VoxelMeta lhs) => lhs.cell == g_Cell);
								global::System.Collections.Generic.List<ushort> brickIndices;
								if (num8 != -1)
								{
									brickIndices = list[num8].brickIndices;
								}
								else
								{
									VoxelMeta voxelMeta = m_VoxelMetaPool.Get();
									voxelMeta.cell = cell;
									list.Add(voxelMeta);
									brickIndices = voxelMeta.brickIndices;
								}
								brickIndices.Add((ushort)num5);
							}
							if (num7 + 1 == num2 + ((bricks.Length - num2 <= allocationSize) ? (bricks.Length - num2) : allocationSize))
							{
								break;
							}
							num7++;
							num6 += 4;
							num5 = (short)((ushort)num5 + (ushort)1);
						}
						int num9 = num2 + ((bricks.Length - num2 <= allocationSize) ? (bricks.Length - num2) : allocationSize);
						num3 = (short)((ushort)num3 + (ushort)(((bricks.Length - num2 <= allocationSize) ? (bricks.Length - num2) : allocationSize) & 0xFFFF));
						num2 = num9;
					}
					if (num + 1 >= allocations.Count)
					{
						break;
					}
					num++;
				}
				enumerator2 = brickMeta.voxels.GetEnumerator();
			}
			else
			{
				enumerator2 = brickMeta.voxels.GetEnumerator();
			}
			try
			{
				while (enumerator2.MoveNext())
				{
					UpdateIndexForVoxel(enumerator2.Current, cellInfo);
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		public void RemoveBricks(ProbeReferenceVolume.CellInfo cellInfo)
		{
			if (!m_BricksToVoxels.ContainsKey(cellInfo.cell))
			{
				return;
			}
			int num = cellInfo.updateInfo.firstChunkIndex;
			CellIndexUpdateInfo updateInfo = cellInfo.updateInfo;
			int numberOfChunks = cellInfo.updateInfo.numberOfChunks;
			g_Cell = cellInfo.cell;
			BrickMeta brickMeta = m_BricksToVoxels[cellInfo.cell];
			foreach (global::UnityEngine.Vector3Int voxel in brickMeta.voxels)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.VoxelMeta> list = m_VoxelToBricks[voxel];
				int num2 = list.FindIndex((VoxelMeta lhs) => lhs.cell == g_Cell);
				if ((uint)num2 >> 31 << 31 == 0)
				{
					m_VoxelMetaPool.Release(list[num2]);
					list.RemoveAt(num2);
					if (list.Count >= 1)
					{
						UpdateIndexForVoxel(voxel, updateInfo);
						continue;
					}
					ClearVoxel(voxel, updateInfo);
					m_VoxelMetaListPool.Release(list);
					bool flag = m_VoxelToBricks.Remove(voxel);
				}
			}
			m_BrickMetaPool.Release(brickMeta);
			bool flag2 = m_BricksToVoxels.Remove(cellInfo.cell);
			if (num < numberOfChunks + num)
			{
				int num3 = numberOfChunks;
				while (true)
				{
					m_IndexChunks[num] = false;
					if (num3 == 1)
					{
						break;
					}
					num++;
					num3 += -1;
				}
				m_AvailableChunkCount += numberOfChunks;
			}
			else
			{
				m_AvailableChunkCount += numberOfChunks;
			}
		}

		private void UpdateIndexForVoxel(global::UnityEngine.Vector3Int voxel, CellIndexUpdateInfo cellInfo)
		{
			ClearVoxel(voxel, cellInfo);
			foreach (VoxelMeta item in m_VoxelToBricks[voxel])
			{
				UpdateIndexForVoxel(voxel, m_BricksToVoxels[item.cell].bricks, null, cellInfo);
			}
		}

		private void UpdatePhysicalIndex(global::UnityEngine.Vector3Int brickMin, global::UnityEngine.Vector3Int brickMax, int value, CellIndexUpdateInfo cellInfo)
		{
			float num = global::ReSekai.Decompiler.NativeImports.powf(3f, cellInfo.minSubdivInCell);
			float num2 = global::ReSekai.Decompiler.NativeImports.powf(3f, cellInfo.minSubdivInCell);
			if (ProbeReferenceVolume.instance == null)
			{
				throw new global::System.NullReferenceException();
			}
			float num3 = global::ReSekai.Decompiler.NativeImports.powf(3f, cellInfo.minSubdivInCell);
			int num4 = brickMax.z - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z;
			int num5;
			if (num2 == float.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				float num6 = num2;
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			int num7 = num5;
			int num8 = num4;
			uint num9 = num7 switch
			{
				0 => 0u, 
				-1 => (uint)(-num8), 
				_ => (uint)(num8 / num7), 
			};
			int num10 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).z;
			int num11;
			if (num3 == float.PositiveInfinity)
			{
				num11 = int.MinValue;
			}
			else
			{
				float num12 = num3;
				num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
			}
			int num13 = num11;
			int num14 = num10;
			int num15 = global::System.Math.Max(0, (int)num9 - num13 switch
			{
				0 => 0, 
				-1 => -num14, 
				_ => num14 / num13, 
			} + -1);
			int num16 = brickMax.x - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x;
			int num17;
			if (num2 == float.PositiveInfinity)
			{
				num17 = int.MinValue;
			}
			else
			{
				float num18 = num2;
				num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
			}
			int num19 = num17;
			int num20 = num16;
			uint num21 = num19 switch
			{
				0 => 0u, 
				-1 => (uint)(-num20), 
				_ => (uint)(num20 / num19), 
			};
			int num22 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
			int num23;
			if (num3 == float.PositiveInfinity)
			{
				num23 = int.MinValue;
			}
			else
			{
				float num24 = num3;
				num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
			}
			int num25 = num23;
			int num26 = num22;
			int num27 = global::System.Math.Max(0, (int)num21 - num25 switch
			{
				0 => 0, 
				-1 => -num26, 
				_ => num26 / num25, 
			} + -1);
			int num28 = brickMax.y - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y;
			int num29;
			if (num2 == float.PositiveInfinity)
			{
				num29 = int.MinValue;
			}
			else
			{
				float num30 = num2;
				num29 = ((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
			}
			int num31 = num29;
			int num32 = num28;
			uint num33 = num31 switch
			{
				0 => 0u, 
				-1 => (uint)(-num32), 
				_ => (uint)(num32 / num31), 
			};
			int num34 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
			int num35;
			if (num3 == float.PositiveInfinity)
			{
				num35 = int.MinValue;
			}
			else
			{
				float num36 = num3;
				num35 = ((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0);
			}
			int num37 = num35;
			int num38 = num34;
			int num39 = global::System.Math.Max(0, (int)num33 - num37 switch
			{
				0 => 0, 
				-1 => -num38, 
				_ => num38 / num37, 
			} + -1);
			int updateMinIndex = m_UpdateMinIndex;
			int num40 = cellInfo.firstChunkIndex * 243;
			int num41 = brickMin.y - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y;
			int num42;
			if (num == float.PositiveInfinity)
			{
				num42 = int.MinValue;
			}
			else
			{
				float num43 = num;
				num42 = ((num43 == num43) ? ((!(num43 < 2.1474836E+09f)) ? int.MaxValue : ((num43 > -2.1474836E+09f) ? ((int)num43) : int.MinValue)) : 0);
			}
			int num44 = num42;
			int num45 = num41;
			uint num46 = num44 switch
			{
				0 => 0u, 
				-1 => (uint)(-num45), 
				_ => (uint)(num45 / num44), 
			};
			int num47 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
			int num48;
			if (num3 == float.PositiveInfinity)
			{
				num48 = int.MinValue;
			}
			else
			{
				float num49 = num3;
				num48 = ((num49 == num49) ? ((!(num49 < 2.1474836E+09f)) ? int.MaxValue : ((num49 > -2.1474836E+09f) ? ((int)num49) : int.MinValue)) : 0);
			}
			int num50 = num48;
			int num51 = num47;
			int num52 = num40 + ((int)num46 - num50 switch
			{
				0 => 0, 
				-1 => -num51, 
				_ => num51 / num50, 
			});
			int num53 = brickMin.x - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x;
			int num54;
			if (num == float.PositiveInfinity)
			{
				num54 = int.MinValue;
			}
			else
			{
				float num55 = num;
				num54 = ((num55 == num55) ? ((!(num55 < 2.1474836E+09f)) ? int.MaxValue : ((num55 > -2.1474836E+09f) ? ((int)num55) : int.MinValue)) : 0);
			}
			int num56 = num54;
			int num57 = num53;
			uint num58 = num56 switch
			{
				0 => 0u, 
				-1 => (uint)(-num57), 
				_ => (uint)(num57 / num56), 
			};
			int num59 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
			int num60;
			if (num3 == float.PositiveInfinity)
			{
				num60 = int.MinValue;
			}
			else
			{
				float num61 = num3;
				num60 = ((num61 == num61) ? ((!(num61 < 2.1474836E+09f)) ? int.MaxValue : ((num61 > -2.1474836E+09f) ? ((int)num61) : int.MinValue)) : 0);
			}
			int num62 = num60;
			int num63 = num59;
			uint num64 = num58 - (uint)(num62 switch
			{
				0 => 0, 
				-1 => -num63, 
				_ => num63 / num62, 
			});
			int num65 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y;
			int num66;
			if (num3 == float.PositiveInfinity)
			{
				num66 = int.MinValue;
			}
			else
			{
				float num67 = num3;
				num66 = ((num67 == num67) ? ((!(num67 < 2.1474836E+09f)) ? int.MaxValue : ((num67 > -2.1474836E+09f) ? ((int)num67) : int.MinValue)) : 0);
			}
			int num68 = num66;
			int num69 = num65;
			uint num70 = num68 switch
			{
				0 => 0u, 
				-1 => (uint)(-num69), 
				_ => (uint)(num69 / num68), 
			};
			int num71 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
			int num72;
			if (num3 == float.PositiveInfinity)
			{
				num72 = int.MinValue;
			}
			else
			{
				float num73 = num3;
				num72 = ((num73 == num73) ? ((!(num73 < 2.1474836E+09f)) ? int.MaxValue : ((num73 > -2.1474836E+09f) ? ((int)num73) : int.MinValue)) : 0);
			}
			int num74 = num72;
			int num75 = num71;
			int num76 = num52 + (int)num64 * ((int)num70 - num74 switch
			{
				0 => 0, 
				-1 => -num75, 
				_ => num75 / num74, 
			});
			int num77 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).x;
			int num78;
			if (num3 == float.PositiveInfinity)
			{
				num78 = int.MinValue;
			}
			else
			{
				float num79 = num3;
				num78 = ((num79 == num79) ? ((!(num79 < 2.1474836E+09f)) ? int.MaxValue : ((num79 > -2.1474836E+09f) ? ((int)num79) : int.MinValue)) : 0);
			}
			int num80 = num78;
			int num81 = num77;
			uint num82 = num80 switch
			{
				0 => 0u, 
				-1 => (uint)(-num81), 
				_ => (uint)(num81 / num80), 
			};
			int num83 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
			int num84;
			if (num3 == float.PositiveInfinity)
			{
				num84 = int.MinValue;
			}
			else
			{
				float num85 = num3;
				num84 = ((num85 == num85) ? ((!(num85 < 2.1474836E+09f)) ? int.MaxValue : ((num85 > -2.1474836E+09f) ? ((int)num85) : int.MinValue)) : 0);
			}
			int num86 = num84;
			int num87 = num83;
			uint num88 = num82 - (uint)(num86 switch
			{
				0 => 0, 
				-1 => -num87, 
				_ => num87 / num86, 
			});
			int num89 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y;
			int num90;
			if (num3 == float.PositiveInfinity)
			{
				num90 = int.MinValue;
			}
			else
			{
				float num91 = num3;
				num90 = ((num91 == num91) ? ((!(num91 < 2.1474836E+09f)) ? int.MaxValue : ((num91 > -2.1474836E+09f) ? ((int)num91) : int.MinValue)) : 0);
			}
			int num92 = num90;
			int num93 = num89;
			uint num94 = num92 switch
			{
				0 => 0u, 
				-1 => (uint)(-num93), 
				_ => (uint)(num93 / num92), 
			};
			int num95 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
			int num96;
			if (num3 == float.PositiveInfinity)
			{
				num96 = int.MinValue;
			}
			else
			{
				float num97 = num3;
				num96 = ((num97 == num97) ? ((!(num97 < 2.1474836E+09f)) ? int.MaxValue : ((num97 > -2.1474836E+09f) ? ((int)num97) : int.MinValue)) : 0);
			}
			int num98 = num96;
			int num99 = num95;
			uint num100 = num88 * (uint)((int)num94 - num98 switch
			{
				0 => 0, 
				-1 => -num99, 
				_ => num99 / num98, 
			});
			int num101 = brickMin.z - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z;
			int num102;
			if (num == float.PositiveInfinity)
			{
				num102 = int.MinValue;
			}
			else
			{
				float num103 = num;
				num102 = ((num103 == num103) ? ((!(num103 < 2.1474836E+09f)) ? int.MaxValue : ((num103 > -2.1474836E+09f) ? ((int)num103) : int.MinValue)) : 0);
			}
			int num104 = num102;
			int num105 = num101;
			uint num106 = num104 switch
			{
				0 => 0u, 
				-1 => (uint)(-num105), 
				_ => (uint)(num105 / num104), 
			};
			int num107 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).z;
			int num108;
			if (num3 == float.PositiveInfinity)
			{
				num108 = int.MinValue;
			}
			else
			{
				float num109 = num3;
				num108 = ((num109 == num109) ? ((!(num109 < 2.1474836E+09f)) ? int.MaxValue : ((num109 > -2.1474836E+09f) ? ((int)num109) : int.MinValue)) : 0);
			}
			int num110 = num108;
			int num111 = num107;
			int updateMinIndex2 = global::System.Math.Min(updateMinIndex, num76 + (int)num100 * ((int)num106 - num110 switch
			{
				0 => 0, 
				-1 => -num111, 
				_ => num111 / num110, 
			}));
			int updateMaxIndex = m_UpdateMaxIndex;
			m_UpdateMinIndex = updateMinIndex2;
			int num112 = cellInfo.firstChunkIndex * 243;
			int num113 = num15;
			int num114 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).x;
			int num115;
			if (num3 == float.PositiveInfinity)
			{
				num115 = int.MinValue;
			}
			else
			{
				float num116 = num3;
				num115 = ((num116 == num116) ? ((!(num116 < 2.1474836E+09f)) ? int.MaxValue : ((num116 > -2.1474836E+09f) ? ((int)num116) : int.MinValue)) : 0);
			}
			int num117 = num115;
			int num118 = num114;
			uint num119 = num117 switch
			{
				0 => 0u, 
				-1 => (uint)(-num118), 
				_ => (uint)(num118 / num117), 
			};
			int num120 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
			int num121;
			if (num3 == float.PositiveInfinity)
			{
				num121 = int.MinValue;
			}
			else
			{
				float num122 = num3;
				num121 = ((num122 == num122) ? ((!(num122 < 2.1474836E+09f)) ? int.MaxValue : ((num122 > -2.1474836E+09f) ? ((int)num122) : int.MinValue)) : 0);
			}
			int num123 = num121;
			int num124 = num120;
			uint num125 = num119 - (uint)(num123 switch
			{
				0 => 0, 
				-1 => -num124, 
				_ => num124 / num123, 
			});
			int num126 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y;
			int num127;
			if (num3 == float.PositiveInfinity)
			{
				num127 = int.MinValue;
			}
			else
			{
				float num128 = num3;
				num127 = ((num128 == num128) ? ((!(num128 < 2.1474836E+09f)) ? int.MaxValue : ((num128 > -2.1474836E+09f) ? ((int)num128) : int.MinValue)) : 0);
			}
			int num129 = num127;
			int num130 = num126;
			uint num131 = num129 switch
			{
				0 => 0u, 
				-1 => (uint)(-num130), 
				_ => (uint)(num130 / num129), 
			};
			int num132 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
			int num133;
			if (num3 == float.PositiveInfinity)
			{
				num133 = int.MinValue;
			}
			else
			{
				float num134 = num3;
				num133 = ((num134 == num134) ? ((!(num134 < 2.1474836E+09f)) ? int.MaxValue : ((num134 > -2.1474836E+09f) ? ((int)num134) : int.MinValue)) : 0);
			}
			int num135 = num133;
			int num136 = num132;
			int num137 = num112 + num113 * ((int)num125 * ((int)num131 - num135 switch
			{
				0 => 0, 
				-1 => -num136, 
				_ => num136 / num135, 
			}));
			int num138 = num27;
			int num139 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y;
			int num140;
			if (num3 == float.PositiveInfinity)
			{
				num140 = int.MinValue;
			}
			else
			{
				float num141 = num3;
				num140 = ((num141 == num141) ? ((!(num141 < 2.1474836E+09f)) ? int.MaxValue : ((num141 > -2.1474836E+09f) ? ((int)num141) : int.MinValue)) : 0);
			}
			int num142 = num140;
			int num143 = num139;
			uint num144 = num142 switch
			{
				0 => 0u, 
				-1 => (uint)(-num143), 
				_ => (uint)(num143 / num142), 
			};
			int num145 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
			int num146;
			if (num3 == float.PositiveInfinity)
			{
				num146 = int.MinValue;
			}
			else
			{
				float num147 = num3;
				num146 = ((num147 == num147) ? ((!(num147 < 2.1474836E+09f)) ? int.MaxValue : ((num147 > -2.1474836E+09f) ? ((int)num147) : int.MinValue)) : 0);
			}
			int num148 = num146;
			int num149 = num145;
			m_UpdateMaxIndex = global::System.Math.Max(updateMaxIndex, num137 + num138 * ((int)num144 - num148 switch
			{
				0 => 0, 
				-1 => -num149, 
				_ => num149 / num148, 
			}) + num39);
			int num150 = brickMin.x - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x;
			int num151;
			if (num == float.PositiveInfinity)
			{
				num151 = int.MinValue;
			}
			else
			{
				float num152 = num;
				num151 = ((num152 == num152) ? ((!(num152 < 2.1474836E+09f)) ? int.MaxValue : ((num152 > -2.1474836E+09f) ? ((int)num152) : int.MinValue)) : 0);
			}
			int num153 = num151;
			int num154 = num150;
			uint num155 = num153 switch
			{
				0 => 0u, 
				-1 => (uint)(-num154), 
				_ => (uint)(num154 / num153), 
			};
			int num156 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
			int num157;
			if (num3 == float.PositiveInfinity)
			{
				num157 = int.MinValue;
			}
			else
			{
				float num158 = num3;
				num157 = ((num158 == num158) ? ((!(num158 < 2.1474836E+09f)) ? int.MaxValue : ((num158 > -2.1474836E+09f) ? ((int)num158) : int.MinValue)) : 0);
			}
			int num159 = num157;
			int num160 = num156;
			int num161 = (int)num155 - num159 switch
			{
				0 => 0, 
				-1 => -num160, 
				_ => num160 / num159, 
			};
			int num162 = brickMax.x - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x;
			int num163;
			if (num2 == float.PositiveInfinity)
			{
				num163 = int.MinValue;
			}
			else
			{
				float num164 = num2;
				num163 = ((num164 == num164) ? ((!(num164 < 2.1474836E+09f)) ? int.MaxValue : ((num164 > -2.1474836E+09f) ? ((int)num164) : int.MinValue)) : 0);
			}
			int num165 = num163;
			int num166 = num162;
			uint num167 = num165 switch
			{
				0 => 0u, 
				-1 => (uint)(-num166), 
				_ => (uint)(num166 / num165), 
			};
			int num168 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
			int num169;
			if (num3 == float.PositiveInfinity)
			{
				num169 = int.MinValue;
			}
			else
			{
				float num170 = num3;
				num169 = ((num170 == num170) ? ((!(num170 < 2.1474836E+09f)) ? int.MaxValue : ((num170 > -2.1474836E+09f) ? ((int)num170) : int.MinValue)) : 0);
			}
			int num171 = num169;
			int num172 = num168;
			if (num161 < (int)num167 - num171 switch
			{
				0 => 0, 
				-1 => -num172, 
				_ => num172 / num171, 
			})
			{
				int num173 = brickMin.x - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x;
				int num174;
				if (num == float.PositiveInfinity)
				{
					num174 = int.MinValue;
				}
				else
				{
					float num175 = num;
					num174 = ((num175 == num175) ? ((!(num175 < 2.1474836E+09f)) ? int.MaxValue : ((num175 > -2.1474836E+09f) ? ((int)num175) : int.MinValue)) : 0);
				}
				int num176 = num174;
				int num177 = num173;
				uint num178 = num176 switch
				{
					0 => 0u, 
					-1 => (uint)(-num177), 
					_ => (uint)(num177 / num176), 
				};
				int num179 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
				int num180;
				if (num3 == float.PositiveInfinity)
				{
					num180 = int.MinValue;
				}
				else
				{
					float num181 = num3;
					num180 = ((num181 == num181) ? ((!(num181 < 2.1474836E+09f)) ? int.MaxValue : ((num181 > -2.1474836E+09f) ? ((int)num181) : int.MinValue)) : 0);
				}
				int num182 = num180;
				int num183 = num179;
				int num184 = (int)num178 - num182 switch
				{
					0 => 0, 
					-1 => -num183, 
					_ => num183 / num182, 
				};
				int num185 = cellInfo.firstChunkIndex * 243;
				int num186 = brickMin.x - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x;
				int num187;
				if (num == float.PositiveInfinity)
				{
					num187 = int.MinValue;
				}
				else
				{
					float num188 = num;
					num187 = ((num188 == num188) ? ((!(num188 < 2.1474836E+09f)) ? int.MaxValue : ((num188 > -2.1474836E+09f) ? ((int)num188) : int.MinValue)) : 0);
				}
				int num189 = num187;
				int num190 = num186;
				uint num191 = num189 switch
				{
					0 => 0u, 
					-1 => (uint)(-num190), 
					_ => (uint)(num190 / num189), 
				};
				int num192 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).x;
				int num193;
				if (num3 == float.PositiveInfinity)
				{
					num193 = int.MinValue;
				}
				else
				{
					float num194 = num3;
					num193 = ((num194 == num194) ? ((!(num194 < 2.1474836E+09f)) ? int.MaxValue : ((num194 > -2.1474836E+09f) ? ((int)num194) : int.MinValue)) : 0);
				}
				int num195 = num193;
				int num196 = num192;
				uint num197 = num195 switch
				{
					0 => 0u, 
					-1 => (uint)(-num196), 
					_ => (uint)(num196 / num195), 
				};
				int num198 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
				int num199;
				if (num3 == float.PositiveInfinity)
				{
					num199 = int.MinValue;
				}
				else
				{
					float num200 = num3;
					num199 = ((num200 == num200) ? ((!(num200 < 2.1474836E+09f)) ? int.MaxValue : ((num200 > -2.1474836E+09f) ? ((int)num200) : int.MinValue)) : 0);
				}
				int num201 = num199;
				int num202 = num198;
				uint num203 = num197 - (uint)(num201 switch
				{
					0 => 0, 
					-1 => -num202, 
					_ => num202 / num201, 
				});
				int num204 = brickMin.z - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z;
				int num205;
				if (num == float.PositiveInfinity)
				{
					num205 = int.MinValue;
				}
				else
				{
					float num206 = num;
					num205 = ((num206 == num206) ? ((!(num206 < 2.1474836E+09f)) ? int.MaxValue : ((num206 > -2.1474836E+09f) ? ((int)num206) : int.MinValue)) : 0);
				}
				int num207 = num205;
				int num208 = num204;
				uint num209 = num207 switch
				{
					0 => 0u, 
					-1 => (uint)(-num208), 
					_ => (uint)(num208 / num207), 
				};
				int num210 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).z;
				int num211;
				if (num3 == float.PositiveInfinity)
				{
					num211 = int.MinValue;
				}
				else
				{
					float num212 = num3;
					num211 = ((num212 == num212) ? ((!(num212 < 2.1474836E+09f)) ? int.MaxValue : ((num212 > -2.1474836E+09f) ? ((int)num212) : int.MinValue)) : 0);
				}
				int num213 = num211;
				int num214 = num210;
				uint num215 = num191 + (uint)((int)num203 * ((int)num209 - num213 switch
				{
					0 => 0, 
					-1 => -num214, 
					_ => num214 / num213, 
				}));
				int num216 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
				int num217;
				if (num3 == float.PositiveInfinity)
				{
					num217 = int.MinValue;
				}
				else
				{
					float num218 = num3;
					num217 = ((num218 == num218) ? ((!(num218 < 2.1474836E+09f)) ? int.MaxValue : ((num218 > -2.1474836E+09f) ? ((int)num218) : int.MinValue)) : 0);
				}
				int num219 = num217;
				int num220 = num216;
				uint num221 = num215 - (uint)(num219 switch
				{
					0 => 0, 
					-1 => -num220, 
					_ => num220 / num219, 
				});
				int num222 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y;
				int num223;
				if (num3 == float.PositiveInfinity)
				{
					num223 = int.MinValue;
				}
				else
				{
					float num224 = num3;
					num223 = ((num224 == num224) ? ((!(num224 < 2.1474836E+09f)) ? int.MaxValue : ((num224 > -2.1474836E+09f) ? ((int)num224) : int.MinValue)) : 0);
				}
				int num225 = num223;
				int num226 = num222;
				uint num227 = num225 switch
				{
					0 => 0u, 
					-1 => (uint)(-num226), 
					_ => (uint)(num226 / num225), 
				};
				int num228 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
				int num229;
				if (num3 == float.PositiveInfinity)
				{
					num229 = int.MinValue;
				}
				else
				{
					float num230 = num3;
					num229 = ((num230 == num230) ? ((!(num230 < 2.1474836E+09f)) ? int.MaxValue : ((num230 > -2.1474836E+09f) ? ((int)num230) : int.MinValue)) : 0);
				}
				int num231 = num229;
				int num232 = num228;
				int num233 = num185 + (int)num221 * ((int)num227 - num231 switch
				{
					0 => 0, 
					-1 => -num232, 
					_ => num232 / num231, 
				});
				int num234 = brickMin.y - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y;
				int num235;
				if (num == float.PositiveInfinity)
				{
					num235 = int.MinValue;
				}
				else
				{
					float num236 = num;
					num235 = ((num236 == num236) ? ((!(num236 < 2.1474836E+09f)) ? int.MaxValue : ((num236 > -2.1474836E+09f) ? ((int)num236) : int.MinValue)) : 0);
				}
				int num237 = num235;
				int num238 = num234;
				uint num239 = num237 switch
				{
					0 => 0u, 
					-1 => (uint)(-num238), 
					_ => (uint)(num238 / num237), 
				};
				int num240 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
				int num241;
				if (num3 == float.PositiveInfinity)
				{
					num241 = int.MinValue;
				}
				else
				{
					float num242 = num3;
					num241 = ((num242 == num242) ? ((!(num242 < 2.1474836E+09f)) ? int.MaxValue : ((num242 > -2.1474836E+09f) ? ((int)num242) : int.MinValue)) : 0);
				}
				int num243 = num241;
				int num244 = num240;
				int num245 = num233 + ((int)num239 - num243 switch
				{
					0 => 0, 
					-1 => -num244, 
					_ => num244 / num243, 
				});
				int num246 = num184;
				while (true)
				{
					int num247 = brickMin.z - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z;
					int num248;
					if (num == float.PositiveInfinity)
					{
						num248 = int.MinValue;
					}
					else
					{
						float num249 = num;
						num248 = ((num249 == num249) ? ((!(num249 < 2.1474836E+09f)) ? int.MaxValue : ((num249 > -2.1474836E+09f) ? ((int)num249) : int.MinValue)) : 0);
					}
					int num250 = num248;
					int num251 = num247;
					uint num252 = num250 switch
					{
						0 => 0u, 
						-1 => (uint)(-num251), 
						_ => (uint)(num251 / num250), 
					};
					int num253 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).z;
					int num254;
					if (num3 == float.PositiveInfinity)
					{
						num254 = int.MinValue;
					}
					else
					{
						float num255 = num3;
						num254 = ((num255 == num255) ? ((!(num255 < 2.1474836E+09f)) ? int.MaxValue : ((num255 > -2.1474836E+09f) ? ((int)num255) : int.MinValue)) : 0);
					}
					int num256 = num254;
					int num257 = num253;
					int num258 = (int)num252 - num256 switch
					{
						0 => 0, 
						-1 => -num257, 
						_ => num257 / num256, 
					};
					int num259 = brickMax.z - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z;
					int num260;
					if (num2 == float.PositiveInfinity)
					{
						num260 = int.MinValue;
					}
					else
					{
						float num261 = num2;
						num260 = ((num261 == num261) ? ((!(num261 < 2.1474836E+09f)) ? int.MaxValue : ((num261 > -2.1474836E+09f) ? ((int)num261) : int.MinValue)) : 0);
					}
					int num262 = num260;
					int num263 = num259;
					uint num264 = num262 switch
					{
						0 => 0u, 
						-1 => (uint)(-num263), 
						_ => (uint)(num263 / num262), 
					};
					int num265 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).z;
					int num266;
					if (num3 == float.PositiveInfinity)
					{
						num266 = int.MinValue;
					}
					else
					{
						float num267 = num3;
						num266 = ((num267 == num267) ? ((!(num267 < 2.1474836E+09f)) ? int.MaxValue : ((num267 > -2.1474836E+09f) ? ((int)num267) : int.MinValue)) : 0);
					}
					int num268 = num266;
					int num269 = num265;
					if (num258 < (int)num264 - num268 switch
					{
						0 => 0, 
						-1 => -num269, 
						_ => num269 / num268, 
					})
					{
						int num270 = brickMin.z - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z;
						int num271;
						if (num == float.PositiveInfinity)
						{
							num271 = int.MinValue;
						}
						else
						{
							float num272 = num;
							num271 = ((num272 == num272) ? ((!(num272 < 2.1474836E+09f)) ? int.MaxValue : ((num272 > -2.1474836E+09f) ? ((int)num272) : int.MinValue)) : 0);
						}
						int num273 = num271;
						int num274 = num270;
						uint num275 = num273 switch
						{
							0 => 0u, 
							-1 => (uint)(-num274), 
							_ => (uint)(num274 / num273), 
						};
						int num276 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).z;
						int num277;
						if (num3 == float.PositiveInfinity)
						{
							num277 = int.MinValue;
						}
						else
						{
							float num278 = num3;
							num277 = ((num278 == num278) ? ((!(num278 < 2.1474836E+09f)) ? int.MaxValue : ((num278 > -2.1474836E+09f) ? ((int)num278) : int.MinValue)) : 0);
						}
						int num279 = num277;
						int num280 = num276;
						int num281 = (int)num275 - num279 switch
						{
							0 => 0, 
							-1 => -num280, 
							_ => num280 / num279, 
						};
						int num282 = num245;
						int num283 = num281;
						while (true)
						{
							int num284 = brickMin.y - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y;
							int num285;
							if (num == float.PositiveInfinity)
							{
								num285 = int.MinValue;
							}
							else
							{
								float num286 = num;
								num285 = ((num286 == num286) ? ((!(num286 < 2.1474836E+09f)) ? int.MaxValue : ((num286 > -2.1474836E+09f) ? ((int)num286) : int.MinValue)) : 0);
							}
							int num287 = num285;
							int num288 = num284;
							uint num289 = num287 switch
							{
								0 => 0u, 
								-1 => (uint)(-num288), 
								_ => (uint)(num288 / num287), 
							};
							int num290 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
							int num291;
							if (num3 == float.PositiveInfinity)
							{
								num291 = int.MinValue;
							}
							else
							{
								float num292 = num3;
								num291 = ((num292 == num292) ? ((!(num292 < 2.1474836E+09f)) ? int.MaxValue : ((num292 > -2.1474836E+09f) ? ((int)num292) : int.MinValue)) : 0);
							}
							int num293 = num291;
							int num294 = num290;
							int num295 = (int)num289 - num293 switch
							{
								0 => 0, 
								-1 => -num294, 
								_ => num294 / num293, 
							};
							int num296 = brickMax.y - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y;
							int num297;
							if (num2 == float.PositiveInfinity)
							{
								num297 = int.MinValue;
							}
							else
							{
								float num298 = num2;
								num297 = ((num298 == num298) ? ((!(num298 < 2.1474836E+09f)) ? int.MaxValue : ((num298 > -2.1474836E+09f) ? ((int)num298) : int.MinValue)) : 0);
							}
							int num299 = num297;
							int num300 = num296;
							uint num301 = num299 switch
							{
								0 => 0u, 
								-1 => (uint)(-num300), 
								_ => (uint)(num300 / num299), 
							};
							int num302 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
							int num303;
							if (num3 == float.PositiveInfinity)
							{
								num303 = int.MinValue;
							}
							else
							{
								float num304 = num3;
								num303 = ((num304 == num304) ? ((!(num304 < 2.1474836E+09f)) ? int.MaxValue : ((num304 > -2.1474836E+09f) ? ((int)num304) : int.MinValue)) : 0);
							}
							int num305 = num303;
							int num306 = num302;
							if (num295 < (int)num301 - num305 switch
							{
								0 => 0, 
								-1 => -num306, 
								_ => num306 / num305, 
							})
							{
								int[] physicalIndexBufferData = m_PhysicalIndexBufferData;
								int num307 = physicalIndexBufferData.Length;
								ulong num308 = (uint)num282;
								int num309 = brickMax.y - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y;
								int num310;
								if (num2 == float.PositiveInfinity)
								{
									num310 = int.MinValue;
								}
								else
								{
									float num311 = num2;
									num310 = ((num311 == num311) ? ((!(num311 < 2.1474836E+09f)) ? int.MaxValue : ((num311 > -2.1474836E+09f) ? ((int)num311) : int.MinValue)) : 0);
								}
								int num312 = num310;
								int num313 = num309;
								uint num314 = num312 switch
								{
									0 => 0u, 
									-1 => (uint)(-num313), 
									_ => (uint)(num313 / num312), 
								};
								int num315 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
								int num316;
								if (num3 == float.PositiveInfinity)
								{
									num316 = int.MinValue;
								}
								else
								{
									float num317 = num3;
									num316 = ((num317 == num317) ? ((!(num317 < 2.1474836E+09f)) ? int.MaxValue : ((num317 > -2.1474836E+09f) ? ((int)num317) : int.MinValue)) : 0);
								}
								int num318 = num316;
								int num319 = num315;
								uint num320 = num314 - (uint)(num318 switch
								{
									0 => 0, 
									-1 => -num319, 
									_ => num319 / num318, 
								});
								int num321 = brickMin.y - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y;
								int num322;
								if (num == float.PositiveInfinity)
								{
									num322 = int.MinValue;
								}
								else
								{
									float num323 = num;
									num322 = ((num323 == num323) ? ((!(num323 < 2.1474836E+09f)) ? int.MaxValue : ((num323 > -2.1474836E+09f) ? ((int)num323) : int.MinValue)) : 0);
								}
								int num324 = num322;
								int num325 = num321;
								uint num326 = num324 switch
								{
									0 => 0u, 
									-1 => (uint)(-num325), 
									_ => (uint)(num325 / num324), 
								};
								int num327 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
								int num328;
								if (num3 == float.PositiveInfinity)
								{
									num328 = int.MinValue;
								}
								else
								{
									float num329 = num3;
									num328 = ((num329 == num329) ? ((!(num329 < 2.1474836E+09f)) ? int.MaxValue : ((num329 > -2.1474836E+09f) ? ((int)num329) : int.MinValue)) : 0);
								}
								int num330 = num328;
								int num331 = num327;
								int num332 = (int)num320 - ((int)num326 - num330 switch
								{
									0 => 0, 
									-1 => -num331, 
									_ => num331 / num330, 
								});
								int num333 = num282;
								int num334 = num332;
								long num335 = (long)num308;
								while (true)
								{
									physicalIndexBufferData[(nint)num335] = value;
									if (num334 == 1)
									{
										break;
									}
									num335 = (uint)(num333 + 1);
									num334 += -1;
									num333++;
								}
							}
							int num336 = num283 + 1;
							int num337 = brickMax.z - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z;
							int num338;
							if (num2 == float.PositiveInfinity)
							{
								num338 = int.MinValue;
							}
							else
							{
								float num339 = num2;
								num338 = ((num339 == num339) ? ((!(num339 < 2.1474836E+09f)) ? int.MaxValue : ((num339 > -2.1474836E+09f) ? ((int)num339) : int.MinValue)) : 0);
							}
							int num340 = num338;
							int num341 = num337;
							uint num342 = num340 switch
							{
								0 => 0u, 
								-1 => (uint)(-num341), 
								_ => (uint)(num341 / num340), 
							};
							int num343 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).z;
							int num344;
							if (num3 == float.PositiveInfinity)
							{
								num344 = int.MinValue;
							}
							else
							{
								float num345 = num3;
								num344 = ((num345 == num345) ? ((!(num345 < 2.1474836E+09f)) ? int.MaxValue : ((num345 > -2.1474836E+09f) ? ((int)num345) : int.MinValue)) : 0);
							}
							int num346 = num344;
							int num347 = num343;
							if (num336 == (int)num342 - num346 switch
							{
								0 => 0, 
								-1 => -num347, 
								_ => num347 / num346, 
							})
							{
								break;
							}
							int num348 = num283 + 1;
							int num349 = num282;
							int num350 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).x;
							int num351;
							if (num3 == float.PositiveInfinity)
							{
								num351 = int.MinValue;
							}
							else
							{
								float num352 = num3;
								num351 = ((num352 == num352) ? ((!(num352 < 2.1474836E+09f)) ? int.MaxValue : ((num352 > -2.1474836E+09f) ? ((int)num352) : int.MinValue)) : 0);
							}
							int num353 = num351;
							int num354 = num350;
							uint num355 = num353 switch
							{
								0 => 0u, 
								-1 => (uint)(-num354), 
								_ => (uint)(num354 / num353), 
							};
							int num356 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
							int num357;
							if (num3 == float.PositiveInfinity)
							{
								num357 = int.MinValue;
							}
							else
							{
								float num358 = num3;
								num357 = ((num358 == num358) ? ((!(num358 < 2.1474836E+09f)) ? int.MaxValue : ((num358 > -2.1474836E+09f) ? ((int)num358) : int.MinValue)) : 0);
							}
							int num359 = num357;
							int num360 = num356;
							uint num361 = num355 - (uint)(num359 switch
							{
								0 => 0, 
								-1 => -num360, 
								_ => num360 / num359, 
							});
							int num362 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y;
							int num363;
							if (num3 == float.PositiveInfinity)
							{
								num363 = int.MinValue;
							}
							else
							{
								float num364 = num3;
								num363 = ((num364 == num364) ? ((!(num364 < 2.1474836E+09f)) ? int.MaxValue : ((num364 > -2.1474836E+09f) ? ((int)num364) : int.MinValue)) : 0);
							}
							int num365 = num363;
							int num366 = num362;
							uint num367 = num365 switch
							{
								0 => 0u, 
								-1 => (uint)(-num366), 
								_ => (uint)(num366 / num365), 
							};
							int num368 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
							int num369;
							if (num3 == float.PositiveInfinity)
							{
								num369 = int.MinValue;
							}
							else
							{
								float num370 = num3;
								num369 = ((num370 == num370) ? ((num370 < 2.1474836E+09f) ? ((num370 > -2.1474836E+09f) ? ((int)num370) : int.MinValue) : int.MaxValue) : 0);
							}
							int num371 = num369;
							int num372 = num368;
							num282 = num349 + (int)num361 * ((int)num367 - num371 switch
							{
								0 => 0, 
								-1 => -num372, 
								_ => num372 / num371, 
							});
							num283 = num348;
						}
					}
					int num373 = num246 + 1;
					int num374 = brickMax.x - ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x;
					int num375;
					if (num2 == float.PositiveInfinity)
					{
						num375 = int.MinValue;
					}
					else
					{
						float num376 = num2;
						num375 = ((num376 == num376) ? ((!(num376 < 2.1474836E+09f)) ? int.MaxValue : ((num376 > -2.1474836E+09f) ? ((int)num376) : int.MinValue)) : 0);
					}
					int num377 = num375;
					int num378 = num374;
					uint num379 = num377 switch
					{
						0 => 0u, 
						-1 => (uint)(-num378), 
						_ => (uint)(num378 / num377), 
					};
					int num380 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x;
					int num381;
					if (num3 == float.PositiveInfinity)
					{
						num381 = int.MinValue;
					}
					else
					{
						float num382 = num3;
						num381 = ((num382 == num382) ? ((!(num382 < 2.1474836E+09f)) ? int.MaxValue : ((num382 > -2.1474836E+09f) ? ((int)num382) : int.MinValue)) : 0);
					}
					int num383 = num381;
					int num384 = num380;
					if (num373 == (int)num379 - num383 switch
					{
						0 => 0, 
						-1 => -num384, 
						_ => num384 / num383, 
					})
					{
						break;
					}
					int num385 = num246 + 1;
					int num386 = num245;
					int num387 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y;
					int num388;
					if (num3 == float.PositiveInfinity)
					{
						num388 = int.MinValue;
					}
					else
					{
						float num389 = num3;
						num388 = ((num389 == num389) ? ((!(num389 < 2.1474836E+09f)) ? int.MaxValue : ((num389 > -2.1474836E+09f) ? ((int)num389) : int.MinValue)) : 0);
					}
					int num390 = num388;
					int num391 = num387;
					uint num392 = num390 switch
					{
						0 => 0u, 
						-1 => (uint)(-num391), 
						_ => (uint)(num391 / num390), 
					};
					int num393 = ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y;
					int num394;
					if (num3 == float.PositiveInfinity)
					{
						num394 = int.MinValue;
					}
					else
					{
						float num395 = num3;
						num394 = ((num395 == num395) ? ((num395 < 2.1474836E+09f) ? ((num395 > -2.1474836E+09f) ? ((int)num395) : int.MinValue) : int.MaxValue) : 0);
					}
					int num396 = num394;
					int num397 = num393;
					num245 = num386 + ((int)num392 - num396 switch
					{
						0 => 0, 
						-1 => -num397, 
						_ => num397 / num396, 
					});
					num246 = num385;
				}
				m_NeedUpdateIndexComputeBuffer = true;
			}
			else
			{
				m_NeedUpdateIndexComputeBuffer = true;
			}
		}

		private void ClipToIndexSpace(global::UnityEngine.Vector3Int pos, int subdiv, out global::UnityEngine.Vector3Int outMinpos, out global::UnityEngine.Vector3Int outMaxpos, CellIndexUpdateInfo cellInfo)
		{
			float num = global::ReSekai.Decompiler.NativeImports.powf(3f, subdiv);
			int x = ((global::UnityEngine.Vector3Int)m_CenterRS).x;
			int z = ((global::UnityEngine.Vector3Int)m_CenterRS).z;
			int x2 = global::UnityEngine.Vector3Int.one.x;
			int y = global::UnityEngine.Vector3Int.one.y;
			int z2 = global::UnityEngine.Vector3Int.one.z;
			outMinpos = new global::UnityEngine.Vector3Int((pos.x - x <= ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x) ? (((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).x + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x) : (pos.x - x), (pos.y <= ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y) ? (((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).y + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y) : pos.y, (pos.z - z <= ((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).z + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z) ? (((global::UnityEngine.Vector3Int)cellInfo.minValidBrickIndexForCellAtMaxRes).z + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z) : (pos.z - z));
			int num2 = pos.x - x;
			int num3;
			if (num == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = num;
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			int x3;
			if (num2 + num3 < ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).x + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x - x2)
			{
				int num5 = pos.x - x;
				int num6;
				if (num == float.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					float num7 = num;
					num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				x3 = num5 + num6;
			}
			else
			{
				x3 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).x + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).x - x2;
			}
			int num8;
			if (num == float.PositiveInfinity)
			{
				num8 = int.MinValue;
			}
			else
			{
				float num9 = num;
				num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
			}
			int y2;
			if (num8 + pos.y < ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y - y)
			{
				int num10;
				if (num == float.PositiveInfinity)
				{
					num10 = int.MinValue;
				}
				else
				{
					float num11 = num;
					num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
				}
				y2 = num10 + pos.y;
			}
			else
			{
				y2 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).y - y;
			}
			int num12 = pos.z - z;
			int num13;
			if (num == float.PositiveInfinity)
			{
				num13 = int.MinValue;
			}
			else
			{
				float num14 = num;
				num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
			}
			int z3;
			if (num12 + num13 < ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).z + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z - z2)
			{
				int num15 = pos.z - z;
				int num16;
				if (num == float.PositiveInfinity)
				{
					num16 = int.MinValue;
				}
				else
				{
					float num17 = num;
					num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
				}
				z3 = num15 + num16;
			}
			else
			{
				z3 = ((global::UnityEngine.Vector3Int)cellInfo.maxValidBrickIndexForCellAtMaxResPlusOne).z + ((global::UnityEngine.Vector3Int)cellInfo.cellPositionInBricksAtMaxRes).z - z2;
			}
			outMaxpos = new global::UnityEngine.Vector3Int(x3, y2, z3);
		}

		private void UpdateIndexForVoxel(global::UnityEngine.Vector3Int voxel, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickIndex.ReservedBrick> bricks, global::System.Collections.Generic.List<ushort> indices, CellIndexUpdateInfo cellInfo)
		{
			ClipToIndexSpace(voxel, GetVoxelSubdivLevel(), out var outMinpos, out var outMaxpos, cellInfo);
			foreach (ReservedBrick brick in bricks)
			{
				float num = global::ReSekai.Decompiler.NativeImports.powf(3f, brick.brick.subdivisionLevel);
				int x = ((global::UnityEngine.Vector3Int)m_CenterRS).x;
				int z = ((global::UnityEngine.Vector3Int)m_CenterRS).z;
				int y = global::UnityEngine.Vector3Int.one.y;
				int z2 = global::UnityEngine.Vector3Int.one.z;
				int x2 = global::UnityEngine.Vector3Int.one.x;
				global::UnityEngine.Vector3Int brickMin = new global::UnityEngine.Vector3Int((outMinpos.x <= ((global::UnityEngine.Vector3Int)brick.brick.position).x - x) ? (((global::UnityEngine.Vector3Int)brick.brick.position).x - x) : outMinpos.x, (outMinpos.y <= ((global::UnityEngine.Vector3Int)brick.brick.position).y) ? ((global::UnityEngine.Vector3Int)brick.brick.position).y : outMinpos.y, (outMinpos.z <= ((global::UnityEngine.Vector3Int)brick.brick.position).z - z) ? (((global::UnityEngine.Vector3Int)brick.brick.position).z - z) : outMinpos.z);
				int x3 = outMaxpos.x;
				int num2 = ((global::UnityEngine.Vector3Int)brick.brick.position).x;
				int num3;
				if (num == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = num;
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				int x4;
				if (x3 < num2 + num3 * x2 - x)
				{
					x4 = outMaxpos.x;
				}
				else
				{
					int num5 = ((global::UnityEngine.Vector3Int)brick.brick.position).x;
					int num6;
					if (num == float.PositiveInfinity)
					{
						num6 = int.MinValue;
					}
					else
					{
						float num7 = num;
						num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
					}
					x4 = num5 + num6 * x2 - x;
				}
				int y2 = outMaxpos.y;
				int num8 = ((global::UnityEngine.Vector3Int)brick.brick.position).y;
				int num9;
				if (num == float.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					float num10 = num;
					num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
				}
				int y3;
				if (y2 < num8 + num9 * y)
				{
					y3 = outMaxpos.y;
				}
				else
				{
					int num11 = ((global::UnityEngine.Vector3Int)brick.brick.position).y;
					int num12;
					if (num == float.PositiveInfinity)
					{
						num12 = int.MinValue;
					}
					else
					{
						float num13 = num;
						num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
					}
					y3 = num11 + num12 * y;
				}
				int z3 = outMaxpos.z;
				int num14 = ((global::UnityEngine.Vector3Int)brick.brick.position).z;
				int num15 = z2;
				int num16;
				if (num == float.PositiveInfinity)
				{
					num16 = int.MinValue;
				}
				else
				{
					float num17 = num;
					num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
				}
				int z4;
				if (z3 < num14 + num15 * num16 - z)
				{
					z4 = outMaxpos.z;
				}
				else
				{
					int num18 = ((global::UnityEngine.Vector3Int)brick.brick.position).z;
					int num19 = z2;
					int num20;
					if (num == float.PositiveInfinity)
					{
						num20 = int.MinValue;
					}
					else
					{
						float num21 = num;
						num20 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
					}
					z4 = num18 + num19 * num20 - z;
				}
				UpdatePhysicalIndex(brickMin, new global::UnityEngine.Vector3Int(x4, y3, z4), brick.flattenedIdx, cellInfo);
			}
		}
	}
}
