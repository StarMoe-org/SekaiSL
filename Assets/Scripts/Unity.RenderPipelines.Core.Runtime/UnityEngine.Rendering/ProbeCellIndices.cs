using System;
using ReSekai.Decompiler;

namespace UnityEngine.Rendering
{
	internal class ProbeCellIndices
	{
		internal struct IndexMetaData
		{
			private static uint[] s_PackedValues = new uint[3];

			internal global::UnityEngine.Vector3Int minLocalIdx;

			internal global::UnityEngine.Vector3Int maxLocalIdx;

			internal int firstChunkIndex;

			internal int minSubdiv;

			internal void Pack(out uint[] vals)
			{
				vals = s_PackedValues;
				uint[] array = vals;
				long num = 0L;
				int num2;
				while (true)
				{
					num2 = array.Length;
					array[(nint)num] = 0u;
					if (num + 1L == 3L)
					{
						break;
					}
					num++;
				}
				int num3 = firstChunkIndex;
				array[0] = (uint)(num3 & 0x1FFFFFFF);
				array[0] = (uint)((num3 & 0x1FFFFFFF) | ((minSubdiv & 7) << 29));
				if (num2 == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[1] = (array[1] = (array[1] = (uint)(((global::UnityEngine.Vector3Int)minLocalIdx).x & 0x3FF)) | (uint)((((global::UnityEngine.Vector3Int)minLocalIdx).y & 0x3FF) << 10)) | (uint)((((global::UnityEngine.Vector3Int)minLocalIdx).z & 0x3FF) << 20);
				array[2] = (array[2] = (array[2] = (uint)(((global::UnityEngine.Vector3Int)maxLocalIdx).x & 0x3FF)) | (uint)((((global::UnityEngine.Vector3Int)maxLocalIdx).y & 0x3FF) << 10)) | (uint)((((global::UnityEngine.Vector3Int)maxLocalIdx).z & 0x3FF) << 20);
			}
		}

		private const int kUintPerEntry = 3;

		private global::UnityEngine.ComputeBuffer m_IndexOfIndicesBuffer;

		private uint[] m_IndexOfIndicesData;

		private global::UnityEngine.Vector3Int m_CellCount;

		private global::UnityEngine.Vector3Int m_CellMin;

		private int m_CellSizeInMinBricks;

		private bool m_NeedUpdateComputeBuffer;

		internal int estimatedVMemCost { get; private set; }

		internal global::UnityEngine.Vector3Int GetCellIndexDimension()
		{
			return m_CellCount;
		}

		internal global::UnityEngine.Vector3Int GetCellMinPosition()
		{
			return m_CellMin;
		}

		private int GetFlatIndex(global::UnityEngine.Vector3Int normalizedPos)
		{
			int x = ((global::UnityEngine.Vector3Int)m_CellCount).x;
			int y = ((global::UnityEngine.Vector3Int)m_CellCount).y;
			return normalizedPos.x + (normalizedPos.y + y * normalizedPos.z) * x;
		}

		internal ProbeCellIndices(global::UnityEngine.Vector3Int cellMin, global::UnityEngine.Vector3Int cellMax, int cellSizeInMinBricks)
		{
			int z = global::UnityEngine.Vector3Int.one.z;
			int x = global::UnityEngine.Vector3Int.one.x;
			int y = global::UnityEngine.Vector3Int.one.y;
			m_CellMin = cellMin;
			m_CellSizeInMinBricks = cellSizeInMinBricks;
			m_CellCount = new global::UnityEngine.Vector3Int(x + cellMax.x - cellMin.x, y + cellMax.y - cellMin.y, z + (cellMax.z - cellMin.z));
			m_IndexOfIndicesBuffer = new global::UnityEngine.ComputeBuffer((z + (cellMax.z - cellMin.z)) * (x + cellMax.x - cellMin.x) * (y + cellMax.y - cellMin.y), 12);
			m_IndexOfIndicesData = new uint[(z + (cellMax.z - cellMin.z)) * (x + cellMax.x - cellMin.x) * (y + cellMax.y - cellMin.y) * 3];
			m_NeedUpdateComputeBuffer = false;
			estimatedVMemCost = (z + (cellMax.z - cellMin.z)) * (x + cellMax.x - cellMin.x) * (y + cellMax.y - cellMin.y) * 12;
		}

		internal int GetFlatIdxForCell(global::UnityEngine.Vector3Int cellPosition)
		{
			int x = ((global::UnityEngine.Vector3Int)m_CellMin).x;
			int y = ((global::UnityEngine.Vector3Int)m_CellMin).y;
			int z = ((global::UnityEngine.Vector3Int)m_CellMin).z;
			int x2 = ((global::UnityEngine.Vector3Int)m_CellCount).x;
			int y2 = ((global::UnityEngine.Vector3Int)m_CellCount).y;
			return cellPosition.x - x + (cellPosition.y - y + y2 * (cellPosition.z - z)) * x2;
		}

		internal void UpdateCell(int cellFlatIdx, ProbeBrickIndex.CellIndexUpdateInfo cellUpdateInfo)
		{
			float num = global::ReSekai.Decompiler.NativeImports.powf(3f, cellUpdateInfo.minSubdivInCell);
			IndexMetaData indexMetaData = default;
			int num2 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.minValidBrickIndexForCellAtMaxRes).x;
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
			int num5 = num3;
			int num6 = num2;
			int x = num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			};
			int num7 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.minValidBrickIndexForCellAtMaxRes).y;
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
			int num10 = num8;
			int num11 = num7;
			int y = num10 switch
			{
				0 => 0, 
				-1 => -num11, 
				_ => num11 / num10, 
			};
			int num12 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.minValidBrickIndexForCellAtMaxRes).z;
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
			int num15 = num13;
			int num16 = num12;
			indexMetaData.minLocalIdx = new global::UnityEngine.Vector3Int(x, y, num15 switch
			{
				0 => 0, 
				-1 => -num16, 
				_ => num16 / num15, 
			});
			int num17 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.maxValidBrickIndexForCellAtMaxResPlusOne).x;
			int num18;
			if (num == float.PositiveInfinity)
			{
				num18 = int.MinValue;
			}
			else
			{
				float num19 = num;
				num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
			}
			int num20 = num18;
			int num21 = num17;
			int x2 = num20 switch
			{
				0 => 0, 
				-1 => -num21, 
				_ => num21 / num20, 
			};
			int num22 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y;
			int num23;
			if (num == float.PositiveInfinity)
			{
				num23 = int.MinValue;
			}
			else
			{
				float num24 = num;
				num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
			}
			int num25 = num23;
			int num26 = num22;
			int y2 = num25 switch
			{
				0 => 0, 
				-1 => -num26, 
				_ => num26 / num25, 
			};
			int num27 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.maxValidBrickIndexForCellAtMaxResPlusOne).z;
			int num28;
			if (num == float.PositiveInfinity)
			{
				num28 = int.MinValue;
			}
			else
			{
				float num29 = num;
				num28 = ((num29 == num29) ? ((!(num29 < 2.1474836E+09f)) ? int.MaxValue : ((num29 > -2.1474836E+09f) ? ((int)num29) : int.MinValue)) : 0);
			}
			int num30 = num28;
			int num31 = num27;
			indexMetaData.maxLocalIdx = new global::UnityEngine.Vector3Int(x2, y2, num30 switch
			{
				0 => 0, 
				-1 => -num31, 
				_ => num31 / num30, 
			});
			indexMetaData.firstChunkIndex = cellUpdateInfo.firstChunkIndex;
			indexMetaData.minSubdiv = cellUpdateInfo.minSubdivInCell;
			((IndexMetaData)indexMetaData).Pack(out var vals);
			uint[] indexOfIndicesData = m_IndexOfIndicesData;
			int num32 = vals.Length;
			long num33 = 0L;
			int num34 = cellFlatIdx * 3;
			while (true)
			{
				if ((uint)num33 >= (uint)num32)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)((uint)(cellFlatIdx * 3) + num33) >= (uint)indexOfIndicesData.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				indexOfIndicesData[num34] = vals[(nint)num33];
				if (num33 + 1L == 3L)
				{
					break;
				}
				num33++;
				num34++;
			}
			m_NeedUpdateComputeBuffer = true;
		}

		internal void MarkCellAsUnloaded(int cellFlatIdx)
		{
			uint[] indexOfIndicesData = m_IndexOfIndicesData;
			int num = indexOfIndicesData.Length;
			long num2 = 0L;
			int num3 = cellFlatIdx * 3;
			while (true)
			{
				if ((uint)((uint)(cellFlatIdx * 3) + num2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				indexOfIndicesData[num3] = uint.MaxValue;
				if (num2 + 1L == 3L)
				{
					break;
				}
				num2++;
				num3++;
			}
			m_NeedUpdateComputeBuffer = true;
		}

		internal void PushComputeData()
		{
			m_IndexOfIndicesBuffer.SetData(m_IndexOfIndicesData);
			m_NeedUpdateComputeBuffer = false;
		}

		internal void GetRuntimeResources(ref ProbeReferenceVolume.RuntimeResources rr)
		{
			if (m_NeedUpdateComputeBuffer)
			{
				PushComputeData();
			}
			rr.cellIndices = m_IndexOfIndicesBuffer;
		}

		internal void Cleanup()
		{
			CoreUtils.SafeRelease(m_IndexOfIndicesBuffer);
			m_IndexOfIndicesBuffer = null;
		}
	}
}
