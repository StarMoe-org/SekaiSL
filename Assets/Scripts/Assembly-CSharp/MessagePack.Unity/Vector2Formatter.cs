using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class Vector2Formatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.Vector2>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.Vector2 value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
			int num2 = global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num + offset, value.x);
			return num2 + num + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num2 + (num + offset), value.y);
		}

		public global::UnityEngine.Vector2 Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float x;
				float y;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					x = 0f;
					y = 0f;
					int num5;
					while (true)
					{
						switch (num3)
						{
						case 0:
							x = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
							break;
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
							y = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
							break;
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
					x = 0f;
					y = 0f;
				}
				readSize = num6 - offset;
				return new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
