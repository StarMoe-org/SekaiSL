using System;
using System.IO;

namespace CP
{
	public class ExpandableByteBuffer : TExpandableBuffer<byte>
	{
		private static readonly int ELEMENT_SIZE = 1;

		public override int ElementSize => ELEMENT_SIZE;

		public ExpandableByteBuffer()
		{
		}

		public ExpandableByteBuffer(int capacity, int expandSize = 512)
			: base(capacity, expandSize)
		{
		}

		public override TExpandableBuffer<byte> CopyFromBytes(byte[] src, int offset, int length)
		{
			return CopyFrom(src, offset, length);
		}

		public bool Read(global::System.IO.Stream stream, int length)
		{
			Length = Position + length;
			int num = stream.Read(offset: Position, buffer: Buffer, count: length);
			if (num == length)
			{
				Position += length;
			}
			return num == length;
		}

		public override TExpandableBuffer<byte> BlockCopy(byte[] src, int srcOffset, byte[] dst, int dstOffset, int copyLength)
		{
			System.Buffer.BlockCopy(src, srcOffset, dst, dstOffset, copyLength);
			return this;
		}
	}
}
