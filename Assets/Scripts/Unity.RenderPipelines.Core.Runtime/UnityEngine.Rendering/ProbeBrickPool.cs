using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	internal class ProbeBrickPool
	{
		[global::System.Diagnostics.DebuggerDisplayAttribute("Chunk ({x}, {y}, {z})")]
		public struct BrickChunkAlloc
		{
			public int x;

			public int y;

			public int z;

			internal int flattenIndex(int sx, int sy)
			{
				int num = y;
				int num2 = z;
				return x + (num + num2 * sy) * sx;
			}
		}

		public struct DataLocation
		{
			internal global::UnityEngine.Texture TexL0_L1rx;

			internal global::UnityEngine.Texture TexL1_G_ry;

			internal global::UnityEngine.Texture TexL1_B_rz;

			internal global::UnityEngine.Texture TexL2_0;

			internal global::UnityEngine.Texture TexL2_1;

			internal global::UnityEngine.Texture TexL2_2;

			internal global::UnityEngine.Texture TexL2_3;

			internal global::UnityEngine.Texture3D TexValidity;

			internal int width;

			internal int height;

			internal int depth;

			internal void Cleanup()
			{
				CoreUtils.Destroy(TexL0_L1rx);
				CoreUtils.Destroy(TexL1_G_ry);
				CoreUtils.Destroy(TexL1_B_rz);
				CoreUtils.Destroy(TexL2_0);
				CoreUtils.Destroy(TexL2_1);
				CoreUtils.Destroy(TexL2_2);
				CoreUtils.Destroy(TexL2_3);
				CoreUtils.Destroy(TexValidity);
				TexL0_L1rx = null;
				TexL1_G_ry = null;
				TexL1_B_rz = null;
				TexL2_0 = null;
				TexL2_1 = null;
				TexL2_2 = null;
				TexL2_3 = null;
				TexValidity = null;
			}
		}

		private const int kProbePoolChunkSizeInBricks = 128;

		internal const int kBrickCellCount = 3;

		internal const int kBrickProbeCountPerDim = 4;

		internal const int kBrickProbeCountTotal = 64;

		internal const int kChunkProbeCountPerDim = 512;

		private const int kMaxPoolWidth = 2048;

		internal DataLocation m_Pool;

		private BrickChunkAlloc m_NextFreeChunk;

		private global::System.Collections.Generic.Stack<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> m_FreeList;

		private int m_AvailableChunkCount;

		private ProbeVolumeSHBands m_SHBands;

		private bool m_ContainsValidity;

		internal int estimatedVMemCost { get; private set; }

		internal ProbeBrickPool(ProbeVolumeTextureMemoryBudget memoryBudget, ProbeVolumeSHBands shBands, bool allocateValidityData = true)
		{
			m_NextFreeChunk = default;
			m_SHBands = shBands;
			m_ContainsValidity = allocateValidityData;
			m_FreeList = new global::System.Collections.Generic.Stack<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc>(256);
			m_Pool = CreateDataLocation((((int)(memoryBudget & (ProbeVolumeTextureMemoryBudget)0x3FFFFFFF) * (int)(memoryBudget & (ProbeVolumeTextureMemoryBudget)0x3FFFFFFF)) & 0x3FFFFFFF) << 2, compressed: false, shBands, "APV", allocateRendertexture: true, allocateValidityData, out var allocatedBytes);
			int width = m_Pool.width;
			int height = m_Pool.height;
			int depth = m_Pool.depth;
			estimatedVMemCost = allocatedBytes;
			m_AvailableChunkCount = ((int)((uint)((height >= 0) ? height : (height + 3)) >> 2 << 2) >> 2) * ((int)((uint)((width >= 0) ? width : (width + 511)) >> 9 << 9) >> 9) * ((int)((uint)((depth >= 0) ? depth : (depth + 3)) >> 2 << 2) >> 2);
		}

		public int GetRemainingChunkCount()
		{
			return m_AvailableChunkCount;
		}

		internal void EnsureTextureValidity()
		{
			if (m_Pool.TexL0_L1rx == null)
			{
				m_Pool.Cleanup();
				int width = m_Pool.width;
				m_Pool = CreateDataLocation(m_Pool.height * width * m_Pool.depth, compressed: false, m_SHBands, "APV", allocateRendertexture: true, m_ContainsValidity, out var allocatedBytes);
				estimatedVMemCost = allocatedBytes;
			}
		}

		internal static int GetChunkSizeInBrickCount()
		{
			return 128;
		}

		internal static int GetChunkSizeInProbeCount()
		{
			return 8192;
		}

		internal int GetPoolWidth()
		{
			return m_Pool.width;
		}

		internal int GetPoolHeight()
		{
			return m_Pool.height;
		}

		internal global::UnityEngine.Vector3Int GetPoolDimensions()
		{
			return new global::UnityEngine.Vector3Int(z: m_Pool.depth, x: m_Pool.width, y: m_Pool.height);
		}

		internal void GetRuntimeResources(ref ProbeReferenceVolume.RuntimeResources rr)
		{
			global::UnityEngine.Texture texL0_L1rx = m_Pool.TexL0_L1rx;
			if (texL0_L1rx is not null)
			{
				rr.L0_L1rx = texL0_L1rx as global::UnityEngine.RenderTexture;
				if (texL0_L1rx is global::UnityEngine.RenderTexture)
				{
					global::UnityEngine.RenderTexture renderTexture = texL0_L1rx as global::UnityEngine.RenderTexture;
				}
			}
			else
			{
				rr.L0_L1rx = null;
			}
			global::UnityEngine.Texture texL1_G_ry = m_Pool.TexL1_G_ry;
			if (texL1_G_ry is not null)
			{
				rr.L1_G_ry = texL1_G_ry as global::UnityEngine.RenderTexture;
				if (texL1_G_ry is global::UnityEngine.RenderTexture)
				{
					global::UnityEngine.RenderTexture renderTexture2 = texL1_G_ry as global::UnityEngine.RenderTexture;
				}
			}
			else
			{
				rr.L1_G_ry = null;
			}
			global::UnityEngine.Texture texL1_B_rz = m_Pool.TexL1_B_rz;
			if (texL1_B_rz is not null)
			{
				rr.L1_B_rz = texL1_B_rz as global::UnityEngine.RenderTexture;
				if (texL1_B_rz is global::UnityEngine.RenderTexture)
				{
					global::UnityEngine.RenderTexture renderTexture3 = texL1_B_rz as global::UnityEngine.RenderTexture;
				}
			}
			else
			{
				rr.L1_B_rz = null;
			}
			global::UnityEngine.Texture texL2_ = m_Pool.TexL2_0;
			if (texL2_ is not null)
			{
				rr.L2_0 = texL2_ as global::UnityEngine.RenderTexture;
				if (texL2_ is global::UnityEngine.RenderTexture)
				{
					global::UnityEngine.RenderTexture renderTexture4 = texL2_ as global::UnityEngine.RenderTexture;
				}
			}
			else
			{
				rr.L2_0 = null;
			}
			global::UnityEngine.Texture texL2_2 = m_Pool.TexL2_1;
			if (texL2_2 is not null)
			{
				rr.L2_1 = texL2_2 as global::UnityEngine.RenderTexture;
				if (texL2_2 is global::UnityEngine.RenderTexture)
				{
					global::UnityEngine.RenderTexture renderTexture5 = texL2_2 as global::UnityEngine.RenderTexture;
				}
			}
			else
			{
				rr.L2_1 = null;
			}
			global::UnityEngine.Texture texL2_3 = m_Pool.TexL2_2;
			if (texL2_3 is not null)
			{
				rr.L2_2 = texL2_3 as global::UnityEngine.RenderTexture;
				if (texL2_3 is global::UnityEngine.RenderTexture)
				{
					global::UnityEngine.RenderTexture renderTexture6 = texL2_3 as global::UnityEngine.RenderTexture;
				}
			}
			else
			{
				rr.L2_2 = null;
			}
			global::UnityEngine.Texture texL2_4 = m_Pool.TexL2_3;
			if (texL2_4 is not null)
			{
				rr.L2_3 = texL2_4 as global::UnityEngine.RenderTexture;
				if (texL2_4 is global::UnityEngine.RenderTexture)
				{
					global::UnityEngine.RenderTexture renderTexture7 = texL2_4 as global::UnityEngine.RenderTexture;
				}
			}
			else
			{
				rr.L2_3 = null;
			}
			rr.Validity = m_Pool.TexValidity;
		}

		internal void Clear()
		{
			m_FreeList.Clear();
			m_NextFreeChunk = default;
		}

		internal static int GetChunkCount(int brickCount, int chunkSizeInBricks)
		{
			int num = brickCount + chunkSizeInBricks + -1;
			int num2 = chunkSizeInBricks;
			int num3 = num;
			return num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			};
		}

		internal bool Allocate(int numberOfBrickChunks, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> outAllocations, bool ignoreErrorLog)
		{
			global::System.Collections.Generic.Stack<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> freeList = m_FreeList;
			if (freeList == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num = numberOfBrickChunks;
			long num2 = numberOfBrickChunks;
			while (num >= 1 && freeList.Count > 0)
			{
				outAllocations.Add(freeList.Pop());
				int availableChunkCount = m_AvailableChunkCount;
				freeList = m_FreeList;
				m_AvailableChunkCount = availableChunkCount + -1;
				if (freeList == null)
				{
					throw new global::System.NullReferenceException();
				}
				num += -1;
				num2 += -1L;
			}
			if (num >= 1)
			{
				int num3 = 1;
				while (m_NextFreeChunk.z < m_Pool.depth)
				{
					outAllocations.Add(m_NextFreeChunk);
					int x = m_NextFreeChunk.x;
					int availableChunkCount2 = m_AvailableChunkCount;
					int width = m_Pool.width;
					m_AvailableChunkCount = availableChunkCount2 + -1;
					m_NextFreeChunk.x = x + 512;
					if (x + 512 >= width)
					{
						int y = m_NextFreeChunk.y;
						int height = m_Pool.height;
						m_NextFreeChunk.x = 0;
						m_NextFreeChunk.y = y + 4;
						if (y + 4 >= height)
						{
							int z = m_NextFreeChunk.z;
							m_NextFreeChunk.y = 0;
							m_NextFreeChunk.z = z + 4;
						}
					}
					if ((uint)num3 < num2)
					{
						num3++;
						continue;
					}
					return true;
				}
				if (!ignoreErrorLog)
				{
					global::UnityEngine.Debug.LogError("Cannot allocate more brick chunks, probe volume brick pool is full.");
				}
				return false;
			}
			return true;
		}

		internal void Deallocate(global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> allocations)
		{
			int availableChunkCount = m_AvailableChunkCount;
			m_AvailableChunkCount = allocations.Count + availableChunkCount;
			foreach (BrickChunkAlloc allocation in allocations)
			{
				m_FreeList.Push(allocation);
			}
		}

		internal void Update(DataLocation source, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> srcLocations, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> dstLocations, int destStartIndex, ProbeVolumeSHBands bands)
		{
			if (srcLocations.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				BrickChunkAlloc brickChunkAlloc = srcLocations[num];
				BrickChunkAlloc brickChunkAlloc2 = dstLocations[num + destStartIndex];
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Graphics.CopyTexture(source.TexL0_L1rx, brickChunkAlloc.z + num2, 0, brickChunkAlloc.x, brickChunkAlloc.y, (source.width - brickChunkAlloc.x >= 512) ? 512 : (source.width - brickChunkAlloc.x), 4, m_Pool.TexL0_L1rx, brickChunkAlloc2.z + num2, 0, brickChunkAlloc2.x, brickChunkAlloc2.y);
					global::UnityEngine.Graphics.CopyTexture(source.TexL1_G_ry, brickChunkAlloc.z + num2, 0, brickChunkAlloc.x, brickChunkAlloc.y, (source.width - brickChunkAlloc.x >= 512) ? 512 : (source.width - brickChunkAlloc.x), 4, m_Pool.TexL1_G_ry, brickChunkAlloc2.z + num2, 0, brickChunkAlloc2.x, brickChunkAlloc2.y);
					global::UnityEngine.Graphics.CopyTexture(source.TexL1_B_rz, brickChunkAlloc.z + num2, 0, brickChunkAlloc.x, brickChunkAlloc.y, (source.width - brickChunkAlloc.x >= 512) ? 512 : (source.width - brickChunkAlloc.x), 4, m_Pool.TexL1_B_rz, brickChunkAlloc2.z + num2, 0, brickChunkAlloc2.x, brickChunkAlloc2.y);
					if (m_ContainsValidity)
					{
						global::UnityEngine.Graphics.CopyTexture(source.TexValidity, brickChunkAlloc.z + num2, 0, brickChunkAlloc.x, brickChunkAlloc.y, (source.width - brickChunkAlloc.x >= 512) ? 512 : (source.width - brickChunkAlloc.x), 4, m_Pool.TexValidity, brickChunkAlloc2.z + num2, 0, brickChunkAlloc2.x, brickChunkAlloc2.y);
					}
					if (bands == ProbeVolumeSHBands.SphericalHarmonicsL2)
					{
						global::UnityEngine.Graphics.CopyTexture(source.TexL2_0, brickChunkAlloc.z + num2, 0, brickChunkAlloc.x, brickChunkAlloc.y, (source.width - brickChunkAlloc.x >= 512) ? 512 : (source.width - brickChunkAlloc.x), 4, m_Pool.TexL2_0, brickChunkAlloc2.z + num2, 0, brickChunkAlloc2.x, brickChunkAlloc2.y);
						global::UnityEngine.Graphics.CopyTexture(source.TexL2_1, brickChunkAlloc.z + num2, 0, brickChunkAlloc.x, brickChunkAlloc.y, (source.width - brickChunkAlloc.x >= 512) ? 512 : (source.width - brickChunkAlloc.x), 4, m_Pool.TexL2_1, brickChunkAlloc2.z + num2, 0, brickChunkAlloc2.x, brickChunkAlloc2.y);
						global::UnityEngine.Graphics.CopyTexture(source.TexL2_2, brickChunkAlloc.z + num2, 0, brickChunkAlloc.x, brickChunkAlloc.y, (source.width - brickChunkAlloc.x >= 512) ? 512 : (source.width - brickChunkAlloc.x), 4, m_Pool.TexL2_2, brickChunkAlloc2.z + num2, 0, brickChunkAlloc2.x, brickChunkAlloc2.y);
						global::UnityEngine.Graphics.CopyTexture(source.TexL2_3, brickChunkAlloc.z + num2, 0, brickChunkAlloc.x, brickChunkAlloc.y, (source.width - brickChunkAlloc.x >= 512) ? 512 : (source.width - brickChunkAlloc.x), 4, m_Pool.TexL2_3, brickChunkAlloc2.z + num2, 0, brickChunkAlloc2.x, brickChunkAlloc2.y);
					}
					if (num2 + 1 == 4)
					{
						break;
					}
					num2++;
				}
				if (num + 1 >= srcLocations.Count)
				{
					break;
				}
				num++;
			}
		}

		internal void UpdateValidity(DataLocation source, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> srcLocations, global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> dstLocations, int destStartIndex)
		{
			if (srcLocations.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				BrickChunkAlloc brickChunkAlloc = srcLocations[num];
				BrickChunkAlloc brickChunkAlloc2 = dstLocations[num + destStartIndex];
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Graphics.CopyTexture(source.TexValidity, brickChunkAlloc.z + num2, 0, brickChunkAlloc.x, brickChunkAlloc.y, (source.width - brickChunkAlloc.x >= 512) ? 512 : (source.width - brickChunkAlloc.x), 4, m_Pool.TexValidity, brickChunkAlloc2.z + num2, 0, brickChunkAlloc2.x, brickChunkAlloc2.y);
					if (num2 + 1 == 4)
					{
						break;
					}
					num2++;
				}
				if (num + 1 >= srcLocations.Count)
				{
					break;
				}
				num++;
			}
		}

		internal static global::UnityEngine.Vector3Int ProbeCountToDataLocSize(int numProbes)
		{
			int num2;
			int num3;
			int num4;
			int num5;
			if (numProbes <= 16777279)
			{
				int num = ((numProbes >= 32832) ? 2048 : ((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) & 0x3FFFFFFF) << 2));
				num2 = (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 511 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 511) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 1022)) >> 9 << 9) >> 9) & 0x3FFFFFFF) << 2;
				num3 = 0;
				num4 = 0;
				num5 = num;
			}
			else
			{
				num5 = 2048;
				num4 = 0;
				num3 = 0;
				num2 = 2048;
			}
			return new global::UnityEngine.Vector3Int(num5 | num4, num3 | num2, (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2);
		}

		public static global::UnityEngine.Texture CreateDataTexture(int width, int height, int depth, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, string name, bool allocateRendertexture, ref int allocatedBytes)
		{
			allocatedBytes += height * width * depth * format switch
			{
				global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat => 8, 
				global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm => 4, 
				_ => 1, 
			};
			global::UnityEngine.Texture texture;
			if (allocateRendertexture)
			{
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor
				{
					width = width,
					height = height,
					volumeDepth = depth
				};
				renderTextureDescriptor.graphicsFormat = format;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
				renderTextureDescriptor2.mipCount = 1;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
				renderTextureDescriptor3.enableRandomWrite = true;
				global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor3;
				desc.msaaSamples = 1;
				desc.dimension = TextureDimension.Tex3D;
				texture = new global::UnityEngine.RenderTexture(desc);
			}
			else
			{
				texture = new global::UnityEngine.Texture3D(width, height, depth, format, global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None, 1);
			}
			texture.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			texture.name = name;
			if (allocateRendertexture)
			{
				bool flag = (texture as global::UnityEngine.RenderTexture).Create();
			}
			return texture;
		}

		public static DataLocation CreateDataLocation(int numProbes, bool compressed, ProbeVolumeSHBands bands, string name, bool allocateRendertexture, bool allocateValidityData, out int allocatedBytes)
		{
			int width;
			int height;
			if (numProbes > 16777279)
			{
				width = 2048;
				height = 2048;
			}
			else
			{
				int num = ((numProbes >= 32832) ? 2048 : ((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) & 0x3FFFFFFF) << 2));
				height = (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 511 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 511) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 1022)) >> 9 << 9) >> 9) & 0x3FFFFFFF) << 2;
				width = num;
			}
			allocatedBytes = 0;
			global::UnityEngine.Texture texL0_L1rx = CreateDataTexture(width, height, (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat, name + "_TexL0_L1rx", allocateRendertexture, ref allocatedBytes);
			global::UnityEngine.Texture texL1_G_ry = CreateDataTexture(width, height, (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2, (!compressed) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.RGBA_BC7_UNorm, name + "_TexL1_G_ry", allocateRendertexture, ref allocatedBytes);
			global::UnityEngine.Texture texL1_B_rz = CreateDataTexture(width, height, (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2, (!compressed) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.RGBA_BC7_UNorm, name + "_TexL1_B_rz", allocateRendertexture, ref allocatedBytes);
			global::UnityEngine.Texture3D texValidity;
			if (allocateValidityData)
			{
				global::UnityEngine.Texture texture = CreateDataTexture(width, height, (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2, global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm, name + "_Validity", false, ref allocatedBytes);
				if (texture is not null)
				{
					texValidity = texture as global::UnityEngine.Texture3D;
					global::UnityEngine.Texture3D texture3D = texture as global::UnityEngine.Texture3D;
				}
				else
				{
					texValidity = null;
				}
			}
			else
			{
				texValidity = null;
			}
			global::UnityEngine.Texture texL2_;
			global::UnityEngine.Texture texL2_2;
			global::UnityEngine.Texture texL2_3;
			global::UnityEngine.Texture texL2_4;
			if (bands == ProbeVolumeSHBands.SphericalHarmonicsL2)
			{
				texL2_ = CreateDataTexture(width, height, (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2, (!compressed) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.RGBA_BC7_UNorm, name + "_TexL2_0", allocateRendertexture, ref allocatedBytes);
				texL2_2 = CreateDataTexture(width, height, (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2, (!compressed) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.RGBA_BC7_UNorm, name + "_TexL2_1", allocateRendertexture, ref allocatedBytes);
				texL2_3 = CreateDataTexture(width, height, (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2, (!compressed) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.RGBA_BC7_UNorm, name + "_TexL2_2", allocateRendertexture, ref allocatedBytes);
				texL2_4 = CreateDataTexture(width, height, (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2, (!compressed) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.RGBA_BC7_UNorm, name + "_TexL2_3", allocateRendertexture, ref allocatedBytes);
			}
			else
			{
				texL2_ = null;
				texL2_2 = null;
				texL2_3 = null;
				texL2_4 = null;
			}
			return new DataLocation
			{
				TexL0_L1rx = texL0_L1rx,
				TexL1_G_ry = texL1_G_ry,
				TexL1_B_rz = texL1_B_rz,
				TexL2_0 = texL2_,
				TexL2_1 = texL2_2,
				TexL2_2 = texL2_3,
				TexL2_3 = texL2_4,
				TexValidity = texValidity,
				width = width,
				height = height,
				depth = (((int)((uint)((((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((numProbes >= 0) ? numProbes : (numProbes + 63)) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2
			};
		}

		private void DerivePoolSizeFromBudget(ProbeVolumeTextureMemoryBudget memoryBudget, out int width, out int height, out int depth)
		{
			width = (int)memoryBudget;
			height = (int)memoryBudget;
			depth = 4;
		}

		internal void Cleanup()
		{
			m_Pool.Cleanup();
		}
	}
}
