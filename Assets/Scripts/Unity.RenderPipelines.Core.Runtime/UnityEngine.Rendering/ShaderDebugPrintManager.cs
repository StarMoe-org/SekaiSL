using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering
{
	public sealed class ShaderDebugPrintManager
	{
		private static class Profiling
		{
			public static readonly ProfilingSampler BufferReadComplete = new ProfilingSampler("ShaderDebugPrintManager.BufferReadComplete");
		}

		private enum DebugValueType
		{
			TypeUint = 1,
			TypeInt,
			TypeFloat,
			TypeUint2,
			TypeInt2,
			TypeFloat2,
			TypeUint3,
			TypeInt3,
			TypeFloat3,
			TypeUint4,
			TypeInt4,
			TypeFloat4,
			TypeBool
		}

		private static readonly ShaderDebugPrintManager s_Instance = new ShaderDebugPrintManager();

		private const int k_DebugUAVSlot = 7;

		private const int k_FramesInFlight = 4;

		private const int k_MaxBufferElements = 16384;

		private global::System.Collections.Generic.List<global::UnityEngine.GraphicsBuffer> m_OutputBuffers = new global::System.Collections.Generic.List<global::UnityEngine.GraphicsBuffer>();

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.AsyncGPUReadbackRequest> m_ReadbackRequests = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.AsyncGPUReadbackRequest>();

		private global::System.Action<global::UnityEngine.Rendering.AsyncGPUReadbackRequest> m_BufferReadCompleteAction;

		private int m_FrameCounter;

		private bool m_FrameCleared;

		private string m_OutputLine = "";

		private global::System.Action<string> m_OutputAction;

		private static readonly int m_ShaderPropertyIDInputMouse = global::UnityEngine.Shader.PropertyToID("_ShaderDebugPrintInputMouse");

		private static readonly int m_ShaderPropertyIDInputFrame = global::UnityEngine.Shader.PropertyToID("_ShaderDebugPrintInputFrame");

		private const uint k_TypeHasTag = 128u;

		public static ShaderDebugPrintManager instance => s_Instance;

		public string outputLine => m_OutputLine;

		public global::System.Action<string> outputAction
		{
			set
			{
				m_OutputAction = value;
			}
		}

		private int DebugValueTypeToElemSize(DebugValueType type)
		{
			if ((uint)(type + -1) <= 12u)
			{
				return (type + -1 == 0) ? 1 : ((type + -1 == DebugValueType.TypeUint) ? 1 : ((type + -1 == DebugValueType.TypeInt) ? 1 : ((type + -1 == DebugValueType.TypeFloat) ? 2 : ((type + -1 == DebugValueType.TypeUint2) ? 2 : ((type + -1 == DebugValueType.TypeInt2) ? 2 : ((type + -1 == DebugValueType.TypeFloat2) ? 3 : ((type + -1 == DebugValueType.TypeUint3) ? 3 : ((type + -1 == DebugValueType.TypeInt3) ? 3 : ((type + -1 == DebugValueType.TypeFloat3) ? 4 : ((type + -1 == DebugValueType.TypeUint4) ? 4 : ((type + -1 != DebugValueType.TypeInt4) ? 1 : 4)))))))))));
			}
			return 0;
		}

		private ShaderDebugPrintManager()
		{
			int num = 4;
			while (true)
			{
				m_OutputBuffers.Add(new global::UnityEngine.GraphicsBuffer(global::UnityEngine.GraphicsBuffer.Target.Structured, 16384, 4));
				m_ReadbackRequests.Add(default);
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
			m_BufferReadCompleteAction = BufferReadComplete;
			m_OutputAction = DefaultOutput;
		}

		public void SetShaderDebugPrintInputConstants(CommandBuffer cmd, ShaderDebugPrintInput input)
		{
			cmd.SetGlobalVector(m_ShaderPropertyIDInputMouse, new global::UnityEngine.Vector4
			{
				x = input.pos.x,
				y = input.pos.y,
				z = (input.leftDown ? 1f : 0f),
				w = (((input.rightDown ? 1uL : 0uL) << 8 != 0L) ? 1f : 0f)
			});
			cmd.SetGlobalInt(m_ShaderPropertyIDInputFrame, m_FrameCounter);
		}

		public void SetShaderDebugPrintBindings(CommandBuffer cmd)
		{
			int frameCounter = m_FrameCounter;
			if (!m_ReadbackRequests[frameCounter - (int)((uint)((frameCounter >= 0) ? frameCounter : (frameCounter + 3)) >> 2 << 2)].done)
			{
				m_ReadbackRequests[frameCounter - (int)((uint)((frameCounter >= 0) ? frameCounter : (frameCounter + 3)) >> 2 << 2)].WaitForCompletion();
			}
			cmd.SetRandomWriteTarget(7, m_OutputBuffers[frameCounter - (int)((uint)((frameCounter >= 0) ? frameCounter : (frameCounter + 3)) >> 2 << 2)]);
			ClearShaderDebugPrintBuffer();
		}

		private unsafe void ClearShaderDebugPrintBuffer()
		{
			if (!m_FrameCleared)
			{
				int frameCounter = m_FrameCounter;
				global::Unity.Collections.NativeArray<uint> nativeArray = default;
				nativeArray = new global::Unity.Collections.NativeArray<uint>(1, global::Unity.Collections.Allocator.Temp);
				*(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + 0L * (long)(uint)sizeof(uint)) = 0u;
				m_OutputBuffers[frameCounter - (int)((uint)((frameCounter >= 0) ? frameCounter : (frameCounter + 3)) >> 2 << 2)].SetData(nativeArray, 0, 0, 1);
				m_FrameCleared = true;
			}
		}

		private unsafe void BufferReadComplete(AsyncGPUReadbackRequest request)
		{
			try
			{
				AsyncGPUReadbackRequest asyncGPUReadbackRequest = request;
				if (asyncGPUReadbackRequest.hasError)
				{
					m_OutputLine = "Error at read back!";
					m_OutputAction("Error at read back!");
					return;
				}
				global::Unity.Collections.NativeArray<uint> data = asyncGPUReadbackRequest.GetData<uint>();
				uint num = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(data) + 0L * (long)(uint)sizeof(uint));
				string text;
				bool flag;
				if (num >> 14 != 0)
				{
					global::UnityEngine.Debug.LogWarning("Debug Shader Print Buffer Full!");
					num = 16384u;
					text = "" + "Frame #" + m_FrameCounter + ": ";
					flag = false;
				}
				else if (num != 0)
				{
					text = "" + "Frame #" + m_FrameCounter + ": ";
					flag = false;
				}
				else
				{
					text = "";
					flag = true;
				}
				void* unsafePtr = data.GetUnsafePtr();
				uint num16;
				int num9;
				for (uint num2 = 1u; (int)num2 < num; text += " ", num2 = num16 + (uint)num9)
				{
					uint num3 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(data) + ((int)num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
					if (((num3 >> 7) & 1) << 7 != 0)
					{
						uint num4 = num2 + 1;
						if ((int)num4 < num)
						{
							uint num5 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(data) + ((int)num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
							int num6 = 4;
							long num7 = num5;
							while (true)
							{
								if ((num5 & 0xFF) != 0)
								{
									text += (char)(num5 & 0xFF);
									num5 = (uint)(((ulong)num7 >> 8) & 0xFFFFFFL);
									num7 = (long)(((ulong)num7 >> 8) & 0xFFFFFFL);
								}
								if (num6 == 1)
								{
									break;
								}
								num6 += -1;
							}
							uint num8 = num2 + 1;
							text += " ";
							num2 = num8;
						}
					}
					num9 = (((uint)((int)(num3 & 0xF) + -1) <= 12u) ? (((int)(num3 & 0xF) + -1 == 0) ? 1 : (((int)(num3 & 0xF) + -1 == 1) ? 1 : (((int)(num3 & 0xF) + -1 == 2) ? 1 : (((int)(num3 & 0xF) + -1 == 3) ? 2 : (((int)(num3 & 0xF) + -1 == 4) ? 2 : (((int)(num3 & 0xF) + -1 == 5) ? 2 : (((int)(num3 & 0xF) + -1 == 6) ? 3 : (((int)(num3 & 0xF) + -1 == 7) ? 3 : (((int)(num3 & 0xF) + -1 == 8) ? 3 : (((int)(num3 & 0xF) + -1 == 9) ? 4 : (((int)(num3 & 0xF) + -1 == 10) ? 4 : (((int)(num3 & 0xF) + -1 != 11) ? 1 : 4)))))))))))) : 0);
					if (num9 + (int)num2 > num)
					{
						break;
					}
					if ((uint)((int)(num3 & 0xF) + -1) <= 12u)
					{
						switch ((int)(num3 & 0xF) + -1)
						{
						case 12:
							text += ((*(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(data) + ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) != 0) ? "True" : "False");
							break;
						case 11:
						{
							long num31 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L;
							object[] array3 = new object[4];
							object obj7 = global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + num31));
							long num32 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L + 4L;
							array3[0] = obj7;
							object obj8 = global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + num32));
							long num33 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L + 8L;
							array3[1] = obj8;
							object obj9 = global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + num33));
							long num34 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L + 12L;
							array3[2] = obj9;
							array3[3] = global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + num34));
							text += string.Format("float4({0}, {1}, {2}, {3})", array3);
							break;
						}
						case 10:
						{
							long num27 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L;
							object[] array2 = new object[4];
							object obj4 = *(int*)((byte*)unsafePtr + num27);
							long num28 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L + 4L;
							array2[0] = obj4;
							object obj5 = *(int*)((byte*)unsafePtr + num28);
							long num29 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L + 8L;
							array2[1] = obj5;
							object obj6 = *(int*)((byte*)unsafePtr + num29);
							long num30 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L + 12L;
							array2[2] = obj6;
							array2[3] = *(int*)((byte*)unsafePtr + num30);
							text += string.Format("int4({0}, {1}, {2}, {3})", array2);
							break;
						}
						case 9:
						{
							long num23 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L;
							object[] array = new object[4];
							object obj = *(uint*)((byte*)unsafePtr + num23);
							long num24 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L + 4L;
							array[0] = obj;
							object obj2 = *(uint*)((byte*)unsafePtr + num24);
							long num25 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L + 8L;
							array[1] = obj2;
							object obj3 = *(uint*)((byte*)unsafePtr + num25);
							long num26 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L + 12L;
							array[2] = obj3;
							array[3] = *(uint*)((byte*)unsafePtr + num26);
							text += string.Format("uint4({0}, {1}, {2}, {3})", array);
							break;
						}
						case 8:
						{
							uint num20 = num2 + 1;
							long num21 = ((int)num20 & 0x3FFFFFFFFFFFFFFFL) * 4L + 8L;
							long num22 = ((int)num20 & 0x3FFFFFFFFFFFFFFFL) * 4L;
							text += $"float3({(global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + num22)))}, {(global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + (num22 + 4L))))}, {(global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + num21)))})";
							break;
						}
						case 7:
						{
							uint num17 = num2 + 1;
							long num18 = ((int)num17 & 0x3FFFFFFFFFFFFFFFL) * 4L + 8L;
							long num19 = ((int)num17 & 0x3FFFFFFFFFFFFFFFL) * 4L;
							text += $"int3({*(int*)((byte*)unsafePtr + num19)}, {*(int*)((byte*)unsafePtr + (num19 + 4L))}, {*(int*)((byte*)unsafePtr + num18)})";
							break;
						}
						case 6:
						{
							uint num13 = num2 + 1;
							long num14 = ((int)num13 & 0x3FFFFFFFFFFFFFFFL) * 4L + 8L;
							long num15 = ((int)num13 & 0x3FFFFFFFFFFFFFFFL) * 4L;
							text += $"uint3({*(uint*)((byte*)unsafePtr + num15)}, {*(uint*)((byte*)unsafePtr + (num15 + 4L))}, {*(uint*)((byte*)unsafePtr + num14)})";
							num16 = num13;
							continue;
						}
						case 5:
						{
							long num12 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L;
							text += $"float2({(global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + num12)))}, {(global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + (num12 + 4L))))})";
							break;
						}
						case 4:
						{
							long num11 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L;
							text += $"int2({*(int*)((byte*)unsafePtr + num11)}, {*(int*)((byte*)unsafePtr + (num11 + 4L))})";
							break;
						}
						case 3:
						{
							long num10 = ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L;
							text += $"uint2({*(uint*)((byte*)unsafePtr + num10)}, {*(uint*)((byte*)unsafePtr + (num10 + 4L))})";
							break;
						}
						case 2:
							text += $"{(global::System.BitConverter.Int32BitsToSingle(*(int*)((byte*)unsafePtr + ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L)))}f";
							break;
						case 1:
							text += (int)(*(int*)((byte*)unsafePtr + ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * 4L));
							break;
						default:
							text += $"{*(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(data) + ((int)(num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint))}u";
							break;
						}
						num16 = num2 + 1;
					}
					else
					{
						num16 = num;
					}
				}
				if (!flag)
				{
					m_OutputLine = text;
					m_OutputAction(text);
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex == null)
				{
					return;
				}
				throw;
			}
		}

		public void EndFrame()
		{
			int frameCounter = m_FrameCounter;
			global::System.Collections.Generic.List<global::UnityEngine.GraphicsBuffer> outputBuffers = m_OutputBuffers;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.AsyncGPUReadbackRequest> readbackRequests = m_ReadbackRequests;
			AsyncGPUReadbackRequest value = AsyncGPUReadback.Request(outputBuffers[frameCounter - (int)((uint)((frameCounter >= 0) ? frameCounter : (frameCounter + 3)) >> 2 << 2)], m_BufferReadCompleteAction);
			readbackRequests[frameCounter - (int)((uint)((frameCounter >= 0) ? frameCounter : (frameCounter + 3)) >> 2 << 2)] = value;
			int frameCounter2 = m_FrameCounter;
			m_FrameCleared = false;
			m_FrameCounter = frameCounter2 + 1;
		}

		public void DefaultOutput(string line)
		{
			global::UnityEngine.Debug.Log(line);
		}
	}
}
