using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	internal class AtlasAllocatorDynamic
	{
		private class AtlasNodePool
		{
			internal AtlasNode[] m_Nodes;

			private short m_Next;

			private short m_FreelistHead;

			public AtlasNodePool(short capacity)
			{
				m_Nodes = new AtlasNode[capacity];
				m_Next = 0;
				m_FreelistHead = -1;
			}

			public void Dispose()
			{
				m_Nodes = null;
				m_Next = 0;
				m_FreelistHead = -1;
			}

			public void Clear()
			{
				m_Next = 0;
				m_FreelistHead = -1;
			}

			public short AtlasNodeCreate(short parent)
			{
				short freelistHead = m_FreelistHead;
				AtlasNode[] nodes = m_Nodes;
				short num;
				if (freelistHead + 1L != 0L)
				{
					short freelistNext = nodes[freelistHead].m_FreelistNext;
					global::UnityEngine.Vector4 zero = global::UnityEngine.Vector4.zero;
					nodes[freelistHead] = new AtlasNode
					{
						m_Self = freelistHead,
						m_Parent = parent,
						m_LeftChild = -1,
						m_RightChild = -1,
						m_FreelistNext = -1,
						m_Rect = zero
					};
					num = m_FreelistHead;
					m_FreelistHead = freelistNext;
				}
				else
				{
					short next = m_Next;
					global::UnityEngine.Vector4 zero2 = global::UnityEngine.Vector4.zero;
					nodes[next] = new AtlasNode
					{
						m_Self = next,
						m_Parent = parent,
						m_LeftChild = -1,
						m_RightChild = -1,
						m_FreelistNext = -1,
						m_Rect = zero2
					};
					num = m_Next;
					m_Next = (short)((ushort)num + (ushort)1);
				}
				return num;
			}

			public void AtlasNodeFree(short index)
			{
				AtlasNode[] nodes = m_Nodes;
				if ((uint)index >= (uint)nodes.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				short freelistHead = m_FreelistHead;
				nodes[index].m_FreelistNext = freelistHead;
				m_FreelistHead = index;
			}
		}

		[StructLayout((LayoutKind)2)]
		private struct AtlasNode
		{
			private enum AtlasNodeFlags : uint
			{
				IsOccupied = 1u
			}

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
			public short m_Self;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(2)]
			public short m_Parent;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(4)]
			public short m_LeftChild;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(6)]
			public short m_RightChild;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(8)]
			public short m_FreelistNext;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(10)]
			public ushort m_Flags;

			[global::System.Runtime.InteropServices.FieldOffsetAttribute(16)]
			public global::UnityEngine.Vector4 m_Rect;

			public AtlasNode(short self, short parent)
			{
				m_Self = self;
				m_Parent = parent;
				m_LeftChild = -1;
				m_RightChild = -1;
				m_FreelistNext = -1;
				m_Flags = 0;
				m_Rect = global::UnityEngine.Vector4.zero;
			}

			public bool IsOccupied()
			{
				return (ushort)(m_Flags & (ushort)1) != (ushort)0;
			}

			public void SetIsOccupied()
			{
				m_Flags |= (ushort)1;
			}

			public void ClearIsOccupied()
			{
				m_Flags = (ushort)((ushort)((uint)m_Flags >> (1 & 0xF)) << (1 & 0xF));
			}

			public bool IsLeafNode()
			{
				return m_LeftChild == -1;
			}

			public short Allocate(AtlasNodePool pool, int width, int height)
			{
				short num;
				AtlasNode[] nodes3;
				short leftChild6Holder = default;
				ref short leftChild6 = ref leftChild6Holder;
				long num5;
				float num6;
				short leftChild10Holder = default;
				ref short leftChild10 = ref leftChild10Holder;
				long num9;
				float num10;
				if (((width >= height) ? height : width) < 1)
				{
					num = -1;
				}
				else
				{
					short leftChild = m_LeftChild;
					if ((ushort)leftChild != ushort.MaxValue)
					{
						ref AtlasNode reference = ref this;
						while (true)
						{
							AtlasNode[] nodes = pool.m_Nodes;
							if ((uint)leftChild >= (uint)nodes.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num = nodes[leftChild].Allocate(pool, width, height);
							if ((ushort)(short)(~(ushort)num) != 0)
							{
								break;
							}
							AtlasNode[] nodes2 = pool.m_Nodes;
							short rightChild = reference.m_RightChild;
							leftChild = nodes2[rightChild].m_LeftChild;
							if ((ushort)leftChild == ushort.MaxValue)
							{
								if ((byte)(sbyte)((byte)nodes2[rightChild].m_Flags & (byte)1) == (byte)0)
								{
									if (nodes2[rightChild].m_Rect.x < (float)width)
									{
										num = -1;
									}
									else
									{
										if (!(nodes2[rightChild].m_Rect.y < (float)height))
										{
											short leftChild11 = pool.AtlasNodeCreate(nodes2[rightChild].m_Self);
											nodes2[rightChild].m_LeftChild = leftChild11;
											short rightChild8 = pool.AtlasNodeCreate(nodes2[rightChild].m_Self);
											nodes2[rightChild].m_RightChild = rightChild8;
											nodes3 = pool.m_Nodes;
											if (nodes3 == null)
											{
												throw new global::System.NullReferenceException();
											}
											short leftChild12 = nodes2[rightChild].m_LeftChild;
											int num11 = nodes3.Length;
											if ((uint)leftChild12 >= (uint)num11)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											float x3 = nodes2[rightChild].m_Rect.x;
											float y3 = nodes2[rightChild].m_Rect.y;
											if (!(x3 - (float)width >= y3 - (float)height))
											{
												nodes3[leftChild12].m_Rect.x = x3;
												nodes3[nodes2[rightChild].m_LeftChild].m_Rect.y = height;
												short leftChild13 = nodes2[rightChild].m_LeftChild;
												if ((uint)leftChild13 >= (uint)num11)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												float z5 = nodes2[rightChild].m_Rect.z;
												nodes3[leftChild13].m_Rect.z = z5;
												short leftChild14 = nodes2[rightChild].m_LeftChild;
												if ((uint)leftChild14 >= (uint)num11)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												float w5 = nodes2[rightChild].m_Rect.w;
												nodes3[leftChild14].m_Rect.w = w5;
												short rightChild9 = nodes2[rightChild].m_RightChild;
												if ((uint)rightChild9 >= (uint)num11)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												float x4 = nodes2[rightChild].m_Rect.x;
												nodes3[rightChild9].m_Rect.x = x4;
												nodes3[nodes2[rightChild].m_RightChild].m_Rect.y = y3 - (float)height;
												short rightChild10 = nodes2[rightChild].m_RightChild;
												if ((uint)rightChild10 >= (uint)num11)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												float z6 = nodes2[rightChild].m_Rect.z;
												nodes3[rightChild10].m_Rect.z = z6;
												short rightChild11 = nodes2[rightChild].m_RightChild;
												if ((uint)rightChild11 >= (uint)num11)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												float w6 = nodes2[rightChild].m_Rect.w;
												nodes3[rightChild11].m_Rect.w = w6 + (float)height;
												short leftChild15 = nodes2[rightChild].m_LeftChild;
												if ((uint)leftChild15 >= (uint)num11)
												{
													throw new global::System.IndexOutOfRangeException();
												}
												float num12 = x3 - (float)width;
												ulong num13 = (uint)leftChild15;
												leftChild6 = ref nodes2[rightChild].m_LeftChild;
												num5 = (long)num13;
												num6 = num12;
												goto IL_0d47;
											}
											nodes3[leftChild12].m_Rect.x = width;
											nodes3[nodes2[rightChild].m_LeftChild].m_Rect.y = y3;
											short leftChild16 = nodes2[rightChild].m_LeftChild;
											if ((uint)leftChild16 >= (uint)num11)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											float z7 = nodes2[rightChild].m_Rect.z;
											nodes3[leftChild16].m_Rect.z = z7;
											short leftChild17 = nodes2[rightChild].m_LeftChild;
											if ((uint)leftChild17 >= (uint)num11)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											float w7 = nodes2[rightChild].m_Rect.w;
											nodes3[leftChild17].m_Rect.w = w7;
											nodes3[nodes2[rightChild].m_RightChild].m_Rect.x = x3 - (float)width;
											short rightChild12 = nodes2[rightChild].m_RightChild;
											if ((uint)rightChild12 >= (uint)num11)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											float y4 = nodes2[rightChild].m_Rect.y;
											nodes3[rightChild12].m_Rect.y = y4;
											short rightChild13 = nodes2[rightChild].m_RightChild;
											if ((uint)rightChild13 >= (uint)num11)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											float z8 = nodes2[rightChild].m_Rect.z;
											nodes3[rightChild13].m_Rect.z = z8 + (float)width;
											short rightChild14 = nodes2[rightChild].m_RightChild;
											if ((uint)rightChild14 >= (uint)num11)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											float w8 = nodes2[rightChild].m_Rect.w;
											nodes3[rightChild14].m_Rect.w = w8;
											short leftChild18 = nodes2[rightChild].m_LeftChild;
											if ((uint)leftChild18 >= (uint)num11)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											float num14 = y3 - (float)height;
											ulong num15 = (uint)leftChild18;
											leftChild10 = ref nodes2[rightChild].m_LeftChild;
											num9 = (long)num15;
											num10 = num14;
											goto IL_1033;
										}
										num = -1;
									}
								}
								else
								{
									num = -1;
								}
								return num;
							}
							reference = ref nodes2[rightChild];
						}
					}
					else if ((byte)(sbyte)((byte)m_Flags & (byte)1) != (byte)0)
					{
						num = -1;
					}
					else if (m_Rect.x < (float)width)
					{
						num = -1;
					}
					else
					{
						if (!(m_Rect.y < (float)height))
						{
							m_LeftChild = pool.AtlasNodeCreate(m_Self);
							m_RightChild = pool.AtlasNodeCreate(m_Self);
							nodes3 = pool.m_Nodes;
							short leftChild2 = m_LeftChild;
							int num2 = nodes3.Length;
							if ((uint)leftChild2 >= (uint)num2)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float x = m_Rect.x;
							float y = m_Rect.y;
							if (!(x - (float)width >= y - (float)height))
							{
								nodes3[leftChild2].m_Rect.x = x;
								nodes3[m_LeftChild].m_Rect.y = height;
								short leftChild3 = m_LeftChild;
								float z = m_Rect.z;
								nodes3[leftChild3].m_Rect.z = z;
								short leftChild4 = m_LeftChild;
								float w = m_Rect.w;
								nodes3[leftChild4].m_Rect.w = w;
								short rightChild2 = m_RightChild;
								float x2 = m_Rect.x;
								nodes3[rightChild2].m_Rect.x = x2;
								nodes3[m_RightChild].m_Rect.y = y - (float)height;
								short rightChild3 = m_RightChild;
								float z2 = m_Rect.z;
								nodes3[rightChild3].m_Rect.z = z2;
								short rightChild4 = m_RightChild;
								float w2 = m_Rect.w;
								nodes3[rightChild4].m_Rect.w = w2 + (float)height;
								short leftChild5 = m_LeftChild;
								if ((uint)leftChild5 >= (uint)num2)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								float num3 = x - (float)width;
								ulong num4 = (uint)leftChild5;
								leftChild6 = ref m_LeftChild;
								num5 = (long)num4;
								num6 = num3;
								goto IL_0d47;
							}
							nodes3[leftChild2].m_Rect.x = width;
							nodes3[m_LeftChild].m_Rect.y = y;
							short leftChild7 = m_LeftChild;
							float z3 = m_Rect.z;
							nodes3[leftChild7].m_Rect.z = z3;
							short leftChild8 = m_LeftChild;
							float w3 = m_Rect.w;
							nodes3[leftChild8].m_Rect.w = w3;
							nodes3[m_RightChild].m_Rect.x = x - (float)width;
							short rightChild5 = m_RightChild;
							float y2 = m_Rect.y;
							nodes3[rightChild5].m_Rect.y = y2;
							short rightChild6 = m_RightChild;
							float z4 = m_Rect.z;
							nodes3[rightChild6].m_Rect.z = z4 + (float)width;
							short rightChild7 = m_RightChild;
							float w4 = m_Rect.w;
							nodes3[rightChild7].m_Rect.w = w4;
							short leftChild9 = m_LeftChild;
							if ((uint)leftChild9 >= (uint)num2)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float num7 = y - (float)height;
							ulong num8 = (uint)leftChild9;
							leftChild10 = ref m_LeftChild;
							num9 = (long)num8;
							num10 = num7;
							goto IL_1033;
						}
						num = -1;
					}
				}
				return num;
				IL_0d47:
				if (!(num6 < 1f))
				{
					num = nodes3[(nint)num5].Allocate(pool, width, height);
					if ((ushort)(short)((uint)(ushort)num >> (0xF & 0xF)) << 15 == 0)
					{
						AtlasNode[] nodes4 = pool.m_Nodes;
						if ((uint)(ushort)num >= (uint)nodes4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						long num16 = (ushort)num;
						ushort flags = nodes4[(nint)num16].m_Flags;
						nodes4[(nint)num16].m_Flags = (ushort)(flags | (ushort)1);
					}
				}
				else
				{
					ushort flags2 = nodes3[(nint)num5].m_Flags;
					nodes3[(nint)num5].m_Flags = (ushort)(flags2 | (ushort)1);
					num = leftChild6;
				}
				return num;
				IL_1033:
				if (num10 < 1f)
				{
					ushort flags3 = nodes3[(nint)num9].m_Flags;
					nodes3[(nint)num9].m_Flags = (ushort)(flags3 | (ushort)1);
					num = leftChild10;
				}
				else
				{
					num = nodes3[(nint)num9].Allocate(pool, width, height);
					if ((ushort)(short)((uint)(ushort)num >> (0xF & 0xF)) << 15 == 0)
					{
						AtlasNode[] nodes4 = pool.m_Nodes;
						if ((uint)(ushort)num >= (uint)nodes4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						long num16 = (ushort)num;
						ushort flags = nodes4[(nint)num16].m_Flags;
						nodes4[(nint)num16].m_Flags = (ushort)(flags | (ushort)1);
					}
				}
				return num;
			}

			public void ReleaseChildren(AtlasNodePool pool)
			{
				short leftChild = m_LeftChild;
				if (leftChild != -1)
				{
					AtlasNode[] nodes = pool.m_Nodes;
					if ((uint)leftChild >= (uint)nodes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					nodes[leftChild].ReleaseChildren(pool);
					AtlasNode[] nodes2 = pool.m_Nodes;
					short rightChild = m_RightChild;
					if ((uint)rightChild >= (uint)nodes2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					nodes2[rightChild].ReleaseChildren(pool);
					pool.AtlasNodeFree(m_LeftChild);
					pool.AtlasNodeFree(m_RightChild);
					m_LeftChild = -1;
					m_RightChild = -1;
				}
			}

			public void ReleaseAndMerge(AtlasNodePool pool)
			{
				short num = m_Self;
				AtlasNode[] nodes3;
				do
				{
					AtlasNode[] nodes = pool.m_Nodes;
					if ((uint)num >= (uint)nodes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					nodes[num].ReleaseChildren(pool);
					AtlasNode[] nodes2 = pool.m_Nodes;
					if ((uint)num >= (uint)nodes2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					ushort flags = nodes2[num].m_Flags;
					nodes2[num].m_Flags = (ushort)((ushort)((uint)flags >> (1 & 0xF)) << (1 & 0xF));
					nodes3 = pool.m_Nodes;
					int num2 = nodes3.Length;
					if ((uint)num >= (uint)num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = nodes3[num].m_Parent;
					if ((uint)num >> 31 << 31 != 0)
					{
						break;
					}
					if ((uint)(ushort)num >= (uint)num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
				}
				while (nodes3[(ushort)num].IsMergeNeeded(pool));
			}

			public bool IsMergeNeeded(AtlasNodePool pool)
			{
				AtlasNode[] nodes = pool.m_Nodes;
				short leftChild = m_LeftChild;
				if (nodes[leftChild].m_LeftChild == -1)
				{
					if ((byte)(sbyte)((byte)nodes[leftChild].m_Flags & (byte)1) != (byte)0)
					{
						return false;
					}
					short rightChild = m_RightChild;
					if (nodes[rightChild].m_LeftChild != -1)
					{
						return false;
					}
					return (byte)(sbyte)((byte)nodes[rightChild].m_Flags & (byte)1) == (byte)0;
				}
				return false;
			}
		}

		private int m_Width;

		private int m_Height;

		private AtlasNodePool m_Pool;

		private short m_Root;

		private global::System.Collections.Generic.Dictionary<int, short> m_NodeFromID;

		public AtlasAllocatorDynamic(int width, int height, int capacityAllocations)
		{
			m_Pool = new AtlasNodePool((short)((ushort)(capacityAllocations & 0x7FFF) << (1 & 0xF)));
			m_NodeFromID = new global::System.Collections.Generic.Dictionary<int, short>(capacityAllocations);
			short num = m_Pool.AtlasNodeCreate(-1);
			AtlasNodePool pool = m_Pool;
			m_Root = num;
			AtlasNode[] nodes = pool.m_Nodes;
			if ((uint)num >= (uint)nodes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			nodes[num].m_Rect = new global::UnityEngine.Vector4
			{
				x = width,
				y = height
			};
			m_Width = width;
			m_Height = height;
		}

		public bool Allocate(out global::UnityEngine.Vector4 result, int key, int width, int height)
		{
			AtlasNodePool pool = m_Pool;
			AtlasNode[] nodes = pool.m_Nodes;
			short root = m_Root;
			if ((uint)root >= (uint)nodes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			short num = nodes[root].Allocate(pool, width, height);
			if ((ushort)(short)((uint)(ushort)num >> (0xF & 0xF)) << 15 == 0)
			{
				AtlasNode[] nodes2 = m_Pool.m_Nodes;
				if ((uint)(ushort)num >= (uint)nodes2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				result = nodes2[(ushort)num].m_Rect;
				m_NodeFromID.Add(key, num);
			}
			else
			{
				result = global::UnityEngine.Vector4.zero;
			}
			return (byte)(sbyte)((byte)(ushort)(short)((uint)(ushort)num >> (0xF & 0xF)) ^ (byte)1) != 0;
		}

		public void Release(int key)
		{
			if (m_NodeFromID.TryGetValue(key, out var value))
			{
				AtlasNodePool pool = m_Pool;
				AtlasNode[] nodes = pool.m_Nodes;
				if ((uint)value >= (uint)nodes.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				nodes[value].ReleaseAndMerge(pool);
				bool flag = m_NodeFromID.Remove(key);
			}
		}

		public void Release()
		{
			AtlasNodePool pool = m_Pool;
			pool.Clear();
			short num = pool.AtlasNodeCreate(-1);
			AtlasNodePool pool2 = m_Pool;
			m_Root = num;
			AtlasNode[] nodes = pool2.m_Nodes;
			if ((uint)num >= (uint)nodes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int width = m_Width;
			int height = m_Height;
			nodes[num].m_Rect = new global::UnityEngine.Vector4
			{
				x = width,
				y = height
			};
			m_NodeFromID.Clear();
		}

		public string DebugStringFromRoot(int depthMax = -1)
		{
			short root = m_Root;
			string res = "";
			DebugStringFromNode(ref res, root, 0, depthMax);
			return res;
		}

		private void DebugStringFromNode(ref string res, short n, int depthCurrent = 0, int depthMax = -1)
		{
			string[] array = new string[16];
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = res;
			array[1] = "{[";
			int num = depthCurrent;
			array[2] = num.ToString();
			array[3] = "], isOccupied = ";
			if ((uint)n >= (uint)m_Pool.m_Nodes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (4u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[4] = (((byte)(sbyte)((byte)m_Pool.m_Nodes[n].m_Flags & (byte)1) != (byte)0) ? "true" : "false");
			array[5] = ", self = ";
			AtlasNode[] nodes = m_Pool.m_Nodes;
			if ((uint)n >= (uint)nodes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[6] = nodes[n].m_Self.ToString();
			array[7] = ", ";
			AtlasNode[] nodes2 = m_Pool.m_Nodes;
			if ((uint)n >= (uint)nodes2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[8] = nodes2[n].m_Rect.x.ToString();
			array[9] = ",";
			AtlasNode[] nodes3 = m_Pool.m_Nodes;
			if ((uint)n >= (uint)nodes3.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[10] = nodes3[n].m_Rect.y.ToString();
			array[11] = ", ";
			AtlasNode[] nodes4 = m_Pool.m_Nodes;
			if ((uint)n >= (uint)nodes4.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[12] = nodes4[n].m_Rect.z.ToString();
			array[13] = ", ";
			AtlasNode[] nodes5 = m_Pool.m_Nodes;
			if ((uint)n >= (uint)nodes5.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[14] = nodes5[n].m_Rect.w.ToString();
			array[15] = "}\n";
			res = string.Concat(array);
			if (depthMax == -1 || num < depthMax)
			{
				AtlasNodePool pool = m_Pool;
				AtlasNode[] nodes6 = pool.m_Nodes;
				if ((uint)n >= (uint)nodes6.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				short leftChild = nodes6[n].m_LeftChild;
				if ((uint)leftChild >> 31 << 31 == 0)
				{
					DebugStringFromNode(ref res, leftChild, num + 1, depthMax);
					pool = m_Pool;
				}
				AtlasNode[] nodes7 = pool.m_Nodes;
				if ((uint)n >= (uint)nodes7.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				short rightChild = nodes7[n].m_RightChild;
				if ((uint)rightChild >> 31 << 31 == 0)
				{
					DebugStringFromNode(ref res, rightChild, num + 1, depthMax);
				}
			}
		}
	}
}
