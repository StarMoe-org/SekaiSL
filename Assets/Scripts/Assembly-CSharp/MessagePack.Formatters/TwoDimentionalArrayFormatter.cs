using System;

namespace MessagePack.Formatters
{
	public sealed class TwoDimentionalArrayFormatter<T> : IMessagePackFormatter<T[,]>, IMessagePackFormatter
	{
		private const int ArrayLength = 3;

		public int Serialize(ref byte[] bytes, int offset, T[,] value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			T val = default;
			if (value != null)
			{
				int length = value.GetLength(0);
				int length2 = value.GetLength(1);
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, 3) + offset;
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, length);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, length2);
				num += global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, num, value.Length);
				int upperBound = value.GetUpperBound(0);
				int upperBound2 = value.GetUpperBound(1);
				int num2 = value.GetLowerBound(0);
				if (num2 <= upperBound)
				{
					int num3 = num;
					while (true)
					{
						int num4 = value.GetLowerBound(1);
						if (num4 <= upperBound2)
						{
							int num5;
							while (true)
							{
								if ((uint)num2 >= (uint)value.GetLength(0))
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num4 >= (uint)value.GetLength(1))
								{
									throw new global::System.IndexOutOfRangeException();
								}
								num5 = formatterWithVerify.Serialize(ref bytes, num3, value[num2, num4], formatterResolver);
								if (num4 + 1 > upperBound2)
								{
									break;
								}
								num4++;
								num3 = num5 + num3;
							}
							num3 = num5 + num3;
						}
						if (num2 + 1 > upperBound)
						{
							break;
						}
						num2++;
					}
					return num3 - offset;
				}
				return num - offset;
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public T[,] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			T[,] array;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				array = null;
			}
			else
			{
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				if (global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize) != 3)
				{
					throw new global::System.InvalidOperationException("Invalid T[,] format");
				}
				int num2 = readSize + offset;
				int num3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num2, out readSize);
				num2 += readSize;
				int num4 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num2, out readSize);
				num2 += readSize;
				int num5 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, num2, out readSize);
				num2 += readSize;
				array = new T[num3, num4];
				if (num5 >= 1)
				{
					int num6 = num2;
					int num7 = -1;
					int num8 = 0;
					int num9 = 0;
					int num10;
					while (true)
					{
						T val = formatterWithVerify.Deserialize(bytes, num6, formatterResolver, out readSize);
						int length = array.GetLength(0);
						if ((uint)((num7 >= num4 + -1) ? (num8 + 1) : num8) >= (uint)length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int length2 = array.GetLength(1);
						if ((uint)((num7 < num4 + -1) ? (num7 + 1) : 0) >= (uint)length2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(num7 >= num4 + -1) ? (num8 + 1) : num8, (num7 < num4 + -1) ? (num7 + 1) : 0] = val;
						num10 = readSize;
						if (num9 + 1 == num5)
						{
							break;
						}
						int num11 = num10 + num6;
						int num12 = ((num7 < num4 + -1) ? (num7 + 1) : 0);
						int num13 = ((num7 >= num4 + -1) ? (num8 + 1) : num8);
						num9++;
						num8 = num13;
						num7 = num12;
						num6 = num11;
					}
					num = num10 + num6 - offset;
				}
				else
				{
					num = num2 - offset;
				}
			}
			readSize = num;
			return array;
		}
	}
}
