using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	[global::Unity.Burst.BurstCompileAttribute(FloatMode = global::Unity.Burst.FloatMode.Fast, DisableSafetyChecks = true, OptimizeFor = global::Unity.Burst.OptimizeFor.Performance)]
	internal struct TilingJob : global::Unity.Jobs.IJobFor
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass19_0
		{
			public global::UnityEngine.Rendering.VisibleLight light;

			public global::Unity.Mathematics.float3 lightPositionVS;

			public global::Unity.Mathematics.float3 lightDirectionVS;

			public float cosHalfAngle;

			public float coneHeight;
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass20_0
		{
			public global::UnityEngine.Rendering.VisibleLight light;

			public global::Unity.Mathematics.float3 lightPosVS;

			public global::Unity.Mathematics.float3 lightDirVS;

			public float cosHalfAngle;
		}

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> lights;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleReflectionProbe> reflectionProbes;

		[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
		public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.InclusiveRange> tileRanges;

		public int itemsPerTile;

		public int rangesPerItem;

		public Fixed2<global::Unity.Mathematics.float4x4> worldToViews;

		public global::Unity.Mathematics.float4 centerOffset;

		public global::Unity.Mathematics.float2 tileScale;

		public global::Unity.Mathematics.float2 tileScaleInv;

		public Fixed2<global::Unity.Mathematics.float2> viewPlaneHalfSizes;

		public Fixed2<global::Unity.Mathematics.float2> viewPlaneHalfSizeInvs;

		public global::Unity.Mathematics.int2 tileCount;

		public float near;

		public bool isOrthographic;

		private InclusiveRange m_TileYRange;

		private int m_Offset;

		private int m_ViewIndex;

		private global::Unity.Mathematics.float2 m_CenterOffset;

		private static readonly global::Unity.Mathematics.float3[] k_CubePoints;

		private static readonly global::Unity.Mathematics.int4[] k_CubeLineIndices;

		public unsafe void Execute(int jobIndex)
		{
			int num = itemsPerTile;
			int num2 = rangesPerItem;
			int num3 = jobIndex;
			int num4 = num;
			int num5 = num3;
			m_ViewIndex = num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			};
			float y = centerOffset.y;
			float w = centerOffset.w;
			float x = centerOffset.x;
			float z = centerOffset.z;
			m_Offset = num2 * jobIndex;
			global::Unity.Mathematics.float2 float5 = default;
			int num6 = jobIndex;
			int num7 = num;
			int num8 = num6;
			float5.x = global::System.BitConverter.Int32BitsToSingle((int)(((num7 switch
			{
				0 => 0, 
				-1 => -num8, 
				_ => num8 / num7, 
			} != 0) ? ((uint)global::System.BitConverter.SingleToInt32Bits(z) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(w) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(x) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(y) << 32))) & 0xFFFFFFFFL));
			int num9 = jobIndex;
			int num10 = num;
			int num11 = num9;
			float5.y = global::System.BitConverter.Int32BitsToSingle((int)(((num10 switch
			{
				0 => 0, 
				-1 => -num11, 
				_ => num11 / num10, 
			} != 0) ? ((uint)global::System.BitConverter.SingleToInt32Bits(z) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(w) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(x) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(y) << 32))) >> 32));
			m_CenterOffset = float5;
			m_TileYRange = new InclusiveRange
			{
				start = short.MaxValue,
				end = short.MinValue
			};
			if (num2 >= 1)
			{
				*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + ((num2 * jobIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = new InclusiveRange
				{
					start = short.MaxValue,
					end = short.MinValue
				};
				if (rangesPerItem >= 2)
				{
					int num12 = 1;
					while (true)
					{
						int offset = m_Offset;
						*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + ((num12 + offset) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = new InclusiveRange
						{
							start = short.MaxValue,
							end = short.MinValue
						};
						if (num12 + 1 >= rangesPerItem)
						{
							break;
						}
						num12++;
					}
				}
			}
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)lights).Length;
			int num13 = jobIndex;
			int num14 = jobIndex;
			int num15 = num;
			int num16 = num14;
			if (num13 - num15 switch
			{
				0 => 0, 
				-1 => -num16, 
				_ => num16 / num15, 
			} * num < length)
			{
				if (isOrthographic)
				{
					int num17 = jobIndex;
					int num18 = jobIndex;
					int num19 = num;
					int num20 = num18;
					TileLightOrthographic(num17 - num19 switch
					{
						0 => 0, 
						-1 => -num20, 
						_ => num20 / num19, 
					} * num);
				}
				else
				{
					int num21 = jobIndex;
					int num22 = jobIndex;
					int num23 = num;
					int num24 = num22;
					TileLight(num21 - num23 switch
					{
						0 => 0, 
						-1 => -num24, 
						_ => num24 / num23, 
					} * num);
				}
			}
			else
			{
				int num25 = jobIndex;
				int num26 = jobIndex;
				int num27 = num;
				int num28 = num26;
				TileReflectionProbe(num25 - num27 switch
				{
					0 => 0, 
					-1 => -num28, 
					_ => num28 / num27, 
				} * num);
			}
		}

		private unsafe void TileLight(int lightIndex)
		{
			global::UnityEngine.Rendering.VisibleLight light = *(global::UnityEngine.Rendering.VisibleLight*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lights) + lightIndex * (uint)sizeof(global::UnityEngine.Rendering.VisibleLight));
			global::Unity.Mathematics.float4x4 float4x5 = light.localToWorldMatrix;
			int viewIndex = m_ViewIndex;
			global::Unity.Mathematics.float4x4 float4x6 = worldToViews[viewIndex];
			if (near <= -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z))
			{
				ExpandY(new global::Unity.Mathematics.float3
				{
					x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
					y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y,
					z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z)
				});
			}
			int viewIndex2 = m_ViewIndex;
			global::Unity.Mathematics.float4x4 float4x7 = worldToViews[viewIndex2];
			float spotAngle = light.spotAngle;
			float range = light.range;
			float num = square(range);
			double num2 = global::ReSekai.Decompiler.NativeImports.cos(spotAngle * 0.5f * ((float)3.141592653589793 / 180f));
			float num3 = square(near - -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z));
			GetSphereHorizon(near: near, center: new global::Unity.Mathematics.float2
			{
				x = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y,
				y = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z)
			}, radius: range, clipRadius: (float)global::System.Math.Sqrt(num - num3), p0: out var p, p1: out var p2);
			_003C_003Ec__DisplayClass19_0 obj = new _003C_003Ec__DisplayClass19_0
			{
				light = light,
				lightPositionVS = 
				{
					x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
					y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y,
					z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z)
				},
				lightDirectionVS = 
				{
					x = (float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) * (1f / (float)global::System.Math.Sqrt((float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) * (float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) + ((float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) * (float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) + (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f) * (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f)))),
					y = (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f) * (1f / (float)global::System.Math.Sqrt((float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) * (float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) + ((float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) * (float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) + (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f) * (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f)))),
					z = 1f / (float)global::System.Math.Sqrt((float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) * (float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) + ((float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) * (float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) + (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f) * (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f))) * -(float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f)
				},
				cosHalfAngle = (float)num2,
				coneHeight = range * (float)num2
			};
			if (_003CTileLight_003Eg__SpherePointIsValid_007C19_0(new global::Unity.Mathematics.float3
			{
				x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
				y = p.x,
				z = p.y
			}, ref obj))
			{
				ExpandY(new global::Unity.Mathematics.float3
				{
					x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
					y = p.x,
					z = p.y
				});
			}
			if (_003CTileLight_003Eg__SpherePointIsValid_007C19_0(new global::Unity.Mathematics.float3
			{
				x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
				y = p2.x,
				z = p2.y
			}, ref obj))
			{
				ExpandY(new global::Unity.Mathematics.float3
				{
					x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
					y = p2.x,
					z = p2.y
				});
			}
			GetSphereHorizon(near: near, center: new global::Unity.Mathematics.float2
			{
				x = obj.lightPositionVS.x,
				y = obj.lightPositionVS.z
			}, radius: range, clipRadius: (float)global::System.Math.Sqrt(num - num3), p0: out var p3, p1: out var p4);
			_003C_003Ec__DisplayClass19_0 obj2 = obj;
			if (_003CTileLight_003Eg__SpherePointIsValid_007C19_0(new global::Unity.Mathematics.float3
			{
				x = p3.x,
				y = obj.lightPositionVS.y,
				z = p3.y
			}, ref obj2))
			{
				ExpandY(new global::Unity.Mathematics.float3
				{
					x = p3.x,
					y = obj.lightPositionVS.y,
					z = p3.y
				});
			}
			if (_003CTileLight_003Eg__SpherePointIsValid_007C19_0(new global::Unity.Mathematics.float3
			{
				x = p4.x,
				y = obj.lightPositionVS.y,
				z = p4.y
			}, ref obj2))
			{
				ExpandY(new global::Unity.Mathematics.float3
				{
					x = p4.x,
					y = obj.lightPositionVS.y,
					z = p4.y
				});
			}
			global::UnityEngine.Rendering.VisibleLight light2 = obj2.light;
			_003C_003Ec__DisplayClass19_0 obj3;
			if (light2.lightType != global::UnityEngine.LightType.Spot)
			{
				obj3 = new _003C_003Ec__DisplayClass19_0
				{
					light = light2,
					lightPositionVS = obj2.lightPositionVS,
					lightDirectionVS = obj2.lightDirectionVS,
					cosHalfAngle = obj2.cosHalfAngle,
					coneHeight = obj2.coneHeight
				};
			}
			else
			{
				float num4;
				float num5;
				float num6;
				if (global::System.Math.Abs(global::System.Math.Abs(obj2.lightDirectionVS.x) + -1f) < 1E-06f)
				{
					num4 = 1f;
					num5 = 0f;
					num6 = 0f;
				}
				else
				{
					float num7 = (obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * 0f) * (1f / (float)global::System.Math.Sqrt((obj2.lightDirectionVS.x * 0f - obj2.lightDirectionVS.y) * (obj2.lightDirectionVS.x * 0f - obj2.lightDirectionVS.y) + ((obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * 0f) * (obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * 0f) + (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z * 0f) * (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z * 0f))));
					float num8 = (obj2.lightDirectionVS.x * 0f - obj2.lightDirectionVS.y) * (1f / (float)global::System.Math.Sqrt((obj2.lightDirectionVS.x * 0f - obj2.lightDirectionVS.y) * (obj2.lightDirectionVS.x * 0f - obj2.lightDirectionVS.y) + ((obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * 0f) * (obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * 0f) + (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z * 0f) * (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z * 0f))));
					num6 = (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z * 0f) * (1f / (float)global::System.Math.Sqrt((obj2.lightDirectionVS.x * 0f - obj2.lightDirectionVS.y) * (obj2.lightDirectionVS.x * 0f - obj2.lightDirectionVS.y) + ((obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * 0f) * (obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * 0f) + (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z * 0f) * (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z * 0f))));
					num5 = num8;
					num4 = num7;
				}
				GetProjectedCircleHorizon(new global::Unity.Mathematics.float2
				{
					x = obj2.lightPositionVS.y + obj2.lightDirectionVS.y * obj2.coneHeight,
					y = obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight
				}, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight), new global::Unity.Mathematics.float2
				{
					x = num4,
					y = num5
				}, new global::Unity.Mathematics.float2
				{
					x = num6 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num5,
					y = obj2.lightDirectionVS.x * num4 - num6 * obj2.lightDirectionVS.y
				}, out var uv, out var uv2);
				float num9 = near;
				if (obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + num5 * uv.x + (obj2.lightDirectionVS.x * num4 - num6 * obj2.lightDirectionVS.y) * uv.y >= num9)
				{
					ExpandY(new global::Unity.Mathematics.float3
					{
						x = obj2.lightPositionVS.x + obj2.lightDirectionVS.x * obj2.coneHeight + num6 * uv.x + (num5 * obj2.lightDirectionVS.y - num4 * obj2.lightDirectionVS.z) * uv.y,
						y = obj2.lightPositionVS.y + obj2.lightDirectionVS.y * obj2.coneHeight + num4 * uv.x + (num6 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num5) * uv.y,
						z = obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + num5 * uv.x + (obj2.lightDirectionVS.x * num4 - num6 * obj2.lightDirectionVS.y) * uv.y
					});
					num9 = near;
				}
				if (obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + num5 * uv2.x + (obj2.lightDirectionVS.x * num4 - num6 * obj2.lightDirectionVS.y) * uv2.y >= num9)
				{
					ExpandY(new global::Unity.Mathematics.float3
					{
						x = obj2.lightPositionVS.x + obj2.lightDirectionVS.x * obj2.coneHeight + num6 * uv2.x + (num5 * obj2.lightDirectionVS.y - num4 * obj2.lightDirectionVS.z) * uv2.y,
						y = obj2.lightPositionVS.y + obj2.lightDirectionVS.y * obj2.coneHeight + num4 * uv2.x + (num6 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num5) * uv2.y,
						z = obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + num5 * uv2.x + (obj2.lightDirectionVS.x * num4 - num6 * obj2.lightDirectionVS.y) * uv2.y
					});
				}
				float num10;
				float num11;
				float num12;
				if (global::System.Math.Abs(global::System.Math.Abs(obj2.lightDirectionVS.y) + -1f) < 1E-06f)
				{
					num10 = 1f;
					num11 = 0f;
					num12 = 0f;
				}
				else
				{
					float num13 = (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z) * (1f / (float)global::System.Math.Sqrt((obj2.lightDirectionVS.x - obj2.lightDirectionVS.y * 0f) * (obj2.lightDirectionVS.x - obj2.lightDirectionVS.y * 0f) + ((obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z) * (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z) + (obj2.lightDirectionVS.z * 0f - obj2.lightDirectionVS.x * 0f) * (obj2.lightDirectionVS.z * 0f - obj2.lightDirectionVS.x * 0f))));
					float num14 = (obj2.lightDirectionVS.x - obj2.lightDirectionVS.y * 0f) * (1f / (float)global::System.Math.Sqrt((obj2.lightDirectionVS.x - obj2.lightDirectionVS.y * 0f) * (obj2.lightDirectionVS.x - obj2.lightDirectionVS.y * 0f) + ((obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z) * (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z) + (obj2.lightDirectionVS.z * 0f - obj2.lightDirectionVS.x * 0f) * (obj2.lightDirectionVS.z * 0f - obj2.lightDirectionVS.x * 0f))));
					num12 = (obj2.lightDirectionVS.z * 0f - obj2.lightDirectionVS.x * 0f) * (1f / (float)global::System.Math.Sqrt((obj2.lightDirectionVS.x - obj2.lightDirectionVS.y * 0f) * (obj2.lightDirectionVS.x - obj2.lightDirectionVS.y * 0f) + ((obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z) * (obj2.lightDirectionVS.y * 0f - obj2.lightDirectionVS.z) + (obj2.lightDirectionVS.z * 0f - obj2.lightDirectionVS.x * 0f) * (obj2.lightDirectionVS.z * 0f - obj2.lightDirectionVS.x * 0f))));
					num11 = num14;
					num10 = num13;
				}
				GetProjectedCircleHorizon(new global::Unity.Mathematics.float2
				{
					x = obj2.lightPositionVS.x + obj2.lightDirectionVS.x * obj2.coneHeight,
					y = obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight
				}, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight), new global::Unity.Mathematics.float2
				{
					x = num10,
					y = num11
				}, new global::Unity.Mathematics.float2
				{
					x = num11 * obj2.lightDirectionVS.y - num12 * obj2.lightDirectionVS.z,
					y = obj2.lightDirectionVS.x * num12 - num10 * obj2.lightDirectionVS.y
				}, out var uv3, out var uv4);
				float num15 = near;
				if (obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + num11 * uv3.x + (obj2.lightDirectionVS.x * num12 - num10 * obj2.lightDirectionVS.y) * uv3.y >= num15)
				{
					ExpandY(new global::Unity.Mathematics.float3
					{
						x = obj2.lightPositionVS.x + obj2.lightDirectionVS.x * obj2.coneHeight + num10 * uv3.x + (num11 * obj2.lightDirectionVS.y - num12 * obj2.lightDirectionVS.z) * uv3.y,
						y = obj2.lightPositionVS.y + obj2.lightDirectionVS.y * obj2.coneHeight + num12 * uv3.x + (num10 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num11) * uv3.y,
						z = obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + num11 * uv3.x + (obj2.lightDirectionVS.x * num12 - num10 * obj2.lightDirectionVS.y) * uv3.y
					});
					num15 = near;
				}
				if (obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + num11 * uv4.x + (obj2.lightDirectionVS.x * num12 - num10 * obj2.lightDirectionVS.y) * uv4.y >= num15)
				{
					ExpandY(new global::Unity.Mathematics.float3
					{
						x = obj2.lightPositionVS.x + obj2.lightDirectionVS.x * obj2.coneHeight + num10 * uv4.x + (num11 * obj2.lightDirectionVS.y - num12 * obj2.lightDirectionVS.z) * uv4.y,
						y = obj2.lightPositionVS.y + obj2.lightDirectionVS.y * obj2.coneHeight + num12 * uv4.x + (num10 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num11) * uv4.y,
						z = obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + num11 * uv4.x + (obj2.lightDirectionVS.x * num12 - num10 * obj2.lightDirectionVS.y) * uv4.y
					});
					num15 = near;
				}
				if (GetCircleClipPoints(new global::Unity.Mathematics.float3
				{
					x = obj2.lightPositionVS.x + obj2.lightDirectionVS.x * obj2.coneHeight,
					y = obj2.lightPositionVS.y + obj2.lightDirectionVS.y * obj2.coneHeight,
					z = obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight
				}, obj2.lightDirectionVS, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight), num15, out var p5, out var p6))
				{
					ExpandY(p5);
					ExpandY(p6);
				}
				float num16 = square(obj2.lightDirectionVS.z);
				float num17 = near;
				int num18 = ((num17 >= (((uint)(global::System.BitConverter.SingleToInt32Bits(obj2.lightPositionVS.z) & 0x7FFFFFFF) <= 2139095040u && !(obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight - (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) * (float)global::System.Math.Sqrt(1f - num16) < obj2.lightPositionVS.z)) ? obj2.lightPositionVS.z : (obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight - (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) * (float)global::System.Math.Sqrt(1f - num16)))) ? (((num17 <= (((uint)(global::System.BitConverter.SingleToInt32Bits(obj2.lightPositionVS.z) & 0x7FFFFFFF) <= 2139095040u && !(obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) * (float)global::System.Math.Sqrt(1f - num16) > obj2.lightPositionVS.z)) ? obj2.lightPositionVS.z : (obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight + (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) * (float)global::System.Math.Sqrt(1f - num16)))) ? 1 : 0) & 1) : 0);
				float num19;
				float num20;
				float num21;
				if (obj2.lightDirectionVS.x * obj2.lightPositionVS.y - obj2.lightDirectionVS.y * obj2.lightPositionVS.x + (obj2.lightDirectionVS.z * obj2.lightPositionVS.x - obj2.lightPositionVS.z * obj2.lightDirectionVS.x + (obj2.lightPositionVS.z * obj2.lightDirectionVS.y - obj2.lightDirectionVS.z * obj2.lightPositionVS.y)) == 0f)
				{
					num19 = 0f;
					num20 = 0f;
					num21 = 1f;
				}
				else
				{
					float num22 = (obj2.lightDirectionVS.z * obj2.lightPositionVS.x - obj2.lightPositionVS.z * obj2.lightDirectionVS.x) * (1f / (float)global::System.Math.Sqrt((obj2.lightDirectionVS.x * obj2.lightPositionVS.y - obj2.lightDirectionVS.y * obj2.lightPositionVS.x) * (obj2.lightDirectionVS.x * obj2.lightPositionVS.y - obj2.lightDirectionVS.y * obj2.lightPositionVS.x) + ((obj2.lightDirectionVS.z * obj2.lightPositionVS.x - obj2.lightPositionVS.z * obj2.lightDirectionVS.x) * (obj2.lightDirectionVS.z * obj2.lightPositionVS.x - obj2.lightPositionVS.z * obj2.lightDirectionVS.x) + (obj2.lightPositionVS.z * obj2.lightDirectionVS.y - obj2.lightDirectionVS.z * obj2.lightPositionVS.y) * (obj2.lightPositionVS.z * obj2.lightDirectionVS.y - obj2.lightDirectionVS.z * obj2.lightPositionVS.y))));
					float num23 = (obj2.lightDirectionVS.x * obj2.lightPositionVS.y - obj2.lightDirectionVS.y * obj2.lightPositionVS.x) * (1f / (float)global::System.Math.Sqrt((obj2.lightDirectionVS.x * obj2.lightPositionVS.y - obj2.lightDirectionVS.y * obj2.lightPositionVS.x) * (obj2.lightDirectionVS.x * obj2.lightPositionVS.y - obj2.lightDirectionVS.y * obj2.lightPositionVS.x) + ((obj2.lightDirectionVS.z * obj2.lightPositionVS.x - obj2.lightPositionVS.z * obj2.lightDirectionVS.x) * (obj2.lightDirectionVS.z * obj2.lightPositionVS.x - obj2.lightPositionVS.z * obj2.lightDirectionVS.x) + (obj2.lightPositionVS.z * obj2.lightDirectionVS.y - obj2.lightDirectionVS.z * obj2.lightPositionVS.y) * (obj2.lightPositionVS.z * obj2.lightDirectionVS.y - obj2.lightDirectionVS.z * obj2.lightPositionVS.y))));
					num21 = (obj2.lightPositionVS.z * obj2.lightDirectionVS.y - obj2.lightDirectionVS.z * obj2.lightPositionVS.y) * (1f / (float)global::System.Math.Sqrt((obj2.lightDirectionVS.x * obj2.lightPositionVS.y - obj2.lightDirectionVS.y * obj2.lightPositionVS.x) * (obj2.lightDirectionVS.x * obj2.lightPositionVS.y - obj2.lightDirectionVS.y * obj2.lightPositionVS.x) + ((obj2.lightDirectionVS.z * obj2.lightPositionVS.x - obj2.lightPositionVS.z * obj2.lightDirectionVS.x) * (obj2.lightDirectionVS.z * obj2.lightPositionVS.x - obj2.lightPositionVS.z * obj2.lightDirectionVS.x) + (obj2.lightPositionVS.z * obj2.lightDirectionVS.y - obj2.lightDirectionVS.z * obj2.lightPositionVS.y) * (obj2.lightPositionVS.z * obj2.lightDirectionVS.y - obj2.lightDirectionVS.z * obj2.lightPositionVS.y))));
					num20 = num23;
					num19 = num22;
				}
				float num26;
				float num27;
				float num28;
				float coneHeight;
				float cosHalfAngle;
				global::Unity.Mathematics.float3 axis;
				global::Unity.Mathematics.float3 vertex;
				if (num18 == 0)
				{
					global::Unity.Mathematics.float3 float5 = obj2.lightPositionVS;
					global::Unity.Mathematics.float3 float6 = obj2.lightDirectionVS;
					float num24 = obj2.cosHalfAngle;
					float num25 = obj2.coneHeight;
					float x = obj2.lightPositionVS.x;
					float y = obj2.lightPositionVS.y;
					float z = obj2.lightPositionVS.z;
					obj3 = new _003C_003Ec__DisplayClass19_0
					{
						light = light2,
						lightPositionVS = obj2.lightPositionVS,
						lightDirectionVS = obj2.lightDirectionVS,
						cosHalfAngle = obj2.cosHalfAngle,
						coneHeight = obj2.coneHeight
					};
					num26 = z;
					num27 = y;
					num28 = x;
					coneHeight = num25;
					cosHalfAngle = num24;
					axis = float6;
					vertex = float5;
				}
				else
				{
					global::Unity.Mathematics.float2 float7 = FindNearConicTangentTheta(default, new global::Unity.Mathematics.float2
					{
						x = obj2.lightDirectionVS.y,
						y = obj2.lightDirectionVS.z
					}, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) / obj2.coneHeight, new global::Unity.Mathematics.float2
					{
						x = num19,
						y = num20
					}, new global::Unity.Mathematics.float2
					{
						x = num21 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num20,
						y = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
					});
					global::Unity.Mathematics.float3 float8 = EvaluateNearConic(near, obj2.lightPositionVS, obj2.lightDirectionVS, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) / obj2.coneHeight, new global::Unity.Mathematics.float3
					{
						x = num21,
						y = num19,
						z = num20
					}, new global::Unity.Mathematics.float3
					{
						x = num20 * obj2.lightDirectionVS.y - num19 * obj2.lightDirectionVS.z,
						y = num21 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num20,
						z = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
					}, float7.x);
					global::Unity.Mathematics.float3 float9 = EvaluateNearConic(near, obj2.lightPositionVS, obj2.lightDirectionVS, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) / obj2.coneHeight, new global::Unity.Mathematics.float3
					{
						x = num21,
						y = num19,
						z = num20
					}, new global::Unity.Mathematics.float3
					{
						x = num20 * obj2.lightDirectionVS.y - num19 * obj2.lightDirectionVS.z,
						y = num21 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num20,
						z = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
					}, float7.y);
					obj3 = new _003C_003Ec__DisplayClass19_0
					{
						light = light2,
						lightPositionVS = obj2.lightPositionVS,
						lightDirectionVS = obj2.lightDirectionVS,
						cosHalfAngle = obj2.cosHalfAngle,
						coneHeight = obj2.coneHeight
					};
					if (_003CTileLight_003Eg__ConicPointIsValid_007C19_1(float8, ref obj3))
					{
						ExpandY(float8);
					}
					if (_003CTileLight_003Eg__ConicPointIsValid_007C19_1(float9, ref obj3))
					{
						ExpandY(float9);
					}
					global::Unity.Mathematics.float2 float10 = FindNearConicTangentTheta(default, new global::Unity.Mathematics.float2
					{
						x = obj3.lightDirectionVS.x,
						y = obj3.lightDirectionVS.z
					}, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) / obj2.coneHeight, new global::Unity.Mathematics.float2
					{
						x = num21,
						y = num20
					}, new global::Unity.Mathematics.float2
					{
						x = num20 * obj2.lightDirectionVS.y - num19 * obj2.lightDirectionVS.z,
						y = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
					});
					global::Unity.Mathematics.float3 float11 = EvaluateNearConic(near, obj3.lightPositionVS, obj3.lightDirectionVS, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) / obj2.coneHeight, new global::Unity.Mathematics.float3
					{
						x = num21,
						y = num19,
						z = num20
					}, new global::Unity.Mathematics.float3
					{
						x = num20 * obj2.lightDirectionVS.y - num19 * obj2.lightDirectionVS.z,
						y = num21 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num20,
						z = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
					}, float10.x);
					global::Unity.Mathematics.float3 float12 = EvaluateNearConic(near, obj3.lightPositionVS, obj3.lightDirectionVS, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) / obj2.coneHeight, new global::Unity.Mathematics.float3
					{
						x = num21,
						y = num19,
						z = num20
					}, new global::Unity.Mathematics.float3
					{
						x = num20 * obj2.lightDirectionVS.y - num19 * obj2.lightDirectionVS.z,
						y = num21 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num20,
						z = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
					}, float10.y);
					if (_003CTileLight_003Eg__ConicPointIsValid_007C19_1(float11, ref obj3))
					{
						ExpandY(float11);
					}
					if (!_003CTileLight_003Eg__ConicPointIsValid_007C19_1(float12, ref obj3))
					{
						global::Unity.Mathematics.float3 float13 = obj3.lightPositionVS;
						global::Unity.Mathematics.float3 float14 = obj3.lightDirectionVS;
						float num29 = obj3.cosHalfAngle;
						float num30 = obj3.coneHeight;
						float x2 = obj3.lightPositionVS.x;
						float y2 = obj3.lightPositionVS.y;
						num26 = obj3.lightPositionVS.z;
						num27 = y2;
						num28 = x2;
						coneHeight = num30;
						cosHalfAngle = num29;
						axis = float14;
						vertex = float13;
					}
					else
					{
						ExpandY(float12);
						global::Unity.Mathematics.float3 float15 = obj3.lightPositionVS;
						global::Unity.Mathematics.float3 float16 = obj3.lightDirectionVS;
						float num31 = obj3.cosHalfAngle;
						float num32 = obj3.coneHeight;
						float x3 = obj3.lightPositionVS.x;
						float y3 = obj3.lightPositionVS.y;
						num26 = obj3.lightPositionVS.z;
						num27 = y3;
						num28 = x3;
						coneHeight = num32;
						cosHalfAngle = num31;
						axis = float16;
						vertex = float15;
					}
				}
				GetConeSideTangentPoints(vertex, axis, cosHalfAngle, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight), coneHeight, range, new global::Unity.Mathematics.float3
				{
					x = num21,
					y = num19,
					z = num20
				}, new global::Unity.Mathematics.float3
				{
					x = num20 * obj2.lightDirectionVS.y - num19 * obj2.lightDirectionVS.z,
					y = num21 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num20,
					z = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
				}, out var l, out var l2);
				int viewIndex3 = m_ViewIndex;
				global::Unity.Mathematics.float2 float17 = viewPlaneHalfSizes[viewIndex3];
				if ((num28 * -0f - num27 + float17.y * num26) / (l.x * 0f + l.y - float17.y * l.z) >= 0f && (num28 * -0f - num27 + float17.y * num26) / (l.x * 0f + l.y - float17.y * l.z) <= 1f)
				{
					float num33 = near;
					if (num26 + l.z * ((num28 * -0f - num27 + float17.y * num26) / (l.x * 0f + l.y - float17.y * l.z)) >= num33)
					{
						ExpandY(new global::Unity.Mathematics.float3
						{
							x = num28 + l.x * ((num28 * -0f - num27 + float17.y * num26) / (l.x * 0f + l.y - float17.y * l.z)),
							y = num27 + l.y * ((num28 * -0f - num27 + float17.y * num26) / (l.x * 0f + l.y - float17.y * l.z)),
							z = num26 + l.z * ((num28 * -0f - num27 + float17.y * num26) / (l.x * 0f + l.y - float17.y * l.z))
						});
					}
				}
				int viewIndex4 = m_ViewIndex;
				global::Unity.Mathematics.float2 float18 = viewPlaneHalfSizes[viewIndex4];
				if ((num28 * -0f - num27 - float18.y * num26) / (l.x * 0f + l.y + l.z * float18.y) >= 0f && (num28 * -0f - num27 - float18.y * num26) / (l.x * 0f + l.y + l.z * float18.y) <= 1f)
				{
					float num34 = near;
					if (num26 + l.z * ((num28 * -0f - num27 - float18.y * num26) / (l.x * 0f + l.y + l.z * float18.y)) >= num34)
					{
						ExpandY(new global::Unity.Mathematics.float3
						{
							x = num28 + l.x * ((num28 * -0f - num27 - float18.y * num26) / (l.x * 0f + l.y + l.z * float18.y)),
							y = num27 + l.y * ((num28 * -0f - num27 - float18.y * num26) / (l.x * 0f + l.y + l.z * float18.y)),
							z = num26 + l.z * ((num28 * -0f - num27 - float18.y * num26) / (l.x * 0f + l.y + l.z * float18.y))
						});
					}
				}
				short num35 = (short)(ushort)tileCount.y;
				m_TileYRange.Clamp(0, (short)((ushort)num35 + (ushort)ushort.MaxValue));
				short start = m_TileYRange.start;
				if (start < m_TileYRange.end)
				{
					int num36 = start + 1;
					while (true)
					{
						int viewIndex5 = m_ViewIndex;
						global::Unity.Mathematics.float2 float19 = viewPlaneHalfSizes[viewIndex5];
						int viewIndex6 = m_ViewIndex;
						global::Unity.Mathematics.float2 float20 = viewPlaneHalfSizes[viewIndex6];
						float y4 = tileScaleInv.y;
						InclusiveRange b;
						float num38;
						if ((obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + obj3.lightPositionVS.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y)) / (l.x * 0f + l.y - l.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y)) >= 0f)
						{
							if (!((obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + obj3.lightPositionVS.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y)) / (l.x * 0f + l.y - l.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y)) <= 1f))
							{
								float num37 = obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + obj3.lightPositionVS.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y);
								b = new InclusiveRange
								{
									start = short.MaxValue,
									end = short.MinValue
								};
								num38 = num37;
							}
							else
							{
								float num39 = near;
								if (!(obj3.lightPositionVS.z + l.z * ((obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + obj3.lightPositionVS.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y)) / (l.x * 0f + l.y - l.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y))) >= num39))
								{
									float num40 = obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + obj3.lightPositionVS.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y);
									b = new InclusiveRange
									{
										start = short.MaxValue,
										end = short.MinValue
									};
									num38 = num40;
								}
								else
								{
									global::Unity.Mathematics.float2 float21 = ViewToTileSpace(new global::Unity.Mathematics.float3
									{
										x = obj3.lightPositionVS.x + l.x * ((obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + obj3.lightPositionVS.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y)) / (l.x * 0f + l.y - l.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y))),
										y = obj3.lightPositionVS.y + l.y * ((obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + obj3.lightPositionVS.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y)) / (l.x * 0f + l.y - l.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y))),
										z = obj3.lightPositionVS.z + l.z * ((obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + obj3.lightPositionVS.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y)) / (l.x * 0f + l.y - l.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y)))
									});
									int x4 = tileCount.x;
									b = new InclusiveRange
									{
										start = short.MaxValue,
										end = short.MinValue
									};
									int num41;
									if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float21.x) & 0x7FFFFFFF) <= 2139095040u && !(float21.x > (float)(x4 + -1))) ? float21.x : ((float)(x4 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float21.x) & 0x7FFFFFFF) <= 2139095040u && !(float21.x > (float)(x4 + -1))) ? float21.x : ((float)(x4 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float21.x) & 0x7FFFFFFF) <= 2139095040u && !(float21.x > (float)(x4 + -1))) ? float21.x : ((float)(x4 + -1)))) : 0.0) == double.PositiveInfinity)
									{
										num41 = 0;
									}
									else
									{
										double num42 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float21.x) & 0x7FFFFFFF) <= 2139095040u && !(float21.x > (float)(x4 + -1))) ? float21.x : ((float)(x4 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float21.x) & 0x7FFFFFFF) <= 2139095040u && !(float21.x > (float)(x4 + -1))) ? float21.x : ((float)(x4 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float21.x) & 0x7FFFFFFF) <= 2139095040u && !(float21.x > (float)(x4 + -1))) ? float21.x : ((float)(x4 + -1)))) : 0.0);
										num41 = ((num42 == num42) ? ((!(num42 < 2147483648.0)) ? int.MaxValue : ((num42 > -2147483648.0) ? ((int)num42) : int.MinValue)) : 0);
									}
									b.Expand((short)(ushort)(num41 & 0xFFFF));
									num38 = obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * obj3.lightPositionVS.z;
								}
							}
						}
						else
						{
							float num43 = obj3.lightPositionVS.x * -0f - obj3.lightPositionVS.y + obj3.lightPositionVS.z * ((float19.y + float20.y) * (y4 * (float)num36) - float19.y);
							b = new InclusiveRange
							{
								start = short.MaxValue,
								end = short.MinValue
							};
							num38 = num43;
						}
						if (num38 / (l2.x * 0f + l2.y - ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * l2.z) >= 0f && num38 / (l2.x * 0f + l2.y - ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * l2.z) <= 1f)
						{
							float num44 = near;
							if (obj3.lightPositionVS.z + l2.z * (num38 / (l2.x * 0f + l2.y - ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * l2.z)) >= num44)
							{
								global::Unity.Mathematics.float2 float22 = ViewToTileSpace(new global::Unity.Mathematics.float3
								{
									x = obj3.lightPositionVS.x + l2.x * (num38 / (l2.x * 0f + l2.y - ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * l2.z)),
									y = obj3.lightPositionVS.y + l2.y * (num38 / (l2.x * 0f + l2.y - ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * l2.z)),
									z = obj3.lightPositionVS.z + l2.z * (num38 / (l2.x * 0f + l2.y - ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * l2.z))
								});
								int x5 = tileCount.x;
								int num45;
								if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float22.x) & 0x7FFFFFFF) <= 2139095040u && !(float22.x > (float)(x5 + -1))) ? float22.x : ((float)(x5 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float22.x) & 0x7FFFFFFF) <= 2139095040u && !(float22.x > (float)(x5 + -1))) ? float22.x : ((float)(x5 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float22.x) & 0x7FFFFFFF) <= 2139095040u && !(float22.x > (float)(x5 + -1))) ? float22.x : ((float)(x5 + -1)))) : 0.0) == double.PositiveInfinity)
								{
									num45 = 0;
								}
								else
								{
									double num46 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float22.x) & 0x7FFFFFFF) <= 2139095040u && !(float22.x > (float)(x5 + -1))) ? float22.x : ((float)(x5 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float22.x) & 0x7FFFFFFF) <= 2139095040u && !(float22.x > (float)(x5 + -1))) ? float22.x : ((float)(x5 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float22.x) & 0x7FFFFFFF) <= 2139095040u && !(float22.x > (float)(x5 + -1))) ? float22.x : ((float)(x5 + -1)))) : 0.0);
									num45 = ((num46 == num46) ? ((!(num46 < 2147483648.0)) ? int.MaxValue : ((num46 > -2147483648.0) ? ((int)num46) : int.MinValue)) : 0);
								}
								b.Expand((short)(ushort)(num45 & 0xFFFF));
							}
						}
						if (IntersectCircleYPlane((float19.y + float20.y) * (y4 * (float)num36) - float19.y, new global::Unity.Mathematics.float3
						{
							x = obj2.lightPositionVS.x + obj2.lightDirectionVS.x * obj2.coneHeight,
							y = obj2.lightPositionVS.y + obj2.lightDirectionVS.y * obj2.coneHeight,
							z = obj2.lightPositionVS.z + obj2.lightDirectionVS.z * obj2.coneHeight
						}, obj3.lightDirectionVS, new global::Unity.Mathematics.float3
						{
							x = num6,
							y = num4,
							z = num5
						}, new global::Unity.Mathematics.float3
						{
							x = num5 * obj2.lightDirectionVS.y - num4 * obj2.lightDirectionVS.z,
							y = num6 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num5,
							z = obj2.lightDirectionVS.x * num4 - num6 * obj2.lightDirectionVS.y
						}, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight), out var p7, out var p8))
						{
							float num47 = near;
							if (p7.z >= num47)
							{
								global::Unity.Mathematics.float2 float23 = ViewToTileSpace(p7);
								int x6 = tileCount.x;
								int num48;
								if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float23.x) & 0x7FFFFFFF) <= 2139095040u && !(float23.x > (float)(x6 + -1))) ? float23.x : ((float)(x6 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float23.x) & 0x7FFFFFFF) <= 2139095040u && !(float23.x > (float)(x6 + -1))) ? float23.x : ((float)(x6 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float23.x) & 0x7FFFFFFF) <= 2139095040u && !(float23.x > (float)(x6 + -1))) ? float23.x : ((float)(x6 + -1)))) : 0.0) == double.PositiveInfinity)
								{
									num48 = 0;
								}
								else
								{
									double num49 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float23.x) & 0x7FFFFFFF) <= 2139095040u && !(float23.x > (float)(x6 + -1))) ? float23.x : ((float)(x6 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float23.x) & 0x7FFFFFFF) <= 2139095040u && !(float23.x > (float)(x6 + -1))) ? float23.x : ((float)(x6 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float23.x) & 0x7FFFFFFF) <= 2139095040u && !(float23.x > (float)(x6 + -1))) ? float23.x : ((float)(x6 + -1)))) : 0.0);
									num48 = ((num49 == num49) ? ((!(num49 < 2147483648.0)) ? int.MaxValue : ((num49 > -2147483648.0) ? ((int)num49) : int.MinValue)) : 0);
								}
								b.Expand((short)(ushort)(num48 & 0xFFFF));
								num47 = near;
							}
							if (p8.z >= num47)
							{
								global::Unity.Mathematics.float2 float24 = ViewToTileSpace(p8);
								int x7 = tileCount.x;
								int num50;
								if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float24.x) & 0x7FFFFFFF) <= 2139095040u && !(float24.x > (float)(x7 + -1))) ? float24.x : ((float)(x7 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float24.x) & 0x7FFFFFFF) <= 2139095040u && !(float24.x > (float)(x7 + -1))) ? float24.x : ((float)(x7 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float24.x) & 0x7FFFFFFF) <= 2139095040u && !(float24.x > (float)(x7 + -1))) ? float24.x : ((float)(x7 + -1)))) : 0.0) == double.PositiveInfinity)
								{
									num50 = 0;
								}
								else
								{
									double num51 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float24.x) & 0x7FFFFFFF) <= 2139095040u && !(float24.x > (float)(x7 + -1))) ? float24.x : ((float)(x7 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float24.x) & 0x7FFFFFFF) <= 2139095040u && !(float24.x > (float)(x7 + -1))) ? float24.x : ((float)(x7 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float24.x) & 0x7FFFFFFF) <= 2139095040u && !(float24.x > (float)(x7 + -1))) ? float24.x : ((float)(x7 + -1)))) : 0.0);
									num50 = ((num51 == num51) ? ((!(num51 < 2147483648.0)) ? int.MaxValue : ((num51 > -2147483648.0) ? ((int)num51) : int.MinValue)) : 0);
								}
								b.Expand((short)(ushort)(num50 & 0xFFFF));
							}
						}
						if (num18 != 0)
						{
							float num52 = near;
							global::Unity.Mathematics.float2 float25 = FindNearConicYTheta(num52, obj3.lightPositionVS, obj3.lightDirectionVS, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) / obj3.coneHeight, new global::Unity.Mathematics.float3
							{
								x = num21,
								y = num19,
								z = num20
							}, new global::Unity.Mathematics.float3
							{
								x = num20 * obj2.lightDirectionVS.y - num19 * obj2.lightDirectionVS.z,
								y = num21 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num20,
								z = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
							}, ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * num52);
							global::Unity.Mathematics.float3 float26 = EvaluateNearConic(near, obj3.lightPositionVS, obj3.lightDirectionVS, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) / obj3.coneHeight, new global::Unity.Mathematics.float3
							{
								x = num21,
								y = num19,
								z = num20
							}, new global::Unity.Mathematics.float3
							{
								x = num20 * obj2.lightDirectionVS.y - num19 * obj2.lightDirectionVS.z,
								y = num21 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num20,
								z = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
							}, float25.x);
							float z2 = near;
							global::Unity.Mathematics.float3 float27 = EvaluateNearConic(z2, obj3.lightPositionVS, obj3.lightDirectionVS, (float)global::System.Math.Sqrt(range * range - obj2.coneHeight * obj2.coneHeight) / obj3.coneHeight, new global::Unity.Mathematics.float3
							{
								x = num21,
								y = num19,
								z = num20
							}, new global::Unity.Mathematics.float3
							{
								x = num20 * obj2.lightDirectionVS.y - num19 * obj2.lightDirectionVS.z,
								y = num21 * obj2.lightDirectionVS.z - obj2.lightDirectionVS.x * num20,
								z = obj2.lightDirectionVS.x * num19 - num21 * obj2.lightDirectionVS.y
							}, float25.y);
							float z3 = near;
							if (_003CTileLight_003Eg__ConicPointIsValid_007C19_1(new global::Unity.Mathematics.float3
							{
								x = float26.x,
								y = ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * num52,
								z = z2
							}, ref obj3))
							{
								global::Unity.Mathematics.float2 float28 = ViewToTileSpace(new global::Unity.Mathematics.float3
								{
									x = float26.x,
									y = ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * num52,
									z = z2
								});
								int x8 = tileCount.x;
								int num53;
								if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float28.x) & 0x7FFFFFFF) <= 2139095040u && !(float28.x > (float)(x8 + -1))) ? float28.x : ((float)(x8 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float28.x) & 0x7FFFFFFF) <= 2139095040u && !(float28.x > (float)(x8 + -1))) ? float28.x : ((float)(x8 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float28.x) & 0x7FFFFFFF) <= 2139095040u && !(float28.x > (float)(x8 + -1))) ? float28.x : ((float)(x8 + -1)))) : 0.0) == double.PositiveInfinity)
								{
									num53 = 0;
								}
								else
								{
									double num54 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float28.x) & 0x7FFFFFFF) <= 2139095040u && !(float28.x > (float)(x8 + -1))) ? float28.x : ((float)(x8 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float28.x) & 0x7FFFFFFF) <= 2139095040u && !(float28.x > (float)(x8 + -1))) ? float28.x : ((float)(x8 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float28.x) & 0x7FFFFFFF) <= 2139095040u && !(float28.x > (float)(x8 + -1))) ? float28.x : ((float)(x8 + -1)))) : 0.0);
									num53 = ((num54 == num54) ? ((!(num54 < 2147483648.0)) ? int.MaxValue : ((num54 > -2147483648.0) ? ((int)num54) : int.MinValue)) : 0);
								}
								b.Expand((short)(ushort)(num53 & 0xFFFF));
							}
							if (_003CTileLight_003Eg__ConicPointIsValid_007C19_1(new global::Unity.Mathematics.float3
							{
								x = float27.x,
								y = ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * num52,
								z = z3
							}, ref obj3))
							{
								global::Unity.Mathematics.float2 float29 = ViewToTileSpace(new global::Unity.Mathematics.float3
								{
									x = float27.x,
									y = ((float19.y + float20.y) * (y4 * (float)num36) - float19.y) * num52,
									z = z3
								});
								int x9 = tileCount.x;
								int num55;
								if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float29.x) & 0x7FFFFFFF) <= 2139095040u && !(float29.x > (float)(x9 + -1))) ? float29.x : ((float)(x9 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float29.x) & 0x7FFFFFFF) <= 2139095040u && !(float29.x > (float)(x9 + -1))) ? float29.x : ((float)(x9 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float29.x) & 0x7FFFFFFF) <= 2139095040u && !(float29.x > (float)(x9 + -1))) ? float29.x : ((float)(x9 + -1)))) : 0.0) == double.PositiveInfinity)
								{
									num55 = 0;
								}
								else
								{
									double num56 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float29.x) & 0x7FFFFFFF) <= 2139095040u && !(float29.x > (float)(x9 + -1))) ? float29.x : ((float)(x9 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float29.x) & 0x7FFFFFFF) <= 2139095040u && !(float29.x > (float)(x9 + -1))) ? float29.x : ((float)(x9 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float29.x) & 0x7FFFFFFF) <= 2139095040u && !(float29.x > (float)(x9 + -1))) ? float29.x : ((float)(x9 + -1)))) : 0.0);
									num55 = ((num56 == num56) ? ((!(num56 < 2147483648.0)) ? int.MaxValue : ((num56 > -2147483648.0) ? ((int)num56) : int.MinValue)) : 0);
								}
								b.Expand((short)(ushort)(num55 & 0xFFFF));
							}
						}
						int offset = m_Offset;
						long num57 = (num36 + offset + 1) & 0x3FFFFFFFFFFFFFFFL;
						InclusiveRange inclusiveRange = InclusiveRange.Merge(*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num57 * (uint)sizeof(InclusiveRange)), b);
						*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num57 * (uint)sizeof(InclusiveRange)) = inclusiveRange;
						InclusiveRange inclusiveRange2 = InclusiveRange.Merge(*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + ((num36 + offset) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)), b);
						*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + ((num36 + offset) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = inclusiveRange2;
						if (num36 >= m_TileYRange.end)
						{
							break;
						}
						num36++;
					}
				}
			}
			short num58 = (short)(ushort)tileCount.y;
			m_TileYRange.Clamp(0, (short)((ushort)num58 + (ushort)ushort.MaxValue));
			short start2 = m_TileYRange.start;
			if (start2 < m_TileYRange.end)
			{
				int num59 = start2 + 1;
				while (true)
				{
					int viewIndex7 = m_ViewIndex;
					global::Unity.Mathematics.float2 float30 = viewPlaneHalfSizes[viewIndex7];
					int viewIndex8 = m_ViewIndex;
					global::Unity.Mathematics.float2 float31 = viewPlaneHalfSizes[viewIndex8];
					float y5 = tileScaleInv.y;
					GetSphereYPlaneHorizon(near: near, center: obj3.lightPositionVS, sphereRadius: range, clipRadius: (float)global::System.Math.Sqrt(num - num3), y: (float30.y + float31.y) * (y5 * (float)num59) - float30.y, left: out var left, right: out var right);
					InclusiveRange b2;
					if (!_003CTileLight_003Eg__SpherePointIsValid_007C19_0(left, ref obj3))
					{
						b2 = new InclusiveRange
						{
							start = short.MaxValue,
							end = short.MinValue
						};
					}
					else
					{
						global::Unity.Mathematics.float2 float32 = ViewToTileSpace(left);
						int x10 = tileCount.x;
						b2 = new InclusiveRange
						{
							start = short.MaxValue,
							end = short.MinValue
						};
						int num60;
						if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float32.x) & 0x7FFFFFFF) <= 2139095040u && !(float32.x > (float)(x10 + -1))) ? float32.x : ((float)(x10 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float32.x) & 0x7FFFFFFF) <= 2139095040u && !(float32.x > (float)(x10 + -1))) ? float32.x : ((float)(x10 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float32.x) & 0x7FFFFFFF) <= 2139095040u && !(float32.x > (float)(x10 + -1))) ? float32.x : ((float)(x10 + -1)))) : 0.0) == double.PositiveInfinity)
						{
							num60 = 0;
						}
						else
						{
							double num61 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float32.x) & 0x7FFFFFFF) <= 2139095040u && !(float32.x > (float)(x10 + -1))) ? float32.x : ((float)(x10 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float32.x) & 0x7FFFFFFF) <= 2139095040u && !(float32.x > (float)(x10 + -1))) ? float32.x : ((float)(x10 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float32.x) & 0x7FFFFFFF) <= 2139095040u && !(float32.x > (float)(x10 + -1))) ? float32.x : ((float)(x10 + -1)))) : 0.0);
							num60 = ((num61 == num61) ? ((!(num61 < 2147483648.0)) ? int.MaxValue : ((num61 > -2147483648.0) ? ((int)num61) : int.MinValue)) : 0);
						}
						b2.Expand((short)(ushort)(num60 & 0xFFFF));
					}
					if (_003CTileLight_003Eg__SpherePointIsValid_007C19_0(right, ref obj3))
					{
						global::Unity.Mathematics.float2 float33 = ViewToTileSpace(right);
						int x11 = tileCount.x;
						int num62;
						if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float33.x) & 0x7FFFFFFF) <= 2139095040u && !(float33.x > (float)(x11 + -1))) ? float33.x : ((float)(x11 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float33.x) & 0x7FFFFFFF) <= 2139095040u && !(float33.x > (float)(x11 + -1))) ? float33.x : ((float)(x11 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float33.x) & 0x7FFFFFFF) <= 2139095040u && !(float33.x > (float)(x11 + -1))) ? float33.x : ((float)(x11 + -1)))) : 0.0) == double.PositiveInfinity)
						{
							num62 = 0;
						}
						else
						{
							double num63 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float33.x) & 0x7FFFFFFF) <= 2139095040u && !(float33.x > (float)(x11 + -1))) ? float33.x : ((float)(x11 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float33.x) & 0x7FFFFFFF) <= 2139095040u && !(float33.x > (float)(x11 + -1))) ? float33.x : ((float)(x11 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float33.x) & 0x7FFFFFFF) <= 2139095040u && !(float33.x > (float)(x11 + -1))) ? float33.x : ((float)(x11 + -1)))) : 0.0);
							num62 = ((num63 == num63) ? ((!(num63 < 2147483648.0)) ? int.MaxValue : ((num63 > -2147483648.0) ? ((int)num63) : int.MinValue)) : 0);
						}
						b2.Expand((short)(ushort)(num62 & 0xFFFF));
					}
					int offset2 = m_Offset;
					long num64 = (num59 + offset2 + 1) & 0x3FFFFFFFFFFFFFFFL;
					InclusiveRange inclusiveRange3 = InclusiveRange.Merge(*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num64 * (uint)sizeof(InclusiveRange)), b2);
					*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num64 * (uint)sizeof(InclusiveRange)) = inclusiveRange3;
					InclusiveRange inclusiveRange4 = InclusiveRange.Merge(*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + ((num59 + offset2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)), b2);
					*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + ((num59 + offset2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = inclusiveRange4;
					if (num59 >= m_TileYRange.end)
					{
						break;
					}
					num59++;
				}
			}
			int offset3 = m_Offset;
			*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + (offset3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = m_TileYRange;
		}

		private unsafe void TileLightOrthographic(int lightIndex)
		{
			global::UnityEngine.Rendering.VisibleLight light = *(global::UnityEngine.Rendering.VisibleLight*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lights) + lightIndex * (uint)sizeof(global::UnityEngine.Rendering.VisibleLight));
			global::Unity.Mathematics.float4x4 float4x5 = light.localToWorldMatrix;
			int viewIndex = m_ViewIndex;
			global::Unity.Mathematics.float4x4 float4x6 = worldToViews[viewIndex];
			ExpandOrthographic(new global::Unity.Mathematics.float3
			{
				x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
				y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y,
				z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z)
			});
			int viewIndex2 = m_ViewIndex;
			global::Unity.Mathematics.float4x4 float4x7 = worldToViews[viewIndex2];
			float spotAngle = light.spotAngle;
			float range = light.range;
			float num = square(range);
			double num2 = global::ReSekai.Decompiler.NativeImports.cos(spotAngle * 0.5f * ((float)3.141592653589793 / 180f));
			float num3 = square(range * (float)num2);
			float num4 = square(1f / (range * (float)num2));
			_003C_003Ec__DisplayClass20_0 obj = new _003C_003Ec__DisplayClass20_0
			{
				light = light,
				lightPosVS = 
				{
					x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
					y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y,
					z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z)
				},
				lightDirVS = 
				{
					x = (float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) * (1f / (float)global::System.Math.Sqrt((float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) * (float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) + ((float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) * (float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) + (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f) * (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f)))),
					y = (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f) * (1f / (float)global::System.Math.Sqrt((float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) * (float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) + ((float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) * (float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) + (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f) * (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f)))),
					z = 1f / (float)global::System.Math.Sqrt((float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) * (float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f) + ((float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) * (float4x7.c0.x * float4x5.c2.x + float4x7.c1.x * float4x5.c2.y + float4x7.c2.x * float4x5.c2.z + float4x7.c3.x * 0f) + (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f) * (float4x7.c0.y * float4x5.c2.x + float4x7.c1.y * float4x5.c2.y + float4x7.c2.y * float4x5.c2.z + float4x7.c3.y * 0f))) * -(float4x5.c2.x * float4x7.c0.z + float4x5.c2.y * float4x7.c1.z + float4x5.c2.z * float4x7.c2.z + float4x7.c3.z * 0f)
				},
				cosHalfAngle = (float)num2
			};
			if (_003CTileLightOrthographic_003Eg__SpherePointIsValid_007C20_0(new global::Unity.Mathematics.float3
			{
				x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
				y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y - range,
				z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z)
			}, ref obj))
			{
				ExpandOrthographic(new global::Unity.Mathematics.float3
				{
					x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x,
					y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y - range,
					z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z)
				});
			}
			if (_003CTileLightOrthographic_003Eg__SpherePointIsValid_007C20_0(new global::Unity.Mathematics.float3
			{
				x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x + 0f,
				y = range + (float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y),
				z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z) + 0f
			}, ref obj))
			{
				ExpandOrthographic(new global::Unity.Mathematics.float3
				{
					x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x + 0f,
					y = range + (float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y),
					z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z) + 0f
				});
			}
			if (_003CTileLightOrthographic_003Eg__SpherePointIsValid_007C20_0(new global::Unity.Mathematics.float3
			{
				x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x - range,
				y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y,
				z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z)
			}, ref obj))
			{
				ExpandOrthographic(new global::Unity.Mathematics.float3
				{
					x = float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x - range,
					y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y,
					z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z)
				});
			}
			if (_003CTileLightOrthographic_003Eg__SpherePointIsValid_007C20_0(new global::Unity.Mathematics.float3
			{
				x = range + (float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x),
				y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y + 0f,
				z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z) + 0f
			}, ref obj))
			{
				ExpandOrthographic(new global::Unity.Mathematics.float3
				{
					x = range + (float4x6.c0.x * float4x5.c3.x + float4x6.c1.x * float4x5.c3.y + float4x6.c2.x * float4x5.c3.z + float4x6.c3.x),
					y = float4x6.c0.y * float4x5.c3.x + float4x6.c1.y * float4x5.c3.y + float4x6.c2.y * float4x5.c3.z + float4x6.c3.y + 0f,
					z = -(float4x5.c3.x * float4x6.c0.z + float4x5.c3.y * float4x6.c1.z + float4x5.c3.z * float4x6.c2.z + float4x6.c3.z) + 0f
				});
			}
			float num5 = square((float)global::System.Math.Sqrt(num - num3));
			global::UnityEngine.Rendering.VisibleLight light2 = obj.light;
			if (light2.lightType == global::UnityEngine.LightType.Spot)
			{
				ExpandOrthographic(new global::Unity.Mathematics.float3
				{
					x = obj.lightPosVS.x + range * (float)num2 * obj.lightDirVS.x - (float)global::System.Math.Sqrt(num - num3) * ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y))))),
					y = obj.lightPosVS.y + obj.lightDirVS.y * (range * (float)num2) - (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))) * (float)global::System.Math.Sqrt(num - num3),
					z = obj.lightPosVS.z + obj.lightDirVS.z * (range * (float)num2) - (0f - obj.lightDirVS.z * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))) * (float)global::System.Math.Sqrt(num - num3)
				});
				ExpandOrthographic(new global::Unity.Mathematics.float3
				{
					x = obj.lightPosVS.x + range * (float)num2 * obj.lightDirVS.x + (float)global::System.Math.Sqrt(num - num3) * ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y))))),
					y = obj.lightPosVS.y + obj.lightDirVS.y * (range * (float)num2) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))) * (float)global::System.Math.Sqrt(num - num3),
					z = obj.lightPosVS.z + obj.lightDirVS.z * (range * (float)num2) + (0f - obj.lightDirVS.z * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))) * (float)global::System.Math.Sqrt(num - num3)
				});
				ExpandOrthographic(new global::Unity.Mathematics.float3
				{
					x = obj.lightPosVS.x + range * (float)num2 * obj.lightDirVS.x - (float)global::System.Math.Sqrt(num - num3) * ((1f - obj.lightDirVS.x * obj.lightDirVS.x) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.x) * (0f - obj.lightDirVS.z * obj.lightDirVS.x) + ((1f - obj.lightDirVS.x * obj.lightDirVS.x) * (1f - obj.lightDirVS.x * obj.lightDirVS.x) + (0f - obj.lightDirVS.y * obj.lightDirVS.x) * (0f - obj.lightDirVS.y * obj.lightDirVS.x))))),
					y = obj.lightPosVS.y + obj.lightDirVS.y * (range * (float)num2) - (float)global::System.Math.Sqrt(num - num3) * ((0f - obj.lightDirVS.y * obj.lightDirVS.x) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.x) * (0f - obj.lightDirVS.z * obj.lightDirVS.x) + ((1f - obj.lightDirVS.x * obj.lightDirVS.x) * (1f - obj.lightDirVS.x * obj.lightDirVS.x) + (0f - obj.lightDirVS.y * obj.lightDirVS.x) * (0f - obj.lightDirVS.y * obj.lightDirVS.x))))),
					z = obj.lightPosVS.z + obj.lightDirVS.z * (range * (float)num2) - (float)global::System.Math.Sqrt(num - num3) * ((0f - obj.lightDirVS.z * obj.lightDirVS.x) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.x) * (0f - obj.lightDirVS.z * obj.lightDirVS.x) + ((1f - obj.lightDirVS.x * obj.lightDirVS.x) * (1f - obj.lightDirVS.x * obj.lightDirVS.x) + (0f - obj.lightDirVS.y * obj.lightDirVS.x) * (0f - obj.lightDirVS.y * obj.lightDirVS.x)))))
				});
				ExpandOrthographic(new global::Unity.Mathematics.float3
				{
					x = obj.lightPosVS.x + range * (float)num2 * obj.lightDirVS.x + (float)global::System.Math.Sqrt(num - num3) * ((1f - obj.lightDirVS.x * obj.lightDirVS.x) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.x) * (0f - obj.lightDirVS.z * obj.lightDirVS.x) + ((1f - obj.lightDirVS.x * obj.lightDirVS.x) * (1f - obj.lightDirVS.x * obj.lightDirVS.x) + (0f - obj.lightDirVS.y * obj.lightDirVS.x) * (0f - obj.lightDirVS.y * obj.lightDirVS.x))))),
					y = obj.lightPosVS.y + obj.lightDirVS.y * (range * (float)num2) + (float)global::System.Math.Sqrt(num - num3) * ((0f - obj.lightDirVS.y * obj.lightDirVS.x) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.x) * (0f - obj.lightDirVS.z * obj.lightDirVS.x) + ((1f - obj.lightDirVS.x * obj.lightDirVS.x) * (1f - obj.lightDirVS.x * obj.lightDirVS.x) + (0f - obj.lightDirVS.y * obj.lightDirVS.x) * (0f - obj.lightDirVS.y * obj.lightDirVS.x))))),
					z = obj.lightPosVS.z + obj.lightDirVS.z * (range * (float)num2) + (float)global::System.Math.Sqrt(num - num3) * ((0f - obj.lightDirVS.z * obj.lightDirVS.x) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.x) * (0f - obj.lightDirVS.z * obj.lightDirVS.x) + ((1f - obj.lightDirVS.x * obj.lightDirVS.x) * (1f - obj.lightDirVS.x * obj.lightDirVS.x) + (0f - obj.lightDirVS.y * obj.lightDirVS.x) * (0f - obj.lightDirVS.y * obj.lightDirVS.x)))))
				});
			}
			short num6 = (short)(ushort)tileCount.y;
			m_TileYRange.Clamp(0, (short)((ushort)num6 + (ushort)ushort.MaxValue));
			float num7;
			float num8;
			float num9;
			float num10;
			if (light2.lightType != global::UnityEngine.LightType.Spot)
			{
				num7 = 0f;
				num8 = 0f;
				num9 = 0f;
				num10 = 0f;
			}
			else
			{
				float num11 = square((float)global::System.Math.Sqrt(num5 + num4 * square(num5)));
				float num12 = 1f / (obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) + (obj.lightPosVS.y + (range * (float)num2 + 1f / (range * (float)num2) * num5) * obj.lightDirVS.y) - (float)global::System.Math.Sqrt(1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y) * (num11 - (obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) * (obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y)))) + obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) * (obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))))))) * -obj.lightDirVS.x - obj.lightPosVS.y);
				float num13 = obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) + (obj.lightPosVS.x + (range * (float)num2 + 1f / (range * (float)num2) * num5) * obj.lightDirVS.x) - (float)global::System.Math.Sqrt(1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y) * (num11 - (obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) * (obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y)))) + obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) * (obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))))))) * obj.lightDirVS.y - obj.lightPosVS.x;
				float num14 = 1f / ((float)global::System.Math.Sqrt(1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y) * (num11 - (obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) * (obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y)))) + obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) * (obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))))))) * -obj.lightDirVS.x + (obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) + (obj.lightPosVS.y + (range * (float)num2 + 1f / (range * (float)num2) * num5) * obj.lightDirVS.y)) - obj.lightPosVS.y);
				num10 = (float)global::System.Math.Sqrt(1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y) * (num11 - (obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) * (obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y)))) + obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) * (obj.lightDirVS.y * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))))))) * obj.lightDirVS.y + (obj.lightDirVS.x * (1f / (range * (float)num2) * -num5 * (1f / (obj.lightDirVS.x * obj.lightDirVS.x + obj.lightDirVS.y * obj.lightDirVS.y))) + (obj.lightPosVS.x + (range * (float)num2 + 1f / (range * (float)num2) * num5) * obj.lightDirVS.x)) - obj.lightPosVS.x;
				num9 = num14;
				num8 = num13;
				num7 = num12;
			}
			short start = m_TileYRange.start;
			if (start < m_TileYRange.end)
			{
				int num15 = start + 1;
				float y = obj.lightPosVS.y;
				float x = obj.lightPosVS.x;
				float z = obj.lightPosVS.z;
				_003C_003Ec__DisplayClass20_0 obj2 = new _003C_003Ec__DisplayClass20_0
				{
					light = light2,
					lightPosVS = obj.lightPosVS,
					lightDirVS = obj.lightDirVS,
					cosHalfAngle = obj.cosHalfAngle
				};
				float z2 = z;
				float num16 = x;
				float num17 = y;
				int num18 = num15;
				while (true)
				{
					int viewIndex3 = m_ViewIndex;
					global::Unity.Mathematics.float2 float5 = viewPlaneHalfSizes[viewIndex3];
					int viewIndex4 = m_ViewIndex;
					global::Unity.Mathematics.float2 float6 = viewPlaneHalfSizes[viewIndex4];
					float y2 = tileScaleInv.y;
					float num19 = square((float5.y + float6.y) * (y2 * (float)num18) - float5.y - num17);
					InclusiveRange range2;
					if (!_003CTileLightOrthographic_003Eg__SpherePointIsValid_007C20_0(new global::Unity.Mathematics.float3
					{
						x = num16 - (float)global::System.Math.Sqrt(num - num19),
						y = (float5.y + float6.y) * (y2 * (float)num18) - float5.y,
						z = z2
					}, ref obj2))
					{
						range2 = new InclusiveRange
						{
							start = short.MaxValue,
							end = short.MinValue
						};
					}
					else
					{
						range2 = new InclusiveRange
						{
							start = short.MaxValue,
							end = short.MinValue
						};
						ExpandRangeOrthographic(ref range2, num16 - (float)global::System.Math.Sqrt(num - num19));
					}
					if (_003CTileLightOrthographic_003Eg__SpherePointIsValid_007C20_0(new global::Unity.Mathematics.float3
					{
						x = (float)global::System.Math.Sqrt(num - num19) + num16,
						y = (float5.y + float6.y) * (y2 * (float)num18) - float5.y,
						z = z2
					}, ref obj2))
					{
						ExpandRangeOrthographic(ref range2, (float)global::System.Math.Sqrt(num - num19) + num16);
					}
					global::UnityEngine.Rendering.VisibleLight light3 = obj2.light;
					if (light3.lightType == global::UnityEngine.LightType.Spot)
					{
						if ((float5.y + float6.y) * (y2 * (float)num18) - float5.y >= obj.lightPosVS.y + obj.lightDirVS.y * (range * (float)num2) - (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))) * (float)global::System.Math.Sqrt(num - num3) && (float5.y + float6.y) * (y2 * (float)num18) - float5.y <= obj.lightPosVS.y + obj.lightDirVS.y * (range * (float)num2) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))) * (float)global::System.Math.Sqrt(num - num3))
						{
							float num20 = square(((float5.y + float6.y) * (y2 * (float)num18) - float5.y - (obj.lightPosVS.y + obj.lightDirVS.y * (range * (float)num2))) / ((1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y))))));
							ExpandRangeOrthographic(ref range2, obj.lightPosVS.x + range * (float)num2 * obj.lightDirVS.x + (0f - obj.lightDirVS.x * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))) * (((float5.y + float6.y) * (y2 * (float)num18) - float5.y - (obj.lightPosVS.y + obj.lightDirVS.y * (range * (float)num2))) / ((1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))))) - -obj2.lightDirVS.z / (float)global::System.Math.Sqrt(obj2.lightDirVS.x * obj2.lightDirVS.x + (obj2.lightDirVS.z * obj2.lightDirVS.z + 0f)) * (float)global::System.Math.Sqrt(num5 - num20));
							ExpandRangeOrthographic(ref range2, obj.lightPosVS.x + range * (float)num2 * obj.lightDirVS.x + (0f - obj.lightDirVS.x * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))) * (((float5.y + float6.y) * (y2 * (float)num18) - float5.y - (obj.lightPosVS.y + obj.lightDirVS.y * (range * (float)num2))) / ((1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f / (float)global::System.Math.Sqrt((0f - obj.lightDirVS.z * obj.lightDirVS.y) * (0f - obj.lightDirVS.z * obj.lightDirVS.y) + ((0f - obj.lightDirVS.x * obj.lightDirVS.y) * (0f - obj.lightDirVS.x * obj.lightDirVS.y) + (1f - obj.lightDirVS.y * obj.lightDirVS.y) * (1f - obj.lightDirVS.y * obj.lightDirVS.y)))))) + -obj2.lightDirVS.z / (float)global::System.Math.Sqrt(obj2.lightDirVS.x * obj2.lightDirVS.x + (obj2.lightDirVS.z * obj2.lightDirVS.z + 0f)) * (float)global::System.Math.Sqrt(num5 - num20));
						}
						if (num7 * ((float5.y + float6.y) * (y2 * (float)num18) - float5.y - obj2.lightPosVS.y) >= 0f && num7 * ((float5.y + float6.y) * (y2 * (float)num18) - float5.y - obj2.lightPosVS.y) <= 1f)
						{
							ExpandRangeOrthographic(ref range2, num8 * (num7 * ((float5.y + float6.y) * (y2 * (float)num18) - float5.y - obj2.lightPosVS.y)) + obj2.lightPosVS.x);
						}
						if (num9 * ((float5.y + float6.y) * (y2 * (float)num18) - float5.y - obj2.lightPosVS.y) >= 0f && num9 * ((float5.y + float6.y) * (y2 * (float)num18) - float5.y - obj2.lightPosVS.y) <= 1f)
						{
							ExpandRangeOrthographic(ref range2, num10 * (num9 * ((float5.y + float6.y) * (y2 * (float)num18) - float5.y - obj2.lightPosVS.y)) + obj2.lightPosVS.x);
						}
					}
					int offset = m_Offset;
					long num21 = (num18 + offset + 1) & 0x3FFFFFFFFFFFFFFFL;
					InclusiveRange inclusiveRange = InclusiveRange.Merge(*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num21 * (uint)sizeof(InclusiveRange)), range2);
					*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num21 * (uint)sizeof(InclusiveRange)) = inclusiveRange;
					InclusiveRange inclusiveRange2 = InclusiveRange.Merge(*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + ((num18 + offset) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)), range2);
					*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + ((num18 + offset) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = inclusiveRange2;
					if (num18 >= m_TileYRange.end)
					{
						break;
					}
					int num22 = num18 + 1;
					float y3 = obj2.lightPosVS.y;
					float x2 = obj2.lightPosVS.x;
					float z3 = obj2.lightPosVS.z;
					obj2 = new _003C_003Ec__DisplayClass20_0
					{
						light = light3,
						lightPosVS = obj2.lightPosVS,
						lightDirVS = obj2.lightDirVS,
						cosHalfAngle = obj2.cosHalfAngle
					};
					z2 = z3;
					num16 = x2;
					num17 = y3;
					num18 = num22;
				}
			}
			int offset2 = m_Offset;
			*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + (offset2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = m_TileYRange;
		}

		private unsafe void TileReflectionProbe(int index)
		{
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight>)lights).Length;
			global::UnityEngine.Rendering.VisibleReflectionProbe visibleReflectionProbe = *(global::UnityEngine.Rendering.VisibleReflectionProbe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(reflectionProbes) + (index - length) * (uint)sizeof(global::UnityEngine.Rendering.VisibleReflectionProbe));
			global::Unity.Mathematics.float3 float5 = visibleReflectionProbe.bounds.center;
			global::Unity.Mathematics.float3 float6 = visibleReflectionProbe.bounds.extents;
			int length2 = k_CubePoints.Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3>(length2, global::Unity.Collections.Allocator.Temp);
			global::Unity.Mathematics.float3[] array = k_CubePoints;
			int num = k_CubeLineIndices.Length;
			int num2 = array.Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>(num * 3 + num2, global::Unity.Collections.Allocator.Temp);
			long num3 = 0L;
			int num4 = 0;
			int num5 = 0;
			while (num3 < k_CubePoints.Length)
			{
				int viewIndex = m_ViewIndex;
				global::Unity.Mathematics.float4x4 float4x5 = worldToViews[viewIndex];
				global::Unity.Mathematics.float3[] array2 = k_CubePoints;
				float x = array2[(nint)num3].x;
				float y = array2[(nint)num3].y;
				float z = array2[(nint)num3].z;
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num3 * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = float4x5.c3.x + (float4x5.c0.x * (float5.x + float6.x * x) + float4x5.c1.x * (float5.y + float6.y * y) + float4x5.c2.x * (float5.z + float6.z * z)),
					y = float4x5.c3.y + (float4x5.c0.y * (float5.x + float6.x * x) + float4x5.c1.y * (float5.y + float6.y * y) + float4x5.c2.y * (float5.z + float6.z * z)),
					z = -(float4x5.c3.z + (float4x5.c0.z * (float5.x + float6.x * x) + float4x5.c1.z * (float5.y + float6.y * y) + float4x5.c2.z * (float5.z + float6.z * z)))
				};
				if (near <= -(float4x5.c3.z + (float4x5.c0.z * (float5.x + float6.x * x) + float4x5.c1.z * (float5.y + float6.y * y) + float4x5.c2.z * (float5.z + float6.z * z))))
				{
					float num6;
					global::Unity.Mathematics.float2 float8;
					if (isOrthographic)
					{
						global::Unity.Mathematics.float2 float7 = new global::Unity.Mathematics.float2
						{
							x = float4x5.c3.x + (float4x5.c0.x * (float5.x + float6.x * x) + float4x5.c1.x * (float5.y + float6.y * y) + float4x5.c2.x * (float5.z + float6.z * z)),
							y = float4x5.c3.y + (float4x5.c0.y * (float5.x + float6.x * x) + float4x5.c1.y * (float5.y + float6.y * y) + float4x5.c2.y * (float5.z + float6.z * z))
						};
						num6 = float4x5.c3.x + (float4x5.c0.x * (float5.x + float6.x * x) + float4x5.c1.x * (float5.y + float6.y * y) + float4x5.c2.x * (float5.z + float6.z * z));
						float8 = float7;
					}
					else
					{
						global::Unity.Mathematics.float2 float9 = new global::Unity.Mathematics.float2
						{
							x = (float4x5.c3.x + (float4x5.c0.x * (float5.x + float6.x * x) + float4x5.c1.x * (float5.y + float6.y * y) + float4x5.c2.x * (float5.z + float6.z * z))) / -(float4x5.c3.z + (float4x5.c0.z * (float5.x + float6.x * x) + float4x5.c1.z * (float5.y + float6.y * y) + float4x5.c2.z * (float5.z + float6.z * z))),
							y = (float4x5.c3.y + (float4x5.c0.y * (float5.x + float6.x * x) + float4x5.c1.y * (float5.y + float6.y * y) + float4x5.c2.y * (float5.z + float6.z * z))) / -(float4x5.c3.z + (float4x5.c0.z * (float5.x + float6.x * x) + float4x5.c1.z * (float5.y + float6.y * y) + float4x5.c2.z * (float5.z + float6.z * z)))
						};
						num6 = (float4x5.c3.x + (float4x5.c0.x * (float5.x + float6.x * x) + float4x5.c1.x * (float5.y + float6.y * y) + float4x5.c2.x * (float5.z + float6.z * z))) / -(float4x5.c3.z + (float4x5.c0.z * (float5.x + float6.x * x) + float4x5.c1.z * (float5.y + float6.y * y) + float4x5.c2.z * (float5.z + float6.z * z)));
						float8 = float9;
					}
					*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = float8;
					if (!(num6 < ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x))
					{
						num4++;
					}
					else
					{
						num5 = num4;
						num4++;
					}
				}
				num3++;
			}
			for (long num7 = 0L; num7 < k_CubeLineIndices.Length; num7++)
			{
				global::Unity.Mathematics.int4 int5 = k_CubeLineIndices[(nint)num7];
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + int5.x * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + int5.x * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + int5.x * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				int num8 = 1;
				while (true)
				{
					int num9 = int5[num8];
					float num10 = near;
					float x3 = ((global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num9 * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y3 = ((global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num9 * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z3 = ((global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num9 * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					if (z2 < num10)
					{
						if (!(z3 < num10))
						{
							goto IL_0d31;
						}
					}
					else if (z3 < num10)
					{
						goto IL_0d31;
					}
					goto IL_0fcf;
					IL_0d31:
					float num11;
					global::Unity.Mathematics.float2 float11;
					if (isOrthographic)
					{
						global::Unity.Mathematics.float2 float10 = new global::Unity.Mathematics.float2
						{
							x = x2 + (x3 - x2) * ((num10 - z2) / (z3 - z2)),
							y = y2 + (y3 - y2) * ((num10 - z2) / (z3 - z2))
						};
						num11 = x2 + (x3 - x2) * ((num10 - z2) / (z3 - z2));
						float11 = float10;
					}
					else
					{
						global::Unity.Mathematics.float2 float12 = new global::Unity.Mathematics.float2
						{
							x = (x2 + (x3 - x2) * ((num10 - z2) / (z3 - z2))) / (z2 + (z3 - z2) * ((num10 - z2) / (z3 - z2))),
							y = (y2 + (y3 - y2) * ((num10 - z2) / (z3 - z2))) / (z2 + (z3 - z2) * ((num10 - z2) / (z3 - z2)))
						};
						num11 = (x2 + (x3 - x2) * ((num10 - z2) / (z3 - z2))) / (z2 + (z3 - z2) * ((num10 - z2) / (z3 - z2)));
						float11 = float12;
					}
					*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = float11;
					if (num11 < ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x)
					{
						num5 = num4;
					}
					num4++;
					IL_0fcf:
					if (num8 + 1 == 4)
					{
						break;
					}
					num8++;
				}
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>(num4, global::Unity.Collections.Allocator.Temp);
			if (num4 >= 1)
			{
				int num12 = num5;
				long num13 = 0L;
				int num14 = 0;
				while (true)
				{
					float x4 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num12 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 float13 = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num12 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y4 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num12 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					ExpandY(new global::Unity.Mathematics.float3
					{
						x = x4,
						y = y4,
						z = 1f
					});
					*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + (num13 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = float13;
					float x5 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + 0L * (long)(uint)sizeof(global::Unity.Mathematics.float2)))->x;
					float y5 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + 0L * (long)(uint)sizeof(global::Unity.Mathematics.float2)))->y;
					int num15 = 0;
					float num16 = x5 - x4;
					float num17 = y5 - y4;
					long num18 = 0L;
					long num19 = 1L;
					int num20 = 0;
					while (true)
					{
						if (num15 == num12 || num16 * (y5 - y4) - num17 * (x5 - x4) > 0f)
						{
							num15 = num20;
							num16 = x5 - x4;
							num17 = y5 - y4;
						}
						if ((uint)num4 + -1L == num18)
						{
							break;
						}
						x5 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + num19 * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
						y5 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + num19 * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
						num18++;
						num19++;
						num20++;
					}
					if ((ulong)(num13 + 1L) >= (ulong)(uint)num4 || num15 == num5)
					{
						break;
					}
					num12 = num15;
					num13++;
					num14++;
				}
				short num21 = (short)(ushort)tileCount.y;
				m_TileYRange.Clamp(0, (short)((ushort)num21 + (ushort)ushort.MaxValue));
				short start = m_TileYRange.start;
				if (start < m_TileYRange.end)
				{
					int num22 = start;
					while (true)
					{
						int viewIndex2 = m_ViewIndex;
						global::Unity.Mathematics.float2 float14 = viewPlaneHalfSizes[viewIndex2];
						int viewIndex3 = m_ViewIndex;
						global::Unity.Mathematics.float2 float15 = viewPlaneHalfSizes[viewIndex3];
						float y6 = tileScaleInv.y;
						InclusiveRange inclusiveRange = new InclusiveRange
						{
							start = short.MaxValue,
							end = short.MinValue
						};
						long num23 = -1L;
						InclusiveRange b = inclusiveRange;
						int num24 = -1;
						int num25 = 0;
						while (true)
						{
							int num26 = num22 + 1;
							float y7 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + num25 * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
							void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3);
							int num27 = num24 + 2;
							int num28 = num24 + 2;
							uint num29 = (uint)(num14 + 1);
							uint num30 = (uint)num28;
							float y8 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)(num27 - (int)((num29 != 0) ? (num30 / num29) : 0) * (num14 + 1)) * (long)(uint)sizeof(global::Unity.Mathematics.float2)))->y;
							if (!(((float14.y + float15.y) * (y6 * (float)num26) - float14.y - y7) / (y8 - y7) < 0f) && !(((float14.y + float15.y) * (y6 * (float)num26) - float14.y - y7) / (y8 - y7) > 1f))
							{
								float x6 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + num25 * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
								void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3);
								int num31 = num24 + 2;
								int num32 = num24 + 2;
								uint num33 = (uint)(num14 + 1);
								uint num34 = (uint)num32;
								float x7 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(uint)(num31 - (int)((num33 != 0) ? (num34 / num33) : 0) * (num14 + 1)) * (long)(uint)sizeof(global::Unity.Mathematics.float2)))->x;
								float num35 = ((!isOrthographic) ? ViewToTileSpace(new global::Unity.Mathematics.float3
								{
									x = x6 + ((float14.y + float15.y) * (y6 * (float)num26) - float14.y - y7) / (y8 - y7) * (x7 - x6),
									y = (float14.y + float15.y) * (y6 * (float)num26) - float14.y,
									z = 1f
								}).x : ViewToTileSpaceOrthographic(new global::Unity.Mathematics.float3
								{
									x = x6 + ((float14.y + float15.y) * (y6 * (float)num26) - float14.y - y7) / (y8 - y7) * (x7 - x6),
									y = (float14.y + float15.y) * (y6 * (float)num26) - float14.y,
									z = 1f
								}).x);
								int x8 = tileCount.x;
								int num36;
								if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num35) & 0x7FFFFFFF) <= 2139095040u && !(num35 > (float)(x8 + -1))) ? num35 : ((float)(x8 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num35) & 0x7FFFFFFF) <= 2139095040u && !(num35 > (float)(x8 + -1))) ? num35 : ((float)(x8 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(num35) & 0x7FFFFFFF) <= 2139095040u && !(num35 > (float)(x8 + -1))) ? num35 : ((float)(x8 + -1)))) : 0.0) == double.PositiveInfinity)
								{
									num36 = 0;
								}
								else
								{
									double num37 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num35) & 0x7FFFFFFF) <= 2139095040u && !(num35 > (float)(x8 + -1))) ? num35 : ((float)(x8 + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num35) & 0x7FFFFFFF) <= 2139095040u && !(num35 > (float)(x8 + -1))) ? num35 : ((float)(x8 + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(num35) & 0x7FFFFFFF) <= 2139095040u && !(num35 > (float)(x8 + -1))) ? num35 : ((float)(x8 + -1)))) : 0.0);
									num36 = ((num37 == num37) ? ((!(num37 < 2147483648.0)) ? int.MaxValue : ((num37 > -2147483648.0) ? ((int)num37) : int.MinValue)) : 0);
								}
								b.Expand((short)(ushort)(num36 & 0xFFFF));
							}
							if (num13 == num23 + 1L)
							{
								break;
							}
							num25++;
							num24++;
							num23++;
						}
						int num38 = num22 + 1;
						int num39 = m_Offset + num38;
						long num40 = num39 & 0x3FFFFFFFFFFFFFFFL;
						long num41 = (num39 + 1) & 0x3FFFFFFFFFFFFFFFL;
						InclusiveRange inclusiveRange2 = InclusiveRange.Merge(*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num41 * (uint)sizeof(InclusiveRange)), b);
						*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num41 * (uint)sizeof(InclusiveRange)) = inclusiveRange2;
						InclusiveRange inclusiveRange3 = InclusiveRange.Merge(*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num40 * (uint)sizeof(InclusiveRange)), b);
						*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + num40 * (uint)sizeof(InclusiveRange)) = inclusiveRange3;
						if (num38 >= m_TileYRange.end)
						{
							break;
						}
						num22 = num38;
					}
				}
				int offset = m_Offset;
				*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges) + (offset & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = m_TileYRange;
			}
			nativeArray3.Dispose();
			nativeArray2.Dispose();
			nativeArray.Dispose();
		}

		private global::Unity.Mathematics.float2 ViewToTileSpace(global::Unity.Mathematics.float3 positionVS)
		{
			int viewIndex = m_ViewIndex;
			global::Unity.Mathematics.float2 float5 = m_CenterOffset;
			global::Unity.Mathematics.float2 float6 = viewPlaneHalfSizeInvs[viewIndex];
			global::Unity.Mathematics.float2 float7 = tileScale;
			return new global::Unity.Mathematics.float2
			{
				x = float7.x * ((float5.x + positionVS.x / positionVS.z * float6.x) * 0.5f + 0.5f),
				y = float7.y * ((float5.y + positionVS.y / positionVS.z * float6.y) * 0.5f + 0.5f)
			};
		}

		private global::Unity.Mathematics.float2 ViewToTileSpaceOrthographic(global::Unity.Mathematics.float3 positionVS)
		{
			int viewIndex = m_ViewIndex;
			global::Unity.Mathematics.float2 float5 = m_CenterOffset;
			global::Unity.Mathematics.float2 float6 = viewPlaneHalfSizeInvs[viewIndex];
			global::Unity.Mathematics.float2 float7 = tileScale;
			return new global::Unity.Mathematics.float2
			{
				x = float7.x * ((float5.x + positionVS.x * float6.x) * 0.5f + 0.5f),
				y = float7.y * ((float5.y + positionVS.y * float6.y) * 0.5f + 0.5f)
			};
		}

		private unsafe void ExpandY(global::Unity.Mathematics.float3 positionVS)
		{
			global::Unity.Mathematics.float2 float5 = ViewToTileSpace(positionVS);
			int y = tileCount.y;
			ref InclusiveRange tileYRange = ref m_TileYRange;
			int num = y + -1;
			int num2;
			if (float5.y == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float y2 = float5.y;
				num2 = ((y2 == y2) ? ((!(y2 < 2.1474836E+09f)) ? int.MaxValue : ((y2 > -2.1474836E+09f) ? ((int)y2) : int.MinValue)) : 0);
			}
			int num3;
			if (num < num2)
			{
				num3 = y + -1;
			}
			else if (float5.y == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float y3 = float5.y;
				num3 = ((y3 == y3) ? ((!(y3 < 2.1474836E+09f)) ? int.MaxValue : ((y3 > -2.1474836E+09f) ? ((int)y3) : int.MinValue)) : 0);
			}
			ushort num4 = (ushort)(num3 & 0xFFFF);
			int num5 = y + -1;
			int num6;
			if (float5.y == float.PositiveInfinity)
			{
				num6 = int.MinValue;
			}
			else
			{
				float y4 = float5.y;
				num6 = ((y4 == y4) ? ((!(y4 < 2.1474836E+09f)) ? int.MaxValue : ((y4 > -2.1474836E+09f) ? ((int)y4) : int.MinValue)) : 0);
			}
			int num7;
			if (num5 < num6)
			{
				num7 = (((uint)(y + -1) >> 31 != 0) ? 1 : 0);
			}
			else if (float5.y == float.PositiveInfinity)
			{
				num7 = 1;
			}
			else
			{
				float y5 = float5.y;
				num7 = (((uint)((y5 == y5) ? ((!(y5 < 2.1474836E+09f)) ? int.MaxValue : ((y5 > -2.1474836E+09f) ? ((int)y5) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
			}
			tileYRange.Expand((short)(num4 & (ushort)(~(ushort)(((byte)num7 << 31 >> 31) & 0xFFFF))));
			int num8;
			if (float5.y == float.PositiveInfinity)
			{
				num8 = 1;
			}
			else
			{
				float y6 = float5.y;
				num8 = (int)((uint)((y6 == y6) ? ((!(y6 < 2.1474836E+09f)) ? int.MaxValue : ((y6 > -2.1474836E+09f) ? ((int)y6) : int.MinValue)) : 0) >> 31);
			}
			if (num8 << 31 != 0)
			{
				return;
			}
			int num9;
			if (float5.x == float.PositiveInfinity)
			{
				num9 = 1;
			}
			else
			{
				float x = float5.x;
				num9 = (int)((uint)((x == x) ? ((!(x < 2.1474836E+09f)) ? int.MaxValue : ((x > -2.1474836E+09f) ? ((int)x) : int.MinValue)) : 0) >> 31);
			}
			if (num9 << 31 != 0)
			{
				return;
			}
			int y7 = tileCount.y;
			int num10;
			if (float5.y == float.PositiveInfinity)
			{
				num10 = int.MinValue;
			}
			else
			{
				float y8 = float5.y;
				num10 = ((y8 == y8) ? ((!(y8 < 2.1474836E+09f)) ? int.MaxValue : ((y8 > -2.1474836E+09f) ? ((int)y8) : int.MinValue)) : 0);
			}
			if (num10 >= y7)
			{
				return;
			}
			int x2 = tileCount.x;
			int num11;
			if (float5.x == float.PositiveInfinity)
			{
				num11 = int.MinValue;
			}
			else
			{
				float x3 = float5.x;
				num11 = ((x3 == x3) ? ((!(x3 < 2.1474836E+09f)) ? int.MaxValue : ((x3 > -2.1474836E+09f) ? ((int)x3) : int.MinValue)) : 0);
			}
			if (num11 < x2)
			{
				int offset = m_Offset;
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges);
				int num12;
				if (float5.y == float.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					float y9 = float5.y;
					num12 = ((y9 == y9) ? ((!(y9 < 2.1474836E+09f)) ? int.MaxValue : ((y9 > -2.1474836E+09f) ? ((int)y9) : int.MinValue)) : 0);
				}
				InclusiveRange inclusiveRange = *(InclusiveRange*)((byte*)unsafeBufferPointerWithoutChecks + ((num12 + 1 + offset) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange));
				int num13;
				if (float5.x == float.PositiveInfinity)
				{
					num13 = int.MinValue;
				}
				else
				{
					float x4 = float5.x;
					num13 = ((x4 == x4) ? ((!(x4 < 2.1474836E+09f)) ? int.MaxValue : ((x4 > -2.1474836E+09f) ? ((int)x4) : int.MinValue)) : 0);
				}
				inclusiveRange.Expand((short)(ushort)(num13 & 0xFFFF));
				int offset2 = m_Offset;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges);
				int num14;
				if (float5.y == float.PositiveInfinity)
				{
					num14 = int.MinValue;
				}
				else
				{
					float y10 = float5.y;
					num14 = ((y10 == y10) ? ((!(y10 < 2.1474836E+09f)) ? int.MaxValue : ((y10 > -2.1474836E+09f) ? ((int)y10) : int.MinValue)) : 0);
				}
				*(InclusiveRange*)((byte*)unsafeBufferPointerWithoutChecks2 + ((num14 + 1 + offset2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = inclusiveRange;
			}
		}

		private unsafe void ExpandOrthographic(global::Unity.Mathematics.float3 positionVS)
		{
			global::Unity.Mathematics.float2 float5 = ViewToTileSpaceOrthographic(positionVS);
			int y = tileCount.y;
			ref InclusiveRange tileYRange = ref m_TileYRange;
			int num = y + -1;
			int num2;
			if (float5.y == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float y2 = float5.y;
				num2 = ((y2 == y2) ? ((!(y2 < 2.1474836E+09f)) ? int.MaxValue : ((y2 > -2.1474836E+09f) ? ((int)y2) : int.MinValue)) : 0);
			}
			int num3;
			if (num < num2)
			{
				num3 = y + -1;
			}
			else if (float5.y == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float y3 = float5.y;
				num3 = ((y3 == y3) ? ((!(y3 < 2.1474836E+09f)) ? int.MaxValue : ((y3 > -2.1474836E+09f) ? ((int)y3) : int.MinValue)) : 0);
			}
			ushort num4 = (ushort)(num3 & 0xFFFF);
			int num5 = y + -1;
			int num6;
			if (float5.y == float.PositiveInfinity)
			{
				num6 = int.MinValue;
			}
			else
			{
				float y4 = float5.y;
				num6 = ((y4 == y4) ? ((!(y4 < 2.1474836E+09f)) ? int.MaxValue : ((y4 > -2.1474836E+09f) ? ((int)y4) : int.MinValue)) : 0);
			}
			int num7;
			if (num5 < num6)
			{
				num7 = (((uint)(y + -1) >> 31 != 0) ? 1 : 0);
			}
			else if (float5.y == float.PositiveInfinity)
			{
				num7 = 1;
			}
			else
			{
				float y5 = float5.y;
				num7 = (((uint)((y5 == y5) ? ((!(y5 < 2.1474836E+09f)) ? int.MaxValue : ((y5 > -2.1474836E+09f) ? ((int)y5) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
			}
			tileYRange.Expand((short)(num4 & (ushort)(~(ushort)(((byte)num7 << 31 >> 31) & 0xFFFF))));
			int num8;
			if (float5.y == float.PositiveInfinity)
			{
				num8 = 1;
			}
			else
			{
				float y6 = float5.y;
				num8 = (int)((uint)((y6 == y6) ? ((!(y6 < 2.1474836E+09f)) ? int.MaxValue : ((y6 > -2.1474836E+09f) ? ((int)y6) : int.MinValue)) : 0) >> 31);
			}
			if (num8 << 31 != 0)
			{
				return;
			}
			int num9;
			if (float5.x == float.PositiveInfinity)
			{
				num9 = 1;
			}
			else
			{
				float x = float5.x;
				num9 = (int)((uint)((x == x) ? ((!(x < 2.1474836E+09f)) ? int.MaxValue : ((x > -2.1474836E+09f) ? ((int)x) : int.MinValue)) : 0) >> 31);
			}
			if (num9 << 31 != 0)
			{
				return;
			}
			int y7 = tileCount.y;
			int num10;
			if (float5.y == float.PositiveInfinity)
			{
				num10 = int.MinValue;
			}
			else
			{
				float y8 = float5.y;
				num10 = ((y8 == y8) ? ((!(y8 < 2.1474836E+09f)) ? int.MaxValue : ((y8 > -2.1474836E+09f) ? ((int)y8) : int.MinValue)) : 0);
			}
			if (num10 >= y7)
			{
				return;
			}
			int x2 = tileCount.x;
			int num11;
			if (float5.x == float.PositiveInfinity)
			{
				num11 = int.MinValue;
			}
			else
			{
				float x3 = float5.x;
				num11 = ((x3 == x3) ? ((!(x3 < 2.1474836E+09f)) ? int.MaxValue : ((x3 > -2.1474836E+09f) ? ((int)x3) : int.MinValue)) : 0);
			}
			if (num11 < x2)
			{
				int offset = m_Offset;
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges);
				int num12;
				if (float5.y == float.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					float y9 = float5.y;
					num12 = ((y9 == y9) ? ((!(y9 < 2.1474836E+09f)) ? int.MaxValue : ((y9 > -2.1474836E+09f) ? ((int)y9) : int.MinValue)) : 0);
				}
				InclusiveRange inclusiveRange = *(InclusiveRange*)((byte*)unsafeBufferPointerWithoutChecks + ((num12 + 1 + offset) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange));
				int num13;
				if (float5.x == float.PositiveInfinity)
				{
					num13 = int.MinValue;
				}
				else
				{
					float x4 = float5.x;
					num13 = ((x4 == x4) ? ((!(x4 < 2.1474836E+09f)) ? int.MaxValue : ((x4 > -2.1474836E+09f) ? ((int)x4) : int.MinValue)) : 0);
				}
				inclusiveRange.Expand((short)(ushort)(num13 & 0xFFFF));
				int offset2 = m_Offset;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges);
				int num14;
				if (float5.y == float.PositiveInfinity)
				{
					num14 = int.MinValue;
				}
				else
				{
					float y10 = float5.y;
					num14 = ((y10 == y10) ? ((!(y10 < 2.1474836E+09f)) ? int.MaxValue : ((y10 > -2.1474836E+09f) ? ((int)y10) : int.MinValue)) : 0);
				}
				*(InclusiveRange*)((byte*)unsafeBufferPointerWithoutChecks2 + ((num14 + 1 + offset2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = inclusiveRange;
			}
		}

		private void ExpandRangeOrthographic(ref InclusiveRange range, float xVS)
		{
			global::Unity.Mathematics.float2 float5 = ViewToTileSpaceOrthographic(new global::Unity.Mathematics.float3
			{
				x = xVS,
				y = xVS,
				z = xVS
			});
			int x = tileCount.x;
			int num;
			if ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float5.x) & 0x7FFFFFFF) <= 2139095040u && !(float5.x > (float)(x + -1))) ? float5.x : ((float)(x + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float5.x) & 0x7FFFFFFF) <= 2139095040u && !(float5.x > (float)(x + -1))) ? float5.x : ((float)(x + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float5.x) & 0x7FFFFFFF) <= 2139095040u && !(float5.x > (float)(x + -1))) ? float5.x : ((float)(x + -1)))) : 0.0) == double.PositiveInfinity)
			{
				num = 0;
			}
			else
			{
				double num2 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(float5.x) & 0x7FFFFFFF) <= 2139095040u && !(float5.x > (float)(x + -1))) ? float5.x : ((float)(x + -1))) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(float5.x) & 0x7FFFFFFF) <= 2139095040u && !(float5.x > (float)(x + -1))) ? float5.x : ((float)(x + -1))) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(float5.x) & 0x7FFFFFFF) <= 2139095040u && !(float5.x > (float)(x + -1))) ? float5.x : ((float)(x + -1)))) : 0.0);
				num = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
			}
			range.Expand((short)(ushort)(num & 0xFFFF));
		}

		private static float square(float x)
		{
			return x * x;
		}

		private static void GetSphereHorizon(global::Unity.Mathematics.float2 center, float radius, float near, float clipRadius, out global::Unity.Mathematics.float2 p0, out global::Unity.Mathematics.float2 p1)
		{
			p0 = new global::Unity.Mathematics.float2
			{
				x = float.MinValue,
				y = 1f
			};
			p1 = new global::Unity.Mathematics.float2
			{
				x = float.MaxValue,
				y = 1f
			};
			if (center.y - radius < near)
			{
				p0 = new global::Unity.Mathematics.float2
				{
					x = center.x + clipRadius,
					y = near
				};
				p1 = new global::Unity.Mathematics.float2
				{
					x = center.x - clipRadius,
					y = near
				};
			}
			float num = square((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y));
			float num2 = square(radius);
			float num4;
			float num5;
			if (num >= num2 && center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) + center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius) >= near)
			{
				float x = p0.x;
				if (center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius) - center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) > x)
				{
					p0 = new global::Unity.Mathematics.float2
					{
						x = center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius) - center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)),
						y = center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) + center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius)
					};
				}
				float x2 = p1.x;
				if (!(center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius) - center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) < x2))
				{
					float num3 = ((num >= num2) ? (center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius)) : 0f);
					num4 = ((num >= num2) ? (center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius)) : 0f);
					num5 = num3;
				}
				else
				{
					p1 = new global::Unity.Mathematics.float2
					{
						x = center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius) - center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)),
						y = center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) + center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius)
					};
					float num6 = ((num >= num2) ? (center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius)) : 0f);
					num4 = ((num >= num2) ? (center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius)) : 0f);
					num5 = num6;
				}
			}
			else
			{
				float num7 = center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius);
				num4 = center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) / radius);
				num5 = num7;
			}
			if (num >= num2 && num5 - center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) >= near)
			{
				float x3 = p0.x;
				if (center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) + num4 > x3)
				{
					p0 = new global::Unity.Mathematics.float2
					{
						x = center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) + num4,
						y = num5 - center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y))
					};
				}
				float x4 = p1.x;
				if (center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) + num4 < x4)
				{
					p1 = new global::Unity.Mathematics.float2
					{
						x = center.y * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) + num4,
						y = num5 - center.x * (1f / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y)) * ((float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) * (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y) - radius * radius) * radius / (float)global::System.Math.Sqrt(center.x * center.x + center.y * center.y))
					};
				}
			}
		}

		private static void GetSphereYPlaneHorizon(global::Unity.Mathematics.float3 center, float sphereRadius, float near, float clipRadius, float y, out global::Unity.Mathematics.float3 left, out global::Unity.Mathematics.float3 right)
		{
			float num = square(clipRadius);
			float num2 = square(near * y - center.y);
			left = new global::Unity.Mathematics.float3
			{
				x = center.x - (float)global::System.Math.Sqrt(num - num2),
				y = near * y,
				z = near
			};
			right = new global::Unity.Mathematics.float3
			{
				x = center.x + (float)global::System.Math.Sqrt(num - num2),
				y = near * y,
				z = near
			};
			float num3 = square(sphereRadius);
			float num4 = square(global::System.Math.Abs(center.z * (1f / (float)global::System.Math.Sqrt(y * y + 1f) * -y) + (center.y * (1f / (float)global::System.Math.Sqrt(y * y + 1f)) + center.x * (1f / (float)global::System.Math.Sqrt(y * y + 1f) * 0f))));
			if (!(num4 <= num3))
			{
				return;
			}
			float num5 = square((float)global::System.Math.Sqrt(num3 - num4));
			float num6 = square((float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))));
			if (num5 <= num6)
			{
				if (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * ((center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4))) + ((center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4)) - (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))))) * 0f >= near)
				{
					left = new global::Unity.Mathematics.float3
					{
						x = (center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4)) - (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) + 1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f * ((center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4))),
						y = 1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y * ((center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4))) + ((center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4)) - (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))))) * 0f,
						z = 1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * ((center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4))) + ((center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4)) - (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))))) * 0f
					};
				}
				if (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * ((center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4)) - (center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))))) + ((center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) + (center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4))) * 0f >= near)
				{
					right = new global::Unity.Mathematics.float3
					{
						x = (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) + (center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4)) + 1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f * ((center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4)) - (center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))))),
						y = 1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y * ((center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4)) - (center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))))) + ((center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) + (center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4))) * 0f,
						z = 1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * ((center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4)) - (center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))))) + ((center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) + (center.z * 0f + (center.x + center.y * 0f)) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y)))) * ((float)global::System.Math.Sqrt(num6 - num5) * ((float)global::System.Math.Sqrt(num3 - num4) * (float)global::System.Math.Sqrt(num6 - num5) / (float)global::System.Math.Sqrt((center.z * 0f + (center.x + center.y * 0f)) * (center.z * 0f + (center.x + center.y * 0f)) + (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))) * (center.z * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f)) + (center.x * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * 0f) + center.y * (1f / (float)global::System.Math.Sqrt(y * y + 0f + 1f) * y))))) / (float)global::System.Math.Sqrt(num3 - num4))) * 0f
					};
				}
			}
		}

		private static bool GetCircleClipPoints(global::Unity.Mathematics.float3 circleCenter, global::Unity.Mathematics.float3 circleNormal, float circleRadius, float near, out global::Unity.Mathematics.float3 p0, out global::Unity.Mathematics.float3 p1)
		{
			float num = square(circleRadius);
			float num2 = square((near - circleCenter.z) / (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))))));
			p0 = new global::Unity.Mathematics.float3
			{
				x = circleCenter.x + (circleNormal.z * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.y * ((circleNormal.x * 0f - circleNormal.y * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))))) * ((near - circleCenter.z) / (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))))) + (circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))) * (float)global::System.Math.Sqrt(num - num2),
				y = circleCenter.y + (circleNormal.x * ((circleNormal.x * 0f - circleNormal.y * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.z * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))))) * ((near - circleCenter.z) / (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))))) + (circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))) * (float)global::System.Math.Sqrt(num - num2),
				z = circleCenter.z + (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))))) * ((near - circleCenter.z) / (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))))) + (circleNormal.x * 0f - circleNormal.y * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))) * (float)global::System.Math.Sqrt(num - num2)
			};
			p1 = new global::Unity.Mathematics.float3
			{
				x = circleCenter.x + (circleNormal.z * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.y * ((circleNormal.x * 0f - circleNormal.y * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))))) * ((near - circleCenter.z) / (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))))) - (circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))) * (float)global::System.Math.Sqrt(num - num2),
				y = circleCenter.y + (circleNormal.x * ((circleNormal.x * 0f - circleNormal.y * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.z * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))))) * ((near - circleCenter.z) / (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))))) - (circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))) * (float)global::System.Math.Sqrt(num - num2),
				z = circleCenter.z + (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))))) * ((near - circleCenter.z) / (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))))) - (circleNormal.x * 0f - circleNormal.y * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x)))) * (float)global::System.Math.Sqrt(num - num2)
			};
			return global::System.Math.Abs((near - circleCenter.z) / (circleNormal.y * ((circleNormal.y - circleNormal.z * 0f) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))) - circleNormal.x * ((circleNormal.z * 0f - circleNormal.x) * (1f / (float)global::System.Math.Sqrt((circleNormal.x * 0f - circleNormal.y * 0f) * (circleNormal.x * 0f - circleNormal.y * 0f) + ((circleNormal.y - circleNormal.z * 0f) * (circleNormal.y - circleNormal.z * 0f) + (circleNormal.z * 0f - circleNormal.x) * (circleNormal.z * 0f - circleNormal.x))))))) <= circleRadius;
		}

		private static (float, float) IntersectEllipseLine(float a, float b, global::Unity.Mathematics.float3 line)
		{
			float num = square(line.y);
			float num2 = square(b);
			float num3 = square(a);
			float num4 = square(line.x);
			float num5 = square(line.z);
			(float, float) tuple = default;
			return (((float)global::System.Math.Sqrt(line.z * (line.x + line.x) * (1f / (num * num2)) * (line.z * (line.x + line.x) * (1f / (num * num2))) + (1f / num3 + num4 * (1f / (num * num2))) * -4f * (1f / (num * num2) * num5 + -1f)) - line.z * (line.x + line.x) * (1f / (num * num2))) / (1f / num3 + num4 * (1f / (num * num2)) + (1f / num3 + num4 * (1f / (num * num2)))), (-(line.z * (line.x + line.x) * (1f / (num * num2))) - (float)global::System.Math.Sqrt(line.z * (line.x + line.x) * (1f / (num * num2)) * (line.z * (line.x + line.x) * (1f / (num * num2))) + (1f / num3 + num4 * (1f / (num * num2))) * -4f * (1f / (num * num2) * num5 + -1f))) / (1f / num3 + num4 * (1f / (num * num2)) + (1f / num3 + num4 * (1f / (num * num2)))));
		}

		private static void GetProjectedCircleHorizon(global::Unity.Mathematics.float2 center, float radius, global::Unity.Mathematics.float2 U, global::Unity.Mathematics.float2 V, out global::Unity.Mathematics.float2 uv1, out global::Unity.Mathematics.float2 uv2)
		{
			float y;
			float x;
			if ((float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y) < 1E-06f)
			{
				uv1 = new global::Unity.Mathematics.float2
				{
					x = radius
				};
				float num = -radius;
				y = 0f;
				x = num;
			}
			else
			{
				float num2 = square((float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y) * radius);
				float num3 = square((float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y) * radius);
				(float, float) tuple = IntersectEllipseLine((float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y) * radius, (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y) * radius, new global::Unity.Mathematics.float3
				{
					x = (U.y * (1f / (float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y)) * -center.y - center.x * (U.x * (1f / (float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y)))) / num2,
					y = (V.y * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)) * -center.y - center.x * (V.x * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)))) / num3,
					z = -1f
				});
				uv1 = new global::Unity.Mathematics.float2
				{
					x = 1f / (float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y) * tuple.Item1,
					y = 1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y) * (-((U.y * (1f / (float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y)) * -center.y - center.x * (U.x * (1f / (float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y)))) / num2) / ((V.y * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)) * -center.y - center.x * (V.x * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)))) / num3) * tuple.Item1 - -1f / ((V.y * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)) * -center.y - center.x * (V.x * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)))) / num3))
				};
				float num4 = 1f / (float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y) * tuple.Item2;
				y = 1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y) * (-((U.y * (1f / (float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y)) * -center.y - center.x * (U.x * (1f / (float)global::System.Math.Sqrt(U.x * U.x + U.y * U.y)))) / num2) / ((V.y * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)) * -center.y - center.x * (V.x * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)))) / num3) * tuple.Item2 - -1f / ((V.y * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)) * -center.y - center.x * (V.x * (1f / (float)global::System.Math.Sqrt(V.x * V.x + V.y * V.y)))) / num3));
				x = num4;
			}
			uv2 = new global::Unity.Mathematics.float2
			{
				x = x,
				y = y
			};
		}

		private static bool IntersectCircleYPlane(float y, global::Unity.Mathematics.float3 circleCenter, global::Unity.Mathematics.float3 circleNormal, global::Unity.Mathematics.float3 circleU, global::Unity.Mathematics.float3 circleV, float circleRadius, out global::Unity.Mathematics.float3 p1, out global::Unity.Mathematics.float3 p2)
		{
			p2 = default;
			p1 = default;
			float num = circleCenter.z * circleNormal.z + (circleCenter.x * circleNormal.x + circleCenter.y * circleNormal.y);
			float num2 = circleNormal.z + (circleNormal.x + circleNormal.y * y);
			float num3 = circleNormal.z + (circleNormal.y * y - circleNormal.x);
			float num4 = num * y;
			float num5 = num / num2;
			float num6 = num5 - circleCenter.x;
			float num7 = num5 - circleCenter.z;
			float num8 = num / num3 - circleCenter.z;
			float num9 = num4 / num2 - circleCenter.y;
			float num10 = -num / num3 - circleCenter.x;
			float num11 = num4 / num3 - circleCenter.y;
			float num12 = circleU.z * num7 + (circleU.x * num6 + circleU.y * num9);
			float num13 = circleV.z * num7 + (circleV.x * num6 + circleV.y * num9);
			float num14 = circleU.z * num8 + (circleU.x * num10 + circleU.y * num11) - num12;
			float num15 = circleV.z * num8 + (circleV.x * num10 + circleV.y * num11) - num13;
			float num16 = 1f / (float)global::System.Math.Sqrt(num14 * num14 + num15 * num15);
			float num17 = num14 * num16;
			float num18 = num15 * num16;
			float num19 = num12 * num18 - num13 * num17;
			if (!(num19 > circleRadius))
			{
				float num20 = num18 * num19;
				float num21 = num19 * -num17;
				float num22 = (float)global::System.Math.Sqrt(circleRadius * circleRadius - num19 * num19);
				float num23 = num17 * num22;
				float num24 = num18 * num22;
				float num25 = num20 + num23;
				float num26 = num21 + num24;
				float num27 = num20 - num23;
				float num28 = num21 - num24;
				p1 = new global::Unity.Mathematics.float3
				{
					x = circleV.x * num26 + (circleCenter.x + circleU.x * num25),
					y = circleV.y * num26 + (circleCenter.y + circleU.y * num25),
					z = circleV.z * num26 + (circleCenter.z + circleU.z * num25)
				};
				p2 = new global::Unity.Mathematics.float3
				{
					x = circleV.x * num28 + (circleCenter.x + circleU.x * num27),
					y = circleV.y * num28 + (circleCenter.y + circleU.y * num27),
					z = circleV.z * num28 + (circleCenter.z + circleU.z * num27)
				};
			}
			return !(num19 > circleRadius);
		}

		private static void GetConeSideTangentPoints(global::Unity.Mathematics.float3 vertex, global::Unity.Mathematics.float3 axis, float cosHalfAngle, float circleRadius, float coneHeight, float range, global::Unity.Mathematics.float3 circleU, global::Unity.Mathematics.float3 circleV, out global::Unity.Mathematics.float3 l1, out global::Unity.Mathematics.float3 l2)
		{
			l2 = default;
			l1 = default;
			float num = 1f / (float)global::System.Math.Sqrt(vertex.z * vertex.z + (vertex.x * vertex.x + vertex.y * vertex.y));
			if (!(axis.z * (num * -vertex.z) + (axis.x * (num * -vertex.x) + axis.y * (num * -vertex.y)) >= cosHalfAngle))
			{
				float num2 = vertex.z * axis.z + (vertex.x * axis.x + vertex.y * axis.y);
				int value = ((!(num2 > 0f)) ? 1065353216 : (-1082130432));
				float num3 = vertex.x - axis.x * num2;
				float num4 = vertex.y - axis.y * num2;
				float num5 = -num4;
				float num6 = vertex.z - axis.z * num2;
				float num7 = global::System.Math.Abs(num2);
				float num8 = 1E-06f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				float num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * circleRadius / coneHeight;
				float num13 = circleV.y * num5 - num3 * circleV.x - num6 * circleV.z;
				float num14 = square(num12);
				float num15 = -(circleU.y * num5 - num3 * circleU.x - num6 * circleU.z) / num13;
				float num16 = -num14 / num13;
				float num17 = -num15 - num16;
				float num18 = num15 - num16 - num17;
				float num19 = 1f / (float)global::System.Math.Sqrt(num18 * num18 + 4f);
				float num20 = num19 + num19;
				float num21 = -num20;
				float num22 = num18 * num19;
				float num23 = num17 * num21 - num22;
				float num24 = num22 * num23;
				float num25 = num23 * num21;
				float num26 = (float)global::System.Math.Sqrt(num12 * num12 - num23 * num23);
				float num27 = num20 * num26;
				float num28 = num22 * num26;
				float num29 = num24 + num27;
				float num30 = num25 + num28;
				float num31 = num25 - num28;
				float num32 = num24 - num27;
				float num33 = circleV.x * num30 + (num3 + circleU.x * num29) - vertex.x;
				float num34 = circleV.y * num30 + (num4 + circleU.y * num29) - vertex.y;
				float num35 = circleV.z * num30 + (num6 + circleU.z * num29) - vertex.z;
				float num36 = 1f / (float)global::System.Math.Sqrt(num35 * num35 + (num33 * num33 + num34 * num34));
				float num37 = circleV.x * num31 + (num3 + circleU.x * num32) - vertex.x;
				float num38 = circleV.y * num31 + (num4 + circleU.y * num32) - vertex.y;
				float num39 = circleV.z * num31 + (num6 + circleU.z * num32) - vertex.z;
				float num40 = 1f / (float)global::System.Math.Sqrt(num39 * num39 + (num37 * num37 + num38 * num38));
				l1 = new global::Unity.Mathematics.float3
				{
					x = global::System.BitConverter.Int32BitsToSingle(value) * (num33 * num36) * range,
					y = global::System.BitConverter.Int32BitsToSingle(value) * (num34 * num36) * range,
					z = global::System.BitConverter.Int32BitsToSingle(value) * (num35 * num36) * range
				};
				l2 = new global::Unity.Mathematics.float3
				{
					x = global::System.BitConverter.Int32BitsToSingle(value) * (num37 * num40) * range,
					y = global::System.BitConverter.Int32BitsToSingle(value) * (num38 * num40) * range,
					z = global::System.BitConverter.Int32BitsToSingle(value) * (num39 * num40) * range
				};
			}
		}

		private static global::Unity.Mathematics.float3 EvaluateNearConic(float near, global::Unity.Mathematics.float3 o, global::Unity.Mathematics.float3 d, float r, global::Unity.Mathematics.float3 u, global::Unity.Mathematics.float3 v, float theta)
		{
			double num = global::ReSekai.Decompiler.NativeImports.cos(theta);
			double num2 = global::ReSekai.Decompiler.NativeImports.sin(theta);
			return new global::Unity.Mathematics.float3
			{
				x = o.x + (v.x * r * (float)num2 + (d.x + u.x * r * (float)num)) * ((near - o.z) / (v.z * r * (float)num2 + (d.z + u.z * r * (float)num))),
				y = o.y + (v.y * r * (float)num2 + (d.y + u.y * r * (float)num)) * ((near - o.z) / (v.z * r * (float)num2 + (d.z + u.z * r * (float)num))),
				z = near
			};
		}

		private static global::Unity.Mathematics.float2 FindNearConicTangentTheta(global::Unity.Mathematics.float2 o, global::Unity.Mathematics.float2 d, float r, global::Unity.Mathematics.float2 u, global::Unity.Mathematics.float2 v)
		{
			float num = square(d.x);
			float num2 = square(u.y);
			float num3 = square(v.y);
			float num4 = square(d.y);
			float num5 = square(u.x);
			float num6 = square(v.x);
			float num7 = square(r);
			double num8 = global::ReSekai.Decompiler.NativeImports.atan((d.y * u.x - d.x * u.y + (float)global::System.Math.Sqrt(num4 * num6 + (num4 * num5 + (num * num2 + num * num3 - u.y * (d.y * (d.x + d.x) * u.x) - v.y * (d.y * (d.x + d.x) * v.x))) - num3 * (num5 * num7) + v.y * (v.x * (u.y * (u.x * (num7 + num7)))) - num6 * (num2 * num7))) / (u.y * r * v.x + (d.x * v.y - d.y * v.x - u.x * r * v.y)));
			double num9 = global::ReSekai.Decompiler.NativeImports.atan((d.y * u.x - d.x * u.y - (float)global::System.Math.Sqrt(num4 * num6 + (num4 * num5 + (num * num2 + num * num3 - u.y * (d.y * (d.x + d.x) * u.x) - v.y * (d.y * (d.x + d.x) * v.x))) - num3 * (num5 * num7) + v.y * (v.x * (u.y * (u.x * (num7 + num7)))) - num6 * (num2 * num7))) / (u.y * r * v.x + (d.x * v.y - d.y * v.x - u.x * r * v.y)));
			return new global::Unity.Mathematics.float2
			{
				x = (float)num8 + (float)num8,
				y = (float)num9 + (float)num9
			};
		}

		private static global::Unity.Mathematics.float2 FindNearConicYTheta(float near, global::Unity.Mathematics.float3 o, global::Unity.Mathematics.float3 d, float r, global::Unity.Mathematics.float3 u, global::Unity.Mathematics.float3 v, float y)
		{
			float num = square(d.y);
			float num2 = square(o.z);
			float num3 = square(near);
			float num4 = square(d.z);
			float num5 = square(o.y);
			float num6 = square(y);
			float num7 = square(r);
			float num8 = square(u.z);
			float num9 = square(v.z);
			float num10 = square(u.y);
			float num11 = square(v.y);
			double num12 = global::ReSekai.Decompiler.NativeImports.atan(((v.y * near + (o.y * v.z - o.z * v.y - v.z * y)) * r + (float)global::System.Math.Sqrt(num3 * (num7 * num11) + (num3 * (num7 * num10) + (num6 * num7 * num9 + (num6 * num7 * num8 + (v.z * (v.y * ((o.z + o.z) * y * num7)) + (u.z * (u.y * ((o.z + o.z) * y * num7)) + (num2 * num7 * num11 + (num2 * num7 * num10 + (v.z * (v.y * ((o.y + o.y) * num7)) * near + (u.z * (u.y * ((o.y + o.y) * num7)) * near + (num5 * num7 * num9 + (num5 * num7 * num8 + (o.y * (num4 + num4) * y + (d.z * (d.y + d.y) * y * near + (o.z * (o.y * (d.z * (d.y + d.y))) + (o.z * (num + num) * near - num * num2 - num * num3) - o.y * (d.z * (d.y + d.y)) * near - o.z * (d.z * (d.y + d.y)) * y) - num4 * num5) - num4 * num6)) - u.z * (u.y * (o.z * (o.y + o.y) * num7)) - v.z * (v.y * (o.z * (o.y + o.y) * num7)) - (o.y + o.y) * y * num7 * num8 - (o.y + o.y) * y * num7 * num9)))))) - (o.z + o.z) * num7 * num10 * near - (o.z + o.z) * num7 * num11 * near)) - u.z * (u.y * ((y + y) * num7)) * near - v.z * (v.y * ((y + y) * num7)) * near)))) / (u.y * r * near + (o.y * r * u.z + (o.z * d.y - d.y * near - o.y * d.z + d.z * y) - o.z * r * u.y - u.z * (r * y))));
			double num13 = global::ReSekai.Decompiler.NativeImports.atan(((v.y * near + (o.y * v.z - o.z * v.y - v.z * y)) * r - (float)global::System.Math.Sqrt(num3 * (num7 * num11) + (num3 * (num7 * num10) + (num6 * num7 * num9 + (num6 * num7 * num8 + (v.z * (v.y * ((o.z + o.z) * y * num7)) + (u.z * (u.y * ((o.z + o.z) * y * num7)) + (num2 * num7 * num11 + (num2 * num7 * num10 + (v.z * (v.y * ((o.y + o.y) * num7)) * near + (u.z * (u.y * ((o.y + o.y) * num7)) * near + (num5 * num7 * num9 + (num5 * num7 * num8 + (o.y * (num4 + num4) * y + (d.z * (d.y + d.y) * y * near + (o.z * (o.y * (d.z * (d.y + d.y))) + (o.z * (num + num) * near - num * num2 - num * num3) - o.y * (d.z * (d.y + d.y)) * near - o.z * (d.z * (d.y + d.y)) * y) - num4 * num5) - num4 * num6)) - u.z * (u.y * (o.z * (o.y + o.y) * num7)) - v.z * (v.y * (o.z * (o.y + o.y) * num7)) - (o.y + o.y) * y * num7 * num8 - (o.y + o.y) * y * num7 * num9)))))) - (o.z + o.z) * num7 * num10 * near - (o.z + o.z) * num7 * num11 * near)) - u.z * (u.y * ((y + y) * num7)) * near - v.z * (v.y * ((y + y) * num7)) * near)))) / (u.y * r * near + (o.y * r * u.z + (o.z * d.y - d.y * near - o.y * d.z + d.z * y) - o.z * r * u.y - u.z * (r * y))));
			return new global::Unity.Mathematics.float2
			{
				x = (float)num12 + (float)num12,
				y = (float)num13 + (float)num13
			};
		}

		static TilingJob()
		{
			global::Unity.Mathematics.float3[] array = new global::Unity.Mathematics.float3[8];
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = new global::Unity.Mathematics.float3
			{
				x = -1f,
				y = -1f,
				z = -1f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::Unity.Mathematics.float3
			{
				x = -1f,
				y = -1f,
				z = 1f
			};
			array[2] = new global::Unity.Mathematics.float3
			{
				x = -1f,
				y = 1f,
				z = -1f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::Unity.Mathematics.float3
			{
				x = -1f,
				y = 1f,
				z = 1f
			};
			array[4] = new global::Unity.Mathematics.float3
			{
				x = 1f,
				y = -1f,
				z = -1f
			};
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new global::Unity.Mathematics.float3
			{
				x = 1f,
				y = -1f,
				z = 1f
			};
			if (6u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[6] = new global::Unity.Mathematics.float3
			{
				x = 1f,
				y = 1f,
				z = -1f
			};
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = new global::Unity.Mathematics.float3
			{
				x = 1f,
				y = 1f,
				z = 1f
			};
			k_CubePoints = array;
			global::Unity.Mathematics.int4[] array2 = new global::Unity.Mathematics.int4[4];
			int num2 = array2.Length;
			array2[0] = new global::Unity.Mathematics.int4
			{
				y = 4,
				z = 2,
				w = 1
			};
			if (num2 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[1] = new global::Unity.Mathematics.int4
			{
				x = 3,
				y = 7,
				z = 1,
				w = 2
			};
			array2[2] = new global::Unity.Mathematics.int4
			{
				x = 5,
				y = 1,
				z = 7,
				w = 4
			};
			if (num2 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[3] = new global::Unity.Mathematics.int4
			{
				x = 6,
				y = 2,
				z = 4,
				w = 7
			};
			k_CubeLineIndices = array2;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static bool _003CTileLight_003Eg__SpherePointIsValid_007C19_0(global::Unity.Mathematics.float3 p, ref _003C_003Ec__DisplayClass19_0 P_1)
		{
			if (P_1.light.lightType == global::UnityEngine.LightType.Point)
			{
				return true;
			}
			float x = P_1.lightPositionVS.x;
			float y = P_1.lightPositionVS.y;
			float z = P_1.lightPositionVS.z;
			float x2 = P_1.lightDirectionVS.x;
			float y2 = P_1.lightDirectionVS.y;
			float z2 = P_1.lightDirectionVS.z;
			float num = P_1.cosHalfAngle;
			return (p.z - z) * (1f / (float)global::System.Math.Sqrt((p.z - z) * (p.z - z) + ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)))) * z2 + ((p.x - x) * (1f / (float)global::System.Math.Sqrt((p.z - z) * (p.z - z) + ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)))) * x2 + (p.y - y) * (1f / (float)global::System.Math.Sqrt((p.z - z) * (p.z - z) + ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)))) * y2) >= num;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static bool _003CTileLight_003Eg__ConicPointIsValid_007C19_1(global::Unity.Mathematics.float3 p, ref _003C_003Ec__DisplayClass19_0 P_1)
		{
			float x = P_1.lightPositionVS.x;
			float y = P_1.lightPositionVS.y;
			float z = P_1.lightPositionVS.z;
			float x2 = P_1.lightDirectionVS.x;
			float y2 = P_1.lightDirectionVS.y;
			float z2 = P_1.lightDirectionVS.z;
			if (!((p.z - z) * (1f / (float)global::System.Math.Sqrt((p.z - z) * (p.z - z) + ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)))) * z2 + ((p.x - x) * (1f / (float)global::System.Math.Sqrt((p.z - z) * (p.z - z) + ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)))) * x2 + (p.y - y) * (1f / (float)global::System.Math.Sqrt((p.z - z) * (p.z - z) + ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)))) * y2) >= 0f))
			{
				return false;
			}
			float x3 = P_1.lightPositionVS.x;
			float y3 = P_1.lightPositionVS.y;
			float z3 = P_1.lightPositionVS.z;
			float num = P_1.coneHeight;
			return z2 * (p.z - z3) + (x2 * (p.x - x3) + y2 * (p.y - y3)) <= num;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static bool _003CTileLightOrthographic_003Eg__SpherePointIsValid_007C20_0(global::Unity.Mathematics.float3 p, ref _003C_003Ec__DisplayClass20_0 P_1)
		{
			if (P_1.light.lightType == global::UnityEngine.LightType.Point)
			{
				return true;
			}
			float x = P_1.lightPosVS.x;
			float y = P_1.lightPosVS.y;
			float z = P_1.lightPosVS.z;
			float x2 = P_1.lightDirVS.x;
			float y2 = P_1.lightDirVS.y;
			float z2 = P_1.lightDirVS.z;
			float num = P_1.cosHalfAngle;
			return (p.z - z) * (1f / (float)global::System.Math.Sqrt((p.z - z) * (p.z - z) + ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)))) * z2 + ((p.x - x) * (1f / (float)global::System.Math.Sqrt((p.z - z) * (p.z - z) + ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)))) * x2 + (p.y - y) * (1f / (float)global::System.Math.Sqrt((p.z - z) * (p.z - z) + ((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)))) * y2) >= num;
		}
	}
}
