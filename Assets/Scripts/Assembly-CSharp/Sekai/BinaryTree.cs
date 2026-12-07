using System;
using System.Collections.Generic;

namespace Sekai
{
	public class BinaryTree<T> where T : global::System.IComparable<T>
	{
		private BinaryTreeNode<T> m_Root;

		public bool Add(T value)
		{
			BinaryTreeNode<T> binaryTreeNode = m_Root;
			if (binaryTreeNode != null)
			{
				while (true)
				{
					T value2 = binaryTreeNode.Value;
					int num = value.CompareTo(value2);
					if (num != 0)
					{
						if ((uint)num >> 31 << 31 == 0)
						{
							BinaryTreeNode<T> rightNode = binaryTreeNode.RightNode;
							if (rightNode == null)
							{
								break;
							}
							binaryTreeNode = rightNode;
						}
						else
						{
							BinaryTreeNode<T> leftNode = binaryTreeNode.LeftNode;
							if (leftNode == null)
							{
								break;
							}
							binaryTreeNode = leftNode;
						}
						continue;
					}
					return false;
				}
			}
			else
			{
				binaryTreeNode = null;
			}
			BinaryTreeNode<T> binaryTreeNode2 = new BinaryTreeNode<T>(value);
			if (m_Root != null)
			{
				T value2 = binaryTreeNode.Value;
				if ((uint)value.CompareTo(value2) >> 31 << 31 == 0)
				{
					binaryTreeNode.SetRight(binaryTreeNode2);
				}
				else
				{
					binaryTreeNode.SetLeft(binaryTreeNode2);
				}
			}
			else
			{
				m_Root = binaryTreeNode2;
			}
			return true;
		}

		public bool Remove(T value)
		{
			if (value == null)
			{
				return false;
			}
			BinaryTreeNode<T> root = m_Root;
			T value2 = value;
			try
			{
				m_Root = Remove(root, value2);
			}
			catch (global::System.Exception)
			{
				return false;
			}
			return true;
		}

		public BinaryTreeNode<T> Find(T value)
		{
			if (value != null)
			{
				return Find(m_Root, value);
			}
			return null;
		}

		public T GetMinValue()
		{
			return GetMinValue(m_Root);
		}

		public global::System.Collections.Generic.List<global::Sekai.BinaryTreeNode<T>> GetTraversalNodes()
		{
			global::System.Collections.Generic.List<global::Sekai.BinaryTreeNode<T>> list;
			if (m_Root != null)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.BinaryTreeNode<T>>();
				GetTraversalNodes(m_Root, ref list);
			}
			else
			{
				list = null;
			}
			return list;
		}

		private BinaryTreeNode<T> Remove(BinaryTreeNode<T> parent, T value)
		{
			if (value != null)
			{
				BinaryTreeNode<T> binaryTreeNode;
				if (parent == null)
				{
					binaryTreeNode = null;
				}
				else
				{
					int num = value.CompareTo(parent.Value);
					if ((uint)num >> 31 << 31 == 0)
					{
						if (num != 0)
						{
							parent.SetRight(Remove(parent.RightNode, value));
							binaryTreeNode = parent;
						}
						else
						{
							BinaryTreeNode<T> leftNode = parent.LeftNode;
							binaryTreeNode = parent.RightNode;
							if (leftNode != null)
							{
								if (binaryTreeNode != null)
								{
									parent.SetValue(GetMinValue(parent.RightNode));
									parent.SetRight(Remove(parent.RightNode, parent.Value));
									binaryTreeNode = parent;
								}
								else
								{
									binaryTreeNode = parent.LeftNode;
								}
							}
						}
					}
					else
					{
						parent.SetLeft(Remove(parent.LeftNode, value));
						binaryTreeNode = parent;
					}
				}
				return binaryTreeNode;
			}
			throw new global::System.NullReferenceException("[BinaryTree.Remove] value is null.");
		}

		private BinaryTreeNode<T> Find(BinaryTreeNode<T> parent, T value)
		{
			if (parent == null)
			{
				return null;
			}
			if (value != null)
			{
				T value2 = parent.Value;
				int num = value.CompareTo(value2);
				if ((uint)num >> 31 << 31 == 0)
				{
					if (num == 0)
					{
						return parent;
					}
					return Find(parent.RightNode, value);
				}
				return Find(parent.LeftNode, value);
			}
			return null;
		}

		private T GetMinValue(BinaryTreeNode<T> node)
		{
			T val = default;
			if (node != null)
			{
				val = node.Value;
				BinaryTreeNode<T> binaryTreeNode = node;
				while (binaryTreeNode.LeftNode != null)
				{
					val = binaryTreeNode.LeftNode.Value;
					binaryTreeNode = binaryTreeNode.LeftNode;
				}
				return val;
			}
			throw new global::System.NullReferenceException("[BinaryTree.GetMinValue] node is null.");
		}

		private void GetTraversalNodes(BinaryTreeNode<T> node, ref global::System.Collections.Generic.List<global::Sekai.BinaryTreeNode<T>> list)
		{
			if (node != null && list != null)
			{
				GetTraversalNodes(node.LeftNode, ref list);
				list.Add(node);
				GetTraversalNodes(node.RightNode, ref list);
			}
		}
	}
}
