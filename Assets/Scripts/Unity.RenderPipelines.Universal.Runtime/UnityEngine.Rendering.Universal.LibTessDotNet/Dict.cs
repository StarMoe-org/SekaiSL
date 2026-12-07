namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal class Dict<TValue> where TValue : class
	{
		public class Node
		{
			internal TValue _key;

			internal Node _prev;

			internal Node _next;

			public TValue Key => _key;

			public Node Prev => _prev;

			public Node Next => _next;
		}

		public delegate bool LessOrEqual(TValue lhs, TValue rhs);

		private LessOrEqual _leq;

		private Node _head;

		public Dict(LessOrEqual leq)
		{
			_leq = leq;
			_head = new Node
			{
				_key = null
			};
			Node head = _head;
			head._prev = head;
			Node head2 = _head;
			head2._next = head2;
		}

		public Node Insert(TValue key)
		{
			return InsertBefore(_head, key);
		}

		public Node InsertBefore(Node node, TValue key)
		{
			Node node2 = node;
			TValue key2;
			do
			{
				node2 = node2._prev;
				key2 = node2._key;
			}
			while (key2 != null && !_leq(key2, key));
			Node node3 = new Node();
			node3._key = key;
			node3._next = node2._next;
			node2._next._prev = node3;
			node3._prev = node2;
			node2._next = node3;
			return node3;
		}

		public Node Find(TValue key)
		{
			Node node = _head;
			while (true)
			{
				node = node._next;
				TValue key2 = node._key;
				if (key2 == null)
				{
					break;
				}
				if (!_leq(key, key2))
				{
					continue;
				}
				return node;
			}
			return node;
		}

		public Node Min()
		{
			return _head._next;
		}

		public void Remove(Node node)
		{
			node._next._prev = node._prev;
			node._prev._next = node._next;
		}
	}
}
