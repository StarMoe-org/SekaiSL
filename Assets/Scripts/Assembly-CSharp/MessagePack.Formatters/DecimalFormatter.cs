using System.Globalization;

namespace MessagePack.Formatters
{
	public sealed class DecimalFormatter : IMessagePackFormatter<decimal>, IMessagePackFormatter
	{
		public static readonly DecimalFormatter Instance = new DecimalFormatter();

		private DecimalFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, decimal value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteString(ref bytes, offset, ((decimal)value).ToString(global::System.Globalization.CultureInfo.InvariantCulture));
		}

		public decimal Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return decimal.Parse(global::MessagePack.MessagePackBinary.ReadString(bytes, offset, out readSize), global::System.Globalization.CultureInfo.InvariantCulture);
		}
	}
}
