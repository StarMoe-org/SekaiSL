using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class ColorFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.Color>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.Color value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.r);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.g);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.b);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.a);
		}

		public global::UnityEngine.Color Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float r;
				float g;
				float b;
				float a;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					r = 0f;
					g = 0f;
					b = 0f;
					a = 0f;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								a = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 2:
								b = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 1:
								g = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							default:
								r = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num == num3 + 1)
						{
							break;
						}
						num3++;
						num4 = num5 + num4;
					}
					num6 = num5 + num4;
				}
				else
				{
					num6 = num2 + offset;
					r = 0f;
					g = 0f;
					b = 0f;
					a = 0f;
				}
				readSize = num6 - offset;
				return new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
