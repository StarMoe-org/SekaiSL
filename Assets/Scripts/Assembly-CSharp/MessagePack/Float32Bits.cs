using System.Runtime.InteropServices;

namespace MessagePack
{
	[StructLayout((LayoutKind)2)]
	internal struct Float32Bits
	{
		[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
		public readonly float Value;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
		public readonly byte Byte0;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(1)]
		public readonly byte Byte1;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(2)]
		public readonly byte Byte2;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(3)]
		public readonly byte Byte3;

		public Float32Bits(float value)
		{
			this = default;
			Value = value;
		}

		public Float32Bits(byte[] bigEndianBytes, int offset)
		{
			this = default;
			Byte0 = bigEndianBytes[offset + 3];
			Byte1 = bigEndianBytes[offset + 2];
			Byte2 = bigEndianBytes[offset + 1];
			Byte3 = bigEndianBytes[offset];
		}
	}
}
