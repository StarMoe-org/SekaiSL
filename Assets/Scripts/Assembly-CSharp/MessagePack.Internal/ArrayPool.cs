using System;
using System.Threading;

namespace MessagePack.Internal
{
	internal class ArrayPool<T>
	{
		private readonly int bufferLength;

		private readonly object gate;

		private int index;

		private T[][] buffers;

		public ArrayPool(int bufferLength)
		{
			this.bufferLength = bufferLength;
			buffers = new T[4][];
			gate = new object();
		}

		public T[] Rent()
		{
			object obj = gate;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				T[][] array = buffers;
				int num = index;
				int num2 = array.Length;
				long num3;
				if (num < num2)
				{
					num3 = (uint)num;
				}
				else
				{
					global::System.Array.Resize(ref buffers, (num2 & 0x7FFFFFFF) << 1);
					array = buffers;
					num3 = (uint)index;
				}
				if (array[(nint)num3] == null)
				{
					T[] array2 = new T[bufferLength];
					if (array2 != null)
					{
						object obj2 = array2;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num3] = array2;
						array = buffers;
						num3 = (uint)index;
					}
					else
					{
						array[(nint)num3] = array2;
						array = buffers;
						num3 = (uint)index;
					}
				}
				T[] result = array[(nint)num3];
				array[(nint)num3] = null;
				index++;
				return result;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public void Return(T[] array)
		{
			if (bufferLength == array.Length)
			{
				object obj = gate;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(obj, ref lockTaken);
					int num = index;
					if (num != 0)
					{
						T[][] array2 = buffers;
						index = num + -1;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(array)) ? null : array) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array2[num + -1] = array;
					}
					return;
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(obj);
					}
				}
			}
			throw new global::System.InvalidOperationException("return buffer is not from pool");
		}
	}
}
