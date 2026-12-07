using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalEntityManager : global::System.IDisposable
	{
		internal struct CombinedChunks
		{
			public DecalEntityChunk entityChunk;

			public DecalCachedChunk cachedChunk;

			public DecalCulledChunk culledChunk;

			public DecalDrawCallChunk drawCallChunk;

			public int previousChunkIndex;

			public bool valid;
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityChunk> entityChunks = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityChunk>();

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalCachedChunk> cachedChunks = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalCachedChunk>();

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalCulledChunk> culledChunks = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalCulledChunk>();

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalDrawCallChunk> drawCallChunks = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalDrawCallChunk>();

		public int chunkCount;

		private global::UnityEngine.Rendering.ProfilingSampler m_AddDecalSampler;

		private global::UnityEngine.Rendering.ProfilingSampler m_ResizeChunks;

		private global::UnityEngine.Rendering.ProfilingSampler m_SortChunks;

		private DecalEntityIndexer m_DecalEntityIndexer = new DecalEntityIndexer();

		private global::System.Collections.Generic.Dictionary<global::UnityEngine.Material, int> m_MaterialToChunkIndex = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Material, int>();

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityManager.CombinedChunks> m_CombinedChunks = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityManager.CombinedChunks>();

		private global::System.Collections.Generic.List<int> m_CombinedChunkRemmap = new global::System.Collections.Generic.List<int>();

		private global::UnityEngine.Material m_ErrorMaterial;

		private global::UnityEngine.Mesh m_DecalProjectorMesh;

		public global::UnityEngine.Material errorMaterial
		{
			get
			{
				if (m_ErrorMaterial == null)
				{
					m_ErrorMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(global::UnityEngine.Shader.Find("Hidden/InternalErrorShader"));
				}
				return m_ErrorMaterial;
			}
		}

		public global::UnityEngine.Mesh decalProjectorMesh
		{
			get
			{
				if (m_DecalProjectorMesh == null)
				{
					m_DecalProjectorMesh = global::UnityEngine.Rendering.CoreUtils.CreateCubeMesh(new global::UnityEngine.Vector3
					{
						x = -0.5f,
						y = -0.5f,
						z = -0.5f
					}, new global::UnityEngine.Vector3
					{
						x = 0.5f,
						y = 0.5f,
						z = 0.5f
					});
				}
				return m_DecalProjectorMesh;
			}
		}

		public DecalEntityManager()
		{
			m_AddDecalSampler = new global::UnityEngine.Rendering.ProfilingSampler("DecalEntityManager.CreateDecalEntity");
			m_ResizeChunks = new global::UnityEngine.Rendering.ProfilingSampler("DecalEntityManager.ResizeChunks");
			m_SortChunks = new global::UnityEngine.Rendering.ProfilingSampler("DecalEntityManager.SortChunks");
		}

		public bool IsValid(DecalEntity decalEntity)
		{
			return m_DecalEntityIndexer.IsValid(decalEntity);
		}

		public unsafe DecalEntity CreateDecalEntity(DecalProjector decalProjector)
		{
			global::UnityEngine.Material material = decalProjector.material;
			if (material == null)
			{
				material = errorMaterial;
			}
			global::UnityEngine.Rendering.ProfilingSampler addDecalSampler = m_AddDecalSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(null, addDecalSampler))
			{
				int num = CreateChunkIndex(material);
				DecalEntityChunk decalEntityChunk = entityChunks[num];
				DecalEntityIndexer decalEntityIndexer = m_DecalEntityIndexer;
				int count = decalEntityChunk.count;
				DecalEntity decalEntity = decalEntityIndexer.CreateDecalEntity(count, num);
				DecalEntityChunk decalEntityChunk2 = entityChunks[num];
				DecalCachedChunk decalCachedChunk = cachedChunks[num];
				DecalCulledChunk decalCulledChunk = culledChunks[num];
				DecalDrawCallChunk decalDrawCallChunk = drawCallChunks[num];
				DecalEntityChunk decalEntityChunk3 = entityChunks[num];
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityChunk> list = entityChunks;
				if (decalEntityChunk3.capacity == list[num].count)
				{
					global::UnityEngine.Rendering.ProfilingSampler resizeChunks = m_ResizeChunks;
					global::UnityEngine.Rendering.ProfilingScope profilingScope2 = default;
					using (new global::UnityEngine.Rendering.ProfilingScope(null, resizeChunks))
					{
						DecalEntityChunk decalEntityChunk4 = entityChunks[num];
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityChunk> list2 = entityChunks;
						int capacity = decalEntityChunk4.capacity;
						int capacity2 = list2[num].capacity;
						decalEntityChunk2.SetCapacity((capacity2 + capacity <= 8) ? 8 : (capacity2 + capacity));
						decalCachedChunk.SetCapacity((capacity2 + capacity <= 8) ? 8 : (capacity2 + capacity));
						decalCulledChunk.SetCapacity((capacity2 + capacity <= 8) ? 8 : (capacity2 + capacity));
						decalDrawCallChunk.SetCapacity((capacity2 + capacity <= 8) ? 8 : (capacity2 + capacity));
					}
				}
				decalEntityChunk2.Push();
				decalCachedChunk.Push();
				decalCulledChunk.Push();
				decalDrawCallChunk.Push();
				DecalProjector[] decalProjectors = decalEntityChunk2.decalProjectors;
				if (((!decalProjectors.GetType().GetElementType().IsInstanceOfType(decalProjector)) ? null : decalProjector) is not null)
				{
					decalProjectors[count] = decalProjector;
					*(DecalEntity*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalEntityChunk2.decalEntities) + (count & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalEntity)) = decalEntity;
					global::UnityEngine.Transform transform = decalProjector.transform;
					decalEntityChunk2.transformAccessArray.Add(transform);
					UpdateDecalEntityData(decalEntity, decalProjector);
					return decalEntity;
				}
				throw new global::System.ArrayTypeMismatchException();
			}
		}

		private int CreateChunkIndex(global::UnityEngine.Material material)
		{
			int num;
			if (m_MaterialToChunkIndex.TryGetValue(material, out var value))
			{
				num = value;
			}
			else
			{
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
				materialPropertyBlock.SetMatrixArray("_NormalToWorld", new global::UnityEngine.Matrix4x4[250]);
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityChunk> list = entityChunks;
				DecalEntityChunk decalEntityChunk = new DecalEntityChunk();
				decalEntityChunk.material = material;
				list.Add(decalEntityChunk);
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalCachedChunk> list2 = cachedChunks;
				DecalCachedChunk decalCachedChunk = new DecalCachedChunk();
				decalCachedChunk.propertyBlock = materialPropertyBlock;
				list2.Add(decalCachedChunk);
				culledChunks.Add(new DecalCulledChunk());
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalDrawCallChunk> list3 = drawCallChunks;
				DecalDrawCallChunk decalDrawCallChunk = new DecalDrawCallChunk();
				global::Unity.Collections.NativeArray<int> nativeArray = default;
				decalDrawCallChunk.subCallCounts = new global::Unity.Collections.NativeArray<int>(1, global::Unity.Collections.Allocator.Persistent);
				list3.Add(decalDrawCallChunk);
				m_CombinedChunks.Add(default);
				m_CombinedChunkRemmap.Add(0);
				m_MaterialToChunkIndex.Add(material, chunkCount);
				num = chunkCount;
				chunkCount = num + 1;
			}
			return num;
		}

		public unsafe void UpdateAllDecalEntitiesData()
		{
			foreach (DecalEntityChunk entityChunk in entityChunks)
			{
				if (entityChunk.count < 1)
				{
					continue;
				}
				long num = 0L;
				while (true)
				{
					DecalProjector decalProjector = entityChunk.decalProjectors[(nint)num];
					if (!(decalProjector == null))
					{
						DecalEntityIndexer decalEntityIndexer = m_DecalEntityIndexer;
						DecalEntity decalEntity = *(DecalEntity*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(entityChunk.decalEntities) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalEntity));
						if (decalEntityIndexer.IsValid(decalEntity))
						{
							UpdateDecalEntityData(decalEntity, decalProjector);
						}
					}
					if (num + 1L >= entityChunk.count)
					{
						break;
					}
					num++;
				}
			}
		}

		public unsafe void UpdateDecalEntityData(DecalEntity decalEntity, DecalProjector decalProjector)
		{
			DecalEntityIndexer.DecalEntityItem item = m_DecalEntityIndexer.GetItem(decalEntity);
			DecalCachedChunk decalCachedChunk = cachedChunks[item.chunkIndex];
			if (decalCachedChunk == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Mathematics.float4x4 float4x5 = global::UnityEngine.Matrix4x4.Translate(decalProjector.decalOffset) * global::UnityEngine.Matrix4x4.Scale(decalProjector.decalSize);
			*(global::Unity.Mathematics.float4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.sizeOffsets) + (item.arrayIndex & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)) = float4x5;
			float drawDistance = decalProjector.drawDistance;
			float fadeScale = decalProjector.fadeScale;
			float startAngleFade = decalProjector.startAngleFade;
			float endAngleFade = decalProjector.endAngleFade;
			global::UnityEngine.Vector4 uvScaleBias = decalProjector.uvScaleBias;
			int layer = decalProjector.gameObject.layer;
			ulong sceneCullingMask = decalProjector.gameObject.sceneCullingMask;
			float fadeFactor = decalProjector.fadeFactor;
			global::Unity.Mathematics.float2 float5 = new global::UnityEngine.Vector2
			{
				x = drawDistance,
				y = fadeScale
			};
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.drawDistances) + (item.arrayIndex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = float5;
			float x;
			float y;
			if (startAngleFade == 180f)
			{
				x = 0f;
				y = 0f;
			}
			else
			{
				float num = 0.25f - startAngleFade / 180f;
				float num2 = endAngleFade / 180f - startAngleFade / 180f;
				float num3 = 0.0001f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				x = 1f - num / ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4))))));
				float num7 = endAngleFade / 180f - startAngleFade / 180f;
				float num8 = 0.0001f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				y = -0.25f / ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9))))));
			}
			global::Unity.Mathematics.float2 float6 = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.angleFades) + (item.arrayIndex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = float6;
			global::Unity.Mathematics.float4 float7 = uvScaleBias;
			*(global::Unity.Mathematics.float4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.uvScaleBias) + (item.arrayIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4)) = float7;
			*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.layerMasks) + (item.arrayIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = layer;
			*(ulong*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.sceneLayerMasks) + (item.arrayIndex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ulong)) = sceneCullingMask;
			*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.fadeFactors) + (item.arrayIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = fadeFactor;
			DecalScaleMode scaleMode = decalProjector.scaleMode;
			*(DecalScaleMode*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.scaleModes) + (item.arrayIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalScaleMode)) = scaleMode;
			uint num12 = RenderingLayerUtils.ToValidRenderingLayers(decalProjector.renderingLayerMask);
			*(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.renderingLayerMasks) + (item.arrayIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) = num12;
			global::Unity.Mathematics.float3 float8 = decalProjector.transform.position;
			*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.positions) + item.arrayIndex * (uint)sizeof(global::Unity.Mathematics.float3)) = float8;
			global::Unity.Mathematics.quaternion quaternion2 = decalProjector.transform.rotation;
			*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.rotation) + (item.arrayIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
			global::Unity.Mathematics.float3 float9 = decalProjector.transform.lossyScale;
			*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.scales) + item.arrayIndex * (uint)sizeof(global::Unity.Mathematics.float3)) = float9;
			((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.dirty))[item.arrayIndex * (uint)sizeof(bool)] = 1;
		}

		public unsafe void DestroyDecalEntity(DecalEntity decalEntity)
		{
			if (m_DecalEntityIndexer.IsValid(decalEntity))
			{
				DecalEntityIndexer.DecalEntityItem item = m_DecalEntityIndexer.GetItem(decalEntity);
				m_DecalEntityIndexer.DestroyDecalEntity(decalEntity);
				DecalEntityChunk decalEntityChunk = entityChunks[item.chunkIndex];
				DecalCachedChunk decalCachedChunk = cachedChunks[item.chunkIndex];
				DecalCulledChunk decalCulledChunk = culledChunks[item.chunkIndex];
				DecalDrawCallChunk decalDrawCallChunk = drawCallChunks[item.chunkIndex];
				int count = decalEntityChunk.count;
				if (count + -1 != item.arrayIndex)
				{
					m_DecalEntityIndexer.UpdateIndex(*(DecalEntity*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalEntityChunk.decalEntities) + ((count + -1) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalEntity)), item.arrayIndex);
				}
				decalEntityChunk.RemoveAtSwapBack(item.arrayIndex);
				decalCachedChunk.RemoveAtSwapBack(item.arrayIndex);
				decalCulledChunk.RemoveAtSwapBack(item.arrayIndex);
				decalDrawCallChunk.RemoveAtSwapBack(item.arrayIndex);
			}
		}

		public void Update()
		{
			global::UnityEngine.Rendering.ProfilingSampler sortChunks = m_SortChunks;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(null, sortChunks))
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityManager.CombinedChunks> combinedChunks;
				if (chunkCount > 0)
				{
					int num = 0;
					int num2;
					while (true)
					{
						if (entityChunks[num].material == null)
						{
							entityChunks[num].material = errorMaterial;
						}
						num2 = chunkCount;
						if (num + 1 >= num2)
						{
							break;
						}
						num++;
					}
					combinedChunks = m_CombinedChunks;
					if (num2 >= 1)
					{
						int num3 = 0;
						while (true)
						{
							DecalEntityChunk entityChunk = entityChunks[num3];
							DecalCachedChunk cachedChunk = cachedChunks[num3];
							DecalCulledChunk culledChunk = culledChunks[num3];
							DecalDrawCallChunk drawCallChunk = drawCallChunks[num3];
							int count = entityChunks[num3].count;
							combinedChunks[num3] = new CombinedChunks
							{
								entityChunk = entityChunk,
								cachedChunk = cachedChunk,
								culledChunk = culledChunk,
								drawCallChunk = drawCallChunk,
								previousChunkIndex = num3,
								valid = (count != 0)
							};
							int num4 = chunkCount;
							combinedChunks = m_CombinedChunks;
							if (num3 + 1 >= num4)
							{
								break;
							}
							num3++;
						}
					}
				}
				else
				{
					combinedChunks = m_CombinedChunks;
				}
				combinedChunks.Sort((CombinedChunks a, CombinedChunks b) =>
				{
					if (!a.valid)
					{
						if (b.valid)
						{
							return 1;
						}
					}
					else if (!b.valid)
					{
						return -1;
					}
					int drawOrder = a.cachedChunk.drawOrder;
					int drawOrder2 = b.cachedChunk.drawOrder;
					if (drawOrder < drawOrder2)
					{
						return -1;
					}
					return (drawOrder > drawOrder2) ? 1 : a.entityChunk.material.GetHashCode().CompareTo(b.entityChunk.material.GetHashCode());
				});
				if (chunkCount < 1)
				{
					return;
				}
				int num5 = 0;
				while (num5 == m_CombinedChunks[num5].previousChunkIndex && m_CombinedChunks[num5].valid)
				{
					if (num5 + 1 >= chunkCount)
					{
						return;
					}
					num5++;
				}
				m_MaterialToChunkIndex.Clear();
				if (chunkCount >= 1)
				{
					int num6 = 0;
					int num7 = 0;
					int num8;
					while (true)
					{
						CombinedChunks combinedChunks2 = m_CombinedChunks[num6];
						if (!m_CombinedChunks[num6].valid)
						{
							combinedChunks2.entityChunk.currentJobHandle.Complete();
							combinedChunks2.cachedChunk.currentJobHandle.Complete();
							combinedChunks2.culledChunk.currentJobHandle.Complete();
							combinedChunks2.drawCallChunk.currentJobHandle.Complete();
							combinedChunks2.entityChunk.Dispose();
							combinedChunks2.cachedChunk.Dispose();
							combinedChunks2.culledChunk.Dispose();
							combinedChunks2.drawCallChunk.Dispose();
						}
						else
						{
							entityChunks[num6] = combinedChunks2.entityChunk;
							cachedChunks[num6] = combinedChunks2.cachedChunk;
							culledChunks[num6] = combinedChunks2.culledChunk;
							drawCallChunks[num6] = combinedChunks2.drawCallChunk;
							global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityChunk> list = entityChunks;
							if (!m_MaterialToChunkIndex.ContainsKey(list[num6].material))
							{
								global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityChunk> list2 = entityChunks;
								m_MaterialToChunkIndex.Add(list2[num6].material, num6);
							}
							m_CombinedChunkRemmap[combinedChunks2.previousChunkIndex] = num6;
							num7++;
						}
						num8 = chunkCount;
						if (num6 + 1 >= num8)
						{
							break;
						}
						num6++;
					}
					if (num8 <= num7)
					{
						m_DecalEntityIndexer.RemapChunkIndices(m_CombinedChunkRemmap);
						return;
					}
					entityChunks.RemoveRange(num7, num8 - num7);
					cachedChunks.RemoveRange(num7, chunkCount - num7);
					culledChunks.RemoveRange(num7, chunkCount - num7);
					drawCallChunks.RemoveRange(num7, chunkCount - num7);
					m_CombinedChunks.RemoveRange(num7, chunkCount - num7);
					chunkCount = num7;
					m_DecalEntityIndexer.RemapChunkIndices(m_CombinedChunkRemmap);
				}
				else
				{
					m_DecalEntityIndexer.RemapChunkIndices(m_CombinedChunkRemmap);
				}
			}
		}

		public void Dispose()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_ErrorMaterial);
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_DecalProjectorMesh);
			foreach (DecalEntityChunk entityChunk in entityChunks)
			{
				entityChunk.currentJobHandle.Complete();
			}
			foreach (DecalCachedChunk cachedChunk in cachedChunks)
			{
				cachedChunk.currentJobHandle.Complete();
			}
			foreach (DecalCulledChunk culledChunk in culledChunks)
			{
				culledChunk.currentJobHandle.Complete();
			}
			foreach (DecalDrawCallChunk drawCallChunk in drawCallChunks)
			{
				drawCallChunk.currentJobHandle.Complete();
			}
			foreach (DecalEntityChunk entityChunk2 in entityChunks)
			{
				entityChunk2.Dispose();
			}
			foreach (DecalCachedChunk cachedChunk2 in cachedChunks)
			{
				cachedChunk2.Dispose();
			}
			foreach (DecalCulledChunk culledChunk2 in culledChunks)
			{
				culledChunk2.Dispose();
			}
			foreach (DecalDrawCallChunk drawCallChunk2 in drawCallChunks)
			{
				drawCallChunk2.Dispose();
			}
			m_DecalEntityIndexer.Clear();
			m_MaterialToChunkIndex.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityChunk> list = entityChunks;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalCachedChunk> list2 = cachedChunks;
			int count2 = list2.Count;
			list2.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalCulledChunk> list3 = culledChunks;
			int count3 = list3.Count;
			list3.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalDrawCallChunk> list4 = drawCallChunks;
			int count4 = list4.Count;
			list4.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.DecalEntityManager.CombinedChunks> combinedChunks = m_CombinedChunks;
			int count5 = combinedChunks.Count;
			combinedChunks.Clear();
			chunkCount = 0;
		}
	}
}
