using System;

namespace CP
{
	public abstract class TExpandableBuffer<T> : global::System.IDisposable
	{
		protected const int CAPACITY_DEFAULT = 512;

		protected const int EXPAND_SIZE_DEFAULT = 512;

		private T[] _buffer;

		private int _expandSize = 512;

		public int Length
		{
			get
			{
				return _buffer?.Length ?? 0;
			}
			set
			{
				if (Length < value)
				{
					int length = Length;
					Expand(global::System.Math.Max(value, _expandSize + length));
				}
			}
		}

		public abstract int ElementSize { get; }

		public int Position { get; protected internal set; }

		public T[] Buffer
		{
			get
			{
				return _buffer;
			}
			private set
			{
				if (value != null)
				{
					T[] buffer = _buffer;
					if (buffer == null)
					{
						Position = 0;
					}
					else
					{
						int num = value.Length;
						int num2 = buffer.Length;
						TExpandableBuffer<T> tExpandableBuffer = BlockCopy(buffer, 0, value, 0, (num >= num2) ? num2 : num);
					}
				}
				else
				{
					Position = 0;
				}
				_buffer = value;
			}
		}

		public TExpandableBuffer()
			: this(512, 512)
		{
		}

		public TExpandableBuffer(int capacity, int expandSize = 512)
		{
			_expandSize = expandSize;
			Buffer = new T[capacity];
		}

		public TExpandableBuffer<T> Append(T[] bytes)
		{
			return CopyFrom(bytes);
		}

		public TExpandableBuffer<T> Append(T[] bytes, int length)
		{
			return CopyFrom(bytes, 0, length);
		}

		public int CalcByteLength(int elementLength)
		{
			return ElementSize * elementLength;
		}

		public TExpandableBuffer<T> CopyFrom(T[] src)
		{
			return CopyFrom(src, 0, src.Length);
		}

		public TExpandableBuffer<T> CopyFrom(T[] src, int offset, int length)
		{
			Length = Position + length;
			TExpandableBuffer<T> tExpandableBuffer = BlockCopy(src, offset, Buffer, Position, length);
			Position += length;
			return this;
		}

		public TExpandableBuffer<T> CopyFrom(TExpandableBuffer<T> src, int offset, int length)
		{
			return CopyFrom(src.Buffer, offset, length);
		}

		public abstract TExpandableBuffer<T> CopyFromBytes(byte[] src, int offset, int length);

		public TExpandableBuffer<T> CopyTo(T[] dst, int dstOffset, int length)
		{
			return CopyTo(0, dst, dstOffset, length);
		}

		public TExpandableBuffer<T> CopyTo(int offset, T[] dst, int dstOffset, int length)
		{
			TExpandableBuffer<T> tExpandableBuffer = BlockCopy(Buffer, offset, dst, dstOffset, length);
			return this;
		}

		public TExpandableBuffer<T> BlockCopy(byte[] src, int offset, int length)
		{
			return CopyFromBytes(src, offset, length);
		}

		public int Seek(int position)
		{
			int result;
			if (Length > position)
			{
				result = Position;
				Position = position;
			}
			else
			{
				result = -1;
			}
			return result;
		}

		public TExpandableBuffer<T> Rewind()
		{
			Position = 0;
			return this;
		}

		public void Dispose()
		{
			Buffer = null;
		}

		public abstract TExpandableBuffer<T> BlockCopy(T[] src, int srcOffset, T[] dst, int dstOffset, int copyLength);

		private void Expand()
		{
			int length = Length;
			Expand(_expandSize + length);
		}

		private void Expand(int bufferLength)
		{
			Buffer = new T[bufferLength];
		}
	}
}
