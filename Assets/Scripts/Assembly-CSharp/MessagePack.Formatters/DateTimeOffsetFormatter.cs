using System;

namespace MessagePack.Formatters
{
	public sealed class DateTimeOffsetFormatter : IMessagePackFormatter<global::System.DateTimeOffset>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<global::System.DateTimeOffset> Instance = new DateTimeOffsetFormatter();

		private DateTimeOffsetFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.DateTimeOffset value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, 2);
			global::System.DateTimeOffset dateTimeOffset = value;
			long ticks = dateTimeOffset.Ticks;
			global::System.DateTime dateTime = default;
			int num2 = global::MessagePack.MessagePackBinary.WriteDateTime(ref bytes, num + offset, new global::System.DateTime(ticks, global::System.DateTimeKind.Utc));
			double totalMinutes = dateTimeOffset.Offset.TotalMinutes;
			int offset2 = num2 + (num + offset);
			int num3;
			if (totalMinutes == double.PositiveInfinity)
			{
				num3 = 0;
			}
			else
			{
				double num4 = totalMinutes;
				num3 = ((num4 == num4) ? ((!(num4 < 2147483648.0)) ? int.MaxValue : ((num4 > -2147483648.0) ? ((int)num4) : int.MinValue)) : 0);
			}
			return num2 + num + global::MessagePack.MessagePackBinary.WriteInt16(ref bytes, offset2, (short)(ushort)(num3 & 0xFFFF));
		}

		public global::System.DateTimeOffset Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize) == 2)
			{
				int num = readSize;
				global::System.DateTime dateTime = global::MessagePack.MessagePackBinary.ReadDateTime(bytes, num + offset, out readSize);
				int num2 = readSize;
				short num3 = global::MessagePack.MessagePackBinary.ReadInt16(bytes, num2 + (num + offset), out readSize);
				readSize = num2 + num + readSize;
				long ticks = dateTime.Ticks;
				global::System.TimeSpan offset2 = global::System.TimeSpan.FromMinutes(num3);
				global::System.DateTimeOffset dateTimeOffset = default;
				return new global::System.DateTimeOffset(ticks, offset2);
			}
			throw new global::System.InvalidOperationException("Invalid DateTimeOffset format.");
		}
	}
}
