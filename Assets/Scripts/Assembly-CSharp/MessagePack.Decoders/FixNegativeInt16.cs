namespace MessagePack.Decoders
{
	internal sealed class FixNegativeInt16 : IInt16Decoder
	{
		internal static readonly IInt16Decoder Instance = new FixNegativeInt16();

		private FixNegativeInt16()
		{
		}

		public short Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 1;
			return (short)(ushort)((sbyte)bytes[offset] & 0xFFFF);
		}
	}
}
