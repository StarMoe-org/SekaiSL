using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	internal class DecalCreateDrawCallSystem
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct DrawCallJob : global::Unity.Jobs.IJob
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> decalToWorlds;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> normalToWorlds;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> sizeOffsets;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> drawDistances;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> angleFades;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> uvScaleBiases;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> layerMasks;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<ulong> sceneLayerMasks;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> fadeFactors;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::UnityEngine.BoundingSphere> boundingSpheres;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<uint> renderingLayerMasks;

			public global::UnityEngine.Vector3 cameraPosition;

			public ulong sceneCullingMask;

			public int cullingMask;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> visibleDecalIndices;

			public int visibleDecalCount;

			public float maxDrawDistance;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> decalToWorldsDraw;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> normalToDecalsDraw;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> renderingLayerMasksDraw;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.DecalSubDrawCall> subCalls;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> subCallCount;

			public unsafe void Execute()
			{
				int num4;
				if (visibleDecalCount >= 1)
				{
					long num = 0L;
					int num2 = 0;
					int num3 = 0;
					num4 = 0;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(visibleDecalIndices);
						void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(layerMasks);
						int num5 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						int num6 = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						if ((((uint)cullingMask >> num6) & 1) != 0)
						{
							void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boundingSpheres);
							void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(drawDistances);
							float x = cameraPosition.x;
							float x2 = ((global::UnityEngine.BoundingSphere*)((byte*)unsafeBufferPointerWithoutChecks3 + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.BoundingSphere)))->position.x;
							float y = ((global::UnityEngine.BoundingSphere*)((byte*)unsafeBufferPointerWithoutChecks3 + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.BoundingSphere)))->position.y;
							float z = ((global::UnityEngine.BoundingSphere*)((byte*)unsafeBufferPointerWithoutChecks3 + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.BoundingSphere)))->position.z;
							float radius = ((global::UnityEngine.BoundingSphere*)((byte*)unsafeBufferPointerWithoutChecks3 + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.BoundingSphere)))->radius;
							float x3 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks4 + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
							float y2 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks4 + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
							float y3 = cameraPosition.y;
							float z2 = cameraPosition.z;
							float num7 = maxDrawDistance;
							if (!((float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z)) > radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3)))
							{
								global::Unity.Mathematics.float4x4 float4x5 = *(global::Unity.Mathematics.float4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalToWorlds) + (num5 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4));
								*(global::Unity.Mathematics.float4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(decalToWorldsDraw) + (num2 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)) = float4x5;
								void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(angleFades);
								void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(normalToWorlds);
								void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(fadeFactors);
								void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(uvScaleBiases);
								global::Unity.Mathematics.float2 float5 = *(global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks5 + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
								float num8 = *(float*)((byte*)unsafeBufferPointerWithoutChecks7 + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
								global::Unity.Mathematics.float4x4* ptr = (global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks6 + (num5 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4));
								float z3 = ptr->c0.z;
								float x4 = ptr->c0.x;
								float y4 = ptr->c0.y;
								float x5 = ((global::Unity.Mathematics.float4*)((byte*)unsafeBufferPointerWithoutChecks8 + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4)))->x;
								float y5 = ((global::Unity.Mathematics.float4*)((byte*)unsafeBufferPointerWithoutChecks8 + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4)))->y;
								float z4 = ((global::Unity.Mathematics.float4*)((byte*)unsafeBufferPointerWithoutChecks8 + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4)))->z;
								float w = ((global::Unity.Mathematics.float4*)((byte*)unsafeBufferPointerWithoutChecks8 + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4)))->w;
								float z5 = ptr->c1.z;
								float x6 = ptr->c1.x;
								float y6 = ptr->c1.y;
								float z6 = ptr->c2.z;
								float x7 = ptr->c2.x;
								float y7 = ptr->c2.y;
								*(global::Unity.Mathematics.float4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(normalToDecalsDraw) + (num2 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)) = new global::Unity.Mathematics.float4x4
								{
									c0 = 
									{
										x = x4,
										y = y4,
										z = z3,
										w = x5
									},
									c1 = 
									{
										x = x6,
										y = y6,
										z = z5,
										w = y5
									},
									c2 = 
									{
										x = x7,
										y = y7,
										z = z6,
										w = z4
									},
									c3 = 
									{
										x = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits((radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3) - (float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z))) / ((1f - y2) * (radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3)))) & 0x7FFFFFFF) <= 2139095040u && !((radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3) - (float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z))) / ((1f - y2) * (radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3))) > 1f)) ? ((radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3) - (float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z))) / ((1f - y2) * (radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits((radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3) - (float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z))) / ((1f - y2) * (radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3)))) & 0x7FFFFFFF) <= 2139095040u && !((radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3) - (float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z))) / ((1f - y2) * (radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3))) > 1f)) ? ((radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3) - (float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z))) / ((1f - y2) * (radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits((radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3) - (float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z))) / ((1f - y2) * (radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3)))) & 0x7FFFFFFF) <= 2139095040u && !((radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3) - (float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z))) / ((1f - y2) * (radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3))) > 1f)) ? ((radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3) - (float)global::System.Math.Sqrt((x - x2) * (x - x2) + (y3 - y) * (y3 - y) + (z2 - z) * (z2 - z))) / ((1f - y2) * (radius + (((uint)(global::System.BitConverter.SingleToInt32Bits(num7) & 0x7FFFFFFF) <= 2139095040u && !(x3 < num7)) ? num7 : x3)))) : 1f) : 0f) * num8,
										y = float5.x,
										z = float5.y,
										w = w
									}
								};
								uint num9 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderingLayerMasks) + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
								*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderingLayerMasksDraw) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = num9;
								if (num2 + 1 - num3 < 250)
								{
									num2++;
								}
								else
								{
									*(DecalSubDrawCall*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(subCalls) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalSubDrawCall)) = new DecalSubDrawCall
									{
										start = num3,
										end = num2 + 1
									};
									num3 = num2 + 1;
									num2++;
									num4++;
								}
							}
						}
						if (num + 1L >= visibleDecalCount)
						{
							break;
						}
						num++;
					}
					if (num2 != num3)
					{
						*(DecalSubDrawCall*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(subCalls) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(DecalSubDrawCall)) = new DecalSubDrawCall
						{
							start = num3,
							end = num2
						};
						num4++;
					}
				}
				else
				{
					num4 = 0;
				}
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(subCallCount) + 0L * (long)(uint)sizeof(int)) = num4;
			}
		}

		private DecalEntityManager m_EntityManager;

		private global::UnityEngine.Rendering.ProfilingSampler m_Sampler;

		private float m_MaxDrawDistance;

		public float maxDrawDistance
		{
			get
			{
				return m_MaxDrawDistance;
			}
			set
			{
				m_MaxDrawDistance = value;
			}
		}

		public DecalCreateDrawCallSystem(DecalEntityManager entityManager, float maxDrawDistance)
		{
			m_EntityManager = entityManager;
			m_Sampler = new global::UnityEngine.Rendering.ProfilingSampler("DecalCreateDrawCallSystem.Execute");
			m_MaxDrawDistance = maxDrawDistance;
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
					Execute(entityManager.cachedChunks[num], m_EntityManager.culledChunks[num], m_EntityManager.drawCallChunks[num], m_EntityManager.cachedChunks[num].count);
					entityManager = m_EntityManager;
				}
			}
		}

		private void Execute(DecalCachedChunk cachedChunk, DecalCulledChunk culledChunk, DecalDrawCallChunk drawCallChunk, int count)
		{
			if (count != 0)
			{
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> decalToWorlds = cachedChunk.decalToWorlds;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> normalToWorlds = cachedChunk.normalToWorlds;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> sizeOffsets = cachedChunk.sizeOffsets;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> drawDistances = cachedChunk.drawDistances;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> angleFades = cachedChunk.angleFades;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> uvScaleBias = cachedChunk.uvScaleBias;
				global::Unity.Collections.NativeArray<int> layerMasks = cachedChunk.layerMasks;
				global::Unity.Collections.NativeArray<ulong> sceneLayerMasks = cachedChunk.sceneLayerMasks;
				global::Unity.Collections.NativeArray<float> fadeFactors = cachedChunk.fadeFactors;
				global::Unity.Collections.NativeArray<global::UnityEngine.BoundingSphere> boundingSpheres = cachedChunk.boundingSpheres;
				global::Unity.Collections.NativeArray<uint> renderingLayerMasks = cachedChunk.renderingLayerMasks;
				global::UnityEngine.Vector3 cameraPosition = culledChunk.cameraPosition;
				ulong sceneCullingMask = culledChunk.sceneCullingMask;
				global::Unity.Collections.NativeArray<int> visibleDecalIndices = culledChunk.visibleDecalIndices;
				int cullingMask = culledChunk.cullingMask;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> decalToWorlds2 = drawCallChunk.decalToWorlds;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> normalToDecals = drawCallChunk.normalToDecals;
				float num = m_MaxDrawDistance;
				int visibleDecalCount = culledChunk.visibleDecalCount;
				global::Unity.Collections.NativeArray<float> renderingLayerMasks2 = drawCallChunk.renderingLayerMasks;
				global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.DecalSubDrawCall> subCalls = drawCallChunk.subCalls;
				global::Unity.Collections.NativeArray<int> subCallCounts = drawCallChunk.subCallCounts;
				cachedChunk.currentJobHandle = (drawCallChunk.currentJobHandle = global::Unity.Jobs.IJobExtensions.Schedule(dependsOn: cachedChunk.currentJobHandle, jobData: new DrawCallJob
				{
					decalToWorlds = decalToWorlds,
					normalToWorlds = normalToWorlds,
					sizeOffsets = sizeOffsets,
					drawDistances = drawDistances,
					angleFades = angleFades,
					uvScaleBiases = uvScaleBias,
					layerMasks = layerMasks,
					sceneLayerMasks = sceneLayerMasks,
					fadeFactors = fadeFactors,
					boundingSpheres = boundingSpheres,
					renderingLayerMasks = renderingLayerMasks,
					cameraPosition = cameraPosition,
					sceneCullingMask = sceneCullingMask,
					cullingMask = cullingMask,
					visibleDecalIndices = visibleDecalIndices,
					visibleDecalCount = visibleDecalCount,
					maxDrawDistance = num,
					decalToWorldsDraw = decalToWorlds2,
					normalToDecalsDraw = normalToDecals,
					renderingLayerMasksDraw = renderingLayerMasks2,
					subCalls = subCalls,
					subCallCount = subCallCounts
				}));
			}
		}
	}
}
