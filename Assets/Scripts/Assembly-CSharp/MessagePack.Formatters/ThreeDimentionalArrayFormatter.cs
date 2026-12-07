using System;

namespace MessagePack.Formatters
{
	public sealed class ThreeDimentionalArrayFormatter<T> : IMessagePackFormatter<T[,,]>, IMessagePackFormatter
	{
		private const int ArrayLength = 4;

		public int Serialize(ref byte[] bytes, int offset, T[,,] value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			T val = default;
			if (value != null)
			{
				int length = value.GetLength(0);
				int length2 = value.GetLength(1);
				int length3 = value.GetLength(2);
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, length);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, length2);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, length3);
				num += global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, num, value.Length);
				int upperBound = value.GetUpperBound(0);
				int upperBound2 = value.GetUpperBound(1);
				int upperBound3 = value.GetUpperBound(2);
				int num2 = value.GetLowerBound(0);
				if (num2 <= upperBound)
				{
					int num3 = num;
					while (true)
					{
						int num4 = value.GetLowerBound(1);
						if (num4 <= upperBound2)
						{
							while (true)
							{
								int num5 = value.GetLowerBound(2);
								if (num5 <= upperBound3)
								{
									int num6;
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
										if ((uint)num5 >= (uint)value.GetLength(2))
										{
											throw new global::System.IndexOutOfRangeException();
										}
										num6 = formatterWithVerify.Serialize(ref bytes, num3, value[num2, num4, num5], formatterResolver);
										if (num5 + 1 > upperBound3)
										{
											break;
										}
										num5++;
										num3 = num6 + num3;
									}
									num3 = num6 + num3;
								}
								if (num4 + 1 > upperBound2)
								{
									break;
								}
								num4++;
							}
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

		public T[,,] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			T[,,] array;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				array = null;
			}
			else
			{
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				if (global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize) != 4)
				{
					throw new global::System.InvalidOperationException("Invalid T[,,] format");
				}
				int num2 = readSize + offset;
				int num3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num2, out readSize);
				num2 += readSize;
				int num4 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num2, out readSize);
				num2 += readSize;
				int num5 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num2, out readSize);
				num2 += readSize;
				int num6 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, num2, out readSize);
				num2 += readSize;
				array = new T[num3, num4, num5];
				if (num6 >= 1)
				{
					int num7 = -1;
					int num8 = 0;
					int num9 = num2;
					int num10 = 0;
					int num11 = 0;
					int num12;
					while (true)
					{
						if (num7 < num5 + -1)
						{
							num7++;
						}
						else if (num8 < num4 + -1)
						{
							num8++;
							num7 = 0;
						}
						else
						{
							num11++;
							num8 = 0;
							num7 = 0;
						}
						T val = formatterWithVerify.Deserialize(bytes, num9, formatterResolver, out readSize);
						if ((uint)num11 >= (uint)array.GetLength(0))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num8 >= (uint)array.GetLength(1))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num7 >= (uint)array.GetLength(2))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[num11, num8, num7] = val;
						num12 = readSize;
						if (num10 + 1 == num6)
						{
							break;
						}
						num9 = num12 + num9;
						num10++;
					}
					num = num12 + num9 - offset;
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
