using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class Vector2IntFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.Vector2Int>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.Vector2Int value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
			int num2 = global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num + offset, value.x);
			return num2 + num + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num2 + (num + offset), value.y);
		}

		public global::UnityEngine.Vector2Int Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::UnityEngine.Vector2Int result;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					result = default;
					int x = 0;
					int y = 0;
					int num4 = num3;
					int num5 = 0;
					int num6;
					while (true)
					{
						switch (num5)
						{
						case 0:
							x = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
							result = new global::UnityEngine.Vector2Int(x, y);
							break;
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
							y = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
							result = new global::UnityEngine.Vector2Int(x, y);
							break;
						}
						num6 = readSize;
						if (num == num5 + 1)
						{
							break;
						}
						num5++;
						num4 = num6 + num4;
					}
					num7 = num6 + num4;
				}
				else
				{
					int num8 = num2 + offset;
					result = default;
					num7 = num8;
				}
				readSize = num7 - offset;
				return result;
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
