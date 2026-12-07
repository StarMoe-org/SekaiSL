namespace CP
{
	public class ExpandableBuffer : ExpandableByteBuffer
	{
		public ExpandableBuffer()
		{
		}

		public ExpandableBuffer(int capacity, int expandSize = 512)
			: base(capacity, expandSize)
		{
		}
	}
}
