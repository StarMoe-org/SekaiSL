namespace CP
{
	public class BitConverterBuffer
	{
		public byte[] BUFFER_1 = new byte[1];

		public byte[] BUFFER_2 = new byte[2];

		public byte[] BUFFER_4 = new byte[4];

		public byte[] BUFFER_8 = new byte[8];

		private byte[] STRING_BUFFER = new byte[128];

		public byte[] GetStringBuffer(int length)
		{
			byte[] sTRING_BUFFER = STRING_BUFFER;
			if (sTRING_BUFFER.Length < length)
			{
				STRING_BUFFER = new byte[length];
				sTRING_BUFFER = STRING_BUFFER;
			}
			return sTRING_BUFFER;
		}
	}
}
