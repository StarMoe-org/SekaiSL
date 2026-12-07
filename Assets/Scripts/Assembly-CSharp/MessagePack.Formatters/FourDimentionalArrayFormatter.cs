using System;

namespace MessagePack.Formatters
{
	public sealed class FourDimentionalArrayFormatter<T> : IMessagePackFormatter<T[,,,]>, IMessagePackFormatter
	{
		private const int ArrayLength = 5;

		public int Serialize(ref byte[] bytes, int offset, T[,,,] value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			T val = default;
			if (value != null)
			{
				int length = value.GetLength(0);
				int length2 = value.GetLength(1);
				int length3 = value.GetLength(2);
				int length4 = value.GetLength(3);
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, length);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, length2);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, length3);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, length4);
				num += global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, num, value.Length);
				int upperBound = value.GetUpperBound(0);
				int upperBound2 = value.GetUpperBound(1);
				int upperBound3 = value.GetUpperBound(2);
				int upperBound4 = value.GetUpperBound(3);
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
									while (true)
									{
										int num6 = value.GetLowerBound(3);
										if (num6 <= upperBound4)
										{
											int num7;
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
												if ((uint)num6 >= (uint)value.GetLength(3))
												{
													throw new global::System.IndexOutOfRangeException();
												}
												num7 = formatterWithVerify.Serialize(ref bytes, num3, value[num2, num4, num5, num6], formatterResolver);
												if (num6 + 1 > upperBound4)
												{
													break;
												}
												num6++;
												num3 = num7 + num3;
											}
											num3 = num7 + num3;
										}
										if (num5 + 1 > upperBound3)
										{
											break;
										}
										num5++;
									}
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

		public T[,,,] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			T[,,,] array;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				array = null;
			}
			else
			{
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				if (global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize) != 5)
				{
					throw new global::System.InvalidOperationException("Invalid T[,,,] format");
				}
				int num2 = readSize + offset;
				int num3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num2, out readSize);
				num2 += readSize;
				int num4 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num2, out readSize);
				num2 += readSize;
				int num5 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num2, out readSize);
				num2 += readSize;
				int num6 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num2, out readSize);
				num2 += readSize;
				int num7 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, num2, out readSize);
				num2 += readSize;
				array = new T[num3, num4, num5, num6];
				if (num7 >= 1)
				{
					int num8 = -1;
					int num9 = 0;
					int num10 = 0;
					int num11 = num2;
					int num12 = 0;
					int num13 = 0;
					int num14;
					while (true)
					{
						if (num8 < num6 + -1)
						{
							num8++;
						}
						else if (num9 < num5 + -1)
						{
							num9++;
							num8 = 0;
						}
						else if (num10 < num4 + -1)
						{
							num10++;
							num9 = 0;
							num8 = 0;
						}
						else
						{
							num13++;
							num10 = 0;
							num9 = 0;
							num8 = 0;
						}
						T val = formatterWithVerify.Deserialize(bytes, num11, formatterResolver, out readSize);
						if ((uint)num13 >= (uint)array.GetLength(0))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num10 >= (uint)array.GetLength(1))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num9 >= (uint)array.GetLength(2))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num8 >= (uint)array.GetLength(3))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[num13, num10, num9, num8] = val;
						num14 = readSize;
						if (num12 + 1 == num7)
						{
							break;
						}
						num11 = num14 + num11;
						num12++;
					}
					num = num14 + num11 - offset;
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
