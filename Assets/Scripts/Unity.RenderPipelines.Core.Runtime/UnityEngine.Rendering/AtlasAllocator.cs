using System;

namespace UnityEngine.Rendering
{
	internal class AtlasAllocator
	{
		internal class AtlasNode
		{
			public AtlasNode m_RightChild;

			public AtlasNode m_BottomChild;

			public global::UnityEngine.Vector4 m_Rect = default;

			public AtlasNode Allocate(ref ObjectPool<AtlasNode> pool, int width, int height, bool powerOfTwoPadding)
			{
				AtlasNode atlasNode = this;
				AtlasNode atlasNode2;
				while (true)
				{
					AtlasNode rightChild = atlasNode.m_RightChild;
					if (rightChild != null)
					{
						atlasNode2 = rightChild.Allocate(ref pool, width, height, powerOfTwoPadding);
						if (atlasNode2 != null)
						{
							break;
						}
						atlasNode = atlasNode.m_BottomChild;
						continue;
					}
					float x = atlasNode.m_Rect.x;
					float num;
					float num2;
					if (!powerOfTwoPadding)
					{
						num = 0f;
						num2 = 0f;
					}
					else
					{
						float y = atlasNode.m_Rect.y;
						int num3;
						if (x == float.PositiveInfinity)
						{
							num3 = int.MinValue;
						}
						else
						{
							float num4 = x;
							num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
						}
						int num5 = num3;
						int num6;
						if (x == float.PositiveInfinity)
						{
							num6 = int.MinValue;
						}
						else
						{
							float num7 = x;
							num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
						}
						int num8 = num6;
						int num9 = width;
						int num10 = num8;
						float num11 = num5 - num9 switch
						{
							0 => 0, 
							-1 => -num10, 
							_ => num10 / num9, 
						} * width;
						int num12;
						if (y == float.PositiveInfinity)
						{
							num12 = int.MinValue;
						}
						else
						{
							float num13 = y;
							num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
						}
						int num14 = num12;
						int num15;
						if (y == float.PositiveInfinity)
						{
							num15 = int.MinValue;
						}
						else
						{
							float num16 = y;
							num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
						}
						int num17 = num15;
						int num18 = height;
						int num19 = num17;
						num2 = num14 - num18 switch
						{
							0 => 0, 
							-1 => -num19, 
							_ => num19 / num18, 
						} * height;
						num = num11;
					}
					if (x - num >= (float)width)
					{
						if (!(atlasNode.m_Rect.y - num2 >= (float)height))
						{
							atlasNode2 = null;
							break;
						}
						atlasNode.m_RightChild = pool.Get();
						atlasNode.m_BottomChild = pool.Get();
						float z = atlasNode.m_Rect.z;
						float w = atlasNode.m_Rect.w;
						float x2 = atlasNode.m_Rect.x;
						float y2 = atlasNode.m_Rect.y;
						AtlasNode rightChild2 = atlasNode.m_RightChild;
						atlasNode.m_Rect = new global::UnityEngine.Vector4
						{
							x = x2 - num,
							y = y2 - num2,
							z = num + z,
							w = num2 + w
						};
						rightChild2.m_Rect.z = num + z + (float)width;
						rightChild2.m_Rect.w = num2 + w;
						rightChild2.m_Rect.x = x2 - num - (float)width;
						AtlasNode bottomChild;
						if (width > height)
						{
							rightChild2.m_Rect.y = height;
							bottomChild = atlasNode.m_BottomChild;
							float z2 = atlasNode.m_Rect.z;
							bottomChild.m_Rect.z = z2;
							float w2 = atlasNode.m_Rect.w;
							bottomChild.m_Rect.w = w2 + (float)height;
							float x3 = atlasNode.m_Rect.x;
							bottomChild.m_Rect.x = x3;
						}
						else
						{
							rightChild2.m_Rect.y = y2 - num2;
							bottomChild = atlasNode.m_BottomChild;
							float z3 = atlasNode.m_Rect.z;
							bottomChild.m_Rect.z = z3;
							float w3 = atlasNode.m_Rect.w;
							bottomChild.m_Rect.w = w3 + (float)height;
							bottomChild.m_Rect.x = width;
						}
						float y3 = atlasNode.m_Rect.y;
						bottomChild.m_Rect.y = y3 - (float)height;
						atlasNode.m_Rect.x = width;
						atlasNode.m_Rect.y = height;
						atlasNode2 = atlasNode;
					}
					else
					{
						atlasNode2 = null;
					}
					break;
				}
				return atlasNode2;
			}

			public void Release(ref ObjectPool<AtlasNode> pool)
			{
				AtlasNode rightChild = m_RightChild;
				if (rightChild != null)
				{
					rightChild.Release(ref pool);
					m_BottomChild.Release(ref pool);
					pool.Release(m_RightChild);
					pool.Release(m_BottomChild);
				}
				m_RightChild = null;
				m_BottomChild = null;
				m_Rect = global::UnityEngine.Vector4.zero;
			}
		}

		private AtlasNode m_Root;

		private int m_Width;

		private int m_Height;

		private bool powerOfTwoPadding;

		private ObjectPool<AtlasNode> m_NodePool;

		public AtlasAllocator(int width, int height, bool potPadding)
		{
			m_Root = new AtlasNode();
			m_Root.m_Rect = new global::UnityEngine.Vector4
			{
				x = width,
				y = height
			};
			m_Width = width;
			m_Height = height;
			powerOfTwoPadding = potPadding;
			m_NodePool = new ObjectPool<AtlasNode>((AtlasNode _) =>
			{
			}, (AtlasNode _) =>
			{
			});
		}

		public bool Allocate(ref global::UnityEngine.Vector4 result, int width, int height)
		{
			AtlasNode atlasNode = m_Root.Allocate(powerOfTwoPadding: powerOfTwoPadding, pool: ref m_NodePool, width: width, height: height);
			result = atlasNode?.m_Rect ?? global::UnityEngine.Vector4.zero;
			return atlasNode != null;
		}

		public void Reset()
		{
			m_Root.Release(ref m_NodePool);
			AtlasNode root = m_Root;
			if (root == null)
			{
				throw new global::System.NullReferenceException();
			}
			int width = m_Width;
			int height = m_Height;
			root.m_Rect = new global::UnityEngine.Vector4
			{
				x = width,
				y = height
			};
		}
	}
}
