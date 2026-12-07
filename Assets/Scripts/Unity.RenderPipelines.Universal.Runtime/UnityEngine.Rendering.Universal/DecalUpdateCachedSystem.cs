using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalUpdateCachedSystem
	{
		[global::Unity.Burst.BurstCompileAttribute]
		public struct UpdateTransformsJob : global::UnityEngine.Jobs.IJobParallelForTransform
		{
			private static readonly global::Unity.Mathematics.quaternion k_MinusYtoZRotation = new global::Unity.Mathematics.quaternion
			{
				value = 
				{
					x = -0.70710677f,
					w = 0.70710677f
				}
			};

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> positions;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotations;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> scales;

			public global::Unity.Collections.NativeArray<bool> dirty;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.DecalScaleMode> scaleModes;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> sizeOffsets;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> decalToWorlds;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> normalToWorlds;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::UnityEngine.BoundingSphere> boundingSpheres;

			public float minDistance;

			private float DistanceBetweenQuaternions(global::Unity.Mathematics.quaternion a, global::Unity.Mathematics.quaternion b)
			{
				return (b.value.w - a.value.w) * (b.value.w - a.value.w) + ((b.value.z - a.value.z) * (b.value.z - a.value.z) + ((b.value.x - a.value.x) * (b.value.x - a.value.x) + (b.value.y - a.value.y) * (b.value.y - a.value.y)));
			}

			public unsafe void Execute(int index, global::UnityEngine.Jobs.TransformAccess transform)
			{
				global::UnityEngine.Jobs.TransformAccess transformAccess = transform;
				global::Unity.Mathematics.float3 float5 = transformAccess.position;
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(positions);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float num = minDistance;
				if ((z - float5.z) * (z - float5.z) + ((x - float5.x) * (x - float5.x) + (y - float5.y) * (y - float5.y)) > num)
				{
					global::Unity.Mathematics.float3 float6 = transformAccess.position;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(positions) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = float6;
				}
				float num2 = DistanceBetweenQuaternions(transformAccess.rotation, *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotations) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)));
				float num3 = minDistance;
				if (num2 > num3)
				{
					global::Unity.Mathematics.quaternion quaternion2 = transformAccess.rotation;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotations) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
				}
				global::Unity.Mathematics.float3 float7 = transformAccess.localScale;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(scales);
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float num4 = minDistance;
				if ((z2 - float7.z) * (z2 - float7.z) + ((x2 - float7.x) * (x2 - float7.x) + (y2 - float7.y) * (y2 - float7.y)) > num4)
				{
					global::Unity.Mathematics.float3 float8 = transformAccess.localScale;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(scales) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = float8;
				}
				else if (!((z - float5.z) * (z - float5.z) + ((x - float5.x) * (x - float5.x) + (y - float5.y) * (y - float5.y)) > num) && !(num2 > num3) && ((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dirty))[index * (uint)sizeof(bool)] == 0)
				{
					return;
				}
				float y7;
				float x8;
				float w5;
				float z7;
				float y8;
				float x9;
				float w6;
				float z8;
				float y9;
				float x10;
				float w7;
				float z9;
				float y10;
				float x11;
				float w8;
				float z10;
				float y11;
				float x12;
				if (*(DecalScaleMode*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(scaleModes) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalScaleMode)) == DecalScaleMode.InheritFromHierarchy)
				{
					global::Unity.Mathematics.float4x4 a = transformAccess.localToWorldMatrix;
					global::Unity.Mathematics.quaternion rotation = k_MinusYtoZRotation;
					global::Unity.Mathematics.float3 zero = global::Unity.Mathematics.float3.zero;
					global::Unity.Mathematics.float4x4 float4x5 = default;
					global::Unity.Mathematics.float4x4 float4x6 = global::Unity.Mathematics.math.mul(a, new global::Unity.Mathematics.float4x4(rotation, zero));
					float x3 = float4x6.c0.x;
					float y3 = float4x6.c0.y;
					float z3 = float4x6.c0.z;
					float w = float4x6.c0.w;
					float x4 = float4x6.c2.x;
					float y4 = float4x6.c2.y;
					float z4 = float4x6.c2.z;
					float w2 = float4x6.c2.w;
					float x5 = float4x6.c1.x;
					float y5 = float4x6.c1.y;
					float z5 = float4x6.c1.z;
					float w3 = float4x6.c1.w;
					float x6 = float4x6.c3.x;
					float y6 = float4x6.c3.y;
					float z6 = float4x6.c3.z;
					float w4 = float4x6.c3.w;
					float x7 = float4x6.c0.x;
					y7 = float4x6.c0.y;
					x8 = x7;
					w5 = w4;
					z7 = z6;
					y8 = y6;
					x9 = x6;
					w6 = w3;
					z8 = z5;
					y9 = y5;
					x10 = x5;
					w7 = w2;
					z9 = z4;
					y10 = y4;
					x11 = x4;
					w8 = w;
					z10 = z3;
					y11 = y3;
					x12 = x3;
				}
				else
				{
					global::Unity.Mathematics.quaternion quaternion3 = transformAccess.rotation;
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(positions);
					float x13 = k_MinusYtoZRotation.value.x;
					float y12 = k_MinusYtoZRotation.value.y;
					float z11 = k_MinusYtoZRotation.value.z;
					float w9 = k_MinusYtoZRotation.value.w;
					x9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					global::Unity.Mathematics.float3x3 float3x5 = default;
					float3x5 = new global::Unity.Mathematics.float3x3(new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = quaternion3.value.w * x13 + (quaternion3.value.y * z11 + quaternion3.value.x * w9) - quaternion3.value.z * y12,
							y = quaternion3.value.w * y12 + (quaternion3.value.z * x13 + quaternion3.value.y * w9) - quaternion3.value.x * z11,
							z = quaternion3.value.w * z11 + (quaternion3.value.x * y12 + quaternion3.value.z * w9) - quaternion3.value.y * x13,
							w = quaternion3.value.w * w9 - (quaternion3.value.x * x13 + quaternion3.value.y * y12) - quaternion3.value.z * z11
						}
					});
					float x14 = float3x5.c0.x;
					float y13 = float3x5.c0.y;
					float z12 = float3x5.c0.z;
					float x15 = float3x5.c2.x;
					float y14 = float3x5.c2.y;
					float z13 = float3x5.c2.z;
					float x16 = float3x5.c1.x;
					float y15 = float3x5.c1.y;
					float z14 = float3x5.c1.z;
					float x17 = float3x5.c0.x;
					y7 = float3x5.c0.y;
					x8 = x17;
					w5 = 1f;
					w6 = 0f;
					z8 = z14;
					y9 = y15;
					x10 = x16;
					w7 = 0f;
					z9 = z13;
					y10 = y14;
					x11 = x15;
					w8 = 0f;
					z10 = z12;
					y11 = y13;
					x12 = x14;
				}
				*(global::Unity.Mathematics.float4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(normalToWorlds) + (index & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)) = new global::Unity.Mathematics.float4x4
				{
					c0 = 
					{
						x = x12,
						y = y11,
						z = z10,
						w = w8
					},
					c1 = 
					{
						x = x11,
						y = y10,
						z = z9,
						w = w7
					},
					c2 = 
					{
						x = x10,
						y = y9,
						z = z8,
						w = w6
					},
					c3 = 
					{
						x = x9,
						y = y8,
						z = z7,
						w = w5
					}
				};
				global::Unity.Mathematics.float4x4 float4x7 = global::Unity.Mathematics.math.mul(new global::Unity.Mathematics.float4x4
				{
					c0 = 
					{
						x = x8,
						y = y7,
						z = z10,
						w = w8
					},
					c1 = 
					{
						x = x10,
						y = y9,
						z = z8,
						w = w6
					},
					c2 = 
					{
						x = x11,
						y = y10,
						z = z9,
						w = w7
					},
					c3 = 
					{
						x = x9,
						y = y8,
						z = z7,
						w = w5
					}
				}, *(global::Unity.Mathematics.float4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sizeOffsets) + (index & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)));
				*(global::Unity.Mathematics.float4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalToWorlds) + (index & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)) = float4x7;
				global::UnityEngine.BoundingSphere decalProjectBoundingSphere = GetDecalProjectBoundingSphere(float4x7);
				*(global::UnityEngine.BoundingSphere*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boundingSpheres) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.BoundingSphere)) = decalProjectBoundingSphere;
				((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dirty))[index * (uint)sizeof(bool)] = 0;
			}

			private global::UnityEngine.BoundingSphere GetDecalProjectBoundingSphere(global::UnityEngine.Matrix4x4 decalToWorld)
			{
				global::Unity.Mathematics.float4x4 float4x5 = decalToWorld;
				global::Unity.Mathematics.float4x4 float4x6 = decalToWorld;
				global::UnityEngine.Vector3 position = new global::Unity.Mathematics.float3
				{
					x = (float4x5.c0.x * -0.5f - float4x5.c1.x * 0.5f - float4x5.c2.x * 0.5f + float4x5.c3.x + (float4x6.c0.x * 0.5f + float4x6.c1.x * 0.5f + float4x6.c2.x * 0.5f + float4x6.c3.x)) * 0.5f,
					y = (float4x5.c0.y * -0.5f - float4x5.c1.y * 0.5f - float4x5.c2.y * 0.5f + float4x5.c3.y + (float4x6.c0.y * 0.5f + float4x6.c1.y * 0.5f + float4x6.c2.y * 0.5f + float4x6.c3.y)) * 0.5f,
					z = 0.5f * (float4x5.c0.z * -0.5f - float4x5.c1.z * 0.5f - float4x5.c2.z * 0.5f + float4x5.c3.z + (float4x6.c0.z * 0.5f + float4x6.c1.z * 0.5f + float4x6.c2.z * 0.5f + float4x6.c3.z))
				};
				return new global::UnityEngine.BoundingSphere
				{
					position = position,
					radius = (float)global::System.Math.Sqrt((float4x6.c0.w * 0.5f + float4x6.c1.w * 0.5f + float4x6.c2.w * 0.5f + float4x6.c3.w - (float4x5.c0.w * -0.5f - float4x5.c1.w * 0.5f - float4x5.c2.w * 0.5f + float4x5.c3.w)) * (float4x6.c0.w * 0.5f + float4x6.c1.w * 0.5f + float4x6.c2.w * 0.5f + float4x6.c3.w - (float4x5.c0.w * -0.5f - float4x5.c1.w * 0.5f - float4x5.c2.w * 0.5f + float4x5.c3.w)) + ((float4x6.c0.z * 0.5f + float4x6.c1.z * 0.5f + float4x6.c2.z * 0.5f + float4x6.c3.z - (float4x5.c0.z * -0.5f - float4x5.c1.z * 0.5f - float4x5.c2.z * 0.5f + float4x5.c3.z)) * (float4x6.c0.z * 0.5f + float4x6.c1.z * 0.5f + float4x6.c2.z * 0.5f + float4x6.c3.z - (float4x5.c0.z * -0.5f - float4x5.c1.z * 0.5f - float4x5.c2.z * 0.5f + float4x5.c3.z)) + ((float4x6.c0.x * 0.5f + float4x6.c1.x * 0.5f + float4x6.c2.x * 0.5f + float4x6.c3.x - (float4x5.c0.x * -0.5f - float4x5.c1.x * 0.5f - float4x5.c2.x * 0.5f + float4x5.c3.x)) * (float4x6.c0.x * 0.5f + float4x6.c1.x * 0.5f + float4x6.c2.x * 0.5f + float4x6.c3.x - (float4x5.c0.x * -0.5f - float4x5.c1.x * 0.5f - float4x5.c2.x * 0.5f + float4x5.c3.x)) + (float4x6.c0.y * 0.5f + float4x6.c1.y * 0.5f + float4x6.c2.y * 0.5f + float4x6.c3.y - (float4x5.c0.y * -0.5f - float4x5.c1.y * 0.5f - float4x5.c2.y * 0.5f + float4x5.c3.y)) * (float4x6.c0.y * 0.5f + float4x6.c1.y * 0.5f + float4x6.c2.y * 0.5f + float4x6.c3.y - (float4x5.c0.y * -0.5f - float4x5.c1.y * 0.5f - float4x5.c2.y * 0.5f + float4x5.c3.y))))) * 0.5f
				};
			}
		}

		private DecalEntityManager m_EntityManager;

		private global::UnityEngine.Rendering.ProfilingSampler m_Sampler;

		private global::UnityEngine.Rendering.ProfilingSampler m_SamplerJob;

		public DecalUpdateCachedSystem(DecalEntityManager entityManager)
		{
			m_EntityManager = entityManager;
			m_Sampler = new global::UnityEngine.Rendering.ProfilingSampler("DecalUpdateCachedSystem.Execute");
			m_SamplerJob = new global::UnityEngine.Rendering.ProfilingSampler("DecalUpdateCachedSystem.ExecuteJob");
		}

		public void Execute()
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_Sampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(null, sampler))
			{
				DecalEntityManager entityManager = m_EntityManager;
				for (int num = 0; num < entityManager.chunkCount; num++)
				{
					Execute(entityManager.entityChunks[num], m_EntityManager.cachedChunks[num], m_EntityManager.entityChunks[num].count);
					entityManager = m_EntityManager;
				}
			}
		}

		private void Execute(DecalEntityChunk entityChunk, DecalCachedChunk cachedChunk, int count)
		{
			if (count == 0)
			{
				return;
			}
			cachedChunk.currentJobHandle.Complete();
			global::UnityEngine.Material material = entityChunk.material;
			if (material.HasProperty("_DrawOrder"))
			{
				cachedChunk.drawOrder = material.GetInt("_DrawOrder");
			}
			if (!cachedChunk.isCreated)
			{
				cachedChunk.passIndexDBuffer = material.FindPass("DBufferProjector");
				cachedChunk.passIndexEmissive = material.FindPass("DecalProjectorForwardEmissive");
				cachedChunk.passIndexScreenSpace = material.FindPass("DecalScreenSpaceProjector");
				cachedChunk.passIndexGBuffer = material.FindPass("DecalGBufferProjector");
				cachedChunk.isCreated = true;
			}
			global::UnityEngine.Rendering.ProfilingSampler samplerJob = m_SamplerJob;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(null, samplerJob);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> positions = cachedChunk.positions;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotation = cachedChunk.rotation;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> scales = cachedChunk.scales;
			global::Unity.Collections.NativeArray<bool> dirty = cachedChunk.dirty;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.DecalScaleMode> scaleModes = cachedChunk.scaleModes;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> sizeOffsets = cachedChunk.sizeOffsets;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> decalToWorlds = cachedChunk.decalToWorlds;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> normalToWorlds = cachedChunk.normalToWorlds;
			global::Unity.Collections.NativeArray<global::UnityEngine.BoundingSphere> boundingSpheres = cachedChunk.boundingSpheres;
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray = entityChunk.transformAccessArray;
			global::Unity.Jobs.JobHandle currentJobHandle;
			try
			{
				currentJobHandle = new UpdateTransformsJob
				{
					positions = positions,
					rotations = rotation,
					scales = scales,
					dirty = dirty,
					scaleModes = scaleModes,
					sizeOffsets = sizeOffsets,
					decalToWorlds = decalToWorlds,
					normalToWorlds = normalToWorlds,
					boundingSpheres = boundingSpheres,
					minDistance = float.Epsilon
				}.Schedule(transformAccessArray);
			}
			catch (global::System.Exception ex)
			{
				profilingScope.Dispose();
				if (ex == null)
				{
					return;
				}
				throw;
			}
			cachedChunk.currentJobHandle = currentJobHandle;
			profilingScope.Dispose();
		}
	}
}
