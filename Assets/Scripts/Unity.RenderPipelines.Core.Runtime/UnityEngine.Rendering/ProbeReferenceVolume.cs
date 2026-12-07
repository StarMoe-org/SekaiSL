using System;
using System.Collections.Generic;
using System.Diagnostics;
using ReSekai.Decompiler;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine.SceneManagement;

namespace UnityEngine.Rendering
{
	public class ProbeReferenceVolume
	{
		[global::System.SerializableAttribute]
		[global::System.Diagnostics.DebuggerDisplayAttribute("Index = {index} position = {position}")]
		internal class Cell
		{
			public struct PerScenarioData
			{
				public global::Unity.Collections.NativeArray<ushort> shL0L1RxData { get; internal set; }

				public global::Unity.Collections.NativeArray<byte> shL1GL1RyData { get; internal set; }

				public global::Unity.Collections.NativeArray<byte> shL1BL1RzData { get; internal set; }

				public global::Unity.Collections.NativeArray<byte> shL2Data_0 { get; internal set; }

				public global::Unity.Collections.NativeArray<byte> shL2Data_1 { get; internal set; }

				public global::Unity.Collections.NativeArray<byte> shL2Data_2 { get; internal set; }

				public global::Unity.Collections.NativeArray<byte> shL2Data_3 { get; internal set; }
			}

			public global::UnityEngine.Vector3Int position;

			public int index;

			public int probeCount;

			public int minSubdiv;

			public int maxSubdiv;

			public int indexChunkCount;

			public int shChunkCount;

			public bool hasTwoScenarios;

			public ProbeVolumeSHBands shBands;

			[global::System.NonSerializedAttribute]
			public PerScenarioData scenario0;

			[global::System.NonSerializedAttribute]
			public PerScenarioData scenario1;

			public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.ProbeBrickIndex.Brick> bricks { get; internal set; }

			public global::Unity.Collections.NativeArray<byte> validityNeighMaskData { get; internal set; }

			public global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> probePositions { get; internal set; }

			public global::Unity.Collections.NativeArray<float> touchupVolumeInteraction { get; internal set; }

			public global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> offsetVectors { get; internal set; }

			public global::Unity.Collections.NativeArray<float> validity { get; internal set; }

			public PerScenarioData bakingScenario => scenario0;
		}

		[global::System.Diagnostics.DebuggerDisplayAttribute("Index = {cell.index} Loaded = {loaded}")]
		internal class CellInfo : global::System.IComparable<global::UnityEngine.Rendering.ProbeReferenceVolume.CellInfo>
		{
			public Cell cell;

			public BlendingCellInfo blendingCell;

			public global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc>();

			public int flatIdxInCellIndices = -1;

			public bool loaded;

			public ProbeBrickIndex.CellIndexUpdateInfo updateInfo;

			public bool indexUpdated;

			public ProbeBrickIndex.CellIndexUpdateInfo tempUpdateInfo;

			public int sourceAssetInstanceID;

			public float streamingScore;

			public int referenceCount;

			public CellInstancedDebugProbes debugProbes;

			public int CompareTo(CellInfo other)
			{
				float num = streamingScore;
				float num2 = other.streamingScore;
				if (num < num2)
				{
					return -1;
				}
				if (num > num2)
				{
					return 1;
				}
				return 0;
			}

			public void Clear()
			{
				cell = null;
				blendingCell = null;
				chunkList.Clear();
				debugProbes = null;
				flatIdxInCellIndices = -1;
				loaded = false;
				updateInfo = default;
				sourceAssetInstanceID = -1;
				streamingScore = 0f;
				referenceCount = 0;
			}
		}

		[global::System.Diagnostics.DebuggerDisplayAttribute("Index = {cellInfo.cell.index} Factor = {blendingFactor} Score = {streamingScore}")]
		internal class BlendingCellInfo : global::System.IComparable<global::UnityEngine.Rendering.ProbeReferenceVolume.BlendingCellInfo>
		{
			public CellInfo cellInfo;

			public global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc>();

			public float streamingScore;

			public float blendingFactor;

			public bool blending;

			public int CompareTo(BlendingCellInfo other)
			{
				float num = streamingScore;
				float num2 = other.streamingScore;
				if (num < num2)
				{
					return -1;
				}
				if (num > num2)
				{
					return 1;
				}
				return 0;
			}

			public void Clear()
			{
				cellInfo = null;
				chunkList.Clear();
				blending = false;
				streamingScore = 0f;
				blendingFactor = 0f;
			}

			public void MarkUpToDate()
			{
				streamingScore = float.MaxValue;
			}

			public bool IsUpToDate()
			{
				return streamingScore == float.MaxValue;
			}

			public void ForceReupload()
			{
				blendingFactor = -1f;
			}

			public bool ShouldReupload()
			{
				return blendingFactor == -1f;
			}

			public void Prioritize()
			{
				blendingFactor = -2f;
			}

			public bool ShouldPrioritize()
			{
				return blendingFactor == -2f;
			}
		}

		internal struct Volume : global::System.IEquatable<global::UnityEngine.Rendering.ProbeReferenceVolume.Volume>
		{
			internal global::UnityEngine.Vector3 corner;

			internal global::UnityEngine.Vector3 X;

			internal global::UnityEngine.Vector3 Y;

			internal global::UnityEngine.Vector3 Z;

			internal float maxSubdivisionMultiplier;

			internal float minSubdivisionMultiplier;

			public Volume(global::UnityEngine.Matrix4x4 trs, float maxSubdivision, float minSubdivision)
			{
				global::UnityEngine.Matrix4x4 matrix4x = trs;
				global::UnityEngine.Vector4 column = matrix4x.GetColumn(0);
				X = new global::UnityEngine.Vector3
				{
					x = column.x,
					y = column.y,
					z = column.z
				};
				global::UnityEngine.Vector4 column2 = matrix4x.GetColumn(1);
				Y = new global::UnityEngine.Vector3
				{
					x = column2.x,
					y = column2.y,
					z = column2.z
				};
				global::UnityEngine.Vector4 column3 = matrix4x.GetColumn(2);
				Z = new global::UnityEngine.Vector3
				{
					x = column3.x,
					y = column3.y,
					z = column3.z
				};
				global::UnityEngine.Vector4 column4 = matrix4x.GetColumn(3);
				float x = X.x;
				float y = X.y;
				float x2 = Y.x;
				float y2 = Y.y;
				float x3 = Z.x;
				float y3 = Z.y;
				float z = X.z;
				float z2 = Y.z;
				float z3 = Z.z;
				corner = new global::UnityEngine.Vector3
				{
					x = column4.x - x * 0.5f - x2 * 0.5f - x3 * 0.5f,
					y = column4.y - y * 0.5f - y2 * 0.5f - y3 * 0.5f,
					z = column4.z - z * 0.5f - z2 * 0.5f - z3 * 0.5f
				};
				maxSubdivisionMultiplier = maxSubdivision;
				minSubdivisionMultiplier = minSubdivision;
			}

			public Volume(global::UnityEngine.Vector3 corner, global::UnityEngine.Vector3 X, global::UnityEngine.Vector3 Y, global::UnityEngine.Vector3 Z, float maxSubdivision = 1f, float minSubdivision = 0f)
			{
				this.corner = corner;
				this.X = X;
				this.Y = Y;
				this.Z = Z;
				this.maxSubdivisionMultiplier = maxSubdivision;
				this.minSubdivisionMultiplier = minSubdivision;
			}

			public Volume(Volume copy)
			{
				this = copy;
			}

			public Volume(global::UnityEngine.Bounds bounds)
			{
				this = default;
				this.corner.x = bounds.center.x + (bounds.extents.x + bounds.extents.x) * -0.5f;
				this.corner.y = bounds.center.y + (bounds.extents.y + bounds.extents.y) * -0.5f;
				this.corner.z = bounds.center.z + (bounds.extents.z + bounds.extents.z) * -0.5f;
				this.X.x = bounds.extents.x + bounds.extents.x;
				this.Y.y = bounds.extents.y + bounds.extents.y;
				this.Z.z = bounds.extents.z + bounds.extents.z;
			}

			public global::UnityEngine.Bounds CalculateAABB()
			{
				float x = corner.x;
				float y = corner.y;
				float z = corner.z;
				float x2 = X.x;
				float y2 = X.y;
				float z2 = X.z;
				float x3 = Y.x;
				float y3 = Y.y;
				float z3 = Y.z;
				float x4 = Z.x;
				float y4 = Z.y;
				float z4 = Z.z;
				int num = 0;
				int num2 = 2139095039;
				int num3 = -8388609;
				int num4 = 2139095039;
				int num5 = -8388609;
				float num6 = float.MaxValue;
				float num7 = float.MinValue;
				int num8;
				float num9;
				while (true)
				{
					num8 = 0;
					while (true)
					{
						bool flag = true;
						num9 = 0f;
						while (flag)
						{
							int num10 = num2 ^ ((num2 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((x + x2 * (float)num + x3 * (float)num8 + x4 * num9 > global::System.BitConverter.Int32BitsToSingle(num2)) ? (-1) : 0));
							int num11 = num3 ^ ((num3 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num3) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9))) ? (-1) : 0));
							int num12 = num4 ^ ((num4 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((y + y2 * (float)num + y3 * (float)num8 + y4 * num9 > global::System.BitConverter.Int32BitsToSingle(num4)) ? (-1) : 0));
							int num13 = num5 ^ ((num5 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num5) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9))) ? (-1) : 0));
							float num14 = ((!(num6 < z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num6);
							num7 = ((!(num7 > z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num7);
							num6 = num14;
							num5 = num13;
							num4 = num12;
							num3 = num11;
							num9 = 1f;
							num2 = num10;
							flag = false;
						}
						if (num8 + 1 == 2)
						{
							break;
						}
						int num15 = num8 + 1;
						int num16 = num2 ^ ((num2 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((x + x2 * (float)num + x3 * (float)num8 + x4 * num9 > global::System.BitConverter.Int32BitsToSingle(num2)) ? (-1) : 0));
						int num17 = num3 ^ ((num3 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num3) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9))) ? (-1) : 0));
						int num18 = num4 ^ ((num4 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((y + y2 * (float)num + y3 * (float)num8 + y4 * num9 > global::System.BitConverter.Int32BitsToSingle(num4)) ? (-1) : 0));
						int num19 = num5 ^ ((num5 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num5) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9))) ? (-1) : 0));
						float num20 = ((!(num6 < z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num6);
						num7 = ((!(num7 > z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num7);
						num6 = num20;
						num5 = num19;
						num4 = num18;
						num3 = num17;
						num2 = num16;
						num8 = num15;
					}
					if (num + 1 == 2)
					{
						break;
					}
					int num21 = num + 1;
					int num22 = num2 ^ ((num2 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((x + x2 * (float)num + x3 * (float)num8 + x4 * num9 > global::System.BitConverter.Int32BitsToSingle(num2)) ? (-1) : 0));
					int num23 = num3 ^ ((num3 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num3) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9))) ? (-1) : 0));
					int num24 = num4 ^ ((num4 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((y + y2 * (float)num + y3 * (float)num8 + y4 * num9 > global::System.BitConverter.Int32BitsToSingle(num4)) ? (-1) : 0));
					int num25 = num5 ^ ((num5 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num5) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9))) ? (-1) : 0));
					float num26 = ((!(num6 < z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num6);
					num7 = ((!(num7 > z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num7);
					num6 = num26;
					num5 = num25;
					num4 = num24;
					num3 = num23;
					num2 = num22;
					num = num21;
				}
				return new global::UnityEngine.Bounds
				{
					center = new global::UnityEngine.Vector3
					{
						x = (global::System.BitConverter.Int32BitsToSingle(num2 ^ ((num2 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((x + x2 * (float)num + x3 * (float)num8 + x4 * num9 > global::System.BitConverter.Int32BitsToSingle(num2)) ? (-1) : 0))) + global::System.BitConverter.Int32BitsToSingle(num3 ^ ((num3 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num3) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9))) ? (-1) : 0)))) * 0.5f,
						y = (global::System.BitConverter.Int32BitsToSingle(num4 ^ ((num4 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((y + y2 * (float)num + y3 * (float)num8 + y4 * num9 > global::System.BitConverter.Int32BitsToSingle(num4)) ? (-1) : 0))) + global::System.BitConverter.Int32BitsToSingle(num5 ^ ((num5 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num5) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9))) ? (-1) : 0)))) * 0.5f,
						z = (((!(num6 < z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num6) + ((!(num7 > z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num7)) * 0.5f
					},
					extents = new global::UnityEngine.Vector3
					{
						x = (global::System.BitConverter.Int32BitsToSingle(num3 ^ ((num3 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num3) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9))) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(num2 ^ ((num2 ^ global::System.BitConverter.SingleToInt32Bits(x + x2 * (float)num + x3 * (float)num8 + x4 * num9)) & ~((x + x2 * (float)num + x3 * (float)num8 + x4 * num9 > global::System.BitConverter.Int32BitsToSingle(num2)) ? (-1) : 0)))) * 0.5f,
						y = (global::System.BitConverter.Int32BitsToSingle(num5 ^ ((num5 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((global::System.BitConverter.Int32BitsToSingle(num5) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9))) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(num4 ^ ((num4 ^ global::System.BitConverter.SingleToInt32Bits(y + y2 * (float)num + y3 * (float)num8 + y4 * num9)) & ~((y + y2 * (float)num + y3 * (float)num8 + y4 * num9 > global::System.BitConverter.Int32BitsToSingle(num4)) ? (-1) : 0)))) * 0.5f,
						z = (((!(num7 > z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num7) - ((!(num6 < z + z2 * (float)num + z3 * (float)num8 + z4 * num9)) ? (z + z2 * (float)num + z3 * (float)num8 + z4 * num9) : num6)) * 0.5f
					}
				};
			}

			public void CalculateCenterAndSize(out global::UnityEngine.Vector3 center, out global::UnityEngine.Vector3 size)
			{
				float x = X.x;
				float y = X.y;
				float z = X.z;
				float x2 = Y.x;
				float y2 = Y.y;
				float z2 = Y.z;
				float x3 = Z.x;
				float y3 = Z.y;
				float z3 = Z.z;
				size = new global::UnityEngine.Vector3
				{
					x = (float)global::System.Math.Sqrt(x * x + y * y + z * z),
					y = (float)global::System.Math.Sqrt(x2 * x2 + y2 * y2 + z2 * z2),
					z = (float)global::System.Math.Sqrt(x3 * x3 + y3 * y3 + z3 * z3)
				};
				float x4 = X.x;
				float y4 = X.y;
				float x5 = Y.x;
				float y5 = Y.y;
				float x6 = Z.x;
				float y6 = Z.y;
				float z4 = X.z;
				float x7 = corner.x;
				float y7 = corner.y;
				float z5 = Y.z;
				float z6 = corner.z;
				float z7 = Z.z;
				center = new global::UnityEngine.Vector3
				{
					x = x7 + x4 * 0.5f + x5 * 0.5f + x6 * 0.5f,
					y = y7 + y4 * 0.5f + y5 * 0.5f + y6 * 0.5f,
					z = z6 + z4 * 0.5f + z5 * 0.5f + z7 * 0.5f
				};
			}

			public void Transform(global::UnityEngine.Matrix4x4 trs)
			{
				global::UnityEngine.Vector3 point = corner;
				global::UnityEngine.Matrix4x4 matrix4x = trs;
				global::UnityEngine.Vector3 vector = matrix4x.MultiplyPoint(point);
				global::UnityEngine.Vector3 x = X;
				corner = vector;
				global::UnityEngine.Vector3 x2 = matrix4x.MultiplyVector(x);
				global::UnityEngine.Vector3 y = Y;
				X = x2;
				global::UnityEngine.Vector3 y2 = matrix4x.MultiplyVector(y);
				global::UnityEngine.Vector3 z = Z;
				Y = y2;
				Z = matrix4x.MultiplyVector(z);
			}

			public override string ToString()
			{
				object[] array = new object[5] { corner, X, Y, Z, null };
				object obj = maxSubdivisionMultiplier;
				if (obj != null)
				{
					array[4] = obj;
					return string.Format("Corner: {0}, X: {1}, Y: {2}, Z: {3}, MaxSubdiv: {4}", array);
				}
				array[4] = obj;
				return string.Format("Corner: {0}, X: {1}, Y: {2}, Z: {3}, MaxSubdiv: {4}", array);
			}

			public bool Equals(Volume other)
			{
				float x = corner.x;
				float y = corner.y;
				float z = corner.z;
				if ((z - other.corner.z) * (z - other.corner.z) + ((x - other.corner.x) * (x - other.corner.x) + (y - other.corner.y) * (y - other.corner.y)) < 9.9999994E-11f)
				{
					float x2 = X.x;
					float y2 = X.y;
					float z2 = X.z;
					if (!((z2 - other.X.z) * (z2 - other.X.z) + ((x2 - other.X.x) * (x2 - other.X.x) + (y2 - other.X.y) * (y2 - other.X.y)) < 9.9999994E-11f))
					{
						return false;
					}
					float x3 = Y.x;
					float y3 = Y.y;
					float z3 = Y.z;
					if (!((z3 - other.Y.z) * (z3 - other.Y.z) + ((x3 - other.Y.x) * (x3 - other.Y.x) + (y3 - other.Y.y) * (y3 - other.Y.y)) < 9.9999994E-11f))
					{
						return false;
					}
					float x4 = Z.x;
					float y4 = Z.y;
					float z4 = Z.z;
					if (!((z4 - other.Z.z) * (z4 - other.Z.z) + ((x4 - other.Z.x) * (x4 - other.Z.x) + (y4 - other.Z.y) * (y4 - other.Z.y)) < 9.9999994E-11f))
					{
						return false;
					}
					if (minSubdivisionMultiplier != other.minSubdivisionMultiplier)
					{
						return false;
					}
					return maxSubdivisionMultiplier == other.maxSubdivisionMultiplier;
				}
				return false;
			}
		}

		internal struct RefVolTransform
		{
			public global::UnityEngine.Vector3 posWS;

			public global::UnityEngine.Quaternion rot;

			public float scale;
		}

		public struct RuntimeResources
		{
			public global::UnityEngine.ComputeBuffer index;

			public global::UnityEngine.ComputeBuffer cellIndices;

			public global::UnityEngine.RenderTexture L0_L1rx;

			public global::UnityEngine.RenderTexture L1_G_ry;

			public global::UnityEngine.RenderTexture L1_B_rz;

			public global::UnityEngine.RenderTexture L2_0;

			public global::UnityEngine.RenderTexture L2_1;

			public global::UnityEngine.RenderTexture L2_2;

			public global::UnityEngine.RenderTexture L2_3;

			public global::UnityEngine.Texture3D Validity;
		}

		public struct ExtraDataActionInput
		{
		}

		private struct InitInfo
		{
			public global::UnityEngine.Vector3Int pendingMinCellPosition;

			public global::UnityEngine.Vector3Int pendingMaxCellPosition;
		}

		internal class CellInstancedDebugProbes
		{
			public global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4[]> probeBuffers;

			public global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4[]> offsetBuffers;

			public global::System.Collections.Generic.List<global::UnityEngine.MaterialPropertyBlock> props;
		}

		private bool m_IsInitialized;

		private bool m_SupportStreaming;

		private RefVolTransform m_Transform;

		private int m_MaxSubdivision;

		private ProbeBrickPool m_Pool;

		private ProbeBrickIndex m_Index;

		private ProbeCellIndices m_CellIndices;

		private ProbeBrickBlendingPool m_BlendingPool;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> m_TmpSrcChunks = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc>();

		private float[] m_PositionOffsets = new float[4];

		private global::UnityEngine.Bounds m_CurrGlobalBounds;

		internal global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.ProbeReferenceVolume.CellInfo> cells = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.ProbeReferenceVolume.CellInfo>();

		private ObjectPool<CellInfo> m_CellInfoPool = new ObjectPool<CellInfo>((CellInfo x) =>
		{
			x.Clear();
		}, null, collectionCheck: false);

		private ObjectPool<BlendingCellInfo> m_BlendingCellInfoPool = new ObjectPool<BlendingCellInfo>((BlendingCellInfo x) =>
		{
			x.Clear();
		}, null, collectionCheck: false);

		private ProbeBrickPool.DataLocation m_TemporaryDataLocation;

		private int m_TemporaryDataLocationMemCost;

		private int m_CurrentProbeVolumeChunkSizeInBricks;

		internal ProbeVolumeSceneData sceneData;

		private global::UnityEngine.Vector3Int minLoadedCellPos;

		private global::UnityEngine.Vector3Int maxLoadedCellPos;

		public global::System.Action<global::UnityEngine.Rendering.ProbeReferenceVolume.ExtraDataActionInput> retrieveExtraDataAction;

		public global::System.Action checksDuringBakeAction;

		private bool m_BricksLoaded;

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset> m_PendingAssetsToBeLoaded;

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset> m_PendingAssetsToBeUnloaded;

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset> m_ActiveAssets;

		private bool m_NeedLoadAsset;

		private bool m_ProbeReferenceVolumeInit;

		private bool m_EnabledBySRP;

		private InitInfo m_PendingInitInfo;

		private bool m_NeedsIndexRebuild;

		private bool m_HasChangedIndex;

		private int m_CBShaderID;

		private int m_NumberOfCellsLoadedPerFrame;

		private int m_NumberOfCellsBlendedPerFrame;

		private float m_TurnoverRate;

		private ProbeVolumeTextureMemoryBudget m_MemoryBudget;

		private ProbeVolumeBlendingTextureMemoryBudget m_BlendingMemoryBudget;

		private ProbeVolumeSHBands m_SHBands;

		private float m_ProbeVolumesWeight;

		internal bool clearAssetsOnVolumeClear;

		internal static string defaultLightingScenario = "Default";

		private static ProbeReferenceVolume _instance = new ProbeReferenceVolume();

		private const int kProbesPerBatch = 511;

		public static readonly string k_DebugPanelName = "Probe Volume";

		private DebugUI.Widget[] m_DebugItems;

		private global::UnityEngine.Mesh m_DebugMesh;

		private global::UnityEngine.Material m_DebugMaterial;

		private global::UnityEngine.Mesh m_DebugOffsetMesh;

		private global::UnityEngine.Material m_DebugOffsetMaterial;

		private global::UnityEngine.Plane[] m_DebugFrustumPlanes;

		private global::UnityEngine.GUIContent[] m_DebugScenarioNames;

		private int[] m_DebugScenarioValues;

		private string m_DebugActiveSceneGUID;

		private string m_DebugActiveScenario;

		private DebugUI.EnumField m_DebugScenarioField;

		internal ProbeVolumeBakingProcessSettings bakingProcessSettings;

		internal global::System.Collections.Generic.Dictionary<global::UnityEngine.Bounds, global::UnityEngine.Rendering.ProbeBrickIndex.Brick[]> realtimeSubdivisionInfo;

		private bool m_MaxSubdivVisualizedIsMaxAvailable;

		private DynamicArray<CellInfo> m_LoadedCells;

		private DynamicArray<CellInfo> m_ToBeLoadedCells;

		private DynamicArray<CellInfo> m_TempCellToLoadList;

		private DynamicArray<CellInfo> m_TempCellToUnloadList;

		private DynamicArray<BlendingCellInfo> m_LoadedBlendingCells;

		private DynamicArray<BlendingCellInfo> m_ToBeLoadedBlendingCells;

		private DynamicArray<BlendingCellInfo> m_TempBlendingCellToLoadList;

		private DynamicArray<BlendingCellInfo> m_TempBlendingCellToUnloadList;

		private global::UnityEngine.Vector3 m_FrozenCameraPosition;

		private bool m_HasRemainingCellsToBlend;

		internal global::UnityEngine.Bounds globalBounds
		{
			get
			{
				return m_CurrGlobalBounds;
			}
			set
			{
				m_CurrGlobalBounds = value;
			}
		}

		public bool isInitialized => m_ProbeReferenceVolumeInit;

		internal bool enabledBySRP => m_EnabledBySRP;

		internal bool hasUnloadedCells => m_ToBeLoadedCells.size != 0;

		internal bool enableScenarioBlending
		{
			get
			{
				if (m_BlendingMemoryBudget != ProbeVolumeBlendingTextureMemoryBudget.None)
				{
					return ProbeBrickBlendingPool.isSupported;
				}
				return false;
			}
		}

		internal int numberOfCellsLoadedPerFrame => m_NumberOfCellsLoadedPerFrame;

		public int numberOfCellsBlendedPerFrame
		{
			get
			{
				return m_NumberOfCellsBlendedPerFrame;
			}
			set
			{
				m_NumberOfCellsBlendedPerFrame = ((value <= 1) ? 1 : value);
			}
		}

		public float turnoverRate
		{
			get
			{
				return m_TurnoverRate;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				m_TurnoverRate = num4;
			}
		}

		public ProbeVolumeSHBands shBands => m_SHBands;

		public string lightingScenario
		{
			get
			{
				return sceneData.lightingScenario;
			}
			set
			{
				sceneData.SetActiveScenario(value);
			}
		}

		public float scenarioBlendingFactor
		{
			get
			{
				return sceneData.scenarioBlendingFactor;
			}
			set
			{
				ProbeVolumeSceneData probeVolumeSceneData = sceneData;
				probeVolumeSceneData.BlendLightingScenario(probeVolumeSceneData.otherScenario, value);
			}
		}

		public ProbeVolumeTextureMemoryBudget memoryBudget => m_MemoryBudget;

		public float probeVolumesWeight
		{
			get
			{
				return m_ProbeVolumesWeight;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				m_ProbeVolumesWeight = num4;
			}
		}

		internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumePerSceneData> perSceneDataList { get; private set; }

		public static ProbeReferenceVolume instance => _instance;

		internal ProbeVolumeDebug probeVolumeDebug { get; }

		public global::UnityEngine.Color[] subdivisionDebugColors { get; }

		public void BlendLightingScenario(string otherScenario, float blendingFactor)
		{
			sceneData.BlendLightingScenario(otherScenario, blendingFactor);
		}

		internal void RegisterPerSceneData(ProbeVolumePerSceneData data)
		{
			if (!perSceneDataList.Contains(data))
			{
				perSceneDataList.Add(data);
			}
		}

		internal void UnregisterPerSceneData(ProbeVolumePerSceneData data)
		{
			perSceneDataList.Remove(data);
		}

		public void Initialize(in ProbeVolumeSystemParameters parameters)
		{
			if (m_IsInitialized)
			{
				global::UnityEngine.Debug.LogError("Probe Volume System has already been initialized.");
				return;
			}
			ProbeVolumeTextureMemoryBudget probeVolumeTextureMemoryBudget = parameters.memoryBudget;
			ProbeVolumeBlendingTextureMemoryBudget blendingMemoryBudget = parameters.blendingMemoryBudget;
			m_MemoryBudget = probeVolumeTextureMemoryBudget;
			m_BlendingMemoryBudget = blendingMemoryBudget;
			ProbeVolumeSHBands sHBands = parameters.shBands;
			m_ProbeVolumesWeight = 1f;
			m_SHBands = sHBands;
			InitializeDebug(in parameters);
			ProbeBrickBlendingPool.Initialize(in parameters);
			InitProbeReferenceVolume(m_MemoryBudget, m_BlendingMemoryBudget, m_SHBands);
			m_IsInitialized = true;
			m_NeedsIndexRebuild = true;
			sceneData = parameters.sceneData;
			bool supportStreaming = parameters.supportStreaming;
			ProbeVolumeSceneData probeVolumeSceneData = sceneData;
			m_EnabledBySRP = true;
			m_SupportStreaming = supportStreaming;
			if (probeVolumeSceneData == null)
			{
				return;
			}
			foreach (ProbeVolumePerSceneData item in _instance.perSceneDataList)
			{
				item.Initialize();
			}
		}

		public void SetEnableStateFromSRP(bool srpEnablesPV)
		{
			m_EnabledBySRP = srpEnablesPV;
		}

		internal void ForceSHBand(ProbeVolumeSHBands shBands)
		{
			if (m_ProbeReferenceVolumeInit)
			{
				CleanupLoadedData();
			}
			ProbeVolumeTextureMemoryBudget probeVolumeTextureMemoryBudget = m_MemoryBudget;
			ProbeVolumeBlendingTextureMemoryBudget blendingMemoryBudget = m_BlendingMemoryBudget;
			m_SHBands = shBands;
			m_ProbeReferenceVolumeInit = false;
			InitProbeReferenceVolume(probeVolumeTextureMemoryBudget, blendingMemoryBudget, shBands);
		}

		public void Cleanup()
		{
			if (m_ProbeReferenceVolumeInit)
			{
				if (m_IsInitialized)
				{
					CleanupLoadedData();
					CleanupDebug();
					m_IsInitialized = false;
				}
				else
				{
					global::UnityEngine.Debug.LogError("Probe Volume System has not been initialized first before calling cleanup.");
				}
			}
		}

		public int GetVideoMemoryCost()
		{
			if (m_ProbeReferenceVolumeInit)
			{
				ProbeBrickPool pool = m_Pool;
				ProbeBrickIndex index = m_Index;
				ProbeCellIndices cellIndices = m_CellIndices;
				ProbeBrickBlendingPool blendingPool = m_BlendingPool;
				int estimatedVMemCost = pool.estimatedVMemCost;
				int estimatedVMemCost2 = index.estimatedVMemCost;
				if (blendingPool == null)
				{
					throw new global::System.NullReferenceException();
				}
				return estimatedVMemCost2 + estimatedVMemCost + cellIndices.estimatedVMemCost + blendingPool.estimatedVMemCost + m_TemporaryDataLocationMemCost;
			}
			return 0;
		}

		private void RemoveCell(Cell cell)
		{
			if (!cells.TryGetValue(cell.index, out var value))
			{
				return;
			}
			int referenceCount = value.referenceCount;
			value.referenceCount = referenceCount + -1;
			if (referenceCount + -1 <= 0)
			{
				bool flag = cells.Remove(cell.index);
				if (value.loaded)
				{
					bool flag2 = m_LoadedCells.Remove(value);
					UnloadCell(value);
				}
				else
				{
					bool flag3 = m_ToBeLoadedCells.Remove(value);
				}
				m_BlendingCellInfoPool.Release(value.blendingCell);
				m_CellInfoPool.Release(value);
			}
		}

		internal void UnloadCell(CellInfo cellInfo)
		{
			if (cellInfo.loaded)
			{
				BlendingCellInfo blendingCell = cellInfo.blendingCell;
				if (blendingCell.blending)
				{
					bool flag = m_LoadedBlendingCells.Remove(blendingCell);
					UnloadBlendingCell(cellInfo.blendingCell);
				}
				else
				{
					bool flag2 = m_ToBeLoadedBlendingCells.Remove(blendingCell);
				}
				int flatIdxInCellIndices = cellInfo.flatIdxInCellIndices;
				if ((uint)flatIdxInCellIndices >> 31 << 31 == 0)
				{
					m_CellIndices.MarkCellAsUnloaded(flatIdxInCellIndices);
				}
				ReleaseBricks(cellInfo);
				cellInfo.debugProbes = null;
				cellInfo.loaded = false;
				cellInfo.updateInfo = default;
				ClearDebugData();
			}
		}

		internal void UnloadBlendingCell(BlendingCellInfo blendingCell)
		{
			if (blendingCell.blending)
			{
				m_BlendingPool.Deallocate(blendingCell.chunkList);
				blendingCell.chunkList.Clear();
				blendingCell.blending = false;
			}
		}

		internal void UnloadAllCells()
		{
			DynamicArray<CellInfo> loadedCells = m_LoadedCells;
			for (int num = 0; num < loadedCells.size; num++)
			{
				UnloadCell(loadedCells[num]);
				loadedCells = m_LoadedCells;
			}
			m_ToBeLoadedCells.AddRange(loadedCells);
			m_LoadedCells.Clear();
		}

		internal void UnloadAllBlendingCells()
		{
			DynamicArray<BlendingCellInfo> loadedBlendingCells = m_LoadedBlendingCells;
			for (int num = 0; num < loadedBlendingCells.size; num++)
			{
				UnloadBlendingCell(loadedBlendingCells[num]);
				loadedBlendingCells = m_LoadedBlendingCells;
			}
			m_ToBeLoadedBlendingCells.AddRange(loadedBlendingCells);
			m_LoadedBlendingCells.Clear();
		}

		private void AddCell(Cell cell, int assetInstanceID)
		{
			if (cells.TryGetValue(cell.index, out var value))
			{
				int referenceCount = value.referenceCount;
				value.referenceCount = referenceCount + 1;
				return;
			}
			CellInfo value2 = m_CellInfoPool.Get();
			value2.cell = cell;
			ProbeCellIndices cellIndices = m_CellIndices;
			int x = cellIndices.GetCellMinPosition().x;
			int y = cellIndices.GetCellMinPosition().y;
			int z = ((global::UnityEngine.Vector3Int)cell.position).z;
			int z2 = cellIndices.GetCellMinPosition().z;
			int x2 = ((global::UnityEngine.Vector3Int)cell.position).x;
			int y2 = ((global::UnityEngine.Vector3Int)cell.position).y;
			int x3 = cellIndices.GetCellIndexDimension().x;
			int y3 = cellIndices.GetCellIndexDimension().y;
			value2.sourceAssetInstanceID = assetInstanceID;
			value2.flatIdxInCellIndices = x2 - x + (y2 - y + (z - z2) * y3) * x3;
			value2.referenceCount = 1;
			cells[cell.index] = value2;
			BlendingCellInfo blendingCellInfo = m_BlendingCellInfoPool.Get();
			blendingCellInfo.cellInfo = value2;
			value2.blendingCell = blendingCellInfo;
			int num = m_ToBeLoadedCells.Add(in value2);
		}

		internal bool LoadCell(CellInfo cellInfo, bool ignoreErrorLog = false)
		{
			if (GetCellIndexUpdate(cellInfo.cell, out var cellUpdateInfo, ignoreErrorLog))
			{
				Cell cell = cellInfo.cell;
				if (cell == null)
				{
					throw new global::System.NullReferenceException();
				}
				int x = ((global::UnityEngine.Vector3Int)minLoadedCellPos).x;
				int y = ((global::UnityEngine.Vector3Int)minLoadedCellPos).y;
				int x2 = ((global::UnityEngine.Vector3Int)cell.position).x;
				int y2 = ((global::UnityEngine.Vector3Int)cell.position).y;
				int z = ((global::UnityEngine.Vector3Int)minLoadedCellPos).z;
				int z2 = ((global::UnityEngine.Vector3Int)cell.position).z;
				minLoadedCellPos = new global::UnityEngine.Vector3Int((int)(((x >= x2) ? ((uint)x2 | ((ulong)(uint)y2 << 32)) : ((uint)x | ((ulong)(uint)y << 32))) & 0xFFFFFFFFL), (int)((long)((y >= y2) ? ((uint)y2) : ((uint)y)) & 0xFFFFFFFFL), (z >= z2) ? z2 : z);
				Cell cell2 = cellInfo.cell;
				int x3 = ((global::UnityEngine.Vector3Int)cell2.position).x;
				int y3 = ((global::UnityEngine.Vector3Int)cell2.position).y;
				int x4 = ((global::UnityEngine.Vector3Int)maxLoadedCellPos).x;
				int y4 = ((global::UnityEngine.Vector3Int)maxLoadedCellPos).y;
				int z3 = ((global::UnityEngine.Vector3Int)cell2.position).z;
				int z4 = ((global::UnityEngine.Vector3Int)maxLoadedCellPos).z;
				maxLoadedCellPos = new global::UnityEngine.Vector3Int((int)(((x4 <= x3) ? ((uint)x3 | ((ulong)(uint)y3 << 32)) : ((uint)x4 | ((ulong)(uint)y4 << 32))) & 0xFFFFFFFFL), (int)((long)((y4 <= y3) ? ((uint)y3) : ((uint)y4)) & 0xFFFFFFFFL), (z4 <= z3) ? z3 : z4);
				return AddBricks(cellInfo, cellUpdateInfo, ignoreErrorLog);
			}
			return false;
		}

		internal void LoadAllCells()
		{
			DynamicArray<CellInfo> loadedCells = m_LoadedCells;
			DynamicArray<CellInfo> toBeLoadedCells = m_ToBeLoadedCells;
			int num = loadedCells.size;
			for (int num2 = 0; num2 < toBeLoadedCells.size; num2++)
			{
				CellInfo value = toBeLoadedCells[num2];
				if (LoadCell(value, ignoreErrorLog: true))
				{
					int num3 = m_LoadedCells.Add(in value);
				}
				toBeLoadedCells = m_ToBeLoadedCells;
			}
			DynamicArray<CellInfo> loadedCells2 = m_LoadedCells;
			while (num < loadedCells2.size)
			{
				bool flag = m_ToBeLoadedCells.Remove(loadedCells2[num]);
				loadedCells2 = m_LoadedCells;
				num++;
			}
		}

		private void RecomputeMinMaxLoadedCellPos()
		{
			global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.ProbeReferenceVolume.CellInfo> dictionary = cells;
			maxLoadedCellPos.y = int.MinValue;
			maxLoadedCellPos.z = int.MinValue;
			minLoadedCellPos = new global::UnityEngine.Vector3Int(int.MaxValue, int.MaxValue, int.MaxValue);
			maxLoadedCellPos.x = int.MinValue;
			foreach (CellInfo value in dictionary.Values)
			{
				if (value.loaded)
				{
					Cell cell = value.cell;
					int x = ((global::UnityEngine.Vector3Int)cell.position).x;
					int y = ((global::UnityEngine.Vector3Int)cell.position).y;
					int x2 = ((global::UnityEngine.Vector3Int)minLoadedCellPos).x;
					int y2 = ((global::UnityEngine.Vector3Int)minLoadedCellPos).y;
					int z = ((global::UnityEngine.Vector3Int)cell.position).z;
					int z2 = ((global::UnityEngine.Vector3Int)minLoadedCellPos).z;
					minLoadedCellPos = new global::UnityEngine.Vector3Int((int)(((x >= x2) ? ((uint)x2 | ((ulong)(uint)y2 << 32)) : ((uint)x | ((ulong)(uint)y << 32))) & 0xFFFFFFFFL), (int)((long)((y >= y2) ? ((uint)y2) : ((uint)y)) & 0xFFFFFFFFL), (z >= z2) ? z2 : z);
					Cell cell2 = value.cell;
					int x3 = ((global::UnityEngine.Vector3Int)cell2.position).x;
					int y3 = ((global::UnityEngine.Vector3Int)cell2.position).y;
					int x4 = ((global::UnityEngine.Vector3Int)maxLoadedCellPos).x;
					int y4 = ((global::UnityEngine.Vector3Int)maxLoadedCellPos).y;
					int z3 = ((global::UnityEngine.Vector3Int)cell2.position).z;
					int z4 = ((global::UnityEngine.Vector3Int)maxLoadedCellPos).z;
					maxLoadedCellPos = new global::UnityEngine.Vector3Int((int)(((x3 <= x4) ? ((uint)x4 | ((ulong)(uint)y4 << 32)) : ((uint)x3 | ((ulong)(uint)y3 << 32))) & 0xFFFFFFFFL), (int)((long)((y3 <= y4) ? ((uint)y4) : ((uint)y3)) & 0xFFFFFFFFL), (z3 <= z4) ? z4 : z3);
				}
			}
		}

		private bool CheckCompatibilityWithCollection(ProbeVolumeAsset asset, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset> collection)
		{
			if (collection.Count >= 1)
			{
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset>.ValueCollection.Enumerator enumerator = collection.Values.GetEnumerator();
				bool flag;
				int num;
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (m_PendingAssetsToBeUnloaded.ContainsKey(enumerator.Current.GetSerializedFullPath()))
							{
								continue;
							}
							flag = enumerator.Current.CompatibleWith(asset);
							num = 5;
							goto IL_013c;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag = false;
							num = 0;
							break;
						}
						throw;
					}
					flag = false;
					num = 2;
					IL_013c:
					enumerator.Dispose();
					break;
				}
				return flag || num != 5;
			}
			return true;
		}

		internal void AddPendingAssetLoading(ProbeVolumeAsset asset)
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset> pendingAssetsToBeLoaded = m_PendingAssetsToBeLoaded;
			string serializedFullPath = asset.GetSerializedFullPath();
			if (pendingAssetsToBeLoaded.ContainsKey(serializedFullPath))
			{
				bool flag = m_PendingAssetsToBeLoaded.Remove(serializedFullPath);
			}
			if (CheckCompatibilityWithCollection(asset, m_ActiveAssets))
			{
				if (CheckCompatibilityWithCollection(asset, m_PendingAssetsToBeLoaded))
				{
					m_PendingAssetsToBeLoaded.Add(serializedFullPath, asset);
					m_NeedLoadAsset = true;
					global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset> pendingAssetsToBeLoaded2 = m_PendingAssetsToBeLoaded;
					if (pendingAssetsToBeLoaded2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int x = global::UnityEngine.Vector3Int.one.x;
					int y = global::UnityEngine.Vector3Int.one.y;
					int z = global::UnityEngine.Vector3Int.one.z;
					global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset>.ValueCollection.Enumerator enumerator = pendingAssetsToBeLoaded2.Values.GetEnumerator();
					int num = x * 10000;
					int num2 = y * 10000;
					int num3 = z * 10000;
					int num4 = x * -10000;
					global::UnityEngine.Vector3Int vector3Int = new global::UnityEngine.Vector3Int(x * 10000, y * 10000, z * 10000);
					global::UnityEngine.Vector3Int vector3Int2 = new global::UnityEngine.Vector3Int(x * -10000, y * -10000, z * -10000);
					ulong num5 = (uint)(x * 10000) | ((ulong)(uint)(y * 10000) << 32);
					ulong num6 = (uint)(x * -10000) | ((ulong)(uint)(y * -10000) << 32);
					int num7 = y * -10000;
					int num8 = z * -10000;
					int num9 = num7;
					long num10 = (long)num6;
					long num11 = (long)num5;
					global::UnityEngine.Vector3Int pendingMaxCellPosition = vector3Int2;
					global::UnityEngine.Vector3Int pendingMinCellPosition = vector3Int;
					int num12 = num4;
					int num13 = num3;
					int num14 = num2;
					int num15 = num;
					bool flag2 = true;
					try
					{
						while (enumerator.MoveNext())
						{
							ProbeVolumeAsset current = enumerator.Current;
							int x2 = ((global::UnityEngine.Vector3Int)current.minCellPosition).x;
							int y2 = ((global::UnityEngine.Vector3Int)current.minCellPosition).y;
							int z2 = ((global::UnityEngine.Vector3Int)current.minCellPosition).z;
							int x3 = ((global::UnityEngine.Vector3Int)current.maxCellPosition).x;
							int y3 = ((global::UnityEngine.Vector3Int)current.maxCellPosition).y;
							int z3 = ((global::UnityEngine.Vector3Int)current.maxCellPosition).z;
							if (flag2)
							{
								m_CurrGlobalBounds = current.globalBounds;
								uint num16 = (uint)(((num15 >= x2) ? ((long)((uint)x2 | ((ulong)(uint)y2 << 32))) : num11) & 0xFFFFFFFFL);
								uint num17 = (uint)((ulong)((num14 >= y2) ? ((uint)y2) : ((uint)num14)) & 0xFFFFFFFFuL);
								int num18 = ((num13 >= z2) ? z2 : num13);
								uint num19 = (uint)(((num12 <= x3) ? ((long)((uint)x3 | ((ulong)(uint)y3 << 32))) : num10) & 0xFFFFFFFFL);
								global::UnityEngine.Vector3Int vector3Int3 = new global::UnityEngine.Vector3Int((int)(((num15 >= x2) ? ((long)((uint)x2 | ((ulong)(uint)y2 << 32))) : num11) & 0xFFFFFFFFL), (int)((long)((num14 >= y2) ? ((uint)y2) : ((uint)num14)) & 0xFFFFFFFFL), (num13 >= z2) ? z2 : num13);
								global::UnityEngine.Vector3Int vector3Int4 = new global::UnityEngine.Vector3Int((int)(((num12 <= x3) ? ((long)((uint)x3 | ((ulong)(uint)y3 << 32))) : num10) & 0xFFFFFFFFL), (int)((long)((num9 <= y3) ? ((uint)y3) : ((uint)num9)) & 0xFFFFFFFFL), (num8 <= z3) ? z3 : num8);
								long num20 = (((num15 >= x2) ? ((long)((uint)x2 | ((ulong)(uint)y2 << 32))) : num11) & 0xFFFFFFFFL) | (((long)((num14 >= y2) ? ((uint)y2) : ((uint)num14)) & 0xFFFFFFFFL) << 32);
								long num21 = (((num12 <= x3) ? ((long)((uint)x3 | ((ulong)(uint)y3 << 32))) : num10) & 0xFFFFFFFFL) | (((long)((num9 <= y3) ? ((uint)y3) : ((uint)num9)) & 0xFFFFFFFFL) << 32);
								uint num22 = (uint)((ulong)((num9 <= y3) ? ((uint)y3) : ((uint)num9)) & 0xFFFFFFFFuL);
								num8 = ((num8 <= z3) ? z3 : num8);
								num9 = (int)num22;
								num10 = num21;
								num11 = num20;
								pendingMaxCellPosition = vector3Int4;
								pendingMinCellPosition = vector3Int3;
								num12 = (int)num19;
								num13 = num18;
								num14 = (int)num17;
								num15 = (int)num16;
								flag2 = false;
							}
							else
							{
								float z4 = ((global::UnityEngine.Bounds)current.globalBounds).center.z;
								float z5 = ((global::UnityEngine.Bounds)current.globalBounds).extents.z;
								float z6 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).center.z;
								float z7 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).extents.z;
								float x4 = ((global::UnityEngine.Bounds)current.globalBounds).center.x;
								float y4 = ((global::UnityEngine.Bounds)current.globalBounds).center.y;
								float x5 = ((global::UnityEngine.Bounds)current.globalBounds).extents.x;
								float y5 = ((global::UnityEngine.Bounds)current.globalBounds).extents.y;
								float x6 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).center.x;
								float y6 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).center.y;
								float x7 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).extents.x;
								float y7 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).extents.y;
								m_CurrGlobalBounds.center = new global::UnityEngine.Vector3
								{
									x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(x4 + x5)) & ~((x4 + x5 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 + x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 + x5) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) > x4 + x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(x4 + x5)) & ~((x4 + x5 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
									y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(y4 + y5)) & ~((y4 + y5 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 + y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 + y5) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) > y4 + y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(y4 + y5)) & ~((y4 + y5 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
									z = ((!(((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f - (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f < z4 + z5)) ? (z4 + z5) : (((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f - (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f)) + (((!((((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f + (((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f) > z4 + z5)) ? (z4 + z5) : ((((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f + (((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f))) - ((!(((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f - (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f < z4 + z5)) ? (z4 + z5) : (((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f - (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f))) * 0.5f
								};
								m_CurrGlobalBounds.extents = new global::UnityEngine.Vector3
								{
									x = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 + x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 + x5) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) > x4 + x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(x4 + x5)) & ~((x4 + x5 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 + x7)) & ((x6 + x7 > x4 - x5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ ((global::System.BitConverter.SingleToInt32Bits(x4 - x5) ^ global::System.BitConverter.SingleToInt32Bits(x6 - x7)) & ((x4 - x5 > x6 - x7) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
									y = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 + y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 + y5) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) > y4 + y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(y4 + y5)) & ~((y4 + y5 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 + y7)) & ((y6 + y7 > y4 - y5) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ ((global::System.BitConverter.SingleToInt32Bits(y4 - y5) ^ global::System.BitConverter.SingleToInt32Bits(y6 - y7)) & ((y4 - y5 > y6 - y7) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
									z = (((!((((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f + (((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f) > z4 + z5)) ? (z4 + z5) : ((((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f + (((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f))) - ((!(((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f - (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f < z4 + z5)) ? (z4 + z5) : (((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7)) + (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f - (((!(z6 + z7 > z4 - z5)) ? (z4 - z5) : (z6 + z7)) - ((!(z6 - z7 < z4 - z5)) ? (z4 - z5) : (z6 - z7))) * 0.5f))) * 0.5f
								};
								uint num23 = (uint)(((num15 >= x2) ? ((long)((uint)x2 | ((ulong)(uint)y2 << 32))) : num11) & 0xFFFFFFFFL);
								uint num24 = (uint)((ulong)((num14 >= y2) ? ((uint)y2) : ((uint)num14)) & 0xFFFFFFFFuL);
								int num25 = ((num13 >= z2) ? z2 : num13);
								uint num26 = (uint)(((num12 <= x3) ? ((long)((uint)x3 | ((ulong)(uint)y3 << 32))) : num10) & 0xFFFFFFFFL);
								global::UnityEngine.Vector3Int vector3Int5 = new global::UnityEngine.Vector3Int((int)(((num15 >= x2) ? ((long)((uint)x2 | ((ulong)(uint)y2 << 32))) : num11) & 0xFFFFFFFFL), (int)((long)((num14 >= y2) ? ((uint)y2) : ((uint)num14)) & 0xFFFFFFFFL), (num13 >= z2) ? z2 : num13);
								global::UnityEngine.Vector3Int vector3Int6 = new global::UnityEngine.Vector3Int((int)(((num12 <= x3) ? ((long)((uint)x3 | ((ulong)(uint)y3 << 32))) : num10) & 0xFFFFFFFFL), (int)((long)((num9 <= y3) ? ((uint)y3) : ((uint)num9)) & 0xFFFFFFFFL), (num8 <= z3) ? z3 : num8);
								long num27 = (((num15 >= x2) ? ((long)((uint)x2 | ((ulong)(uint)y2 << 32))) : num11) & 0xFFFFFFFFL) | (((long)((num14 >= y2) ? ((uint)y2) : ((uint)num14)) & 0xFFFFFFFFL) << 32);
								long num28 = (((num12 <= x3) ? ((long)((uint)x3 | ((ulong)(uint)y3 << 32))) : num10) & 0xFFFFFFFFL) | (((long)((num9 <= y3) ? ((uint)y3) : ((uint)num9)) & 0xFFFFFFFFL) << 32);
								uint num29 = (uint)((ulong)((num9 <= y3) ? ((uint)y3) : ((uint)num9)) & 0xFFFFFFFFuL);
								num8 = ((num8 <= z3) ? z3 : num8);
								num9 = (int)num29;
								num10 = num28;
								num11 = num27;
								pendingMaxCellPosition = vector3Int6;
								pendingMinCellPosition = vector3Int5;
								num12 = (int)num26;
								num13 = num25;
								num14 = (int)num24;
								num15 = (int)num23;
								flag2 = false;
							}
						}
					}
					finally
					{
						enumerator.Dispose();
					}
					foreach (ProbeVolumeAsset value in m_ActiveAssets.Values)
					{
						int x8 = ((global::UnityEngine.Vector3Int)value.minCellPosition).x;
						int y8 = ((global::UnityEngine.Vector3Int)value.minCellPosition).y;
						int z8 = ((global::UnityEngine.Vector3Int)value.minCellPosition).z;
						int x9 = ((global::UnityEngine.Vector3Int)value.maxCellPosition).x;
						int y9 = ((global::UnityEngine.Vector3Int)value.maxCellPosition).y;
						int z9 = ((global::UnityEngine.Vector3Int)value.maxCellPosition).z;
						if (flag2)
						{
							m_CurrGlobalBounds = value.globalBounds;
							uint num30 = (uint)(((num15 >= x8) ? ((long)((uint)x8 | ((ulong)(uint)y8 << 32))) : num11) & 0xFFFFFFFFL);
							uint num31 = (uint)((ulong)((num14 >= y8) ? ((uint)y8) : ((uint)num14)) & 0xFFFFFFFFuL);
							int num32 = ((num13 >= z8) ? z8 : num13);
							uint num33 = (uint)(((num12 <= x9) ? ((long)((uint)x9 | ((ulong)(uint)y9 << 32))) : num10) & 0xFFFFFFFFL);
							global::UnityEngine.Vector3Int vector3Int7 = new global::UnityEngine.Vector3Int((int)(((num15 >= x8) ? ((long)((uint)x8 | ((ulong)(uint)y8 << 32))) : num11) & 0xFFFFFFFFL), (int)((long)((num14 >= y8) ? ((uint)y8) : ((uint)num14)) & 0xFFFFFFFFL), (num13 >= z8) ? z8 : num13);
							global::UnityEngine.Vector3Int vector3Int8 = new global::UnityEngine.Vector3Int((int)(((num12 <= x9) ? ((long)((uint)x9 | ((ulong)(uint)y9 << 32))) : num10) & 0xFFFFFFFFL), (int)((long)((num9 <= y9) ? ((uint)y9) : ((uint)num9)) & 0xFFFFFFFFL), (num8 <= z9) ? z9 : num8);
							long num34 = (((num15 >= x8) ? ((long)((uint)x8 | ((ulong)(uint)y8 << 32))) : num11) & 0xFFFFFFFFL) | (((long)((num14 >= y8) ? ((uint)y8) : ((uint)num14)) & 0xFFFFFFFFL) << 32);
							long num35 = (((num12 <= x9) ? ((long)((uint)x9 | ((ulong)(uint)y9 << 32))) : num10) & 0xFFFFFFFFL) | (((long)((num9 <= y9) ? ((uint)y9) : ((uint)num9)) & 0xFFFFFFFFL) << 32);
							uint num36 = (uint)((ulong)((num9 <= y9) ? ((uint)y9) : ((uint)num9)) & 0xFFFFFFFFuL);
							num8 = ((num8 <= z9) ? z9 : num8);
							num9 = (int)num36;
							num10 = num35;
							num11 = num34;
							pendingMaxCellPosition = vector3Int8;
							pendingMinCellPosition = vector3Int7;
							num12 = (int)num33;
							num13 = num32;
							num14 = (int)num31;
							num15 = (int)num30;
							flag2 = false;
						}
						else
						{
							float z10 = ((global::UnityEngine.Bounds)value.globalBounds).center.z;
							float z11 = ((global::UnityEngine.Bounds)value.globalBounds).extents.z;
							float z12 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).center.z;
							float z13 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).extents.z;
							float x10 = ((global::UnityEngine.Bounds)value.globalBounds).center.x;
							float y10 = ((global::UnityEngine.Bounds)value.globalBounds).center.y;
							float x11 = ((global::UnityEngine.Bounds)value.globalBounds).extents.x;
							float y11 = ((global::UnityEngine.Bounds)value.globalBounds).extents.y;
							float x12 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).center.x;
							float y12 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).center.y;
							float x13 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).extents.x;
							float y13 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).extents.y;
							m_CurrGlobalBounds.center = new global::UnityEngine.Vector3
							{
								x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(x10 + x11)) & ~((x10 + x11 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 + x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 + x11) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) > x10 + x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(x10 + x11)) & ~((x10 + x11 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
								y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(y10 + y11)) & ~((y10 + y11 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 + y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 + y11) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) > y10 + y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(y10 + y11)) & ~((y10 + y11 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
								z = ((!(((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f - (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f < z10 + z11)) ? (z10 + z11) : (((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f - (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f)) + (((!((((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f + (((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f) > z10 + z11)) ? (z10 + z11) : ((((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f + (((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f))) - ((!(((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f - (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f < z10 + z11)) ? (z10 + z11) : (((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f - (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f))) * 0.5f
							};
							m_CurrGlobalBounds.extents = new global::UnityEngine.Vector3
							{
								x = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 + x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 + x11) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) > x10 + x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(x10 + x11)) & ~((x10 + x11 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 + x13)) & ((x12 + x13 > x10 - x11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ ((global::System.BitConverter.SingleToInt32Bits(x10 - x11) ^ global::System.BitConverter.SingleToInt32Bits(x12 - x13)) & ((x10 - x11 > x12 - x13) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
								y = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 + y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 + y11) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) > y10 + y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(y10 + y11)) & ~((y10 + y11 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 + y13)) & ((y12 + y13 > y10 - y11) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ ((global::System.BitConverter.SingleToInt32Bits(y10 - y11) ^ global::System.BitConverter.SingleToInt32Bits(y12 - y13)) & ((y10 - y11 > y12 - y13) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
								z = (((!((((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f + (((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f) > z10 + z11)) ? (z10 + z11) : ((((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f + (((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f))) - ((!(((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f - (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f < z10 + z11)) ? (z10 + z11) : (((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13)) + (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f - (((!(z12 + z13 > z10 - z11)) ? (z10 - z11) : (z12 + z13)) - ((!(z12 - z13 < z10 - z11)) ? (z10 - z11) : (z12 - z13))) * 0.5f))) * 0.5f
							};
							uint num37 = (uint)(((num15 >= x8) ? ((long)((uint)x8 | ((ulong)(uint)y8 << 32))) : num11) & 0xFFFFFFFFL);
							uint num38 = (uint)((ulong)((num14 >= y8) ? ((uint)y8) : ((uint)num14)) & 0xFFFFFFFFuL);
							int num39 = ((num13 >= z8) ? z8 : num13);
							uint num40 = (uint)(((num12 <= x9) ? ((long)((uint)x9 | ((ulong)(uint)y9 << 32))) : num10) & 0xFFFFFFFFL);
							global::UnityEngine.Vector3Int vector3Int9 = new global::UnityEngine.Vector3Int((int)(((num15 >= x8) ? ((long)((uint)x8 | ((ulong)(uint)y8 << 32))) : num11) & 0xFFFFFFFFL), (int)((long)((num14 >= y8) ? ((uint)y8) : ((uint)num14)) & 0xFFFFFFFFL), (num13 >= z8) ? z8 : num13);
							global::UnityEngine.Vector3Int vector3Int10 = new global::UnityEngine.Vector3Int((int)(((num12 <= x9) ? ((long)((uint)x9 | ((ulong)(uint)y9 << 32))) : num10) & 0xFFFFFFFFL), (int)((long)((num9 <= y9) ? ((uint)y9) : ((uint)num9)) & 0xFFFFFFFFL), (num8 <= z9) ? z9 : num8);
							long num41 = (((num15 >= x8) ? ((long)((uint)x8 | ((ulong)(uint)y8 << 32))) : num11) & 0xFFFFFFFFL) | (((long)((num14 >= y8) ? ((uint)y8) : ((uint)num14)) & 0xFFFFFFFFL) << 32);
							long num42 = (((num12 <= x9) ? ((long)((uint)x9 | ((ulong)(uint)y9 << 32))) : num10) & 0xFFFFFFFFL) | (((long)((num9 <= y9) ? ((uint)y9) : ((uint)num9)) & 0xFFFFFFFFL) << 32);
							uint num43 = (uint)((ulong)((num9 <= y9) ? ((uint)y9) : ((uint)num9)) & 0xFFFFFFFFuL);
							num8 = ((num8 <= z9) ? z9 : num8);
							num9 = (int)num43;
							num10 = num42;
							num11 = num41;
							pendingMaxCellPosition = vector3Int10;
							pendingMinCellPosition = vector3Int9;
							num12 = (int)num40;
							num13 = num39;
							num14 = (int)num38;
							num15 = (int)num37;
							flag2 = false;
						}
					}
					ProbeBrickIndex index = m_Index;
					bool needsIndexRebuild = m_NeedsIndexRebuild;
					if (index == null)
					{
						m_NeedsIndexRebuild = (byte)(sbyte)((byte)1 | (byte)((needsIndexRebuild ? 1 : 0) & 1)) != 0;
						m_PendingInitInfo.pendingMinCellPosition = pendingMinCellPosition;
						m_PendingInitInfo.pendingMaxCellPosition = pendingMaxCellPosition;
						return;
					}
					int x14 = ((global::UnityEngine.Vector3Int)m_PendingInitInfo.pendingMinCellPosition).x;
					int y14 = ((global::UnityEngine.Vector3Int)m_PendingInitInfo.pendingMinCellPosition).y;
					if (x14 != num15)
					{
						m_NeedsIndexRebuild = (byte)(sbyte)((byte)1 | (byte)(((needsIndexRebuild && index != null) ? 1 : 0) & 1)) != 0;
						m_PendingInitInfo.pendingMinCellPosition = pendingMinCellPosition;
						m_PendingInitInfo.pendingMaxCellPosition = pendingMaxCellPosition;
						return;
					}
					if (y14 != num14)
					{
						m_NeedsIndexRebuild = (byte)(sbyte)((byte)1 | (byte)(((needsIndexRebuild && index != null) ? 1 : 0) & 1)) != 0;
						m_PendingInitInfo.pendingMinCellPosition = pendingMinCellPosition;
						m_PendingInitInfo.pendingMaxCellPosition = pendingMaxCellPosition;
						return;
					}
					if (((global::UnityEngine.Vector3Int)m_PendingInitInfo.pendingMinCellPosition).z != num13)
					{
						m_NeedsIndexRebuild = (byte)(sbyte)((byte)1 | (byte)(((needsIndexRebuild && index != null) ? 1 : 0) & 1)) != 0;
						m_PendingInitInfo.pendingMinCellPosition = pendingMinCellPosition;
						m_PendingInitInfo.pendingMaxCellPosition = pendingMaxCellPosition;
						return;
					}
					int x15 = ((global::UnityEngine.Vector3Int)m_PendingInitInfo.pendingMaxCellPosition).x;
					int y15 = ((global::UnityEngine.Vector3Int)m_PendingInitInfo.pendingMaxCellPosition).y;
					if (x15 != num12)
					{
						m_NeedsIndexRebuild = (byte)(sbyte)((byte)1 | (byte)(((needsIndexRebuild && index != null) ? 1 : 0) & 1)) != 0;
						m_PendingInitInfo.pendingMinCellPosition = pendingMinCellPosition;
						m_PendingInitInfo.pendingMaxCellPosition = pendingMaxCellPosition;
					}
					else
					{
						m_NeedsIndexRebuild = (y15 != num9) | (((global::UnityEngine.Vector3Int)m_PendingInitInfo.pendingMaxCellPosition).z != num8) | (needsIndexRebuild && index != null);
						m_PendingInitInfo.pendingMinCellPosition = pendingMinCellPosition;
						m_PendingInitInfo.pendingMaxCellPosition = pendingMaxCellPosition;
					}
				}
				else
				{
					global::UnityEngine.Debug.LogError("Trying to load Probe Volume data for a scene that has been baked with different settings from other scenes that are being loaded. Please make sure all loaded scenes are in the same baking set.");
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("Trying to load Probe Volume data for a scene that has been baked with different settings than currently loaded ones. Please make sure all loaded scenes are in the same baking set.");
			}
		}

		internal void AddPendingAssetRemoval(ProbeVolumeAsset asset)
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset> pendingAssetsToBeLoaded = m_PendingAssetsToBeLoaded;
			string serializedFullPath = asset.GetSerializedFullPath();
			if (pendingAssetsToBeLoaded.ContainsKey(serializedFullPath))
			{
				bool flag = m_PendingAssetsToBeLoaded.Remove(serializedFullPath);
			}
			if (m_ActiveAssets.ContainsKey(serializedFullPath))
			{
				m_PendingAssetsToBeUnloaded[serializedFullPath] = asset;
			}
		}

		internal void RemovePendingAsset(ProbeVolumeAsset asset)
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset> activeAssets = m_ActiveAssets;
			string serializedFullPath = asset.GetSerializedFullPath();
			if (activeAssets.ContainsKey(serializedFullPath))
			{
				bool flag = m_ActiveAssets.Remove(serializedFullPath);
			}
			Cell[] array = asset.cells;
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					RemoveCell(array[(nint)num]);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			int instanceID = asset.GetInstanceID();
			DynamicArray<CellInfo> loadedCells = m_LoadedCells;
			int size = loadedCells.size;
			if (size + -1 >= 0)
			{
				int num2 = size + -1;
				while (true)
				{
					if (loadedCells[num2].sourceAssetInstanceID == instanceID)
					{
						DynamicArray<CellInfo> loadedCells2;
						DynamicArray<BlendingCellInfo> dynamicArray;
						if (m_LoadedCells[num2].blendingCell.blending)
						{
							loadedCells2 = m_LoadedCells;
							dynamicArray = m_LoadedBlendingCells;
						}
						else
						{
							loadedCells2 = m_LoadedCells;
							dynamicArray = m_ToBeLoadedBlendingCells;
						}
						bool flag2 = dynamicArray.Remove(loadedCells2[num2].blendingCell);
						m_LoadedCells.RemoveAt(num2);
					}
					if (num2 + -1 < 0)
					{
						break;
					}
					loadedCells = m_LoadedCells;
					if (loadedCells == null)
					{
						throw new global::System.NullReferenceException();
					}
					num2 += -1;
				}
			}
			DynamicArray<CellInfo> toBeLoadedCells = m_ToBeLoadedCells;
			int size2 = toBeLoadedCells.size;
			if (size2 + -1 >= 0)
			{
				int num3 = size2 + -1;
				while (true)
				{
					if (toBeLoadedCells[num3].sourceAssetInstanceID == instanceID)
					{
						m_ToBeLoadedCells.RemoveAt(num3);
					}
					if (num3 + -1 < 0)
					{
						ClearDebugData();
						RecomputeMinMaxLoadedCellPos();
						return;
					}
					toBeLoadedCells = m_ToBeLoadedCells;
					if (toBeLoadedCells == null)
					{
						break;
					}
					num3 += -1;
				}
				throw new global::System.NullReferenceException();
			}
			ClearDebugData();
			RecomputeMinMaxLoadedCellPos();
		}

		private void PerformPendingIndexChangeAndInit()
		{
			bool flag = m_NeedsIndexRebuild;
			if (flag)
			{
				CleanupLoadedData();
				InitProbeReferenceVolume(m_MemoryBudget, m_BlendingMemoryBudget, m_SHBands);
				m_NeedsIndexRebuild = false;
				flag = true;
			}
			m_HasChangedIndex = flag;
		}

		internal void SetMinBrickAndMaxSubdiv(float minBrickSize, int maxSubdiv)
		{
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
			m_Transform = new RefVolTransform
			{
				posWS = zero,
				rot = identity,
				scale = minBrickSize
			};
			SetMaxSubdivision(maxSubdiv);
		}

		private void LoadAsset(ProbeVolumeAsset asset)
		{
			if (asset.m_Version == 5)
			{
				SetMinBrickAndMaxSubdiv(asset.minBrickSize, asset.maxSubdivision);
				int chunkSizeInBricks = asset.chunkSizeInBricks;
				if (chunkSizeInBricks != m_CurrentProbeVolumeChunkSizeInBricks)
				{
					m_CurrentProbeVolumeChunkSizeInBricks = chunkSizeInBricks;
					AllocateTemporaryDataLocation();
				}
				ClearDebugData();
				Cell[] array = asset.cells;
				for (long num = 0L; num < array.Length; num++)
				{
					AddCell(array[(nint)num], asset.GetInstanceID());
					array = asset.cells;
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("Trying to load an asset " + asset.GetSerializedFullPath() + " that has been baked with a previous version of the system. Please re-bake the data.");
			}
		}

		private void PerformPendingLoading()
		{
			if ((m_PendingAssetsToBeLoaded.Count == 0 && m_ActiveAssets.Count == 0) || !m_NeedLoadAsset || !m_ProbeReferenceVolumeInit)
			{
				return;
			}
			m_Pool.EnsureTextureValidity();
			m_BlendingPool.EnsureTextureValidity();
			if (m_HasChangedIndex)
			{
				foreach (ProbeVolumeAsset value in m_ActiveAssets.Values)
				{
					LoadAsset(value);
				}
			}
			foreach (ProbeVolumeAsset value2 in m_PendingAssetsToBeLoaded.Values)
			{
				LoadAsset(value2);
				if (!m_ActiveAssets.ContainsKey(value2.GetSerializedFullPath()))
				{
					m_ActiveAssets.Add(value2.GetSerializedFullPath(), value2);
				}
			}
			m_PendingAssetsToBeLoaded.Clear();
			m_NeedLoadAsset = false;
		}

		private void PerformPendingDeletion()
		{
			if (!m_ProbeReferenceVolumeInit)
			{
				m_PendingAssetsToBeUnloaded.Clear();
			}
			foreach (ProbeVolumeAsset value in m_PendingAssetsToBeUnloaded.Values)
			{
				RemovePendingAsset(value);
			}
			m_PendingAssetsToBeUnloaded.Clear();
		}

		internal int GetNumberOfBricksAtSubdiv(global::UnityEngine.Vector3Int position, int minSubdiv, out global::UnityEngine.Vector3Int minValidLocalIdxAtMaxRes, out global::UnityEngine.Vector3Int sizeOfValidIndicesAtMaxRes)
		{
			minValidLocalIdxAtMaxRes = global::UnityEngine.Vector3Int.zero;
			sizeOfValidIndicesAtMaxRes = global::UnityEngine.Vector3Int.one;
			float num = BrickSize(m_MaxSubdivision + -1);
			float num2 = BrickSize(m_MaxSubdivision + -1);
			float num3 = BrickSize(m_MaxSubdivision + -1);
			int maxSubdivision = m_MaxSubdivision;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float num4 = BrickSize(maxSubdivision + -1);
			float x2 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).center.x;
			float y2 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).center.y;
			float z2 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).center.z;
			float x3 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).extents.x;
			float y3 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).extents.y;
			float z3 = ((global::UnityEngine.Bounds)m_CurrGlobalBounds).extents.z;
			float scale = m_Transform.scale;
			int x4;
			if ((float)global::System.Math.Ceiling((((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f + (((!((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f) < x2 + x3)) ? (x2 + x3) : ((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) - (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (((!((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f) < x2 + x3)) ? (x2 + x3) : ((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) - (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) / scale) == float.PositiveInfinity)
			{
				x4 = int.MinValue;
			}
			else
			{
				float num5 = (float)global::System.Math.Ceiling((((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f + (((!((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f) < x2 + x3)) ? (x2 + x3) : ((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) - (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (((!((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f) < x2 + x3)) ? (x2 + x3) : ((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) - (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) / scale);
				x4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			minValidLocalIdxAtMaxRes.x = x4;
			float scale2 = m_Transform.scale;
			int y4;
			if ((float)global::System.Math.Ceiling((((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f + (((!((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f) < y2 + y3)) ? (y2 + y3) : ((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) - (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (((!((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f) < y2 + y3)) ? (y2 + y3) : ((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) - (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) / scale2) == float.PositiveInfinity)
			{
				y4 = int.MinValue;
			}
			else
			{
				float num6 = (float)global::System.Math.Ceiling((((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f + (((!((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f) < y2 + y3)) ? (y2 + y3) : ((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) - (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (((!((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f) < y2 + y3)) ? (y2 + y3) : ((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) - (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) / scale2);
				y4 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			minValidLocalIdxAtMaxRes.y = y4;
			float scale3 = m_Transform.scale;
			int z4;
			if ((float)global::System.Math.Ceiling((((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f + (((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) / scale3) == float.PositiveInfinity)
			{
				z4 = int.MinValue;
			}
			else
			{
				float num7 = (float)global::System.Math.Ceiling((((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f + (((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) / scale3);
				z4 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
			}
			minValidLocalIdxAtMaxRes.z = z4;
			float scale4 = m_Transform.scale;
			int x5 = minValidLocalIdxAtMaxRes.x;
			int num8;
			if ((float)global::System.Math.Ceiling(((((!((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f) < x2 + x3)) ? (x2 + x3) : ((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) - (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f + (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f + (((!((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f) < x2 + x3)) ? (x2 + x3) : ((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) - (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f) - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) / scale4) == float.PositiveInfinity)
			{
				num8 = -2147483647;
			}
			else
			{
				float num9 = (float)global::System.Math.Ceiling(((((!((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f) < x2 + x3)) ? (x2 + x3) : ((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) - (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f + (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f + (((!((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f) < x2 + x3)) ? (x2 + x3) : ((num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f + (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) - (((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) + (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f > x2 - x3)) ? (x2 - x3) : (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f) - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f + (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f - (num * (float)position.x + x * num4 - (num * (float)position.x + (0f - num * (float)position.x) * 0.5f - (0f - num * (float)position.x) * 0.5f)) * 0.5f)) / scale4);
				num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0) + 1;
			}
			sizeOfValidIndicesAtMaxRes.x = num8 - x5;
			float scale5 = m_Transform.scale;
			int y5 = minValidLocalIdxAtMaxRes.y;
			int num10;
			if ((float)global::System.Math.Ceiling(((((!((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f) < y2 + y3)) ? (y2 + y3) : ((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) - (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f + (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f + (((!((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f) < y2 + y3)) ? (y2 + y3) : ((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) - (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f) - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) / scale5) == float.PositiveInfinity)
			{
				num10 = -2147483647;
			}
			else
			{
				float num11 = (float)global::System.Math.Ceiling(((((!((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f) < y2 + y3)) ? (y2 + y3) : ((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) - (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f + (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f + (((!((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f) < y2 + y3)) ? (y2 + y3) : ((num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f + (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) - (((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) + (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f > y2 - y3)) ? (y2 - y3) : (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f) - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f + (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f - (num2 * (float)position.y + y * num4 - (num2 * (float)position.y + (0f - num2 * (float)position.y) * 0.5f - (0f - num2 * (float)position.y) * 0.5f)) * 0.5f)) / scale5);
				num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) + 1;
			}
			sizeOfValidIndicesAtMaxRes.y = num10 - y5;
			float scale6 = m_Transform.scale;
			int z5 = minValidLocalIdxAtMaxRes.z;
			int num12;
			if ((float)global::System.Math.Ceiling(((((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f + (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f + (((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f) - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) / scale6) == float.PositiveInfinity)
			{
				num12 = int.MinValue;
			}
			else
			{
				float num13 = (float)global::System.Math.Ceiling(((((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f + (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f + (((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f) - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) / scale6);
				num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
			}
			sizeOfValidIndicesAtMaxRes.z = num12 - z5 + 1;
			int x6 = sizeOfValidIndicesAtMaxRes.x;
			int y6 = sizeOfValidIndicesAtMaxRes.y;
			float num14 = global::ReSekai.Decompiler.NativeImports.powf(3f, minSubdiv);
			int num15 = y6;
			int num16;
			if (num14 == float.PositiveInfinity)
			{
				num16 = int.MinValue;
			}
			else
			{
				float num17 = num14;
				num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
			}
			int num18 = num16;
			int num19 = num15;
			uint num20 = num18 switch
			{
				0 => 0u, 
				-1 => (uint)(-num19), 
				_ => (uint)(num19 / num18), 
			};
			int num21 = x6;
			int num22;
			if (num14 == float.PositiveInfinity)
			{
				num22 = int.MinValue;
			}
			else
			{
				float num23 = num14;
				num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
			}
			int num24 = num22;
			int num25 = num21;
			uint num26 = num20 * (uint)(num24 switch
			{
				0 => 0, 
				-1 => -num25, 
				_ => num25 / num24, 
			});
			int num27;
			if ((float)global::System.Math.Ceiling(((((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f + (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f + (((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f) - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) / scale6) == float.PositiveInfinity)
			{
				num27 = int.MinValue;
			}
			else
			{
				float num28 = (float)global::System.Math.Ceiling(((((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f + (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f + (((!((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f) < z2 + z3)) ? (z2 + z3) : ((num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f + (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) - (((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) + (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f - (0f - ((!(num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f > z2 - z3)) ? (z2 - z3) : (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f))) * 0.5f)) * 0.5f) - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f + (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f - (num3 * (float)position.z + z * num4 - (num3 * (float)position.z + (0f - num3 * (float)position.z) * 0.5f - (0f - num3 * (float)position.z) * 0.5f)) * 0.5f)) / scale6);
				num27 = ((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0);
			}
			int num29 = num27 - z5 + 1;
			int num30;
			if (num14 == float.PositiveInfinity)
			{
				num30 = int.MinValue;
			}
			else
			{
				float num31 = num14;
				num30 = ((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0);
			}
			int num32 = num30;
			int num33 = num29;
			return (int)num26 * num32 switch
			{
				0 => 0, 
				-1 => -num33, 
				_ => num33 / num32, 
			};
		}

		private bool GetCellIndexUpdate(Cell cell, out ProbeBrickIndex.CellIndexUpdateInfo cellUpdateInfo, bool ignoreErrorLog)
		{
			cellUpdateInfo = default;
			int numberOfBricksAtSubdiv = GetNumberOfBricksAtSubdiv(cell.position, cell.minSubdiv, out var minValidLocalIdxAtMaxRes, out var sizeOfValidIndicesAtMaxRes);
			int x = ((global::UnityEngine.Vector3Int)cell.position).x;
			int y = ((global::UnityEngine.Vector3Int)cell.position).y;
			int z = ((global::UnityEngine.Vector3Int)cell.position).z;
			float num = global::ReSekai.Decompiler.NativeImports.powf(3f, m_MaxSubdivision + -1);
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int x2 = num2 * x;
			int num4;
			if (num == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = num;
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int y2 = num4 * y;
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
			cellUpdateInfo.cellPositionInBricksAtMaxRes = new global::UnityEngine.Vector3Int(x2, y2, num6 * z);
			cellUpdateInfo.minSubdivInCell = cell.minSubdiv;
			cellUpdateInfo.minValidBrickIndexForCellAtMaxRes = minValidLocalIdxAtMaxRes;
			cellUpdateInfo.maxValidBrickIndexForCellAtMaxResPlusOne = new global::UnityEngine.Vector3Int(minValidLocalIdxAtMaxRes.x + sizeOfValidIndicesAtMaxRes.x, minValidLocalIdxAtMaxRes.y + sizeOfValidIndicesAtMaxRes.y, minValidLocalIdxAtMaxRes.z + sizeOfValidIndicesAtMaxRes.z);
			return m_Index.AssignIndexChunksToCell(numberOfBricksAtSubdiv, ref cellUpdateInfo, ignoreErrorLog);
		}

		public void PerformPendingOperations()
		{
			PerformPendingDeletion();
			PerformPendingIndexChangeAndInit();
			PerformPendingLoading();
		}

		private void InitProbeReferenceVolume(ProbeVolumeTextureMemoryBudget memoryBudget, ProbeVolumeBlendingTextureMemoryBudget blendingMemoryBudget, ProbeVolumeSHBands shBands)
		{
			if (!m_ProbeReferenceVolumeInit)
			{
				global::UnityEngine.Vector3Int pendingMaxCellPosition = m_PendingInitInfo.pendingMaxCellPosition;
				global::UnityEngine.Vector3Int pendingMinCellPosition = m_PendingInitInfo.pendingMinCellPosition;
				m_Pool = new ProbeBrickPool(memoryBudget, shBands);
				m_BlendingPool = new ProbeBrickBlendingPool(blendingMemoryBudget, shBands);
				m_Index = new ProbeBrickIndex(memoryBudget);
				float num = global::ReSekai.Decompiler.NativeImports.powf(3f, m_MaxSubdivision + -1);
				int cellSizeInMinBricks;
				if (num == float.PositiveInfinity)
				{
					cellSizeInMinBricks = int.MinValue;
				}
				else
				{
					float num2 = num;
					cellSizeInMinBricks = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				m_CellIndices = new ProbeCellIndices(pendingMinCellPosition, pendingMaxCellPosition, cellSizeInMinBricks);
				if (m_CurrentProbeVolumeChunkSizeInBricks != 0)
				{
					AllocateTemporaryDataLocation();
				}
				float[] positionOffsets = m_PositionOffsets;
				int num3 = positionOffsets.Length;
				positionOffsets[0] = 0f;
				positionOffsets[1] = 1f / 3f;
				positionOffsets[2] = 2f / 3f;
				positionOffsets[num3 + -1] = 1f;
				m_ProbeReferenceVolumeInit = true;
				ClearDebugData();
				m_NeedLoadAsset = true;
			}
		}

		private void AllocateTemporaryDataLocation()
		{
			m_TemporaryDataLocation.Cleanup();
			m_TemporaryDataLocation = ProbeBrickPool.CreateDataLocation((m_CurrentProbeVolumeChunkSizeInBricks & 0x3FFFFFF) << 6, compressed: false, m_SHBands, "APV_Intermediate", allocateRendertexture: false, allocateValidityData: true, out m_TemporaryDataLocationMemCost);
		}

		private ProbeReferenceVolume()
		{
			maxLoadedCellPos.y = int.MinValue;
			maxLoadedCellPos.z = int.MinValue;
			minLoadedCellPos = new global::UnityEngine.Vector3Int(int.MaxValue, int.MaxValue, int.MaxValue);
			maxLoadedCellPos.x = int.MinValue;
			m_PendingAssetsToBeLoaded = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset>();
			m_PendingAssetsToBeUnloaded = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset>();
			m_ActiveAssets = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Rendering.ProbeVolumeAsset>();
			m_CBShaderID = global::UnityEngine.Shader.PropertyToID("ShaderVariablesProbeVolumes");
			m_NumberOfCellsLoadedPerFrame = 2;
			m_NumberOfCellsBlendedPerFrame = 10000;
			m_TurnoverRate = 0.1f;
			perSceneDataList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeVolumePerSceneData>();
			probeVolumeDebug = new ProbeVolumeDebug();
			subdivisionDebugColors = new global::UnityEngine.Color[7];
			m_DebugFrustumPlanes = new global::UnityEngine.Plane[6];
			m_DebugScenarioNames = new global::UnityEngine.GUIContent[0];
			m_DebugScenarioValues = new int[0];
			realtimeSubdivisionInfo = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Bounds, global::UnityEngine.Rendering.ProbeBrickIndex.Brick[]>();
			m_LoadedCells = new DynamicArray<CellInfo>();
			m_ToBeLoadedCells = new DynamicArray<CellInfo>();
			m_TempCellToLoadList = new DynamicArray<CellInfo>();
			m_TempCellToUnloadList = new DynamicArray<CellInfo>();
			m_LoadedBlendingCells = new DynamicArray<BlendingCellInfo>();
			m_ToBeLoadedBlendingCells = new DynamicArray<BlendingCellInfo>();
			m_TempBlendingCellToLoadList = new DynamicArray<BlendingCellInfo>();
			m_TempBlendingCellToUnloadList = new DynamicArray<BlendingCellInfo>();
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			m_Transform.posWS = zero;
			global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
			m_Transform.scale = 1f;
			m_Transform.rot = identity;
		}

		public RuntimeResources GetRuntimeResources()
		{
			global::UnityEngine.Texture3D validity;
			global::UnityEngine.RenderTexture l2_5;
			global::UnityEngine.RenderTexture l2_6;
			global::UnityEngine.RenderTexture l2_7;
			global::UnityEngine.RenderTexture l2_8;
			global::UnityEngine.RenderTexture l1_B_rz2;
			global::UnityEngine.RenderTexture l1_G_ry2;
			global::UnityEngine.RenderTexture l0_L1rx2;
			global::UnityEngine.ComputeBuffer cellIndices2;
			global::UnityEngine.ComputeBuffer index3;
			if (m_ProbeReferenceVolumeInit)
			{
				ProbeBrickIndex index = m_Index;
				RuntimeResources rr = default;
				index.GetRuntimeResources(ref rr);
				m_CellIndices.GetRuntimeResources(ref rr);
				m_Pool.GetRuntimeResources(ref rr);
				global::UnityEngine.ComputeBuffer index2 = rr.index;
				global::UnityEngine.ComputeBuffer cellIndices = rr.cellIndices;
				global::UnityEngine.RenderTexture l0_L1rx = rr.L0_L1rx;
				global::UnityEngine.RenderTexture l1_G_ry = rr.L1_G_ry;
				global::UnityEngine.RenderTexture l1_B_rz = rr.L1_B_rz;
				global::UnityEngine.RenderTexture l2_ = rr.L2_0;
				global::UnityEngine.RenderTexture l2_2 = rr.L2_1;
				global::UnityEngine.RenderTexture l2_3 = rr.L2_2;
				global::UnityEngine.RenderTexture l2_4 = rr.L2_3;
				validity = rr.Validity;
				l2_5 = l2_4;
				l2_6 = l2_3;
				l2_7 = l2_2;
				l2_8 = l2_;
				l1_B_rz2 = l1_B_rz;
				l1_G_ry2 = l1_G_ry;
				l0_L1rx2 = l0_L1rx;
				cellIndices2 = cellIndices;
				index3 = index2;
			}
			else
			{
				index3 = null;
				cellIndices2 = null;
				l0_L1rx2 = null;
				l1_G_ry2 = null;
				l1_B_rz2 = null;
				l2_8 = null;
				l2_7 = null;
				l2_6 = null;
				l2_5 = null;
				validity = null;
			}
			return new RuntimeResources
			{
				index = index3,
				cellIndices = cellIndices2,
				L0_L1rx = l0_L1rx2,
				L1_G_ry = l1_G_ry2,
				L1_B_rz = l1_B_rz2,
				L2_0 = l2_8,
				L2_1 = l2_7,
				L2_2 = l2_6,
				L2_3 = l2_5,
				Validity = validity
			};
		}

		internal void SetTRS(global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, float minBrickSize)
		{
			m_Transform = new RefVolTransform
			{
				posWS = position,
				rot = rotation,
				scale = minBrickSize
			};
		}

		internal void SetMaxSubdivision(int maxSubdivision)
		{
			m_MaxSubdivision = global::System.Math.Min(maxSubdivision, 7);
		}

		internal static int CellSize(int subdivisionLevel)
		{
			float num = global::ReSekai.Decompiler.NativeImports.powf(3f, subdivisionLevel);
			int result;
			if (num == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num2 = num;
				result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			return result;
		}

		internal float BrickSize(int subdivisionLevel)
		{
			float scale = m_Transform.scale;
			float num = global::ReSekai.Decompiler.NativeImports.powf(3f, subdivisionLevel);
			float num2;
			if (num == float.PositiveInfinity)
			{
				num2 = -2.1474836E+09f;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			return num2 * scale;
		}

		internal float MinBrickSize()
		{
			return m_Transform.scale;
		}

		internal float MaxBrickSize()
		{
			return BrickSize(m_MaxSubdivision + -1);
		}

		internal RefVolTransform GetTransform()
		{
			return m_Transform;
		}

		internal int GetMaxSubdivision()
		{
			return m_MaxSubdivision;
		}

		internal int GetMaxSubdivision(float multiplier)
		{
			int maxSubdivision = m_MaxSubdivision;
			int result;
			if ((float)global::System.Math.Ceiling((float)maxSubdivision * multiplier) == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Ceiling((float)maxSubdivision * multiplier);
				result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			return result;
		}

		internal float GetDistanceBetweenProbes(int subdivisionLevel)
		{
			return BrickSize(subdivisionLevel) / 3f;
		}

		internal float MinDistanceBetweenProbes()
		{
			return BrickSize(0) / 3f;
		}

		public bool DataHasBeenLoaded()
		{
			return m_BricksLoaded;
		}

		internal void Clear()
		{
			if (m_ProbeReferenceVolumeInit)
			{
				UnloadAllCells();
				m_Pool.Clear();
				m_BlendingPool.Clear();
				m_Index.Clear();
				cells.Clear();
			}
			if (clearAssetsOnVolumeClear)
			{
				m_PendingAssetsToBeLoaded.Clear();
				m_ActiveAssets.Clear();
			}
		}

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> GetSourceLocations(int count, int chunkSize, ProbeBrickPool.DataLocation dataLoc)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> tmpSrcChunks = m_TmpSrcChunks;
			ProbeBrickPool.BrickChunkAlloc item = default;
			tmpSrcChunks.Clear();
			tmpSrcChunks.Add(item);
			if (count >= 2)
			{
				int num = 0;
				int num2 = count + -1;
				int num3 = 0;
				int num4 = 0;
				while (true)
				{
					int num5 = num + ((chunkSize & 0x3FFFFFFF) << 2);
					if (num5 < dataLoc.width)
					{
						num = num5;
					}
					else
					{
						int num6 = ((num3 + 4 < dataLoc.height) ? (num3 + 4) : 0);
						num4 = ((num3 + 4 >= dataLoc.height) ? (num4 + 4) : num4);
						num3 = num6;
						num = 0;
					}
					m_TmpSrcChunks.Add(new ProbeBrickPool.BrickChunkAlloc
					{
						x = num,
						y = num3,
						z = num4
					});
					if (num2 == 1)
					{
						break;
					}
					num2 += -1;
				}
				return m_TmpSrcChunks;
			}
			return m_TmpSrcChunks;
		}

		private void UpdatePool(global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList, Cell.PerScenarioData data, global::Unity.Collections.NativeArray<byte> validityNeighMaskData, int chunkIndex, int poolIndex)
		{
			global::UnityEngine.Texture texL0_L1rx = m_TemporaryDataLocation.TexL0_L1rx;
			int currentProbeVolumeChunkSizeInBricks = m_CurrentProbeVolumeChunkSizeInBricks;
			int num = (currentProbeVolumeChunkSizeInBricks & 0xFFFFFF) << 8;
			int start = num * chunkIndex;
			(texL0_L1rx as global::UnityEngine.Texture3D).SetPixelData(data.shL0L1RxData.GetSubArray(start, num), 0);
			(m_TemporaryDataLocation.TexL0_L1rx as global::UnityEngine.Texture3D).Apply(updateMipmaps: false);
			(m_TemporaryDataLocation.TexL1_G_ry as global::UnityEngine.Texture3D).SetPixelData(data.shL1GL1RyData.GetSubArray(start, num), 0);
			(m_TemporaryDataLocation.TexL1_G_ry as global::UnityEngine.Texture3D).Apply(updateMipmaps: false);
			(m_TemporaryDataLocation.TexL1_B_rz as global::UnityEngine.Texture3D).SetPixelData(data.shL1BL1RzData.GetSubArray(start, num), 0);
			(m_TemporaryDataLocation.TexL1_B_rz as global::UnityEngine.Texture3D).Apply(updateMipmaps: false);
			if (poolIndex == -1)
			{
				m_TemporaryDataLocation.TexValidity.SetPixelData(((global::Unity.Collections.NativeArray<byte>)validityNeighMaskData).GetSubArray(((currentProbeVolumeChunkSizeInBricks & 0x3FFFFFF) << 6) * chunkIndex, (currentProbeVolumeChunkSizeInBricks & 0x3FFFFFF) << 6), 0);
				m_TemporaryDataLocation.TexValidity.Apply(updateMipmaps: false);
			}
			if (m_SHBands == ProbeVolumeSHBands.SphericalHarmonicsL2)
			{
				int num2 = (currentProbeVolumeChunkSizeInBricks & 0xFFFFFF) << 8;
				int start2 = num2 * chunkIndex;
				(m_TemporaryDataLocation.TexL2_0 as global::UnityEngine.Texture3D).SetPixelData(data.shL2Data_0.GetSubArray(start2, num2), 0);
				(m_TemporaryDataLocation.TexL2_0 as global::UnityEngine.Texture3D).Apply(updateMipmaps: false);
				(m_TemporaryDataLocation.TexL2_1 as global::UnityEngine.Texture3D).SetPixelData(data.shL2Data_1.GetSubArray(start2, num2), 0);
				(m_TemporaryDataLocation.TexL2_1 as global::UnityEngine.Texture3D).Apply(updateMipmaps: false);
				(m_TemporaryDataLocation.TexL2_2 as global::UnityEngine.Texture3D).SetPixelData(data.shL2Data_2.GetSubArray(start2, num2), 0);
				(m_TemporaryDataLocation.TexL2_2 as global::UnityEngine.Texture3D).Apply(updateMipmaps: false);
				(m_TemporaryDataLocation.TexL2_3 as global::UnityEngine.Texture3D).SetPixelData(data.shL2Data_3.GetSubArray(start2, num2), 0);
				(m_TemporaryDataLocation.TexL2_3 as global::UnityEngine.Texture3D).Apply(updateMipmaps: false);
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> sourceLocations = GetSourceLocations(1, m_CurrentProbeVolumeChunkSizeInBricks, m_TemporaryDataLocation);
			if (poolIndex != -1)
			{
				m_BlendingPool.Update(m_TemporaryDataLocation, sourceLocations, chunkList, chunkIndex, m_SHBands, poolIndex);
			}
			else
			{
				m_Pool.Update(m_TemporaryDataLocation, sourceLocations, chunkList, chunkIndex, m_SHBands);
			}
		}

		private void UpdatePoolValidity(global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList, Cell.PerScenarioData data, global::Unity.Collections.NativeArray<byte> validityNeighMaskData, int chunkIndex)
		{
			int currentProbeVolumeChunkSizeInBricks = m_CurrentProbeVolumeChunkSizeInBricks;
			m_TemporaryDataLocation.TexValidity.SetPixelData(((global::Unity.Collections.NativeArray<byte>)validityNeighMaskData).GetSubArray(((currentProbeVolumeChunkSizeInBricks & 0x3FFFFFF) << 6) * chunkIndex, (currentProbeVolumeChunkSizeInBricks & 0x3FFFFFF) << 6), 0);
			m_TemporaryDataLocation.TexValidity.Apply(updateMipmaps: false);
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> sourceLocations = GetSourceLocations(1, m_CurrentProbeVolumeChunkSizeInBricks, m_TemporaryDataLocation);
			m_Pool.UpdateValidity(m_TemporaryDataLocation, sourceLocations, chunkList, chunkIndex);
		}

		private bool AddBlendingBricks(BlendingCellInfo blendingCell)
		{
			global::System.IntPtr intPtr = global::Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.CreateMarker("AddBlendingBricks", 1, global::Unity.Profiling.LowLevel.MarkerFlags.Default, 0);
			if (intPtr != (nint)0)
			{
				global::Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.BeginSample(intPtr);
			}
			global::System.Exception ex2;
			bool result;
			try
			{
				CellInfo cellInfo = blendingCell.cellInfo;
				string otherScenario = sceneData.otherScenario;
				Cell cell = cellInfo.cell;
				int num;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkListHolder = default;
				ref global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList = ref chunkListHolder;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList2Holder = default;
				ref global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList2 = ref chunkList2Holder;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList3Holder = default;
				ref global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList3 = ref chunkList3Holder;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> referenceHolder = default;
				ref global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> reference = ref referenceHolder;
				if (otherScenario == null)
				{
					chunkList = ref cellInfo.chunkList;
					num = 0;
					reference = ref chunkList;
				}
				else
				{
					if (!cell.hasTwoScenarios)
					{
						chunkList2 = ref cellInfo.chunkList;
						num = 0;
						reference = ref chunkList2;
						goto IL_016f;
					}
					if (m_BlendingPool.Allocate(cell.shChunkCount, blendingCell.chunkList))
					{
						chunkList3 = ref blendingCell.chunkList;
						num = 1;
						reference = ref chunkList3;
						goto IL_016f;
					}
					goto end_IL_0053;
				}
				IL_016f:
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> list = reference;
				CellInfo cellInfo2 = blendingCell.cellInfo;
				bool indexUpdated = cellInfo2.indexUpdated;
				int count = list.Count;
				if (!indexUpdated)
				{
					UpdateCellIndex(cellInfo2);
					if (count >= 1)
					{
						int num2 = 0;
						while (true)
						{
							UpdatePoolValidity(list, default, cell.validityNeighMaskData, num2);
							if (count == num2 + 1)
							{
								break;
							}
							num2++;
						}
					}
				}
				if (num != 0)
				{
					if (count >= 1)
					{
						int num3 = 0;
						while (true)
						{
							UpdatePool(list, cell.scenario0, cell.validityNeighMaskData, num3, 0);
							UpdatePool(list, cell.scenario1, cell.validityNeighMaskData, num3, 1);
							if (count == num3 + 1)
							{
								break;
							}
							num3++;
						}
					}
				}
				else
				{
					ProbeVolumeSceneData probeVolumeSceneData = sceneData;
					if (blendingCell.blendingFactor != probeVolumeSceneData.scenarioBlendingFactor && count >= 1)
					{
						int num4 = 0;
						while (true)
						{
							UpdatePool(list, cell.scenario0, cell.validityNeighMaskData, num4, -1);
							if (count == num4 + 1)
							{
								break;
							}
							num4++;
						}
					}
				}
				goto IL_0448;
				end_IL_0053:;
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				result = false;
				goto IL_046a;
			}
			ex2 = null;
			result = false;
			goto IL_046a;
			IL_0448:
			blendingCell.blending = true;
			ex2 = null;
			result = true;
			IL_046a:
			if (intPtr != (nint)0)
			{
				global::Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.EndSample(intPtr);
			}
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
		}

		private bool AddBricks(CellInfo cellInfo, ProbeBrickIndex.CellIndexUpdateInfo cellUpdateInfo, bool ignoreErrorLog)
		{
			global::System.IntPtr intPtr = global::Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.CreateMarker("AddBricks", 1, global::Unity.Profiling.LowLevel.MarkerFlags.Default, 0);
			if (intPtr != (nint)0)
			{
				global::Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.BeginSample(intPtr);
			}
			try
			{
				Cell cell = cellInfo.cell;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList = cellInfo.chunkList;
				if (chunkList == null)
				{
					throw new global::System.NullReferenceException();
				}
				int length = cell.bricks.Length;
				int currentProbeVolumeChunkSizeInBricks = m_CurrentProbeVolumeChunkSizeInBricks;
				chunkList.Clear();
				ProbeBrickPool pool = m_Pool;
				if (pool == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num = length + currentProbeVolumeChunkSizeInBricks + -1;
				int num2 = currentProbeVolumeChunkSizeInBricks;
				int num3 = num;
				if (!pool.Allocate(num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				}, chunkList, ignoreErrorLog))
				{
					return false;
				}
				if (enableScenarioBlending)
				{
					int num4 = m_ToBeLoadedBlendingCells.Add(in cellInfo.blendingCell);
				}
				cellInfo.tempUpdateInfo = cellUpdateInfo;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList2;
				int num5;
				if (enableScenarioBlending)
				{
					if (sceneData.scenarioBlendingFactor == 0f)
					{
						chunkList2 = cellInfo.chunkList;
						num5 = 0;
					}
					else
					{
						if (cell.hasTwoScenarios)
						{
							if (enableScenarioBlending)
							{
								cellInfo.blendingCell.Prioritize();
								m_HasRemainingCellsToBlend = true;
								cellInfo.indexUpdated = false;
							}
							goto IL_03a2;
						}
						chunkList2 = cellInfo.chunkList;
						num5 = 0;
					}
				}
				else
				{
					chunkList2 = cellInfo.chunkList;
					num5 = 0;
				}
				while (num5 < chunkList2.Count)
				{
					UpdatePool(chunkList2, cell.scenario0, cell.validityNeighMaskData, num5, -1);
					chunkList2 = cellInfo.chunkList;
					num5++;
				}
				UpdateCellIndex(cellInfo);
				cellInfo.blendingCell.blendingFactor = 0f;
				IL_03a2:
				cellInfo.loaded = true;
				ClearDebugData();
				return true;
			}
			finally
			{
				if (intPtr != (nint)0)
				{
					global::Unity.Profiling.LowLevel.Unsafe.ProfilerUnsafeUtility.EndSample(intPtr);
				}
			}
		}

		private void UpdateCellIndex(CellInfo cellInfo)
		{
			cellInfo.indexUpdated = true;
			m_BricksLoaded = true;
			Cell cell = cellInfo.cell;
			ProbeBrickIndex.CellIndexUpdateInfo tempUpdateInfo = cellInfo.tempUpdateInfo;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.ProbeBrickIndex.Brick> bricks = cell.bricks;
			ProbeBrickPool pool = m_Pool;
			m_Index.AddBricks(cell, bricks, cellInfo.chunkList, m_CurrentProbeVolumeChunkSizeInBricks, pool.m_Pool.width, pool.m_Pool.height, tempUpdateInfo);
			int flatIdxInCellIndices = cellInfo.flatIdxInCellIndices;
			cellInfo.updateInfo = tempUpdateInfo;
			m_CellIndices.UpdateCell(flatIdxInCellIndices, tempUpdateInfo);
		}

		private void ReleaseBricks(CellInfo cellInfo)
		{
			if (cellInfo.chunkList.Count != 0)
			{
				m_Index.RemoveBricks(cellInfo);
				m_Pool.Deallocate(cellInfo.chunkList);
				cellInfo.chunkList.Clear();
			}
			else
			{
				global::UnityEngine.Debug.Log("Tried to release bricks from an empty Cell.");
			}
		}

		public void UpdateConstantBuffer(CommandBuffer cmd, ProbeVolumeShadingParameters parameters)
		{
			float y;
			float x;
			if (!parameters.scaleBiasByMinDistanceBetweenProbes)
			{
				float normalBias = parameters.normalBias;
				y = parameters.viewBias;
				x = normalBias;
			}
			else
			{
				float num = BrickSize(0);
				float num2 = BrickSize(0);
				float num3 = parameters.normalBias * (num / 3f);
				y = parameters.viewBias * (num2 / 3f);
				x = num3;
			}
			ProbeCellIndices cellIndices = m_CellIndices;
			ProbeBrickPool pool = m_Pool;
			if (pool == null)
			{
				throw new global::System.NullReferenceException();
			}
			int maxSubdivision = m_MaxSubdivision;
			int x2 = cellIndices.GetCellIndexDimension().x;
			int y2 = cellIndices.GetCellIndexDimension().y;
			int x3 = cellIndices.GetCellMinPosition().x;
			int y3 = cellIndices.GetCellMinPosition().y;
			int width = pool.m_Pool.width;
			int height = pool.m_Pool.height;
			float num4 = global::ReSekai.Decompiler.NativeImports.powf(3f, maxSubdivision + -1);
			float scale = m_Transform.scale;
			int z = cellIndices.GetCellIndexDimension().z;
			int z2 = cellIndices.GetCellMinPosition().z;
			int depth = pool.m_Pool.depth;
			float w = BrickSize(maxSubdivision + -1);
			int x4 = ((global::UnityEngine.Vector3Int)minLoadedCellPos).x;
			int y4 = ((global::UnityEngine.Vector3Int)minLoadedCellPos).y;
			int z3 = ((global::UnityEngine.Vector3Int)minLoadedCellPos).z;
			int x5 = ((global::UnityEngine.Vector3Int)maxLoadedCellPos).x;
			int y5 = ((global::UnityEngine.Vector3Int)maxLoadedCellPos).y;
			int z4 = ((global::UnityEngine.Vector3Int)maxLoadedCellPos).z;
			int cBShaderID = m_CBShaderID;
			ShaderVariablesProbeVolumes shaderVariablesProbeVolumes = new ShaderVariablesProbeVolumes
			{
				_PoolDim_CellInMeters = 
				{
					x = width,
					y = height,
					z = depth,
					w = w
				},
				_MinCellPos_Noise = 
				{
					x = x3,
					y = y3,
					z = z2,
					w = parameters.samplingNoise
				},
				_IndicesDim_IndexChunkSize = 
				{
					x = x2,
					y = y2,
					z = z,
					w = 243f
				},
				_Biases_CellInMinBrick_MinBrickSize = 
				{
					x = x,
					y = y
				}
			};
			ref global::UnityEngine.Vector4 biases_CellInMinBrick_MinBrickSize = ref shaderVariablesProbeVolumes._Biases_CellInMinBrick_MinBrickSize;
			float z5;
			if (num4 == float.PositiveInfinity)
			{
				z5 = -2.1474836E+09f;
			}
			else
			{
				float num5 = num4;
				z5 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			biases_CellInMinBrick_MinBrickSize.z = z5;
			shaderVariablesProbeVolumes._Biases_CellInMinBrick_MinBrickSize.w = scale;
			shaderVariablesProbeVolumes._LeakReductionParams.x = (float)parameters.leakReductionMode;
			shaderVariablesProbeVolumes._LeakReductionParams.y = parameters.occlusionWeightContribution;
			shaderVariablesProbeVolumes._LeakReductionParams.z = parameters.minValidNormalWeight;
			shaderVariablesProbeVolumes._Weight_MinLoadedCell.x = parameters.weight;
			shaderVariablesProbeVolumes._Weight_MinLoadedCell.y = x4;
			shaderVariablesProbeVolumes._Weight_MinLoadedCell.z = y4;
			shaderVariablesProbeVolumes._Weight_MinLoadedCell.w = z3;
			shaderVariablesProbeVolumes._MaxLoadedCell_FrameIndex.x = x5;
			shaderVariablesProbeVolumes._MaxLoadedCell_FrameIndex.y = y5;
			shaderVariablesProbeVolumes._MaxLoadedCell_FrameIndex.z = z4;
			shaderVariablesProbeVolumes._MaxLoadedCell_FrameIndex.w = parameters.frameIndexForNoise;
			shaderVariablesProbeVolumes._NormalizationClamp_Padding12.x = parameters.reflNormalizationLowerClamp;
			shaderVariablesProbeVolumes._NormalizationClamp_Padding12.y = parameters.reflNormalizationUpperClamp;
			ConstantBuffer.PushGlobal<ShaderVariablesProbeVolumes>(cmd, (ShaderVariablesProbeVolumes)shaderVariablesProbeVolumes, cBShaderID);
		}

		private void CleanupLoadedData()
		{
			m_BricksLoaded = false;
			UnloadAllCells();
			if (m_ProbeReferenceVolumeInit)
			{
				m_Index.Cleanup();
				m_CellIndices.Cleanup();
				m_Pool.m_Pool.Cleanup();
				m_BlendingPool.Cleanup();
				m_TemporaryDataLocation.Cleanup();
			}
			m_ProbeReferenceVolumeInit = false;
			ClearDebugData();
		}

		public void RenderDebug(global::UnityEngine.Camera camera)
		{
			if (camera.cameraType != global::UnityEngine.CameraType.Reflection && camera.cameraType != global::UnityEngine.CameraType.Preview)
			{
				DrawProbeDebug(camera);
			}
		}

		private void InitializeDebug(in ProbeVolumeSystemParameters parameters)
		{
			if (parameters.supportsRuntimeDebug)
			{
				m_DebugMesh = parameters.probeDebugMesh;
				m_DebugMaterial = CoreUtils.CreateEngineMaterial(parameters.probeDebugShader);
				m_DebugMaterial.enableInstancing = true;
				m_DebugOffsetMesh = parameters.offsetDebugMesh;
				m_DebugOffsetMaterial = CoreUtils.CreateEngineMaterial(parameters.offsetDebugShader);
				m_DebugOffsetMaterial.enableInstancing = true;
				subdivisionDebugColors[0] = new global::UnityEngine.Color
				{
					r = 1f,
					a = 1f
				};
				subdivisionDebugColors[1] = new global::UnityEngine.Color
				{
					g = 1f,
					a = 1f
				};
				subdivisionDebugColors[2] = new global::UnityEngine.Color
				{
					b = 1f,
					a = 1f
				};
				subdivisionDebugColors[3] = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					a = 1f
				};
				subdivisionDebugColors[4] = new global::UnityEngine.Color
				{
					r = 1f,
					b = 1f,
					a = 1f
				};
				subdivisionDebugColors[5] = new global::UnityEngine.Color
				{
					g = 1f,
					b = 1f,
					a = 1f
				};
				subdivisionDebugColors[6] = new global::UnityEngine.Color
				{
					r = 0.5f,
					g = 0.5f,
					b = 0.5f,
					a = 1f
				};
			}
			RegisterDebug(parameters);
		}

		private void CleanupDebug()
		{
			UnregisterDebug(destroyPanel: true);
			CoreUtils.Destroy(m_DebugMaterial);
			CoreUtils.Destroy(m_DebugOffsetMaterial);
		}

		private void DebugCellIndexChanged<T>(DebugUI.Field<T> field, T value)
		{
			ClearDebugData();
		}

		private void RegisterDebug(ProbeVolumeSystemParameters parameters)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget>();
			DebugUI.Container container = new DebugUI.Container();
			container.displayName = "Subdivision Visualization";
			ObservableList<DebugUI.Widget> children = container.children;
			DebugUI.BoolField boolField = new DebugUI.BoolField();
			boolField.displayName = "Display Cells";
			boolField.getter = () => probeVolumeDebug.drawCells;
			boolField.setter = (bool value) =>
			{
				probeVolumeDebug.drawCells = value;
			};
			boolField.onValueChanged = RefreshDebug<bool>;
			children.Add(boolField);
			ObservableList<DebugUI.Widget> children2 = container.children;
			DebugUI.BoolField boolField2 = new DebugUI.BoolField();
			boolField2.displayName = "Display Bricks";
			boolField2.getter = () => probeVolumeDebug.drawBricks;
			boolField2.setter = (bool value) =>
			{
				probeVolumeDebug.drawBricks = value;
			};
			boolField2.onValueChanged = RefreshDebug<bool>;
			children2.Add(boolField2);
			ObservableList<DebugUI.Widget> children3 = container.children;
			DebugUI.FloatField floatField = new DebugUI.FloatField();
			floatField.displayName = "Culling Distance";
			floatField.getter = () => probeVolumeDebug.subdivisionViewCullingDistance;
			floatField.setter = (float value) =>
			{
				probeVolumeDebug.subdivisionViewCullingDistance = value;
			};
			floatField.min = () => 0f;
			children3.Add(floatField);
			DebugUI.Container container2 = new DebugUI.Container();
			container2.displayName = "Probe Visualization";
			ObservableList<DebugUI.Widget> children4 = container2.children;
			DebugUI.BoolField boolField3 = new DebugUI.BoolField();
			boolField3.displayName = "Display Probes";
			boolField3.getter = () => probeVolumeDebug.drawProbes;
			boolField3.setter = (bool value) =>
			{
				probeVolumeDebug.drawProbes = value;
			};
			boolField3.onValueChanged = RefreshDebug<bool>;
			children4.Add(boolField3);
			if (probeVolumeDebug.drawProbes)
			{
				DebugUI.Container container3 = new DebugUI.Container();
				ObservableList<DebugUI.Widget> children5 = container3.children;
				DebugUI.EnumField enumField = new DebugUI.EnumField();
				enumField.displayName = "Probe Shading Mode";
				enumField.getter = () => (int)probeVolumeDebug.probeShading;
				enumField.setter = (int value) =>
				{
					probeVolumeDebug.probeShading = (DebugProbeShadingMode)value;
				};
				enumField.autoEnum = typeof(DebugProbeShadingMode);
				enumField.getIndex = () => (int)probeVolumeDebug.probeShading;
				enumField.setIndex = (int value) =>
				{
					probeVolumeDebug.probeShading = (DebugProbeShadingMode)value;
				};
				enumField.onValueChanged = RefreshDebug<int>;
				children5.Add(enumField);
				ObservableList<DebugUI.Widget> children6 = container3.children;
				DebugUI.FloatField floatField2 = new DebugUI.FloatField();
				floatField2.displayName = "Probe Size";
				floatField2.getter = () => probeVolumeDebug.probeSize;
				floatField2.setter = (float value) =>
				{
					probeVolumeDebug.probeSize = value;
				};
				floatField2.min = () => 0.05f;
				floatField2.max = () => 10f;
				children6.Add(floatField2);
				if ((uint)probeVolumeDebug.probeShading <= 2u)
				{
					ObservableList<DebugUI.Widget> children7 = container3.children;
					DebugUI.FloatField floatField3 = new DebugUI.FloatField();
					floatField3.displayName = "Probe Exposure Compensation";
					floatField3.getter = () => probeVolumeDebug.exposureCompensation;
					floatField3.setter = (float value) =>
					{
						probeVolumeDebug.exposureCompensation = value;
					};
					children7.Add(floatField3);
				}
				ObservableList<DebugUI.Widget> children8 = container3.children;
				DebugUI.IntField intField = new DebugUI.IntField();
				intField.displayName = "Max subdivision displayed";
				intField.getter = () => probeVolumeDebug.maxSubdivToVisualize;
				intField.setter = (int v) =>
				{
					ProbeVolumeDebug probeVolumeDebug = this.probeVolumeDebug;
					int maxSubdivision = _instance.m_MaxSubdivision;
					probeVolumeDebug.maxSubdivToVisualize = ((maxSubdivision + -1 <= v) ? (maxSubdivision + -1) : v);
				};
				intField.min = () => 0;
				intField.max = () => _instance.m_MaxSubdivision + -1;
				children8.Add(intField);
				ObservableList<DebugUI.Widget> children9 = container3.children;
				DebugUI.IntField intField2 = new DebugUI.IntField();
				intField2.displayName = "Min subdivision displayed";
				intField2.getter = () => probeVolumeDebug.minSubdivToVisualize;
				intField2.setter = (int v) =>
				{
					probeVolumeDebug.minSubdivToVisualize = v & ~((int)((uint)v >> 31 << 31) >> 31);
				};
				intField2.min = () => 0;
				intField2.max = () => _instance.m_MaxSubdivision + -1;
				children9.Add(intField2);
				container2.children.Add(container3);
			}
			ObservableList<DebugUI.Widget> children10 = container2.children;
			DebugUI.BoolField boolField4 = new DebugUI.BoolField();
			boolField4.displayName = "Virtual Offset";
			boolField4.getter = () => probeVolumeDebug.drawVirtualOffsetPush;
			boolField4.setter = (bool value) =>
			{
				ProbeVolumeDebug probeVolumeDebug = this.probeVolumeDebug;
				probeVolumeDebug.drawVirtualOffsetPush = value;
				if (value && probeVolumeDebug.drawProbes)
				{
					int num = CellSize(0);
					float num2 = MinBrickSize();
					ProbeReferenceVolume probeReferenceVolume = this;
					ProbeVolumeDebug probeVolumeDebug2 = probeReferenceVolume.probeVolumeDebug;
					float searchMultiplier = probeReferenceVolume.bakingProcessSettings.virtualOffsetSettings.searchMultiplier;
					float outOfGeoOffset = probeReferenceVolume.bakingProcessSettings.virtualOffsetSettings.outOfGeoOffset;
					float probeSize = probeVolumeDebug2.probeSize;
					float num8;
					if (!(num2 * (float)num / 3f * searchMultiplier + outOfGeoOffset < 0.05f))
					{
						float num3 = num2 * (float)num / 3f * searchMultiplier + outOfGeoOffset;
						float num4 = 10f;
						float num5 = num3;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
					}
					else
					{
						num8 = 0.05f;
					}
					float probeSize2;
					if (probeSize < num8)
					{
						probeSize2 = probeSize;
					}
					else if (!(num2 * (float)num / 3f * searchMultiplier + outOfGeoOffset < 0.05f))
					{
						float num9 = num2 * (float)num / 3f * searchMultiplier + outOfGeoOffset;
						float num10 = 10f;
						float num11 = num9;
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						probeSize2 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
					}
					else
					{
						probeSize2 = 0.05f;
					}
					probeVolumeDebug2.probeSize = probeSize2;
				}
			};
			boolField4.onValueChanged = RefreshDebug<bool>;
			children10.Add(boolField4);
			if (probeVolumeDebug.drawVirtualOffsetPush)
			{
				DebugUI.FloatField floatField4 = new DebugUI.FloatField();
				floatField4.displayName = "Offset Size";
				floatField4.getter = () => probeVolumeDebug.offsetSize;
				floatField4.setter = (float value) =>
				{
					probeVolumeDebug.offsetSize = value;
				};
				floatField4.min = () => 0.001f;
				floatField4.max = () => 0.1f;
				ObservableList<DebugUI.Widget> children11 = container2.children;
				DebugUI.Container container4 = new DebugUI.Container();
				container4.children.Add(floatField4);
				children11.Add(container4);
			}
			ObservableList<DebugUI.Widget> children12 = container2.children;
			DebugUI.FloatField floatField5 = new DebugUI.FloatField();
			floatField5.displayName = "Culling Distance";
			floatField5.getter = () => probeVolumeDebug.probeCullingDistance;
			floatField5.setter = (float value) =>
			{
				probeVolumeDebug.probeCullingDistance = value;
			};
			floatField5.min = () => 0f;
			children12.Add(floatField5);
			DebugUI.Container container5 = new DebugUI.Container();
			container5.displayName = "Streaming";
			ObservableList<DebugUI.Widget> children13 = container5.children;
			DebugUI.BoolField boolField5 = new DebugUI.BoolField();
			boolField5.displayName = "Freeze Streaming";
			boolField5.getter = () => probeVolumeDebug.freezeStreaming;
			boolField5.setter = (bool value) =>
			{
				probeVolumeDebug.freezeStreaming = value;
			};
			children13.Add(boolField5);
			ObservableList<DebugUI.Widget> children14 = container5.children;
			DebugUI.IntField intField3 = new DebugUI.IntField();
			intField3.displayName = "Number Of Cells Loaded Per Frame";
			intField3.getter = () => _instance.m_NumberOfCellsLoadedPerFrame;
			intField3.setter = (int value) =>
			{
				_instance.SetNumberOfCellsLoadedPerFrame(value);
			};
			intField3.min = () => 0;
			children14.Add(intField3);
			if (parameters.supportsRuntimeDebug)
			{
				if (global::UnityEngine.Application.isEditor)
				{
					list.Add(container);
				}
				list.Add(container2);
			}
			if (parameters.supportStreaming)
			{
				list.Add(container5);
			}
			if (parameters.scenarioBlendingShader != null && parameters.blendingMemoryBudget != ProbeVolumeBlendingTextureMemoryBudget.None)
			{
				DebugUI.Container container6 = new DebugUI.Container();
				container6.displayName = "Scenario Blending";
				ObservableList<DebugUI.Widget> children15 = container6.children;
				DebugUI.IntField intField4 = new DebugUI.IntField();
				intField4.displayName = "Number Of Cells Blended Per Frame";
				intField4.getter = () => _instance.m_NumberOfCellsBlendedPerFrame;
				intField4.setter = (int value) =>
				{
					_instance.numberOfCellsBlendedPerFrame = value;
				};
				intField4.min = () => 0;
				children15.Add(intField4);
				ObservableList<DebugUI.Widget> children16 = container6.children;
				DebugUI.FloatField floatField6 = new DebugUI.FloatField();
				floatField6.displayName = "Turnover Rate";
				floatField6.getter = () => _instance.m_TurnoverRate;
				floatField6.setter = (float value) =>
				{
					_instance.turnoverRate = value;
				};
				floatField6.min = () => 0f;
				floatField6.max = () => 1f;
				children16.Add(floatField6);
				DebugUI.EnumField enumField2 = new DebugUI.EnumField();
				enumField2.displayName = "Scenario To Blend With";
				enumField2.enumNames = m_DebugScenarioNames;
				enumField2.enumValues = m_DebugScenarioValues;
				enumField2.getIndex = () =>
				{
					RefreshScenarioNames(ProbeVolumeSceneData.GetSceneGUID(global::UnityEngine.SceneManagement.SceneManager.GetActiveScene()));
					ProbeReferenceVolume probeReferenceVolume = this;
					probeReferenceVolume.probeVolumeDebug.otherStateIndex = 0;
					bool flag = string.IsNullOrEmpty(probeReferenceVolume.sceneData.otherScenario);
					ProbeReferenceVolume probeReferenceVolume2 = this;
					if (!flag)
					{
						int numLocal2 = 5;
						long num2Local2 = 5L;
						while (true)
						{
							global::UnityEngine.GUIContent[] debugScenarioNames = probeReferenceVolume2.m_DebugScenarioNames;
							int num3Local2 = debugScenarioNames.Length;
							if (numLocal2 + -4 >= num3Local2)
							{
								break;
							}
							if ((uint)(numLocal2 + -4) >= (uint)num3Local2)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (debugScenarioNames[(nint)(num2Local2 + -4L)].text == sceneData.otherScenario)
							{
								probeReferenceVolume2 = this;
								probeReferenceVolume2.probeVolumeDebug.otherStateIndex = numLocal2 + -4;
								break;
							}
							probeReferenceVolume2 = this;
							if (probeReferenceVolume2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							numLocal2++;
							num2Local2++;
						}
					}
					return probeReferenceVolume2.probeVolumeDebug.otherStateIndex;
				};
				enumField2.setIndex = (int value) =>
				{
					string otherScenario = ((value == 0) ? null : m_DebugScenarioNames[value].text);
					ProbeVolumeSceneData probeVolumeSceneData = sceneData;
					probeVolumeSceneData.BlendLightingScenario(otherScenario, probeVolumeSceneData.scenarioBlendingFactor);
					probeVolumeDebug.otherStateIndex = value;
				};
				enumField2.getter = () => probeVolumeDebug.otherStateIndex;
				enumField2.setter = (int value) =>
				{
					probeVolumeDebug.otherStateIndex = value;
				};
				m_DebugScenarioField = enumField2;
				container6.children.Add(m_DebugScenarioField);
				ObservableList<DebugUI.Widget> children17 = container6.children;
				DebugUI.FloatField floatField7 = new DebugUI.FloatField();
				floatField7.displayName = "Scenario Blending Factor";
				floatField7.getter = () => _instance.scenarioBlendingFactor;
				floatField7.setter = (float value) =>
				{
					_instance.scenarioBlendingFactor = value;
				};
				floatField7.min = () => 0f;
				floatField7.max = () => 1f;
				children17.Add(floatField7);
				list.Add(container6);
			}
			if (list.Count >= 1)
			{
				m_DebugItems = list.ToArray();
				DebugManager.instance.GetPanel(k_DebugPanelName, createIfNull: true).children.Add(m_DebugItems);
			}
			DebugManager.instance.RegisterData(probeVolumeDebug);
			void RefreshDebug<T>(DebugUI.Field<T> field, T value)
			{
				UnregisterDebug(destroyPanel: false);
				ProbeReferenceVolume probeReferenceVolume = this;
				ProbeVolumeSystemParameters parameters2 = parameters;
				if (probeReferenceVolume == null)
				{
					throw new global::System.NullReferenceException();
				}
				probeReferenceVolume.RegisterDebug(parameters2);
			}
			void RefreshScenarioNames(string guid)
			{
				global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
				foreach (ProbeVolumeSceneData.BakingSet bakingSet in parameters.sceneData.bakingSets)
				{
					if (bakingSet.sceneGUIDs.Contains(guid))
					{
						foreach (string lightingScenario in bakingSet.lightingScenarios)
						{
							bool flag = hashSet.Add(lightingScenario);
						}
					}
				}
				bool flag2 = hashSet.Remove(sceneData.lightingScenario);
				if (m_DebugActiveSceneGUID == guid)
				{
					ProbeReferenceVolume probeReferenceVolume = this;
					global::UnityEngine.GUIContent[] debugScenarioNames = probeReferenceVolume.m_DebugScenarioNames;
					if (hashSet.Count + 1 == debugScenarioNames.Length)
					{
						ProbeVolumeSceneData probeVolumeSceneData = probeReferenceVolume.sceneData;
						if (probeReferenceVolume.m_DebugActiveScenario == probeVolumeSceneData.lightingScenario)
						{
							return;
						}
					}
				}
				ProbeReferenceVolume probeReferenceVolume2 = this;
				if (probeReferenceVolume2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				ArrayExtensions.ResizeArray(ref probeReferenceVolume2.m_DebugScenarioNames, hashSet.Count + 1);
				ProbeReferenceVolume probeReferenceVolume3 = this;
				if (probeReferenceVolume3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				ArrayExtensions.ResizeArray(ref probeReferenceVolume3.m_DebugScenarioValues, hashSet.Count + 1);
				global::UnityEngine.GUIContent[] debugScenarioNames2 = m_DebugScenarioNames;
				global::UnityEngine.GUIContent gUIContent = new global::UnityEngine.GUIContent("None");
				if (debugScenarioNames2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (gUIContent != null)
				{
					object obj = gUIContent;
					if (((!debugScenarioNames2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				debugScenarioNames2[0] = gUIContent;
				m_DebugScenarioValues[0] = 0;
				global::System.Collections.Generic.HashSet<string>.Enumerator enumerator3 = hashSet.GetEnumerator();
				long numLocal3 = 1L;
				int num2Local3 = 1;
				try
				{
					while (enumerator3.MoveNext())
					{
						string current2 = enumerator3.Current;
						global::UnityEngine.GUIContent[] debugScenarioNames3 = m_DebugScenarioNames;
						global::UnityEngine.GUIContent gUIContent2 = new global::UnityEngine.GUIContent(current2);
						if (debugScenarioNames3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (gUIContent2 != null)
						{
							object obj2 = gUIContent2;
							if (((!debugScenarioNames3.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						debugScenarioNames3[(nint)numLocal3] = gUIContent2;
						int[] debugScenarioValues = m_DebugScenarioValues;
						if ((uint)num2Local3 >= (uint)debugScenarioValues.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						debugScenarioValues[(nint)numLocal3] = num2Local3;
						numLocal3 = (uint)(num2Local3 + 1);
						num2Local3++;
					}
				}
				finally
				{
					enumerator3.Dispose();
				}
				m_DebugActiveSceneGUID = guid;
				ProbeReferenceVolume probeReferenceVolume4 = this;
				probeReferenceVolume4.m_DebugActiveScenario = probeReferenceVolume4.sceneData.lightingScenario;
				ProbeReferenceVolume probeReferenceVolume5 = this;
				probeReferenceVolume5.m_DebugScenarioField.enumNames = probeReferenceVolume5.m_DebugScenarioNames;
				ProbeReferenceVolume probeReferenceVolume6 = this;
				probeReferenceVolume6.m_DebugScenarioField.enumValues = probeReferenceVolume6.m_DebugScenarioValues;
				ProbeReferenceVolume probeReferenceVolume7 = this;
				ProbeVolumeDebug probeVolumeDebug = probeReferenceVolume7.probeVolumeDebug;
				global::UnityEngine.GUIContent[] debugScenarioNames4 = probeReferenceVolume7.m_DebugScenarioNames;
				if (probeVolumeDebug.otherStateIndex >= debugScenarioNames4.Length)
				{
					probeVolumeDebug.otherStateIndex = 0;
				}
			}
		}

		private void UnregisterDebug(bool destroyPanel)
		{
			DebugManager debugManager = DebugManager.instance;
			string displayName = k_DebugPanelName;
			if (destroyPanel)
			{
				debugManager.RemovePanel(displayName);
			}
			else
			{
				debugManager.GetPanel(displayName).children.Remove(m_DebugItems);
			}
		}

		private bool ShouldCullCell(global::UnityEngine.Vector3 cellPosition, global::UnityEngine.Transform cameraTransform, global::UnityEngine.Plane[] frustumPlanes)
		{
			float num = BrickSize(m_MaxSubdivision + -1);
			float x = m_Transform.posWS.x;
			float y = m_Transform.posWS.y;
			float z = m_Transform.posWS.z;
			float probeCullingDistance = probeVolumeDebug.probeCullingDistance;
			float x2 = global::UnityEngine.Vector3.one.x;
			float y2 = global::UnityEngine.Vector3.one.y;
			float z2 = global::UnityEngine.Vector3.one.z;
			global::UnityEngine.Vector3 position = cameraTransform.position;
			float num2 = (float)global::System.Math.Sqrt((position.z - (cellPosition.z * num + z + num * 0.5f * z2)) * (position.z - (cellPosition.z * num + z + num * 0.5f * z2)) + ((position.x - (cellPosition.x * num + x + x2 * (num * 0.5f))) * (position.x - (cellPosition.x * num + x + x2 * (num * 0.5f))) + (position.y - (cellPosition.y * num + y + y2 * (num * 0.5f))) * (position.y - (cellPosition.y * num + y + y2 * (num * 0.5f)))));
			float num3;
			if ((float)global::System.Math.Ceiling(probeCullingDistance / num) == float.PositiveInfinity)
			{
				num3 = -2.1474836E+09f;
			}
			else
			{
				float num4 = (float)global::System.Math.Ceiling(probeCullingDistance / num);
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			if (!(num2 > num * num3))
			{
				float x3 = global::UnityEngine.Vector3.one.x;
				float y3 = global::UnityEngine.Vector3.one.y;
				float z3 = global::UnityEngine.Vector3.one.z;
				return !global::UnityEngine.GeometryUtility.TestPlanesAABB(frustumPlanes, new global::UnityEngine.Bounds
				{
					center = new global::UnityEngine.Vector3
					{
						x = cellPosition.x * num + x + x2 * (num * 0.5f),
						y = cellPosition.y * num + y + y2 * (num * 0.5f),
						z = cellPosition.z * num + z + num * 0.5f * z2
					},
					extents = new global::UnityEngine.Vector3
					{
						x = num * x3 * 0.5f,
						y = num * y3 * 0.5f,
						z = num * z3 * 0.5f
					}
				});
			}
			return true;
		}

		private void DrawProbeDebug(global::UnityEngine.Camera camera)
		{
			if (!m_EnabledBySRP || !m_ProbeReferenceVolumeInit)
			{
				return;
			}
			ProbeVolumeDebug probeVolumeDebug = this.probeVolumeDebug;
			if (!probeVolumeDebug.drawProbes && !probeVolumeDebug.drawVirtualOffsetPush)
			{
				return;
			}
			global::UnityEngine.GeometryUtility.CalculateFrustumPlanes(camera, m_DebugFrustumPlanes);
			m_DebugMaterial.shaderKeywords = null;
			switch (m_SHBands)
			{
			case ProbeVolumeSHBands.SphericalHarmonicsL1:
				m_DebugMaterial.EnableKeyword("PROBE_VOLUMES_L1");
				break;
			case ProbeVolumeSHBands.SphericalHarmonicsL2:
				m_DebugMaterial.EnableKeyword("PROBE_VOLUMES_L2");
				break;
			}
			m_DebugMaterial.renderQueue = 3000;
			m_DebugOffsetMaterial.renderQueue = 3000;
			int num = ((_instance.cells.Count >= 1) ? (_instance.m_MaxSubdivision + -1) : 0);
			foreach (CellInfo value in _instance.cells.Values)
			{
				int minSubdiv = value.cell.minSubdiv;
				num = ((num >= minSubdiv) ? minSubdiv : num);
			}
			ProbeVolumeDebug probeVolumeDebug2 = this.probeVolumeDebug;
			int maxSubdivToVisualize = probeVolumeDebug2.maxSubdivToVisualize;
			int maxSubdivision = _instance.m_MaxSubdivision;
			probeVolumeDebug2.maxSubdivToVisualize = ((maxSubdivToVisualize >= maxSubdivision + -1) ? (maxSubdivision + -1) : maxSubdivToVisualize);
			int maxSubdivToVisualize2 = this.probeVolumeDebug.maxSubdivToVisualize;
			int maxSubdivision2 = _instance.m_MaxSubdivision;
			ProbeVolumeDebug probeVolumeDebug3 = this.probeVolumeDebug;
			m_MaxSubdivVisualizedIsMaxAvailable = maxSubdivToVisualize2 == maxSubdivision2 + -1;
			int maxSubdivToVisualize3 = probeVolumeDebug3.maxSubdivToVisualize;
			int minSubdivToVisualize = probeVolumeDebug3.minSubdivToVisualize;
			probeVolumeDebug3.minSubdivToVisualize = ((minSubdivToVisualize < num) ? num : ((minSubdivToVisualize <= maxSubdivToVisualize3) ? minSubdivToVisualize : maxSubdivToVisualize3));
			foreach (CellInfo value2 in _instance.cells.Values)
			{
				Cell cell = value2.cell;
				int x = ((global::UnityEngine.Vector3Int)cell.position).x;
				int y = ((global::UnityEngine.Vector3Int)cell.position).y;
				int z = ((global::UnityEngine.Vector3Int)cell.position).z;
				if (ShouldCullCell(cameraTransform: camera.transform, frustumPlanes: m_DebugFrustumPlanes, cellPosition: new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				}))
				{
					continue;
				}
				CellInstancedDebugProbes cellInstancedDebugProbes = CreateInstancedProbes(value2);
				if (cellInstancedDebugProbes == null)
				{
					continue;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4[]> probeBuffers = cellInstancedDebugProbes.probeBuffers;
				for (int num2 = 0; num2 < probeBuffers.Count; num2++)
				{
					global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = cellInstancedDebugProbes.props[num2];
					materialPropertyBlock.SetInt("_ShadingMode", (int)this.probeVolumeDebug.probeShading);
					materialPropertyBlock.SetFloat("_ExposureCompensation", this.probeVolumeDebug.exposureCompensation);
					materialPropertyBlock.SetFloat("_ProbeSize", this.probeVolumeDebug.probeSize);
					materialPropertyBlock.SetFloat("_CullDistance", this.probeVolumeDebug.probeCullingDistance);
					materialPropertyBlock.SetInt("_MaxAllowedSubdiv", this.probeVolumeDebug.maxSubdivToVisualize);
					materialPropertyBlock.SetInt("_MinAllowedSubdiv", this.probeVolumeDebug.minSubdivToVisualize);
					materialPropertyBlock.SetFloat("_ValidityThreshold", bakingProcessSettings.dilationSettings.dilationValidityThreshold);
					materialPropertyBlock.SetFloat("_OffsetSize", this.probeVolumeDebug.offsetSize);
					ProbeVolumeDebug probeVolumeDebug4 = this.probeVolumeDebug;
					if (probeVolumeDebug4.drawProbes)
					{
						global::UnityEngine.Matrix4x4[] array = cellInstancedDebugProbes.probeBuffers[num2];
						global::UnityEngine.Graphics.DrawMeshInstanced(m_DebugMesh, 0, m_DebugMaterial, array, array.Length, materialPropertyBlock, ShadowCastingMode.Off, receiveShadows: false, 0, camera, LightProbeUsage.Off, (UnityEngine.LightProbeProxyVolume)null);
						probeVolumeDebug4 = this.probeVolumeDebug;
					}
					if (probeVolumeDebug4.drawVirtualOffsetPush)
					{
						global::UnityEngine.Matrix4x4[] array2 = cellInstancedDebugProbes.offsetBuffers[num2];
						global::UnityEngine.Graphics.DrawMeshInstanced(m_DebugOffsetMesh, 0, m_DebugOffsetMaterial, array2, array2.Length, materialPropertyBlock, ShadowCastingMode.Off, receiveShadows: false, 0, camera, LightProbeUsage.Off, (UnityEngine.LightProbeProxyVolume)null);
					}
					probeBuffers = cellInstancedDebugProbes.probeBuffers;
				}
			}
		}

		internal void ResetDebugViewToMaxSubdiv()
		{
			if (m_MaxSubdivVisualizedIsMaxAvailable)
			{
				probeVolumeDebug.maxSubdivToVisualize = _instance.m_MaxSubdivision + -1;
			}
		}

		private void ClearDebugData()
		{
			realtimeSubdivisionInfo.Clear();
		}

		private unsafe CellInstancedDebugProbes CreateInstancedProbes(CellInfo cellInfo)
		{
			CellInstancedDebugProbes cellInstancedDebugProbes = cellInfo.debugProbes;
			if (cellInstancedDebugProbes == null)
			{
				ProbeReferenceVolume probeReferenceVolume = _instance;
				if (probeReferenceVolume == null)
				{
					throw new global::System.NullReferenceException();
				}
				Cell cell = cellInfo.cell;
				if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cell.bricks) != null)
				{
					if (cell.bricks.Length == 0)
					{
						cellInstancedDebugProbes = null;
					}
					else if (!cellInfo.loaded)
					{
						cellInstancedDebugProbes = null;
					}
					else
					{
						int maxSubdivision = probeReferenceVolume.m_MaxSubdivision;
						global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4[]> list = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4[]>();
						global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4[]> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4[]>();
						global::System.Collections.Generic.List<global::UnityEngine.MaterialPropertyBlock> list3 = new global::System.Collections.Generic.List<global::UnityEngine.MaterialPropertyBlock>();
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.ProbeBrickPool.BrickChunkAlloc> chunkList = cellInfo.chunkList;
						global::UnityEngine.Vector4[] array = new global::UnityEngine.Vector4[511];
						float[] array2 = new float[511];
						float[] array3 = new float[511];
						float[] array4 = ((cell.touchupVolumeInteraction.Length < 1) ? null : new float[511]);
						global::UnityEngine.Vector4[] array5 = ((cell.offsetVectors.Length < 1) ? null : new global::UnityEngine.Vector4[511]);
						global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> list4 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
						global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> list5 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
						cellInstancedDebugProbes = new CellInstancedDebugProbes();
						cellInstancedDebugProbes.probeBuffers = list;
						cellInstancedDebugProbes.offsetBuffers = list2;
						cellInstancedDebugProbes.props = list3;
						int currentProbeVolumeChunkSizeInBricks = m_CurrentProbeVolumeChunkSizeInBricks;
						int num = (currentProbeVolumeChunkSizeInBricks & 0x3FFFFFF) << 6;
						int num2;
						int num3;
						if (num > 16777279)
						{
							num2 = 2048;
							num3 = 2048;
						}
						else
						{
							int num4 = 0x3F | num;
							int num5 = ((num >= 32832) ? 2048 : ((((int)((uint)((num >= 0) ? num : num4) >> 6 << 6) >> 6) & 0x3FFFFFFF) << 2));
							num3 = (((int)((uint)((((int)((uint)((num >= 0) ? num : num4) >> 6 << 6) >> 6) + 511 >= 0) ? (((int)((uint)((num >= 0) ? num : num4) >> 6 << 6) >> 6) + 511) : (((int)((uint)((num >= 0) ? num : num4) >> 6 << 6) >> 6) + 1022)) >> 9 << 9) >> 9) & 0x3FFFFFFF) << 2;
							num2 = num5;
						}
						int probeCount = cell.probeCount;
						if (probeCount >= 64)
						{
							if (chunkList == null)
							{
								throw new global::System.NullReferenceException();
							}
							long num6 = 0L;
							int num7 = 0;
							int num8 = currentProbeVolumeChunkSizeInBricks;
							int num9 = 0;
							int num10 = 0;
							int num11 = 0;
							int num12 = 0;
							int num13 = 0;
							long num14 = 0L;
							while (true)
							{
								int num15 = (currentProbeVolumeChunkSizeInBricks & 0x3FFFFFF) << 6;
								int subdivisionLevel = ((ProbeBrickIndex.Brick*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cell.bricks) + (num6 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(ProbeBrickIndex.Brick)))->subdivisionLevel;
								int num16 = num7;
								int num17 = num8;
								int num18 = num16;
								ProbeBrickPool.BrickChunkAlloc brickChunkAlloc = chunkList[num17 switch
								{
									0 => 0, 
									-1 => -num18, 
									_ => num18 / num17, 
								}];
								int num19 = num9;
								int num20 = num7;
								int num21 = num8;
								int num22 = num20;
								int num23 = num19 + num21 switch
								{
									0 => 0, 
									-1 => -num22, 
									_ => num22 / num21, 
								} * num15 + num2 * (num10 + num3 * num11);
								int num24 = num12;
								int num25 = num23;
								int num26 = 0;
								while (true)
								{
									int num27 = num25;
									int num28 = 0;
									int num29 = num24;
									while (true)
									{
										int num30 = 0;
										long num31 = 0L;
										while (true)
										{
											global::UnityEngine.Vector3 pos = *(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cell.probePositions) + (num27 + num30) * (uint)sizeof(global::UnityEngine.Vector3));
											global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
											float x = global::UnityEngine.Vector3.one.x;
											float y = global::UnityEngine.Vector3.one.y;
											float z = global::UnityEngine.Vector3.one.z;
											list4.Add(global::UnityEngine.Matrix4x4.TRS(pos, identity, new global::UnityEngine.Vector3
											{
												x = (float)(subdivisionLevel + 1) * 0.3f * x,
												y = (float)(subdivisionLevel + 1) * 0.3f * y,
												z = (float)(subdivisionLevel + 1) * 0.3f * z
											}));
											if ((uint)num13 >= (uint)array2.Length)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											array2[(nint)num14] = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cell.validity) + ((num27 + num30) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
											array[(nint)num14] = new global::UnityEngine.Vector4
											{
												x = num9 + brickChunkAlloc.x + num30,
												y = num28 + num10 + brickChunkAlloc.y,
												z = num26 + num11 + brickChunkAlloc.z,
												w = subdivisionLevel
											};
											array3[(nint)num14] = (float)subdivisionLevel / (float)(maxSubdivision + -1);
											if (array4 != null)
											{
												if ((uint)num13 >= (uint)array4.Length)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												array4[(nint)num14] = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cell.touchupVolumeInteraction) + ((num27 + num30) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
											}
											if (array5 != null)
											{
												if ((uint)num13 >= (uint)array5.Length)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cell.offsetVectors);
												float x2 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks + (num27 + num30) * (uint)sizeof(global::UnityEngine.Vector3)))->x;
												float y2 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks + (num27 + num30) * (uint)sizeof(global::UnityEngine.Vector3)))->y;
												float z2 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks + (num27 + num30) * (uint)sizeof(global::UnityEngine.Vector3)))->z;
												array5[(nint)num14] = new global::UnityEngine.Vector4
												{
													x = x2,
													y = y2,
													z = z2
												};
												if (x2 * x2 + y2 * y2 + z2 * z2 < 1E-06f)
												{
													list5.Add(global::UnityEngine.Matrix4x4.identity);
												}
												else
												{
													void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cell.probePositions);
													float x3 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks2 + (num27 + num30) * (uint)sizeof(global::UnityEngine.Vector3)))->x;
													float y3 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks2 + (num27 + num30) * (uint)sizeof(global::UnityEngine.Vector3)))->y;
													float z3 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks2 + (num27 + num30) * (uint)sizeof(global::UnityEngine.Vector3)))->z;
													list5.Add(global::UnityEngine.Matrix4x4.TRS(q: global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
													{
														x = -x2,
														y = -y2,
														z = -z2
													}), pos: new global::UnityEngine.Vector3
													{
														x = x2 + x3,
														y = y2 + y3,
														z = z2 + z3
													}, s: new global::UnityEngine.Vector3
													{
														x = 0.5f,
														y = 0.5f,
														z = (float)global::System.Math.Sqrt(x2 * x2 + y2 * y2 + z2 * z2)
													}));
												}
											}
											if (list4.Count <= 510 && num29 + num30 != cell.probeCount + -1)
											{
												num14 = (uint)(num13 + 1);
												num13++;
											}
											else
											{
												global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
												materialPropertyBlock.SetFloatArray("_Validity", array2);
												materialPropertyBlock.SetFloatArray("_TouchupedByVolume", array4);
												materialPropertyBlock.SetFloatArray("_RelativeSize", array3);
												materialPropertyBlock.SetVectorArray("_IndexInAtlas", array);
												if (array5 != null)
												{
													materialPropertyBlock.SetVectorArray("_Offset", array5);
												}
												list3.Add(materialPropertyBlock);
												list.Add(list4.ToArray());
												list4 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
												list4.Clear();
												list2.Add(list5.ToArray());
												list5.Clear();
												num13 = 0;
												num14 = 0L;
											}
											if (num31 + 1L == 4L)
											{
												break;
											}
											num30++;
											num31++;
										}
										if (num28 + 1 == 4)
										{
											break;
										}
										num27 += num2;
										num28++;
										num29 += 4;
									}
									if (num26 + 1 == 4)
									{
										break;
									}
									num26++;
									num25 += num2 * num3;
									num24 += 16;
								}
								if (num9 + 4 < num2)
								{
									num9 += 4;
								}
								else if (num10 + 4 < num3)
								{
									num9 = 0;
									num10 += 4;
								}
								else
								{
									int num32 = (currentProbeVolumeChunkSizeInBricks & 0x3FFFFFF) << 6;
									int num33 = 0x3F | num32;
									num11 = ((num11 + 4 < (((int)((uint)((((int)((uint)((num32 >= 0) ? num32 : num33) >> 6 << 6) >> 6) + 262143 >= 0) ? (((int)((uint)((num32 >= 0) ? num32 : num33) >> 6 << 6) >> 6) + 262143) : (((int)((uint)((num32 >= 0) ? num32 : num33) >> 6 << 6) >> 6) + 524286)) >> 18 << 18) >> 18) & 0x3FFFFFFF) << 2) ? (num11 + 4) : 0);
									num10 = 0;
									num9 = 0;
								}
								if (num6 + 1L == (uint)((int)((uint)((probeCount >= 0) ? probeCount : (probeCount + 63)) >> 6 << 6) >> 6))
								{
									break;
								}
								num8 = m_CurrentProbeVolumeChunkSizeInBricks;
								num6++;
								num7++;
								num12 += 64;
							}
							cellInfo.debugProbes = cellInstancedDebugProbes;
						}
						else
						{
							cellInfo.debugProbes = cellInstancedDebugProbes;
						}
					}
				}
				else
				{
					cellInstancedDebugProbes = null;
				}
			}
			return cellInstancedDebugProbes;
		}

		private void OnClearLightingdata()
		{
			ClearDebugData();
		}

		internal void ScenarioBlendingChanged(bool scenarioChanged)
		{
			m_HasRemainingCellsToBlend = true;
			if (scenarioChanged)
			{
				UnloadAllBlendingCells();
				DynamicArray<BlendingCellInfo> toBeLoadedBlendingCells = m_ToBeLoadedBlendingCells;
				for (int num = 0; num < toBeLoadedBlendingCells.size; num++)
				{
					toBeLoadedBlendingCells[num].ForceReupload();
					toBeLoadedBlendingCells = m_ToBeLoadedBlendingCells;
				}
			}
		}

		public void SetNumberOfCellsLoadedPerFrame(int numberOfCells)
		{
			m_NumberOfCellsLoadedPerFrame = ((numberOfCells <= 1) ? 1 : numberOfCells);
		}

		private void ComputeCellCameraDistance(global::UnityEngine.Vector3 cameraPosition, DynamicArray<CellInfo> cells)
		{
			if (cells.size < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				CellInfo cellInfo = cells[num];
				Cell cell = cellInfo.cell;
				int x = ((global::UnityEngine.Vector3Int)cell.position).x;
				int y = ((global::UnityEngine.Vector3Int)cell.position).y;
				int z = ((global::UnityEngine.Vector3Int)cell.position).z;
				cellInfo.streamingScore = (float)global::System.Math.Sqrt((cameraPosition.z - (float)z) * (cameraPosition.z - (float)z) + ((cameraPosition.x - (float)x) * (cameraPosition.x - (float)x) + (cameraPosition.y - (float)y) * (cameraPosition.y - (float)y)));
				if (num + 1 >= cells.size)
				{
					break;
				}
				num++;
			}
		}

		private void ComputeStreamingScoreForBlending(DynamicArray<BlendingCellInfo> cells, float worstScore)
		{
			ProbeVolumeSceneData probeVolumeSceneData = sceneData;
			if (probeVolumeSceneData == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (cells.size < 1)
			{
				return;
			}
			float num = probeVolumeSceneData.scenarioBlendingFactor;
			int num2 = 0;
			while (true)
			{
				BlendingCellInfo blendingCellInfo = cells[num2];
				if (num == blendingCellInfo.blendingFactor)
				{
					blendingCellInfo.MarkUpToDate();
				}
				else
				{
					blendingCellInfo.streamingScore = blendingCellInfo.cellInfo.streamingScore;
					if (blendingCellInfo.ShouldPrioritize())
					{
						blendingCellInfo.streamingScore -= worstScore;
					}
				}
				if (num2 + 1 >= cells.size)
				{
					break;
				}
				num2++;
			}
		}

		private bool TryLoadCell(CellInfo cellInfo, ref int shBudget, ref int indexBudget, DynamicArray<CellInfo> loadedCells)
		{
			Cell cell = cellInfo.cell;
			if (cell.shChunkCount <= shBudget)
			{
				if (cell.indexChunkCount > indexBudget)
				{
					return false;
				}
				if (!LoadCell(cellInfo))
				{
					return false;
				}
				int num = loadedCells.Add((CellInfo)cellInfo);
				Cell cell2 = cellInfo.cell;
				shBudget -= cell2.shChunkCount;
				indexBudget -= cell2.indexChunkCount;
				return true;
			}
			return false;
		}

		private void UnloadBlendingCell(BlendingCellInfo blendingCell, DynamicArray<BlendingCellInfo> unloadedCells)
		{
			UnloadBlendingCell(blendingCell);
			int num = unloadedCells.Add((BlendingCellInfo)blendingCell);
		}

		private bool TryLoadBlendingCell(BlendingCellInfo blendingCell, DynamicArray<BlendingCellInfo> loadedCells)
		{
			bool flag = AddBlendingBricks(blendingCell);
			if (flag)
			{
				int num = loadedCells.Add((BlendingCellInfo)blendingCell);
			}
			return flag;
		}

		public void UpdateCellStreaming(CommandBuffer cmd, global::UnityEngine.Camera camera)
		{
			if (!m_ProbeReferenceVolumeInit)
			{
				return;
			}
			ProfilingSampler profilingSampler = ProfilingSampler.Get(CoreProfileId.APVCellStreamingUpdate);
			try
			{
				global::UnityEngine.Vector3 position = camera.transform.position;
				float num;
				float num2;
				float z;
				if (probeVolumeDebug.freezeStreaming)
				{
					num = m_FrozenCameraPosition.x;
					num2 = m_FrozenCameraPosition.y;
					z = m_FrozenCameraPosition.z;
				}
				else
				{
					m_FrozenCameraPosition = position;
					float x = position.x;
					float y = position.y;
					z = position.z;
					num2 = y;
					num = x;
				}
				int maxSubdivision = m_MaxSubdivision;
				float x2 = m_Transform.posWS.x;
				float y2 = m_Transform.posWS.y;
				float z2 = m_Transform.posWS.z;
				float num3 = BrickSize(maxSubdivision + -1);
				DynamicArray<CellInfo> toBeLoadedCells = m_ToBeLoadedCells;
				float x3 = global::UnityEngine.Vector3.one.x;
				float y3 = global::UnityEngine.Vector3.one.y;
				float z3 = global::UnityEngine.Vector3.one.z;
				ComputeCellCameraDistance(new global::UnityEngine.Vector3
				{
					x = (num - x2) / num3 + x3 * -0.5f,
					y = (num2 - y2) / num3 + y3 * -0.5f,
					z = (z - z2) / num3 + z3 * -0.5f
				}, toBeLoadedCells);
				ComputeCellCameraDistance(cells: m_LoadedCells, cameraPosition: new global::UnityEngine.Vector3
				{
					x = (num - x2) / num3 + x3 * -0.5f,
					y = (num2 - y2) / num3 + y3 * -0.5f,
					z = (z - z2) / num3 + z3 * -0.5f
				});
				m_ToBeLoadedCells.QuickSort();
				m_LoadedCells.QuickSort();
				int indexBudget = m_Index.GetRemainingChunkCount();
				int shBudget = m_Pool.GetRemainingChunkCount();
				DynamicArray<CellInfo> toBeLoadedCells2 = m_ToBeLoadedCells;
				int num4 = m_NumberOfCellsLoadedPerFrame;
				int size = toBeLoadedCells2.size;
				if (m_SupportStreaming)
				{
					DynamicArray<CellInfo> tempCellToLoadList;
					while (true)
					{
						tempCellToLoadList = m_TempCellToLoadList;
						int size2 = tempCellToLoadList.size;
						if (size2 >= ((num4 >= size) ? size : num4))
						{
							break;
						}
						if (TryLoadCell(m_ToBeLoadedCells[size2], ref shBudget, ref indexBudget, m_TempCellToLoadList))
						{
							continue;
						}
						tempCellToLoadList = m_TempCellToLoadList;
						break;
					}
					if (tempCellToLoadList.size != ((num4 >= size) ? size : num4))
					{
						int num5 = 0;
						while (tempCellToLoadList.size < ((num4 >= size) ? size : num4))
						{
							DynamicArray<CellInfo> loadedCells = m_LoadedCells;
							int size3 = loadedCells.size;
							if (num5 + size3 == 0)
							{
								break;
							}
							CellInfo value = loadedCells[num5 + size3 + -1];
							DynamicArray<CellInfo> tempCellToLoadList2 = m_TempCellToLoadList;
							CellInfo cellInfo = m_ToBeLoadedCells[tempCellToLoadList2.size];
							if (!(value.streamingScore > cellInfo.streamingScore))
							{
								break;
							}
							UnloadCell(value);
							Cell cell = value.cell;
							int indexChunkCount = cell.indexChunkCount;
							int shChunkCount = cell.shChunkCount;
							int num6 = m_TempCellToUnloadList.Add(in value);
							DynamicArray<CellInfo> tempCellToLoadList3 = m_TempCellToLoadList;
							shBudget = shChunkCount + shBudget;
							indexBudget = indexChunkCount + indexBudget;
							bool flag = TryLoadCell(cellInfo, ref shBudget, ref indexBudget, tempCellToLoadList3);
							tempCellToLoadList = m_TempCellToLoadList;
							num5 += -1;
						}
						if (0 - num5 >= 1)
						{
							DynamicArray<CellInfo> loadedCells2 = m_LoadedCells;
							loadedCells2.RemoveRange(loadedCells2.size + num5, 0 - num5);
							RecomputeMinMaxLoadedCellPos();
						}
					}
				}
				else if (((num4 >= size) ? size : num4) >= 1)
				{
					DynamicArray<CellInfo> tempCellToLoadList4 = m_TempCellToLoadList;
					int num7 = ((num4 >= size) ? size : num4);
					while (true)
					{
						bool flag2 = TryLoadCell(toBeLoadedCells2[tempCellToLoadList4.size], ref shBudget, ref indexBudget, m_TempCellToLoadList);
						if (num7 == 1)
						{
							break;
						}
						tempCellToLoadList4 = m_TempCellToLoadList;
						toBeLoadedCells2 = m_ToBeLoadedCells;
						num7 += -1;
					}
				}
				DynamicArray<CellInfo> tempCellToLoadList5 = m_TempCellToLoadList;
				m_ToBeLoadedCells.RemoveRange(0, tempCellToLoadList5.size);
				m_LoadedCells.AddRange(m_TempCellToLoadList);
				m_ToBeLoadedCells.AddRange(m_TempCellToUnloadList);
				m_TempCellToLoadList.Clear();
				m_TempCellToUnloadList.Clear();
			}
			catch (global::System.Exception ex)
			{
				if (ex != null)
				{
					throw;
				}
			}
			if (!enableScenarioBlending)
			{
				return;
			}
			ProfilingSampler profilingSampler2 = ProfilingSampler.Get(CoreProfileId.APVScenarioBlendingUpdate);
			try
			{
				UpdateBlendingCellStreaming(cmd);
			}
			catch (global::System.Exception ex2)
			{
				if (ex2 == null)
				{
					return;
				}
				throw;
			}
		}

		private int FindWorstBlendingCellToBeLoaded()
		{
			ProbeVolumeSceneData probeVolumeSceneData = sceneData;
			DynamicArray<BlendingCellInfo> tempBlendingCellToLoadList = m_TempBlendingCellToLoadList;
			DynamicArray<BlendingCellInfo> toBeLoadedBlendingCells = m_ToBeLoadedBlendingCells;
			float num = probeVolumeSceneData.scenarioBlendingFactor;
			int num2 = tempBlendingCellToLoadList.size;
			float num3 = -1f;
			int result = -1;
			while (num2 < toBeLoadedBlendingCells.size)
			{
				float blendingFactor = toBeLoadedBlendingCells[num2].blendingFactor;
				if (global::System.Math.Abs(blendingFactor - num) > num3)
				{
					if (m_ToBeLoadedBlendingCells[num2].ShouldReupload())
					{
						result = num2;
						break;
					}
					float num4 = global::System.Math.Abs(blendingFactor - num);
					result = num2;
					num3 = num4;
				}
				toBeLoadedBlendingCells = m_ToBeLoadedBlendingCells;
				num2++;
			}
			return result;
		}

		private void UpdateBlendingCellStreaming(CommandBuffer cmd)
		{
			if (!m_HasRemainingCellsToBlend)
			{
				return;
			}
			DynamicArray<CellInfo> loadedCells = m_LoadedCells;
			int size = loadedCells.size;
			float num = ((size == 0) ? 0f : loadedCells[size + -1].streamingScore);
			DynamicArray<CellInfo> toBeLoadedCells = m_ToBeLoadedCells;
			int size2 = toBeLoadedCells.size;
			float num2 = ((size2 == 0) ? 0f : toBeLoadedCells[size2 + -1].streamingScore);
			ComputeStreamingScoreForBlending(m_ToBeLoadedBlendingCells, (!(num > num2)) ? num2 : num);
			ComputeStreamingScoreForBlending(m_LoadedBlendingCells, (!(num > num2)) ? num2 : num);
			m_ToBeLoadedBlendingCells.QuickSort();
			m_LoadedBlendingCells.QuickSort();
			DynamicArray<BlendingCellInfo> toBeLoadedBlendingCells = m_ToBeLoadedBlendingCells;
			int num3 = m_NumberOfCellsLoadedPerFrame;
			int size3 = toBeLoadedBlendingCells.size;
			DynamicArray<BlendingCellInfo> tempBlendingCellToLoadList;
			while (true)
			{
				tempBlendingCellToLoadList = m_TempBlendingCellToLoadList;
				int size4 = tempBlendingCellToLoadList.size;
				if (size4 >= ((num3 >= size3) ? size3 : num3))
				{
					break;
				}
				if (TryLoadBlendingCell(m_ToBeLoadedBlendingCells[size4], m_TempBlendingCellToLoadList))
				{
					continue;
				}
				tempBlendingCellToLoadList = m_TempBlendingCellToLoadList;
				break;
			}
			if (tempBlendingCellToLoadList.size != ((num3 >= size3) ? size3 : num3))
			{
				DynamicArray<BlendingCellInfo> loadedBlendingCells = m_LoadedBlendingCells;
				int size5 = loadedBlendingCells.size;
				float num4 = m_TurnoverRate;
				int num5;
				if ((1f - num4) * (float)size5 == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = (1f - num4) * (float)size5;
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				BlendingCellInfo blendingCellInfo;
				if (num5 < size5)
				{
					int index;
					if ((1f - num4) * (float)size5 == float.PositiveInfinity)
					{
						index = int.MinValue;
					}
					else
					{
						float num7 = (1f - num4) * (float)size5;
						index = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
					}
					ref BlendingCellInfo reference = ref loadedBlendingCells[index];
					tempBlendingCellToLoadList = m_TempBlendingCellToLoadList;
					blendingCellInfo = reference;
				}
				else
				{
					blendingCellInfo = null;
				}
				int num8 = -1;
				while (tempBlendingCellToLoadList.size < ((num3 >= size3) ? size3 : num3))
				{
					DynamicArray<BlendingCellInfo> loadedBlendingCells2 = m_LoadedBlendingCells;
					DynamicArray<BlendingCellInfo> tempBlendingCellToUnloadList = m_TempBlendingCellToUnloadList;
					int size6 = loadedBlendingCells2.size;
					int size7 = tempBlendingCellToUnloadList.size;
					if (size6 == size7)
					{
						break;
					}
					ref BlendingCellInfo reference2 = ref loadedBlendingCells2[size6 - size7 + -1];
					DynamicArray<BlendingCellInfo> tempBlendingCellToLoadList2 = m_TempBlendingCellToLoadList;
					DynamicArray<BlendingCellInfo> toBeLoadedBlendingCells2 = m_ToBeLoadedBlendingCells;
					int size8 = tempBlendingCellToLoadList2.size;
					BlendingCellInfo blendingCellInfo2 = reference2;
					BlendingCellInfo blendingCellInfo3 = toBeLoadedBlendingCells2[size8];
					if (((blendingCellInfo != null) ? blendingCellInfo : blendingCellInfo2) == null)
					{
						throw new global::System.NullReferenceException();
					}
					float streamingScore = blendingCellInfo3.streamingScore;
					float streamingScore2 = blendingCellInfo2.streamingScore;
					float streamingScore3 = blendingCellInfo.streamingScore;
					if (streamingScore >= ((blendingCellInfo != null) ? streamingScore3 : streamingScore2))
					{
						if (blendingCellInfo == null)
						{
							break;
						}
						if (num8 == -1)
						{
							num8 = FindWorstBlendingCellToBeLoaded();
						}
						blendingCellInfo3 = m_ToBeLoadedBlendingCells[num8];
						if (blendingCellInfo3.IsUpToDate())
						{
							break;
						}
					}
					UnloadBlendingCell(blendingCellInfo2, m_TempBlendingCellToUnloadList);
					bool flag = TryLoadBlendingCell(blendingCellInfo3, m_TempBlendingCellToLoadList);
					if (num8 != -1 && flag)
					{
						ref BlendingCellInfo reference3 = ref m_ToBeLoadedBlendingCells[num8];
						DynamicArray<BlendingCellInfo> tempBlendingCellToLoadList3 = m_TempBlendingCellToLoadList;
						reference3 = m_ToBeLoadedBlendingCells[tempBlendingCellToLoadList3.size + -1];
						DynamicArray<BlendingCellInfo> tempBlendingCellToLoadList4 = m_TempBlendingCellToLoadList;
						m_ToBeLoadedBlendingCells[tempBlendingCellToLoadList4.size + -1] = blendingCellInfo3;
						if (num8 + 1 >= m_ToBeLoadedBlendingCells.size)
						{
							tempBlendingCellToLoadList = m_TempBlendingCellToLoadList;
							num8 = tempBlendingCellToLoadList.size;
							continue;
						}
						num8++;
					}
					tempBlendingCellToLoadList = m_TempBlendingCellToLoadList;
				}
				DynamicArray<BlendingCellInfo> loadedBlendingCells3 = m_LoadedBlendingCells;
				DynamicArray<BlendingCellInfo> tempBlendingCellToUnloadList2 = m_TempBlendingCellToUnloadList;
				int size9 = loadedBlendingCells3.size;
				int size10 = tempBlendingCellToUnloadList2.size;
				loadedBlendingCells3.RemoveRange(size9 - size10, size10);
				tempBlendingCellToLoadList = m_TempBlendingCellToLoadList;
			}
			m_ToBeLoadedBlendingCells.RemoveRange(0, tempBlendingCellToLoadList.size);
			m_LoadedBlendingCells.AddRange(m_TempBlendingCellToLoadList);
			m_TempBlendingCellToLoadList.Clear();
			m_ToBeLoadedBlendingCells.AddRange(m_TempBlendingCellToUnloadList);
			m_TempBlendingCellToUnloadList.Clear();
			DynamicArray<BlendingCellInfo> loadedBlendingCells4 = m_LoadedBlendingCells;
			int size11 = loadedBlendingCells4.size;
			if (size11 != 0)
			{
				ProbeVolumeSceneData probeVolumeSceneData = sceneData;
				int num9 = m_NumberOfCellsBlendedPerFrame;
				float num10 = probeVolumeSceneData.scenarioBlendingFactor;
				if (((num9 >= size11) ? size11 : num9) >= 1)
				{
					int num11 = 0;
					while (true)
					{
						loadedBlendingCells4[num11].blendingFactor = num10;
						DynamicArray<BlendingCellInfo> loadedBlendingCells5 = m_LoadedBlendingCells;
						ProbeBrickBlendingPool blendingPool = m_BlendingPool;
						ref BlendingCellInfo reference4 = ref loadedBlendingCells5[num11];
						blendingPool.BlendChunks(reference4, m_Pool);
						if (((num9 >= size11) ? size11 : num9) == num11 + 1)
						{
							break;
						}
						loadedBlendingCells4 = m_LoadedBlendingCells;
						if (loadedBlendingCells4 == null)
						{
							throw new global::System.NullReferenceException();
						}
						num11++;
					}
					m_BlendingPool.PerformBlending(cmd, num10, m_Pool);
				}
				else
				{
					m_BlendingPool.PerformBlending(cmd, num10, m_Pool);
				}
			}
			if (m_ToBeLoadedBlendingCells.size == 0)
			{
				m_HasRemainingCellsToBlend = false;
			}
		}
	}
}
