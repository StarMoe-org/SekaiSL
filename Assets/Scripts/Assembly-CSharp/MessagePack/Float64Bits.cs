using System.Runtime.InteropServices;

namespace MessagePack
{
	[StructLayout((LayoutKind)2)]
	internal struct Float64Bits
	{
		[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
		public readonly double Value;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
		public readonly byte Byte0;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(1)]
		public readonly byte Byte1;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(2)]
		public readonly byte Byte2;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(3)]
		public readonly byte Byte3;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(4)]
		public readonly byte Byte4;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(5)]
		public readonly byte Byte5;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(6)]
		public readonly byte Byte6;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(7)]
		public readonly byte Byte7;

		public Float64Bits(double value)
		{
			this = default;
			Value = value;
		}

		public Float64Bits(byte[] bigEndianBytes, int offset)
		{
			this = default;
			Byte0 = bigEndianBytes[offset + 7];
			Byte1 = bigEndianBytes[offset + 6];
			Byte2 = bigEndianBytes[offset + 5];
			Byte3 = bigEndianBytes[offset + 4];
			Byte4 = bigEndianBytes[offset + 3];
			Byte5 = bigEndianBytes[offset + 2];
			Byte6 = bigEndianBytes[offset + 1];
			Byte7 = bigEndianBytes[offset];
		}
	}
}
