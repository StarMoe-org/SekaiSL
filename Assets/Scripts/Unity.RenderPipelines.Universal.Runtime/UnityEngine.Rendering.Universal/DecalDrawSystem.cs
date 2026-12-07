using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	internal abstract class DecalDrawSystem
	{
		protected DecalEntityManager m_EntityManager;

		private global::UnityEngine.Matrix4x4[] m_WorldToDecals;

		private global::UnityEngine.Matrix4x4[] m_NormalToDecals;

		private float[] m_DecalLayerMasks;

		private global::UnityEngine.Rendering.ProfilingSampler m_Sampler;

		public global::UnityEngine.Material overrideMaterial { get; set; }

		public DecalDrawSystem(string sampler, DecalEntityManager entityManager)
		{
			m_EntityManager = entityManager;
			m_WorldToDecals = new global::UnityEngine.Matrix4x4[250];
			m_NormalToDecals = new global::UnityEngine.Matrix4x4[250];
			m_DecalLayerMasks = new float[250];
			m_Sampler = new global::UnityEngine.Rendering.ProfilingSampler(sampler);
		}

		public void Execute(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_Sampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				DecalEntityManager entityManager = m_EntityManager;
				for (int num = 0; num < entityManager.chunkCount; num++)
				{
					Execute(cmd, entityManager.entityChunks[num], m_EntityManager.cachedChunks[num], m_EntityManager.drawCallChunks[num], m_EntityManager.entityChunks[num].count);
					entityManager = m_EntityManager;
				}
			}
		}

		protected virtual global::UnityEngine.Material GetMaterial(DecalEntityChunk decalEntityChunk)
		{
			return decalEntityChunk.material;
		}

		protected abstract int GetPassIndex(DecalCachedChunk decalCachedChunk);

		private void Execute(global::UnityEngine.Rendering.CommandBuffer cmd, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk, int count)
		{
			decalCachedChunk.currentJobHandle.Complete();
			decalDrawCallChunk.currentJobHandle.Complete();
			global::UnityEngine.Material material = GetMaterial(decalEntityChunk);
			int passIndex = GetPassIndex(decalCachedChunk);
			if (count == 0 || passIndex == -1 || material == null)
			{
				return;
			}
			if (global::UnityEngine.SystemInfo.supportsInstancing)
			{
				if (!material.enableInstancing)
				{
					Draw(cmd, decalEntityChunk, decalCachedChunk, decalDrawCallChunk, passIndex);
				}
				else
				{
					DrawInstanced(cmd, decalEntityChunk, decalCachedChunk, decalDrawCallChunk, passIndex);
				}
			}
			else
			{
				Draw(cmd, decalEntityChunk, decalCachedChunk, decalDrawCallChunk, passIndex);
			}
		}

		private unsafe void Draw(global::UnityEngine.Rendering.CommandBuffer cmd, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk, int passIndex)
		{
			global::UnityEngine.Mesh decalProjectorMesh = m_EntityManager.decalProjectorMesh;
			global::UnityEngine.Material material = GetMaterial(decalEntityChunk);
			decalCachedChunk.propertyBlock.SetVector("unity_LightData", new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f,
				z = 1f
			});
			int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.subCallCounts) + 0L * (long)(uint)sizeof(int));
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.subCalls);
				int num3 = ((DecalSubDrawCall*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalSubDrawCall)))->start;
				int end = ((DecalSubDrawCall*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalSubDrawCall)))->end;
				if (num3 < end)
				{
					int num4 = num3;
					int num5 = end - num3;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.normalToDecals);
						decalCachedChunk.propertyBlock.SetMatrix("_NormalToWorld", *(global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks2 + num3 * (uint)sizeof(global::Unity.Mathematics.float4x4)));
						decalCachedChunk.propertyBlock.SetFloat("_DecalLayerMaskFromDecal", *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.renderingLayerMasks) + num4 * (uint)sizeof(float)));
						cmd.DrawMesh(decalProjectorMesh, *(global::Unity.Mathematics.float4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.decalToWorlds) + num3 * (uint)sizeof(global::Unity.Mathematics.float4x4)), material, 0, passIndex, decalCachedChunk.propertyBlock);
						if (num5 == 1)
						{
							break;
						}
						num3++;
						num4++;
						num5 += -1;
					}
				}
				if (num2 + 1L == (uint)num)
				{
					break;
				}
				num2++;
			}
		}

		private unsafe void DrawInstanced(global::UnityEngine.Rendering.CommandBuffer cmd, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk, int passIndex)
		{
			global::UnityEngine.Mesh decalProjectorMesh = m_EntityManager.decalProjectorMesh;
			global::UnityEngine.Material material = GetMaterial(decalEntityChunk);
			decalCachedChunk.propertyBlock.SetVector("unity_LightData", new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f,
				z = 1f
			});
			int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.subCallCounts) + 0L * (long)(uint)sizeof(int));
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.subCalls);
				int start = ((DecalSubDrawCall*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(DecalSubDrawCall)))->start;
				int end = ((DecalSubDrawCall*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(DecalSubDrawCall)))->end;
				global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>.Copy(decalDrawCallChunk.decalToWorlds.Reinterpret<global::UnityEngine.Matrix4x4>(), start, m_WorldToDecals, 0, end - start);
				global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>.Copy(decalDrawCallChunk.normalToDecals.Reinterpret<global::UnityEngine.Matrix4x4>(), start, m_NormalToDecals, 0, end - start);
				global::Unity.Collections.NativeArray<float>.Copy(decalDrawCallChunk.renderingLayerMasks.Reinterpret<float>(), start, m_DecalLayerMasks, 0, end - start);
				decalCachedChunk.propertyBlock.SetMatrixArray("_NormalToWorld", m_NormalToDecals);
				decalCachedChunk.propertyBlock.SetFloatArray("_DecalLayerMaskFromDecal", m_DecalLayerMasks);
				cmd.DrawMeshInstanced(decalProjectorMesh, 0, material, passIndex, m_WorldToDecals, end - start, decalCachedChunk.propertyBlock);
				if ((ulong)(uint)num << 3 == (ulong)(num3 + 8L))
				{
					break;
				}
				num2++;
				num3 += 8L;
			}
		}

		public void Execute(in CameraData cameraData)
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_Sampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(null, sampler))
			{
				DecalEntityManager entityManager = m_EntityManager;
				for (int num = 0; num < entityManager.chunkCount; num++)
				{
					Execute(in cameraData, entityManager.entityChunks[num], m_EntityManager.cachedChunks[num], m_EntityManager.drawCallChunks[num], m_EntityManager.entityChunks[num].count);
					entityManager = m_EntityManager;
				}
			}
		}

		private void Execute(in CameraData cameraData, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk, int count)
		{
			decalCachedChunk.currentJobHandle.Complete();
			decalDrawCallChunk.currentJobHandle.Complete();
			global::UnityEngine.Material material = GetMaterial(decalEntityChunk);
			int passIndex = GetPassIndex(decalCachedChunk);
			if (count == 0 || passIndex == -1 || material == null)
			{
				return;
			}
			if (global::UnityEngine.SystemInfo.supportsInstancing)
			{
				if (!material.enableInstancing)
				{
					Draw(in cameraData, decalEntityChunk, decalCachedChunk, decalDrawCallChunk);
				}
				else
				{
					DrawInstanced(in cameraData, decalEntityChunk, decalCachedChunk, decalDrawCallChunk);
				}
			}
			else
			{
				Draw(in cameraData, decalEntityChunk, decalCachedChunk, decalDrawCallChunk);
			}
		}

		private unsafe void Draw(in CameraData cameraData, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk)
		{
			global::UnityEngine.Mesh decalProjectorMesh = m_EntityManager.decalProjectorMesh;
			global::UnityEngine.Material material = GetMaterial(decalEntityChunk);
			int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.subCallCounts) + 0L * (long)(uint)sizeof(int));
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.subCalls);
				int num3 = ((DecalSubDrawCall*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalSubDrawCall)))->start;
				int end = ((DecalSubDrawCall*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalSubDrawCall)))->end;
				if (num3 < end)
				{
					int num4 = num3;
					int num5 = end - num3;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.normalToDecals);
						decalCachedChunk.propertyBlock.SetMatrix("_NormalToWorld", *(global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks2 + num3 * (uint)sizeof(global::Unity.Mathematics.float4x4)));
						decalCachedChunk.propertyBlock.SetFloat("_DecalLayerMaskFromDecal", *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.renderingLayerMasks) + num4 * (uint)sizeof(float)));
						global::UnityEngine.Matrix4x4 matrix = *(global::Unity.Mathematics.float4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.decalToWorlds) + num3 * (uint)sizeof(global::Unity.Mathematics.float4x4));
						global::UnityEngine.Camera camera = cameraData.camera;
						void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalCachedChunk.layerMasks);
						global::UnityEngine.Graphics.DrawMesh(properties: decalCachedChunk.propertyBlock, mesh: decalProjectorMesh, matrix: matrix, material: material, layer: *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + num4 * (uint)sizeof(int)), camera: camera, submeshIndex: 0);
						if (num5 == 1)
						{
							break;
						}
						num3++;
						num4++;
						num5 += -1;
					}
				}
				if (num2 + 1L == (uint)num)
				{
					break;
				}
				num2++;
			}
		}

		private unsafe void DrawInstanced(in CameraData cameraData, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk)
		{
			global::UnityEngine.Mesh decalProjectorMesh = m_EntityManager.decalProjectorMesh;
			global::UnityEngine.Material material = GetMaterial(decalEntityChunk);
			decalCachedChunk.propertyBlock.SetVector("unity_LightData", new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f,
				z = 1f
			});
			int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.subCallCounts) + 0L * (long)(uint)sizeof(int));
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalDrawCallChunk.subCalls);
				int start = ((DecalSubDrawCall*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(DecalSubDrawCall)))->start;
				int end = ((DecalSubDrawCall*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(DecalSubDrawCall)))->end;
				global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>.Copy(decalDrawCallChunk.decalToWorlds.Reinterpret<global::UnityEngine.Matrix4x4>(), start, m_WorldToDecals, 0, end - start);
				global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>.Copy(decalDrawCallChunk.normalToDecals.Reinterpret<global::UnityEngine.Matrix4x4>(), start, m_NormalToDecals, 0, end - start);
				global::Unity.Collections.NativeArray<float>.Copy(decalDrawCallChunk.renderingLayerMasks.Reinterpret<float>(), start, m_DecalLayerMasks, 0, end - start);
				decalCachedChunk.propertyBlock.SetMatrixArray("_NormalToWorld", m_NormalToDecals);
				decalCachedChunk.propertyBlock.SetFloatArray("_DecalLayerMaskFromDecal", m_DecalLayerMasks);
				global::UnityEngine.Graphics.DrawMeshInstanced(decalProjectorMesh, 0, material, m_WorldToDecals, end - start, decalCachedChunk.propertyBlock, global::UnityEngine.Rendering.ShadowCastingMode.On, receiveShadows: true, 0, cameraData.camera);
				if ((ulong)(uint)num << 3 == (ulong)(num3 + 8L))
				{
					break;
				}
				num2++;
				num3 += 8L;
			}
		}
	}
}
