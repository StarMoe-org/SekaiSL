using System;

namespace Sekai
{
	public class BinaryTreeNode<T> where T : global::System.IComparable<T>
	{
		private T _Value;

		private BinaryTreeNode<T> _LeftNode;

		private BinaryTreeNode<T> _RightNode;

		public T Value
		{
			get
			{
				return _Value;
			}
			private set
			{
				_Value = value;
			}
		}

		public BinaryTreeNode<T> LeftNode
		{
			get
			{
				return _LeftNode;
			}
			private set
			{
				_LeftNode = value;
			}
		}

		public BinaryTreeNode<T> RightNode
		{
			get
			{
				return _RightNode;
			}
			private set
			{
				_RightNode = value;
			}
		}

		public BinaryTreeNode(T value)
		{
			Value = value;
			LeftNode = null;
			RightNode = null;
		}

		public void SetValue(T value)
		{
			Value = value;
		}

		public void SetLeft(BinaryTreeNode<T> node)
		{
			LeftNode = node;
		}

		public void SetRight(BinaryTreeNode<T> node)
		{
			RightNode = node;
		}
	}
}
