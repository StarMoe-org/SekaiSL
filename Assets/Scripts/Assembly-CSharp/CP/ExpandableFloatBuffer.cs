using System;

namespace CP
{
	public class ExpandableFloatBuffer : TExpandableBuffer<float>
	{
		private static readonly int ELEMENT_SIZE = 4;

		public override int ElementSize => ELEMENT_SIZE;

		public ExpandableFloatBuffer()
		{
		}

		public ExpandableFloatBuffer(int capacity, int expandSize = 512)
			: base(capacity, expandSize)
		{
		}

		public override TExpandableBuffer<float> CopyFromBytes(byte[] src, int offset, int length)
		{
			int position = Position;
			int eLEMENT_SIZE = ELEMENT_SIZE;
			int num = position;
			int num2 = length;
			int num3 = eLEMENT_SIZE;
			int num4 = num2;
			Length = num + num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			};
			System.Buffer.BlockCopy(src, offset, Buffer, Position, length);
			int position2 = Position;
			int num5 = position2;
			int num6 = length;
			int num7 = eLEMENT_SIZE;
			int num8 = num6;
			Position = num5 + num7 switch
			{
				0 => 0, 
				-1 => -num8, 
				_ => num8 / num7, 
			};
			return this;
		}

		public override TExpandableBuffer<float> BlockCopy(float[] src, int srcOffset, float[] dst, int dstOffset, int copyLength)
		{
			System.Buffer.BlockCopy(src, CalcByteLength(srcOffset), dst, CalcByteLength(dstOffset), CalcByteLength(copyLength));
			return this;
		}
	}
}
