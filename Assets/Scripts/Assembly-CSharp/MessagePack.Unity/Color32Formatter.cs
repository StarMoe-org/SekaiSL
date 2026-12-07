using System;
using System.Runtime.CompilerServices;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class Color32Formatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.Color32>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.Color32 value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteByte(ref bytes, num, (byte)((value.r | (value.g << 8) | (value.b << 16) | (value.a << 24)) & 0xFF));
			num += global::MessagePack.MessagePackBinary.WriteByte(ref bytes, num, (byte)(((uint)(value.r | (value.g << 8) | (value.b << 16) | (value.a << 24)) >> 8) & 0xFF));
			num += global::MessagePack.MessagePackBinary.WriteByte(ref bytes, num, (byte)(((uint)(value.r | (value.g << 8) | (value.b << 16) | (value.a << 24)) >> 16) & 0xFF));
			return num - offset + global::MessagePack.MessagePackBinary.WriteByte(ref bytes, num, (byte)((uint)(value.r | (value.g << 8) | (value.b << 16) | (value.a << 24)) >> 24));
		}

		public global::UnityEngine.Color32 Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				byte r;
				byte g;
				byte b;
				byte a;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					r = 0;
					g = 0;
					b = 0;
					a = 0;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								a = global::MessagePack.MessagePackBinary.ReadByte(bytes, num4, out readSize);
								break;
							case 2:
								b = global::MessagePack.MessagePackBinary.ReadByte(bytes, num4, out readSize);
								break;
							case 1:
								g = global::MessagePack.MessagePackBinary.ReadByte(bytes, num4, out readSize);
								break;
							default:
								r = global::MessagePack.MessagePackBinary.ReadByte(bytes, num4, out readSize);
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
					r = 0;
					g = 0;
					b = 0;
					a = 0;
				}
				readSize = num6 - offset;
				return new global::UnityEngine.Color32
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
